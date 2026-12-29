using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI;
using Terraria.GameInput;
using Terraria.Graphics.Capture;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Map;
using Terraria.ModLoader;
using Terraria.UI;

namespace LegacyConsoleInterface.Common;

/// <summary>
/// The console menus: Inventory, Crafting and Achievements tabs on the legacy panel, the console crafting screen
/// driven by the D-pad, the movement keys or the mouse, and the hold-to-open radial hotbar.
/// </summary>
public class ConsoleMenuSystem : ModSystem
{
    private const string Ui = "Mods.LegacyConsoleInterface.UI.";

    // Vanilla items whose icons stand for each crafting category, in CraftCategory order.
    private static readonly int[] CategoryIcons =
    {
        ItemID.WorkBench,
        ItemID.CopperPickaxe,
        ItemID.CopperShortsword,
        ItemID.CopperHelmet,
        ItemID.HermesBoots,
        ItemID.LesserHealingPotion,
        ItemID.GrayBrick,
        ItemID.IronBar,
    };

    public static ModKeybind PreviousTabKey { get; private set; }
    public static ModKeybind NextTabKey { get; private set; }
    public static ModKeybind RadialHotbarKey { get; private set; }

    public static MenuTab Tab { get; private set; } = MenuTab.Inventory;
    public static bool RadialOpen { get; private set; }

    private static readonly CraftingNavigator Navigator = new();
    private static readonly List<int> Recipes = new();
    private static int columns = 1;
    private static int visibleRows = 1;
    private static int firstRow;
    private static HudRect gridArea;
    private static int craftHeldTicks = -1;
    private static int heldRecipe = -1;
    private enum CraftTrigger { Pointer, Jump, Gamepad }
    private static CraftTrigger craftTrigger;
    private static bool inventoryWasOpen;
    private static string hintKey = "";
    private static int radialHover = -1;

    public override void Load()
    {
        PreviousTabKey = KeybindLoader.RegisterKeybind(Mod, "PreviousMenuTab", "Z");
        NextTabKey = KeybindLoader.RegisterKeybind(Mod, "NextMenuTab", "X");
        RadialHotbarKey = KeybindLoader.RegisterKeybind(Mod, "RadialHotbar", "V");
    }

    public override void Unload()
    {
        PreviousTabKey = null;
        NextTabKey = null;
        RadialHotbarKey = null;
        Tab = MenuTab.Inventory;
        RadialOpen = false;
        Recipes.Clear();
        LegacyDraw.Unload();
    }

    private static LegacyUiConfig Config => ModContent.GetInstance<LegacyUiConfig>();

    /// <summary>True when the panel shows Inventory and Crafting tabs.</summary>
    public static bool TabsEnabled
    {
        get
        {
            LegacyUiConfig config = Config;
            return config != null && config.Enabled && config.LegacyInventoryPanel && config.ConsoleCraftingMenu;
        }
    }

    /// <summary>True while the console crafting screen replaces the vanilla inventory.</summary>
    public static bool CraftingShown =>
        Tab == MenuTab.Crafting && TabsEnabled && Main.playerInventory && !Main.gameMenu && !Main.dedServ;

    /// <summary>True while a console tab other than Inventory replaces the vanilla inventory.</summary>
    public static bool MenuContentShown =>
        Tab != MenuTab.Inventory && TabsEnabled && Main.playerInventory && !Main.gameMenu && !Main.dedServ;

    internal static bool DrawMenuContent() => Tab == MenuTab.Achievements ? AchievementMenu.Draw() : DrawCrafting();

    private static void ClearPendingCraft()
    {
        craftHeldTicks = -1;
        heldRecipe = -1;
    }

