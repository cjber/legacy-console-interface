using LegacyConsoleInterface.Common;

int failures = 0;

void Check(string name, bool condition)
{
    if (condition)
    {
        Console.WriteLine($"PASS {name}");
        return;
    }
    failures++;
    Console.WriteLine($"FAIL {name}");
}

void CheckNear(string name, float actual, float expected)
{
    Check(name, MathF.Abs(actual - expected) < 0.001f);
}

// Hotbar scaling and layout.
CheckNear("scale defaults to one", LegacyHudLayout.EffectiveScale(1f), 1f);
CheckNear("scale clamps below minimum", LegacyHudLayout.EffectiveScale(0.1f), 0.75f);
CheckNear("scale clamps above maximum", LegacyHudLayout.EffectiveScale(9f), 1.25f);
CheckNear("NaN scale falls back to one", LegacyHudLayout.EffectiveScale(float.NaN), 1f);
CheckNear("infinite scale falls back to one", LegacyHudLayout.EffectiveScale(float.PositiveInfinity), 1f);

HudRect first = LegacyHudLayout.HotbarSlotRect(0, 1f);
Check("slot zero sits at the top-left origin", first == new HudRect(12f, 14f, 38f, 38f));
HudRect last = LegacyHudLayout.HotbarSlotRect(9, 1f);
CheckNear("slot nine x follows the slot pitch", last.X, 372f);
CheckNear("slot nine y stays on the row", last.Y, 14f);
HudRect bounds = LegacyHudLayout.HotbarBounds(10, 1f);
CheckNear("bounds hold ten slots and nine gaps", bounds.Width, 398f);
CheckNear("bounds height matches a slot", bounds.Height, 38f);

HudRect scaled = LegacyHudLayout.HotbarSlotRect(9, 1.25f);
CheckNear("scaled slot x uses scaled pitch", scaled.X, 462f);
CheckNear("scaled slot width scales", scaled.Width, 47.5f);
CheckNear("scaled bounds width scales", LegacyHudLayout.HotbarBounds(10, 1.25f).Width, 497.5f);

Check("hit test finds the first slot", LegacyHudLayout.HotbarSlotAt(20f, 20f, 10, 1f) == 0);
Check("hit test finds the second slot", LegacyHudLayout.HotbarSlotAt(55f, 20f, 10, 1f) == 1);
Check("hit test ignores the gap", LegacyHudLayout.HotbarSlotAt(50.5f, 20f, 10, 1f) == -1);
Check("hit test ignores space below the bar", LegacyHudLayout.HotbarSlotAt(20f, 60f, 10, 1f) == -1);
Check("hit test finds the last slot", LegacyHudLayout.HotbarSlotAt(390f, 30f, 10, 1f) == 9);

HudRect frame = LegacyHudLayout.HotbarSelectedFrameRect(0, 1f);
Check("selected frame is padded around the slot", frame == new HudRect(9f, 11f, 44f, 44f));

// Resource counts and layout.
Check("a fast swing reads very fast", ConsoleMenuLayout.SpeedKey(15) == "Speed.VeryFast");
Check("a long swing reads very slow", ConsoleMenuLayout.SpeedKey(40) == "Speed.VerySlow");
Check("a huge swing reads snail", ConsoleMenuLayout.SpeedKey(80) == "Speed.Snail");
Check("zero knockback reads none", ConsoleMenuLayout.KnockbackKey(0f) == "Knockback.None");
Check("average knockback band", ConsoleMenuLayout.KnockbackKey(5.5f) == "Knockback.Average");
Check("huge knockback reads insane", ConsoleMenuLayout.KnockbackKey(15f) == "Knockback.Insane");
Check("heart count clamps negative", LegacyHudLayout.HeartCount(-4) == 0);
Check("heart count clamps above twenty", LegacyHudLayout.HeartCount(99) == 20);
Check("star count clamps negative", LegacyHudLayout.StarCount(-1) == 0);
Check("star count clamps above twenty", LegacyHudLayout.StarCount(70) == 20);

Check("five hearts use one row", LegacyHudLayout.LifeRows(5) == 1);
Check("ten hearts use one row", LegacyHudLayout.LifeRows(10) == 1);
Check("eleven hearts use two rows", LegacyHudLayout.LifeRows(11) == 2);
Check("twenty hearts use two rows", LegacyHudLayout.LifeRows(20) == 2);
Check("zero hearts use no rows", LegacyHudLayout.LifeRows(0) == 0);
Check("five hearts use five columns", LegacyHudLayout.LifeColumns(5) == 5);
Check("twenty hearts cap at ten columns", LegacyHudLayout.LifeColumns(20) == 10);

