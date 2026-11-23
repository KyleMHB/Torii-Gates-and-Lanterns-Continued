# 11: Publish the continued 1.1 version

**What to build:** a new Workshop item, "Torii Gates and Lanterns (Continued)", that players can subscribe to. It credits sukunabikona and the translators and says the original takes precedence if the author returns.

**Blocked by:** 01, 04, 06, 07, 08, 09, 10.

**Status:** ready-for-human (publishing is approval-gated)

- [x] Run the Full tier in `TESTING.md` in both factions, with Append Vanilla Resources installed and without it.
- [x] Finalise the manifest `Description`, README, CHANGELOG and a `steam-description.md` from the Templates. Use the credit wording in the adoption report, and add the licence the author granted to the repo.
- [x] Publish the source in a public repository before upload, as GPLv3 requires, and add its GitHub badge to `steam-description.md` and the README. Published at https://github.com/KyleMHB/Torii-Gates-and-Lanterns-Continued (2026-11-23).
- [x] Prepare a preview image, following the Templates workshop-page guide. `Mod/thumbnail.jpg`, gallery images and body GIFs in `docs/images/workshop/`, captured by the `showcase` batch. The promo video stays local; upload it to YouTube to add it to the gallery.
- [x] Upload with the `steam-workshop-utils` skill or the in-game uploader. Do not list the original as a required item. Keep `workshop_data.json`. Published 2026-11-23 as https://steamcommunity.com/sharedfiles/filedetails/?id=3844735187 (ID in `workshop-item.json`).
- [x] After upload, add the promo video to the item's gallery (Add/edit images & videos, YouTube): https://youtu.be/J0-E2Y7MBtM
- [ ] Post in the original's comments that the update exists, if the author's permission allows it.

## Release notes

Translations (ticket 09): the port filled the ruRU and deDE gaps itself and added zhCN (`tools/loc_overrides/`). Optionally ask Ginfuyou (ruRU) and juf0816 (deDE) to review the new and corrected lines, and a Chinese-speaking player to review zhCN.

## Comments

- 2026-11-23: The Full tier passed every RunAll batch and both loaded-at-night batches, once with only this mod and Mod Settings and once with Append Vanilla Resources also enabled. Runs and the three AVR reruns are in `TESTING.md` under "Full tier, with and without Append Vanilla Resources". The CHANGELOG now has a 3.0.0 section written for players; the README and Workshop page list Simplified Chinese. The user will upload the promo video to YouTube and send the link for the gallery.
- 2026-11-23: Promo video uploaded: https://youtu.be/J0-E2Y7MBtM. Steam adds gallery videos only on the published item's page, so it goes in after the upload.
- 2026-11-23: Published as Workshop item 3844735187 from the `v3.0.0` build (`ec41981`). SteamCMD created it (private) with the content, thumbnail, title and change note; the Steam client set the description and tags (`Mod`, `Update 1.1`, `New content`, `Buildings`, `Visuals`) and then made it public. The gallery has the promo video and the six `gallery-*.jpg` images, and Mod Settings is a required item. A `workshop_data.json` for this ID was written into the deploy folder; a clean rebuild deletes it, so recreate it from `workshop-item.json` before an in-game upload. Remaining: the post on the original's page.
