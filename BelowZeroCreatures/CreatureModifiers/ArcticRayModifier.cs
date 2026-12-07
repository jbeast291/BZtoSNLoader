using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(1, 20, Idle1, Idle2, Idle3, Idle4)]
[RequestBzSounds(1, 10, FlinchSound)]
public class ArcticRayModifier : BzCreatureModifier
{
    public override string[] ClassIds => new[] {"ArcticRay" };

    private const string Idle1 = "sfx_creature_arcticray_idle_01";
    private const string Idle2 = "sfx_creature_arcticray_idle_02";
    private const string Idle3 = "sfx_creature_arcticray_idle_03";
    private const string Idle4 = "sfx_creature_arcticray_idle_04";
    private const string FlinchSound = "sfx_creature_arcticray_flinch_01";

    protected override void ModifyPrefab(GameObject prefab)
    {
        var randomTriggerAnims = prefab.AddComponent<PlayRandomTriggerAnimations>();
        randomTriggerAnims.animator = prefab.GetComponentInChildren<Animator>();
        randomTriggerAnims.minInterval = 14;
        randomTriggerAnims.maxInterval = 20;
        randomTriggerAnims.triggerNames = new[]
        {
            "twist"
        };
        
        BzCreatureVoice.StartApplyingToCreature(prefab, null, 20, 33,
                Idle1, Idle2, Idle3, Idle4)
            .CompleteAndApply();

        prefab.AddComponent<SoundOnDamage>().sound = BzCreaturesAudio.GetBzCreatureFmodAsset(FlinchSound);
    }
}