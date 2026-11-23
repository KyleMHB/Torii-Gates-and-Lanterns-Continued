# 03: Rebuild the asset bundle in Unity 6000.5.11f1

**What to build:** an asset bundle (Windows and Mac builds) that the 1.1 game loads. It contains:

- the four custom materials: PaperLantern, PaperLanternRed, FactionLogoTorii and HugeToriiMetal;
- six lantern light prefabs, one per lantern, each holding a Spot `Light` with the original's local position, rotation (90,0,0), colour, intensity, range, spot and inner angles, no shadows (values in the inventory).

The paper materials use the kit's `EnvironmentURP` shader graph with a lighting map over the glowing paper, so vanilla illumination drives their glow.

**Blocked by:** None (can start immediately).

**Status:** ready-for-human (built and loaded in game; the Mac bundle is untested and an editor look is optional)

- [x] Clone current upstream `mechanistry/timberborn-modding` (Unity 6000.5.11f1). Do not use the author's fork at 6000.0.46f1.
- [x] Recreate the four materials from the original textures on `EnvironmentURP`. Don't ship the original's ripped `Shader Graphs_EnvironmentURP.shader`. ~~Replace vanilla-copied textures (`WIndowsAtlas_*`, `BaseMetal_*`, `FactionLogo*`) with vanilla references where the material allows.~~ Not feasible, see Comments. Material names must match the mesh slot names exactly.
- [x] Build the light prefabs. Name them so ticket 04 can reference them as attachments.
- [x] Resolve the paper lantern's `Default` material slot: rename it to a real material in the mesh, or note that a `Default` material must be provided. It is not a material slot, see Comments.
- [x] Build `_win` and `_mac` bundles ~~with the kit's build menu~~ headless with `tools/build_bundle.py`, and put them where ticket 04 deploys from. Bundles built from the author's assets are not committed while ticket 01 is open.

## Reference paths for ticket 04

Materials, appended to `MaterialCollectionSpec` `Common` (`Materials#append`):

- `CustomMaterial/PaperLantern`
- `CustomMaterial/PaperLanternRed`
- `CustomMaterial/FactionLogoTorii`
- `CustomMaterial/HugeToriiMetal`

Light prefabs, one `TemplateAttachmentsSpec` attachment each, bound with `IlluminatorLightObjectsSpec { AttachmentIds: [<id>] }` as on the vanilla Campfire:

| Lantern | `Prefab` |
| --- | --- |
| Indoor | `Buildings/Decorations/Lantern/Lights/IndoorLanternLight` |
| Street | `Buildings/Decorations/Lantern/Lights/StreetLanternLight` |
| Garden | `Buildings/Decorations/Lantern/Lights/GardenLanternLight` |
| Modern 1 | `Buildings/Decorations/Lantern/Lights/ModernLantern1Light` |
| Modern 2 | `Buildings/Decorations/Lantern/Lights/ModernLantern2Light` |
| Paper | `Buildings/Decorations/Lantern/Lights/PaperLanternLight` |

Use `"Parent": "#Finished"`, `Position` and `Rotation` all 0, `Scale` 1 and `"CreateInstantly": true`. `TemplateAttachments` sets the attached root's local position and rotation from the blueprint, so each prefab's root sits at identity and its `SpotLight` child carries the original's local position and the (90,0,0) rotation. The original parented five lights to `#Finished/Model`, which was at identity under `#Finished`; in 1.1 the timbermesh sits directly on `#Finished`. The paper lantern's light was on `#Finished` too, so it does not sway.

## Comments