HudRect fiveHearts = LegacyHudLayout.LifeBlockRect(5, 800f);
Check("five heart block right aligns", fiveHearts == new HudRect(688f, 12f, 100f, 20f));
HudRect twentyHearts = LegacyHudLayout.LifeBlockRect(20, 800f);
Check("twenty heart block is two rows", twentyHearts == new HudRect(588f, 12f, 200f, 40f));
HudRect narrowHearts = LegacyHudLayout.LifeBlockRect(20, 100f);
CheckNear("narrow screens keep the left margin", narrowHearts.X, 12f);
CheckNear("zero hearts have no height", LegacyHudLayout.LifeBlockRect(0, 800f).Height, 0f);

HudRect tenStars = LegacyHudLayout.ManaBlockRect(10, 20, 800f, false);
Check("mana starts below the hearts with a gap", tenStars == new HudRect(768f, 58f, 20f, 200f));
HudRect starsWithText = LegacyHudLayout.ManaBlockRect(10, 20, 800f, true);
CheckNear("health numbers push mana down", starsWithText.Y, 74f);
HudRect elevenStars = LegacyHudLayout.ManaBlockRect(11, 20, 800f, false);
Check("eleven stars wrap to a second column", elevenStars == new HudRect(748f, 58f, 40f, 200f));
CheckNear("zero stars have no height", LegacyHudLayout.ManaBlockRect(0, 20, 800f, false).Height, 0f);

HudRect firstHeart = LegacyHudLayout.HeartRect(0, 20, 800f);
Check("first heart fits the icon inside the pitch", firstHeart == new HudRect(589f, 13f, 18f, 18f));
HudRect secondRowHeart = LegacyHudLayout.HeartRect(10, 20, 800f);
Check("heart ten starts the second row", secondRowHeart == new HudRect(589f, 33f, 18f, 18f));
Check("heart rect outside the count is empty", LegacyHudLayout.HeartRect(20, 20, 800f) == default);
HudRect firstStar = LegacyHudLayout.ManaStarRect(0, 10, 20, 800f, false);
Check("first star sits at the top of the mana block", firstStar == new HudRect(769f, 59f, 18f, 18f));
HudRect wrappedStar = LegacyHudLayout.ManaStarRect(10, 11, 20, 800f, false);
Check("star ten starts the second column", wrappedStar == new HudRect(769f, 59f, 18f, 18f));
Check("star rect outside the count is empty", LegacyHudLayout.ManaStarRect(10, 10, 20, 800f, false) == default);

// Fill fractions.
CheckNear("empty life has no fill", LegacyHudLayout.SegmentFill(0, 100, 5, 0), 0f);
CheckNear("full life fills every segment", LegacyHudLayout.SegmentFill(100, 100, 5, 4), 1f);
CheckNear("half life half fills the third heart", LegacyHudLayout.SegmentFill(50, 100, 5, 2), 0.5f);
CheckNear("life over the segment fills once", LegacyHudLayout.SegmentFill(70, 100, 5, 1), 1f);
CheckNear("life over maximum clamps to one", LegacyHudLayout.SegmentFill(150, 100, 5, 4), 1f);
CheckNear("negative life clamps to zero", LegacyHudLayout.SegmentFill(-20, 100, 5, 0), 0f);
CheckNear("zero maximum has no fill", LegacyHudLayout.SegmentFill(50, 0, 5, 0), 0f);
CheckNear("zero segments have no fill", LegacyHudLayout.SegmentFill(50, 100, 0, 0), 0f);
CheckNear("out of range segment has no fill", LegacyHudLayout.SegmentFill(50, 100, 5, 9), 0f);

CheckNear("heart fill uses the heart count", LegacyHudLayout.HeartFill(8, 225, 500, 20), 1f);
CheckNear("heart at the fill edge is empty", LegacyHudLayout.HeartFill(9, 225, 500, 20), 0f);
CheckNear("heart fill stops after current life", LegacyHudLayout.HeartFill(10, 225, 500, 20), 0f);
CheckNear("mana fill uses the star count", LegacyHudLayout.ManaFill(4, 100, 200, 10), 1f);
CheckNear("mana partial star fills half", LegacyHudLayout.ManaFill(5, 110, 200, 10), 0.5f);

Check("life under 400 has only red hearts", !LegacyHudLayout.IsGoldHeart(19, 400, 20));
Check("life fruit turns the last hearts gold", LegacyHudLayout.IsGoldHeart(16, 500, 20));
Check("first heart stays red at 500 life", !LegacyHudLayout.IsGoldHeart(15, 500, 20));
Check("last heart is gold at 500 life", LegacyHudLayout.IsGoldHeart(19, 500, 20));
Check("life at 420 turns the last heart gold", LegacyHudLayout.IsGoldHeart(19, 420, 20) && !LegacyHudLayout.IsGoldHeart(18, 420, 20));
Check("life at 460 turns three hearts gold", LegacyHudLayout.IsGoldHeart(17, 460, 20) && !LegacyHudLayout.IsGoldHeart(16, 460, 20));
Check("life at 500 turns four hearts gold", LegacyHudLayout.IsGoldHeart(16, 500, 20) && !LegacyHudLayout.IsGoldHeart(15, 500, 20));
Check("invalid heart is never gold", !LegacyHudLayout.IsGoldHeart(-1, 500, 20));