    /// <summary>Reads menu input once per update, including paused inventory updates.</summary>
    internal static void ProcessInput(Player player)
    {
        if (Main.hideUI || CaptureManager.Instance.Active)
        {
            RadialOpen = false;
            radialHover = -1;
            ClearPendingCraft();
            return;
        }

        LegacyUiConfig config = Config;
        if (config == null)
            return;

        UpdateRadial(player, config);

        if (!Main.playerInventory)
        {
            if (inventoryWasOpen && !config.RememberMenuTab)
                Tab = MenuTab.Inventory;
            inventoryWasOpen = false;
            ClearPendingCraft();
            gridArea = default;
            hintKey = "";
            return;
        }
        inventoryWasOpen = true;
        if (!TabsEnabled)
        {
            Tab = MenuTab.Inventory;
            return;
        }

        TriggersSet pressed = PlayerInput.Triggers.JustPressed;
        int direction = 0;
        if (PreviousTabKey?.JustPressed == true || (PlayerInput.UsingGamepadUI && pressed.HotbarMinus))
            direction = -1;
        else if (NextTabKey?.JustPressed == true || (PlayerInput.UsingGamepadUI && pressed.HotbarPlus))
            direction = 1;
        if (direction != 0)
            SwitchTab(ConsoleMenuLayout.CycleTab(Tab, direction));

        if (!CraftingShown)
        {
            ClearPendingCraft();
            gridArea = default;
            if (Tab == MenuTab.Achievements)
                AchievementMenu.ProcessInput(pressed);
            return;
        }

        RebuildRecipes();
        Navigator.Clamp(Recipes.Count);
        int dx = (pressed.Left || pressed.MenuLeft ? -1 : 0) + (pressed.Right || pressed.MenuRight ? 1 : 0);
        int dy = (pressed.Up || pressed.MenuUp ? -1 : 0) + (pressed.Down || pressed.MenuDown ? 1 : 0);
        if (dx != 0 || dy != 0)
        {
            CraftCategory before = Navigator.Category;
            Navigator.Move(dx, dy, Recipes.Count, columns);
            if (Navigator.Category != before)
                RebuildRecipes();
            SoundEngine.PlaySound(SoundID.MenuTick);
        }

        bool gamepad = PlayerInput.UsingGamepadUI;
        // Match PlayerInput.SetZoom_UI rounding at fractional UI scales.
        float scale = 1f / Main.UIScale;
        int hoveredCell = gamepad
            ? -1
            : ConsoleMenuLayout.CellAt((int)(PlayerInput.MouseX * scale), (int)(PlayerInput.MouseY * scale),
                gridArea, columns, visibleRows, firstRow, Recipes.Count);
        bool clicked = pressed.MouseLeft && hoveredCell >= 0;
        if (clicked)
            Navigator.SetFocus(hoveredCell, Recipes.Count);

        if (Navigator.OnCategories || Recipes.Count == 0)
        {
            ClearPendingCraft();
            return;
        }

        int focused = Recipes[Navigator.Focus];
        if (clicked || pressed.Jump || (gamepad && pressed.MouseLeft))
        {
            craftTrigger = clicked ? CraftTrigger.Pointer : pressed.Jump ? CraftTrigger.Jump : CraftTrigger.Gamepad;
            heldRecipe = focused;
            craftHeldTicks = 0;
        }
        else
        {
            TriggersSet held = PlayerInput.Triggers.Current;
            bool stillHeld = craftTrigger switch
            {
                CraftTrigger.Pointer => held.MouseLeft && hoveredCell == Navigator.Focus,
                CraftTrigger.Jump => held.Jump,
                _ => gamepad && held.MouseLeft,
            };
            if (!stillHeld || heldRecipe != focused)
            {
                ClearPendingCraft();
                return;
            }
            craftHeldTicks++;
        }

        // A hold may repeat only the recipe it started on, and only for stackable results.
        Recipe recipe = Main.recipe[focused];
        if ((craftHeldTicks == 0 || recipe.createItem.maxStack > 1) && ConsoleMenuLayout.ShouldCraftWhileHeld(craftHeldTicks))
            TryCraft(player, recipe, config);
    }

    private static void SwitchTab(MenuTab tab)
    {
        if (tab == Tab)
            return;
        Tab = tab;
        ClearPendingCraft();
        gridArea = default;
        hintKey = "";
        SoundEngine.PlaySound(SoundID.MenuTick);
        if (tab == MenuTab.Crafting)
            Recipe.FindRecipes();
        if (tab == MenuTab.Achievements)
            AchievementMenu.Enter();
    }

    private static void RebuildRecipes()
    {
        Recipes.Clear();
        for (int i = 0; i < Main.numAvailableRecipes; i++)
        {
            int index = Main.availableRecipe[i];
            Recipe recipe = Main.recipe[index];
            if (recipe?.createItem != null && ConsoleMenuLayout.InCategory(Navigator.Category, ConsoleMenuLayout.Classify(Traits(recipe.createItem))))
                Recipes.Add(index);
        }
    }

