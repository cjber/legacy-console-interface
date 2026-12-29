using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria.UI.Chat;

namespace LegacyConsoleInterface.Common;

/// <summary>Drawing helpers and texture lookups shared by the HUD, the console menu and the radial hotbar.</summary>
internal static class LegacyDraw
{
    public static readonly Color PanelFill = new(20, 35, 63);
    public static readonly Color FooterFill = new(13, 23, 43);
    public static readonly Color Gold = new(255, 218, 112);
    public static readonly Color PaleGold = new(255, 232, 150);
    public static readonly Color Cream = new(255, 244, 214);
    public static readonly Color PaleBlue = new(184, 212, 246);
    public static readonly Color SlotLabel = new(205, 224, 255);
    public static readonly Color Short = new(255, 120, 110);

    private static readonly Dictionary<string, Asset<Texture2D>> Textures = new();

    /// <summary>A texture from LegacyConsoleInterface/Common, or null until it has loaded.</summary>
    public static Texture2D Texture(string name)
    {
        if (!Textures.TryGetValue(name, out Asset<Texture2D> asset))
        {
            asset = ModContent.Request<Texture2D>("LegacyConsoleInterface/Common/" + name);
            Textures[name] = asset;
        }
        return asset.IsLoaded ? asset.Value : null;
    }

    public static void Unload() => Textures.Clear();

    public static Rectangle ToRectangle(HudRect rect) =>
        new((int)MathF.Round(rect.X), (int)MathF.Round(rect.Y), (int)MathF.Round(rect.Width), (int)MathF.Round(rect.Height));

    public static void FillRect(SpriteBatch spriteBatch, HudRect rect, Color color) =>
        FillRect(spriteBatch, rect.X, rect.Y, rect.Width, rect.Height, color);

    public static void FillRect(SpriteBatch spriteBatch, float x, float y, float width, float height, Color color)
    {
        int pixelWidth = (int)MathF.Round(width);
        int pixelHeight = (int)MathF.Round(height);
        if (pixelWidth <= 0 || pixelHeight <= 0)
            return;
        spriteBatch.Draw(
            TextureAssets.MagicPixel.Value,
            new Rectangle((int)MathF.Round(x), (int)MathF.Round(y), pixelWidth, pixelHeight),
            color);
    }

    public static Vector2 MeasureText(string text, float scale) =>
        FontAssets.MouseText.Value.MeasureString(text) * scale;

    public static void DrawText(SpriteBatch spriteBatch, string text, float x, float y, Color color, float scale)
    {
        ChatManager.DrawColorCodedStringWithShadow(
            spriteBatch,
            FontAssets.MouseText.Value,
            text,
            new Vector2(x, y),
            color,
            0f,
            Vector2.Zero,
            new Vector2(scale));
    }

    public static void DrawSmallText(SpriteBatch spriteBatch, string text, float x, float y, Color color, float scale)
    {
        ChatManager.DrawColorCodedStringWithShadow(
            spriteBatch,
            FontAssets.ItemStack.Value,
            text,
            new Vector2(x, y),
            color,
            0f,
            Vector2.Zero,
            new Vector2(scale));
    }

    /// <summary>
    /// One console slot: the slot sprite, the gold frame when selected (half strength when only
    /// hovered), the item icon, its stack count and an optional key label.
    /// </summary>
    public static void DrawItemSlot(SpriteBatch spriteBatch, HudRect rect, Item item, bool selected, bool hovered, float scale, float opacity, string label = null)
    {
        Texture2D slot = Texture("LegacySlot");
        Texture2D frame = Texture("LegacySlotSelected");
        if (slot == null || frame == null)
            return;

        spriteBatch.Draw(slot, ToRectangle(rect), Color.White * ((selected || hovered ? 1f : 0.94f) * opacity));
        if (selected || hovered)
            spriteBatch.Draw(frame, ToRectangle(rect.Inflate(LegacyHudLayout.SelectPadding)), Color.White * ((selected ? 1f : 0.5f) * opacity));

        if (item != null && !item.IsAir)
        {
            Vector2 center = new(rect.X + rect.Width * 0.5f, rect.Y + rect.Height * 0.5f);
            Color environment = Color.White * ((selected || hovered ? 1f : 0.9f) * opacity);
            ItemSlot.DrawItemIcon(item, 13, spriteBatch, center, 0.88f * scale, 32f, environment);

            if (item.stack > 1)
            {
                string stackText = item.stack.ToString();
                float stackScale = 0.72f * scale;
                Vector2 stackSize = FontAssets.ItemStack.Value.MeasureString(stackText) * stackScale;
                DrawSmallText(spriteBatch, stackText, rect.Right - stackSize.X - 2f * scale, rect.Bottom - stackSize.Y - scale, Color.White * opacity, stackScale);
            }
        }

        if (!string.IsNullOrEmpty(label))
            DrawSmallText(spriteBatch, label, rect.X + 3f * scale, rect.Y + scale, (selected ? PaleGold : SlotLabel) * opacity, 0.56f * scale);
    }

