using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(2, 44, RoarSound1, RoarSound2, RoarSound3, RoarSound4, RoarSound5)]
[RequestBzSounds(BiteEvent, 3, 16, Bite1, Bite2, Bite3)]
[RequestBzSounds(FlinchEvent, 2, 22, Flinch1, Flinch2, Flinch3, Flinch4)]
public class CryptosuchusModifier : BzCreatureModifier
{
    private const string RoarSound1 = "sfx_creature_hiddencroc_callout_01";
    private const string RoarSound2 = "sfx_creature_hiddencroc_callout_02";
    private const string RoarSound3 = "sfx_creature_hiddencroc_callout_03";
    private const string RoarSound4 = "sfx_creature_hiddencroc_callout_04";
    private const string RoarSound5 = "sfx_creature_hiddencroc_callout_05";
    
    private const string BiteEvent = "cryptosuchus_bites";
    private const string Bite1 = "sfx_creature_hiddencroc_bite_01";
    private const string Bite2 = "sfx_creature_hiddencroc_bite_02";
    private const string Bite3 = "sfx_creature_hiddencroc_bite_03";
    
    private const string FlinchEvent = "cryptosuchus_flinch";
    private const string Flinch1 = "sfx_creature_hiddencroc_flinch_01";
    private const string Flinch2 = "sfx_creature_hiddencroc_flinch_02";
    private const string Flinch3 = "sfx_creature_hiddencroc_flinch_03";
    private const string Flinch4 = "sfx_creature_hiddencroc_flinch_04";

    public override string[] ClassIds => new[] { "Cryptosuchus" };
    protected override void ModifyPrefab(GameObject prefab)
    {
        BzCreatureVoice.StartApplyingToCreature(prefab, "call", 15, 21,
                RoarSound1, RoarSound2, RoarSound3, RoarSound4, RoarSound5)
            .WithCallAnimationMatchingSoundIndex()
            .CompleteAndApply();
        
        AddMeleeAttackSound(prefab, BzCreaturesAudio.GetBzCreatureFmodAsset(BiteEvent), 3);
        
        prefab.AddComponent<SoundOnDamage>().sound = BzCreaturesAudio.GetBzCreatureFmodAsset(FlinchEvent);
    }
}