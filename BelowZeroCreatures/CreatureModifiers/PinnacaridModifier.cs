using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(0.5f, 9, Call1, Call2, Call3, Call4, Call5)]
[RequestBzSounds(FlinchEvent, 0.5f, 8, Flinch1, Flinch2, Flinch3)]
public class PinnacaridModifier : BzCreatureModifier
{
    private const string Call1 = "sfx_creature_pinnacarid_callout_01";
    private const string Call2 = "sfx_creature_pinnacarid_callout_02";
    private const string Call3 = "sfx_creature_pinnacarid_callout_03";
    private const string Call4 = "sfx_creature_pinnacarid_callout_04";
    private const string Call5 = "sfx_creature_pinnacarid_callout_05";
    
    private const string FlinchEvent = "pinnacarid_flinch";
    private const string Flinch1 = "sfx_creature_pinnacarid_flinch_swim_01";
    private const string Flinch2 = "sfx_creature_pinnacarid_flinch_swim_02";
    private const string Flinch3 = "sfx_creature_pinnacarid_flinch_swim_03";

    public override string[] ClassIds => new[] { "Pinnacarid" };

    protected override void ModifyPrefab(GameObject prefab)
    {
        var animator = prefab.GetComponentInChildren<Animator>();
        
        var animations = prefab.AddComponent<PinnacaridAnimations>();
        animations.animator = animator;
        animations.tracker = prefab.GetComponent<OnSurfaceTracker>();
        prefab.AddComponent<FreezeRigidbodyWhenFar>().freezeDist = 43;
        
        BzCreatureVoice.StartApplyingToCreature(prefab, "call", 12, 18,
                Call1, Call2, Call3, Call4, Call5)
            .WithCallAnimationMatchingSoundIndex()
            .CompleteAndApply();
        
        prefab.AddComponent<SoundOnDamage>().sound = BzCreaturesAudio.GetBzCreatureFmodAsset(FlinchEvent);
    }
}