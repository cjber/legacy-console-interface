using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LegacyConsoleInterface.Common;

/// <summary>
/// Server-side checks run by scripts/smoke.sh when LEGACY_CONSOLE_TEST=1. The hook checks the
/// registered config, defaults, layout rules and localisation the player sees. The normal game
/// never sets the variable.
/// </summary>
public class LegacyConsoleTestSystem : ModSystem
{
    private const string Prefix = "LEGACY_CONSOLE_TEST";

    public override void OnWorldLoad()
    {
        if (Environment.GetEnvironmentVariable("LEGACY_CONSOLE_TEST") != "1")
            return;
        if (Main.netMode == NetmodeID.MultiplayerClient)
            return;

        int passed = 0;
        int failed = 0;

        void Check(string name, bool ok)
        {
            if (ok)
                passed++;
            else
                failed++;
            Mod.Logger.Info($"{Prefix} {(ok ? "PASS" : "FAIL")} {name}");
        }

        Check("mod system is loaded", ModContent.GetInstance<LegacyHudSystem>() != null);
        if (!Main.dedServ)
        {
            Check("legacy health style is registered", ModContent.GetInstance<LegacyConsoleResourceSet>() != null);
            LegacyConsoleResourceSet resourceSet = ModContent.GetInstance<LegacyConsoleResourceSet>();
            if (resourceSet != null)
            {
                Check("legacy health style has a config key", !string.IsNullOrEmpty(resourceSet.ConfigKey));
                Check("legacy health style name is localised", IsLocalised(resourceSet.NameKey));
            }
        }
        Check("hotbar has ten slots", LegacyHudLayout.HotbarSlotCount == 10);
        Check("hotbar labels run from one to zero", LegacyHudLayout.HotbarKeyLabel(0) == "1" && LegacyHudLayout.HotbarKeyLabel(9) == "0");
        Check("centred hotbar sits in the middle", LegacyHudLayout.HotbarStartX(true, 1f, 800f) == 201f);
        Check("hotbar opacity clamps to the configured range", LegacyHudLayout.HotbarOpacity(10) == 0.5f && LegacyHudLayout.HotbarOpacity(100) == 1f);
        Check("inventory panel fills the screen", LegacyHudLayout.PanelBounds(800f, 600f) == new HudRect(0f, 0f, 800f, 600f));
        Check("panel border matches the frame sprite", LegacyHudLayout.PanelBorder == 8);
        Check("banner duration converts seconds to ticks", LegacyHudLayout.BannerDurationTicks(3) == 180);
        Check("partial Life Fruit upgrades show gold hearts", LegacyHudLayout.IsGoldHeart(19, 420, 20) && !LegacyHudLayout.IsGoldHeart(18, 420, 20));
        ResourceSetTracker tracker = new();
        string selected = tracker.NextKey("Default", true, "Legacy");
        Check("health style restore remembers the previous style", selected == "Legacy" && tracker.PreviousKey == "Default");
        Check("health style restore returns the previous style", tracker.NextKey("Legacy", false, "Legacy") == "Default");

        LegacyUiConfig config = ModContent.GetInstance<LegacyUiConfig>();
        Check("config is loaded", config != null);
        if (config != null)
        {
            Check("legacy interface is enabled by default", config.Enabled);
            Check("legacy hotbar is on by default", config.LegacyHotbar);
            Check("hotbar is left aligned by default", !config.CenterHotbar);
            Check("legacy health and mana is on by default", config.LegacyHealthMana);
            Check("health and mana scale defaults to 100", config.HealthManaScalePercent == 100);
            Check("legacy inventory panel is on by default", config.LegacyInventoryPanel);
            Check("selected item banner is on by default", config.SelectedItemBanner);
            Check("banner is not always visible by default", !config.AlwaysShowSelectedItemName);
            Check("banner duration defaults to 3 seconds", config.BannerSeconds == 3);
            Check("health numbers are off by default", !config.ShowHealthNumbers);
            Check("hotbar scale defaults to 100", config.HotbarScalePercent == 100);
            Check("hotbar opacity defaults to 100", config.HotbarOpacityPercent == 100);
            Check("radial hotbar is on by default", config.RadialHotbar);
            Check("console crafting menu is on by default", config.ConsoleCraftingMenu);
            Check("crafting into the inventory is on by default", config.CraftIntoInventory);
            Check("the menu opens on the Inventory tab by default", !config.RememberMenuTab);
        }

        Check("menu tab keys are registered", ConsoleMenuSystem.PreviousTabKey != null && ConsoleMenuSystem.NextTabKey != null);
        Check("radial hotbar key is registered", ConsoleMenuSystem.RadialHotbarKey != null);
        Check("achievement toast is on by default", config?.AchievementToast == true);
        if (!Main.dedServ)
        {
            AchievementMenu.Rebuild();
            var list = Main.Achievements.CreateAchievementsList();
            Check("the achievement list is not empty", list.Count > 0);
            bool named = list.Count > 0 && list.TrueForAll(a => IsLocalised(a.FriendlyName.Key) && IsLocalised(a.Description.Key));
            Check("every achievement has a name and description", named);
        }
        Check("eight crafting categories", ConsoleMenuLayout.Categories.Length == 8);

        var keys = new System.Collections.Generic.List<string>
        {
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.DisplayName",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.Enabled.Label",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.Enabled.Tooltip",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.LegacyHotbar.Label",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.LegacyHotbar.Tooltip",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.CenterHotbar.Label",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.CenterHotbar.Tooltip",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.LegacyHealthMana.Label",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.LegacyHealthMana.Tooltip",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.HealthManaScalePercent.Label",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.HealthManaScalePercent.Tooltip",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.LegacyInventoryPanel.Label",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.LegacyInventoryPanel.Tooltip",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.SelectedItemBanner.Label",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.SelectedItemBanner.Tooltip",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.AlwaysShowSelectedItemName.Label",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.AlwaysShowSelectedItemName.Tooltip",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.BannerSeconds.Label",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.BannerSeconds.Tooltip",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.ShowHealthNumbers.Label",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.ShowHealthNumbers.Tooltip",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.HotbarScalePercent.Label",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.HotbarScalePercent.Tooltip",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.HotbarOpacityPercent.Label",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.HotbarOpacityPercent.Tooltip",
            "Mods.LegacyConsoleInterface.UI.InventoryTitle",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.Headers.Hotbar",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.Headers.HealthMana",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.Headers.Menus",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.RadialHotbar.Label",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.RadialHotbar.Tooltip",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.ConsoleCraftingMenu.Label",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.ConsoleCraftingMenu.Tooltip",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.CraftIntoInventory.Label",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.CraftIntoInventory.Tooltip",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.RememberMenuTab.Label",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.RememberMenuTab.Tooltip",
            "Mods.LegacyConsoleInterface.Keybinds.PreviousMenuTab.DisplayName",
            "Mods.LegacyConsoleInterface.Keybinds.NextMenuTab.DisplayName",
            "Mods.LegacyConsoleInterface.Keybinds.RadialHotbar.DisplayName",
            "Mods.LegacyConsoleInterface.UI.TabInventory",
            "Mods.LegacyConsoleInterface.UI.TabCrafting",
            "Mods.LegacyConsoleInterface.UI.TabAchievements",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.AchievementToast.Label",
            "Mods.LegacyConsoleInterface.Configs.LegacyUiConfig.AchievementToast.Tooltip",
            "Mods.LegacyConsoleInterface.UI.Achievements.ToastTitle",
            "Mods.LegacyConsoleInterface.UI.Achievements.StatusUnlocked",
            "Mods.LegacyConsoleInterface.UI.Achievements.StatusLocked",
            "Mods.LegacyConsoleInterface.UI.Ingredients",
            "Mods.LegacyConsoleInterface.UI.Stations",
            "Mods.LegacyConsoleInterface.UI.ByHand",
            "Mods.LegacyConsoleInterface.UI.Conditions",
            "Mods.LegacyConsoleInterface.UI.NoRecipes",
            "Mods.LegacyConsoleInterface.UI.GuideSlotHint",
            "Mods.LegacyConsoleInterface.UI.HoldingItemHint",
            "Mods.LegacyConsoleInterface.UI.Hints.Move",
            "Mods.LegacyConsoleInterface.UI.Hints.Craft",
            "Mods.LegacyConsoleInterface.UI.Hints.SwitchTab",
            "Mods.LegacyConsoleInterface.UI.Hints.Back",
            "Mods.LegacyConsoleInterface.ResourceDisplaySets.LegacyConsoleResourceSet.DisplayName",
        };
        foreach (AchievementKind kind in Enum.GetValues<AchievementKind>())
            keys.Add("Mods.LegacyConsoleInterface.UI.Achievements.Kinds." + kind);
        foreach (CraftCategory category in ConsoleMenuLayout.Categories)
            keys.Add("Mods.LegacyConsoleInterface.UI.Categories." + category);
        foreach (string key in keys)
            Check($"localised: {key}", IsLocalised(key));

        Mod.Logger.Info($"{Prefix} DONE pass={passed} fail={failed}");
    }

    // Language.Exists is true for a key with an empty value, so a missing translation that tModLoader filled in
    // with "" would pass; compare the text instead.
    private static bool IsLocalised(string key)
    {
        if (string.IsNullOrEmpty(key))
            return false;
        string text = Language.GetTextValue(key);
        return !string.IsNullOrWhiteSpace(text) && text != key;
    }
}
