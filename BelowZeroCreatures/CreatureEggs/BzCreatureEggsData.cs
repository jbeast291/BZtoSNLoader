using System.Collections.Generic;

namespace BelowZeroCreatures.CreatureEggs;

internal static class BzCreatureEggsData
{
    public static Dictionary<string, BzCreatureEggData> EggData { get; } = new()
    {
        {
            "ArcticRayEgg", new BzCreatureEggData("ArcticRay", new Vector2int(1, 1), 0.09f, 0.25f, 0.6f)
        },
        {
            "BrinewingEgg", new BzCreatureEggData("Brinewing", new Vector2int(1, 1), 0.1f, 0.6f, 1f)
        },
        {
            "BruteSharkEgg", new BzCreatureEggData("BruteShark", new Vector2int(2, 2), 0.03f, 0.15f, 0.4f)
        },
        {
            "GlowWhaleEgg", new BzCreatureEggData("GlowWhale", new Vector2int(3, 3), 0.01f, 0.08f, 0.3f)
            {
                AssetPathOverride = "GlowwhaleEgg"
            }
        },
        {
            "CryptosuchusEgg", new BzCreatureEggData("Cryptosuchus", new Vector2int(2, 2), 0.03f, 0.15f, 0.4f)
            {
                AssetPathOverride = "HiddenCrocEgg"
            }
        },
        {
            "JellyfishEgg", new BzCreatureEggData("JellyFish_small", new Vector2int(1, 2), 0.02f, 0.12f, 0.4f)
            {
                IsNeutrallyBuoyant = true,
                UseCreatureSpawnSlots = true
            }
        },
        {
            "LilyPaddlerEgg", new BzCreatureEggData("LilyPaddler", new Vector2int(1, 1), 0.08f, 0.2f, 0.7f)
        },
        {
            "PenguinEgg", new BzCreatureEggData("PenguinBaby", new Vector2int(1, 1), 0.4f, 0.6f, 1f)
            {
                AdultCreatureClassId = "Penguin",
                AdultWaterParkParameters = (0.35f, 0.4f, 0.8f)
            }
        },
        {
            "PinnacaridEgg", new BzCreatureEggData("Pinnacarid", new Vector2int(1, 1), 0.1f, 0.4f, 0.8f)
        },
        {
            "RockPuncherEgg", new BzCreatureEggData("RockPuncher", new Vector2int(2, 2), 0.08f, 0.2f, 0.5f)
            {
                AssetPathOverride = "RockpuncherEgg"
            }
        },
        {
            "SeaMonkeyEgg", new BzCreatureEggData("SeaMonkeyBaby", new Vector2int(1, 1), 0.6f, 0.9f, 1f)
            {
                AdultCreatureClassId = "SeaMonkey",
                AdultWaterParkParameters = (0.3f, 0.5f, 0.9f)
            }
        },
        {
            "SquidSharkEgg", new BzCreatureEggData("SquidShark_LilyPads", new Vector2int(2, 2), 0.02f, 0.12f, 0.4f)
        },
        {
            "TitanHolefishEgg", new BzCreatureEggData("TitanHolefish", new Vector2int(2, 2), 0.09f, 0.25f, 0.75f)
            {
                IsNeutrallyBuoyant = true,
                UseCreatureSpawnSlots = true
            }
        },
        {
            "TrivalveBlueEgg", new BzCreatureEggData("TrivalveBlue", new Vector2int(1, 1), 0.4f, 0.7f, 1)
        },
        {
            "TrivalveYellowEgg", new BzCreatureEggData("TrivalveYellow", new Vector2int(1, 1), 0.4f, 0.7f, 1)
        }
    };

    public static bool TryGetEggDataForCreature(string creatureClassId, out string eggClassId, out BzCreatureEggData data, out bool isAdult)
    {
        foreach (var entry in EggData)
        {
            if (entry.Value.HatchedCreature == creatureClassId)
            {
                eggClassId = entry.Key;
                data = entry.Value;
                isAdult = false;
                return true;
            }
            if (entry.Value.AdultCreatureClassId == creatureClassId)
            {
                eggClassId = entry.Key;
                data = entry.Value;
                isAdult = true;
                return true;
            }
        }

        eggClassId = null;
        data = null;
        isAdult = false;
        return false;
    }
}