// Hover hit test.
Check("mouse over hearts hovers life",
    LegacyHudLayout.ResourceHitTest(600f, 20f, 20, 10, 800f, false) == ResourceHover.Life);
Check("mouse over stars hovers mana",
    LegacyHudLayout.ResourceHitTest(775f, 80f, 20, 10, 800f, false) == ResourceHover.Mana);
Check("mouse away from bars hovers nothing",
    LegacyHudLayout.ResourceHitTest(20f, 20f, 20, 10, 800f, false) == ResourceHover.None);
Check("no mana means no mana hover",
    LegacyHudLayout.ResourceHitTest(775f, 80f, 20, 0, 800f, false) == ResourceHover.None);
Check("no hearts still allows mana hover",
    LegacyHudLayout.ResourceHitTest(775f, 20f, 0, 10, 800f, false) == ResourceHover.Mana);

// Banner fade.
CheckNear("banner begins fully opaque", LegacyHudLayout.BannerAlpha(150), 1f);
CheckNear("banner stays opaque during the hold", LegacyHudLayout.BannerAlpha(60), 1f);
CheckNear("banner fades in the last thirty ticks", LegacyHudLayout.BannerAlpha(15), 0.5f);
CheckNear("banner is hidden at zero", LegacyHudLayout.BannerAlpha(0), 0f);
CheckNear("negative timer is hidden", LegacyHudLayout.BannerAlpha(-5), 0f);
CheckNear("zero duration is hidden", LegacyHudLayout.BannerAlpha(10, 0), 0f);
CheckNear("short duration fades across its length", LegacyHudLayout.BannerAlpha(10, 20), 0.5f);

// Visibility gates.
Check("hotbar shows in a world", LegacyHudLayout.ShouldDrawHotbar(true, true, false, false, false));
Check("hotbar hides when mod disabled", !LegacyHudLayout.ShouldDrawHotbar(false, true, false, false, false));
Check("hotbar hides when option disabled", !LegacyHudLayout.ShouldDrawHotbar(true, false, false, false, false));
Check("hotbar hides while inventory is open", !LegacyHudLayout.ShouldDrawHotbar(true, true, true, false, false));
Check("hotbar hides as a ghost", !LegacyHudLayout.ShouldDrawHotbar(true, true, false, true, false));
Check("hotbar hides in menus", !LegacyHudLayout.ShouldDrawHotbar(true, true, false, false, true));

Check("banner hides when disabled", !LegacyHudLayout.ShouldShowBanner(false, true, 150, false));
Check("banner shows while the timer runs", LegacyHudLayout.ShouldShowBanner(true, false, 1, false));
Check("banner hides at zero without always", !LegacyHudLayout.ShouldShowBanner(true, false, 0, false));
Check("banner stays visible with always on", LegacyHudLayout.ShouldShowBanner(true, true, 0, false));
Check("banner hides in inventory", !LegacyHudLayout.ShouldShowBanner(true, true, 150, true));

Check("resources show when enabled", LegacyHudLayout.ShouldDrawResources(true, true));
Check("resources hide when disabled", !LegacyHudLayout.ShouldDrawResources(true, false));
Check("inventory panel shows in inventory", LegacyHudLayout.ShouldDrawInventoryPanel(true, true, true, false));
Check("inventory panel hides outside inventory", !LegacyHudLayout.ShouldDrawInventoryPanel(true, true, false, false));
Check("inventory panel hides in menus", !LegacyHudLayout.ShouldDrawInventoryPanel(true, true, true, true));
Check("inventory panel hides when disabled", !LegacyHudLayout.ShouldDrawInventoryPanel(true, false, true, false));

HudRect panel = LegacyHudLayout.PanelBounds(800f, 600f);
Check("panel fills the screen", panel == new HudRect(0f, 0f, 800f, 600f));
Check("zero screens have no panel", LegacyHudLayout.PanelBounds(0f, 0f) == default);
Check("panel and banner borders match the sprites", LegacyHudLayout.PanelBorder == 8 && LegacyHudLayout.BannerBorder == 4);

