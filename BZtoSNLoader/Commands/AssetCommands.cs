using System;
using System.Collections;
using System.Collections.Generic;
using BepInEx;
using Nautilus.Commands;
using Nautilus.Utility;
using UnityEngine;
using UWE;
using Object = UnityEngine.Object;

namespace BZtoSNLoader;

internal static class AssetCommands {
    [ConsoleCommand("spawnbz")]
    private static void SpawnBzAsset(string prefabName, int count = 1, float distance = 12) 
        => CoroutineHost.StartCoroutine(SpawnAsync(prefabName, count, distance));

    private static IEnumerator SpawnAsync(string assetPath, int count, float distance) {
        TaskResult<GameObject> requestResult = new();
        yield return BZAssetLoader.LoadAssetAsync(new(assetPath), requestResult);
        GameObject result = requestResult.Get();
        if (result != null) {
            Debug.LogFormat("Spawning {0} {1}", count, distance);
            for (int i = 0; i < count; i++) {
                Utils.CreatePrefab(result, distance, i > 0);
            }
        } else {
            ErrorMessage.AddDebug("Could not find prefab by name: " + assetPath);
        }
    }

    private static readonly AddressablesGallerySpawner AddressablesGallerySpawner = new();

    [ConsoleCommand("bzgal")]
    private static void SpawnBzAsset(string subCommand = "", string filter = "") {
        switch (subCommand) {
            case "alladdr":
                AddressablesGallerySpawner.ResetActiveGallery();
                AddressablesGallerySpawner.SpawnAll(filter);
                ErrorMessage.AddDebug("Spawning every BZ addressable possible (this will take a LONG time)");
                break;
            /*case "allraw":
                ResetActiveGallery();
                activeSpawnLoop = CoroutineHost.StartCoroutine(SpawnAllAsync(filter));
                ErrorMessage.AddDebug("Spawning every BZ asset (this will take a LONG time)");
                break;*/
            case "reset": 
                ErrorMessage.AddDebug("Reset gallery");
                AddressablesGallerySpawner.ResetActiveGallery();
                break;
            default:
                ErrorMessage.AddDebug(
                    "BtW's Assets Gallery Command Usage:" +
                    "\n<color=yellow>bzgal help</color> Shows this message." +
                    "\n<color=yellow>bzgal reset</color> Clears all spawned assets" +
                    "\n<color=yellow>bzgal all (filter)</color> Spawns all BZ assets (this will take a LONG time)"
                );
                break;
        }
    }
}

internal class AddressablesGallerySpawner : GenericGallerySpawner
{
    protected override int totalAssetCount 
        => BZGameData.AddressableKeyCount();
    protected override IEnumerable<string> keyCollection 
        => BZGameData.IterateAddressableKeys();

    protected override bool CanSpawnKey(string key) 
        => key.EndsWith(".prefab") && (filter.IsNullOrWhiteSpace() || key.Contains(filter));

    protected override IEnumerator GetPrefab(string key, TaskResult<GameObject> requestResult) {
        yield return BZAssetLoader.LoadAssetAsync(new(key), requestResult);
    }
}

internal closed class GenericGallerySpawner {
    protected abstract int totalAssetCount { get; }
    protected abstract IEnumerable<string> keyCollection { get; }

    private readonly List<GalleryAsset> spawnedGalObjects = new();
    private Coroutine activeSpawnLoop;
    private GameObject cubeSpawnIndicator;
    protected string filter;
    private int currentAssetIdx = 0;
    private float nextX = 12;
    private Vector3 startPosition;

    internal void SpawnAll(string keyFilter) {
        filter = keyFilter;
        startPosition = Player.main.transform.position;
        CreateCubeSpawnIndicator();
        CoroutineHost.StartCoroutine(SpawnAllAsync());
    }

    protected abstract bool CanSpawnKey(string key);

    protected abstract IEnumerator GetPrefab(string key, TaskResult<GameObject> requestResult);

    private IEnumerator SpawnAllAsync() {
        foreach (string key in keyCollection) {
            if (!CanSpawnKey(key)) continue;
            Plugin.Logger.LogInfo($"Loading... {++currentAssetIdx}/{totalAssetCount} | {key}");

            TaskResult<GameObject> requestResult = new();
            yield return GetPrefab(key, requestResult);

            GameObject prefab = requestResult.Get();
            if(prefab == null) continue;

            GameObject bzPrefab = Object.Instantiate(prefab, startPosition + new Vector3(nextX, 0, 0), Quaternion.identity);
            bzPrefab.SetActive(true);
            GalleryAsset galAsset = bzPrefab.AddComponent<GalleryAsset>();
            galAsset.Key = key;
            spawnedGalObjects.Add(galAsset);

            nextX += GetSizeOfPrefab(bzPrefab);
            cubeSpawnIndicator.transform.position = startPosition + new Vector3(nextX, 0, 0);
        }
    }

    internal void ResetActiveGallery()
    {
        spawnedGalObjects.ForEach(p => Object.Destroy(p.gameObject));
        spawnedGalObjects.Clear();
        if(activeSpawnLoop != null)
        {
            CoroutineHost.StopCoroutine(activeSpawnLoop);
            activeSpawnLoop = null;
        }
    }

    private void CreateCubeSpawnIndicator()
    {
        cubeSpawnIndicator = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cubeSpawnIndicator.name = "BZCubeSpawner";
        Object.DestroyImmediate(cubeSpawnIndicator.GetComponent<BoxCollider>());
        cubeSpawnIndicator.GetComponent<MeshRenderer>().material = MaterialUtils.StasisFieldMaterial;
        GalleryAsset cubeGalAsset = cubeSpawnIndicator.AddComponent<GalleryAsset>();
        spawnedGalObjects.Add(cubeGalAsset);
        cubeSpawnIndicator.SetActive(true);
        cubeSpawnIndicator.transform.localScale = Vector3.one * 5;
    }

    private static float GetSizeOfPrefab(GameObject prefab) {
        Bounds bounds;
        Renderer[] renderers = prefab.GetAllComponentsInChildren<Renderer>();
        if (renderers.Length > 0) {
            bounds = renderers[0].bounds;
            foreach (Renderer renderer in renderers)
            {
                bounds.Encapsulate(renderer.bounds);
            }
        }
        else bounds = new(Vector3.zero, Vector3.zero);

        float maxSize = bounds.size.x;
        return maxSize.Clamp(0, 50);
    }

    private class GalleryAsset() : MonoBehaviour { internal string Key; }
}