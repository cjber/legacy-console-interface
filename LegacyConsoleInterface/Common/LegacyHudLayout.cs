using System;

namespace LegacyConsoleInterface.Common;

/// <summary>A rectangle in UI coordinates, kept free of Terraria types for tests.</summary>
public readonly record struct HudRect(float X, float Y, float Width, float Height)
{
    public float Right => X + Width;
    public float Bottom => Y + Height;

    public bool Contains(float pointX, float pointY) =>
        pointX >= X && pointX < Right && pointY >= Y && pointY < Bottom;

    public HudRect Inflate(float amount) =>
        new(X - amount, Y - amount, Width + amount * 2f, Height + amount * 2f);
}

public enum ResourceHover
{
    None,
    Life,
    Mana,
}

/// <summary>
/// Pure layout and fill rules for the legacy console HUD: the ten slot hotbar,
/// the two row heart display, the vertical mana stars and the selected item banner.
/// </summary>
public static class LegacyHudLayout
{
    public const int HotbarSlotCount = 10;
    public const float SlotSize = 38f;
    public const float SlotGap = 2f;
    public const float HotbarOriginX = 12f;
    public const float HotbarOriginY = 14f;
    public const float SelectPadding = 3f;

    public const int HotbarMinOpacityPercent = 50;
    public const int HotbarMaxOpacityPercent = 100;

    public const float HeartPitch = 20f;
    public const float ResourceIconSize = 18f;
    public const float ResourceMargin = 12f;
    public const float ResourceTop = 12f;
    public const float ElementGap = 6f;
    public const float LifeTextHeight = 16f;

    // Vanilla draws the loadout buttons in a column at the right edge and the armour, vanity and dye slots
    // from y 174 down while the inventory is open. The hearts move left of the loadout column and below
    // the tab row, and the stars lie in a row under them, so nothing draws over those slots or the tabs.
    public const float InventoryResourceInset = 44f;
    public const float InventoryResourceTop = ConsoleMenuLayout.TabTop + ConsoleMenuLayout.TabHeight + 8f;

    public const int HeartColumns = 10;
    public const int MaxHearts = 20;
    public const int StarRows = 10;
    public const int MaxStars = 20;

    public const int TicksPerSecond = 60;
    public const int BannerMinSeconds = 1;
    public const int BannerMaxSeconds = 6;
    public const int DefaultBannerSeconds = 3;
    public const int BannerDuration = DefaultBannerSeconds * TicksPerSecond;

    /// <summary>The width the resource display is laid out against: narrower while the inventory is open.</summary>
    public static float ResourceScreenWidth(float screenWidth, bool inventoryOpen) =>
        inventoryOpen ? screenWidth - InventoryResourceInset : screenWidth;

    public static float EffectiveScale(float scale)
    {
        if (float.IsNaN(scale) || float.IsInfinity(scale))
            return 1f;
        return Math.Clamp(scale, 0.75f, 1.25f);
    }

    public static string HotbarKeyLabel(int index)
    {
        if (index < 0 || index >= HotbarSlotCount)
            return "";
        return index == HotbarSlotCount - 1 ? "0" : (index + 1).ToString();
    }

    public static float HotbarStartX(bool centered, float scale, float screenWidth)
    {
        if (!centered)
            return HotbarOriginX;
        float width = HotbarBounds(HotbarSlotCount, scale, 0f, 0f).Width;
        return Math.Max(HotbarOriginX, (screenWidth - width) * 0.5f);
    }

    public static float HotbarOpacity(int percent) =>
        Math.Clamp(percent, HotbarMinOpacityPercent, HotbarMaxOpacityPercent) / 100f;

    public static HudRect HotbarSlotRect(int index, float scale) =>
        HotbarSlotRect(index, scale, HotbarOriginX, HotbarOriginY);

    public static HudRect HotbarSlotRect(int index, float scale, float originX, float originY)
    {
        float resolved = EffectiveScale(scale);
        float cell = SlotSize * resolved;
        float gap = SlotGap * resolved;
        return new HudRect(originX + index * (cell + gap), originY, cell, cell);
    }

    public static HudRect HotbarBounds(int count, float scale) =>
        HotbarBounds(count, scale, HotbarOriginX, HotbarOriginY);

    public static HudRect HotbarBounds(int count, float scale, float originX, float originY)
    {
        if (count <= 0)
            return new HudRect(originX, originY, 0f, 0f);
        float resolved = EffectiveScale(scale);
        float cell = SlotSize * resolved;
        float gap = SlotGap * resolved;
        float width = count * cell + (count - 1) * gap;
        return new HudRect(originX, originY, width, cell);
    }

