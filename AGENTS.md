# Torii Gates and Lanterns: agent instructions

Port of sukunabikona's Timberborn mod [Torii Gates and Lanterns](https://steamcommunity.com/sharedfiles/filedetails/?id=3370688565) (Workshop 3370688565, Id `ToriiLanterns`, built for game 0.7) to Timberborn 1.1.

## Read first

- The port spec and its tickets: `.scratch/port-to-1-1/spec.md` and `.scratch/port-to-1-1/issues/`.
- Supporting research: `docs/research/`.
- Shared Timberborn guidance: the Timberborn agent read route in the Templates repo (`Steam/timberborn/agent-guide.md`) and its game facts.

## Project rules

- **The original mod is GPLv3, and so is this port** (see `docs/research/permission.md` and `LICENSE`). Its assets and code may be copied into this repo from the read-only clone at `E:\Coding\Timberborn\_research\timberborn-modding\Assets\Mods\Lantern`; keep its credit and copyright notices. Any published build needs its source public.
- Game facts are verified against Timberborn 1.1.2.8. Settle anything else from the decompiled assemblies at `E:\Coding\Timberborn\_decompiled`, not from the wiki.
- Keep machine paths in untracked files: the install and Mod Settings paths in `Timberborn.local.props`, the Dev Tests root in `DevTests/DevTests.local.props` (see `ModPaths.props` and the Timberborn agent read route).
- In-game checks run through Timberborn Dev Tests (Templates `tools/timberborn-dev-tests`). Agents may launch them: build both projects, then `python tools/toriilanterns_test.py run <batch>` with the sandbox off, Steam running and Timberborn closed, one game at a time. A run enables only this mod and Mod Settings and restores the player's settings afterwards. Batches and results are in `TESTING.md`.
- A production build deploys to `Documents\Timberborn\Mods\ToriiLanterns`, a folder every checkout shares. Rebuild from the checkout under test just before a run.

## Agent skills

### Issue tracker

Issues and specs are local Markdown files under `.scratch/`. See `docs/agents/issue-tracker.md`.

### Triage labels

The five canonical triage labels, each equal to its role name. See `docs/agents/triage-labels.md`.

### Domain docs

Single-context: one root `GLOSSARY.md` plus `docs/adr/`, created lazily. See `docs/agents/domain.md`.
