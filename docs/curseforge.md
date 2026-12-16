# Legacy Console Interface

Bring back the Xbox 360 Terraria HUD: a top-left ten slot hotbar with a gold selection frame, health in two rows of hearts, vertical mana stars, and a blue and gold legacy panel around the inventory.

![Legacy console HUD in game](https://raw.githubusercontent.com/cjber/legacy-console-interface/main/docs/screenshots/hud.png)

![Legacy console inventory panel in game](https://raw.githubusercontent.com/cjber/legacy-console-interface/main/docs/screenshots/inventory.png)

## Features

- **Legacy hotbar:** ten blue beveled slots at the top left, numbered `1` to `0`, with stack counts, item tooltips, click to select and a gold frame around the selected slot.
- **Selected item banner:** the item name appears below the hotbar when you change slots and fades out. An option keeps it visible.
- **Legacy health and mana:** two rows of ten hearts at the top right, gold hearts for Life Fruit upgrades, and vertical blue mana stars below them. Health numbers are optional.
- **Legacy inventory panel:** the inventory is framed by a full-screen blue and gold console panel with a header and footer. Crafting, chests, shops and equipment still work normally.
- **Client config:** toggle each part of the interface, keep the item name visible, show health numbers and scale the hotbar from 75 to 125 percent.

## Usage

1. Install the `.tmod` file and enable **Legacy Console Interface** in Workshop > Manage Mods.
2. Enter a world: the hotbar, hearts and mana stars use the legacy console layout straight away.
3. Change slots to see the selected item banner, and press Esc to see the legacy inventory panel.
4. Open Settings > Mod Configuration > Legacy Console Interface to turn any part on or off or change the hotbar scale.

![Legacy Console Interface settings](https://raw.githubusercontent.com/cjber/legacy-console-interface/main/docs/screenshots/config.png)

## Compatibility

Requires tModLoader for Terraria 1.4.4. Client-side only: it does not change gameplay, items, recipes, drops or world data, and works on multiplayer clients. It recreates the legacy console HUD and inventory look, not old-gen world generation or Xbox controller menus.

Source, issues and changelog: https://github.com/cjber/legacy-console-interface
