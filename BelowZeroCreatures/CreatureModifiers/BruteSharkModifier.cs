using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(2, 24, RoarSound1, RoarSound2, RoarSound3, RoarSound4, RoarSound5)]
[RequestBzSounds(BiteEvent, 2, 15, Bite1)]
public class BruteSharkModifier : BzCreatureModifier
{
    private const string RoarSound1 = "sfx_creature_bruteshark_callout_01";
    private const string RoarSound2 = "sfx_creature_bruteshark_callout_02";
    private const string RoarSound3 = "sfx_creature_bruteshark_callout_03";
    private const string RoarSound4 = "sfx_creature_bruteshark_callout_04";
    private const string RoarSound5 = "sfx_creature_bruteshark_callout_05";
    
    private const string BiteEvent = "bruteshark_bites";
    private const string Bite1 = "sfx_creature_bruteshark_bite_01";

    public override string[] ClassIds => new[] { "BruteShark" };
    protected override void ModifyPrefab(GameObject prefab)
    {
        BzCreatureVoice.StartApplyingToCreature(prefab, "roar", 16, 22,
                RoarSound1, RoarSound2, RoarSound3, RoarSound4, RoarSound5)
            .CompleteAndApply();
        
        AddMeleeAttackSound(prefab, BzCreaturesAudio.GetBzCreatureFmodAsset(BiteEvent), 3);
    }
}