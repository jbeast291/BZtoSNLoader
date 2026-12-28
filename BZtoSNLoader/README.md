# BZtoSNLoader

BZtoSNLoader is a library mod that provides other mods with the utilities to load Below Zero assets. 
It does **NOT** add anything on its own. Mods that depend on BZtoSNLoader will add Below Zero assets to the world using this library.



## Developer Usage
An command is added to spawn BZ addressables for testing. Try this command to spawn the shadow leviathan prefab:
```c#
  spawnbz WorldEntities/Creatures/Expansion/ShadowLeviathan.prefab
```

Add this mod as a dependency:
```c#
[BepInDependency("com.snmodding.BZtoSNLoader", "1.0.0")] // please use the latest version #, this may be out of date
public class Plugin : BaseUnityPlugin
{ ... }
```

Loading assets from BZ is as simple as getting the addressables path. There are ways to view them when running BZ, but a list of all available can be found here.
Getting a BZ prefab is very similar to requesting a prefab from SN's existing addressables:
```c#
private static IEnumerator SpawnAsync()
{
    const string shadowAddressablesPath = "WorldEntities/Creatures/Expansion/ShadowLeviathan.prefab";
    TaskResult<GameObject> requestResult = new();
    yield return BZAssetLoader.LoadAssetAsync(new(shadowAddressablesPath), requestResult);
    GameObject shadowLeviathanPrefab = requestResult.Get();
}
```
> [!WARNING]
> When a BZ prefab is loaded, all MonoBehavior scripts on the Prefab will have been stripped (to prevent load errors).
> So the Unity Animator, Mesh, and Colliders will still exist in the hierarchy, but any creature behavior/custom scripts are gone.

## License

Copyright © 2026 Jbeast291 & Kallie23

This program is free software: you can redistribute it and/or modify it under the terms of version
3 of the GNU Affero General Public License as published by the Free Software Foundation.

This program is distributed in the hope that it will be useful, but WITHOUT ANY WARRANTY; without
even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the GNU Affero
General Public License for more details.

You should have received a copy of the GNU Affero General Public License along with this program.
If not, see <https://www.gnu.org/licenses>.

Additional permission under GNU AGPL version 3 section 7

If you modify this Program, or any covered work, by linking or combining it with Subnautica (or a
modified version of that program), containing parts covered by the terms of its license, the
licensors of this Program grant you additional permission to convey the resulting work.

> [!NOTE]  
> This library does not redistribute Subnautica: Below Zero's assets. It loads the requested assets directly from Below Zero's files, meaning you Must own a copy of BZ to use this mod (and any that depend on it). Unknown Worlds has given permission to load assets from one game to another under the condition that no assets are redistributed. This project is not affiliated with Unknown Worlds.