    internal static ItemTraits Traits(Item item) => new(
        IsTool: item.pick > 0 || item.axe > 0 || item.hammer > 0 || item.fishingPole > 0,
        DealsDamage: item.damage > 0,
        IsArmor: item.headSlot >= 0 || item.bodySlot >= 0 || item.legSlot >= 0,
        IsAccessory: item.accessory,
        IsPotion: item.consumable && (item.buffType > 0 || item.healLife > 0 || item.healMana > 0 || item.potion),
        PlacesTileOrWall: item.createTile > -1 || item.createWall > WallID.None);

    private static void TryCraft(Player player, Recipe recipe, LegacyUiConfig config)
    {
        // With an item in the Guide's slot the list shows every recipe that uses it, craftable or not.
        if (!Main.guideItem.IsAir)
        {
            hintKey = "GuideSlotHint";
            return;
        }
        if (!player.ItemTimeIsZero || player.itemAnimation > 0 || player.HasLockedInventory())
            return;

        // The same rule vanilla crafting uses: the cursor must be empty or hold a stack the result joins.
        Item held = Main.mouseItem;
        bool fits = held.IsAir
            || (held.type == recipe.createItem.type && ItemLoader.CanStack(held, recipe.createItem) && held.stack + recipe.createItem.stack <= held.maxStack);
        if (!fits)
        {
            hintKey = "HoldingItemHint";
            return;
        }

        hintKey = "";
        bool cursorWasEmpty = held.IsAir;
        Main.CraftItem(recipe);
        if (config.CraftIntoInventory && cursorWasEmpty && !Main.mouseItem.IsAir)
            Main.mouseItem = player.GetItem(Main.myPlayer, Main.mouseItem, GetItemSettings.InventoryUIToInventorySettingsShowAsNew);
        Recipe.FindRecipes();
        RebuildRecipes();
        Navigator.Clamp(Recipes.Count);
    }

    private static void UpdateRadial(Player player, LegacyUiConfig config)
    {
        bool allowed = config.Enabled && config.RadialHotbar && !Main.playerInventory && !player.dead && !player.ghost;
        if (allowed && RadialHotbarKey?.Current == true)
        {
            if (!RadialOpen)
                radialHover = -1;
            RadialOpen = true;
            return;
        }
        if (RadialOpen && allowed && radialHover >= 0 && radialHover != player.selectedItem)
            player.changeItem = radialHover;
        RadialOpen = false;
        radialHover = -1;
    }

    /// <summary>Draws the tab row on the legacy panel and handles tab clicks.</summary>
    internal static void DrawTabs(SpriteBatch spriteBatch, HudRect panel)
    {
        if (!TabsEnabled)
            return;
        for (int index = 0; index < ConsoleMenuLayout.TabCount; index++)
        {
            MenuTab tab = (MenuTab)index;
            HudRect rect = ConsoleMenuLayout.TabRect(index, panel);
            bool active = tab == Tab;
            bool hovered = rect.Contains(Main.mouseX, Main.mouseY) && !PlayerInput.UsingGamepadUI;
            if (hovered)
            {
                Main.LocalPlayer.mouseInterface = true;
                if (Main.mouseLeft && Main.mouseLeftRelease)
                    SwitchTab(tab);
            }
            float alpha = active ? 1f : hovered ? 0.85f : 0.6f;
            string name = Language.GetTextValue(Ui + "Tab" + tab);
            LegacyDraw.DrawBanner(spriteBatch, rect, name, 0.8f, active ? LegacyDraw.Gold : LegacyDraw.PaleBlue, alpha);
        }
    }

