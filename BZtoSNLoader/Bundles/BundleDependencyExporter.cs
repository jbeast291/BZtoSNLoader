#if DEBUG

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using AssetsTools.NET;
using AssetsTools.NET.Extra;
using DependencyDataFormat;
using FModBankParser;
using Newtonsoft.Json;
using ProtoBuf;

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
        Plugin.Logger.LogInfo("Started Dependency Data Dump");
        manager = new();
        manager.LoadClassPackage(Plugin.Assembly.GetManifestResourceStream("BZtoSNLoader.Resources.classdata.tpk"));
        manager.LoadClassDatabaseFromPackage("2019.4.36f1");
        Plugin.Logger.LogInfo("Reading BZ asset bundles. This may take a while");
        BundleDependencyFormat2 data = DumpAllAssetBundleDependencies();
        manager.UnloadAll();
        manager = null;

        Plugin.Logger.LogInfo("Compressing and writing asset bundle data");
        using FileStream exportStream = File.Create(
            Plugin.GetFilePathNextToPlugin("assetPathToBundleDeps.bin")
        );
        using GZipStream gzipStream = new(exportStream, CompressionLevel.Optimal);
        Serializer.Serialize(gzipStream, data);

        Plugin.Logger.LogInfo("Exporting human readable key lists");
        CreateHumanReadable(data);
    }

    private record struct BundleData(string CAB, string[] CABDependencies);

    private static BundleDependencyFormat2 DumpAllAssetBundleDependencies()
    {
        BundleDependencyFormat2 format = new();

        HashSet<BundleData> bundles = new();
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
                        out List<string> addressables,
                        out List<string> assetKeys)
                ) {
                    continue;
                }
                bundles.Add(bundleData);
                foreach (string addressableKey in addressables)
                {
                    if (format.addressableKeyToBundle.TryGetValue(addressableKey, out string bundleName))
                    {
                        if(bundleName == bundleFileInfo.Name) continue;
                        throw new Exception($"Already found: {addressableKey} from {CABToBundle[bundleData.CAB]}");
                    }
                    format.addressableKeyToBundle.Add(addressableKey, bundleFileInfo.Name);
                }
                string bundleNamePrefix = bundleFileInfo.Name.Split('.')[0];
                foreach (string rawKey in assetKeys)
                {
                    format.rawAssetKeyToBundle.Add($"{bundleNamePrefix}-{rawKey}", bundleFileInfo.Name);
                }
            }
        }
        foreach (BundleData bData in bundles)
        {
            List<string> bundleDeps = [];
            bData.CABDependencies.ForEach(cabDep => bundleDeps.Add(CABToBundle[cabDep]));
            format.bundleToDependencies.Add(CABToBundle[bData.CAB], bundleDeps);
        }

        return format;
    }

    private static bool TryGetAssetBundleData(
        AssetsFileInstance aFileInst,
        out BundleData bundleData,
        out List<string> addressableKeys,
        out List<string> assetKeys
    ) {
        List<AssetFileInfo> AssetBundleInfos = aFileInst.file.GetAssetsOfType(AssetClassID.AssetBundle);
        if (AssetBundleInfos.Count != 1)
        {
            bundleData = default;
            addressableKeys = null;
            assetKeys = null;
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

        HashSet<string> existingKeys = new();
        foreach (AssetFileInfo info in aFileInst.file.AssetInfos)
        {
            // This is not an exhaustive list, but it seems reasonable to make these accessible directly
            if ((AssetClassID) info.TypeId is not (
                AssetClassID.Texture2D or
                AssetClassID.Material or 
                AssetClassID.Mesh)
            ) {
                continue;
            }
            AssetTypeValueField baseField = manager.GetBaseField(aFileInst, info);
            AssetTypeValueField nameField = baseField["m_Name"];
            string key = $"{(AssetClassID)info.TypeId}-{nameField.AsString}";
            if (!existingKeys.Add(key)) {
                existingKeys.Add($"{key}_{info.PathId}");
            }
        }
        assetKeys = [..existingKeys];
        return true;
    }

    private static void CreateHumanReadable(BundleDependencyFormat2 data)
    {
        List<string> keys = [..data.addressableKeyToBundle.Keys];
        keys.Sort(StringComparer.Ordinal);
        StringBuilder sb = new();
        sb.AppendLine("======                  ======");
        sb.AppendLine("====== Addressable Keys ======");
        sb.AppendLine("======                  ======");
        foreach (string addressableKey in keys)
        {
            sb.AppendLine(addressableKey);
        }
        File.WriteAllText(
            Plugin.GetFilePathNextToPlugin("BZAddressableKeys.txt"), 
            sb.ToString()
        );

        sb.Clear();
        sb.AppendLine("======                ======");
        sb.AppendLine("====== Raw Asset Keys ======");
        sb.AppendLine("======                ======");
        foreach ((string rawAssetKey, string _) in data.rawAssetKeyToBundle)
        {
            sb.AppendLine(rawAssetKey);
        }
        File.WriteAllText(
            Plugin.GetFilePathNextToPlugin("BZRawAssetKeys.txt"), 
            sb.ToString()
        );
    }
}
#endif