    /// <summary>A short gold and blue banner box with centred text, used for tabs, labels and the radial hotbar.</summary>
    public static void DrawBanner(SpriteBatch spriteBatch, HudRect box, string text, float textScale, Color textColor, float alpha)
    {
        Texture2D banner = Texture("LegacyBanner");
        if (banner == null)
            return;
        FillRect(spriteBatch, box, PanelFill * (0.9f * alpha));
        DrawNineSliceFrame(spriteBatch, banner, box, LegacyHudLayout.BannerBorder, Color.White * alpha);
        Vector2 size = MeasureText(text, textScale);
        DrawText(spriteBatch, text, box.X + (box.Width - size.X) * 0.5f, box.Y + (box.Height - size.Y) * 0.5f + 2f, textColor * alpha, textScale);
    }

    public static void DrawNineSliceFrame(SpriteBatch spriteBatch, Texture2D texture, HudRect bounds, int border, Color color, int topInset = 0)
    {
        int x = (int)MathF.Round(bounds.X);
        int y = (int)MathF.Round(bounds.Y);
        int width = Math.Max(1, (int)MathF.Round(bounds.Width));
        int height = Math.Max(1, (int)MathF.Round(bounds.Height));
        int textureWidth = texture.Width;
        int textureHeight = texture.Height;
        if (width < border * 2 + 1 || height < border * 2 + 1 || textureWidth <= border * 2 || textureHeight <= border * 2)
        {
            spriteBatch.Draw(texture, new Rectangle(x, y, width, height), color);
            return;
        }

        spriteBatch.Draw(texture, new Rectangle(x, y, border, border), new Rectangle(0, 0, border, border), color);
        spriteBatch.Draw(texture, new Rectangle(x + width - border, y, border, border), new Rectangle(textureWidth - border, 0, border, border), color);
        spriteBatch.Draw(texture, new Rectangle(x, y + height - border, border, border), new Rectangle(0, textureHeight - border, border, border), color);
        spriteBatch.Draw(
            texture,
            new Rectangle(x + width - border, y + height - border, border, border),
            new Rectangle(textureWidth - border, textureHeight - border, border, border),
            color);

        int horizontalSpan = width - border * 2;
        int segmentWidth = textureWidth - border * 2;
        for (int offset = 0; offset < horizontalSpan; offset += segmentWidth)
        {
            int part = Math.Min(segmentWidth, horizontalSpan - offset);
            int skip = Math.Max(0, topInset - border - offset);
            if (skip < part)
                spriteBatch.Draw(
                    texture,
                    new Rectangle(x + border + offset + skip, y, part - skip, border),
                    new Rectangle(border + skip, 0, part - skip, border),
                    color);
            spriteBatch.Draw(
                texture,
                new Rectangle(x + border + offset, y + height - border, part, border),
                new Rectangle(border, textureHeight - border, part, border),
                color);
        }

        int verticalSpan = height - border * 2;
        int segmentHeight = textureHeight - border * 2;
        for (int offset = 0; offset < verticalSpan; offset += segmentHeight)
        {
            int part = Math.Min(segmentHeight, verticalSpan - offset);
            spriteBatch.Draw(
                texture,
                new Rectangle(x, y + border + offset, border, part),
                new Rectangle(0, border, border, part),
                color);
            spriteBatch.Draw(
                texture,
                new Rectangle(x + width - border, y + border + offset, border, part),
                new Rectangle(textureWidth - border, border, border, part),
                color);
        }
    }

    public static void DrawTiledStrip(SpriteBatch spriteBatch, Texture2D texture, float x, float y, float width, Color color)
    {
        int startX = (int)MathF.Round(x);
        int startY = (int)MathF.Round(y);
        int remaining = Math.Max(0, (int)MathF.Round(width));
        int segmentWidth = texture.Width;
        for (int offset = 0; offset < remaining; offset += segmentWidth)
        {
            int part = Math.Min(segmentWidth, remaining - offset);
            spriteBatch.Draw(
                texture,
                new Rectangle(startX + offset, startY, part, texture.Height),
                new Rectangle(0, 0, part, texture.Height),
                color);
        }
    }
}
