using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(FlinchEvent, 3, 17, Flinch1, Flinch2, Flinch3)]
public class PenguinModifier : BzCreatureModifier
{
    public override string[] ClassIds => new[] { "Penguin" };
    
    private const string FlinchEvent = "penguin_flinches";
    private const string Flinch1 = "sfx_creature_penguin_flinch_sea_01";
    private const string Flinch2 = "sfx_creature_penguin_flinch_sea_02";
    private const string Flinch3 = "sfx_creature_penguin_flinch_sea_03";

    protected override void ModifyPrefab(GameObject prefab)
    {
        var animator = prefab.GetComponentInChildren<Animator>();
        prefab.AddComponent<SetAnimationOverrideOnStart>().SetUpBoolValue(animator, "on_surface", false);
        prefab.AddComponent<SetAnimationOverrideOnStart>().SetUpBoolValue(animator, "in_water", true);

        prefab.GetComponentInChildren<AnimateByVelocity>().animationMoveMaxSpeed = 2.5f;

        var randomTriggerAnims = prefab.AddComponent<PlayRandomTriggerAnimations>();
        randomTriggerAnims.animator = animator;
        randomTriggerAnims.minInterval = 3;
        randomTriggerAnims.maxInterval = 9;
        randomTriggerAnims.triggerNames = new[]
        {
            "seal_check",
            "swim_idle",
            "barrell_roll"
        };

        var collisions = prefab.transform.Find("collisions").gameObject;
        var spheres = collisions.GetComponents<SphereCollider>();
        spheres[0].enabled = false;
        spheres[1].enabled = true;
        
        prefab.AddComponent<SoundOnDamage>().sound = BzCreaturesAudio.GetBzCreatureFmodAsset(FlinchEvent);
    }
}