    /// <summary>The footer line for the panel, built from the player's current key assignments.</summary>
    internal static string FooterText()
    {
        bool gamepad = PlayerInput.UsingGamepadUI;
        InputMode mode = gamepad ? InputMode.XBoxGamepadUI : InputMode.Keyboard;
        Dictionary<string, List<string>> keys = PlayerInput.CurrentProfile.InputModes[mode].KeyStatus;
        IEnumerable<string> Bound(params string[] triggers) =>
            triggers.SelectMany(trigger => keys.TryGetValue(trigger, out List<string> list) ? list : Enumerable.Empty<string>());
        string KeysLabel(IEnumerable<string> bound, int max = 4) =>
            ConsoleMenuLayout.KeysLabel(bound, key => Language.GetTextValue(Ui + "Buttons." + key), max);
        string Hint(string label, string action) =>
            string.IsNullOrEmpty(label) ? "" : label + " " + Language.GetTextValue(Ui + "Hints." + action);

        var parts = new List<string>();
        if (CraftingShown)
        {
            parts.Add(Hint(gamepad
                ? KeysLabel(Bound("MenuUp", "Up"), 2)
                : KeysLabel(Bound("Up", "Left", "Down", "Right")), "Move"));
            parts.Add(Hint(KeysLabel(Bound(gamepad ? "MouseLeft" : "Jump"), 1), "Craft"));
        }
        if (Tab == MenuTab.Achievements)
            parts.Add(Hint(gamepad
                ? KeysLabel(Bound("MenuUp", "Up"), 2)
                : KeysLabel(Bound("Up", "Down")), "Move"));
        if (TabsEnabled)
        {
            string tabs = gamepad
                ? KeysLabel(Bound("HotbarMinus", "HotbarPlus"))
                : KeysLabel(new[] { PreviousTabKey, NextTabKey }
                    .Where(key => key != null)
                    .Select(key => key.GetAssignedKeys(InputMode.Keyboard).FirstOrDefault()));
            parts.Add(Hint(tabs, "SwitchTab"));
        }
        parts.Add(Hint(KeysLabel(Bound("Inventory"), 1), "Back"));
        return string.Join("      ", parts.Where(part => part.Length > 0));
    }

    /// <summary>Draws the console crafting screen in place of the vanilla inventory.</summary>
    internal static bool DrawCrafting()
    {
        if (!CraftingShown)
        {
            gridArea = default;
            return true;
        }
        Player player = Main.LocalPlayer;
        SpriteBatch spriteBatch = Main.spriteBatch;
        HudRect panel = LegacyHudLayout.PanelBounds(Main.screenWidth, Main.screenHeight);
        HudRect area = ConsoleMenuLayout.CraftingArea(panel);
        if (area.Width <= 0f || area.Height <= 0f)
        {
            gridArea = default;
            return true;
        }
        player.mouseInterface = true;
        bool mouse = !PlayerInput.UsingGamepadUI;

        RebuildRecipes();
        Navigator.Clamp(Recipes.Count);
        DrawCategories(spriteBatch, area, mouse);

        HudRect grid = ConsoleMenuLayout.GridArea(area);
        gridArea = grid;
        columns = ConsoleMenuLayout.GridColumns(grid);
        visibleRows = ConsoleMenuLayout.GridRows(grid);

        int wheel = PlayerInput.ScrollWheelDeltaForUI;
        if (wheel != 0 && grid.Contains(Main.mouseX, Main.mouseY))
        {
            PlayerInput.ScrollWheelDeltaForUI = 0;
            Navigator.Move(0, wheel > 0 ? -1 : 1, Recipes.Count, columns);
        }
        firstRow = ConsoleMenuLayout.ScrollToShow(Navigator.Focus, columns, visibleRows, firstRow);
        int totalRows = (Recipes.Count + columns - 1) / columns;
        firstRow = Math.Clamp(firstRow, 0, Math.Max(0, totalRows - visibleRows));

        int hoveredCell = mouse
            ? ConsoleMenuLayout.CellAt(Main.mouseX, Main.mouseY, grid, columns, visibleRows, firstRow, Recipes.Count)
            : -1;
        int start = firstRow * columns;
        int end = Math.Min(Recipes.Count, start + visibleRows * columns);
        for (int index = start; index < end; index++)
        {
            Item result = Main.recipe[Recipes[index]].createItem;
            HudRect cell = ConsoleMenuLayout.CellRect(index, firstRow, grid, columns);
            bool focused = !Navigator.OnCategories && index == Navigator.Focus;
            LegacyDraw.DrawItemSlot(spriteBatch, cell, result, focused, index == hoveredCell, 1f, 1f);
        }
        if (hoveredCell >= 0)
        {
            Item shown = Main.recipe[Recipes[hoveredCell]].createItem;
            ItemSlot.MouseHover(ref shown, ItemSlot.Context.CraftingMaterial);
        }
        if (totalRows > visibleRows)
            DrawScrollBar(spriteBatch, grid, totalRows);

        HudRect detail = ConsoleMenuLayout.DetailArea(area);
        if (Recipes.Count == 0)
            DrawWrapped(spriteBatch, Language.GetTextValue(Ui + "NoRecipes"), grid.X, grid.Y + 4f, grid.Width, LegacyDraw.PaleBlue, 0.8f);
        else
            DrawDetail(spriteBatch, player, detail, Main.recipe[Recipes[Navigator.Focus]]);
        return true;
    }

