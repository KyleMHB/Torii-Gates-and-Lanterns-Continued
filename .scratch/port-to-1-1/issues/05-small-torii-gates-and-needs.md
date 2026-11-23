# 05: Five small torii gates and the three torii needs

**What to build:** a "Torii Gates" tool group with the Primitive, Simple, Demo, Treated and Iron gates, for both factions. Beavers walk through them. Beavers within radius gain the Ordinary need (Primitive, Simple, Demo) or the Gorgeous need (Treated, Iron), shown under Aesthetics. All three needs are registered now, including Great, which ticket 06 uses. These gates use only vanilla materials, so they need no asset bundle.

**Blocked by:** 02.

**Status:** resolved

- [x] Three needs in the `Common` need collection, with the original ids, `BackwardCompatibleIds`, order 55/56/57, Aesthetics, DailyDelta -2.0, not wastable and display loc keys. Fields removed in 1.x are dropped and the new fields set to vanilla defaults.
- [x] Five gate blueprints transcribed from the inventory, using vanilla `BeaverStatue` as the shape: cost, science 0, 1×3×2 path-through blocks, pivot, colliders, tool order 61–65, need and radius, Agora or Bell sound, loc keys, icons, and the 1×1 construction base twice. Use the default nav-mesh settings on all five, not the runtime component the original had on Primitive and Iron.
- [x] A top-level "Torii Gates" tool group with the original order, loc key and icon. All five templates are listed for both factions. enUS loc entries are added.
- [x] Human, in game, both factions: each gate places and finishes, beavers path through it, and the right need appears and rises within radius. There is no exception in `Player.log`.
- [x] Record results in `TESTING.md`.

## Comments

- 2026-11-23: Built on `ticket-05-gates`, merged to `port-to-1-1`. The in-game checks were run with Timberborn Dev Tests and passed in both factions (see `TESTING.md`).
