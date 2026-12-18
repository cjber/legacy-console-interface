using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Achievements;

namespace LegacyConsoleInterface.Common;

/// <summary>
/// The console Achievements tab: every vanilla achievement with its points, a score and progress bar,
/// and a detail panel for the selected one. Also draws the unlock toast.
/// </summary>
public class AchievementMenu : ModSystem
{
    private const string Ui = "Mods.LegacyConsoleInterface.UI.";

    private static readonly List<Achievement> Shown = new();
    private static readonly List<AchievementEntry> Entries = new();
    private static readonly ListFocus Focus = new();
    private static int firstRow;
    private static int hoveredRow = -1;
    private static int earned;
    private static int total;

    private static readonly Queue<Achievement> ToastQueue = new();
    private static Achievement toast;
    private static int toastTick;

    public override void Load()
    {
        if (!Main.dedServ)
            Main.Achievements.OnAchievementCompleted += OnCompleted;
    }

    public override void Unload()
    {
        if (!Main.dedServ && Main.Achievements != null)
            Main.Achievements.OnAchievementCompleted -= OnCompleted;
        Shown.Clear();
        Entries.Clear();
        ToastQueue.Clear();
        toast = null;
    }

    private static void OnCompleted(Achievement achievement)
    {
        LegacyUiConfig config = ModContent.GetInstance<LegacyUiConfig>();
        if (config != null && config.Enabled && config.AchievementToast)
            ToastQueue.Enqueue(achievement);
        Shown.Clear();
    }

    /// <summary>Queues the toast for one achievement, as an unlock would.</summary>
    internal static void ShowToast(Achievement achievement) => ToastQueue.Enqueue(achievement);

    internal static void Rebuild()
    {
        Shown.Clear();
        Entries.Clear();
        List<Achievement> all = Main.Achievements.CreateAchievementsList();
        var pairs = new List<(AchievementEntry Entry, Achievement Achievement)>();
        for (int i = 0; i < all.Count; i++)
            pairs.Add((new AchievementEntry(all[i].Name, KindOf(all[i]), all[i].IsCompleted, i), all[i]));
        pairs.Sort((a, b) =>
        {
            int done = b.Entry.Completed.CompareTo(a.Entry.Completed);
            return done != 0 ? done : a.Entry.Order.CompareTo(b.Entry.Order);
        });
        foreach ((AchievementEntry entry, Achievement achievement) in pairs)
        {
            Entries.Add(entry);
            Shown.Add(achievement);
        }
        (earned, total) = AchievementRules.Score(Entries);
        Focus.Clamp(Entries.Count);
    }

    internal static AchievementKind KindOf(Achievement achievement) => achievement.Category switch
    {
        AchievementCategory.Slayer => AchievementKind.Slayer,
        AchievementCategory.Collector => AchievementKind.Collector,
        AchievementCategory.Explorer => AchievementKind.Explorer,
        AchievementCategory.Challenger => AchievementKind.Challenger,
        _ => AchievementKind.None,
    };

    internal static void Enter()
    {
        Rebuild();
        firstRow = 0;
        hoveredRow = -1;
    }

    internal static void ProcessInput(TriggersSet pressed, HudRect panel)
    {
        if (Shown.Count == 0)
            Rebuild();
        int dy = (pressed.Up || pressed.MenuUp ? -1 : 0) + (pressed.Down || pressed.MenuDown ? 1 : 0);
        if (dy != 0)
        {
            Focus.Move(dy, Entries.Count);
            SoundEngine.PlaySound(SoundID.MenuTick);
        }
    }

