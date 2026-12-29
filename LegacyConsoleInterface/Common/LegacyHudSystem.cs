using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent.UI.ResourceSets;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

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
    private const string CraftingLayerName = "LegacyConsole: Crafting";
    private const string RadialLayerName = "LegacyConsole: Radial Hotbar";

    private readonly ResourceSetTracker resourceSetTracker = new();
    private int bannerTimer;
    private string bannerText = "";
    private int lastSelectedSlot = -1;
    private int lastSelectedType = -1;
    private bool warnedMissingResourceSetter;

    public override void Load()
    {
        On_AchievementAdvisor.DrawOneAchievement += HideAchievementAdvisor;
    }

    public override void Unload()
    {
        On_AchievementAdvisor.DrawOneAchievement -= HideAchievementAdvisor;
        resourceSetTracker.Reset();
    }

    // The vanilla achievement advisor icon sits over the legacy panel's tab row, so it is left out while the panel is shown.
    private static void HideAchievementAdvisor(
        On_AchievementAdvisor.orig_DrawOneAchievement orig,
        AchievementAdvisor self,
        SpriteBatch spriteBatch,
        Vector2 position,
        bool large)
    {
        if (ConsoleMenuSystem.TabsEnabled && Main.playerInventory && !Main.gameMenu)
            return;
        orig(self, spriteBatch, position, large);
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

        if (config.RadialHotbar)
        {
            int radialIndex = layers.FindIndex(layer => layer.Name == "Vanilla: Radial Hotbars");
            if (radialIndex < 0)
                radialIndex = layers.FindIndex(layer => layer.Name == LegacyHotbarLayerName || layer.Name == HotbarLayerName);
            if (radialIndex >= 0)
            {
                layers.Insert(radialIndex + 1, new LegacyGameInterfaceLayer(
                    RadialLayerName,
                    ConsoleMenuSystem.DrawRadial,
                    InterfaceScaleType.UI));
            }
        }

        // The console crafting screen takes the place of the vanilla inventory, so the vanilla
        // inventory and the info and builder toggles beside it are left out while it is shown.
        if (ConsoleMenuSystem.MenuContentShown)
        {
            int inventoryIndex = layers.FindIndex(layer => layer.Name == InventoryLayerName);
            if (inventoryIndex >= 0)
            {
                layers[inventoryIndex] = new LegacyGameInterfaceLayer(
                    CraftingLayerName,
                    ConsoleMenuSystem.DrawMenuContent,
                    InterfaceScaleType.UI);
            }
            layers.RemoveAll(layer => layer.Name == "Vanilla: Info Accessories Bar" || layer.Name == "Vanilla: Builder Accessories Bar");
        }

        int toastIndex = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
        if (toastIndex >= 0)
            layers.Insert(toastIndex, new LegacyGameInterfaceLayer("LegacyConsole: Achievement Toast", AchievementMenu.DrawToast, InterfaceScaleType.UI));

        if (config.LegacyInventoryPanel)
        {
            int backdropIndex = layers.FindIndex(layer => layer.Name == "Vanilla: NPC / Sign Dialog");
            if (backdropIndex < 0)
                backdropIndex = layers.FindIndex(layer => layer.Name == "Vanilla: Resource Bars");
            if (backdropIndex < 0)
                backdropIndex = layers.FindIndex(layer => layer.Name == InventoryLayerName || layer.Name == CraftingLayerName);
            if (backdropIndex >= 0)
            {
                layers.Insert(backdropIndex, new LegacyGameInterfaceLayer(
                    BackdropLayerName,
                    DrawInventoryBackdrop,
                    InterfaceScaleType.UI));
            }

            int frameIndex = layers.FindIndex(layer => layer.Name == InventoryLayerName || layer.Name == CraftingLayerName);
            if (frameIndex >= 0)
            {
                layers.Insert(frameIndex + 1, new LegacyGameInterfaceLayer(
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

    private static void DrawSlot(SpriteBatch spriteBatch, Player player, int index, bool selected, bool hovered, float scale, float originX, float opacity)
    {
        HudRect rect = LegacyHudLayout.HotbarSlotRect(index, scale, originX, LegacyHudLayout.HotbarOriginY);
        string label = index < LegacyHudLayout.HotbarSlotCount ? LegacyHudLayout.HotbarKeyLabel(index) : null;
        LegacyDraw.DrawItemSlot(spriteBatch, rect, player.inventory[index], selected, hovered, scale, opacity, label);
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
        Vector2 textSize = LegacyDraw.MeasureText(text, textScale);
        HudRect bounds = LegacyHudLayout.HotbarBounds(LegacyHudLayout.HotbarSlotCount, scale, originX, LegacyHudLayout.HotbarOriginY);
        float boxWidth = textSize.X + 24f;
        float boxHeight = 28f;
        float boxX = Math.Max(6f, bounds.X + (bounds.Width - boxWidth) * 0.5f);
        float boxY = bounds.Bottom + 8f;

        HudRect banner = LegacyHudLayout.ClearBuffs(
            new HudRect(boxX, boxY, boxWidth, boxHeight),
            Main.LocalPlayer.buffType);
        LegacyDraw.DrawBanner(spriteBatch, banner, text, textScale, LegacyDraw.Cream, alpha);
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

        Texture2D panelTexture = LegacyDraw.Texture("LegacyPanel");
        Texture2D trimTexture = LegacyDraw.Texture("LegacyTrim");
        if (panelTexture == null || trimTexture == null)
            return true;

        float border = LegacyHudLayout.PanelBorder;
        float footerHeight = ConsoleMenuLayout.FooterHeight;
        float footerTop = panel.Bottom - border - footerHeight;
        bool customTab = ConsoleMenuSystem.MenuContentShown;
        float inset = ConsoleMenuLayout.FooterInset(customTab);
        float footerWidth = panel.Width - inset - ConsoleMenuLayout.FooterRightInset(customTab);

        LegacyDraw.FillRect(spriteBatch, 0f, 0f, Main.screenWidth, Main.screenHeight, new Color(4, 8, 18) * 0.55f);
        LegacyDraw.FillRect(spriteBatch, panel, LegacyDraw.PanelFill * 0.95f);
        LegacyDraw.FillRect(
            spriteBatch,
            panel.X + inset,
            footerTop + 4f,
            footerWidth,
            footerHeight - 4f,
            LegacyDraw.FooterFill * 0.95f);
        LegacyDraw.DrawTiledStrip(spriteBatch, trimTexture, panel.X + inset, footerTop, footerWidth, Color.White);
        LegacyDraw.DrawNineSliceFrame(spriteBatch, panelTexture, panel, LegacyHudLayout.PanelBorder, Color.White, ConsoleMenuLayout.HeaderInset(customTab));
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

        ConsoleMenuSystem.DrawTabs(spriteBatch, panel);

        float footerHeight = ConsoleMenuLayout.FooterHeight;
        float footerTop = panel.Bottom - LegacyHudLayout.PanelBorder - footerHeight;
        float TextTop(float height) => footerTop + 4f + (footerHeight - 4f - height) * 0.5f - 1f;

        string title = Language.GetTextValue("Mods.LegacyConsoleInterface.UI.InventoryTitle");
        const float titleScale = 0.82f;
        Vector2 titleSize = LegacyDraw.MeasureText(title, titleScale);
        float titleLeft = panel.X + ConsoleMenuLayout.TitleLeft;
        LegacyDraw.DrawText(spriteBatch, title, titleLeft, TextTop(titleSize.Y), LegacyDraw.Gold, titleScale);

        string footer = ConsoleMenuSystem.FooterText();
        float left = titleLeft + titleSize.X + 24f;
        float right = panel.Right - ConsoleMenuLayout.FooterRightInset(ConsoleMenuSystem.MenuContentShown) - 8f;
        if (right <= left)
            return true;

        float width = LegacyDraw.MeasureText(footer, 1f).X;
        float footerScale = Math.Min(0.68f, (right - left) / Math.Max(1f, width));
        Vector2 footerSize = LegacyDraw.MeasureText(footer, footerScale);
        float footerLeft = Math.Clamp(panel.X + (panel.Width - footerSize.X) * 0.5f, left, Math.Max(left, right - footerSize.X));
        LegacyDraw.DrawText(spriteBatch, footer, footerLeft, TextTop(footerSize.Y), LegacyDraw.PaleBlue, footerScale);
        return true;
    }
}
