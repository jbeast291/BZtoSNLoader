using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(0.5f, 8, Call1, Call2, Call3, Call4, Call5)]
public class PinnacaridModifier : BzCreatureModifier
{
    private const string Call1 = "sfx_creature_pinnacarid_callout_01";
    private const string Call2 = "sfx_creature_pinnacarid_callout_02";
    private const string Call3 = "sfx_creature_pinnacarid_callout_03";
    private const string Call4 = "sfx_creature_pinnacarid_callout_04";
    private const string Call5 = "sfx_creature_pinnacarid_callout_05";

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
    }
}