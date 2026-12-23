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

    private static readonly Dictionary<string, string> specialKeyAliases = new()
    {
        // These need Assets/AddressableResources/ prefixed
        ["Assets/AddressableResources/Atlases/Backgrounds.spriteatlas"] = "Assets/AddressableResources/Atlases/Backgrounds.spriteatlas",
        ["Assets/AddressableResources/Atlases/Categories.spriteatlas"] = "Assets/AddressableResources/Atlases/Categories.spriteatlas",
        ["Assets/AddressableResources/Atlases/Default.spriteatlas"] = "Assets/AddressableResources/Atlases/Default.spriteatlas",
        ["Assets/AddressableResources/Atlases/ItemActions.spriteatlas"] = "Assets/AddressableResources/Atlases/ItemActions.spriteatlas",
        ["Assets/AddressableResources/Atlases/Items.spriteatlas"] = "Assets/AddressableResources/Atlases/Items.spriteatlas",
        ["Assets/AddressableResources/Atlases/Log.spriteatlas"] = "Assets/AddressableResources/Atlases/Log.spriteatlas",
        ["Assets/AddressableResources/Atlases/Pings.spriteatlas"] = "Assets/AddressableResources/Atlases/Pings.spriteatlas",
        ["Assets/AddressableResources/Atlases/Portraits.spriteatlas"] = "Assets/AddressableResources/Atlases/Portraits.spriteatlas",
        ["Assets/AddressableResources/Atlases/Tabs.spriteatlas"] = "Assets/AddressableResources/Atlases/Tabs.spriteatlas",
        // for some reason these are special
        ["Assets/uGUI/uGUI.prefab"] = "uGUI.prefab",
        ["Assets/uGUI/uGUI_BuilderMenu.prefab"] = "uGUI_BuilderMenu.prefab",
        ["Assets/AddressableResources/Data/GameModes/GameModePresets.asset"] = "GameModes/GameModePresets.asset"
    };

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

    private record struct BundleData(string CAB, string[] CABDependencies);
    
    private static BundleDependencyFormat DumpAllAssetBundleDependencies()
    {
        BundleDependencyFormat format = new();

        Dictionary<string, BundleData> addressableToBundle = new();
        Dictionary<string, string> CABToBundle = new();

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
                if (!TryGetAssetBundleData(
                        aFileInst,
                        out BundleData bundleData,
                        out List<string> addressables)
                ) {
                    continue;
                }
                foreach (string addressableKey in addressables)
                {
                    if (addressableToBundle.TryGetValue(addressableKey, out BundleData existing))
                    {
                        if(existing.CAB == CAB) continue;
                        throw new Exception($"Already found: {addressableKey} from {CABToBundle[bundleData.CAB]}");
                    }
                    addressableToBundle.Add(addressableKey, bundleData);
                }
            }
        }
        foreach ((string addressableKey, BundleData bundleData) in addressableToBundle)
        {
            List<string> bundleDeps = [CABToBundle[bundleData.CAB]];
            foreach (string cabDep in bundleData.CABDependencies)
            {
                bundleDeps.Add(CABToBundle[cabDep]);
            }
            format.assetPathToBundleDeps.Add(addressableKey, bundleDeps);
        }

        return format;
    }

    private static bool TryGetAssetBundleData(
        AssetsFileInstance aFileInst,
        out BundleData bundleData,
        out List<string> addressableKeys
    ) {
        List<AssetFileInfo> AssetBundleInfos = aFileInst.file.GetAssetsOfType(AssetClassID.AssetBundle);
        if (AssetBundleInfos.Count != 1)
        {
            bundleData = default;
            addressableKeys = null;
            return false;
        }
        AssetTypeValueField rootField = manager.GetBaseField(aFileInst, AssetBundleInfos[0]);

        AssetTypeValueField dependenciesFieldArray = rootField["m_Dependencies.Array"];
        List<string> CABDeps = new();
        for (int i = dependenciesFieldArray.Children.Count - 1; i >= 0; i--)
        {
            AssetTypeValueField dependencyCAB = dependenciesFieldArray.Children[i];
            CABDeps.Add(dependencyCAB.AsString.Replace("cab-", "CAB-"));
        }
        bundleData = new(aFileInst.name, [..CABDeps]);

        AssetTypeValueField containerArray = rootField["m_Container.Array"];
        addressableKeys = new();
        foreach (AssetTypeValueField field in containerArray.Children)
        {
            string key = field["first"].AsString;
            key = specialKeyAliases.TryGetValue(key, out string alias)
                ? alias
                : key.Replace("Assets/AddressableResources/", "");
            addressableKeys.Add(key);
        }

        return true;
    }
}
#endif