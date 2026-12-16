# Legacy Console Interface

Bring the Xbox 360 Terraria interface to tModLoader 1.4.4. The mod moves your hotbar to the top left with ten blue slots and a gold selection frame, draws your life as two rows of hearts and mana as vertical blue stars at the top right, and wraps the inventory in a blue and gold console panel.

![The legacy hotbar, selected item banner, hearts and mana stars in game](https://raw.githubusercontent.com/cjber/legacy-console-interface/main/docs/screenshots/hud.png)

The selected item name appears below the hotbar when you change slots and fades out.

![The legacy inventory panel around the vanilla inventory slots](https://raw.githubusercontent.com/cjber/legacy-console-interface/main/docs/screenshots/inventory.png)

The panel frames the vanilla inventory, so crafting, chests, shops and equipment slots keep their normal controls.

![Legacy Console Interface settings in tModLoader](https://raw.githubusercontent.com/cjber/legacy-console-interface/main/docs/screenshots/config.png)

## Features

- Legacy hotbar: ten slots at the top left with key labels `1` to `0`, stack counts, item tooltips, click to select and a gold frame around the selected slot.
- Selected item banner: shows the selected item name below the hotbar and fades it out. You can change how long it stays or keep it visible.
- Legacy health and mana: two rows of hearts at the top right with gold hearts for Life Fruit upgrades, vertical blue mana stars below them, and optional health numbers.
- Legacy inventory panel: a full-screen blue and gold frame, header and footer around the vanilla inventory.
- Settings: turn each part on or off, centre the hotbar, set its opacity, change the banner duration, show health numbers, and scale the hotbar and resource display from 75 to 125 percent.

## Usage

1. Install the `.tmod` file and enable **Legacy Console Interface** in Workshop > Manage Mods.
2. Enter a world: the hotbar, hearts and mana stars use the legacy console layout straight away.
3. Change slots to see the selected item banner, and press Esc to see the legacy inventory panel.
4. Open Settings > Mod Configuration > Legacy Console Interface to change any part of the interface.

## Compatibility

Requires tModLoader for Terraria 1.4.4. Client-side only: it changes drawing, not gameplay, items, recipes or world data, and works in single player and on multiplayer clients.

It recreates the legacy console HUD and inventory look, not the old-gen world generation, bosses or Xbox controller menus.

Source, issues and changelog: https://github.com/cjber/legacy-console-interface
