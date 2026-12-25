using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using DependencyDataFormat;
using LzmaNet;
using Newtonsoft.Json;
using ProtoBuf;
using UnityEngine.AddressableAssets;

namespace BZtoSNLoader;

internal static class BZGameData
{
    private static BundleDependencyFormat bundleDependencyData;
    internal static FMODFileLocatorFormat fmodFileLocatorData;

    private static LocatedPaths paths;

    internal static bool BelowZeroFound { get; private set; } 

    internal static void InitDependencyData()
    {
        BelowZeroFound = BZPathLocator.TryDetermineBZAddressables(out paths);

        // Load bundles dependency data
        bundleDependencyData = Plugin.DeserializeFromCompressedResource<BundleDependencyFormat>("assetPathToBundleDeps.xz");
        fmodFileLocatorData = Plugin.DeserializeFromCompressedResource<FMODFileLocatorFormat>("fmodFilePaths.xz");

        Plugin.Logger.LogInfo("Loaded Dependency Data!");
    }

    internal static void GetBundlesFor(BZAssetLoader.AssetKey asset, out string mainBundle, out List<string> bundles) 
        => GetDependencies(asset.Path, bundleDependencyData.addressableKeyToBundle, out mainBundle, out bundles);
    internal static void GetBundlesFor(BZAssetLoader.RawAssetKey rawAsset, out string mainBundle, out List<string> bundles)
        => GetDependencies(rawAsset.Key, bundleDependencyData.rawAssetKeyToBundle, out mainBundle, out bundles);

    private static void GetDependencies(
        string key, IDictionary<string, string> bundleLookup,
        out string mainBundle, out List<string> bundles
    ) {
        if (!bundleLookup.TryGetValue(key, out mainBundle) ||
            !bundleDependencyData.bundleToDependencies.TryGetValue(mainBundle, out bundles)
        ) {
            throw new InvalidKeyException(key: key);
        }
    }

    internal static int AddressableKeyCount()
        => bundleDependencyData.addressableKeyToBundle.Keys.Count;
    internal static IEnumerable<string> IterateAddressableKeys() 
        => bundleDependencyData.addressableKeyToBundle.Keys.AsEnumerable();
    internal static int RawAssetKeyCount()
        => bundleDependencyData.rawAssetKeyToBundle.Keys.Count;
    internal static IEnumerable<string> IterateRawAssetKeys() 
        => bundleDependencyData.rawAssetKeyToBundle.Keys.AsEnumerable();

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

    internal static string BankFolder() => paths.BankFolder;
}