    private static void DrawCategories(SpriteBatch spriteBatch, HudRect area, bool mouse)
    {
        CraftCategory[] categories = ConsoleMenuLayout.Categories;
        for (int index = 0; index < categories.Length; index++)
        {
            HudRect rect = ConsoleMenuLayout.CategoryRect(index, area);
            bool hovered = mouse && rect.Contains(Main.mouseX, Main.mouseY);
            if (hovered && Main.mouseLeft && Main.mouseLeftRelease)
            {
                Navigator.SetCategory(categories[index]);
                SoundEngine.PlaySound(SoundID.MenuTick);
                RebuildRecipes();
            }
            bool selected = categories[index] == Navigator.Category;
            Item icon = ContentSamples.ItemsByType[CategoryIcons[index]];
            LegacyDraw.DrawItemSlot(spriteBatch, rect, icon, selected && Navigator.OnCategories, hovered || (selected && !Navigator.OnCategories), 1f, selected || hovered ? 1f : 0.7f);
        }

        string label = Language.GetTextValue(Ui + "Categories." + Navigator.Category);
        LegacyDraw.DrawText(spriteBatch, label, area.X, area.Y + ConsoleMenuLayout.CellSize + 4f, LegacyDraw.Gold, 0.8f);
    }

    private static void DrawScrollBar(SpriteBatch spriteBatch, HudRect grid, int totalRows)
    {
        float trackX = grid.X + columns * ConsoleMenuLayout.CellPitch + 2f;
        float trackHeight = visibleRows * ConsoleMenuLayout.CellPitch - ConsoleMenuLayout.CellGap;
        LegacyDraw.FillRect(spriteBatch, trackX, grid.Y, 4f, trackHeight, LegacyDraw.FooterFill);
        float thumbHeight = Math.Max(12f, trackHeight * visibleRows / totalRows);
        float thumbY = grid.Y + (trackHeight - thumbHeight) * firstRow / Math.Max(1, totalRows - visibleRows);
        LegacyDraw.FillRect(spriteBatch, trackX, thumbY, 4f, thumbHeight, LegacyDraw.Gold);
    }

