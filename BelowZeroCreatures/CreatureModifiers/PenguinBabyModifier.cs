using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(FlinchEvent, 1, 14, Flinch1, Flinch2, Flinch3, Flinch4)]
[RequestBzSounds(1, 10, Shudder1, Shudder2, Shudder3, Call1, Call2)]
public class PenguinBabyModifier : BzCreatureModifier
{
    public override string[] ClassIds => new[] { "PenguinBaby" };
    protected override string HoldAnimationParam => "beacon";
    
    private const string FlinchEvent = "babypenguin_flinches";
    private const string Flinch1 = "sfx_creature_babypenguin_flinch_swim_01";
    private const string Flinch2 = "sfx_creature_babypenguin_flinch_swim_02";
    private const string Flinch3 = "sfx_creature_babypenguin_flinch_swim_03";
    private const string Flinch4 = "sfx_creature_babypenguin_flinch_swim_04";

    private const string Shudder1 = "sfx_creature_babypenguin_shudder_01";
    private const string Shudder2 = "sfx_creature_babypenguin_shudder_02";
    private const string Shudder3 = "sfx_creature_babypenguin_shudder_03";
    private const string Call1 = "sfx_creature_babypenguin_call_01";
    private const string Call2 = "sfx_creature_babypenguin_call_02";

    protected override void ModifyPrefab(GameObject prefab)
    {
        var fpModel = prefab.transform.Find("model_fp");
        fpModel.localPosition = new Vector3(0, -0.118f, -0.1f);
        fpModel.localEulerAngles = new Vector3(17, 0, 0);
        
        prefab.AddComponent<SoundOnDamage>().sound = BzCreaturesAudio.GetBzCreatureFmodAsset(FlinchEvent);
        
        BzCreatureVoice.StartApplyingToCreature(prefab, null, 16, 19,
                Shudder1, Shudder2, Shudder3, Call1, Call2)
            .CompleteAndApply();
    }
}