using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.ResourceSets;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace LegacyConsoleInterface.Common;

/// <summary>
/// Draws life as two rows of hearts at the top right and mana as vertical blue stars below them,
/// the layout used by the old-gen console interface.
/// </summary>
public class LegacyConsoleResourceSet : ModResourceDisplaySet
{
    private Asset<Texture2D> heartRed;
    private Asset<Texture2D> heartGold;
    private Asset<Texture2D> heartEmpty;
    private Asset<Texture2D> starBlue;
    private Asset<Texture2D> starEmpty;
    private PlayerStatsSnapshot current;

    private void EnsureAssets()
    {
        if (heartRed != null)
            return;
        heartRed = ModContent.Request<Texture2D>("LegacyConsoleInterface/Common/HeartRed");
        heartGold = ModContent.Request<Texture2D>("LegacyConsoleInterface/Common/HeartGold");
        heartEmpty = ModContent.Request<Texture2D>("LegacyConsoleInterface/Common/HeartEmpty");
        starBlue = ModContent.Request<Texture2D>("LegacyConsoleInterface/Common/StarBlue");
        starEmpty = ModContent.Request<Texture2D>("LegacyConsoleInterface/Common/StarEmpty");
    }

    public override void PreDrawResources(PlayerStatsSnapshot snapshot)
    {
        EnsureAssets();
        current = snapshot;
    }

    private static bool InventoryOpen => Main.playerInventory;

    private static float ResourceWidth => LegacyHudLayout.ResourceScreenWidth(Main.screenWidth, Main.playerInventory);

    public override void DrawLife(SpriteBatch spriteBatch)
    {
        LegacyUiConfig config = ModContent.GetInstance<LegacyUiConfig>();
        if (config == null || !LegacyHudLayout.ShouldDrawResources(config.Enabled, config.LegacyHealthMana))
            return;
        if (Main.LocalPlayer == null || Main.LocalPlayer.dead || Main.LocalPlayer.ghost || ConsoleMenuSystem.MenuContentShown)
            return;
        if (heartRed == null || heartGold == null || heartEmpty == null || !heartRed.IsLoaded || !heartGold.IsLoaded || !heartEmpty.IsLoaded)
            return;

        int heartCount = LegacyHudLayout.HeartCount(current.AmountOfLifeHearts);
        if (heartCount <= 0)
            return;
        float scale = LegacyHudLayout.EffectiveScale(config.HealthManaScalePercent / 100f);

        for (int index = 0; index < heartCount; index++)
        {
            HudRect rect = LegacyHudLayout.HeartRect(index, heartCount, ResourceWidth, scale, InventoryOpen);
            var destination = LegacyDraw.ToRectangle(rect);
            spriteBatch.Draw(heartEmpty.Value, destination, Color.White);

            float fill = LegacyHudLayout.HeartFill(index, current.Life, current.LifeMax, heartCount);
            bool gold = LegacyHudLayout.IsGoldHeart(index, current.LifeMax, heartCount);
            Texture2D full = gold ? heartGold.Value : heartRed.Value;
            DrawPartial(spriteBatch, full, destination, fill, Color.White);
        }

        if (config.ShowHealthNumbers)
        {
            HudRect block = LegacyHudLayout.LifeBlockRect(heartCount, ResourceWidth, scale, InventoryOpen);
            string text = current.Life + "/" + current.LifeMax;
            float textScale = 0.78f * scale;
            Vector2 size = FontAssets.MouseText.Value.MeasureString(text) * textScale;
            Vector2 position = new(block.Right - size.X, block.Bottom);
            ChatManager.DrawColorCodedStringWithShadow(
                spriteBatch,
                FontAssets.MouseText.Value,
                text,
                position,
                new Color(255, 244, 214),
                0f,
                Vector2.Zero,
                new Vector2(textScale));
        }
    }

    public override void DrawMana(SpriteBatch spriteBatch)
    {
        LegacyUiConfig config = ModContent.GetInstance<LegacyUiConfig>();
        if (config == null || !LegacyHudLayout.ShouldDrawResources(config.Enabled, config.LegacyHealthMana))
            return;
        if (Main.LocalPlayer == null || Main.LocalPlayer.dead || Main.LocalPlayer.ghost || ConsoleMenuSystem.MenuContentShown)
            return;
        if (starBlue == null || starEmpty == null || !starBlue.IsLoaded || !starEmpty.IsLoaded)
            return;

        int starCount = LegacyHudLayout.StarCount(current.AmountOfManaStars);
        if (starCount <= 0)
            return;
        float scale = LegacyHudLayout.EffectiveScale(config.HealthManaScalePercent / 100f);

        int heartCount = LegacyHudLayout.HeartCount(current.AmountOfLifeHearts);
        for (int index = 0; index < starCount; index++)
        {
            HudRect rect = LegacyHudLayout.ManaStarRect(index, starCount, heartCount, ResourceWidth, config.ShowHealthNumbers, scale, InventoryOpen);
            var destination = LegacyDraw.ToRectangle(rect);
            spriteBatch.Draw(starEmpty.Value, destination, Color.White);

            float fill = LegacyHudLayout.ManaFill(index, current.Mana, current.ManaMax, starCount);
            DrawPartial(spriteBatch, starBlue.Value, destination, fill, Color.White);
        }
    }

    public override bool PreHover(out bool hoveringLife)
    {
        hoveringLife = false;
        LegacyUiConfig config = ModContent.GetInstance<LegacyUiConfig>();
        if (config == null || !LegacyHudLayout.ShouldDrawResources(config.Enabled, config.LegacyHealthMana))
            return false;
        if (Main.LocalPlayer == null || Main.LocalPlayer.dead || Main.LocalPlayer.ghost || ConsoleMenuSystem.MenuContentShown)
            return false;

        PlayerStatsSnapshot snapshot = PlayerStats;
        float scale = LegacyHudLayout.EffectiveScale(config.HealthManaScalePercent / 100f);
        ResourceHover hover = LegacyHudLayout.ResourceHitTest(
            Main.mouseX,
            Main.mouseY,
            snapshot.AmountOfLifeHearts,
            snapshot.AmountOfManaStars,
            ResourceWidth,
            config.ShowHealthNumbers,
            scale,
            InventoryOpen);
        if (hover == ResourceHover.None)
            return false;
        hoveringLife = hover == ResourceHover.Life;
        return true;
    }

    private static void DrawPartial(SpriteBatch spriteBatch, Texture2D texture, Rectangle destination, float fill, Color tint)
    {
        if (fill <= 0f)
            return;
        if (fill >= 0.999f)
        {
            spriteBatch.Draw(texture, destination, tint);
            return;
        }

        int sourceHeight = Math.Max(1, (int)MathF.Round(texture.Height * fill));
        int destinationHeight = Math.Max(1, (int)MathF.Round(destination.Height * fill));
        spriteBatch.Draw(
            texture,
            new Rectangle(destination.X, destination.Y, destination.Width, destinationHeight),
            new Rectangle(0, 0, texture.Width, sourceHeight),
            tint);
    }
}
