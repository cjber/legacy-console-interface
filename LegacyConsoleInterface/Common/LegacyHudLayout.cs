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
/// Pure layout and fill rules for the legacy console HUD: the top-left ten slot hotbar,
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

    public const float HeartPitch = 20f;
    public const float ResourceIconSize = 18f;
    public const float ResourceMargin = 12f;
    public const float ResourceTop = 12f;
    public const float ElementGap = 6f;
    public const float LifeTextHeight = 16f;

    public const int HeartColumns = 10;
    public const int MaxHearts = 20;
    public const int StarRows = 10;
    public const int MaxStars = 20;

    public const int BannerDuration = 150;

    public static float EffectiveScale(float scale)
    {
        if (float.IsNaN(scale) || float.IsInfinity(scale))
            return 1f;
        return Math.Clamp(scale, 0.75f, 1.25f);
    }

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

    public static HudRect LifeBlockRect(int heartCount, float screenWidth)
    {
        int count = HeartCount(heartCount);
        if (count == 0)
            return new HudRect(Math.Max(ResourceMargin, screenWidth - ResourceMargin), ResourceTop, 0f, 0f);
        float width = LifeColumns(count) * HeartPitch;
        float height = LifeRows(count) * HeartPitch;
        float x = Math.Max(ResourceMargin, screenWidth - ResourceMargin - width);
        return new HudRect(x, ResourceTop, width, height);
    }

    public static HudRect ManaBlockRect(int starCount, int heartCount, float screenWidth, bool reserveLifeText)
    {
        int count = StarCount(starCount);
        float lifeBottom = HeartCount(heartCount) > 0
            ? LifeBlockRect(heartCount, screenWidth).Bottom
            : ResourceTop;
        float top = lifeBottom + ElementGap;
        if (reserveLifeText && HeartCount(heartCount) > 0)
            top += LifeTextHeight;
        if (count == 0)
            return new HudRect(Math.Max(ResourceMargin, screenWidth - ResourceMargin), top, 0f, 0f);
        int columns = (count + StarRows - 1) / StarRows;
        float width = columns * HeartPitch;
        float height = Math.Min(count, StarRows) * HeartPitch;
        float x = Math.Max(ResourceMargin, screenWidth - ResourceMargin - width);
        return new HudRect(x, top, width, height);
    }

    public static HudRect HeartRect(int index, int heartCount, float screenWidth)
    {
        int count = HeartCount(heartCount);
        if (index < 0 || index >= count)
            return default;
        HudRect block = LifeBlockRect(count, screenWidth);
        int column = index % HeartColumns;
        int row = index / HeartColumns;
        float pad = (HeartPitch - ResourceIconSize) * 0.5f;
        return new HudRect(
            block.X + column * HeartPitch + pad,
            block.Y + row * HeartPitch + pad,
            ResourceIconSize,
            ResourceIconSize);
    }

    public static HudRect ManaStarRect(int index, int starCount, int heartCount, float screenWidth, bool reserveLifeText)
    {
        int count = StarCount(starCount);
        if (index < 0 || index >= count)
            return default;
        HudRect block = ManaBlockRect(count, heartCount, screenWidth, reserveLifeText);
        int column = index / StarRows;
        int row = index % StarRows;
        float pad = (HeartPitch - ResourceIconSize) * 0.5f;
        return new HudRect(
            block.X + column * HeartPitch + pad,
            block.Y + row * HeartPitch + pad,
            ResourceIconSize,
            ResourceIconSize);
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
        double baseHealth = index * (double)lifeMax / count;
        return baseHealth >= 400.0;
    }

    public static ResourceHover ResourceHitTest(
        float mouseX,
        float mouseY,
        int heartCount,
        int starCount,
        float screenWidth,
        bool reserveLifeText)
    {
        HudRect life = LifeBlockRect(heartCount, screenWidth).Inflate(2f);
        if (HeartCount(heartCount) > 0 && life.Contains(mouseX, mouseY))
            return ResourceHover.Life;
        HudRect mana = ManaBlockRect(starCount, heartCount, screenWidth, reserveLifeText).Inflate(2f);
        if (StarCount(starCount) > 0 && mana.Contains(mouseX, mouseY))
            return ResourceHover.Mana;
        return ResourceHover.None;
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

    public static HudRect PanelBounds(float screenWidth, float screenHeight, float margin = 8f)
    {
        if (screenWidth <= margin * 2f || screenHeight <= margin * 2f)
            return default;
        return new HudRect(margin, margin, screenWidth - margin * 2f, screenHeight - margin * 2f);
    }
}