// Hotbar labels, placement and opacity.
Check("slot key labels run from one to zero", LegacyHudLayout.HotbarKeyLabel(0) == "1" && LegacyHudLayout.HotbarKeyLabel(8) == "9" && LegacyHudLayout.HotbarKeyLabel(9) == "0");
Check("slot key labels are empty outside the hotbar", LegacyHudLayout.HotbarKeyLabel(-1) == "" && LegacyHudLayout.HotbarKeyLabel(10) == "");
CheckNear("left aligned hotbar starts at the left margin", LegacyHudLayout.HotbarStartX(false, 1f, 800f), 12f);
CheckNear("centred hotbar sits in the middle", LegacyHudLayout.HotbarStartX(true, 1f, 800f), 201f);
CheckNear("centred hotbar scales with the slots", LegacyHudLayout.HotbarStartX(true, 1.25f, 800f), 151.25f);
CheckNear("centred hotbar keeps the left margin on narrow screens", LegacyHudLayout.HotbarStartX(true, 1f, 300f), 12f);
Check("centred hotbar hit test finds the first slot", LegacyHudLayout.HotbarSlotAt(210f, 20f, 10, 1f, 201f) == 0);
Check("centred hotbar hit test finds the last slot", LegacyHudLayout.HotbarSlotAt(580f, 20f, 10, 1f, 201f) == 9);
Check("centred hotbar hit test ignores the old left position", LegacyHudLayout.HotbarSlotAt(20f, 20f, 10, 1f, 201f) == -1);
Check("centred selected frame follows the slot", LegacyHudLayout.HotbarSelectedFrameRect(0, 1f, 201f, 14f) == new HudRect(198f, 11f, 44f, 44f));
CheckNear("hotbar opacity defaults to fully opaque", LegacyHudLayout.HotbarOpacity(100), 1f);
CheckNear("hotbar opacity clamps below the minimum", LegacyHudLayout.HotbarOpacity(10), 0.5f);
CheckNear("hotbar opacity clamps above the maximum", LegacyHudLayout.HotbarOpacity(200), 1f);
CheckNear("hotbar opacity accepts a middle value", LegacyHudLayout.HotbarOpacity(75), 0.75f);

// Resource display scaling.
HudRect scaledFiveHearts = LegacyHudLayout.LifeBlockRect(5, 800f, 1.25f);
Check("scaled heart block uses the scaled pitch", scaledFiveHearts == new HudRect(663f, 12f, 125f, 25f));
HudRect scaledTwentyHearts = LegacyHudLayout.LifeBlockRect(20, 800f, 1.25f);
Check("scaled twenty heart block uses two rows", scaledTwentyHearts == new HudRect(538f, 12f, 250f, 50f));
HudRect lowHearts = LegacyHudLayout.LifeBlockRect(20, 800f, 0.1f);
Check("resource scale clamps below the minimum", lowHearts == new HudRect(638f, 12f, 150f, 30f));
HudRect scaledStars = LegacyHudLayout.ManaBlockRect(10, 20, 800f, false, 1.25f);
Check("scaled mana block sits below the scaled hearts", scaledStars == new HudRect(763f, 68f, 25f, 250f));
HudRect scaledStarsWithText = LegacyHudLayout.ManaBlockRect(10, 20, 800f, true, 1.25f);
Check("scaled health numbers push mana down further", scaledStarsWithText == new HudRect(763f, 88f, 25f, 250f));
HudRect scaledHeart = LegacyHudLayout.HeartRect(0, 20, 800f, 1.25f);
Check("scaled heart fits the scaled pitch", scaledHeart == new HudRect(539.25f, 13.25f, 22.5f, 22.5f));
HudRect scaledHeartRow = LegacyHudLayout.HeartRect(10, 20, 800f, 1.25f);
Check("scaled second row heart starts below the first", scaledHeartRow == new HudRect(539.25f, 38.25f, 22.5f, 22.5f));
HudRect scaledStar = LegacyHudLayout.ManaStarRect(0, 10, 20, 800f, false, 1.25f);
Check("scaled star sits at the top of the scaled mana block", scaledStar == new HudRect(764.25f, 69.25f, 22.5f, 22.5f));
Check("scaled hit test finds the hearts",
    LegacyHudLayout.ResourceHitTest(700f, 40f, 20, 10, 800f, false, 1.25f) == ResourceHover.Life);
Check("scaled hit test finds the mana stars",
    LegacyHudLayout.ResourceHitTest(775f, 100f, 20, 10, 800f, false, 1.25f) == ResourceHover.Mana);
Check("scaled hit test finds the taller hearts at the old mana height",
    LegacyHudLayout.ResourceHitTest(775f, 58f, 20, 10, 800f, false, 1.25f) == ResourceHover.Life);

// Banner duration.
Check("banner duration converts seconds to ticks", LegacyHudLayout.BannerDurationTicks(3) == 180);
Check("banner duration accepts one second", LegacyHudLayout.BannerDurationTicks(1) == 60);
Check("banner duration accepts six seconds", LegacyHudLayout.BannerDurationTicks(6) == 360);
Check("banner duration clamps below one second", LegacyHudLayout.BannerDurationTicks(0) == 60);
Check("banner duration clamps above six seconds", LegacyHudLayout.BannerDurationTicks(99) == 360);
CheckNear("long banner holds before fading", LegacyHudLayout.BannerAlpha(60, 180), 1f);
CheckNear("long banner fades at the end", LegacyHudLayout.BannerAlpha(15, 180), 0.5f);

