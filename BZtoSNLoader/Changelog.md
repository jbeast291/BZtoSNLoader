# Change log

### Version 1.3.0
- Added support for loading non-addressable assets from BZ bundles. All possible Texture2D, Sprite, and Mesh have unique keys and a new api `BZAssetLoader.LoadRawAssetAsync<>()`
  - Some assets couldn't be accessed as they had no addressable key, and all references the bundle did have were through scripts (which since they are stripped, it was impossible to pull certain assets).
- Added a new command to extract dependency data from within SN1, rather than requiring running a BZ mod.
  - Dependency data is still cached within the `.dll`, but running the command `BZtoSNLoaderGenerateCaches` will export the dependency data required for loading BZ bundles within the plugin folder.
- Overhauled `bzgal` command. The old addressables gallery is migrated to `bzgal alladdr (filter)` and the new raw assets can be viewed with `bzgal allraw (filter)` (though note that this release will only load Texture2D. Meshes are not loaded and displayed by the gallery yet, though they are perfectly loadable with the api)
- Migrated dependency data to use `ProtocolBuffers` for slightly better base compression over json.
- Added XZ compression for dependency data bundled within .dll and AssetTools.net's `classdata.tpk`
  - This sees a significant drop in dll size going from around 15MiB with the new keys, to around 4.6MiB
- Added new dependency on `Lzma.Net` (ILRepacked within the DLL) and its dependency `Microsoft.Bcl.AsyncInterfaces` is packed into the dll and loaded on mod startup.
- Added human-readable key lists for the various key types (Addressables, raw, fmod) as the switch to compressed binaries made the old format unreadable online. These are exported by the aforementioned generate command.
- Fixed static search issues with UnityExplorer. (A dll required by System.Text.Json was somehow missing. It just so happened the way its used never triggered such type load errors aside from reflection over all assemblies)
- Removed `.unity` keys from the addressable loader. This should not cause any breaking changes as these never loaded properly in the first place :(

### Version 1.2.0
- Added the ability to request audio files from BZ. Banks are decoded during the loading screen.
- Embed All Dependencies within mod.
- Resources: System.Buffers, System.Memory, System.IO.Pipelines, System.Numerics.Vectors, System.Text.Encodings, System.Text.Json, System.Threading.Tasks.Extensions, System.ValueTuple
- ILRepack: Fmod5Sharp, FModBankParser, OggVorbisEncoder, NAudio.Core, IndexRange, AssetTools.Net
- Added ThirdPartyLicenses.txt
- Added extensions for registering ReadOnlyMemory<byte> with FMOD
- Updated Nexus Art (Art assets in github repo now)

### Version 1.0.1
-  Removed explicit dependency on Netwonsoft.Json V13. Fixes issues with Thunderkit projects. Does not change anything in game, no need to update unless a mod depends on this version.

### Version 1.0.0
- First Release!

