using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LegacyConsoleInterface.Common;

public enum MenuTab
{
    Inventory,
    Crafting,
    Achievements,
}

/// <summary>Crafting menu filters, in the order the category row draws them.</summary>
public enum CraftCategory
{
    All,
    Tools,
    Weapons,
    Armor,
    Accessories,
    Consumables,
    Building,
    Materials,
}

/// <summary>
/// The item fields Terraria itself uses to tell tools, weapons, armour and so on apart, copied out of
/// an Item so the category rule stays free of Terraria types.
/// </summary>
public readonly record struct ItemTraits(
    bool IsTool,
    bool DealsDamage,
    bool IsArmor,
    bool IsAccessory,
    bool IsPotion,
    bool PlacesTileOrWall);

/// <summary>
/// Pure rules for the console menus: tab cycling, crafting categories, the recipe grid, keyboard and
/// gamepad focus movement, held crafting repeat and the radial hotbar ring.
/// </summary>
public static class ConsoleMenuLayout
{
    public static IEnumerable<string> Wrap(string text, float width, Func<string, float> measure)
    {
        string line = "";
        foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            string next = line.Length == 0 ? word : line + " " + word;
            if (measure(next) <= width)
            {
                line = next;
                continue;
            }
            if (line.Length > 0)
                yield return line;
            line = word;
            if (measure(word) <= width)
                continue;

            // Unspaced translations can span the whole paragraph. Never split a grapheme.
            line = "";
            var elements = StringInfo.GetTextElementEnumerator(word);
            while (elements.MoveNext())
            {
                string element = elements.GetTextElement();
                if (line.Length > 0 && measure(line + element) > width)
                {
                    yield return line;
                    line = "";
                }
                line += element;
            }
        }
        if (line.Length > 0)
            yield return line;
    }

    public const int TabCount = 3;
    public const float TabWidth = 150f;
    public const float TabHeight = 28f;
    public const float TabGap = 10f;
    // Vanilla draws its inventory map buttons at x screenWidth - 440 from about y 40 to 72, inside the tab
    // row's span on screens around 1280 wide, and takes their clicks, so the tabs sit above them.
    public const float TabTop = 10f;
    public const float ContentTop = 80f;
    // The title sits in the footer, right of vanilla's recipe column.
    public const float TitleLeft = 80f;

    private const int VanillaSlotPitch = 52;

    // Vanilla draws the inventory label above the first few slots and the equipment stack at the right.
    public static int HeaderInset(bool menuContentShown) => menuContentShown ? 0 : VanillaSlotPitch * 4;
    public static float FooterRightInset(bool menuContentShown) =>
        menuContentShown ? LegacyHudLayout.PanelBorder : VanillaSlotPitch * 4 + LegacyHudLayout.InventoryResourceInset;

    // Only the vanilla inventory draws the recipe column through the footer.
    public static float FooterInset(bool menuContentShown) =>
        menuContentShown ? LegacyHudLayout.PanelBorder : TitleLeft;

    // The vanilla inventory grid ends about x 490 at UI scale; the tabs start right of it so a
    // click on a tab never lands on an inventory slot.
    public const float TabMinLeft = 500f;

    public const float CellSize = LegacyHudLayout.SlotSize;
    public const float CellGap = 4f;
    public const float CellPitch = CellSize + CellGap;
    public const float ContentInset = 24f;
    public const float FooterHeight = 40f;
    public const float CategoryLabelHeight = 24f;
    public const float DetailWidth = 340f;
    public const float DetailGap = 18f;

    public const int RepeatDelayTicks = 24;
    public const int RepeatIntervalTicks = 6;

    public const float RadialRadius = 96f;
    public const float RadialDeadzone = 28f;

    public static readonly CraftCategory[] Categories = (CraftCategory[])Enum.GetValues(typeof(CraftCategory));

    public static MenuTab CycleTab(MenuTab tab, int direction)
    {
        int next = ((int)tab + Math.Sign(direction)) % TabCount;
        if (next < 0)
            next += TabCount;
        return (MenuTab)next;
    }

    /// <summary>
    /// Sorts an item into one crafting category. Order matters: a pickaxe also deals damage and a
    /// torch is also consumable, so the more specific use wins.
    /// </summary>
    public static CraftCategory Classify(ItemTraits item)
    {
        if (item.IsTool)
            return CraftCategory.Tools;
        if (item.IsAccessory)
            return CraftCategory.Accessories;
        if (item.IsArmor)
            return CraftCategory.Armor;
        if (item.DealsDamage)
            return CraftCategory.Weapons;
        if (item.IsPotion)
            return CraftCategory.Consumables;
        if (item.PlacesTileOrWall)
            return CraftCategory.Building;
        return CraftCategory.Materials;
    }

    /// <summary>A short on-screen name for a key or gamepad button as tModLoader stores it.</summary>
    public static string KeyLabel(string key, Func<string, string> translate)
    {
        if (string.IsNullOrEmpty(key))
            return "";
        if (key.Length == 2 && key[0] == 'D' && char.IsDigit(key[1]))
            return key.Substring(1);
        if (key.StartsWith("DPad", StringComparison.Ordinal))
            return translate("DPad");
        if (key.StartsWith("LeftThumbstick", StringComparison.Ordinal))
            return translate("LeftStick");
        if (key.StartsWith("RightThumbstick", StringComparison.Ordinal))
            return translate("RightStick");
        return key switch
        {
            "Escape" => "Esc",
            "Mouse1" => translate("Click"),
            "Mouse2" => translate("RightClick"),
            "LeftTrigger" => "LT",
            "RightTrigger" => "RT",
            "LeftShoulder" => "LB",
            "RightShoulder" => "RB",
            "LeftShift" or "RightShift" => "Shift",
            "LeftControl" or "RightControl" => "Ctrl",
            "OemMinus" => "-",
            "OemPlus" => "+",
            _ => key,
        };
    }

    /// <summary>Joins the distinct labels of a set of keys, such as "W/A/S/D" or "D-pad/Left stick".</summary>
    public static string KeysLabel(IEnumerable<string> keys, Func<string, string> translate, int max = 4) =>
        string.Join("/", keys.Where(key => !string.IsNullOrEmpty(key)).Select(key => KeyLabel(key, translate)).Distinct().Take(max));

    /// <summary>Localisation key for how fast an item swings, using the same bands as the vanilla tooltip.</summary>
    public static string SpeedKey(int useAnimation) => useAnimation switch
    {
        <= 8 => "Speed.Insane",
        <= 20 => "Speed.VeryFast",
        <= 25 => "Speed.Fast",
        <= 30 => "Speed.Average",
        <= 35 => "Speed.Slow",
        <= 45 => "Speed.VerySlow",
        <= 55 => "Speed.ExtremelySlow",
        _ => "Speed.Snail",
    };

    /// <summary>Localisation key for how hard an item knocks back, using the same bands as the vanilla tooltip.</summary>
    public static string KnockbackKey(float knockBack) => knockBack switch
    {
        <= 0f => "Knockback.None",
        <= 1.5f => "Knockback.ExtremelyWeak",
        <= 3f => "Knockback.VeryWeak",
        <= 4f => "Knockback.Weak",
        <= 6f => "Knockback.Average",
        <= 7f => "Knockback.Strong",
        <= 9f => "Knockback.VeryStrong",
        <= 11f => "Knockback.ExtremelyStrong",
        _ => "Knockback.Insane",
    };

    public static bool InCategory(CraftCategory filter, CraftCategory item) =>
        filter == CraftCategory.All || filter == item;

    public static HudRect TabRect(int index, HudRect panel)
    {
        float gaps = (TabCount - 1) * TabGap;
        float left = Math.Max(panel.X + (panel.Width - TabCount * TabWidth - gaps) * 0.5f, panel.X + TabMinLeft);
        // A narrow UI, such as 800 wide, has less than a full row right of the grid, so the tabs shrink.
        float width = Math.Min(TabWidth, (panel.Right - LegacyHudLayout.PanelBorder - left - gaps) / TabCount);
        float x = left + index * (width + TabGap);
        return new HudRect(x, panel.Y + TabTop, width, TabHeight);
    }

    /// <summary>The crafting tab's content area, between the tab row and the footer.</summary>
    public static HudRect CraftingArea(HudRect panel)
    {
        float top = panel.Y + ContentTop;
        float bottom = panel.Bottom - LegacyHudLayout.PanelBorder - FooterHeight - 12f;
        float width = Math.Max(0f, panel.Width - ContentInset * 2f);
        return new HudRect(panel.X + ContentInset, top, width, Math.Max(0f, bottom - top));
    }

    public static HudRect DetailArea(HudRect area)
    {
        float width = Math.Min(DetailWidth, area.Width * 0.45f);
        return new HudRect(area.Right - width, area.Y, width, area.Height);
    }

    public static HudRect CategoryRect(int index, HudRect area) =>
        new(area.X + index * CellPitch, area.Y, CellSize, CellSize);

    public static HudRect GridArea(HudRect area)
    {
        HudRect detail = DetailArea(area);
        float top = area.Y + CellSize + CategoryLabelHeight + 8f;
        float width = Math.Max(0f, detail.X - DetailGap - area.X);
        return new HudRect(area.X, top, width, Math.Max(0f, area.Bottom - top));
    }

    public static int GridColumns(HudRect grid) =>
        Math.Max(1, (int)((grid.Width + CellGap) / CellPitch));

    public static int GridRows(HudRect grid) =>
        Math.Max(1, (int)((grid.Height + CellGap) / CellPitch));

    public static HudRect CellRect(int index, int firstRow, HudRect grid, int columns)
    {
        int row = index / columns - firstRow;
        int column = index % columns;
        return new HudRect(grid.X + column * CellPitch, grid.Y + row * CellPitch, CellSize, CellSize);
    }

    /// <summary>The recipe cell under a point, or -1 for a gap, an empty cell or a row scrolled out.</summary>
    public static int CellAt(float x, float y, HudRect grid, int columns, int rows, int firstRow, int count)
    {
        if (!grid.Contains(x, y))
            return -1;
        int column = (int)((x - grid.X) / CellPitch);
        int row = (int)((y - grid.Y) / CellPitch);
        if (column >= columns || row >= rows)
            return -1;
        if (x - grid.X - column * CellPitch >= CellSize || y - grid.Y - row * CellPitch >= CellSize)
            return -1;
        int index = (firstRow + row) * columns + column;
        return index < count ? index : -1;
    }

    /// <summary>Scrolls just far enough that the focused row is on screen.</summary>
    public static int ScrollToShow(int focus, int columns, int visibleRows, int firstRow)
    {
        int row = Math.Max(0, focus) / Math.Max(1, columns);
        if (row < firstRow)
            return row;
        if (row >= firstRow + visibleRows)
            return row - visibleRows + 1;
        return Math.Max(0, firstRow);
    }

    /// <summary>Holding the craft button crafts once, then again every few ticks after a short delay.</summary>
    public static bool ShouldCraftWhileHeld(int heldTicks) =>
        heldTicks == 0
        || (heldTicks >= RepeatDelayTicks && (heldTicks - RepeatDelayTicks) % RepeatIntervalTicks == 0);

    /// <summary>Slot centre on the radial ring, slot 0 at the top and the rest clockwise.</summary>
    public static (float X, float Y) RadialSlotCenter(int index, int count, float centerX, float centerY, float radius = RadialRadius)
    {
        double angle = 2.0 * Math.PI * index / Math.Max(1, count);
        return (centerX + (float)(Math.Sin(angle) * radius), centerY - (float)(Math.Cos(angle) * radius));
    }

    /// <summary>The ring slot a pointer offset aims at, or -1 inside the dead zone.</summary>
    public static int RadialSlotAt(float dx, float dy, int count, float deadzone = RadialDeadzone)
    {
        if (count <= 0 || float.IsNaN(dx) || float.IsNaN(dy) || dx * dx + dy * dy < deadzone * deadzone)
            return -1;
        double angle = Math.Atan2(dx, -dy);
        if (angle < 0)
            angle += 2.0 * Math.PI;
        double step = 2.0 * Math.PI / count;
        return (int)Math.Round(angle / step) % count;
    }
}