    private static void DrawDetail(SpriteBatch spriteBatch, Player player, HudRect detail, Recipe recipe)
    {
        Texture2D banner = LegacyDraw.Texture("LegacyBanner");
        LegacyDraw.FillRect(spriteBatch, detail, LegacyDraw.FooterFill * 0.9f);
        if (banner != null)
            LegacyDraw.DrawNineSliceFrame(spriteBatch, banner, detail, LegacyHudLayout.BannerBorder, Color.White);

        float x = detail.X + 14f;
        float width = detail.Width - 28f;
        float y = detail.Y + 14f;
        Item result = recipe.createItem;
        LegacyDraw.DrawItemSlot(spriteBatch, new HudRect(x, y, LegacyHudLayout.SlotSize, LegacyHudLayout.SlotSize), result, true, false, 1f, 1f);
        string name = result.stack > 1 ? result.Name + " (" + result.stack + ")" : result.Name;
        LegacyDraw.DrawText(spriteBatch, name, x + LegacyHudLayout.SlotSize + 10f, y + 9f, ItemRarity.GetColor(result.rare), 0.9f);
        y += LegacyHudLayout.SlotSize + 14f;

        y = DrawHeading(spriteBatch, "Ingredients", x, y);
        foreach (Item required in recipe.requiredItem)
        {
            if (required == null || required.IsAir)
                continue;
            ItemSlot.DrawItemIcon(required, ItemSlot.Context.CraftingMaterial, spriteBatch, new Vector2(x + 12f, y + 11f), 0.8f, 22f, Color.White);
            string label = recipe.ProcessGroupsForText(required.type, out string groupName) ? groupName : required.Name;
            int have = CountOwned(player, recipe, required.type);
            string count = have + " / " + required.stack;
            Vector2 countSize = LegacyDraw.MeasureText(count, 0.75f);
            LegacyDraw.DrawText(spriteBatch, label, x + 30f, y + 2f, LegacyDraw.Cream, 0.75f);
            LegacyDraw.DrawText(spriteBatch, count, x + width - countSize.X, y + 2f, have >= required.stack ? LegacyDraw.PaleBlue : LegacyDraw.Short, 0.75f);
            y += 26f;
        }

        y = DrawHeading(spriteBatch, "Stations", x, y + 6f);
        if (recipe.requiredTile.Count == 0)
        {
            y = DrawWrapped(spriteBatch, Language.GetTextValue(Ui + "ByHand"), x, y, width, LegacyDraw.Cream, 0.75f);
        }
        foreach (int tile in recipe.requiredTile)
        {
            if (tile < 0)
                continue;
            string station = Lang.GetMapObjectName(MapHelper.TileToLookup(tile, Recipe.GetRequiredTileStyle(tile)));
            bool near = tile < player.adjTile.Length && player.adjTile[tile];
            y = DrawWrapped(spriteBatch, station, x, y, width, near ? LegacyDraw.Cream : LegacyDraw.Short, 0.75f);
        }

        if (recipe.Conditions.Count > 0)
        {
            y = DrawHeading(spriteBatch, "Conditions", x, y + 6f);
            foreach (Condition condition in recipe.Conditions)
                y = DrawWrapped(spriteBatch, condition.Description.Value, x, y, width, condition.IsMet() ? LegacyDraw.Cream : LegacyDraw.Short, 0.75f);
        }

        y = DrawStats(spriteBatch, result, x, y + 10f, width);

        if (!string.IsNullOrEmpty(hintKey))
            DrawWrapped(spriteBatch, Language.GetTextValue(Ui + hintKey), x, y + 10f, width, LegacyDraw.Short, 0.75f);
    }

    /// <summary>The crafted item's damage, speed, knockback, tool power and description, as the tooltip lists them.</summary>
    private static float DrawStats(SpriteBatch spriteBatch, Item item, float x, float y, float width)
    {
        List<string> lines = new();
        if (item.damage > 0 && item.DamageType != null && !item.accessory && item.ammo == 0)
        {
            lines.Add(item.damage + " " + item.DamageType.DisplayName.Value);
            if (item.useAnimation > 0)
                lines.Add(Language.GetTextValue(Ui + ConsoleMenuLayout.SpeedKey(item.useAnimation)));
            lines.Add(Language.GetTextValue(Ui + ConsoleMenuLayout.KnockbackKey(item.knockBack)));
        }
        if (item.pick > 0)
            lines.Add(Language.GetTextValue(Ui + "PickPower", item.pick));
        if (item.axe > 0)
            lines.Add(Language.GetTextValue(Ui + "AxePower", item.axe * 5));
        if (item.hammer > 0)
            lines.Add(Language.GetTextValue(Ui + "HammerPower", item.hammer));
        if (item.defense > 0)
            lines.Add(Language.GetTextValue(Ui + "Defense", item.defense));
        if (item.ToolTip != null)
            for (int line = 0; line < item.ToolTip.Lines; line++)
                lines.Add(item.ToolTip.GetLine(line));

        if (lines.Count == 0)
            return y;
        y = DrawHeading(spriteBatch, "Stats", x, y);
        foreach (string line in lines)
            y = DrawWrapped(spriteBatch, line, x, y, width, LegacyDraw.Cream, 0.75f);
        return y;
    }

    internal static float DrawHeading(SpriteBatch spriteBatch, string key, float x, float y)
    {
        LegacyDraw.DrawText(spriteBatch, Language.GetTextValue(Ui + key), x, y, LegacyDraw.Gold, 0.8f);
        return y + 24f;
    }

