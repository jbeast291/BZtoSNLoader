using System.Collections.Generic;
using Nautilus.Assets;

namespace BelowZeroCreatures.CreatureEggs;

internal static class BzEggRegistration
{
    public static void RegisterAll(IEnumerable<PrefabInfo> creatureInfos, List<TechType> techTypeResults, List<BzCreatureEggPrefab> eggPrefabResults)
    {
        var eggPrefabs = new List<BzCreatureEggPrefab>();
        foreach (var creature in creatureInfos)
        {
            foreach (var eggData in BzCreatureEggsData.EggData)
            {
                if (creature.ClassID == eggData.Value.HatchedCreature)
                {
                    var prefab = new BzCreatureEggPrefab(eggData.Key, eggData.Value, creature.TechType);
                    eggPrefabs.Add(prefab);
                    break;
                }
            }
        }
        
        if (eggPrefabs.Count != BzCreatureEggsData.EggData.Count)
            Plugin.Logger.LogWarning($"Found only {eggPrefabs.Count} egg prefabs " +
                                     $"out of {BzCreatureEggsData.EggData.Count} total");

        foreach (var prefab in eggPrefabs)
        {
            prefab.Register();
            techTypeResults.Add(prefab.Info.TechType);
            eggPrefabResults.Add(prefab);
        }
    }
}