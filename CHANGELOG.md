# Changelog

All notable changes to this project are documented here, in [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) form.

## [Unreleased]

### Added

- Inventory and Crafting tabs on the inventory panel. Switch with a click, LT and RT on a controller, or the Next and Previous menu tab keys (suggested X and Z).
- Console crafting tab: category icons, a grid of everything you can craft right now, and a panel showing the ingredients you have against what is needed, the crafting station and other requirements. It works with the D-pad, the movement keys or the mouse; hold the craft button to keep crafting.
- Crafted items go straight into your inventory, with an option to keep them on the cursor as in vanilla.
- Radial hotbar: hold the Radial hotbar key (suggested V) to pick a hotbar slot from a ring with the mouse or the left stick.
- Footer hints that list the keys for the current tab from your own key bindings and switch to controller buttons on a gamepad.
- Options for the crafting tab, crafting into the inventory, remembering the last tab and the radial hotbar.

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
