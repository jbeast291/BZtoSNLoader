using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(0.1f, 4.5f, Presence)]
public class JellyfishModifier : BzCreatureModifier
{
    public override string[] ClassIds => new[] {"JellyFish", "JellyFish_small" };

    private const string Presence = "sfx_creature_jellyfish_presence_01";

    protected override void ModifyPrefab(GameObject prefab)
    {
        var emitter = prefab.AddComponent<FMOD_CustomLoopingEmitter>();
        emitter.SetAsset(BzCreaturesAudio.GetBzCreatureFmodAsset(Presence));
        emitter.followParent = true;
        emitter.playOnAwake = true;
    }
}