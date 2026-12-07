using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using BZtoSNLoader;
using BZtoSNLoader.Extensions;
using FMOD;
using FMODUnity;
using Nautilus.FMod;
using Nautilus.Handlers;
using Nautilus.Utility;

namespace BelowZeroCreatures.BzCreatureAudio;

internal static class BzCreaturesAudio
{
    public const string PathPrefix = "bz_creatures_mod_";
    
    private const string CreaturesBus = "bus:/master/SFX_for_pause/PDA_pause/all/SFX/creatures";

    private static readonly MODE Mode = MODE.OPENMEMORY | MODE._3D | MODE._3D_LINEARSQUAREROLLOFF | MODE.CREATESAMPLE;

    private static readonly Dictionary<string, float> MaxDistances = new(StringComparer.OrdinalIgnoreCase);
    
    public static void RegisterAudio()
    {
        var requestedSounds = BzSoundRequestLocator.GetAllRequestedBelowZeroSounds();
        
        foreach (var request in requestedSounds)
        {
            BZAudioLoader.FMODRaw[] rawSoundNames = new BZAudioLoader.FMODRaw[request.BzSounds.Length];
            for (int i = 0; i < request.BzSounds.Length; i++)
            {
                rawSoundNames[i] = new BZAudioLoader.FMODRaw(request.BzSounds[i]);
            }
            
            BZAudioLoader.RequestWaitScreenLoadAudio(rawSoundNames, results =>
            {
                RegisterSound(request, results.Select(r => r.data).ToArray());
            });
        }
    }
    
    public static FMODAsset GetBzCreatureFmodAsset(string pathWithoutPrefix)
    {
        return AudioUtils.GetFmodAsset(PathPrefix + pathWithoutPrefix);
    }

    public static bool TryGetMaxDistanceForSound(string fullSoundPath, out float duration)
    {
        return MaxDistances.TryGetValue(fullSoundPath, out duration);
    }
    
    private static void RegisterSound(SoundRequest request, ReadOnlyMemory<byte>[] soundData)
    {
        Plugin.Logger.LogInfo($"Registering sound event {request.EventName} with {soundData.Length} sounds");
        
        string eventName = PathPrefix + request.EventName;

        var soundFiles = request.BzSounds;
        if (soundData.Length != soundFiles.Length)
        {
            throw new ArgumentException("Number of sounds received does not match number of sounds specified in Sound Request");
        }
        
        MaxDistances.Add(request.EventName, request.MaxDistance);

        if (soundFiles.Length == 1)
        {
            ReadOnlyMemory<byte> result = soundData[0];
            CREATESOUNDEXINFO exinfo = new() {
                cbsize = Marshal.SizeOf<CREATESOUNDEXINFO>(),
                length = (uint)result.Length,
            };
            RuntimeManager.CoreSystem.createSound(result, Mode, ref exinfo, out Sound sound);
            sound.set3DMinMaxDistance(request.MinDistance, request.MaxDistance);

            CustomSoundHandler.RegisterCustomSound(eventName, sound, CreaturesBus);
        }
        else
        {
            Sound[] allSounds = new Sound[soundFiles.Length];

            for (int i = 0; i < soundFiles.Length; i++)
            {
                ReadOnlyMemory<byte> result = soundData[i];
                CREATESOUNDEXINFO exinfo = new() {
                    cbsize = Marshal.SizeOf<CREATESOUNDEXINFO>(),
                    length = (uint)result.Length,
                };
                RuntimeManager.CoreSystem.createSound(result, Mode, ref exinfo, out Sound sound);
                sound.set3DMinMaxDistance(request.MinDistance, request.MaxDistance);
                allSounds[i] = sound;
            }

            var multiSounds = new FModMultiSounds(allSounds, CreaturesBus, randomizeSounds: true);
            CustomSoundHandler.RegisterCustomSound(eventName, multiSounds);
        }
    }
}