    /// <summary>Draws the tab in place of the vanilla inventory.</summary>
    internal static bool Draw()
    {
        if (Shown.Count == 0)
            Rebuild();
        Player player = Main.LocalPlayer;
        SpriteBatch spriteBatch = Main.spriteBatch;
        HudRect panel = LegacyHudLayout.PanelBounds(Main.screenWidth, Main.screenHeight);
        HudRect area = ConsoleMenuLayout.CraftingArea(panel);
        if (area.Width <= 0f || area.Height <= 0f)
            return true;
        player.mouseInterface = true;
        bool mouse = !PlayerInput.UsingGamepadUI;

        DrawScore(spriteBatch, area);

        HudRect list = AchievementRules.ListArea(area);
        int rows = AchievementRules.VisibleRows(list);
        int wheel = PlayerInput.ScrollWheelDeltaForUI;
        if (wheel != 0 && list.Contains(Main.mouseX, Main.mouseY))
        {
            PlayerInput.ScrollWheelDeltaForUI = 0;
            Focus.Move(wheel > 0 ? -1 : 1, Entries.Count);
        }
        firstRow = ConsoleMenuLayout.ScrollToShow(Focus.Focus, 1, rows, firstRow);
        firstRow = Math.Clamp(firstRow, 0, Math.Max(0, Entries.Count - rows));

        hoveredRow = mouse ? AchievementRules.RowAt(Main.mouseX, Main.mouseY, list, rows, firstRow, Entries.Count) : -1;
        if (hoveredRow >= 0 && Main.mouseLeft && Main.mouseLeftRelease)
        {
            Focus.Set(hoveredRow, Entries.Count);
            SoundEngine.PlaySound(SoundID.MenuTick);
        }

        int end = Math.Min(Entries.Count, firstRow + rows);
        for (int index = firstRow; index < end; index++)
            DrawRow(spriteBatch, AchievementRules.RowRect(index, firstRow, list), index);
        if (Entries.Count > rows)
            DrawScrollBar(spriteBatch, list, rows);

        if (Entries.Count > 0)
            DrawDetail(spriteBatch, ConsoleMenuLayout.DetailArea(area), Shown[Focus.Focus], Entries[Focus.Focus]);
        return true;
    }

    private static void DrawScore(SpriteBatch spriteBatch, HudRect area)
    {
        Texture2D coin = LegacyDraw.Texture("AchPoints");
        string label = Language.GetTextValue(Ui + "Achievements.Score", earned, total);
        if (coin != null)
            spriteBatch.Draw(coin, new Vector2(area.X, area.Y + 1f), Color.White);
        LegacyDraw.DrawText(spriteBatch, label, area.X + 22f, area.Y - 2f, LegacyDraw.Gold, 0.9f);
        int unlocked = Entries.FindAll(entry => entry.Completed).Count;
        string count = Language.GetTextValue(Ui + "Achievements.Count", unlocked, Entries.Count);
        HudRect list = AchievementRules.ListArea(area);
        Vector2 size = LegacyDraw.MeasureText(count, 0.8f);
        LegacyDraw.DrawText(spriteBatch, count, list.Right - size.X, area.Y, LegacyDraw.PaleBlue, 0.8f);

        float barY = area.Y + 28f;
        LegacyDraw.FillRect(spriteBatch, area.X, barY, list.Width, 10f, LegacyDraw.FooterFill);
        LegacyDraw.FillRect(spriteBatch, area.X + 1f, barY + 1f, (list.Width - 2f) * AchievementRules.Progress(earned, total), 8f, LegacyDraw.Gold);
        LegacyDraw.FillRect(spriteBatch, area.X + 1f, barY + 1f, (list.Width - 2f) * AchievementRules.Progress(earned, total), 2f, LegacyDraw.PaleGold);
    }

