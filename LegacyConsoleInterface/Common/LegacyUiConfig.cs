using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace LegacyConsoleInterface.Common;

public class LegacyUiConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;

    [DefaultValue(true)]
    public bool Enabled { get; set; } = true;

    [Header("Hotbar")]
    [DefaultValue(true)]
    public bool LegacyHotbar { get; set; } = true;

    [DefaultValue(false)]
    public bool CenterHotbar { get; set; } = false;

    [Range(75, 125)]
    [Increment(5)]
    [Slider]
    [DefaultValue(100)]
    public int HotbarScalePercent { get; set; } = 100;

    [Range(50, 100)]
    [Increment(5)]
    [Slider]
    [DefaultValue(100)]
    public int HotbarOpacityPercent { get; set; } = 100;

    [DefaultValue(true)]
    public bool SelectedItemBanner { get; set; } = true;

    [DefaultValue(false)]
    public bool AlwaysShowSelectedItemName { get; set; } = false;

    [Range(1, 6)]
    [Increment(1)]
    [Slider]
    [DefaultValue(3)]
    public int BannerSeconds { get; set; } = 3;

    [DefaultValue(true)]
    public bool RadialHotbar { get; set; } = true;

    [Header("HealthMana")]
    [DefaultValue(true)]
    public bool LegacyHealthMana { get; set; } = true;

    [Range(75, 125)]
    [Increment(5)]
    [Slider]
    [DefaultValue(100)]
    public int HealthManaScalePercent { get; set; } = 100;

    [DefaultValue(false)]
    public bool ShowHealthNumbers { get; set; } = false;

    [Header("Menus")]
    [DefaultValue(true)]
    public bool LegacyInventoryPanel { get; set; } = true;

    [DefaultValue(true)]
    public bool ConsoleCraftingMenu { get; set; } = true;

    [DefaultValue(true)]
    public bool AchievementToast { get; set; } = true;

    [DefaultValue(true)]
    public bool CraftIntoInventory { get; set; } = true;

    [DefaultValue(false)]
    public bool RememberMenuTab { get; set; } = false;
}