- 2026-11-23: The user installed Unity 6000.5.11f1, and an agent built the bundle headless with it. `tools/build_bundle.py` generates a small Unity project from the upstream kit, beside the kit by default, then builds and inspects there. The project has the kit's `ProjectSettings`, `Packages` and `Assets/Rendering`, the game's `Shaders.zip` with its `.meta` GUIDs, the original's 13 material textures with their import settings, and `unity/Editor/ToriiLanternsBundleBuilder.cs`. The kit project itself can't be used headless: its sample mods and `AssetsManagement` scripts need the game's DLLs, and batch mode aborts on their compile errors before `-executeMethod` runs. The kit's importer and mod builder aren't used either. Bundles go to the ignored `unity/Build/AssetBundles/`, and `DeployMod` copies `ToriiLanterns_win` and `_mac` into the deploy folder's `AssetBundles/` when they exist (it never cleans that folder, so they survive later builds). Machine paths are `UnityEditorPath` and `ModdingKitPath` in `Timberborn.local.props`. Verified by the script's `inspect` step, which reloads `ToriiLanterns_win` with `AssetBundle.LoadFromFile` in the editor on Direct3D11. It holds the four materials and six prefabs at the paths above. Each material's shader is `Shader Graphs/EnvironmentURP`, `isSupported` true, with the expected textures in `_MainTex`, `_BumpMap`, `_AmbientOcclusion`, `_LightingMap` (both paper materials) and `_MetallicGlossMap` (HugeToriiMetal). Each prefab's root is at identity, with a `SpotLight` child (Light and UniversalAdditionalLightData) carrying the inventory's position, (90,0,0), colour, intensity, range, angles, no shadows and ForcePixel. `ToriiLanterns_mac` was built, but can't be loaded on Windows. Both bundles (about 4.9 MB each) deployed from a `dotnet build`.
- 2026-11-23: Replacing the vanilla-copied textures with vanilla references isn't feasible. A material in a mod bundle embeds its textures. A blueprint can only reference whole materials, so it can't point one of our material's texture slots at a game texture. The four materials use the original's textures, which keeps them under ticket 01's permission gate like the meshes.
- 2026-11-23: Shader. The materials use the kit's `EnvironmentURP.shadergraph`, extracted outside any `Editor/` folder, so the compiled graph goes into the bundle as `Shader Graphs/EnvironmentURP`. That exact name matters. At load, `VertexColorPrefabOptimizer` rebuilds every material with that shader name on `Shader.Find(name)`, copying only `EnvironmentMaterialProperties` (main, bump, colour mask, AO, metallic and lighting maps, cutout, detail maps, emission, `_Color` as vertex colour). A dangling shader reference would fall back to the error shader and be skipped. `AutoAtlasingPrefabOptimizer` only touches textures listed in `AutoAtlaserSpec`, so ours pass through. The glow needs no keyword. The illuminator drives it through `unity_RendererUserValue` and `_LightingMap`. The graph's only keyword, `BLOOM_ENABLED`, is a global `multi_compile`, so it isn't stripped. The original's `_BumpScale` 2, `_Parallax`, `_ParallaxMap`, `_Glossiness` and `_Cull` were stale Standard/Lit slots that `EnvironmentURP` doesn't declare, so they're dropped. Residual risk for ticket 04's visual check: the bundle adds a second shader named `Shader Graphs/EnvironmentURP`, and `Shader.Find` may return either copy, also for vanilla atlased materials. Both come from the same graph and URP version, which is the normal path for kit-built mods.
- 2026-11-23: The `Default` slot needs no material. Decoding `PaperLantern.Forktails.Model.timbermesh` shows that every submesh uses a real material (`BaseWood_Brown.Folktails`, `Details.Folktails`, `BaseWood_Indigo.IronTeeth`, `PaperLanternRed`). `Default` is the name of a node animation (`NodeAnimation.Name`), not a `Mesh.Material`. `MaterialRepository.GetMaterial` only sees mesh material names, so nothing throws. No `Default` material is shipped, which also avoids the load-time `Material Default is already loaded` clash with any other mod that adds one.
- 2026-11-23: Still pending: the in-game proof through ticket 04's first Dev Tests run (materials resolve, paper glows at night, spot lights light the ground, paper lantern light is red), and an optional look at the materials and lights in the Unity editor by the user. The `_mac` bundle is built but can't be loaded on Windows, so it stays untested (see `TESTING.md`, Not covered).
- 2026-11-23: In-game proof came through tickets 04 and 06. The `_win` bundle loads (after the lowercase-name fix), all six lanterns and both Huge gates use its materials and lights, and the game keeps its own `EnvironmentURP` for vanilla buildings. Still open: the `_mac` bundle is built but untested, and the optional look in the editor.
