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
Check("panel leaves an eight pixel margin", panel == new HudRect(8f, 8f, 784f, 584f));
Check("tiny screens have no panel", LegacyHudLayout.PanelBounds(10f, 10f) == default);
Check("zero margin uses the full screen", LegacyHudLayout.PanelBounds(800f, 600f, 0f) == new HudRect(0f, 0f, 800f, 600f));

Console.WriteLine(failures == 0 ? "All checks passed." : $"{failures} check(s) failed.");
return failures == 0 ? 0 : 1;
