<p align="center"><img src="media/icon-400.png" width="96" height="96" alt="Legacy Console Interface icon"></p>
<h1 align="center">Legacy Console Interface</h1>

Legacy Console Interface is a client-side tModLoader mod that gives Terraria 1.4.4 the Xbox 360 console interface. It puts your ten hotbar slots at the top left, draws life as two rows of hearts and mana as a column of blue stars at the top right, shows the selected item name briefly below the hotbar, and frames the inventory in a blue and gold console panel. The panel has Inventory, Crafting and Achievements tabs: the Crafting tab is a console style crafting screen you can drive with a controller, the movement keys or the mouse. Holding the Radial hotbar key opens a ring of hotbar slots for picking a slot without the number keys.

[![CI](https://github.com/cjber/legacy-console-interface/actions/workflows/ci.yml/badge.svg)](https://github.com/cjber/legacy-console-interface/actions/workflows/ci.yml)
[![Release](https://github.com/cjber/legacy-console-interface/actions/workflows/release.yml/badge.svg)](https://github.com/cjber/legacy-console-interface/actions/workflows/release.yml)

![The Crafting tab with category icons, a recipe grid and the selected item's ingredients](docs/screenshots/crafting.png)

The Crafting tab next to a furnace, work bench and anvil. Iron Broadsword is selected: it needs eight Iron Bars at an anvil, and its damage, speed and knockback show under Stats.

![The console panel behind the vanilla inventory slots](docs/screenshots/inventory.png)

The console panel behind the vanilla inventory, with the equipment and crafting controls still in place.

## Install

Requires tModLoader for Terraria 1.4.4.

From a release: download `legacy-console-interface.tmod` from the latest GitHub release and copy it into your tModLoader `Mods` folder. Open tModLoader and enable **Legacy Console Interface** under Workshop > Manage Mods.

From source, with the .NET 8 SDK and tModLoader 1.4.4 installed: clone this repository, run `scripts/gate.sh`, copy `dist/legacy-console-interface.tmod` into your `Mods` folder, and enable the mod the same way. You can also copy the `LegacyConsoleInterface` folder into `ModSources` and build it from Workshop > Develop Mods.

## Quickstart

1. Enable **Legacy Console Interface** and enter a world. The hotbar moves to the top left, your hearts and mana stars move to the top right, and the selected slot has a bright gold frame.
2. Pick a slot with the number keys, the mouse wheel or a click. The item name appears below the hotbar and fades after three seconds.
3. Press Esc to open the inventory. The blue and gold console panel frames the vanilla slots; chests, shops and equipment work as usual.
4. Click the Crafting tab (RT on a controller) to switch to it. Pick a category with A and D, move down into the list, and press Space to craft the highlighted item. On a controller, use the D-pad to move and A to craft.
5. Bind Radial hotbar under Settings > Controls > Mod controls (V is suggested), close the inventory and hold that key. The ten hotbar slots appear in a ring; point at one with the mouse or the left stick and let go to select it.
6. Open **Settings > Mod Configuration > Legacy Console Interface** to change any part. The selected item's banner can be made permanent, the hotbar can be centred or faded, and the hotbar and resource display each scale from 75 to 125 percent.

## What you see

![The console hotbar, selected item banner, hearts and mana stars in a forest camp](docs/screenshots/hud.png)

The hotbar at the top left with the selected slot framed in gold, the item name below it, and hearts and mana stars at the top right.

The hotbar is a row of ten hand-drawn pixel slots at the top left. Each slot has a small key label from `1` to `0`, stack counts sit at the bottom right, and hovering or clicking selects the slot. The selected slot has a bright gold frame, and the item name appears below the row.

Life is shown as two rows of ten hearts at the top right. Beyond 400 life the extra hearts turn gold as Life Fruit raises your maximum; partial damage and partial mana still fill from the top of the heart or star. Mana is a vertical column of blue stars below the hearts. Hovering the hearts or stars shows the vanilla life and mana tooltip.

The inventory panel fills the screen with a dark navy background, a gold and blue pixel border, and the title and an `Esc  Back` hint in the footer. The vanilla inventory slots and equipment controls are drawn on top, so dragging items, crafting and the Settings button keep working. The selected item banner uses the same gold and blue pixel style.

The footer lists the keys for the current tab, read from your own key bindings, and switches to controller buttons when you use a gamepad.

## Crafting tab

The Crafting tab replaces the vanilla crafting column with a console style screen. A row of category icons sits at the top: All, Tools, Weapons, Armour, Accessories, Potions and food, Building and furniture, and Materials. Below it is a grid of everything you can craft right now in that category, using the same rules as vanilla crafting: your inventory, an open chest or bank and the Void Bag count, and you need to stand near the right crafting stations.

Move through the grid with the movement keys, the D-pad or the left stick; moving up from the top row selects the category row, where left and right change category. You can also click a category or a recipe. The panel on the right shows the selected item, each ingredient with how many you have against how many it needs, the crafting station and any other requirement, such as standing near water. Things you are missing are shown in red.

Press Space, A or click to craft once; hold it to keep crafting after a short pause. Crafted items go straight into your inventory, and anything that does not fit stays on the cursor. Turn off **Craft into inventory** to have them land on the cursor as in vanilla. If an item sits in the Guide's slot, take it out first, as the list then shows every recipe that uses it rather than what you can make.

## Achievements tab

![The Achievements tab: a score bar, a list of achievements with badges, and the selected achievement's details](docs/screenshots/achievements.png)

The Achievements tab with a score, the list sorted with unlocked entries first, and the selected achievement described on the right.

A third tab lists every vanilla achievement with a pixel badge: gold and lit once unlocked, dim with a padlock while locked. Each of the four categories has its own emblem (Slayer, Collector, Explorer, Challenger) and a fixed worth in points, and the bar at the top shows your total and how many you have unlocked. Move with the movement keys, the D-pad or the mouse wheel, and the panel beside the list shows the selected achievement's description, category and points.

![The unlock toast sliding in at the bottom of the screen](docs/screenshots/toast.png)

Unlocking an achievement slides a small console style toast in at the bottom of the screen with its name and points, then fades. Turn it off with **Achievement toast** in the mod configuration.

## Radial hotbar

![The radial hotbar: ten hotbar slots in a ring in the middle of the screen, with one slot aimed](docs/screenshots/radial.png)

The radial hotbar while its key is held. The slot you point at is framed and its name shows in the middle.

Hold the Radial hotbar key to open a ring of your ten hotbar slots around the middle of the screen. Point at a slot with the mouse or the left stick and let go to select it; the name of the slot you are pointing at shows in the middle. Using items is paused while the ring is open.

## Controls

| Action | Keyboard and mouse | Controller |
| --- | --- | --- |
| Next or previous menu tab | Click a tab, or your bound keys (suggested X and Z) | RT, LT |
| Move on the Crafting tab | W, A, S, D or the mouse wheel | D-pad or left stick |
| Move on the Achievements tab | W, S or the mouse wheel | D-pad or left stick |
| Craft | Space or click | A |
| Close the inventory | Esc | B |
| Radial hotbar | Hold your bound key (suggested V), point with the mouse | Hold the bound button, point with the left stick |

tModLoader leaves the tab and radial keys unbound until you set them under **Settings > Controls > Mod controls**, where they can also go on a controller button. The footer only lists keys that are bound. The other keys follow your own vanilla bindings.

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
| Radial hotbar | On | Lets you hold the Radial hotbar key to pick a hotbar slot from a ring. |
| Legacy inventory panel | On | Draws the console panel behind the inventory. |
| Console crafting menu | On | Adds the Inventory and Crafting tabs. Needs the legacy inventory panel. |
| Craft into inventory | On | Puts crafted items straight into your inventory instead of on the cursor. |
| Achievement toast | On | Slides a toast in when you unlock an achievement. |
| Remember menu tab | Off | Opens the inventory on the tab you last used. |

The health style is also listed as **Legacy Console** in the vanilla health style cycle. While Legacy health and mana is on, the mod selects it automatically. Turning the option off restores the style you had selected before.

## Languages

The mod is available in English, French, German, Italian, Polish, Brazilian Portuguese, Russian, Simplified Chinese and Spanish. All languages except English are machine translated. Corrections are welcome.

## Compatibility

Client-side only. The mod changes the interface, not items, recipes or world data, and it works in single player and on multiplayer clients without the server or other players installing it. Removing it leaves worlds loadable.

The Inventory tab frames the vanilla inventory instead of replacing its slot logic, so chests, shops and equipment keep their normal controls. The Crafting tab crafts through the vanilla crafting code, so recipes added by other mods appear and craft normally. The mod recreates the legacy console interface, not the old-gen world generation or bosses.

## Development

```bash
dotnet run --project tests    # pure layout and health style rules, no tModLoader needed
scripts/gate.sh               # format check, unit tests, mod build and package
scripts/smoke.sh              # headless server load and mod checks after the gate
scripts/capture.sh            # rebuild docs/screenshots on Xvfb from a fixed-seed world
python3 tools/make_art.py     # redraw the interface sprites and icons
```

`LegacyConsoleInterface/Common/LegacyHudLayout.cs` and `ConsoleMenuLayout.cs` hold the Terraria-free layout, crafting category, menu focus and radial hotbar rules tested by `tests/`, and `ResourceSetTracker.cs` holds the health style restore logic. `LegacyConsoleInterface/Common/LegacyConsoleTestSystem.cs` runs the server-side checks when `LEGACY_CONSOLE_TEST=1`. `tests/capture/LegacyConsoleCapture/` is a test-only capture helper used by `scripts/capture.sh`; it is not part of the built `.tmod`.

CI runs formatting, unit tests, the mod build with the pinned tModLoader in `scripts/tml-version.txt`, the server load smoke, actionlint, zizmor and gitleaks. A signed `vX.Y.Z` tag matching `LegacyConsoleInterface/build.txt` runs `release.yml`, which builds the mod and attaches the `.tmod` and changelog notes to the GitHub release.

Interface textures, the panel and banner sprites, and the icon are drawn as hand-placed pixel art by `tools/make_art.py` (Pillow). Store copy is in [docs/store.md](docs/store.md) and store metadata is in [docs/store.json](docs/store.json).

## Support

Free, with nothing locked behind it. If it saves you time, you can [sponsor me on GitHub](https://github.com/sponsors/cjber), which takes no fees, or [buy me a coffee on Ko-fi](https://ko-fi.com/cjber). For help or bug reports, [join me on Discord](https://discord.gg/FpHugGxRJY) or [open an issue](https://github.com/cjber/legacy-console-interface/issues).

[![Join me on Discord](https://raw.githubusercontent.com/cjber/forever-core/main/docs/discord-button.png)](https://discord.gg/FpHugGxRJY) [![Sponsor me on GitHub](https://raw.githubusercontent.com/cjber/forever-core/main/docs/github-sponsors-button.png)](https://github.com/sponsors/cjber) [![Support me on Ko-fi](https://raw.githubusercontent.com/cjber/forever-core/main/docs/kofi-button.png)](https://ko-fi.com/cjber)

Made by Cillian Berragan · [cillian.dev](https://cillian.dev/) · [GitHub](https://github.com/cjber)

[Contributing](https://github.com/cjber/.github/blob/main/CONTRIBUTING.md) · [Security](https://github.com/cjber/.github/blob/main/SECURITY.md) · [MIT License](LICENSE)
