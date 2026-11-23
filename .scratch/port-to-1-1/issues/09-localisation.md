# 09: Japanese, Russian and German text, with defects fixed

**What to build:** every building, need, tool group and setting reads correctly in all four languages. Missing translations fall back to English, never to raw keys.

**Blocked by:** 06, 07 (all keys exist by then).

**Status:** ready-for-agent

- [ ] jaJP, ruRU and deDE are ported to the 1.1 localisation format as UTF-8 CSV with the original keys, and enUS is completed.
- [ ] Fix the defects in the inventory:
  - German: the 15 literal `„`-style escapes become real characters.
  - English `GardenLantern.Flavor`: the CSV quoting is fixed.
  - Russian `IronToriiGate.Description`: the row that splits into four fields is fixed.
- [ ] Drop the unused keys (ForwardFacingBench, and the tool-group descriptions that no spec references).
- [ ] List the keys still missing from ruRU (PaperLantern ×3, settings ×3) and deDE (settings ×3), with the translators to ask, in ticket 11's release notes.
- [ ] Human, in game: switch to each language and spot-check one lantern, one gate, a need and the setting.
