# Changelog

<!-- Agent read route: read only the newest relevant release; locate older versions by searching `^## ` headings. -->

## 2026-11-23

### Internal

- Moved all 13 buildings into the vanilla Decoration group, after the vanilla decorations, and removed the Lanterns and Torii Gates groups from the bottom bar.
- Licensed the port under GPLv3, the original mod's license, and drafted the Workshop page.
- Added the Workshop thumbnail, gallery images and GIFs, captured in game by a new showcase batch.
- Fixed the paper lantern lighting about half a second early in the nightfall wave when the game reached nightfall at high speed.
- Lanterns now light in a wave at nightfall, starting from the far corner of the map, and each fades in over a second. At dawn they go out one by one within the first five seconds. A lantern finished or loaded at night lights straight away. Added in-game cases for both factions.
- Added wind sway to the paper lantern's four hanging lanterns, with the original's gentler values. Its light stays still. The in-game cases now check both swaying buildings at two rotations.
- Added the two Huge torii gates, wooden and metal, with their own construction models. They raise the Great torii need within 35 and 25 tiles, and both factions can build them. Added in-game cases for both factions.
- Added the Indoor, Street, Garden, Modern 2 and Paper lanterns for both factions. All six lanterns now cast their original downward spot light at night, red for the paper lantern. Added in-game cases for both factions.
- Fixed a crash on load: the asset bundles now keep Unity's lowercase file names, so the game no longer loads them twice.
- Added a headless Unity build for the asset bundle: the four custom materials and the six lantern spot lights, for Windows and Mac. The production build deploys the bundles when they have been built.
- Added the Japanese, Russian and German text beside the English. The build converts it from the original's files. Fixed German quotes and dashes written as escape codes, a missing quote in the Garden Lantern's English flavour text and a Russian row split by a stray comma, and dropped unused keys. Missing Russian and German lines show in English.
- Added wind sway to the Treated torii gate's paper strips. The sway follows the building's rotation, and a Mod Settings toggle turns it off from the main menu or during a game. Added an in-game case.
- Added the Primitive, Simple, Demo, Treated and Iron torii gates in a new Torii Gates tool group, and the Ordinary, Gorgeous and Great torii needs, with in-game cases for both factions.
- Added the build, manifest and the first building, Modern Lantern 1, in a new Lanterns tool group, with in-game cases for both factions.
- Added the 1.1 port spec, its tickets, research notes and testing guide.