// Selected item banner and buffs.
HudRect buffBanner = new(156f, 60f, 100f, 28f);
int[] fourBuffs = { 1, 2, 3, 4 };
Check("banner clears the fourth buff and its timer",
    LegacyHudLayout.ClearBuffs(buffBanner, fourBuffs) == (buffBanner with { Y = 126f }));
Check("empty fourth buff slot leaves the banner in place",
    LegacyHudLayout.ClearBuffs(buffBanner, new[] { 1, 2, 3, 0 }) == buffBanner);
HudRect rightBanner = buffBanner with { X = 350f };
Check("banner beside buffs stays in place", LegacyHudLayout.ClearBuffs(rightBanner, fourBuffs) == rightBanner);
int[] fifteenBuffs = new int[15];
Array.Fill(fifteenBuffs, 1);
Check("banner clears the second row after moving past the first",
    LegacyHudLayout.ClearBuffs(buffBanner, fifteenBuffs) == (buffBanner with { Y = 176f }));

// Health style restore.
ResourceSetTracker tracker = new();
Check("tracker selects the legacy style", tracker.NextKey("New", true, "Legacy") == "Legacy");
Check("tracker remembers the style before legacy", tracker.PreviousKey == "New");
Check("tracker leaves an active legacy style alone", tracker.NextKey("Legacy", true, "Legacy") == "");
Check("tracker keeps the remembered style while active", tracker.PreviousKey == "New");
Check("tracker restores the style before legacy", tracker.NextKey("Legacy", false, "Legacy") == "New");
Check("tracker clears the remembered style after restore", tracker.PreviousKey == "");
Check("tracker ignores other styles when the option is off", tracker.NextKey("Classic", false, "Legacy") == "");
ResourceSetTracker moddedTracker = new();
Check("tracker remembers a modded style", moddedTracker.NextKey("Mods.Other.Fancy", true, "Legacy") == "Legacy" && moddedTracker.PreviousKey == "Mods.Other.Fancy");
Check("tracker restores a modded style", moddedTracker.NextKey("Legacy", false, "Legacy") == "Mods.Other.Fancy");
ResourceSetTracker cycleTracker = new();
cycleTracker.NextKey("New", true, "Legacy");
cycleTracker.NextKey("Legacy", true, "Legacy");
Check("tracker follows a style change while enabled", cycleTracker.NextKey("Classic", true, "Legacy") == "Legacy" && cycleTracker.PreviousKey == "Classic");
Check("tracker restores the latest style", cycleTracker.NextKey("Legacy", false, "Legacy") == "Classic");
ResourceSetTracker freshTracker = new();
Check("tracker falls back when legacy was active at load", freshTracker.NextKey("Legacy", false, "Legacy") == ResourceSetTracker.FallbackKey);
ResourceSetTracker emptyTracker = new();
Check("tracker ignores an empty legacy key", emptyTracker.NextKey("New", true, "") == "" && emptyTracker.PreviousKey == "");
ResourceSetTracker resetTracker = new();
resetTracker.NextKey("New", true, "Legacy");
resetTracker.Reset();
Check("tracker reset clears the remembered style", resetTracker.PreviousKey == "");

// Console menu tabs.
Check("next tab from inventory is crafting", ConsoleMenuLayout.CycleTab(MenuTab.Inventory, 1) == MenuTab.Crafting);
Check("next tab from crafting is achievements", ConsoleMenuLayout.CycleTab(MenuTab.Crafting, 1) == MenuTab.Achievements);
Check("next tab wraps to inventory", ConsoleMenuLayout.CycleTab(MenuTab.Achievements, 1) == MenuTab.Inventory);
Check("previous tab wraps to achievements", ConsoleMenuLayout.CycleTab(MenuTab.Inventory, -1) == MenuTab.Achievements);
HudRect wide = new(0f, 0f, 1600f, 900f);
CheckNear("tabs are centred on a wide screen", ConsoleMenuLayout.TabRect(0, wide).X, 565f);
CheckNear("tabs stay right of the vanilla inventory", ConsoleMenuLayout.TabRect(0, new HudRect(0f, 0f, 800f, 600f)).X, 500f);
Check("every tab fits a narrow screen", ConsoleMenuLayout.TabRect(ConsoleMenuLayout.TabCount - 1, new HudRect(0f, 0f, 800f, 600f)).Right <= 800f);
Check("second tab follows the first", ConsoleMenuLayout.TabRect(1, wide).X > ConsoleMenuLayout.TabRect(0, wide).Right);

