using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using UnityEngine;
using UnityEngine.AddressableAssets;


namespace BZtoSNLoader;

/// <summary>
/// The primary API for loading Below Zero assets by their addressable paths.
/// </summary>
public static class BZAssetLoader {
    /// <summary>
    /// Holds a path to an Addressable asset. You can find a list of valid paths here:
    /// https://raw.githubusercontent.com/jbeast291/BZtoSNLoader/refs/heads/master/Docs/BZAddressableKeys.txt
    /// <br/> or run the command <c>BZtoSNLoaderGenerateCaches</c> in game to generate this file in the plugin folder
    /// </summary>
    /// <param name="Path">The full path including the file extension.</param>
    /// <example><c>WorldEntities/Alterra/AbandonedBases/AlterraBase2/Alterra_Base_2.prefab</c></example>
    public readonly record struct AssetKey(string Path);

    /// <summary>
    /// Asynchronously loads the given asset by its path and outputs the loaded asset to the given <paramref name="result"/> object.
    /// </summary>
    /// <remarks>
    /// This method handles automatic loading of dependencies. However, it does not handle the unloading of assets when they become unused.
    /// </remarks>
    /// <param name="asset">The path of the addressable asset.</param>
    /// <param name="result">The interface used to output the result. See <see cref="TaskResult{T}"/>.</param>
    /// <typeparam name="T">The type of asset to load. Many Unity types are supported such as <c>GameObject</c>,
    /// <c>Sprite</c>, <c>Texture2D</c>, etc.</typeparam>
    /// <exception cref="Exception">This method throws an exception if 1) the Below Zero installation was not found or 2)
    /// the asset does not exist in any bundle.</exception>
    /// <example>The following example code loads the Arctic Peeper prefab and stores the result in the variable named 'prefab'. It must be executed in a coroutine.<code>
    /// TaskResult&lt;GameObject&gt; result = new TaskResult&lt;GameObject&gt;();
    /// yield return LoadAssetAsync(new AddressablesAssetPath("WorldEntities/Creatures/Expansion/ArcticPeeper.prefab"), result);
    /// GameObject prefab = result.Get();
    /// </code></example>
    public static IEnumerator LoadAssetAsync<T>(AssetKey asset, IOut<T> result) where T : UnityEngine.Object {
        BZGameData.ThrowIfNotFound();

        TaskResult<AssetBundle> bundleRequest = new();
        BZGameData.GetBundlesFor(asset, out string mainBundle, out List<string> dependencies);
        yield return LoadBundleWithDependencies(mainBundle, dependencies, bundleRequest);
        AssetBundle bundle = bundleRequest.Get();

        int index = -1;
        string assetName = Path.GetFileName(asset.Path);
        string[] allAssetsInBundle = bundle.GetAllAssetNames();
        for (int i = 0; i < allAssetsInBundle.Length; i++) {
            if (Path.GetFileName(allAssetsInBundle[i]) != assetName) continue;

            index = i;
            break;
        }

        if (index == -1) {
            throw new Exception($"Asset: {assetName} not present within requested asset bundle for {asset}");
        }

        result.Set((T)bundle.LoadAsset(allAssetsInBundle[index]));
    }

    /// <summary>
    /// Holds a path to an Addressable asset. A list of valid paths can be found here:
    /// https://raw.githubusercontent.com/jbeast291/BZtoSNLoader/refs/heads/master/Docs/BZRawAssetKeys.txt
    /// <br/> or run the command <c>BZtoSNLoaderGenerateCaches</c> in game to generate this file in the plugin folder
    /// </summary>
    /// <param name="Key">The full raw asset path. Should contain 3 sections delimited by <c>::</c></param>
    /// <example><c>airbladder::Texture2D::air_bladder_spec</c></example>
    public readonly record struct RawAssetKey(string Key);

    /// <summary>
    /// Asynchronously loads the given asset by its raw key and outputs the loaded asset to the given <paramref name="result"/> object.
    /// This is different from addressable loading as only <see cref="Texture2D"/>, <see cref="Sprite"/>, and <see cref="Mesh"/> can be loaded.
    /// </summary>
    /// <param name="rawAsset">The key of the raw asset.</param>
    /// <param name="result">The interface used to output the result. See <see cref="TaskResult{T}"/>.</param>
    /// <typeparam name="T">The type of asset to load. The type must match with the type of the requested asset key</typeparam>
    /// <exception cref="Exception">This method throws an exception if 1) the Below Zero installation was not found, 2)
    /// the asset does not exist in any bundle or 3) the requested asset key is not the same type as the parameter.</exception>
    public static IEnumerator LoadRawAssetAsync<T>(RawAssetKey rawAsset, IOut<T> result) where T : UnityEngine.Object {
        BZGameData.ThrowIfNotFound();

        TaskResult<AssetBundle> bundleRequest = new();
        BZGameData.GetBundlesFor(rawAsset, out string mainBundle, out List<string> dependencies);
        yield return LoadBundleWithDependencies(mainBundle, dependencies, bundleRequest);

        AssetBundle bundle = bundleRequest.Get();

        int index = -1;
        string[] rawAssetParts = rawAsset.Key.Split(["::"], StringSplitOptions.None);
        if (rawAssetParts[1] != typeof(T).Name) {
            throw new Exception($"Desired type({typeof(T).Name}) does not match the given RawAsset key type ({rawAssetParts[1]})");
        }
        string typedAssetName = $"{rawAssetParts[1]}::{rawAssetParts[2]}";
        string[] allAssetsInBundle = bundle.GetAllAssetNames();
        for (int i = 0; i < allAssetsInBundle.Length; i++) {
            if (allAssetsInBundle[i] != typedAssetName) continue;
            index = i;
            break;
        }

        if (index == -1) {
            throw new Exception($"Asset: {typedAssetName} not present within requested asset bundle for {rawAsset}");
        }

        result.Set((T)bundle.LoadAsset(allAssetsInBundle[index]));
    }

    private static IEnumerator LoadBundleWithDependencies(string mainBundle, IEnumerable<string> dependencies, IOut<AssetBundle> assetBundle)
    {
        if (dependencies != null) {
            foreach (string t in dependencies) {
                string bundlePath = BZGameData.PathToBelowZeroBundle(t);
                if (!File.Exists(bundlePath)) {
                    throw new($"Required Dependency at: \"{bundlePath}\" not found!");
                }

                TaskResult<AssetBundle> dependencyRequest = new();
                yield return ManagedBundleLoader.RequestBundleAndAddUser(new(bundlePath), dependencyRequest);
                if (dependencyRequest.value == null) {
                    Plugin.Logger.LogError($"Dependency {bundlePath} returned null!");
                }
            }
        }

        string mainBundleWithAsset = BZGameData.PathToBelowZeroBundle(mainBundle);
        yield return ManagedBundleLoader.RequestBundleAndAddUser(new(mainBundleWithAsset), assetBundle);
    }
}