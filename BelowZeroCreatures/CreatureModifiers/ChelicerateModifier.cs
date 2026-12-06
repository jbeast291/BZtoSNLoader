using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(8, 160, RoarSound1, RoarSound2, RoarSound3, RoarSound4, RoarSound5)]
[RequestBzSounds(3, 23, Swim1, Swim2, Swim3, Swim4, Swim5)]
[RequestBzSounds(BiteEvent, 4, 23, Bite1, Bite2, Bite3)]
[RequestBzSounds(AttackingEvent, 8, 50, Attacking1, Attacking2, Attacking3, Attacking4, Attacking5)]
[RequestBzSounds(8, 50, AttackingStart)]
public class ChelicerateModifier : BzCreatureModifier
{
    private const string RoarSound1 = "sfx_creature_chelicerate_callout_01";
    private const string RoarSound2 = "sfx_creature_chelicerate_callout_02";
    private const string RoarSound3 = "sfx_creature_chelicerate_callout_03";
    private const string RoarSound4 = "sfx_creature_chelicerate_callout_04";
    private const string RoarSound5 = "sfx_creature_chelicerate_callout_05";
    
    private const string Swim1 = "sfx_creature_chelicerate_swim_slow_01";
    private const string Swim2 = "sfx_creature_chelicerate_swim_slow_02";
    private const string Swim3 = "sfx_creature_chelicerate_swim_slow_03";
    private const string Swim4 = "sfx_creature_chelicerate_swim_slow_04";
    private const string Swim5 = "sfx_creature_chelicerate_swim_slow_05";
    
    private const string BiteEvent = "chelicerate_bites";
    private const string Bite1 = "sfx_creature_chelicerate_bite_01";
    private const string Bite2 = "sfx_creature_chelicerate_bite_02";
    private const string Bite3 = "sfx_creature_chelicerate_bite_03";
    
    private const string AttackingStart = "sfx_creature_chelicerate_chase_loop_01";
    private const string AttackingEvent = "chelicerate_attacking";
    private const string Attacking1 = "sfx_creature_chelicerate_chase_os_01";
    private const string Attacking2 = "sfx_creature_chelicerate_chase_os_02";
    private const string Attacking3 = "sfx_creature_chelicerate_chase_os_03";
    private const string Attacking4 = "sfx_creature_chelicerate_chase_os_04";
    private const string Attacking5 = "sfx_creature_chelicerate_chase_os_05";
    
    public override string[] ClassIds => new[] { "Chelicerate" };
    protected override void ModifyPrefab(GameObject prefab)
    {
        var attackCyclops = prefab.AddComponent<AttackCyclops>();
        attackCyclops.aggressPerSecond = 0.4f;
        attackCyclops.attackAggressionThreshold = 0.75f;
        attackCyclops.attackPause = 3;
        attackCyclops.maxDistToLeash = 160;
        attackCyclops.swimVelocity = 25;
        attackCyclops.swimInterval = 0.8f;
        attackCyclops.aggressiveToNoise = new CreatureTrait(0, 0.01f);
        attackCyclops.lastTarget = prefab.EnsureComponent<LastTarget>();
        attackCyclops.evaluatePriority = 0.91f;
        attackCyclops.priorityMultiplier = new AnimationCurve(
            new Keyframe(0, 1),
            new Keyframe(1, 1));

        var headBone = prefab.transform.Find("Shark_Chelicerata_anim/chelicerate_skele/root_skele/head_skele");
        
        BzCreatureVoice.StartApplyingToCreature(prefab, "roar", 13, 18,
            RoarSound1, RoarSound2, RoarSound3, RoarSound4, RoarSound5)
            .WithChildEmitterTransform(headBone)
            .CompleteAndApply();
        
        BzSwimSound.ApplyToCreature(prefab, 1.5f, Swim1, Swim2, Swim3, Swim4, Swim5);

        AddMeleeAttackSound(prefab, BzCreaturesAudio.GetBzCreatureFmodAsset(BiteEvent), 3, headBone);
        
        LoopingAttackSound.ApplyToCreature(prefab, 0.5f, AttackingStart, AttackingEvent, headBone);
    }
}