using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.ResourceSets;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria.UI.Chat;

namespace LegacyConsoleInterface.Common;

/// <summary>
/// Replaces the vanilla hotbar with a legacy console ten slot hotbar, wraps the inventory in a
/// legacy console panel and switches the active resource display to the legacy hearts and stars.
/// </summary>
public class LegacyHudSystem : ModSystem
{
    private const string HotbarLayerName = "Vanilla: Hotbar";
    private const string InventoryLayerName = "Vanilla: Inventory";
    private const string BackdropLayerName = "LegacyConsole: Inventory Backdrop";
    private const string FrameLayerName = "LegacyConsole: Inventory Frame";
    private const string LegacyHotbarLayerName = "LegacyConsole: Hotbar";

    private readonly ResourceSetTracker resourceSetTracker = new();
    private Asset<Texture2D> slotBack;
    private Asset<Texture2D> slotSelected;
    private Asset<Texture2D> panelTexture;
    private Asset<Texture2D> bannerTexture;
    private Asset<Texture2D> trimTexture;
    private int bannerTimer;
    private string bannerText = "";
    private int lastSelectedSlot = -1;
    private int lastSelectedType = -1;
    private bool warnedMissingResourceSetter;

    public override void Unload()
    {
        slotBack = null;
        slotSelected = null;
        panelTexture = null;
        bannerTexture = null;
        trimTexture = null;
        resourceSetTracker.Reset();
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        if (Main.dedServ)
            return;
        LegacyUiConfig config = ModContent.GetInstance<LegacyUiConfig>();
        if (config == null || !config.Enabled)
            return;

        if (config.LegacyHotbar)
        {
            int hotbarIndex = layers.FindIndex(layer => layer.Name == HotbarLayerName);
            if (hotbarIndex >= 0)
            {
                layers.RemoveAt(hotbarIndex);
                layers.Insert(hotbarIndex, new LegacyGameInterfaceLayer(
                    LegacyHotbarLayerName,
                    DrawHotbar,
                    InterfaceScaleType.UI));
            }
        }

        if (config.LegacyInventoryPanel)
        {
            int backdropIndex = layers.FindIndex(layer => layer.Name == "Vanilla: NPC / Sign Dialog");
            if (backdropIndex < 0)
                backdropIndex = layers.FindIndex(layer => layer.Name == "Vanilla: Resource Bars");
            if (backdropIndex < 0)
                backdropIndex = layers.FindIndex(layer => layer.Name == InventoryLayerName);
            if (backdropIndex >= 0)
            {
                layers.Insert(backdropIndex, new LegacyGameInterfaceLayer(
                    BackdropLayerName,
                    DrawInventoryBackdrop,
                    InterfaceScaleType.UI));
            }

            int inventoryIndex = layers.FindIndex(layer => layer.Name == InventoryLayerName);
            if (inventoryIndex >= 0)
            {
                layers.Insert(inventoryIndex + 1, new LegacyGameInterfaceLayer(
                    FrameLayerName,
                    DrawInventoryFrame,
                    InterfaceScaleType.UI));
            }
        }
    }

    public override void UpdateUI(GameTime gameTime)
    {
        if (Main.dedServ)
            return;
        LegacyUiConfig config = ModContent.GetInstance<LegacyUiConfig>();
        if (config == null)
            return;

        SyncLegacyResourceSet(config);
        if (Main.gameMenu)
            return;

        Player player = Main.LocalPlayer;
        if (player == null || player.inventory == null || player.inventory.Length == 0)
            return;

        int duration = LegacyHudLayout.BannerDurationTicks(config.BannerSeconds);
        int selected = Math.Clamp(player.selectedItem, 0, player.inventory.Length - 1);
        Item item = player.inventory[selected];
        int type = item?.type ?? 0;
        if (selected != lastSelectedSlot || type != lastSelectedType)
        {
            lastSelectedSlot = selected;
            lastSelectedType = type;
            bannerTimer = duration;
            bannerText = "";
            if (item != null && !item.IsAir)
            {
                bannerText = item.AffixName();
                if (item.stack > 1)
                    bannerText += " (" + item.stack + ")";
            }
        }
        else if (bannerTimer > 0)
        {
            bannerTimer = Math.Min(bannerTimer - 1, duration);
        }
    }