    public static HudRect HotbarSelectedFrameRect(int index, float scale) =>
        HotbarSlotRect(index, scale).Inflate(SelectPadding);

    public static HudRect HotbarSelectedFrameRect(int index, float scale, float originX, float originY) =>
        HotbarSlotRect(index, scale, originX, originY).Inflate(SelectPadding);

    public static int HotbarSlotAt(float mouseX, float mouseY, int count, float scale, float originX = HotbarOriginX, float originY = HotbarOriginY)
    {
        for (int index = 0; index < count; index++)
        {
            if (HotbarSlotRect(index, scale, originX, originY).Contains(mouseX, mouseY))
                return index;
        }
        return -1;
    }

    public static int HeartCount(int raw) => Math.Clamp(raw, 0, MaxHearts);

    public static int StarCount(int raw) => Math.Clamp(raw, 0, MaxStars);

    public static int LifeRows(int heartCount)
    {
        int count = HeartCount(heartCount);
        return count == 0 ? 0 : (count + HeartColumns - 1) / HeartColumns;
    }

    public static int LifeColumns(int heartCount)
    {
        int count = HeartCount(heartCount);
        return Math.Min(HeartColumns, count);
    }

    private static float ResourcePitch(float scale) => HeartPitch * EffectiveScale(scale);

    private static float ScaledResourceIconSize(float scale) => ResourceIconSize * EffectiveScale(scale);

    private static float ScaledLifeTextHeight(float scale) => LifeTextHeight * EffectiveScale(scale);

    /// <summary>The top edge of the resource display: lower while the inventory is open.</summary>
    public static float ResourceTopFor(bool inventoryOpen) => inventoryOpen ? InventoryResourceTop : ResourceTop;

    public static HudRect LifeBlockRect(int heartCount, float screenWidth, float scale = 1f, bool inventoryOpen = false)
    {
        int count = HeartCount(heartCount);
        float resourceTop = ResourceTopFor(inventoryOpen);
        if (count == 0)
            return new HudRect(Math.Max(ResourceMargin, screenWidth - ResourceMargin), resourceTop, 0f, 0f);
        float pitch = ResourcePitch(scale);
        float width = LifeColumns(count) * pitch;
        float height = LifeRows(count) * pitch;
        float x = Math.Max(ResourceMargin, screenWidth - ResourceMargin - width);
        return new HudRect(x, resourceTop, width, height);
    }

    public static HudRect ManaBlockRect(int starCount, int heartCount, float screenWidth, bool reserveLifeText, float scale = 1f, bool inventoryOpen = false)
    {
        int count = StarCount(starCount);
        float lifeBottom = HeartCount(heartCount) > 0
            ? LifeBlockRect(heartCount, screenWidth, scale, inventoryOpen).Bottom
            : ResourceTopFor(inventoryOpen);
        float top = lifeBottom + ElementGap;
        if (reserveLifeText && HeartCount(heartCount) > 0)
            top += ScaledLifeTextHeight(scale);
        if (count == 0)
            return new HudRect(Math.Max(ResourceMargin, screenWidth - ResourceMargin), top, 0f, 0f);
        float pitch = ResourcePitch(scale);
        // A column down the edge normally; one row under the hearts while the inventory is open.
        int columns = inventoryOpen ? count : (count + StarRows - 1) / StarRows;
        int rows = inventoryOpen ? 1 : Math.Min(count, StarRows);
        float width = columns * pitch;
        float height = rows * pitch;
        float x = Math.Max(ResourceMargin, screenWidth - ResourceMargin - width);
        return new HudRect(x, top, width, height);
    }

    public static HudRect HeartRect(int index, int heartCount, float screenWidth, float scale = 1f, bool inventoryOpen = false)
    {
        int count = HeartCount(heartCount);
        if (index < 0 || index >= count)
            return default;
        HudRect block = LifeBlockRect(count, screenWidth, scale, inventoryOpen);
        float pitch = ResourcePitch(scale);
        float iconSize = ScaledResourceIconSize(scale);
        int column = index % HeartColumns;
        int row = index / HeartColumns;
        float pad = (pitch - iconSize) * 0.5f;
        return new HudRect(
            block.X + column * pitch + pad,
            block.Y + row * pitch + pad,
            iconSize,
            iconSize);
    }

    public static HudRect ManaStarRect(int index, int starCount, int heartCount, float screenWidth, bool reserveLifeText, float scale = 1f, bool inventoryOpen = false)
    {
        int count = StarCount(starCount);
        if (index < 0 || index >= count)
            return default;
        HudRect block = ManaBlockRect(count, heartCount, screenWidth, reserveLifeText, scale, inventoryOpen);
        float pitch = ResourcePitch(scale);
        float iconSize = ScaledResourceIconSize(scale);
        int column = inventoryOpen ? index : index / StarRows;
        int row = inventoryOpen ? 0 : index % StarRows;
        float pad = (pitch - iconSize) * 0.5f;
        return new HudRect(
            block.X + column * pitch + pad,
            block.Y + row * pitch + pad,
            iconSize,
            iconSize);
    }

