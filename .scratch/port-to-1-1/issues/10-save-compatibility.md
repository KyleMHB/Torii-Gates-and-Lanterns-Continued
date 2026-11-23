# 10: Old saves keep their torii gates and lanterns

**What to build:** a save made with the original mod (Update 7) loads with the port. Its torii gates and lanterns are still there and working, and the torii needs carry over.

**Blocked by:** 06, 07.

**Status:** wontfix

- [ ] Find a save that contains the original's buildings. If none exists, unzip any `.timber` that has them and read the stored template names in `world.json`.
- [ ] Confirm the stored names match the port's templates exactly, including `IndoorLantern.FolkTails`. Add `BackwardCompatibleTemplateNames` for any mismatch.
- [ ] Load the save with the port. There is no `TemplateMappingException`, every building is present, and beavers' torii needs are kept.
- [ ] Record the result in `TESTING.md`.

## Comments

- 2026-11-23: The user decided not to check old saves before release.
