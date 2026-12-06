using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

// [RequestBzSounds(60, Chitter1, Chitter2, Chitter3, Chitter4, Chitter5, Chitter6)]
[RequestBzSounds(7, 100, Callout1, Callout2, Callout3, Callout4, Callout5)]
[RequestBzSounds(BiteEvent, 5, 30, BiteSound)]
[RequestBzSounds(1, 15, Swim1, Swim2, Swim3, Swim4, Swim5)]
public class ShadowLeviathanModifier : BzCreatureModifier
{
    /*
    private const string Chitter1 = "sfx_creature_shadowleviathan_chitter_01";
    private const string Chitter2 = "sfx_creature_shadowleviathan_chitter_02";
    private const string Chitter3 = "sfx_creature_shadowleviathan_chitter_03";
    private const string Chitter4 = "sfx_creature_shadowleviathan_chitter_04";
    private const string Chitter5 = "sfx_creature_shadowleviathan_chitter_05";
    private const string Chitter6 = "sfx_creature_shadowleviathan_chitter_06";
    */

    private const string Callout1 = "sfx_creature_shadowleviathan_callout_01";
    private const string Callout2 = "sfx_creature_shadowleviathan_callout_02";
    private const string Callout3 = "sfx_creature_shadowleviathan_callout_03";
    private const string Callout4 = "sfx_creature_shadowleviathan_callout_04";
    private const string Callout5 = "sfx_creature_shadowleviathan_callout_05";

    private const string BiteEvent = "shadow_leviathan_bites";
    private const string BiteSound = "sfx_creature_shadowleviathan_attack_01";
    
    private const string Swim1 = "sfx_creature_shadowleviathan_swimfast_01";
    private const string Swim2 = "sfx_creature_shadowleviathan_swimfast_02";
    private const string Swim3 = "sfx_creature_shadowleviathan_swimfast_03";
    private const string Swim4 = "sfx_creature_shadowleviathan_swimfast_04";
    private const string Swim5 = "sfx_creature_shadowleviathan_swimfast_05";

    
    public override string[] ClassIds => new[] { "ShadowLeviathan" };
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

        var headBone = prefab.transform.Find("Shadow_Leviathan_anim/shadowLevi_skele_jnts/Spine_1/Head/MouthTrigger");
        
        // NEVER call the 'roar' animator param, this bricks the shadow leviathan
        BzCreatureVoice.StartApplyingToCreature(prefab, "call", 20, 24,
            //Chitter1, Chitter2, Chitter3, Chitter4, Chitter5, Chitter6)
            Callout1, Callout2, Callout3, Callout4, Callout5)
            .WithCallAnimationMatchingSoundIndex()
            .WithChildEmitterTransform(headBone)
            .CompleteAndApply();
        
        BzSwimSound.ApplyToCreature(prefab, 1, Swim1, Swim2, Swim3, Swim4, Swim5);
        
        AddMeleeAttackSound(prefab, BzCreaturesAudio.GetBzCreatureFmodAsset(BiteEvent), 3, headBone);
    }
}