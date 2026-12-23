#if DEBUG

using System;
using System.Collections.Generic;
using System.IO;
using AssetsTools.NET;
using AssetsTools.NET.Extra;
using DependencyDataFormat;
using FModBankParser;
using Newtonsoft.Json;

namespace BZtoSNLoader;

internal static class BundleDependencyExporter
{
    private static AssetsManager manager;

    private static HashSet<string> specialAddressables = [
        "Assets/AddressableResources/Atlases/Backgrounds.spriteatlas",
        "Assets/AddressableResources/Atlases/Categories.spriteatlas",
        "Assets/AddressableResources/Atlases/Default.spriteatlas",
        "Assets/AddressableResources/Atlases/ItemActions.spriteatlas",
        "Assets/AddressableResources/Atlases/Items.spriteatlas",
        "Assets/AddressableResources/Atlases/Log.spriteatlas",
        "Assets/AddressableResources/Atlases/Pings.spriteatlas",
        "Assets/AddressableResources/Atlases/Portraits.spriteatlas",
        "Assets/AddressableResources/Atlases/Tabs.spriteatlas"
    ];

    internal static void DumpDependencyData()
    {
        manager = new();
        manager.LoadClassPackage(Plugin.Assembly.GetManifestResourceStream("BZtoSNLoader.Resources.classdata.tpk"));
        manager.LoadClassDatabaseFromPackage("2019.4.36f1");
        
        BundleDependencyFormat data = DumpAllAssetBundleDependencies();
        string jsonData = JsonConvert.SerializeObject(data, Formatting.Indented);
        File.WriteAllText(Plugin.GetFilePathNextToPlugin("assetPathToBundleDeps.json"), jsonData);
        manager.UnloadAll();
        manager = null;
    }

    private static BundleDependencyFormat DumpAllAssetBundleDependencies()
    {
        BundleDependencyFormat format = new();

        Dictionary<string, string> addressableToCAB = new();
        Dictionary<string, string> CABToBundle = new();
        Dictionary<string, List<string>> CABToDeps = new();

        DirectoryInfo d = new(BZGameData.PathToBelowZeroBundleFolder());
        foreach (FileInfo bundleFileInfo in d.GetFiles("*.bundle"))
        {
            BundleFileInstance bundleInst = manager.LoadBundleFile(bundleFileInfo.FullName);

            List<string> assetNames = bundleInst.file.GetAllFileNames();
            foreach (string CAB in assetNames)
            {
                string[] name = CAB.Split(['.'], 2);

                string extension = name.Length > 1
                    ? "." + name[1]
                    : string.Empty;

                if (extension.EndsWith(".resS")) continue;

                CABToBundle.Add(CAB, bundleFileInfo.Name);

                AssetsFileInstance aFileInst = manager.LoadAssetsFileFromBundle(bundleInst, CAB);
                if (!DecodeAssetBundle(aFileInst, out List<string> CABDeps, out List<string> addressables)) {
                    continue;
                }
                foreach (string addressableKey in addressables)
                {
                    if (addressableToCAB.TryGetValue(addressableKey, out string existingCAB))
                    {
                        if(existingCAB == CAB) continue;
                        throw new Exception($"Already found: {addressableKey} from {CABToBundle[existingCAB]}");
                    }
                    addressableToCAB.Add(addressableKey, CAB);
                }
                for (int i = 0; i < CABDeps.Count; i++)
                {
                    CABDeps[i] = CABDeps[i].Replace("cab-", "CAB-");
                }
                CABToDeps.Add(CAB, CABDeps);
            }
        }

        foreach ((string addressableKey, string CAB) in addressableToCAB)
        {
            List<string> bundleDeps = [CABToBundle[CAB]];
            foreach (string cabDep in CABToDeps[CAB])
            {
                bundleDeps.Add(CABToBundle[cabDep]);
            }
            format.assetPathToBundleDeps.Add(addressableKey, bundleDeps);
        }

        return format;
    }

    private static bool DecodeAssetBundle(AssetsFileInstance aFileInst, out List<string> CABDeps, out List<string> addressableKeys)
    {
        List<AssetFileInfo> AssetBundleInfos = aFileInst.file.GetAssetsOfType(AssetClassID.AssetBundle);
        if (AssetBundleInfos.Count != 1)
        {
            Plugin.Logger.LogError($"CAB contains {AssetBundleInfos.Count} AssetBundleInfos. Expected 1 for {aFileInst.name}");
            CABDeps = null;
            addressableKeys = null;
            return false;
        }

        AssetTypeValueField rootField = manager.GetBaseField(aFileInst, AssetBundleInfos[0]);

        AssetTypeValueField dependencies = rootField["m_Dependencies.Array"];
        CABDeps = new();
        for (int i = dependencies.Children.Count - 1; i >= 0; i--)
        {
            AssetTypeValueField dependencyCAB = dependencies.Children[i];
            CABDeps.Add(dependencyCAB.AsString);
        }

        AssetTypeValueField containerArray = rootField["m_Container.Array"];
        addressableKeys = new();
        foreach (AssetTypeValueField field in containerArray.Children)
        {
            string key = field["first"].AsString;
            if(!specialAddressables.Contains(key)) {
                key = key.Replace("Assets/AddressableResources/", "");
            }
            addressableKeys.Add(key);
        }

        return true;
    }
}
#endif