# Legacy Console Interface

Gives Terraria 1.4.4 the Xbox 360 console interface through tModLoader. Your ten hotbar slots move to the top left with a gold frame on the selected slot, life becomes two rows of hearts and mana becomes a column of blue stars at the top right, the selected item name appears briefly below the hotbar, and the inventory sits in a blue and gold console panel.

![The console hotbar, selected item banner, hearts and mana stars in a forest camp](https://raw.githubusercontent.com/cjber/legacy-console-interface/main/docs/screenshots/hud.png)

The hotbar at the top left with the selected slot framed in gold, the item name below it, and hearts and mana stars at the top right.

## Hotbar and item banner

The hotbar has ten pixel-art slots labelled `1` to `0`, with stack counts and the vanilla item icons. Pick a slot with the number keys, the mouse wheel or a click. Hovering a slot shows the item tooltip. The selected slot has a bright gold frame, and the item name appears below the row and fades after three seconds.

The banner duration runs from one to six seconds, or you can keep the selected item name visible all the time. You can also centre the hotbar, scale it from 75 to 125 percent and set its opacity from 50 to 100 percent.

## Health and mana

Life is drawn as two rows of ten hearts at the top right. Hearts beyond 400 life turn gold as Life Fruit raises your maximum, and partly filled hearts and stars show the exact current value. Mana is a vertical column of blue stars below the hearts. You can scale both from 75 to 125 percent and optionally show current and maximum life as numbers below the hearts.

The health style is also registered in the vanilla health style cycle as **Legacy Console**. While the option is on, the mod selects it automatically; turning it off restores the style you had selected before.

![The console panel behind the vanilla inventory slots](https://raw.githubusercontent.com/cjber/legacy-console-interface/main/docs/screenshots/inventory.png)

The console panel behind the vanilla inventory, with the equipment, crafting and Settings controls still in place.

## Inventory panel

Opening the inventory shows a dark navy panel with a gold and blue pixel border, the title at the top and an `Esc  Back` hint in the footer. The vanilla inventory slots, equipment, crafting, chests, shops and Settings button are drawn on top and keep working as normal.

![The Legacy Console Interface settings page in tModLoader](https://raw.githubusercontent.com/cjber/legacy-console-interface/main/docs/screenshots/config.png)

All settings in one page under Settings > Mod Configuration > Legacy Console Interface.

## Settings and compatibility

Every part can be switched off separately under **Settings > Mod Configuration > Legacy Console Interface**: the legacy hotbar, the selected item banner, the health and mana display and the inventory panel. Changes apply straight away.

Requires tModLoader for Terraria 1.4.4. Client-side only: the mod changes drawing, not gameplay, items, recipes or world data, and works in single player and on multiplayer clients without the server or other players installing it. It recreates the legacy console HUD and inventory look, not the old-gen world generation, bosses or Xbox controller menus.

Source, issues and changelog: https://github.com/cjber/legacy-console-interface
