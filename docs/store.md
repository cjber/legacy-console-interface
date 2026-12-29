# Legacy Console Interface

Gives Terraria 1.4.4 the Xbox 360 console interface through tModLoader. Your ten hotbar slots move to the top left with a gold frame on the selected slot, life becomes two rows of hearts and mana becomes a column of blue stars at the top right, the selected item name appears briefly below the hotbar, and the inventory sits in a blue and gold console panel with Inventory, Crafting and Achievements tabs. The Crafting tab is a console style crafting screen you can drive with a controller, the movement keys or the mouse, and a radial hotbar opens while you hold its key.

![The Crafting tab with category icons, a recipe grid and the selected item's ingredients](https://raw.githubusercontent.com/cjber/legacy-console-interface/main/docs/screenshots/crafting.png)

The Crafting tab next to a furnace, work bench and anvil. Iron Broadsword is selected: it needs eight Iron Bars at an anvil, and its damage, speed and knockback show under Stats.

## Hotbar and item banner

![The console hotbar, selected item banner, hearts and mana stars in a forest camp](https://raw.githubusercontent.com/cjber/legacy-console-interface/main/docs/screenshots/hud.png)

The hotbar at the top left with the selected slot framed in gold, the item name below it, and hearts and mana stars at the top right.

The hotbar has ten pixel-art slots labelled `1` to `0`, with stack counts and the vanilla item icons. Pick a slot with the number keys, the mouse wheel or a click. Hovering a slot shows the item tooltip. The selected slot has a bright gold frame, and the item name appears below the row and fades after three seconds.

The banner duration runs from one to six seconds, or you can keep the selected item name visible all the time. You can also centre the hotbar, scale it from 75 to 125 percent and set its opacity from 50 to 100 percent.

## Health and mana

Life is drawn as two rows of ten hearts at the top right. Hearts beyond 400 life turn gold as Life Fruit raises your maximum, and partly filled hearts and stars show the exact current value. Mana is a vertical column of blue stars below the hearts. You can scale both from 75 to 125 percent and optionally show current and maximum life as numbers below the hearts.

The health style is also registered in the vanilla health style cycle as **Legacy Console**. While the option is on, the mod selects it automatically; turning it off restores the style you had selected before.

![The console panel behind the vanilla inventory slots](https://raw.githubusercontent.com/cjber/legacy-console-interface/main/docs/screenshots/inventory.png)

The console panel behind the vanilla inventory, with the equipment and crafting controls still in place.

## Inventory panel

Opening the inventory shows a dark navy panel with a gold and blue pixel border, three tabs at the top, and a footer with the title and the keys for the current tab. The footer reads your own key bindings and shows controller buttons when you use a gamepad. On the Inventory tab the vanilla inventory slots, equipment, chests, shops and Settings button are drawn on top and keep working as normal.

## Crafting tab

Click the Crafting tab, press RT on a controller, or press your Next menu tab key to switch to Crafting. A row of category icons sits at the top (All, Tools, Weapons, Armour, Accessories, Potions and food, Building and furniture, Materials), with a grid below of everything you can craft right now in that category. Move with the movement keys, the D-pad or the left stick; moving up from the top row selects the categories.

The panel on the right shows the selected item, each ingredient with how many you have against how many it needs, the crafting station and any other requirement, with anything missing in red. Press Space, A or click to craft once, or hold it to keep crafting. Crafted items go straight into your inventory unless you turn that off. Crafting uses the vanilla rules and recipes, including recipes from other mods.

## Achievements tab

![The Achievements tab: a score bar, a list of achievements with badges, and the selected achievement's details](https://raw.githubusercontent.com/cjber/legacy-console-interface/main/docs/screenshots/achievements.png)

The Achievements tab with a score, the list sorted with unlocked entries first, and the selected achievement described on the right.

A third tab lists every vanilla achievement with a pixel badge: gold and lit once unlocked, dim with a padlock while locked. Each of the four categories has its own emblem (Slayer, Collector, Explorer, Challenger) and a fixed worth in points, and the bar at the top shows your total and how many you have unlocked. Move with the movement keys, the D-pad or the mouse wheel, and the panel beside the list shows the selected achievement's description, category and points.

![The unlock toast sliding in at the bottom of the screen](https://raw.githubusercontent.com/cjber/legacy-console-interface/main/docs/screenshots/toast.png)

Unlocking an achievement slides a small console style toast in at the bottom of the screen with its name and points, then fades. Turn it off with **Achievement toast** in the mod configuration.

## Radial hotbar

![The radial hotbar: ten hotbar slots in a ring in the middle of the screen, with one slot aimed](https://raw.githubusercontent.com/cjber/legacy-console-interface/main/docs/screenshots/radial.png)

The radial hotbar while its key is held. The slot you point at is framed and its name shows in the middle.

Hold the Radial hotbar key to open a ring of your ten hotbar slots around the middle of the screen. Point at a slot with the mouse or the left stick and let go to select it. tModLoader leaves mod keys unbound, so set it first under Settings > Controls > Mod controls; V is suggested, and a controller button works too.

## Languages

The mod is available in English, French, German, Italian, Polish, Brazilian Portuguese, Russian, Simplified Chinese and Spanish. All languages except English are machine translated. Corrections are welcome.

## Settings and compatibility

Every part can be switched off separately under **Settings > Mod Configuration > Legacy Console Interface**: the legacy hotbar, the selected item banner, the radial hotbar, the health and mana display, the inventory panel and the crafting tab. You can also choose whether crafted items land on the cursor and whether the inventory reopens on the last tab. Changes apply straight away.

Requires tModLoader for Terraria 1.4.4. Client-side only: the mod changes the interface, not items, recipes or world data, and works in single player and on multiplayer clients without the server or other players installing it. It recreates the legacy console interface, not the old-gen world generation or bosses.

Source, issues and changelog: https://github.com/cjber/legacy-console-interface

## Support

Free, with nothing locked behind it. If it saves you time, you can [sponsor me on GitHub](https://github.com/sponsors/cjber), which takes no fees, or [buy me a coffee on Ko-fi](https://ko-fi.com/cjber). For help or bug reports, [join me on Discord](https://discord.gg/FpHugGxRJY) or [open an issue](https://github.com/cjber/legacy-console-interface/issues).

[![Join me on Discord](https://raw.githubusercontent.com/cjber/forever-core/main/docs/discord-button.png)](https://discord.gg/FpHugGxRJY) [![Sponsor me on GitHub](https://raw.githubusercontent.com/cjber/forever-core/main/docs/github-sponsors-button.png)](https://github.com/sponsors/cjber) [![Support me on Ko-fi](https://raw.githubusercontent.com/cjber/forever-core/main/docs/kofi-button.png)](https://ko-fi.com/cjber)

Made by Cillian Berragan · [cillian.dev](https://cillian.dev/) · [GitHub](https://github.com/cjber)
