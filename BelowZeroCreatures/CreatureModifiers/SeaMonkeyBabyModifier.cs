using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(1, 14, Flinch1)]
public class SeaMonkeyBabyModifier : BzCreatureModifier
{
    public override string[] ClassIds => new[] { "SeaMonkeyBaby" };
    
    private const string Flinch1 = "sfx_creature_seamonkeybaby_flinch_01";
    
    protected override string HoldAnimationParam => "beacon";

    protected override void ModifyPrefab(GameObject prefab)
    {
        var fpModel = prefab.transform.Find("modelFP");
        fpModel.localPosition = new Vector3(0, 0, 0.12f);
        fpModel.localEulerAngles = new Vector3(15, 0, 0);
        
        prefab.AddComponent<SoundOnDamage>().sound = BzCreaturesAudio.GetBzCreatureFmodAsset(Flinch1);
    }
}