    private static void DrawRow(SpriteBatch spriteBatch, HudRect row, int index)
    {
        AchievementEntry entry = Entries[index];
        bool focused = index == Focus.Focus;
        bool hovered = index == hoveredRow;
        float alpha = entry.Completed ? 1f : 0.7f;
        LegacyDraw.FillRect(spriteBatch, row, LegacyDraw.FooterFill * (focused || hovered ? 1f : 0.8f));
        Texture2D banner = LegacyDraw.Texture("LegacyBanner");
        if (banner != null)
            LegacyDraw.DrawNineSliceFrame(spriteBatch, banner, row, LegacyHudLayout.BannerBorder, Color.White * (focused ? 1f : hovered ? 0.8f : 0.5f));

        DrawBadge(spriteBatch, row.X + 6f, row.Y + 2f, entry, 1f);
        Achievement achievement = Shown[index];
        LegacyDraw.DrawText(spriteBatch, achievement.FriendlyName.Value, row.X + 54f, row.Y + 11f, (entry.Completed ? LegacyDraw.Cream : LegacyDraw.PaleBlue) * alpha, 0.8f);

        string points = AchievementRules.PointsFor(entry.Kind).ToString();
        Vector2 size = LegacyDraw.MeasureText(points, 0.8f);
        float right = row.Right - 12f;
        LegacyDraw.DrawText(spriteBatch, points, right - size.X, row.Y + 11f, (entry.Completed ? LegacyDraw.Gold : LegacyDraw.PaleBlue) * alpha, 0.8f);
        Texture2D coin = LegacyDraw.Texture("AchPoints");
        if (coin != null)
            spriteBatch.Draw(coin, new Vector2(right - size.X - coin.Width - 4f, row.Y + 14f), Color.White * alpha);
    }

    /// <summary>The 40 px badge: frame, category emblem and, for a locked one, a padlock.</summary>
    internal static void DrawBadge(SpriteBatch spriteBatch, float x, float y, AchievementEntry entry, float opacity)
    {
        Texture2D frame = LegacyDraw.Texture(entry.Completed ? "AchBadge" : "AchBadgeLocked");
        Texture2D emblem = LegacyDraw.Texture("AchEmblem" + entry.Kind);
        if (frame == null || emblem == null)
            return;
        spriteBatch.Draw(frame, new Vector2(MathF.Round(x), MathF.Round(y)), Color.White * opacity);
        Color tint = entry.Completed ? Color.White : Color.White * 0.45f;
        spriteBatch.Draw(emblem, new Vector2(MathF.Round(x + (frame.Width - emblem.Width) * 0.5f), MathF.Round(y + (frame.Height - emblem.Height) * 0.5f)), tint * opacity);
        if (!entry.Completed)
        {
            Texture2D lockIcon = LegacyDraw.Texture("AchLock");
            if (lockIcon != null)
                spriteBatch.Draw(lockIcon, new Vector2(MathF.Round(x + frame.Width - lockIcon.Width - 1f), MathF.Round(y + frame.Height - lockIcon.Height - 1f)), Color.White * opacity);
        }
    }

    private static void DrawScrollBar(SpriteBatch spriteBatch, HudRect list, int rows)
    {
        float trackX = list.Right + 2f;
        float trackHeight = rows * AchievementRules.RowPitch - AchievementRules.RowGap;
        LegacyDraw.FillRect(spriteBatch, trackX, list.Y, 4f, trackHeight, LegacyDraw.FooterFill);
        float thumbHeight = Math.Max(12f, trackHeight * rows / Entries.Count);
        float thumbY = list.Y + (trackHeight - thumbHeight) * firstRow / Math.Max(1, Entries.Count - rows);
        LegacyDraw.FillRect(spriteBatch, trackX, thumbY, 4f, thumbHeight, LegacyDraw.Gold);
    }

