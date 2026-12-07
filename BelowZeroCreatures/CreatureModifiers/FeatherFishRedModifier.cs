using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(FlinchEvent, 1, 8, Flinch1)]
public class FeatherFishRedModifier : BzCreatureModifier
{
    public override string[] ClassIds => new[] { "FeatherFishRed" };
    protected override string HoldAnimationParam => "boomerang";
    
    private const string FlinchEvent = "featherfish_red_flinches";
    private const string Flinch1 = "sfx_creature_featherfish_flinch_01";

    protected override void ModifyPrefab(GameObject prefab)
    {
        var fpModel = prefab.transform.Find("model_FP");
        fpModel.localPosition = new Vector3(0.01f, -0.03f, -0.03f);
        fpModel.localEulerAngles = new Vector3(316.1f, 12.14f, 1);
        foreach (var renderer in prefab.GetComponentsInChildren<Renderer>(true))
        {
            var material = renderer.material;
            material.color = Color.white;
            material.SetFloat("_SpecInt", 2);
            material.SetFloat("_Shininess", 7);
            material.SetFloat("_Fresnel", 0.3f);
        }
        
        prefab.AddComponent<SoundOnDamage>().sound = BzCreaturesAudio.GetBzCreatureFmodAsset(FlinchEvent);
    }
}