// Crafting categories.
ItemTraits none = new(false, false, false, false, false, false);
Check("a pickaxe is a tool, not a weapon", ConsoleMenuLayout.Classify(none with { IsTool = true, DealsDamage = true }) == CraftCategory.Tools);
Check("a sword is a weapon", ConsoleMenuLayout.Classify(none with { DealsDamage = true }) == CraftCategory.Weapons);
Check("a helmet is armour", ConsoleMenuLayout.Classify(none with { IsArmor = true }) == CraftCategory.Armor);
Check("a wearable accessory is an accessory", ConsoleMenuLayout.Classify(none with { IsAccessory = true, IsArmor = true }) == CraftCategory.Accessories);
Check("a potion is a consumable", ConsoleMenuLayout.Classify(none with { IsPotion = true }) == CraftCategory.Consumables);
Check("a placeable bomb is a weapon", ConsoleMenuLayout.Classify(none with { DealsDamage = true, PlacesTileOrWall = true }) == CraftCategory.Weapons);
Check("a work bench is building", ConsoleMenuLayout.Classify(none with { PlacesTileOrWall = true }) == CraftCategory.Building);
Check("anything else is a material", ConsoleMenuLayout.Classify(none) == CraftCategory.Materials);
Check("All holds every category", ConsoleMenuLayout.InCategory(CraftCategory.All, CraftCategory.Armor));
Check("a filter holds only its category", !ConsoleMenuLayout.InCategory(CraftCategory.Tools, CraftCategory.Armor));

// Key labels.
static string ButtonText(string key) => $"<{key}>";
Check("mouse hints use translated labels", ConsoleMenuLayout.KeysLabel(new[] { "Mouse1", "Mouse2" }, ButtonText) == "<Click>/<RightClick>");
Check("Escape shows as Esc", ConsoleMenuLayout.KeyLabel("Escape", ButtonText) == "Esc");
Check("number keys drop the D", ConsoleMenuLayout.KeyLabel("D7", ButtonText) == "7");
Check("D-pad buttons share one label", ConsoleMenuLayout.KeysLabel(new[] { "DPadUp", "DPadDown", "LeftThumbstickUp" }, ButtonText) == "<DPad>/<LeftStick>");
Check("movement keys join in order", ConsoleMenuLayout.KeysLabel(new[] { "W", "A", "S", "D" }, ButtonText) == "W/A/S/D");
Check("key labels skip empty entries", ConsoleMenuLayout.KeysLabel(new[] { "", "Z", null!, "X" }, ButtonText) == "Z/X");
Check("triggers use short names", ConsoleMenuLayout.KeysLabel(new[] { "LeftTrigger", "RightTrigger" }, ButtonText) == "LT/RT");

// Recipe grid.
HudRect grid = new(100f, 200f, 210f, 126f);
int gridColumns = ConsoleMenuLayout.GridColumns(grid);
int gridRows = ConsoleMenuLayout.GridRows(grid);
Check("grid fits five columns of 42 px pitch", gridColumns == 5);
Check("grid fits three rows", gridRows == 3);
Check("cell hit test finds the first cell", ConsoleMenuLayout.CellAt(110f, 210f, grid, gridColumns, gridRows, 0, 20) == 0);
Check("cell hit test ignores the gap", ConsoleMenuLayout.CellAt(140f, 210f, grid, gridColumns, gridRows, 0, 20) == -1);
Check("cell hit test adds the scrolled rows", ConsoleMenuLayout.CellAt(110f, 210f, grid, gridColumns, gridRows, 2, 20) == 10);
Check("cell hit test ignores empty cells", ConsoleMenuLayout.CellAt(190f, 290f, grid, gridColumns, gridRows, 0, 12) == -1);
Check("cell rect follows the scroll", ConsoleMenuLayout.CellRect(10, 2, grid, gridColumns) == new HudRect(100f, 200f, 38f, 38f));
Check("scroll moves down to show focus", ConsoleMenuLayout.ScrollToShow(17, 5, 3, 0) == 1);
Check("scroll moves up to show focus", ConsoleMenuLayout.ScrollToShow(2, 5, 3, 2) == 0);
Check("scroll stays when focus is visible", ConsoleMenuLayout.ScrollToShow(7, 5, 3, 1) == 1);
HudRect craftArea = ConsoleMenuLayout.CraftingArea(wide);
HudRect detailArea = ConsoleMenuLayout.DetailArea(craftArea);
Check("detail pane sits on the right", MathF.Abs(detailArea.Right - craftArea.Right) < 0.001f && detailArea.Width == ConsoleMenuLayout.DetailWidth);
Check("grid stays left of the detail pane", ConsoleMenuLayout.GridArea(craftArea).Right <= detailArea.X);
// While the inventory is open the resources sit left of the loadout column, below the tab row and above the
// armour, vanity and dye slots that vanilla draws from y 174 at the right edge.
foreach (float uiWidth in new[] { 1066f, 800f })
{
    float resourceWidth = LegacyHudLayout.ResourceScreenWidth(uiWidth, true);
    HudRect openLife = LegacyHudLayout.LifeBlockRect(20, resourceWidth, 1.25f, true);
    HudRect openMana = LegacyHudLayout.ManaBlockRect(20, 20, resourceWidth, true, 1.25f, true);
    HudRect equipment = new(uiWidth - 186f, 174f, 186f, 448f);
    HudRect openPanel = new(0f, 0f, uiWidth, 600f);
    for (int tab = 0; tab < ConsoleMenuLayout.TabCount; tab++)
    {
        HudRect tabRect = ConsoleMenuLayout.TabRect(tab, openPanel);
        Check($"hearts stay clear of tab {tab} at width {uiWidth}", openLife.Y >= tabRect.Bottom);
    }

    Check($"stars sit under the hearts at width {uiWidth}", openMana.Y >= openLife.Bottom && openMana.Height == LegacyHudLayout.HeartPitch * 1.25f);
    Check($"stars stay above the armour slots at width {uiWidth}", openMana.Bottom <= equipment.Y);
    Check($"hearts stay above the armour slots at width {uiWidth}", openLife.Bottom <= equipment.Y);
}

