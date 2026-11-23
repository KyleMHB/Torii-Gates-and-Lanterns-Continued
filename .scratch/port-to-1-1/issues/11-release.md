# 11: Publish the continued 1.1 version

**What to build:** a new Workshop item, "Torii Gates and Lanterns (Continued)", that players can subscribe to. It credits sukunabikona and the translators and says the original takes precedence if the author returns.

**Blocked by:** 01, 04, 06, 07, 08, 09, 10.

**Status:** ready-for-human (publishing is approval-gated)

- [ ] Run the Full tier in `TESTING.md` in both factions, with Append Vanilla Resources installed and without it.
- [ ] Finalise the manifest `Description`, README, CHANGELOG and a `steam-description.md` from the Templates. Use the credit wording in the adoption report, and add the licence the author granted to the repo.
- [x] Publish the source in a public repository before upload, as GPLv3 requires, and add its GitHub badge to `steam-description.md` and the README. Published at https://github.com/KyleMHB/Torii-Gates-and-Lanterns-Continued (2026-11-23).
- [x] Prepare a preview image, following the Templates workshop-page guide. `Mod/thumbnail.jpg`, gallery images and body GIFs in `docs/images/workshop/`, captured by the `showcase` batch. The promo video stays local; upload it to YouTube to add it to the gallery.
- [ ] Upload with the `steam-workshop-utils` skill or the in-game uploader. Do not list the original as a required item. Keep `workshop_data.json`.
- [ ] Post in the original's comments that the update exists, if the author's permission allows it.

## Release notes

Missing translations (ticket 09). These show the English text in game until a translator supplies them; ask before release.

- ruRU, ask Ginfuyou:
  - `minorunara.Lantern.PaperLantern.DisplayName`
  - `minorunara.Lantern.PaperLantern.Description`
  - `minorunara.Lantern.PaperLantern.Flavor`
  - `minorunara.ToriiGatesLantern.SettingsHeader`
  - `minorunara.ToriiGatesLantern.SettingsDiscription`
  - `minorunara.ToriiGatesLantern.SettingsTooltip`
- deDE, ask juf0816:
  - `minorunara.ToriiGatesLantern.SettingsHeader`
  - `minorunara.ToriiGatesLantern.SettingsDiscription`
  - `minorunara.ToriiGatesLantern.SettingsTooltip`