/// <summary>
/// Focus for the crafting tab, moved by the D-pad, the arrow keys or the left stick. Focus sits either
/// on the category row or on one recipe in the grid, like the console crafting menu.
/// </summary>
public sealed class CraftingNavigator
{
    public CraftCategory Category { get; private set; } = CraftCategory.All;
    public int Focus { get; private set; }
    public bool OnCategories { get; private set; }

    public void SetCategory(CraftCategory category)
    {
        if (category == Category)
            return;
        Category = category;
        Focus = 0;
    }

    public void SetFocus(int index, int count)
    {
        OnCategories = false;
        Focus = Math.Clamp(index, 0, Math.Max(0, count - 1));
    }

    /// <summary>Keeps focus on a real recipe after the list shrinks, such as when ingredients run out.</summary>
    public void Clamp(int count)
    {
        Focus = Math.Clamp(Focus, 0, Math.Max(0, count - 1));
        if (count == 0)
            OnCategories = true;
    }

    public void Move(int dx, int dy, int count, int columns)
    {
        columns = Math.Max(1, columns);
        if (OnCategories)
        {
            if (dx != 0)
            {
                int categories = ConsoleMenuLayout.Categories.Length;
                int next = ((int)Category + Math.Sign(dx)) % categories;
                SetCategory((CraftCategory)(next < 0 ? next + categories : next));
            }
            if (dy > 0 && count > 0)
                OnCategories = false;
            return;
        }

        if (count <= 0)
        {
            OnCategories = true;
            return;
        }

        int row = Focus / columns;
        int column = Focus % columns;
        if (dx != 0)
        {
            int nextColumn = column + Math.Sign(dx);
            int target = row * columns + nextColumn;
            if (nextColumn >= 0 && nextColumn < columns && target < count)
                Focus = target;
        }

        if (dy < 0)
        {
            if (row == 0)
                OnCategories = true;
            else
                Focus -= columns;
        }
        else if (dy > 0)
        {
            int lastRow = (count - 1) / columns;
            if (row < lastRow)
                Focus = Math.Min(Focus + columns, count - 1);
        }
    }
}