    private static void DrawDetail(SpriteBatch spriteBatch, HudRect detail, Achievement achievement, AchievementEntry entry)
    {
        Texture2D banner = LegacyDraw.Texture("LegacyBanner");
        LegacyDraw.FillRect(spriteBatch, detail, LegacyDraw.FooterFill * 0.9f);
        if (banner != null)
            LegacyDraw.DrawNineSliceFrame(spriteBatch, banner, detail, LegacyHudLayout.BannerBorder, Color.White);

        float x = detail.X + 14f;
        float width = detail.Width - 28f;
        float y = detail.Y + 14f;
        DrawBadge(spriteBatch, x, y, entry, 1f);
        LegacyDraw.DrawText(spriteBatch, achievement.FriendlyName.Value, x + 52f, y + 9f, entry.Completed ? LegacyDraw.Gold : LegacyDraw.Cream, 0.9f);
        y += 56f;

        y = ConsoleMenuSystem.DrawWrapped(spriteBatch, achievement.Description.Value, x, y, width, LegacyDraw.Cream, 0.75f) + 6f;
        y = ConsoleMenuSystem.DrawHeading(spriteBatch, "Achievements.Category", x, y + 4f);
        y = ConsoleMenuSystem.DrawWrapped(spriteBatch, Language.GetTextValue(Ui + "Achievements.Kinds." + entry.Kind), x, y, width, LegacyDraw.Cream, 0.75f);
        y = ConsoleMenuSystem.DrawHeading(spriteBatch, "Achievements.Worth", x, y + 4f);
        y = ConsoleMenuSystem.DrawWrapped(spriteBatch, Language.GetTextValue(Ui + "Achievements.Points", AchievementRules.PointsFor(entry.Kind)), x, y, width, LegacyDraw.Cream, 0.75f);
        y = ConsoleMenuSystem.DrawHeading(spriteBatch, "Achievements.Status", x, y + 4f);
        string status = entry.Completed
            ? Language.GetTextValue(Ui + "Achievements.StatusUnlocked")
            : Language.GetTextValue(Ui + "Achievements.StatusLocked");
        ConsoleMenuSystem.DrawWrapped(spriteBatch, status, x, y, width, entry.Completed ? LegacyDraw.PaleGold : LegacyDraw.PaleBlue, 0.75f);
    }

    /// <summary>Advances and draws the unlock toast at the bottom centre of the screen.</summary>
    internal static bool DrawToast()
    {
        if (toast == null)
        {
            if (!ToastQueue.TryDequeue(out toast))
                return true;
            toastTick = 0;
        }
        float rise = AchievementRules.ToastRise(toastTick);
        if (toastTick >= AchievementRules.ToastTicks)
        {
            toast = null;
            return true;
        }
        toastTick++;
        if (Main.gamePaused)
            toastTick--;

        SpriteBatch spriteBatch = Main.spriteBatch;
        HudRect box = AchievementRules.ToastRect(Main.screenWidth, Main.screenHeight, rise);
        Texture2D frame = LegacyDraw.Texture("AchToast");
        LegacyDraw.FillRect(spriteBatch, box, LegacyDraw.PanelFill * 0.96f);
        if (frame != null)
            LegacyDraw.DrawNineSliceFrame(spriteBatch, frame, box, LegacyHudLayout.BannerBorder, Color.White);
        AchievementKind kind = KindOf(toast);
        DrawBadge(spriteBatch, box.X + 12f, box.Y + 12f, new AchievementEntry(toast.Name, kind, true, 0), 1f);
        LegacyDraw.DrawText(spriteBatch, Language.GetTextValue(Ui + "Achievements.ToastTitle"), box.X + 64f, box.Y + 8f, LegacyDraw.Gold, 0.75f);
        LegacyDraw.DrawText(spriteBatch, toast.FriendlyName.Value, box.X + 64f, box.Y + 30f, LegacyDraw.Cream, 0.85f);
        string points = AchievementRules.PointsFor(kind).ToString();
        Vector2 size = LegacyDraw.MeasureText(points, 0.9f);
        Texture2D coin = LegacyDraw.Texture("AchPoints");
        float right = box.Right - 16f;
        LegacyDraw.DrawText(spriteBatch, points, right - size.X, box.Y + 8f, LegacyDraw.Gold, 0.9f);
        if (coin != null)
            spriteBatch.Draw(coin, new Vector2(right - size.X - coin.Width - 4f, box.Y + 12f), Color.White);
        return true;
    }
}
