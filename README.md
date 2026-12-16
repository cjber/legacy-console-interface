<p align="center"><img src="media/icon-400.png" width="96" height="96" alt="Legacy Console Interface icon"></p>
<h1 align="center">Legacy Console Interface</h1>

Legacy Console Interface is a client-side [tModLoader](https://tmodloader.net) mod that brings the Xbox 360 Terraria interface to Terraria 1.4.4. It gives you a top-left ten slot hotbar, two rows of hearts and vertical mana stars, a selected item banner and a blue and gold inventory panel.

[![CI](https://github.com/cjber/legacy-console-interface/actions/workflows/ci.yml/badge.svg)](https://github.com/cjber/legacy-console-interface/actions/workflows/ci.yml)
[![Release](https://github.com/cjber/legacy-console-interface/actions/workflows/release.yml/badge.svg)](https://github.com/cjber/legacy-console-interface/actions/workflows/release.yml)

![The legacy hotbar, selected item banner, hearts and mana stars in game](docs/screenshots/hud.png)

The hotbar sits at the top left with a gold frame on the selected slot, the item name banner below it, and hearts and mana stars at the top right.

![The legacy inventory panel around the vanilla inventory slots](docs/screenshots/inventory.png)

The blue and gold panel frames the inventory while crafting, chests, shops and equipment slots keep their normal controls.

![Legacy Console Interface settings in tModLoader](docs/screenshots/config.png)

Every part can be turned off separately, and the hotbar and resource display can be scaled.

## Install

Requires tModLoader for Terraria 1.4.4, built and tested with tModLoader 2026.10.3.1. It works in single player and on multiplayer clients.

- **From a release:** download `legacy-console-interface.tmod` from the latest GitHub release and copy it into your tModLoader `Mods` folder. Open tModLoader and enable **Legacy Console Interface** in Workshop > Manage Mods.
- **From source:** clone this repo, install the .NET 8 SDK and tModLoader 1.4.4, then run `bash scripts/gate.sh`. Copy `dist/legacy-console-interface.tmod` into your tModLoader `Mods` folder and enable the mod the same way.
- **In tModLoader:** copy the repository contents into a `ModSources/LegacyConsoleInterface` folder and build from Workshop > Develop Mods.

## Quickstart

1. Enable **Legacy Console Interface** and enter a world.
2. The hotbar moves to the top left with a gold frame on the selected slot, and your hearts and mana stars move to the top right.
3. Select another slot: the item name appears below the hotbar and fades.
4. Press Esc to open the inventory: the blue and gold panel frames the slots.
5. Change anything in Settings > Mod Configuration > Legacy Console Interface.

## Features

| | |
| --- | --- |
| Legacy hotbar | Ten blue beveled slots at the top left, a gold frame around the selected slot, key labels `1` to `0`, stack counts, item tooltips and click to select. |
| Selected item banner | Shows the selected item name below the hotbar after changing slots, then fades out. Its duration is adjustable and it can be kept visible. |
| Legacy health and mana | Two rows of ten hearts at the top right, with gold hearts for Life Fruit upgrades, and vertical blue mana stars below. Optional current/max health text. |
| Legacy inventory panel | A full-screen blue and gold console frame, header and footer around the vanilla inventory slots. Crafting, chests, shops and controls keep working. |
| Config | Enable each part separately, centre the hotbar, keep the item name visible, show health numbers, and scale the hotbar and resource display from 75 to 125 percent. |

## Configuration

| Option | Default | Effect |
| --- | --- | --- |
| Enable legacy interface | On | Master switch for every part of the mod. |
| Legacy hotbar | On | Replaces the vanilla hotbar with the top-left ten slot version. |
| Centre hotbar | Off | Moves the hotbar from the top left to the top centre. |
| Legacy health and mana | On | Uses the **Legacy Console** health style: two rows of hearts and vertical mana stars. |
| Health and mana scale (percent) | 100 | Scales the hearts, mana stars and health text from 75 to 125 percent in steps of 5. |
| Legacy inventory panel | On | Draws the blue and gold frame around the inventory. |
| Selected item banner | On | Briefly shows the selected item name after changing slots. |
| Always show selected item name | Off | Keeps the selected item banner visible. |
| Selected item banner duration (seconds) | 3 | How long the banner stays visible before fading, from 1 to 6 seconds. |
| Show health numbers | Off | Shows current/max life below the hearts. |
| Hotbar scale (percent) | 100 | Scales the hotbar from 75 to 125 percent in steps of 5. |
| Hotbar opacity (percent) | 100 | Sets how opaque the hotbar is, from 50 to 100 percent in steps of 5. |

The health style is also registered in the vanilla health style cycle as **Legacy Console**. While the mod's health option is on, the mod selects it automatically; turning the option off restores the style you had selected before.

## Compatibility and limits

- Client-side only; it changes drawing, not gameplay, items, recipes or world data.
- Works in single player and on multiplayer clients without the server or other players installing it.
- The inventory panel restyles the vanilla inventory rather than replacing its slot logic, so crafting, chests, shops and equipment slots remain usable.
- It recreates the legacy console HUD and inventory look, not the old-gen world generation, bosses or Xbox controller menus.

## Development

```bash
dotnet run --project tests   # pure layout and fill rules, no tModLoader needed
bash scripts/gate.sh         # format check, tests, and the mod build and package
bash scripts/smoke.sh        # headless server load and localisation check after the gate
```

`LegacyConsoleInterface/Common/LegacyHudLayout.cs` holds the Terraria-free layout and fill rules tested by `tests/`, and `ResourceSetTracker.cs` holds the health style restore logic. GitHub Actions checks formatting, runs the unit tests, builds the mod with the pinned tModLoader version in `scripts/tml-version.txt`, runs the server load check, and runs actionlint, zizmor and gitleaks. A signed `vX.Y.Z` tag matching `LegacyConsoleInterface/build.txt` runs `release.yml`, which builds the mod and attaches the `.tmod` and changelog notes to the GitHub release.

Interface textures, the logo and the mod icons are generated by `tools/make_art.py` (Pillow).

Store copy is in [docs/store.md](docs/store.md) and store metadata is in [docs/store.json](docs/store.json).

[Contributing](https://github.com/cjber/.github/blob/main/CONTRIBUTING.md) · [Security](https://github.com/cjber/.github/blob/main/SECURITY.md) · [MIT License](LICENSE)