Check("resources move left of the loadout column while the inventory is open",
    LegacyHudLayout.ResourceScreenWidth(800f, true) == 800f - LegacyHudLayout.InventoryResourceInset
    && LegacyHudLayout.ResourceScreenWidth(800f, false) == 800f);

// Crafting focus.
CraftingNavigator nav = new();
nav.Move(1, 0, 12, 5);
Check("right moves focus one cell", nav.Focus == 1);
nav.Move(0, 1, 12, 5);
Check("down moves focus one row", nav.Focus == 6);
nav.Move(0, 1, 12, 5);
Check("down onto a short last row clamps to the last recipe", nav.Focus == 11);
nav.Move(1, 0, 12, 5);
Check("right past the last recipe stays put", nav.Focus == 11);
nav.Move(0, -1, 12, 5);
nav.Move(0, -1, 12, 5);
nav.Move(0, -1, 12, 5);
Check("up from the top row reaches the categories", nav.OnCategories);
nav.Move(1, 0, 12, 5);
Check("right on the categories changes category", nav.Category == CraftCategory.Tools && nav.Focus == 0);
nav.Move(-1, 0, 12, 5);
nav.Move(-1, 0, 12, 5);
Check("left on the first category wraps to the last", nav.Category == CraftCategory.Materials);
nav.Move(0, 1, 12, 5);
Check("down from the categories returns to the grid", !nav.OnCategories && nav.Focus == 0);
nav.SetFocus(40, 12);
Check("set focus clamps to the list", nav.Focus == 11);
nav.Clamp(3);
Check("clamp keeps focus on a real recipe", nav.Focus == 2);
nav.Clamp(0);
Check("an empty list moves focus to the categories", nav.OnCategories);

// Held crafting repeat.
Check("holding crafts at once", ConsoleMenuLayout.ShouldCraftWhileHeld(0));
Check("holding waits before repeating", !ConsoleMenuLayout.ShouldCraftWhileHeld(1) && !ConsoleMenuLayout.ShouldCraftWhileHeld(23));
Check("holding repeats after the delay", ConsoleMenuLayout.ShouldCraftWhileHeld(24) && ConsoleMenuLayout.ShouldCraftWhileHeld(30));
Check("holding repeats only on the interval", !ConsoleMenuLayout.ShouldCraftWhileHeld(27));

// Radial hotbar.
(float topX, float topY) = ConsoleMenuLayout.RadialSlotCenter(0, 10, 400f, 300f);
CheckNear("radial slot zero is at the top x", topX, 400f);
CheckNear("radial slot zero is at the top y", topY, 300f - ConsoleMenuLayout.RadialRadius);
(float rightX, _) = ConsoleMenuLayout.RadialSlotCenter(5, 10, 400f, 300f);
CheckNear("radial slot five is at the bottom", rightX, 400f);
Check("pointing up selects slot zero", ConsoleMenuLayout.RadialSlotAt(0f, -60f, 10) == 0);
Check("pointing right selects a right-hand slot", ConsoleMenuLayout.RadialSlotAt(60f, 0f, 10) is 2 or 3);
Check("pointing down selects slot five", ConsoleMenuLayout.RadialSlotAt(0f, 60f, 10) == 5);
Check("pointing up and left selects slot nine", ConsoleMenuLayout.RadialSlotAt(-20f, -60f, 10) == 9);
Check("the dead zone selects nothing", ConsoleMenuLayout.RadialSlotAt(5f, 5f, 10) == -1);
Check("NaN selects nothing", ConsoleMenuLayout.RadialSlotAt(float.NaN, 0f, 10) == -1);

