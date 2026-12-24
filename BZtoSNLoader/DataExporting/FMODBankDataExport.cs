using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using DependencyDataFormat;
using Fmod5Sharp.FmodTypes;
using FModBankParser;
using LzmaNet;
using Newtonsoft.Json;
using ProtoBuf;
namespace BZtoSNLoader;


internal static class FMODBankDataExport
{
    internal static void DumpAudioPathData()
    {
        Plugin.Logger.LogInfo("Dumping audio path data...");
        IEnumerable<FModReader> bankReaders = FModBankParser.FModBankParser.LoadSoundBanks(
            new(BZGameData.BankFolder())
        );

        FMODFileLocatorFormat data = new();

        foreach (FModReader bankReader in bankReaders)
        {
            Plugin.Logger.LogInfo($"Dumping audio path data for {bankReader.BankName}");
            //NOTE: soundBankIndex appears to always have SoundBankData.Count = 0 for BZ.
            for (int soundBankIndex = 0; soundBankIndex < bankReader.SoundBankData.Count; soundBankIndex++)
            {
                FmodSoundBank soundBank = bankReader.SoundBankData[soundBankIndex];
                if (soundBank.Samples.Count == 0) continue;
                for (int sampleIndex = 0; sampleIndex < soundBank.Samples.Count; sampleIndex++)
                {
                    FmodSample sample = soundBank.Samples[sampleIndex];
                    string sampleName = sample.Name;
                    if (string.IsNullOrWhiteSpace(sampleName))
                    {
                        sampleName = bankReader.SoundTable?.TryGetKeyByIndex(sampleIndex, out var key) == true
                            ? $"Sample_{sampleIndex}_hash_{key:X16}"
                            : $"Sample_{sampleIndex}";
                    }

                    if (data.fileNameToLocation.ContainsKey(sampleName)) {
                        Plugin.Logger.LogDebug("Skipping dump of duplicate samples between bundles...");
                        continue;
                    }

                    data.fileNameToLocation.Add(sampleName, new(bankReader.BankName, sampleIndex));
                }
            }
        }

        Plugin.Logger.LogInfo($"Compressing and writing audio path data");
        Plugin.SerializeNextToPlugin("fmodFilePaths.xz", data);
        Plugin.Logger.LogInfo("Exporting human readable FMOD keys");
        CreateHumanReadable(data);
    }

    private static void CreateHumanReadable(FMODFileLocatorFormat data)
    {
        List<string> keys = [.. data.fileNameToLocation.Keys];
        keys.Sort(StringComparer.Ordinal);
        StringBuilder sb = new();
        sb.AppendLine("======                     ======");
        sb.AppendLine("====== FMOD raw file names ======");
        sb.AppendLine("======                     ======");
        foreach (string addressableKey in keys)
        {
            sb.AppendLine(addressableKey);
        }
        File.WriteAllText(
            Plugin.GetFilePathNextToPlugin("BZFMODRawNameKeys.txt"),
            sb.ToString()
        );
    }
}
