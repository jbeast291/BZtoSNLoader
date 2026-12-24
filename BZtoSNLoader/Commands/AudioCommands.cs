using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using DependencyDataFormat;
using FMOD;
using Fmod5Sharp.FmodTypes;
using FModBankParser;
using FMODUnity;
using Nautilus.Commands;
using Nautilus.Handlers;
using Nautilus.Utility;
using Newtonsoft.Json;
using UWE;

namespace BZtoSNLoader;

internal static class AudioCommands
{
    //audiobz vo_Log_Cine_MeetAl_P5_Component_03
    [ConsoleCommand("audiobz")]
    private static void PlayBzAudio(string bzSoundName) 
        => CoroutineHost.StartCoroutine(PlayAudioAsync(bzSoundName));

    private static IEnumerator PlayAudioAsync(string bzSoundName)
    {
        TaskResult<byte[]> requestResult = new();
        yield return LoadRawAudioAsync(new(bzSoundName), requestResult);
        byte[] result = requestResult.Get();
        EnsureCreateEventMemory(result, bzSoundName);
        RuntimeManager.StudioSystem.flushCommands();
        FMODUWE.PlayOneShot(AudioUtils.GetFmodAsset(bzSoundName), Player.main.transform.position);
    }

    private static void EnsureCreateEventMemory(byte[] audioFile, string eventName)
    {
        if (CustomSoundHandler.TryGetCustomSound(eventName, out _)) return;

        CREATESOUNDEXINFO exinfo = new() {
            cbsize = Marshal.SizeOf<CREATESOUNDEXINFO>(),
            length = (uint)audioFile.Length,
        };

        RuntimeManager.CoreSystem.createSound(audioFile, MODE.OPENMEMORY | MODE.CREATESAMPLE, ref exinfo, out Sound sound);
        CustomSoundHandler.RegisterCustomSound(eventName, sound, "bus:/master");
    }

    [ConsoleCommand("galaudiobz")]
    private static void PlayAllBzAudio()
        => CoroutineHost.StartCoroutine(PlayAllAudioAsync());

    private static IEnumerator PlayAllAudioAsync()
    {
        var audioDict = BZGameData.fmodFileLocatorData.fileNameToLocation;
        int total = audioDict.Count;
        int current = 0;
        foreach (string fileName in audioDict.Keys)
        {
            Plugin.Logger.LogInfo($"Loading... {current++}/{total} | {fileName}");
            yield return PlayAudioAsync(fileName);
        }
    }

    private static IEnumerator LoadRawAudioAsync(BZAudioLoader.FMODRaw raw, IOut<byte[]> result) 
    {
        BZGameData.ThrowIfNotFound();

        FMODAudioLocator locator = BZGameData.fmodFileLocatorData.fileNameToLocation[raw.name];

        System.Threading.Tasks.Task decode = System.Threading.Tasks.Task.Run(() => {
            FModReader reader = FModBankParser.FModBankParser.LoadSoundBank(
                new(BZGameData.BankFilePath(locator.bankName))
            );

            reader
                .SoundBankData[0]
                .Samples[locator.sampleIndex]
                .RebuildAsStandardFileFormat(out byte[] data, out _);
            reader = null; // for gc stuff, don't remove
            result.Set(data);
        });
        yield return AsyncUtils.WaitUntilTaskComplete(decode);
    }


}