// Achievements.
Check("points per category", AchievementRules.PointsFor(AchievementKind.Slayer) == 10
    && AchievementRules.PointsFor(AchievementKind.Collector) == 15
    && AchievementRules.PointsFor(AchievementKind.Explorer) == 15
    && AchievementRules.PointsFor(AchievementKind.Challenger) == 20
    && AchievementRules.PointsFor(AchievementKind.None) == 10);
var entries = new[]
{
    new AchievementEntry("A", AchievementKind.Slayer, false, 0),
    new AchievementEntry("B", AchievementKind.Challenger, true, 1),
    new AchievementEntry("C", AchievementKind.Explorer, true, 2),
    new AchievementEntry("D", AchievementKind.Collector, false, 3),
};
var sorted = AchievementRules.Sorted(entries);
Check("unlocked achievements sort first in vanilla order", string.Join("", sorted.Select(e => e.Name)) == "BCAD");
var (earnedPoints, totalPoints) = AchievementRules.Score(entries);
Check("score adds earned and total points", earnedPoints == 35 && totalPoints == 60);
CheckNear("progress is earned over total", AchievementRules.Progress(35, 60), 35f / 60f);
CheckNear("progress with no achievements is zero", AchievementRules.Progress(0, 0), 0f);
CheckNear("toast starts hidden", AchievementRules.ToastRise(0), 0f);
CheckNear("toast is fully shown while held", AchievementRules.ToastRise(100), 1f);
CheckNear("toast slides out at the end", AchievementRules.ToastRise(AchievementRules.ToastTicks - 12), 0.5f);
CheckNear("toast is gone after its time", AchievementRules.ToastRise(AchievementRules.ToastTicks), 0f);
HudRect toastShown = AchievementRules.ToastRect(1600f, 900f, 1f);
Check("toast sits centred above the bottom edge", toastShown.X == 620f && toastShown.Bottom == 876f);
HudRect achievementList = AchievementRules.ListArea(ConsoleMenuLayout.CraftingArea(new HudRect(0f, 0f, 1600f, 900f)));
int achievementRows = AchievementRules.VisibleRows(achievementList);
Check("the list shows several rows", achievementRows >= 5);
HudRect secondRow = AchievementRules.RowRect(1, 0, achievementList);
Check("a point in a row selects it", AchievementRules.RowAt(secondRow.X + 10f, secondRow.Y + 10f, achievementList, achievementRows, 0, 20) == 1);
Check("a point in the gap selects nothing", AchievementRules.RowAt(secondRow.X + 10f, secondRow.Y - 2f, achievementList, achievementRows, 0, 20) == -1);
Check("a row past the end selects nothing", AchievementRules.RowAt(secondRow.X + 10f, secondRow.Y + 10f, achievementList, achievementRows, 0, 1) == -1);
ListFocus listFocus = new();
listFocus.Move(-1, 5);
Check("list focus stops at the top", listFocus.Focus == 0);
listFocus.Move(1, 5);
listFocus.Move(1, 5);
Check("list focus moves down", listFocus.Focus == 2);
listFocus.Set(40, 5);
Check("list focus stops at the end", listFocus.Focus == 4);
listFocus.Clamp(2);
Check("list focus clamps when the list shrinks", listFocus.Focus == 1);

Check("inventory frame clears vanilla title", ConsoleMenuLayout.HeaderInset(false) > 150 && ConsoleMenuLayout.HeaderInset(true) == 0);
Check("inventory trim clears equipment", ConsoleMenuLayout.FooterRightInset(false) > 220 && ConsoleMenuLayout.FooterRightInset(true) == LegacyHudLayout.PanelBorder);
Check("inventory trim clears recipes", ConsoleMenuLayout.FooterInset(false) == ConsoleMenuLayout.TitleLeft);
Check("console tabs use full trim", ConsoleMenuLayout.FooterInset(true) == LegacyHudLayout.PanelBorder);
Check("wrap keeps words together", ConsoleMenuLayout.Wrap("No recipes yet", 8, s => s.Length).SequenceEqual(new[] { "No", "recipes", "yet" }));
Check("wrap splits unspaced text", ConsoleMenuLayout.Wrap("没有可用配方", 3, s => s.Length).SequenceEqual(new[] { "没有可", "用配方" }));
Check("wrap keeps combining marks attached", ConsoleMenuLayout.Wrap("e\u0301x", 1, s => s.Length).SequenceEqual(new[] { "e\u0301", "x" }));

Console.WriteLine(failures == 0 ? "All checks passed." : $"{failures} check(s) failed.");
return failures == 0 ? 0 : 1;