    public static float SegmentFill(int current, int maximum, int segments, int index)
    {
        if (segments <= 0 || maximum <= 0 || index < 0 || index >= segments)
            return 0f;
        double perSegment = (double)maximum / segments;
        double remaining = current - index * perSegment;
        return (float)Math.Clamp(remaining / perSegment, 0.0, 1.0);
    }

    public static float HeartFill(int index, int life, int lifeMax, int heartCount) =>
        SegmentFill(life, lifeMax, HeartCount(heartCount), index);

    public static float ManaFill(int index, int mana, int manaMax, int starCount) =>
        SegmentFill(mana, manaMax, StarCount(starCount), index);

    /// <summary>Hearts beyond the first 400 life are drawn gold, matching Life Fruit upgrades.</summary>
    public static bool IsGoldHeart(int index, int lifeMax, int heartCount)
    {
        int count = HeartCount(heartCount);
        if (index < 0 || index >= count || lifeMax <= 0)
            return false;
        double topHealth = (index + 1) * (double)lifeMax / count;
        return topHealth > 400.0;
    }

    public static ResourceHover ResourceHitTest(
        float mouseX,
        float mouseY,
        int heartCount,
        int starCount,
        float screenWidth,
        bool reserveLifeText,
        float scale = 1f,
        bool inventoryOpen = false)
    {
        HudRect life = LifeBlockRect(heartCount, screenWidth, scale, inventoryOpen).Inflate(2f);
        if (HeartCount(heartCount) > 0 && life.Contains(mouseX, mouseY))
            return ResourceHover.Life;
        HudRect mana = ManaBlockRect(starCount, heartCount, screenWidth, reserveLifeText, scale, inventoryOpen).Inflate(2f);
        if (StarCount(starCount) > 0 && mana.Contains(mouseX, mouseY))
            return ResourceHover.Mana;
        return ResourceHover.None;
    }

    public static int BannerDurationTicks(int seconds) =>
        Math.Clamp(seconds, BannerMinSeconds, BannerMaxSeconds) * TicksPerSecond;

    // Terraria 1.4.4 DrawInterface_Resources_Buffs reserves 50 pixels per row for icons and timers.
    public static HudRect ClearBuffs(HudRect banner, ReadOnlySpan<int> buffTypes)
    {
        const int columns = 11;
        const int rowHeight = 50;
        for (int i = 0; i < buffTypes.Length; i++)
        {
            if (buffTypes[i] <= 0)
                continue;

            int x = 32 + 38 * (i % columns);
            int y = 76 + rowHeight * (i / columns);
            if (banner.X < x + 32 && banner.Right > x && banner.Y < y + rowHeight && banner.Bottom > y)
                banner = banner with { Y = y + rowHeight };
        }
        return banner;
    }

    public static float BannerAlpha(int ticksLeft, int duration = BannerDuration)
    {
        if (duration <= 0 || ticksLeft <= 0)
            return 0f;
        if (ticksLeft >= duration)
            return 1f;
        int fadeTicks = Math.Min(30, duration);
        if (ticksLeft >= fadeTicks)
            return 1f;
        return Math.Clamp(ticksLeft / (float)fadeTicks, 0f, 1f);
    }

    public static bool ShouldDrawHotbar(bool modEnabled, bool legacyHotbar, bool inventoryOpen, bool ghost, bool gameMenu) =>
        modEnabled && legacyHotbar && !inventoryOpen && !ghost && !gameMenu;

    public static bool ShouldShowBanner(bool bannerEnabled, bool alwaysShow, int ticksLeft, bool inventoryOpen) =>
        bannerEnabled && !inventoryOpen && (alwaysShow || ticksLeft > 0);

    public static bool ShouldDrawResources(bool modEnabled, bool legacyResources) =>
        modEnabled && legacyResources;

    public static bool ShouldDrawInventoryPanel(bool modEnabled, bool panelEnabled, bool inventoryOpen, bool gameMenu) =>
        modEnabled && panelEnabled && inventoryOpen && !gameMenu;

    public const int PanelBorder = 8;
    public const int BannerBorder = 4;

    public static HudRect PanelBounds(float screenWidth, float screenHeight) =>
        screenWidth <= 0f || screenHeight <= 0f ? default : new HudRect(0f, 0f, screenWidth, screenHeight);
}