    internal static float DrawWrapped(SpriteBatch spriteBatch, string text, float x, float y, float width, Color color, float scale)
    {
        string line = "";
        foreach (string word in text.Split(' '))
        {
            string next = line.Length == 0 ? word : line + " " + word;
            if (line.Length > 0 && LegacyDraw.MeasureText(next, scale).X > width)
            {
                LegacyDraw.DrawText(spriteBatch, line, x, y, color, scale);
                y += 22f;
                line = word;
            }
            else
            {
                line = next;
            }
        }
        if (line.Length > 0)
        {
            LegacyDraw.DrawText(spriteBatch, line, x, y, color, scale);
            y += 22f;
        }
        return y;
    }

    /// <summary>
    /// How many of an ingredient the player can craft from: the same places vanilla crafting takes from,
    /// which are the main inventory, the open chest or bank and the Void Bag.
    /// </summary>
    private static int CountOwned(Player player, Recipe recipe, int type)
    {
        int total = Count(player.inventory, 58, recipe, type);
        Item[] chest = player.chest switch
        {
            >= 0 when Main.chest[player.chest] != null => Main.chest[player.chest].item,
            -2 => player.bank.item,
            -3 => player.bank2.item,
            -4 => player.bank3.item,
            -5 => player.bank4.item,
            _ => null,
        };
        if (chest != null)
            total += Count(chest, chest.Length, recipe, type);
        if (player.IsVoidVaultEnabled && player.chest != -5)
            total += Count(player.bank4.item, player.bank4.item.Length, recipe, type);
        return total;
    }

    private static int Count(Item[] items, int length, Recipe recipe, int type)
    {
        int total = 0;
        for (int i = 0; i < Math.Min(length, items.Length); i++)
        {
            Item item = items[i];
            if (item != null && !item.IsAir && (item.type == type || recipe.AcceptedByItemGroups(item.type, type)))
                total += item.stack;
        }
        return total;
    }

    /// <summary>Draws the radial hotbar ring while its key is held and aims it with the mouse or left stick.</summary>
    internal static bool DrawRadial()
    {
        if (!RadialOpen || Main.playerInventory)
            return true;
        Player player = Main.LocalPlayer;
        SpriteBatch spriteBatch = Main.spriteBatch;
        float centerX = Main.screenWidth * 0.5f;
        float centerY = Main.screenHeight * 0.5f;
        int count = LegacyHudLayout.HotbarSlotCount;

        if (PlayerInput.UsingGamepad)
        {
            Vector2 stick = PlayerInput.GamepadThumbstickLeft;
            int aimed = ConsoleMenuLayout.RadialSlotAt(stick.X * ConsoleMenuLayout.RadialRadius, stick.Y * ConsoleMenuLayout.RadialRadius, count);
            // The stick springs back to the middle before the button is let go, so keep the last aim.
            if (aimed >= 0)
                radialHover = aimed;
        }
        else
        {
            radialHover = ConsoleMenuLayout.RadialSlotAt(Main.mouseX - centerX, Main.mouseY - centerY, count);
            player.mouseInterface = true;
        }

        LegacyDraw.FillRect(spriteBatch, 0f, 0f, Main.screenWidth, Main.screenHeight, Color.Black * 0.3f);
        float half = LegacyHudLayout.SlotSize * 0.5f;
        for (int index = 0; index < count; index++)
        {
            (float x, float y) = ConsoleMenuLayout.RadialSlotCenter(index, count, centerX, centerY);
            HudRect rect = new(x - half, y - half, LegacyHudLayout.SlotSize, LegacyHudLayout.SlotSize);
            LegacyDraw.DrawItemSlot(spriteBatch, rect, player.inventory[index], index == radialHover, index == player.selectedItem, 1f, 1f, LegacyHudLayout.HotbarKeyLabel(index));
        }

        Item shown = player.inventory[radialHover >= 0 ? radialHover : player.selectedItem];
        if (shown != null && !shown.IsAir)
        {
            string name = shown.stack > 1 ? shown.AffixName() + " (" + shown.stack + ")" : shown.AffixName();
            float width = LegacyDraw.MeasureText(name, 0.8f).X + 24f;
            LegacyDraw.DrawBanner(spriteBatch, new HudRect(centerX - width * 0.5f, centerY - 14f, width, 28f), name, 0.8f, LegacyDraw.Cream, 1f);
        }
        return true;
    }
}
