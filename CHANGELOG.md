# Changelog

<!-- Agent read route: read only the newest relevant release; locate older versions by searching `^## ` headings. -->

## 3.1.0 (2026-11-23)

### Added

- With [Moddable Tool Groups](https://steamcommunity.com/sharedfiles/filedetails/?id=3612110827) enabled, the lanterns and gates move into their own Lanterns and Torii Gates sub-groups inside Decoration, using the original mod's group icons and names. Moddable Tool Groups is optional. Without it, the buildings stay directly in Decoration as before.

## 3.0.0 (2026-11-23)

The first release of the continuation, for Timberborn 1.1.

### Added

- Rebuilt all 13 buildings from sukunabikona's Torii Gates and Lanterns for Timberborn 1.1: seven torii gates and six lanterns, with the original models, icons, costs and need values. Folktails and Iron Teeth can both build every one.
- Added the Ordinary, Gorgeous and Great Torii Gate needs under Aesthetics.
- Restored the lanterns' downward spot lights at night, red for the Paper Lantern. At nightfall the lanterns light in a wave across the map, each fading in over a second, and at dawn they go out one by one.
- Restored wind sway on the Treated Torii Gate's paper strips and the Paper Lantern's hanging lanterns. A Mod Settings toggle turns it off from the main menu or during a game.
- Added Simplified Chinese text.

### Changed

- Moved the gates and lanterns into the vanilla Decoration group, after the vanilla decorations, because 1.1 has no tool sub-groups.
- Made the sway follow the building's rotation. The original swayed rotated buildings along the wrong axis.
- Made the nightfall wave use the map's real size instead of assuming a 256-tile map.
- Dropped the TimberApi and Append Vanilla Resources requirements. Mod Settings is still required.

### Fixed

- Fixed German quotation marks that showed as escape codes, a broken Garden Lantern flavour line and a Russian line split by a stray comma.
- Filled in the missing Russian and German lines, corrected Russian spelling and switched the German text to the game's own terms.

### Internal

- Added the 1.1 port spec, its tickets, research notes and testing guide.
- Added a headless Unity build for the asset bundle: four custom materials and six lantern spot lights, for Windows and Mac.
- Added in-game Dev Tests batches for both factions, and a showcase batch that captures Workshop media.
- Licensed the port under GPLv3, the original mod's license, and published its source.
