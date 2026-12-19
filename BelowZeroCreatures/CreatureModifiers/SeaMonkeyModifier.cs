using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(1, 14, GimmeSound1, GimmeSound2, GimmeSound3)]
[RequestBzSounds(1, 12, Flinch1)]
public class SeaMonkeyModifier : BzCreatureModifier
{
    private const string GimmeSound1 = "sfx_creature_seamonkey_gimme_01";
    private const string GimmeSound2 = "sfx_creature_seamonkey_gimme_02";
    private const string GimmeSound3 = "sfx_creature_seamonkey_gimme_03";

    private const string Flinch1 = "sfx_creature_seamonkey_flinch_01";

    public override string[] ClassIds => new[] { "SeaMonkey" };

    protected override void ModifyPrefab(GameObject prefab)
    {
        BzCreatureVoice.StartApplyingToCreature(prefab, null, 17, 27,
                GimmeSound1, GimmeSound2, GimmeSound3)
            .CompleteAndApply();

        prefab.AddComponent<SoundOnDamage>().sound = BzCreaturesAudio.GetBzCreatureFmodAsset(Flinch1);
    }
}