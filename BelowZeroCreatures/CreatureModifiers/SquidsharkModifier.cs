using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using ComponentPortFramework;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(4, 50, RoarSound1, RoarSound2, RoarSound3, RoarSound4, RoarSound5)]
[RequestBzSounds(BiteEvent, 3, 22, Bite1)]
[RequestBzSounds(FlinchEvent, 3, 17, Flinch1, Flinch2, Flinch3)]
public class SquidsharkModifier : BzCreatureModifier
{
    private const string RoarSound1 = "sfx_creature_squidshark_callout_01";
    private const string RoarSound2 = "sfx_creature_squidshark_callout_02";
    private const string RoarSound3 = "sfx_creature_squidshark_callout_03";
    private const string RoarSound4 = "sfx_creature_squidshark_callout_04";
    private const string RoarSound5 = "sfx_creature_squidshark_callout_05";
    
    private const string BiteEvent = "squidshark_bites";
    private const string Bite1 = "sfx_creature_squidshark_bite_01";
    
    private const string FlinchEvent = "squidshark_flinches";
    private const string Flinch1 = "sfx_creature_squidshark_flinch_01";
    private const string Flinch2 = "sfx_creature_squidshark_flinch_02";
    private const string Flinch3 = "sfx_creature_squidshark_flinch_03";

    public override string[] ClassIds => new[] { "SquidShark", "SquidShark_LilyPads" };
    
    protected override void ModifyPrefab(GameObject prefab)
    {
        // attack last target
        var component = prefab.AddComponent<AttackLastTarget>();
        component.evaluatePriority = 0.6f;
        component.swimVelocity = 8;
        component.aggressionThreshold = 0.75f;
        component.minAttackDuration = 3;
        component.maxAttackDuration = 7;
        component.pauseInterval = 7;
        component.rememberTargetTime = 7;
        component.resetAggressionOnTime = true;
        component.lastTarget = prefab.GetComponent<LastTarget>();
        component.minActionCheckInterval = 3;

        // Later, we could make this do proper electrical damage!
        foreach (var onTouchFixer in prefab.GetComponentsInChildren<OnTouchFixer>())
        {
            if (onTouchFixer.gameObject.name == "mouth")
            {
                continue;
            }
            
            // replace or remove electrical damage trigger fixer
            Object.DestroyImmediate(onTouchFixer);
        }
        
        BzCreatureVoice.StartApplyingToCreature(prefab, "call", 13, 18,
                RoarSound1, RoarSound2, RoarSound3, RoarSound4, RoarSound5)
            .WithCallAnimationMatchingSoundIndex()
            .CompleteAndApply();
        
        AddMeleeAttackSound(prefab, BzCreaturesAudio.GetBzCreatureFmodAsset(BiteEvent), 3);
        
        prefab.AddComponent<SoundOnDamage>().sound = BzCreaturesAudio.GetBzCreatureFmodAsset(FlinchEvent);
    }
}