using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using DependencyDataFormat;
using Newtonsoft.Json;
using ProtoBuf;

namespace BZtoSNLoader;

internal static class BZGameData
{
    private static BundleDependencyFormat2 bundleDependencyData;
    internal static FMODFileLocatorFormat fmodFileLocatorData;

    private static LocatedPaths paths;

    internal static bool BelowZeroFound { get; private set; } 

    internal static void InitDependencyData()
    {
        BelowZeroFound = BZPathLocator.TryDetermineBZAddressables(out paths);

        // Load bundles dependency data
        using Stream fileStream = Plugin.GetResourceStream("assetPathToBundleDeps.bin");
        using GZipStream gzipStream = new(fileStream, CompressionMode.Decompress);
        bundleDependencyData = Serializer.Deserialize<BundleDependencyFormat2>(gzipStream);

        string jsonData_fmodFileLocatorData = Plugin.ReadTextResources("fmodFilePaths.json");
        fmodFileLocatorData = JsonConvert.DeserializeObject<FMODFileLocatorFormat>(jsonData_fmodFileLocatorData);

        Plugin.Logger.LogInfo("Loaded Dependency Data!");
    }

    internal static bool TryGet(BZAssetLoader.AssetKey asset, out string mainBundle, out List<string> bundles) {
        if (bundleDependencyData.addressableKeyToBundle.TryGetValue(asset.Path, out mainBundle)
         && bundleDependencyData.bundleToDependencies.TryGetValue(mainBundle, out bundles)) {
            return true;
        }
        bundles = null;
        return false;
    }

    internal static int AddressableKeyCount()
        => bundleDependencyData.addressableKeyToBundle.Keys.Count;

    internal static IEnumerable<string> IterateAddressableKeys() 
        => bundleDependencyData.addressableKeyToBundle.Keys.AsEnumerable();

    internal static void ThrowIfNotFound() {
        if (!BelowZeroFound) {
            throw new Exception("BZ Asset Loader not initialized! Check the console for previous path errors");
        }
    }

    internal static string PathToBelowZeroBundle(string bundleName) 
        => Path.Combine(paths.AddressablesFolder, bundleName);

    internal static string PathToBelowZeroBundleFolder() 
        => paths.AddressablesFolder;

    internal static string LocalizationFilePath(string localizationFileName) 
        => Path.Combine(paths.LocalizationFolder, localizationFileName);

    internal static string BankFilePath(string bankFileNameNoExt) 
        => Path.Combine(paths.BankFolder, $"{bankFileNameNoExt}.bank");
}