    private void SyncLegacyResourceSet(LegacyUiConfig config)
    {
        bool wantLegacy = LegacyHudLayout.ShouldDrawResources(config.Enabled, config.LegacyHealthMana);
        PlayerResourceSetsManager manager = Main.ResourceSetsManager;
        if (manager == null)
            return;
        LegacyConsoleResourceSet legacy = ModContent.GetInstance<LegacyConsoleResourceSet>();
        if (legacy == null)
            return;

        // tModLoader has no public API to choose a resource display set: PlayerResourceSetsManager.SetActive
        // is private, and the public CycleResourceSet steps one entry and writes the client config. Reflection
        // is the least invasive way to switch sets without changing the player's saved vanilla choice.
        MethodInfo setter = typeof(PlayerResourceSetsManager).GetMethod(
            "SetActive",
            BindingFlags.Instance | BindingFlags.NonPublic,
            null,
            new[] { typeof(string) },
            null);
        if (setter == null)
        {
            if (!warnedMissingResourceSetter)
            {
                warnedMissingResourceSetter = true;
                ModContent.GetInstance<LegacyConsoleInterface>()?.Logger.Warn(
                    "Legacy Console Interface: could not find PlayerResourceSetsManager.SetActive; the vanilla health style will be used.");
            }
            return;
        }

        string desiredKey = resourceSetTracker.NextKey(manager.ActiveSetKeyName, wantLegacy, legacy.ConfigKey);
        if (string.IsNullOrEmpty(desiredKey))
            return;

        try
        {
            setter.Invoke(manager, new object[] { desiredKey });
        }
        catch (Exception exception)
        {
            if (!warnedMissingResourceSetter)
            {
                warnedMissingResourceSetter = true;
                ModContent.GetInstance<LegacyConsoleInterface>()?.Logger.Warn(
                    "Legacy Console Interface: failed to switch the health style: " + exception.Message);
            }
        }
    }

    private bool DrawHotbar()
    {
        LegacyUiConfig config = ModContent.GetInstance<LegacyUiConfig>();
        if (config == null)
            return true;
        if (Main.dedServ)
            return true;
        if (slotBack == null)
            slotBack = ModContent.Request<Texture2D>("LegacyConsoleInterface/Common/LegacySlot");
        if (slotSelected == null)
            slotSelected = ModContent.Request<Texture2D>("LegacyConsoleInterface/Common/LegacySlotSelected");
        if (!slotBack.IsLoaded || !slotSelected.IsLoaded)
            return true;

        Player player = Main.LocalPlayer;
        if (player == null || !LegacyHudLayout.ShouldDrawHotbar(
                config.Enabled,
                config.LegacyHotbar,
                Main.playerInventory,
                player.ghost,
                Main.gameMenu))
            return true;

        SpriteBatch spriteBatch = Main.spriteBatch;
        float scale = LegacyHudLayout.EffectiveScale(config.HotbarScalePercent / 100f);
        float opacity = LegacyHudLayout.HotbarOpacity(config.HotbarOpacityPercent);
        float originX = LegacyHudLayout.HotbarStartX(config.CenterHotbar, scale, Main.screenWidth);
        bool canHover = !player.hbLocked;
        int hovered = canHover
            ? LegacyHudLayout.HotbarSlotAt(Main.mouseX, Main.mouseY, LegacyHudLayout.HotbarSlotCount, scale, originX, LegacyHudLayout.HotbarOriginY)
            : -1;

        for (int index = 0; index < LegacyHudLayout.HotbarSlotCount; index++)
        {
            if (index == hovered)
            {
                player.mouseInterface = true;
                player.cursorItemIconEnabled = false;
                if (Main.mouseLeft && !Main.blockMouse)
                    player.changeItem = index;

                Item hoverItem = player.inventory[index];
                Main.hoverItemName = hoverItem.AffixName();
                if (hoverItem.stack > 1)
                    Main.hoverItemName += " (" + hoverItem.stack + ")";
                Main.rare = hoverItem.rare;
            }

            DrawSlot(
                spriteBatch,
                player,
                index,
                index == player.selectedItem,
                index == hovered,
                scale,
                originX,
                opacity);
        }

        int selectedItem = player.selectedItem;
        if (selectedItem >= 10 && (selectedItem != 58 || Main.mouseItem.type != ItemID.None))
        {
            DrawSlot(spriteBatch, player, selectedItem, true, false, scale, originX, opacity);
        }

        DrawSelectedBanner(spriteBatch, config, scale, originX);
        return true;
    }

