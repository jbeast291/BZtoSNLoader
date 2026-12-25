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

    private static GenericGallerySpawner gallerySpawner;

    [ConsoleCommand("bzgal")]
    private static void SpawnBzAsset(string subCommand = "", string filter = "") {
        switch (subCommand) {
            case "alladdr":
                gallerySpawner?.ClearActiveGallery();
                gallerySpawner = new AddressablesGallerySpawner();
                gallerySpawner.SpawnAll(filter);
                ErrorMessage.AddDebug("Spawning every BZ addressable possible (this will take a LONG time)");
                break;
            case "allraw":
                gallerySpawner?.ClearActiveGallery();
                gallerySpawner = new RawAssetGallerySpawner();
                gallerySpawner.SpawnAll(filter);
                ErrorMessage.AddDebug("Spawning every RAW BZ asset (this will take a LONG time)");
                break;
            case "reset": 
                ErrorMessage.AddDebug("Reset gallery");
                gallerySpawner?.ClearActiveGallery();
                break;
            default:
                ErrorMessage.AddDebug(
                    "BtW's Assets Gallery Command Usage:" +
                    "\n<color=yellow>bzgal help</color> Shows this message." +
                    "\n<color=yellow>bzgal reset</color> Clears all spawned assets" +
                    "\n<color=yellow>bzgal alladdr (filter)</color> Spawns all BZ addressable assets (this will take a LONG time)" +
                    "\n<color=yellow>bzgal allraw (filter)</color> Spawns all RAW BZ assets (this will take a LONG time)"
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

    protected override IEnumerator GetPrefab(string key, IOut<GameObject> requestResult) {
        yield return BZAssetLoader.LoadAssetAsync(new(key), requestResult);
    }
}

internal class RawAssetGallerySpawner : GenericGallerySpawner
{
    protected override int totalAssetCount 
        => BZGameData.RawAssetKeyCount();
    protected override IEnumerable<string> keyCollection 
        => BZGameData.IterateRawAssetKeys();

    protected override bool CanSpawnKey(string key) 
        => key.Contains("Texture2D") && (filter.IsNullOrWhiteSpace() || key.Contains(filter));

    protected override IEnumerator GetPrefab(string key, IOut<GameObject> requestResult) {
        TaskResult<Texture2D> textureRequest = new();
        yield return BZAssetLoader.LoadRawAssetAsync(new(key), textureRequest);
        Texture2D texture = textureRequest.value;
        var go = new GameObject(key) {
            name = key
        };

        var spriteRenderer = go.AddComponent<SpriteRenderer>();
        const float SCALE_FACTOR = 150f;
        var rect = new Rect(0f, 0f, texture.width, texture.height);
        var sprite = Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f), SCALE_FACTOR);
        spriteRenderer.sprite = sprite;

        requestResult.Set(go);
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
        activeSpawnLoop = CoroutineHost.StartCoroutine(SpawnAllAsync());
    }

    protected abstract bool CanSpawnKey(string key);

    protected abstract IEnumerator GetPrefab(string key, IOut<GameObject> requestResult);

    private IEnumerator SpawnAllAsync() {
        foreach (string key in keyCollection) {
            currentAssetIdx++;
            if (!CanSpawnKey(key)) continue;
            Plugin.Logger.LogInfo($"Loading... {currentAssetIdx}/{totalAssetCount} | {key}");

            TaskResult<GameObject> requestResult = new();
            yield return GetPrefab(key, requestResult);

            GameObject prefab = requestResult.Get();
            if(prefab == null) continue;

            GameObject bzPrefab = Object.Instantiate(prefab, startPosition + new Vector3(nextX, 0, 0), Quaternion.identity);
            bzPrefab.SetActive(true);
            GalleryAsset galAsset = bzPrefab.AddComponent<GalleryAsset>();
            galAsset.Key = key;
            spawnedGalObjects.Add(galAsset);

            float width = GetSizeOfPrefab(bzPrefab);
            float halfWidth = width * 0.5f;
            bzPrefab.transform.position = startPosition + new Vector3(nextX + halfWidth, 0f, 0f);
            nextX += width;
            cubeSpawnIndicator.transform.position = startPosition + new Vector3(nextX, 0, 0);
        }
    }

    internal void ClearActiveGallery()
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