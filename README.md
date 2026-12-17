<p align="center"><img src="media/icon-400.png" width="96" height="96" alt="Legacy Console Interface icon"></p>
<h1 align="center">Legacy Console Interface</h1>

Legacy Console Interface is a client-side tModLoader mod that gives Terraria 1.4.4 the Xbox 360 console interface. It puts your ten hotbar slots at the top left, draws life as two rows of hearts and mana as a column of blue stars at the top right, shows the selected item name briefly below the hotbar, and frames the inventory in a blue and gold console panel.

[![CI](https://github.com/cjber/legacy-console-interface/actions/workflows/ci.yml/badge.svg)](https://github.com/cjber/legacy-console-interface/actions/workflows/ci.yml)
[![Release](https://github.com/cjber/legacy-console-interface/actions/workflows/release.yml/badge.svg)](https://github.com/cjber/legacy-console-interface/actions/workflows/release.yml)

![The console hotbar, selected item banner, hearts and mana stars in a forest camp](docs/screenshots/hud.png)

The hotbar at the top left with the selected slot framed in gold, the item name below it, and hearts and mana stars at the top right.

![The console panel behind the vanilla inventory slots](docs/screenshots/inventory.png)

The console panel behind the vanilla inventory, with the equipment, crafting and Settings controls still in place.

![The Legacy Console Interface settings page in tModLoader](docs/screenshots/config.png)

Every part has its own switch, and the hotbar and resource display can be scaled, moved and faded.

## Install

Requires tModLoader for Terraria 1.4.4, built and tested against tModLoader 2026.10.3.1.

From a release: download `legacy-console-interface.tmod` from the latest GitHub release and copy it into your tModLoader `Mods` folder. Open tModLoader and enable **Legacy Console Interface** under Workshop > Manage Mods.

From source, with the .NET 8 SDK and tModLoader 1.4.4 installed: clone this repository, run `scripts/gate.sh`, copy `dist/legacy-console-interface.tmod` into your `Mods` folder, and enable the mod the same way. You can also copy the `LegacyConsoleInterface` folder into `ModSources` and build it from Workshop > Develop Mods.

## Quickstart

1. Enable **Legacy Console Interface** and enter a world. The hotbar moves to the top left, your hearts and mana stars move to the top right, and the selected slot has a bright gold frame.
2. Pick a slot with the number keys, the mouse wheel or a click. The item name appears below the hotbar and fades after three seconds.
3. Press Esc to open the inventory. The blue and gold console panel frames the vanilla slots; crafting, chests, shops and equipment work as usual.
4. Open **Settings > Mod Configuration > Legacy Console Interface** to change any part. The selected item's banner can be made permanent, the hotbar can be centred or faded, and the hotbar and resource display each scale from 75 to 125 percent.

## What you see

The hotbar is a row of ten hand-drawn pixel slots at the top left. Each slot has a small key label from `1` to `0`, stack counts sit at the bottom right, and hovering or clicking selects the slot. The selected slot has a bright gold frame, and the item name appears below the row.

Life is shown as two rows of ten hearts at the top right. Beyond 400 life the extra hearts turn gold as Life Fruit raises your maximum; partial damage and partial mana still fill from the top of the heart or star. Mana is a vertical column of blue stars below the hearts. Hovering the hearts or stars shows the vanilla life and mana tooltip.

The inventory panel fills the screen with a dark navy background, a gold and blue pixel border, the title at the top and an `Esc  Back` hint in the footer. The vanilla inventory slots and equipment controls are drawn on top, so dragging items, crafting and the Settings button keep working. The selected item banner uses the same gold and blue pixel style.

## Settings

All options are in **Settings > Mod Configuration > Legacy Console Interface**.

| Option | Default | Effect |
| --- | --- | --- |
| Enable legacy interface | On | Master switch for every part of the mod. |
| Legacy hotbar | On | Replaces the vanilla hotbar with the ten slot version at the top left. |
| Centre hotbar | Off | Moves the hotbar to the top centre. |
| Hotbar scale (percent) | 100 | Scales the hotbar from 75 to 125 percent. |
| Hotbar opacity (percent) | 100 | Sets hotbar opacity from 50 to 100 percent. |
| Selected item banner | On | Shows the selected item name below the hotbar after changing slots. |
| Always show selected item name | Off | Keeps the selected item banner visible instead of fading it. |
| Selected item banner duration (seconds) | 3 | Sets how long the banner stays visible, from 1 to 6 seconds. |
| Legacy health and mana | On | Uses the Legacy Console health style with hearts and vertical mana stars. |
| Health and mana scale (percent) | 100 | Scales the hearts, mana stars and health text from 75 to 125 percent. |
| Show health numbers | Off | Shows current and maximum life below the hearts. |
| Legacy inventory panel | On | Draws the console panel behind the inventory. |

The health style is also listed as **Legacy Console** in the vanilla health style cycle. While Legacy health and mana is on, the mod selects it automatically. Turning the option off restores the style you had selected before.

## Compatibility

Client-side only. The mod changes drawing, not gameplay, items, recipes or world data, and it works in single player and on multiplayer clients without the server or other players installing it. Removing it leaves worlds loadable.

The inventory panel frames the vanilla inventory instead of replacing its slot logic, so chests, shops, crafting and equipment keep their normal controls. The mod recreates the legacy console HUD and inventory look, not the old-gen world generation, bosses or Xbox controller menus.

## Development

```bash
dotnet run --project tests    # pure layout and health style rules, no tModLoader needed
scripts/gate.sh               # format check, unit tests, mod build and package
scripts/smoke.sh              # headless server load and mod checks after the gate
scripts/capture.sh            # rebuild docs/screenshots on Xvfb from a fixed-seed world
python3 tools/make_art.py     # redraw the interface sprites and icons
```

`LegacyConsoleInterface/Common/LegacyHudLayout.cs` holds the Terraria-free layout, fill and banner rules tested by `tests/`, and `ResourceSetTracker.cs` holds the health style restore logic. `LegacyConsoleInterface/Common/LegacyConsoleTestSystem.cs` runs the server-side checks when `LEGACY_CONSOLE_TEST=1`. `tests/capture/LegacyConsoleCapture/` is a test-only capture helper used by `scripts/capture.sh`; it is not part of the built `.tmod`.

CI runs formatting, unit tests, the mod build with the pinned tModLoader in `scripts/tml-version.txt`, the server load smoke, actionlint, zizmor and gitleaks. A signed `vX.Y.Z` tag matching `LegacyConsoleInterface/build.txt` runs `release.yml`, which builds the mod and attaches the `.tmod` and changelog notes to the GitHub release.

Interface textures, the panel and banner sprites, and the icon are drawn as hand-placed pixel art by `tools/make_art.py` (Pillow). Store copy is in [docs/store.md](docs/store.md) and store metadata is in [docs/store.json](docs/store.json).

[Contributing](https://github.com/cjber/.github/blob/main/CONTRIBUTING.md) · [Security](https://github.com/cjber/.github/blob/main/SECURITY.md) · [MIT License](LICENSE)
