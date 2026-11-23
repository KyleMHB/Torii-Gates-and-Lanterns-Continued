# Torii Gates and Lanterns: agent instructions

Port of sukunabikona's Timberborn mod [Torii Gates and Lanterns](https://steamcommunity.com/sharedfiles/filedetails/?id=3370688565) (Workshop 3370688565, Id `ToriiLanterns`, built for game 0.7) to Timberborn 1.1.

## Read first

- The port spec and its tickets: `.scratch/port-to-1-1/spec.md` and `.scratch/port-to-1-1/issues/`.
- Supporting research: `docs/research/`.
- Shared Timberborn guidance: the Timberborn agent read route in the Templates repo (`Steam/timberborn/agent-guide.md`) and its game facts.

## Project rules

- **Original assets stay out of this repository until the author's permission is recorded.** The author's source is a read-only clone at `E:\Coding\Timberborn\_research\timberborn-modding\Assets\Mods\Lantern`. Reference it from there; do not copy its meshes, textures, icons, materials, shaders, localisation files or C# into this repo. Balance values and loc key names transcribed into the spec are fine. When permission arrives, record where (link or screenshot) in `docs/research/permission.md` and lift this rule.
- Game facts are verified against Timberborn 1.1.2.8. Settle anything else from the decompiled assemblies at `E:\Coding\Timberborn\_decompiled`, not from the wiki.
- Keep the install path in an untracked `Timberborn.local.props` (see the Timberborn agent read route).
- In-game checks run through the harness in `E:\Coding\Timberborn\HarnessSpike` only when the user launches it from their own terminal; agent-launched runs cannot disable the user's other mods.

## Agent skills

### Issue tracker

Issues and specs are local Markdown files under `.scratch/`. See `docs/agents/issue-tracker.md`.

### Triage labels

The five canonical triage labels, each equal to its role name. See `docs/agents/triage-labels.md`.

### Domain docs

Single-context: one root `GLOSSARY.md` plus `docs/adr/`, created lazily. See `docs/agents/domain.md`.
