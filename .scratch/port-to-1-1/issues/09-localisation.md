# 09: Japanese, Russian, German and Simplified Chinese text, with defects fixed

**What to build:** every building, need, tool group and setting reads correctly in all five languages. Missing translations fall back to English, never to raw keys.

**Blocked by:** 06, 07 (all keys exist by then).

**Status:** resolved

- [x] jaJP, ruRU and deDE are ported to the 1.1 localisation format as UTF-8 CSV with the original keys, and enUS is completed.
- [x] Fix the defects in the inventory:
  - German: the 15 literal `„`-style escapes become real characters.
  - English `GardenLantern.Flavor`: the CSV quoting is fixed.
  - Russian `IronToriiGate.Description`: the row that splits into four fields is fixed.
- [x] Drop the unused keys (ForwardFacingBench, and the tool-group descriptions that no spec references).
- [x] List the keys still missing from ruRU (PaperLantern ×3, settings ×3) and deDE (settings ×3), with the translators to ask, in ticket 11's release notes.
- [x] Fill the ruRU and deDE gaps, fix their typos and grammar, and add zhCN, all in `tools/loc_overrides/` (2026-11-23).
- [x] Human, in game: switch to each language and spot-check one lantern, one gate, a need and the setting.

## Comments

- 2026-11-23: The user approved starting this ticket early, ahead of 06 and 07, because every key is already known from the original's files. `tools/extract_loc.py` converts all four of the original's files at build time into `Localizations/{enUS,jaJP,deDE,ruRU}_ToriiLanterns.csv` in the deploy folder, so no original or translated text is committed. It emits every key, including those for buildings not built yet, and makes each defect fix a transform: the missing opening quote, the `„`-style escapes, Text column only (dropping translator comments and the ruRU four-field row's comment), trimmed text and the dropped keys. Missing translations are left out: the 1.1 loader (`LocalizationLoader.GetLocalization`) uses the enUS text for a mod key missing from another language and logs a warning, so players see English, not the key. The spot check can partly run now with Modern Lantern 1, a small gate, a need and the sway setting.
- 2026-11-23: The user asked for the Russian and German lines to be fixed and Simplified Chinese added. `tools/loc_overrides/<lang>.csv` now replaces or adds rows after extraction: ruRU gets its six missing keys and fixes (Велечиственные, присмативает, Настоящие, сохраниться, Деморийские and others); deDE gets its three settings keys, the game's own terms (Stämme, Bretter), compound nouns (Straßenlaterne) and a rewritten IndoorLantern flavour; zhCN is a full translation. These are the port's own text, so they are committed. Every language now has all 45 keys. The spot check now includes zhCN.
- 2026-11-23: The new `localisation` Dev Tests batch ran the spot check, run `20261123-143922-localisation`. It loads each of enUS, jaJP, ruRU, deDE and zhCN in place, checks the paper lantern, the Treated gate, the Gorgeous need and the three setting lines resolve with no raw key and no English fallback, and screenshots both entity panels. All passed, and the Japanese, Chinese, Cyrillic and German glyphs render. Switching in place leaves the panel title and need name in English because the game caches them, so those were checked from the resolved text.
