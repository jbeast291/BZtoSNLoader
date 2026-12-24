using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BelowZeroCreatures.CreatureEggs;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.StructureLoading;
using BZtoSNLoader;
using ComponentPortFramework;
using Nautilus.Assets;
using Nautilus.Handlers;
using Newtonsoft.Json;
using UnityEngine.U2D;

namespace BelowZeroCreatures;

public static class BzCreatureRegistration
{
    private static Dictionary<string, JsonPrefab> AssetPathsWithComponentData { get; set; }
    private static bool _waitScreenTaskExecuted;

    // TODO: Unload prefabs on quit to main menu?
    public static IEnumerator LoadMod(WaitScreenHandler.WaitScreenTask task)
    {
        if (_waitScreenTaskExecuted)
            yield break;

        _waitScreenTaskExecuted = true;

        task.Status = "Creatures";
        
        LoadComponentExportData();
        CreatureModifiersManager.RegisterCreatureEdits();

        // Register prefabs
        List<TechType> creatureTechTypes = new List<TechType>();
        HashSet<string> classIds = new HashSet<string>();
        List<PrefabInfo> creatureInfos = new List<PrefabInfo>();
        foreach (var asset in AssetPathsWithComponentData)
        {
            var classId = GetBestClassId(asset.Key);

            // Skip Snow Stalkers because they seriously break the game
            if (ShouldSkipClassId(classId))
                continue;

            var info = ModData.GetPrefabInfo(classId);
            creatureInfos.Add(info);
            new BzCreaturePrefab(info
                .WithFolderPath("Below Zero Creatures"), new BZAssetLoader.AssetKey(asset.Key), asset.Value).Register();

            // IGNORE schools of fish in TechTypes list
            if (!classId.EndsWith("School"))
                creatureTechTypes.Add(info.TechType);
            classIds.Add(classId);
        }
        
        List<TechType> allModTechTypes = new List<TechType>(creatureTechTypes); // includes food items!
        CreatureModifiersManager.CheckForInvalidModifiers(classIds);
        
        task.Status = "Food";
        yield return BzFoodRegistration.RegisterFoods(creatureInfos, allModTechTypes);

        task.Status = "Eggs";
        List<BzCreatureEggPrefab> eggPrefabs = new();
        BzEggRegistration.RegisterAll(creatureInfos, allModTechTypes, eggPrefabs);

        task.Status = "Localization";
        RegisterLocalizationForCreatures(creatureTechTypes);

        // Register PDA entries
        LanguageHandler.SetLanguageLine("EncyPath_Lifeforms/Fauna/BelowZero", "Sector Zero");
        foreach (var techType in creatureTechTypes.ToArray())
        {
            string techTypeName = techType.ToString();
            string databankName = ModData.GetDatabankName(techTypeName);
            PDAHandler.AddCustomScannerEntry(techType, 3, false, databankName);
            PDAHandler.AddEncyclopediaEntry(databankName, "Lifeforms/Fauna/BelowZero");
        }
        
        task.Status = "Spawns";

        // Register structures
        StructureRegistrationUtils.RegisterStructures(
            StructureRegistrationUtils.GetStructuresFolderPath(Plugin.Assembly));
        
        // Register spawns
        BzCreatureLootDistribution.LoadAllFromJson(creatureInfos, eggPrefabs.Select(egg => egg.Info));

        task.Status = "Icons";
        
        // Load creature icons
        TaskResult<SpriteAtlas> atlasResult = new TaskResult<SpriteAtlas>();
        yield return BZAssetLoader.LoadAssetAsync(
            new BZAssetLoader.AssetKey("Assets/AddressableResources/Atlases/Items.spriteatlas"), atlasResult);
        var atlas = atlasResult.Get();
        foreach (var techType in allModTechTypes)
        {
            string spriteName = techType.ToString().ToLower();
            var sprite = atlas.GetSprite(spriteName);
            if (sprite != null)
                SpriteHandler.RegisterSprite(techType, sprite);
        }
        
        eggPrefabs.ForEach(egg => egg.SetUndiscoveredIconLate());

        task.Status = "Tech data";
        
        // Set equipment type
        foreach (var techType in creatureTechTypes)
        {
            if (ModData.HoldableCreatures.Contains(techType.ToString()))
                CraftDataHandler.SetEquipmentType(techType, EquipmentType.Hand);
        }
        
        // Load audio
        task.Status = "Audio";
    }

    private static void LoadComponentExportData()
    {
        var resourceName = "BelowZeroCreatures.ComponentDataExport.json";

        using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string result = reader.ReadToEnd();
        AssetPathsWithComponentData = JsonConvert.DeserializeObject<Dictionary<string, JsonPrefab>>(result);
    }

    private static void RegisterLocalizationForCreatures(IEnumerable<TechType> creatureTechTypes)
    {
        List<string> techTypesToRequest = new List<string>();
        foreach (var techType in creatureTechTypes)
        {
            var techTypeName = techType.ToString();
            techTypesToRequest.Add(techTypeName);
            techTypesToRequest.Add("Tooltip_" + techTypeName);
            string databankName = ModData.GetDatabankName(techTypeName);
            techTypesToRequest.Add("Ency_" + databankName);
            techTypesToRequest.Add("EncyDesc_" + databankName);
            
            // COOKED
            if (ModData.CookableCreatures.Contains(techTypeName))
            {
                string cookedName = ModData.FixCookedCreatureTechTypeName(techTypeName);
                techTypesToRequest.Add("Cooked" + cookedName);
                techTypesToRequest.Add("Tooltip_Cooked" + cookedName);
                techTypesToRequest.Add("Cured" + cookedName);
                techTypesToRequest.Add("Tooltip_Cured" + cookedName);
            }
        }

        techTypesToRequest.AddRange(ModLanguageData.MiscLocalizationToRequest);

        foreach (var egg in BzCreatureEggsData.EggData)
        {
            techTypesToRequest.Add(egg.Key);
            techTypesToRequest.Add($"Tooltip_{egg.Key}");
            techTypesToRequest.Add($"{egg.Key}Undiscovered");
            techTypesToRequest.Add($"Tooltip_{egg.Key}Undiscovered");
        }
        
        string[] allStringKeys = techTypesToRequest.ToArray();

        string[] allTranslations =  BZLocalizationLoader.GetLocalization(allStringKeys, true);

        for (int i = 0; i < allStringKeys.Length; i++)
        {
            if (!string.Equals(allStringKeys[i], allTranslations[i]))
                LanguageHandler.SetLanguageLine(allStringKeys[i], allTranslations[i]);
        }

        foreach (var replacement in ModLanguageData.EnglishNameReplacements)
        {
            LanguageHandler.SetLanguageLine(replacement.Key, replacement.Value);
        }
        
        foreach (var pdaLineChange in ModLanguageData.PdaEntryModifications)
        {
            var current = Language.main.Get(pdaLineChange.Key);
            foreach (var replacement in pdaLineChange.Value)
            {
                current = current.Replace(replacement.OriginalPhrase, replacement.ReplacementPhrase);
            }
            LanguageHandler.SetLanguageLine(pdaLineChange.Key, current);
        }
    }

    private static bool ShouldSkipClassId(string classId)
    {
        string toLower = classId.ToLower();
        return toLower.Contains("snowstalker");
    }

    private static string GetBestClassId(string assetPath)
    {
        var fileName = assetPath.Split('/').Last().Split('.').First();
        if (ModData.NameConversions.TryGetValue(fileName, out var converted))
            fileName = converted;
        return fileName;
    }
}