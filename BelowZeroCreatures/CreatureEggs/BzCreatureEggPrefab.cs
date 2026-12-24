using System.Collections;
using BZtoSNLoader;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Extensions;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UWE;

namespace BelowZeroCreatures.CreatureEggs;

public sealed class BzCreatureEggPrefab
{
    public PrefabInfo Info { get; }
    private readonly BzCreatureEggData _data;
    private readonly TechType _hatchingCreatureTechType;

    private TechType _undiscoveredTechType;

    public BzCreatureEggPrefab(string eggClassId, BzCreatureEggData data, TechType hatchingCreatureTechType)
    {
        _data = data;
        Info = PrefabInfo.WithTechType(eggClassId)
            .WithFolderPath("Below Zero Creatures/Eggs")
            .WithSizeInInventory(data.Size);
        _hatchingCreatureTechType = hatchingCreatureTechType;
    }

    public void Register()
    {
        SetUndiscoveredEggType();
        var prefab = new CustomPrefab(Info);
        prefab.SetGameObject(GetEggPrefabAysnc);
        var eggGadget = new EggGadget(prefab)
            .SetPickupSound("event:/loot/pickup_egg");
        CraftDataHandler.SetPickupSound(_undiscoveredTechType, "event:/loot/pickup_egg");
        prefab.AddGadget(eggGadget);
        prefab.Register();
        BaseBioReactor.charge[Info.TechType] = 210;
    }

    private void SetUndiscoveredEggType()
    {
        var key = Info.ClassID + "Undiscovered";
        var tooltipKey = "Tooltip_" + key;

        _undiscoveredTechType = EnumHandler.AddEntry<TechType>(key)
            .WithSizeInInventory(_data.Size);

        TooltipFactory.techTypeTooltipStrings.valueToString[_undiscoveredTechType] = tooltipKey;

        // eggs with undiscovered tech types shouldn't be unlocked by default at all, even on creative.
        KnownTechHandler.SetHardLocked(Info.TechType);
    }

    private IEnumerator GetEggPrefabAysnc(IOut<GameObject> result)
    {
        TaskResult<GameObject> modelTask = new();
        yield return BZAssetLoader.LoadAssetAsync(GetPath(), modelTask);
        
        var obj = Object.Instantiate(modelTask.Get());
        obj.SetActive(false);
        obj.EnsureComponent<TechTag>().type = Info.TechType;
        obj.EnsureComponent<PrefabIdentifier>().ClassId = Info.ClassID;
        obj.EnsureComponent<LargeWorldEntity>().cellLevel = _data.CellLevel;

        var skyApplier = obj.EnsureComponent<SkyApplier>();
        skyApplier.anchorSky = Skies.Auto;
        skyApplier.emissiveFromPower = false;
        skyApplier.dynamic = false;
        skyApplier.renderers = obj.GetAllComponentsInChildren<Renderer>();

        obj.EnsureComponent<Pickupable>();

        var rb = obj.EnsureComponent<Rigidbody>();
        rb.mass = _data.Mass;
        rb.isKinematic = !_data.IsNeutrallyBuoyant;
        rb.useGravity = false;

        var wf = obj.EnsureComponent<WorldForces>();
        wf.useRigidbody = rb;
        if (_data.IsNeutrallyBuoyant) wf.underwaterGravity = 0;

        var liveMixin = obj.EnsureComponent<LiveMixin>();
        liveMixin.data = ScriptableObject.CreateInstance<LiveMixinData>();
        liveMixin.data.destroyOnDeath = true;
        liveMixin.data.maxHealth = _data.Mass;
        liveMixin.health = _data.MaxHealth;

        var creatureEgg = obj.EnsureComponent<CreatureEgg>();
        creatureEgg.animator = obj.GetComponentInChildren<Animator>() ?? obj.EnsureComponent<Animator>();
        
        creatureEgg.liveMixin = liveMixin;
        creatureEgg.creatureType = _hatchingCreatureTechType;
        PrefabDatabase.TryGetPrefabFilename(CraftData.GetClassIdForTechType(_hatchingCreatureTechType), out var filename);
        creatureEgg.creaturePrefab = new AssetReferenceGameObject(filename).ForceValid();
        creatureEgg.daysBeforeHatching = _data.HatchingTime;
        creatureEgg.overrideEggType = _undiscoveredTechType;

        PrefabUtils.AddResourceTracker(obj, TechType.GenericEgg);

        obj.EnsureComponent<WaterParkItem>();
        
        MaterialUtils.ApplySNShaders(obj);
        
        result.Set(obj);
    }

    private BZAssetLoader.AssetKey GetPath()
    {
        var fileName = !string.IsNullOrEmpty(_data.AssetPathOverride) ? _data.AssetPathOverride : Info.ClassID;
        return new BZAssetLoader.AssetKey($"WorldEntities/Eggs/Expansion/{fileName}.prefab");
    }

    public void SetUndiscoveredIconLate()
    {
        SpriteHandler.RegisterSprite(_undiscoveredTechType, SpriteManager.Get(Info.TechType));
    }
}