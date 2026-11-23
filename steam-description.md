[b]Continuation of [url=https://steamcommunity.com/sharedfiles/filedetails/?id=3370688565]Torii Gates and Lanterns[/url] by sukunabikona for Timberborn 1.1. Please report problems here, not to the original author.[/b]

[h1]Description[/h1]
Put torii gates and glowing lanterns back in your village, now that the original mod no longer loads.

Torii Gates and Lanterns was built for Update 7 and crashes on load in Timberborn 1.x. This update rebuilds it for 1.1 with the same 13 buildings, the same costs and the same need values, so your decoration plans still work. Lanterns still light up at nightfall, and the paper decorations still sway in the wind.

[img]https://raw.githubusercontent.com/KyleMHB/Torii-Gates-and-Lanterns-Continued/main/docs/images/workshop/nightfall-wave.gif[/img]

TimberApi and Append Vanilla Resources are no longer required.

[b]Mod version:[/b] 3.0.0

[h1]Features[/h1]
[list]
[*]Seven torii gates and six lanterns, all buildable by Folktails and Iron Teeth.
[*]Three new Aesthetics needs for beavers: Ordinary, Gorgeous and Great Torii Gate.
[*]Lanterns meet the vanilla Lantern need and switch on at night and off by day.
[*]At nightfall the lanterns light in a wave across the map, each fading in over a second. At dawn they go out one by one.
[*]The Paper Lantern's hanging lanterns and the Treated Torii Gate's paper strips sway with the in-game wind, following the building's rotation.
[*]English, Japanese, Russian, German and Simplified Chinese text.
[/list]

[h2]Torii gates[/h2]
Small gates have an opening beavers walk through, so you can build them across paths.
[list]
[*][b]Primitive Torii Gate:[/b] 4 logs. Ordinary need, 4 tiles.
[*][b]Simple Torii Gate:[/b] 10 planks. Ordinary need, 5 tiles.
[*][b]Demo ver. Torii Gate:[/b] 6 logs, 4 planks. Ordinary need, 5 tiles.
[*][b]Treated Torii Gate:[/b] 10 treated planks. Gorgeous need, 6 tiles.
[*][b]Iron Torii Gate:[/b] 5 metal blocks. Gorgeous need, 6 tiles.
[*][b]Great Wooden Torii Gate:[/b] 200 treated planks, 1 bot chassis, 1 bot head, 4 bot limbs. Great need, 35 tiles.
[*][b]Great Metal Torii Gate:[/b] 100 metal blocks, 1 bot chassis, 1 bot head, 4 bot limbs. Great need, 25 tiles.
[/list]
The torii needs drop fast when a beaver is away from a gate, so place gates where beavers pass often.

[h2]Lanterns[/h2]
Every lantern costs 30 science and casts a warm light downward at night. The Paper Lantern's light is red.
[list]
[*][b]Indoor Lantern:[/b] 2 logs. Lantern need, 1 tile.
[*][b]Street Lantern:[/b] 2 logs, 4 planks. Lantern need, 1 tile.
[*][b]Garden Lantern:[/b] 1 explosive. Lantern need, 1 tile.
[*][b]Modern Lantern (Triangle):[/b] 1 treated plank. Lantern need, 2 tiles.
[*][b]Modern Lantern (Square):[/b] 1 treated plank. Lantern need, 2 tiles.
[*][b]Paper Lantern:[/b] 2 logs, 1 explosive. Lantern need, 2 tiles. Spans three tiles, with nothing buildable under its string.
[/list]

[img]https://raw.githubusercontent.com/KyleMHB/Torii-Gates-and-Lanterns-Continued/main/docs/images/workshop/sway-paper-lantern.gif[/img]

[h1]How to use[/h1]
[list]
[*]Subscribe to this mod and to [url=https://steamcommunity.com/sharedfiles/filedetails/?id=3283831040]Mod Settings[/url], then enable both in the game's mod manager.
[*]Unlock the lanterns in the science menu. The torii gates need no science.
[*]Build them from the Decoration group in the bottom bar, after the vanilla decorations. With [url=https://steamcommunity.com/sharedfiles/filedetails/?id=3612110827]Moddable Tool Groups[/url] enabled, they sit in their own Lanterns and Torii Gates sub-groups inside Decoration.
[*]Check how well the gates are working in a beaver's wellbeing panel, under Aesthetics.
[/list]

[h1]Settings[/h1]
Open Mod Settings from the main menu or during a game. Under Torii Gates and Lanterns Mod Settings, "Enable lanterns and shide to sway in the wind" turns the wind sway on or off. The change applies at once.

[img]https://raw.githubusercontent.com/KyleMHB/Torii-Gates-and-Lanterns-Continued/main/docs/images/workshop/sway-treated-gate.gif[/img]

[h1]Requirements[/h1]
[list]
[*]Timberborn 1.1.1.0 or later.
[*][url=https://steamcommunity.com/sharedfiles/filedetails/?id=3283831040]Mod Settings[/url] 1.1.1.0 or later, required.
[*][url=https://steamcommunity.com/sharedfiles/filedetails/?id=3612110827]Moddable Tool Groups[/url], optional. It puts the buildings in Lanterns and Torii Gates sub-groups.
[/list]
You do not need the original Torii Gates and Lanterns. Disable it, since it crashes the game in 1.x.

[h1]Fork history[/h1]
sukunabikona released Torii Gates and Lanterns for Update 7 and last updated it in May 2025. Timberborn 1.0 replaced the building and lighting systems it used, so it no longer loads, and players have been asking for a 1.1 version.

This update keeps the original's models, icons, text, building names and balance. I rewrote the code and buildings for 1.1:
[list]
[*]Lanterns use the game's own night lighting, with the original spot lights and nightfall wave rebuilt around it.
[*]The wave uses your map's real size instead of assuming a 256-tile map.
[*]Sway follows the building's rotation. The original swayed rotated buildings along the wrong axis.
[*]1.1 has no tool sub-groups of its own, so the lanterns and gates sit directly in Decoration. With Moddable Tool Groups, they get their sub-groups back.
[*]Fixed German quotation marks that showed as escape codes, a broken Garden Lantern flavour line and a split Russian line, and filled in the missing Russian and German lines.
[/list]

[h1]Credits[/h1]
[list]
[*]Original mod, models, textures and design: sukunabikona ([url=https://github.com/minorunara/timberborn-modding]source[/url]).
[*]The original was built on Elec's [url=https://github.com/Timberborn-Modding-Central/ExtendedArchitecture]ExtendedArchitecture[/url].
[*]Russian translation: Ginfuyou.
[*]German translation: juf0816.
[/list]
If the original author resumes updates, please use their version.

[h1]License[/h1]
This update inherits the original mod's license, the GNU General Public License v3.0. Commercial use is allowed. Modified versions you distribute must stay under GPLv3, with their source available as the license requires.

[h1]Links[/h1]
Support me on Ko-fi. This does not imply endorsement by the original authors.

[url=https://ko-fi.com/I7L525WMJ6][img]https://img.shields.io/badge/Support_me_on_Ko--fi-72a4f2?style=for-the-badge&logo=kofi&logoColor=white[/img][/url]
[url=https://github.com/KyleMHB/Torii-Gates-and-Lanterns-Continued][img]https://img.shields.io/badge/GitHub-Repository-181717?style=for-the-badge&logo=github&logoColor=white[/img][/url]
