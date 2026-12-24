using System;
using System.Collections.Generic;
using Nautilus.Assets;
using Nautilus.Handlers;

namespace BelowZeroCreatures;

internal static class ModData
{
    public static TechType JellyfishTechType { get; } = EnumHandler.AddEntry<TechType>("Jellyfish");
    public static TechType SquidSharkTechType { get; } = EnumHandler.AddEntry<TechType>("SquidShark");

    public static readonly Dictionary<string, string> NameConversions = new(StringComparer.OrdinalIgnoreCase)
    {
        { "Chelicerata", "Chelicerate" },
        { "Vent_garden_standing", "LargeVentGarden" },
        { "VentGardenSmall", "SmallVentGarden" },
        { "TitanHoleFish", "TitanHolefish" }
    };

    public static readonly HashSet<string> HoldableCreatures = new(StringComparer.OrdinalIgnoreCase)
    {
        "ArcticPeeper", "ArrowRay", "DiscusFish", "FeatherFish", "FeatherFishRed", "NootFish", "SpinnerFish",
        "Triops", "PenguinBaby", "SeaMonkeyBaby", "Symbiote"
    };

    public static readonly HashSet<string> CookableCreatures = new(StringComparer.OrdinalIgnoreCase)
    {
        "ArcticPeeper", "ArrowRay", "DiscusFish", "FeatherFish", "FeatherFishRed", "NootFish", "SpinnerFish", "Triops",
        "Symbiote"
    };

    public static string GetDatabankName(string techTypeString)
    {
        return techTypeString switch
        {
            "TrivalveBlue" => "TrivalveB",
            "TrivalveYellow" => "TrivalveA",
            "LargeVentGarden" => "VentGarden",
            _ => techTypeString
        };
    }

    public static PrefabInfo GetPrefabInfo(string classId)
    {
        if (classId == "RockPuncher")
        {
            return new PrefabInfo("RockPuncher", "RockPuncherPrefab", TechType.RockPuncher);
        }

        if (classId.Contains("SquidShark"))
        {
            return new PrefabInfo(classId, classId + "Prefab", ModData.SquidSharkTechType);
        }

        if (classId.Contains("JellyFish"))
        {
            return new PrefabInfo(classId, classId + "Prefab", ModData.JellyfishTechType);
        }

        return PrefabInfo.WithTechType(classId);
    }

    public static string FixCookedCreatureAssetPath(string classId)
    {
        if (classId == "SpinnerFish") return "Spinnerfish";
        if (classId == "NootFish") return "Nootfish";
        return classId;
    }

    public static string FixCookedCreatureTechTypeName(string classId)
    {
        if (classId == "SpinnerFish") return "Spinnerfish";
        return classId;
    }

    public static EdibleData GetEdibleDataForCookedFish(string classId, bool cured)
    {
        var baseEdibleData = GetEdibleDataByClassId(classId);
        if (cured) return new EdibleData(baseEdibleData.Food, -2);
        return baseEdibleData;
    }

    private static EdibleData GetEdibleDataByClassId(string classId)
    {
        if (classId == "Triops") return new EdibleData(13, 5);
        if (classId == "ArrowRay") return new EdibleData(13, 5);
        if (classId == "ArcticPeeper") return new EdibleData(32, 5);
        if (classId == "DiscusFish") return new EdibleData(18, 10);
        return new EdibleData(23, 3);
    }

    public struct EdibleData
    {
        public float Food { get; }
        public float Water { get; }

        public EdibleData(float food, float water)
        {
            Food = food;
            Water = water;
        }
    }

