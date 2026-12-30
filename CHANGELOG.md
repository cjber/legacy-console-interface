# Changelog

All notable changes to this project are documented here, in [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) form.

## [Unreleased]

## [1.4.0] - 2026-12-30

### Added

- Machine translations for French, German, Italian, Polish, Brazilian Portuguese, Russian, Simplified Chinese and Spanish.

## [1.3.2] - 2026-12-23

### Fixed

- The inventory tabs sit above the game's map buttons, so clicking Achievements at 1280x720 opens the tab instead of the full map. The panel title moved to the footer.
- On a narrow UI, such as 800x600, the inventory tabs shrink to fit, so the Achievements tab no longer sits off screen.

## [1.3.1] - 2026-12-21

### Fixed

- The achievement unlock toast waits while the inventory is open and pauses with the game, so it no longer covers the menu controls.
- Crafting and menu navigation respond to the mouse and keyboard while Autopause is on.
- Crafting uses the recipe under the pointer when you click. Dragging across gaps or hiding the interface cancels a hold.
- The selected item banner moves below active buff icons, so the item name no longer covers them.

## [1.3.0] - 2026-12-18

### Added

- Achievements tab beside Inventory and Crafting: every achievement with a locked or unlocked badge, its points, an overall score and progress bar, and a detail panel. Move with the movement keys, D-pad or mouse wheel, or click a row.
- Unlock toast: a gold and blue banner slides up from the bottom of the screen with the achievement's name and points. Turn it off with the new Achievement toast option.
- Hand-drawn badge frames, category emblems, padlock, points coin and toast frame.

### Fixed

- The vanilla achievement advisor icon is hidden while the console tab row is shown, so it no longer covers the tabs.
- While the inventory is open the hearts sit below the tab row and the mana stars run in one row under them, so neither draws over the tabs, the loadout buttons or the armour, vanity and dye slots. The crafting tab hides them to keep its detail panel clear.

### Changed

- The Crafting tab now leads the gallery and README; the forest HUD shot moved down beside the hotbar section.
- The crafting detail panel lists the selected item's damage, speed, knockback, tool power, defence and description under its ingredients and station.
- The mod icon is now the heart sprite alone on a plain background.
- The panel footer is taller so the vanilla Settings button sits inside it instead of across its top line.

## [1.2.0] - 2026-12-17

### Added

- Inventory and Crafting tabs on the inventory panel: switch with a click, LT and RT on a controller, or the Next and Previous menu tab keys (suggested X and Z, set them under Settings > Controls).
- Console crafting tab: category icons, a grid of what you can craft now, and a panel showing ingredients you have against what is needed. Works with the D-pad, movement keys or mouse; hold the craft button to keep crafting a stackable item.
- Crafted items go straight into your inventory, with an option to keep them on the cursor.
- Radial hotbar: hold the Radial hotbar key (suggested V) to pick a slot from a ring with the mouse or left stick.
- Footer hints list the keys for the current tab from your own bindings, and switch to controller buttons on a gamepad.
- New options for the crafting tab, crafting into the inventory, remembering the last tab and the radial hotbar.

### Changed

- Redrew the hotbar slots, selected slot frame, hearts, mana stars, inventory panel, selected item banner and icons as hand-placed pixel art.
- The inventory panel now fills the screen with a gold and blue pixel border, a title and a footer hint.
- Grouped the configuration options under Hotbar, Health and mana, and Menus headings.

## [1.1.0] - 2026-12-17

### Added

- Centre hotbar option, allowing the ten slot hotbar to sit at the top centre.
- Health and mana scale option, allowing the hearts, mana stars and health text to scale from 75 to 125 percent.
- Selected item banner duration option, from 1 to 6 seconds.
- Hotbar opacity option, from 50 to 100 percent.

### Changed

- Turning off the legacy health and mana option now restores the health style you had selected before instead of always switching to Fancy.
- Reworded the mod description and configuration text.

### Fixed

- Partially eaten Life Fruit now turns the matching number of hearts gold instead of waiting for maximum life.

## [1.0.0] - 2026-12-16

### Added

- Legacy console hotbar: a ten slot top-left Xbox 360 style hotbar with blue beveled slots, a gold selected frame, slot number labels, stack counts, hover tooltips and click to select.
- Legacy console health and mana display: two rows of hearts at the top right, with gold Life Fruit hearts, and vertical blue mana stars below them, plus optional health numbers.
- Selected item banner below the hotbar that briefly shows the item name after changing slots, with an option to keep it visible.
- Legacy inventory panel: a blue and gold framed console style backdrop, header and footer around the vanilla inventory screen.
- Client config with toggles for each interface part, a hotbar scale slider from 75 to 125 percent, and the legacy health style registered as Legacy Console.
