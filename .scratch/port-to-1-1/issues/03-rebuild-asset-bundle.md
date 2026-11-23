# 03: Rebuild the asset bundle in Unity 6000.5.11f1

**What to build:** an asset bundle (Windows and Mac builds) that the 1.1 game loads. It contains:

- the four custom materials: PaperLantern, PaperLanternRed, FactionLogoTorii and HugeToriiMetal;
- six lantern light prefabs, one per lantern, each holding a Spot `Light` with the original's local position, rotation (90,0,0), colour, intensity, range, spot and inner angles, no shadows (values in the inventory).

The paper materials use the kit's `EnvironmentURP` shader graph with a lighting map over the glowing paper, so vanilla illumination drives their glow.

**Blocked by:** None (can start immediately).

**Status:** ready-for-human (needs the Unity editor)

- [ ] Clone current upstream `mechanistry/timberborn-modding` (Unity 6000.5.11f1). Do not use the author's fork at 6000.0.46f1.
- [ ] Recreate the four materials from the original textures on `EnvironmentURP`. Don't ship the original's ripped `Shader Graphs_EnvironmentURP.shader`. Replace vanilla-copied textures (`WIndowsAtlas_*`, `BaseMetal_*`, `FactionLogo*`) with vanilla references where the material allows. Material names must match the mesh slot names exactly.
- [ ] Build the light prefabs. Name them so ticket 04 can reference them as attachments.
- [ ] Resolve the paper lantern's `Default` material slot: rename it to a real material in the mesh, or note that a `Default` material must be provided.
- [ ] Build `_win` and `_mac` bundles with the kit's build menu, and put them where ticket 04 deploys from. Bundles built from the author's assets are not committed while ticket 01 is open.