    private void DrawSlot(SpriteBatch spriteBatch, Player player, int index, bool selected, bool hovered, float scale, float originX, float opacity)
    {
        HudRect rect = LegacyHudLayout.HotbarSlotRect(index, scale, originX, LegacyHudLayout.HotbarOriginY);
        Rectangle destination = ToRectangle(rect);
        spriteBatch.Draw(slotBack.Value, destination, Color.White * ((selected || hovered ? 1f : 0.94f) * opacity));

        if (selected)
        {
            Rectangle frame = ToRectangle(rect.Inflate(LegacyHudLayout.SelectPadding));
            spriteBatch.Draw(slotSelected.Value, frame, Color.White * opacity);
        }
        else if (hovered)
        {
            Rectangle frame = ToRectangle(rect.Inflate(LegacyHudLayout.SelectPadding));
            spriteBatch.Draw(slotSelected.Value, frame, Color.White * (0.5f * opacity));
        }

        Item item = player.inventory[index];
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
                Vector2 stackPosition = new(rect.Right - stackSize.X - 2f * scale, rect.Bottom - stackSize.Y - scale);
                ChatManager.DrawColorCodedStringWithShadow(
                    spriteBatch,
                    FontAssets.ItemStack.Value,
                    stackText,
                    stackPosition,
                    Color.White * opacity,
                    0f,
                    Vector2.Zero,
                    new Vector2(stackScale));
            }
        }

        if (index < LegacyHudLayout.HotbarSlotCount)
        {
            string label = LegacyHudLayout.HotbarKeyLabel(index);
            float labelScale = 0.56f * scale;
            ChatManager.DrawColorCodedStringWithShadow(
                spriteBatch,
                FontAssets.ItemStack.Value,
                label,
                new Vector2(rect.X + 3f * scale, rect.Y + scale),
                (selected ? new Color(255, 232, 150) : new Color(205, 224, 255)) * opacity,
                0f,
                Vector2.Zero,
                new Vector2(labelScale));
        }
    }

    private void DrawSelectedBanner(SpriteBatch spriteBatch, LegacyUiConfig config, float scale, float originX)
    {
        if (!LegacyHudLayout.ShouldShowBanner(
                config.Enabled && config.SelectedItemBanner && config.LegacyHotbar,
                config.AlwaysShowSelectedItemName,
                bannerTimer,
                Main.playerInventory))
            return;

        string text = bannerText;
        if (string.IsNullOrEmpty(text) && config.AlwaysShowSelectedItemName)
        {
            Player player = Main.LocalPlayer;
            int selected = Math.Clamp(player.selectedItem, 0, player.inventory.Length - 1);
            Item item = player.inventory[selected];
            if (item != null && !item.IsAir)
            {
                text = item.AffixName();
                if (item.stack > 1)
                    text += " (" + item.stack + ")";
            }
        }
        if (string.IsNullOrEmpty(text))
            return;

        float alpha = config.AlwaysShowSelectedItemName
            ? 1f
            : LegacyHudLayout.BannerAlpha(bannerTimer);
        if (alpha <= 0f)
            return;

        if (bannerTexture == null)
            bannerTexture = ModContent.Request<Texture2D>("LegacyConsoleInterface/Common/LegacyBanner");
        if (!bannerTexture.IsLoaded)
            return;

        const float textScale = 0.86f;
        Vector2 textSize = FontAssets.MouseText.Value.MeasureString(text) * textScale;
        HudRect bounds = LegacyHudLayout.HotbarBounds(LegacyHudLayout.HotbarSlotCount, scale, originX, LegacyHudLayout.HotbarOriginY);
        float boxWidth = textSize.X + 24f;
        float boxHeight = 28f;
        float boxX = Math.Max(6f, bounds.X + (bounds.Width - boxWidth) * 0.5f);
        float boxY = bounds.Bottom + 8f;

        FillRect(spriteBatch, boxX, boxY, boxWidth, boxHeight, new Color(20, 35, 63) * (0.86f * alpha));
        DrawNineSliceFrame(
            spriteBatch,
            bannerTexture.Value,
            new HudRect(boxX, boxY, boxWidth, boxHeight),
            LegacyHudLayout.BannerBorder,
            Color.White * alpha);
        ChatManager.DrawColorCodedStringWithShadow(
            spriteBatch,
            FontAssets.MouseText.Value,
            text,
            new Vector2(boxX + 12f, boxY + (boxHeight - textSize.Y) * 0.5f - 1f),
            new Color(255, 244, 214) * alpha,
            0f,
            Vector2.Zero,
            new Vector2(textScale));
    }

    private bool DrawInventoryBackdrop()
    {
        LegacyUiConfig config = ModContent.GetInstance<LegacyUiConfig>();
        if (config == null || !LegacyHudLayout.ShouldDrawInventoryPanel(
                config.Enabled,
                config.LegacyInventoryPanel,
                Main.playerInventory,
                Main.gameMenu))
            return true;

        SpriteBatch spriteBatch = Main.spriteBatch;
        HudRect panel = LegacyHudLayout.PanelBounds(Main.screenWidth, Main.screenHeight);
        if (panel.Width <= 0f || panel.Height <= 0f)
            return true;

        if (panelTexture == null)
            panelTexture = ModContent.Request<Texture2D>("LegacyConsoleInterface/Common/LegacyPanel");
        if (trimTexture == null)
            trimTexture = ModContent.Request<Texture2D>("LegacyConsoleInterface/Common/LegacyTrim");
        if (!panelTexture.IsLoaded || !trimTexture.IsLoaded)
            return true;

        float border = LegacyHudLayout.PanelBorder;
        float footerHeight = 26f;
        float footerTop = panel.Bottom - border - footerHeight;

        FillRect(spriteBatch, 0f, 0f, Main.screenWidth, Main.screenHeight, new Color(4, 8, 18) * 0.55f);
        FillRect(spriteBatch, panel.X, panel.Y, panel.Width, panel.Height, new Color(20, 35, 63) * 0.95f);
        FillRect(
            spriteBatch,
            panel.X + border,
            footerTop + 4f,
            panel.Width - border * 2f,
            footerHeight - 4f,
            new Color(13, 23, 43) * 0.95f);
        DrawTiledStrip(spriteBatch, trimTexture.Value, panel.X + border, footerTop, panel.Width - border * 2f, Color.White);
        DrawNineSliceFrame(spriteBatch, panelTexture.Value, panel, LegacyHudLayout.PanelBorder, Color.White);
        return true;
    }

    private bool DrawInventoryFrame()
    {
        LegacyUiConfig config = ModContent.GetInstance<LegacyUiConfig>();
        if (config == null || !LegacyHudLayout.ShouldDrawInventoryPanel(
                config.Enabled,
                config.LegacyInventoryPanel,
                Main.playerInventory,
                Main.gameMenu))
            return true;

        SpriteBatch spriteBatch = Main.spriteBatch;
        HudRect panel = LegacyHudLayout.PanelBounds(Main.screenWidth, Main.screenHeight);
        if (panel.Width <= 0f || panel.Height <= 0f)
            return true;

        string title = Language.GetTextValue("Mods.LegacyConsoleInterface.UI.InventoryTitle");
        const float titleScale = 0.82f;
        Vector2 titleSize = FontAssets.MouseText.Value.MeasureString(title) * titleScale;
        Vector2 titlePosition = new(
            panel.X + (panel.Width - titleSize.X) * 0.5f,
            panel.Y + 10f);
        ChatManager.DrawColorCodedStringWithShadow(
            spriteBatch,
            FontAssets.MouseText.Value,
            title,
            titlePosition,
            new Color(255, 218, 112),
            0f,
            Vector2.Zero,
            new Vector2(titleScale));

        float border = LegacyHudLayout.PanelBorder;
        float footerHeight = 26f;
        float footerTop = panel.Bottom - border - footerHeight;
        string footer = Language.GetTextValue("Mods.LegacyConsoleInterface.UI.InventoryFooter");
        const float footerScale = 0.68f;
        Vector2 footerSize = FontAssets.MouseText.Value.MeasureString(footer) * footerScale;
        Vector2 footerPosition = new(
            panel.X + (panel.Width - footerSize.X) * 0.5f,
            footerTop + 4f + (footerHeight - 4f - footerSize.Y) * 0.5f - 1f);
        ChatManager.DrawColorCodedStringWithShadow(
            spriteBatch,
            FontAssets.MouseText.Value,
            footer,
            footerPosition,
            new Color(184, 212, 246),
            0f,
            Vector2.Zero,
            new Vector2(footerScale));
        return true;
    }

    private static Rectangle ToRectangle(HudRect rect) =>
        new((int)MathF.Round(rect.X), (int)MathF.Round(rect.Y), (int)MathF.Round(rect.Width), (int)MathF.Round(rect.Height));

    private static void FillRect(SpriteBatch spriteBatch, float x, float y, float width, float height, Color color)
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

    private static void DrawNineSliceFrame(SpriteBatch spriteBatch, Texture2D texture, HudRect bounds, int border, Color color)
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
            spriteBatch.Draw(
                texture,
                new Rectangle(x + border + offset, y, part, border),
                new Rectangle(border, 0, part, border),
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

    private static void DrawTiledStrip(SpriteBatch spriteBatch, Texture2D texture, float x, float y, float width, Color color)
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
