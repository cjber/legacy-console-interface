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
    private int bannerTimer;
    private string bannerText = "";
    private int lastSelectedSlot = -1;
    private int lastSelectedType = -1;
    private bool warnedMissingResourceSetter;

    public override void Unload()
    {
        slotBack = null;
        slotSelected = null;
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

        const float textScale = 0.86f;
        Vector2 textSize = FontAssets.MouseText.Value.MeasureString(text) * textScale;
        HudRect bounds = LegacyHudLayout.HotbarBounds(LegacyHudLayout.HotbarSlotCount, scale, originX, LegacyHudLayout.HotbarOriginY);
        float boxWidth = textSize.X + 24f;
        float boxHeight = 26f;
        float boxX = Math.Max(6f, bounds.X + (bounds.Width - boxWidth) * 0.5f);
        float boxY = bounds.Bottom + 8f;

        FillRect(spriteBatch, boxX, boxY, boxWidth, boxHeight, new Color(8, 16, 34) * (0.78f * alpha));
        DrawBorder(spriteBatch, new HudRect(boxX, boxY, boxWidth, boxHeight), new Color(255, 210, 96) * (0.8f * alpha), 1f);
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

        FillRect(spriteBatch, 0f, 0f, Main.screenWidth, Main.screenHeight, new Color(3, 7, 16) * 0.5f);
        FillRect(spriteBatch, panel.X, panel.Y, panel.Width, panel.Height, new Color(17, 33, 60) * 0.9f);
        FillRect(spriteBatch, panel.X, panel.Y, panel.Width, panel.Height * 0.42f, new Color(29, 54, 94) * 0.38f);
        FillRect(spriteBatch, panel.X, panel.Y + panel.Height * 0.42f, panel.Width, panel.Height * 0.3f, new Color(20, 39, 72) * 0.24f);

        float headerHeight = 30f;
        float footerHeight = 26f;
        FillRect(spriteBatch, panel.X, panel.Y, panel.Width, headerHeight, new Color(8, 17, 34) * 0.95f);
        FillRect(spriteBatch, panel.X, panel.Y + headerHeight, panel.Width, 2f, new Color(255, 206, 84) * 0.85f);
        FillRect(spriteBatch, panel.X, panel.Bottom - footerHeight, panel.Width, footerHeight, new Color(8, 17, 34) * 0.95f);
        FillRect(spriteBatch, panel.X, panel.Bottom - footerHeight - 2f, panel.Width, 2f, new Color(255, 206, 84) * 0.85f);

        for (int stripe = 0; stripe < 5; stripe++)
        {
            float stripeY = panel.Y + headerHeight + 18f + stripe * 46f;
            if (stripeY > panel.Bottom - footerHeight - 20f)
                break;
            FillRect(spriteBatch, panel.X + 4f, stripeY, panel.Width - 8f, 1f, new Color(110, 155, 215) * 0.08f);
        }

        DrawBorder(spriteBatch, panel, new Color(92, 139, 204), 3f);
        DrawBorder(spriteBatch, panel.Inflate(-4f), new Color(255, 206, 84) * 0.62f, 1f);
        DrawCornerBrackets(spriteBatch, panel, 18f, 3f, new Color(255, 218, 112));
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

        float headerHeight = 30f;
        string title = Language.GetTextValue("Mods.LegacyConsoleInterface.UI.InventoryTitle");
        const float titleScale = 0.82f;
        Vector2 titleSize = FontAssets.MouseText.Value.MeasureString(title) * titleScale;
        Vector2 titlePosition = new(
            panel.X + (panel.Width - titleSize.X) * 0.5f,
            panel.Y + (headerHeight - titleSize.Y) * 0.5f - 1f);
        ChatManager.DrawColorCodedStringWithShadow(
            spriteBatch,
            FontAssets.MouseText.Value,
            title,
            titlePosition,
            new Color(255, 218, 112),
            0f,
            Vector2.Zero,
            new Vector2(titleScale));

        float footerHeight = 26f;
        string footer = Language.GetTextValue("Mods.LegacyConsoleInterface.UI.InventoryFooter");
        const float footerScale = 0.68f;
        Vector2 footerSize = FontAssets.MouseText.Value.MeasureString(footer) * footerScale;
        Vector2 footerPosition = new(
            panel.X + (panel.Width - footerSize.X) * 0.5f,
            panel.Bottom - footerHeight + (footerHeight - footerSize.Y) * 0.5f - 1f);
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

    private static void DrawBorder(SpriteBatch spriteBatch, HudRect rect, Color color, float thickness)
    {
        FillRect(spriteBatch, rect.X, rect.Y, rect.Width, thickness, color);
        FillRect(spriteBatch, rect.X, rect.Bottom - thickness, rect.Width, thickness, color);
        FillRect(spriteBatch, rect.X, rect.Y, thickness, rect.Height, color);
        FillRect(spriteBatch, rect.Right - thickness, rect.Y, thickness, rect.Height, color);
    }

    private static void DrawCornerBrackets(SpriteBatch spriteBatch, HudRect rect, float length, float thickness, Color color)
    {
        float inset = 7f;
        float left = rect.X + inset;
        float right = rect.Right - inset;
        float top = rect.Y + inset;
        float bottom = rect.Bottom - inset;

        FillRect(spriteBatch, left, top, length, thickness, color);
        FillRect(spriteBatch, left, top, thickness, length, color);
        FillRect(spriteBatch, right - length, top, length, thickness, color);
        FillRect(spriteBatch, right - thickness, top, thickness, length, color);
        FillRect(spriteBatch, left, bottom - thickness, length, thickness, color);
        FillRect(spriteBatch, left, bottom - length, thickness, length, color);
        FillRect(spriteBatch, right - length, bottom - thickness, length, thickness, color);
        FillRect(spriteBatch, right - thickness, bottom - length, thickness, length, color);
    }
}