    public static readonly Dictionary<string, CreatureDataEntry> CreatureData = new(StringComparer.OrdinalIgnoreCase)
    {
        // SMALL FISH
        { "ArrowRay", new(BehaviourType.SmallFish, LargeWorldEntity.CellLevel.Near, 30, 315) },
        { "FeatherFish", new(BehaviourType.SmallFish, LargeWorldEntity.CellLevel.Near, 30, 210) },
        { "FeatherFishRed", new(BehaviourType.SmallFish, LargeWorldEntity.CellLevel.Near, 30, 245) },
        { "ArcticPeeper", new(BehaviourType.SmallFish, LargeWorldEntity.CellLevel.Near, 30, 350) },
        { "SpinnerFish", new(BehaviourType.SmallFish, LargeWorldEntity.CellLevel.Near, 30, 280) },
        { "Symbiote", new(BehaviourType.SmallFish, LargeWorldEntity.CellLevel.Near, 30, 210) },
        { "Triops", new(BehaviourType.SmallFish, LargeWorldEntity.CellLevel.Near, 30, 350) },
        { "SeaMonkeyBaby", new(BehaviourType.SmallFish, LargeWorldEntity.CellLevel.Near, 100, 140) },
        { "DiscusFish", new(BehaviourType.SmallFish, LargeWorldEntity.CellLevel.Near, 20, 280) },
        // MEDIUM FISH
        { "Penguin", new(BehaviourType.MediumFish, LargeWorldEntity.CellLevel.Medium, 50, 560) },
        { "PenguinBaby", new(BehaviourType.MediumFish, LargeWorldEntity.CellLevel.Medium, 50, 210) },
        { "Pinnacarid", new(BehaviourType.MediumFish, LargeWorldEntity.CellLevel.Near, 100, 420) },
        { "ArcticRay", new(BehaviourType.MediumFish, LargeWorldEntity.CellLevel.Medium, 100, 420) },
        { "TrivalveBlue", new(BehaviourType.MediumFish, LargeWorldEntity.CellLevel.Medium, 500, -1) },
        { "TrivalveYellow", new(BehaviourType.MediumFish, LargeWorldEntity.CellLevel.Medium, 500, -1) },
        { "SeaMonkey", new(BehaviourType.MediumFish, LargeWorldEntity.CellLevel.Medium, 300, 560) },
        { "NootFish", new(BehaviourType.MediumFish, LargeWorldEntity.CellLevel.Near, 100, 315) },
        { "Brinewing", new(BehaviourType.MediumFish, LargeWorldEntity.CellLevel.Near, 100, 280) },
        { "LilyPaddler", new(BehaviourType.MediumFish, LargeWorldEntity.CellLevel.Medium, 100, 560) },
        // CRABS
        { "RockPuncher", new(BehaviourType.Crab, LargeWorldEntity.CellLevel.Near, 200, 700) },
        // SHARKS
        { "BruteShark", new(BehaviourType.Shark, LargeWorldEntity.CellLevel.Medium, 200, 630) },
        { "SquidShark", new(BehaviourType.Shark, LargeWorldEntity.CellLevel.Medium, 1000, 700) },
        { "SquidShark_LilyPads", new(BehaviourType.Shark, LargeWorldEntity.CellLevel.Medium, 1000, 700) },
        { "Cryptosuchus", new(BehaviourType.Shark, LargeWorldEntity.CellLevel.Medium, 200, 700) },
        { "SnowStalker", new(BehaviourType.Shark, LargeWorldEntity.CellLevel.Medium, 200, -1) },
        { "SnowStalkerBaby", new(BehaviourType.Shark, LargeWorldEntity.CellLevel.Medium, 200, -1) },
        // WHALES
        { "GlowWhale", new(BehaviourType.Whale, LargeWorldEntity.CellLevel.Far, 10000, 840) },
        { "TitanHolefish", new(BehaviourType.Whale, LargeWorldEntity.CellLevel.Medium, 2000, 770) },
        { "Jellyfish", new(BehaviourType.Whale, LargeWorldEntity.CellLevel.Medium, 200, 630) },
        // TRUE LEVIATHANS
        { "Chelicerate", new(BehaviourType.Leviathan, LargeWorldEntity.CellLevel.VeryFar, 5000, -1) },
        { "ShadowLeviathan", new(BehaviourType.Leviathan, LargeWorldEntity.CellLevel.VeryFar, 5000, -1) },
        // SCHOOLS
        { "ArrowRay_School", new(BehaviourType.MediumFish, LargeWorldEntity.CellLevel.Medium, 100, -1) },
        { "FeatherFishRed_School", new(BehaviourType.MediumFish, LargeWorldEntity.CellLevel.Medium, 100, -1) },
        { "FeatherFish_School", new(BehaviourType.MediumFish, LargeWorldEntity.CellLevel.Medium, 100, -1) },
        // FAKE LEVIATHANS (health doesn't apply)
        { "SmallVentGarden", new(BehaviourType.Leviathan, LargeWorldEntity.CellLevel.VeryFar, float.MaxValue, -1) },
        { "LargeVentGarden", new(BehaviourType.Leviathan, LargeWorldEntity.CellLevel.VeryFar, float.MaxValue, -1) }
    };

    public class CreatureDataEntry
    {
        public BehaviourType BehaviourType { get; }
        public LargeWorldEntity.CellLevel CellLevel { get; }
        public float MaxHealth { get; }
        public float BioreactorCharge { get; }

        public CreatureDataEntry(
            BehaviourType behaviourType,
            LargeWorldEntity.CellLevel cellLevel,
            float maxHealth,
            float bioreactorCharge)
        {
            BehaviourType = behaviourType;
            CellLevel = cellLevel;
            MaxHealth = maxHealth;
            BioreactorCharge = bioreactorCharge;
        }
    }
}