using System;
using System.Collections.Generic;
using System.Linq;

namespace LegacyConsoleInterface.Common;

/// <summary>The four vanilla achievement categories, plus the none category some achievements use.</summary>
public enum AchievementKind
{
    None,
    Slayer,
    Collector,
    Explorer,
    Challenger,
}

/// <summary>One achievement as the list needs it: Terraria's own name and category, whether it is done, and its vanilla order.</summary>
public readonly record struct AchievementEntry(string Name, AchievementKind Kind, bool Completed, int Order);

/// <summary>
/// Pure rules for the console Achievements tab and its unlock toast: points per category, the score,
/// the list order, list focus and the toast's slide timing.
/// </summary>
public static class AchievementRules
{
    public const int ToastTicks = 300;
    public const int ToastSlideTicks = 24;
    public const float ToastWidth = 360f;
    public const float ToastHeight = 64f;
    public const float RowHeight = 44f;
    public const float RowGap = 6f;
    public const float RowPitch = RowHeight + RowGap;
    public const float ScoreHeaderHeight = 52f;

    public static int PointsFor(AchievementKind kind) => kind switch
    {
        AchievementKind.Slayer => 10,
        AchievementKind.Collector => 15,
        AchievementKind.Explorer => 15,
        AchievementKind.Challenger => 20,
        _ => 10,
    };

    /// <summary>Unlocked achievements first, then each group in vanilla order.</summary>
    public static List<AchievementEntry> Sorted(IEnumerable<AchievementEntry> entries) =>
        entries.OrderByDescending(entry => entry.Completed).ThenBy(entry => entry.Order).ToList();

    public static (int Earned, int Total) Score(IEnumerable<AchievementEntry> entries)
    {
        int earned = 0;
        int total = 0;
        foreach (AchievementEntry entry in entries)
        {
            int points = PointsFor(entry.Kind);
            total += points;
            if (entry.Completed)
                earned += points;
        }
        return (earned, total);
    }

    public static float Progress(int earned, int total) =>
        total <= 0 ? 0f : Math.Clamp((float)earned / total, 0f, 1f);

    /// <summary>How far the toast has risen from below the screen edge: 0 hidden, 1 fully shown.</summary>
    public static float ToastRise(int tick)
    {
        if (tick < 0 || tick >= ToastTicks)
            return 0f;
        if (tick < ToastSlideTicks)
            return (float)tick / ToastSlideTicks;
        int fadeStart = ToastTicks - ToastSlideTicks;
        if (tick >= fadeStart)
            return (float)(ToastTicks - tick) / ToastSlideTicks;
        return 1f;
    }

    public static HudRect ToastRect(float screenWidth, float screenHeight, float rise) =>
        new((screenWidth - ToastWidth) * 0.5f, screenHeight - 24f - ToastHeight * rise, ToastWidth, ToastHeight);

    /// <summary>The list area under the score header, beside the detail panel.</summary>
    public static HudRect ListArea(HudRect area)
    {
        HudRect detail = ConsoleMenuLayout.DetailArea(area);
        float top = area.Y + ScoreHeaderHeight;
        return new HudRect(area.X, top, Math.Max(0f, detail.X - ConsoleMenuLayout.DetailGap - area.X), Math.Max(0f, area.Bottom - top));
    }

    public static int VisibleRows(HudRect list) => Math.Max(1, (int)((list.Height + RowGap) / RowPitch));

    public static HudRect RowRect(int index, int firstRow, HudRect list) =>
        new(list.X, list.Y + (index - firstRow) * RowPitch, list.Width, RowHeight);

    /// <summary>The row under a point, or -1 for a gap or a row scrolled out of view.</summary>
    public static int RowAt(float x, float y, HudRect list, int rows, int firstRow, int count)
    {
        if (!list.Contains(x, y))
            return -1;
        int row = (int)((y - list.Y) / RowPitch);
        if (row >= rows || (y - list.Y) - row * RowPitch >= RowHeight)
            return -1;
        int index = firstRow + row;
        return index < count ? index : -1;
    }
}

/// <summary>Focus on one row of the Achievements list, moved up and down by the keys, D-pad or stick.</summary>
public sealed class ListFocus
{
    public int Focus { get; private set; }

    public void Move(int dy, int count) => Focus = Math.Clamp(Focus + Math.Sign(dy), 0, Math.Max(0, count - 1));

    public void Set(int index, int count) => Focus = Math.Clamp(index, 0, Math.Max(0, count - 1));

    public void Clamp(int count) => Set(Focus, count);
}
