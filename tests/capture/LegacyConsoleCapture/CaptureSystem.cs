using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.Achievements;
using System.Reflection;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI;
using Terraria.GameContent.UI.Elements;
using Terraria.GameContent.UI.States;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.UI;

namespace LegacyConsoleCapture;

/// <summary>
/// Test-only client screenshot helper for scripts/capture.sh. Stages a fixed world, drives the
/// real game UI and mod hooks, and saves the real game backbuffer as PNGs. It only runs when
/// LEGACY_CONSOLE_CAPTURE=1 is set and is never part of the release mod.
/// </summary>
public class CaptureSystem : ModSystem
{
    private const string Prefix = "LEGACY_CONSOLE_CAPTURE";
    private const string CapturePlayerName = "Capture";
    private const int HudShot = 0;
    private const int InventoryShot = 1;
    private const int CraftingShot = 2;
    private const int RadialShot = 3;
    private const int AchievementsShot = 4;
    private const int ToastShot = 5;
    private const string NextTabTrigger = "LegacyConsoleInterface/NextMenuTab";
    private const string RadialTrigger = "LegacyConsoleInterface/RadialHotbar";

    private static readonly (string File, int Kind)[] plan =
    {
        ("hud.png", HudShot),
        ("inventory.png", InventoryShot),
        ("crafting.png", CraftingShot),
        ("achievements.png", AchievementsShot),
        ("radial.png", RadialShot),
        ("toast.png", ToastShot),
    };

    private int Kind => plan[shotIndex].Kind;

    private bool active;
    private string captureDir = "";
    private bool done;
    private int savedCount;
    private int shotIndex = -1;
    private int phase;
    private int timer;
    private bool waitingForSave;
    private string pendingFile = "";
    private int baseX;
    private int groundY;
    private Vector2 cameraFocus;
    private bool stationsPlaced;

    // The ground sits this far down the frame, so the lit surface fills the bottom of every shot instead of
    // the black underground. The camera zoom matches Main.GameZoomTarget in ApplyAmbientState.
    private const float GroundLine = 0.86f;
    private const float WorldZoom = 1.5f;
    private const float InterfaceScale = 1.5f;

    public override void Load()
    {
        active = Environment.GetEnvironmentVariable("LEGACY_CONSOLE_CAPTURE") == "1" && !Main.dedServ;
        if (!active)
            return;

        captureDir = Environment.GetEnvironmentVariable("LEGACY_CONSOLE_CAPTURE_DIR") ?? "";
        if (string.IsNullOrEmpty(captureDir))
            captureDir = Path.Combine(Directory.GetCurrentDirectory(), "docs", "screenshots");

        Directory.CreateDirectory(captureDir);
        Main.OnPostDraw += OnPostDraw;
        Mod.Logger.Info($"{Prefix} START dir={captureDir}");
    }

    public override void Unload()
    {
        if (active)
            Main.OnPostDraw -= OnPostDraw;
    }

    public override void PostSetupContent()
    {
        if (active)
            EnsureCapturePlayer();
    }

    public override void OnWorldLoad()
    {
        if (!active || Main.dedServ)
            return;

        done = false;
        savedCount = 0;
        shotIndex = -1;
        phase = 0;
        timer = 0;
        waitingForSave = false;
    }

    public override void ModifyScreenPosition()
    {
        if (!active || done || Main.dedServ || Main.gameMenu)
            return;

        Main.screenPosition = cameraFocus - new Vector2(Main.screenWidth / 2f, Main.screenHeight / 2f);
    }

    public override void PostUpdateEverything()
    {
        if (!active || Main.dedServ || done || Main.gameMenu)
            return;

        Player player = Main.LocalPlayer;
        if (player == null || !player.active)
            return;

        if (shotIndex < 0)
        {
            if (savedCount >= plan.Length)
            {
                done = true;
                Mod.Logger.Info($"{Prefix} DONE");
                Main.instance.Exit();
                return;
            }

            StartShot(savedCount);
            return;
        }

        SetUiScale(InterfaceScale);
        ApplyAmbientState();
        ClearClutter();
        KeepPlayerStill();
        timer++;
        if (Kind == HudShot)
            UpdateHudShot();
        else if (Kind == ToastShot)
            UpdateToastShot();
        else if (Kind == RadialShot)
            UpdateRadialShot();
        else if (Kind == AchievementsShot)
            UpdateAchievementsShot();
        else
            UpdateInventoryShot();
    }

    // Presses the mod's own keybinds through the input triggers, so the real menu code runs.
    public override void PostUpdateInput()
    {
        if (!active || done || Main.dedServ || Main.gameMenu || shotIndex < 0)
            return;

        if (Kind == AchievementsShot)
        {
            if (phase == 0 && (timer == 10 || timer == 14))
                PlayerInput.Triggers.JustPressed.KeyStatus[NextTabTrigger] = true;
        }
        else if (Kind == CraftingShot)
        {
            if (phase == 0 && timer == 5)
                Recipe.FindRecipes();
            if (phase == 0 && timer == 10)
                PlayerInput.Triggers.JustPressed.KeyStatus[NextTabTrigger] = true;
            if (phase == 0 && timer >= 20 && timer <= 80)
                FocusRecipe(ItemID.IronBroadsword);
        }
        else
        {
            if (Kind == RadialShot && timer >= 10)
                PlayerInput.Triggers.Current.KeyStatus[RadialTrigger] = true;
            // Park the pointer in the corner so no cursor or hover tooltip covers the scene.
            PlayerInput.MouseX = Main.screenWidth - 2;
            PlayerInput.MouseY = Main.screenHeight - 2;
            Main.mouseX = PlayerInput.MouseX;
            Main.mouseY = PlayerInput.MouseY;
        }
    }

    private void EnsureCapturePlayer()
    {
        string players = Main.PlayerPath;
        if (string.IsNullOrEmpty(players))
            players = Path.Combine(Main.SavePath, "Players");

        string path = Path.Combine(players, CapturePlayerName + ".plr");
        if (File.Exists(path))
            return;

        Directory.CreateDirectory(players);
        Player player = new();
        player.name = CapturePlayerName;
        player.difficulty = 0;
        player.statLifeMax = 100;
        player.statLife = 100;
        player.statManaMax = 20;
        player.statMana = 20;
        PlayerFileData.CreateAndSave(player);
        Mod.Logger.Info($"{Prefix} created capture player");
    }

    private void StartShot(int index)
    {
        shotIndex = index;
        phase = 0;
        timer = 0;
        waitingForSave = false;
        // On a fresh profile the game picks its own interface scale and ignores the one in config.json.
        SetUiScale(InterfaceScale);
        Main.HoverItem = new Item();
        Main.hoverItemName = "";
        Main.mouseText = false;
        Main.chatMonitor.Clear();
        Main.playerInventory = false;
        Main.MouseShowBuildingGrid = false;
        Main.SmartCursorWanted_Mouse = false;
        Main.mouseX = Main.screenWidth - 5;
        Main.mouseY = Main.screenHeight - 5;

        Player player = Main.LocalPlayer;
        ClearPlayer(player);
        SetPlayerGear(player);
        if (baseX == 0)
            StageWorld(player);
        if (plan[index].Kind == CraftingShot && !stationsPlaced)
            PlaceStations();

        ApplyAmbientState();
        MovePlayerForShot(player);
        Lighting.Clear();
        Mod.Logger.Info($"{Prefix} STAGED {plan[index].File}");
    }

    /// <summary>Moves the crafting menu's focus to the recipe for an item, so the detail panel shows something with real stats.</summary>
    // The mod rebuilds its recipe list each frame it is open, so keep picking the first craftable candidate.
    private void FocusRecipe(int itemType)
    {
        Type menu = ModLoader.GetMod("LegacyConsoleInterface").Code.GetType("LegacyConsoleInterface.Common.ConsoleMenuSystem");
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Static;
        object navigator = menu.GetField("Navigator", flags).GetValue(null);
        var recipes = (List<int>)menu.GetField("Recipes", flags).GetValue(null);
        int index = recipes.FindIndex(recipe => Main.recipe[recipe].createItem.type == itemType);
        if (index < 0)
        {
            if (timer == 80)
                Mod.Logger.Warn($"{Prefix} recipe not among {recipes.Count} listed");
            return;
        }
        navigator.GetType().GetMethod("SetFocus").Invoke(navigator, new object[] { index, recipes.Count });
    }

    // Keeps the pointer and the vanilla Settings button out of every capture.
    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        layers.RemoveAll(layer => layer.Name == "Vanilla: Cursor" || layer.Name == "Vanilla: Settings Button" || layer.Name.StartsWith("Vanilla: Map"));
        Main.mapStyle = 0;
    }

    /// <summary>Sets the interface scale past the cap that Main.UIScale derives from the window size.</summary>
    private static void SetUiScale(float scale)
    {
        Main.UIScale = scale;
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Static;
        typeof(Main).GetField("_uiScaleUsed", flags).SetValue(null, scale);
        typeof(Main).GetField("_uiScaleMatrix", flags).SetValue(null, Matrix.CreateScale(scale, scale, 1f));
    }

    private void SetPlayerGear(Player player)
    {
        player.statLifeMax = 500;
        player.statLifeMax2 = 500;
        player.statLife = 480;
        player.statManaMax = 200;
        player.statManaMax2 = 200;
        player.statMana = 130;

        player.armor[0].SetDefaults(ItemID.HallowedHelmet);
        player.armor[1].SetDefaults(ItemID.HallowedPlateMail);
        player.armor[2].SetDefaults(ItemID.HallowedGreaves);

        player.inventory[0].SetDefaults(ItemID.TerraBlade);
        player.inventory[1].SetDefaults(ItemID.Picksaw);
        player.inventory[2].SetDefaults(ItemID.MoltenHamaxe);
        player.inventory[3].SetDefaults(ItemID.Torch);
        player.inventory[3].stack = 99;
        player.inventory[4].SetDefaults(ItemID.GreaterHealingPotion);
        player.inventory[4].stack = 15;
        player.inventory[5].SetDefaults(ItemID.MagicMirror);
        player.inventory[6].SetDefaults(ItemID.Wood);
        player.inventory[6].stack = 999;
        player.inventory[7].SetDefaults(ItemID.StoneBlock);
        player.inventory[7].stack = 999;
        player.inventory[8].SetDefaults(ItemID.Campfire);
        player.inventory[8].stack = 2;
        player.inventory[9].SetDefaults(ItemID.GoldCoin);
        player.inventory[9].stack = 37;

        player.inventory[10].SetDefaults(ItemID.IronBroadsword);
        player.inventory[11].SetDefaults(ItemID.CopperPickaxe);
        player.inventory[12].SetDefaults(ItemID.CopperAxe);
        player.inventory[13].SetDefaults(ItemID.DirtBlock);
        player.inventory[13].stack = 999;
        player.inventory[14].SetDefaults(ItemID.Gel);
        player.inventory[14].stack = 42;
        player.inventory[15].SetDefaults(ItemID.Rope);
        player.inventory[15].stack = 120;
        player.inventory[16].SetDefaults(ItemID.Bomb);
        player.inventory[16].stack = 8;
        player.inventory[17].SetDefaults(ItemID.RecallPotion);
        player.inventory[17].stack = 3;
        player.inventory[18].SetDefaults(ItemID.SpelunkerPotion);
        player.inventory[18].stack = 2;
        player.inventory[19].SetDefaults(ItemID.FeatherfallPotion);
        player.inventory[19].stack = 4;
        player.inventory[20].SetDefaults(ItemID.WoodPlatform);
        player.inventory[20].stack = 200;
        player.inventory[21].SetDefaults(ItemID.Glass);
        player.inventory[21].stack = 30;
        player.inventory[22].SetDefaults(ItemID.Sapphire);
        player.inventory[23].SetDefaults(ItemID.Ruby);
        player.inventory[24].SetDefaults(ItemID.Amethyst);
        player.inventory[25].SetDefaults(ItemID.Topaz);
        player.inventory[26].SetDefaults(ItemID.Emerald);
        player.inventory[27].SetDefaults(ItemID.Diamond);
        player.inventory[28].SetDefaults(ItemID.IronBar);
        player.inventory[28].stack = 24;
        player.inventory[29].SetDefaults(ItemID.CopperBar);
        player.inventory[29].stack = 12;

        int[] pantry =
        {
            ItemID.Mushroom, ItemID.Acorn, ItemID.Daybloom, ItemID.Moonglow, ItemID.Blinkroot, ItemID.Waterleaf,
            ItemID.Fireblossom, ItemID.Bottle, ItemID.Cobweb, ItemID.Lens, ItemID.Silk, ItemID.Wire,
            ItemID.Switch, ItemID.Sign, ItemID.Furnace, ItemID.WorkBench, ItemID.IronAnvil, ItemID.Chest,
            ItemID.Lever, ItemID.Candle,
        };
        int[] pantryStacks = { 20, 14, 6, 5, 4, 7, 3, 10, 60, 4, 20, 99, 5, 3, 1, 1, 1, 2, 4, 2 };
        for (int i = 0; i < pantry.Length; i++)
        {
            player.inventory[30 + i].SetDefaults(pantry[i]);
            player.inventory[30 + i].stack = Math.Min(pantryStacks[i], player.inventory[30 + i].maxStack);
        }

        player.armor[3].SetDefaults(ItemID.HermesBoots);
        player.armor[4].SetDefaults(ItemID.CloudinaBottle);
        player.armor[5].SetDefaults(ItemID.BandofRegeneration);
        player.armor[6].SetDefaults(ItemID.ShinyRedBalloon);
        player.armor[7].SetDefaults(ItemID.CobaltShield);
        player.armor[10].SetDefaults(ItemID.FamiliarWig);
        player.armor[11].SetDefaults(ItemID.FamiliarShirt);
        player.armor[12].SetDefaults(ItemID.FamiliarPants);
        player.dye[0].SetDefaults(ItemID.RedDye);
        player.dye[1].SetDefaults(ItemID.BlueDye);
        player.miscEquips[0].SetDefaults(ItemID.ZephyrFish);
        player.miscEquips[1].SetDefaults(ItemID.ShadowOrb);
        player.miscEquips[4].SetDefaults(ItemID.GrapplingHook);

        player.inventory[50].SetDefaults(ItemID.GoldCoin);
        player.inventory[50].stack = 63;
        player.inventory[51].SetDefaults(ItemID.SilverCoin);
        player.inventory[51].stack = 99;
        player.inventory[52].SetDefaults(ItemID.CopperCoin);
        player.inventory[52].stack = 45;
        player.inventory[54].SetDefaults(ItemID.FlamingArrow);
        player.inventory[54].stack = 200;
        player.inventory[55].SetDefaults(ItemID.MusketBall);
        player.inventory[55].stack = 150;
    }

    private void MovePlayerForShot(Player player)
    {
        int tileX = Kind == CraftingShot ? baseX + 18 : baseX + 1;
        player.position = new Vector2(tileX * 16f + 8f - player.width / 2f, groundY * 16f - player.height);
        player.velocity = Vector2.Zero;
        player.fallStart = (int)(player.position.Y / 16f);
        player.fallStart2 = player.fallStart;
        player.direction = 1;
        player.itemAnimation = 0;
        player.itemTime = 0;
        player.selectedItem = Kind == HudShot || Kind == ToastShot ? 1 : 0;
        cameraFocus = new Vector2((baseX + 1.5f) * 16f, groundY * 16f - (GroundLine - 0.5f) * Main.screenHeight / WorldZoom);
    }

    private void UpdateHudShot()
    {
        Player player = Main.LocalPlayer;
        if (phase == 0)
        {
            player.selectedItem = 1;
            if (timer >= 12)
            {
                player.selectedItem = 0;
                phase = 1;
                timer = 0;
            }
            return;
        }

        if (phase == 1 && timer >= 45)
        {
            phase = 2;
            RequestSave(plan[shotIndex].File);
        }
    }

    // Unlocks one achievement mid-shot so the mod's own toast draws, as it does in play.
    private void UpdateToastShot()
    {
        if (phase == 0)
        {
            if (timer == 5)
            {
                SetToast(true);
                Complete(Pick(AchievementCategory.Slayer, 4, 1));
            }
            if (timer >= 5)
                Main.chatMonitor.Clear();
            if (timer >= 75)
            {
                phase = 1;
                RequestSave(plan[shotIndex].File);
            }
        }
    }

    // The test-only helper unlocks achievements through the conditions the game itself checks.
    private static void Complete(IEnumerable<Achievement> achievements)
    {
        FieldInfo conditions = typeof(Achievement).GetField("_conditions", BindingFlags.NonPublic | BindingFlags.Instance);
        foreach (Achievement achievement in achievements)
        {
            foreach (AchievementCondition condition in ((Dictionary<string, AchievementCondition>)conditions.GetValue(achievement)).Values)
                condition.Complete();
        }
    }

    private static IEnumerable<Achievement> Pick(AchievementCategory category, int skip, int take) =>
        Main.Achievements.CreateAchievementsList().Where(a => a.Category == category).Skip(skip).Take(take);

    private void UpdateAchievementsShot()
    {
        Main.playerInventory = true;
        Main.npcChatText = "";
        if (phase == 0 && timer == 2)
        {
            List<Achievement> all = Main.Achievements.CreateAchievementsList();
            if (all.Count == 0 || all.Any(a => string.IsNullOrWhiteSpace(a.FriendlyName.Value) || string.IsNullOrWhiteSpace(a.Description.Value)))
            {
                Fail("the achievement list is empty or has an unnamed achievement");
                return;
            }
            SetToast(false);
            Complete(Pick(AchievementCategory.Explorer, 0, 3));
            Complete(Pick(AchievementCategory.Collector, 0, 2));
            Complete(Pick(AchievementCategory.Slayer, 0, 3));
            Complete(Pick(AchievementCategory.Challenger, 0, 1));
        }
        if (timer >= 2)
            Main.chatMonitor.Clear();
        if (phase == 0 && timer >= 60)
        {
            phase = 1;
            RequestSave(plan[shotIndex].File);
        }
    }

    // Turns the mod's own unlock toast on or off, so the list shot is not covered by the unlocks it stages.
    private static void SetToast(bool on)
    {
        Type type = ModLoader.GetMod("LegacyConsoleInterface").Code.GetType("LegacyConsoleInterface.Common.LegacyUiConfig");
        object config = typeof(ModContent).GetMethod("GetInstance").MakeGenericMethod(type).Invoke(null, null);
        type.GetProperty("AchievementToast").SetValue(config, on);
    }

    private void UpdateRadialShot()
    {
        Main.playerInventory = false;
        if (phase == 0 && timer >= 50)
        {
            phase = 1;
            RequestSave(plan[shotIndex].File);
        }
    }

    private void UpdateInventoryShot()
    {
        Main.playerInventory = true;
        Main.npcChatText = "";
        if (phase == 0 && timer >= 45)
        {
            phase = 1;
            RequestSave(plan[shotIndex].File);
        }
    }

    private void KeepPlayerStill()
    {
        Player player = Main.LocalPlayer;
        player.velocity = Vector2.Zero;
        player.itemAnimation = 0;
        player.itemTime = 0;
    }

    private void ApplyAmbientState()
    {
        // The scene shots catch the sun low and the camp lit; the menu shots keep the midday sky behind the panel.
        Main.dayTime = true;
        Main.time = Kind == HudShot || Kind == ToastShot ? 49500.0 : 27000.0;
        Main.dayRate = 0.0;
        Main.bloodMoon = false;
        Main.eclipse = false;
        Main.pumpkinMoon = false;
        Main.snowMoon = false;
        Main.slimeRain = false;
        Main.invasionType = 0;
        Main.raining = false;
        Main.maxRaining = 0f;
        Main.cloudAlpha = 0f;
        Main.GraveyardVisualIntensity = 0f;
        Main.GameZoomTarget = WorldZoom;
        Main.SmartCursorWanted_Mouse = false;
        Player player = Main.LocalPlayer;
        player.statLifeMax = 500;
        player.statLifeMax2 = 500;
        player.statLife = 480;
        player.statManaMax = 200;
        player.statManaMax2 = 200;
        player.statMana = 130;
    }

    private static void ClearClutter()
    {
        InGameNotificationsTracker.Clear();
        for (int i = 0; i < Main.npc.Length; i++)
        {
            if (Main.npc[i].active && Main.npc[i].type != NPCID.TargetDummy)
                Main.npc[i].active = false;
        }

        for (int i = 0; i < Main.item.Length; i++)
        {
            if (Main.item[i].active)
                Main.item[i].active = false;
        }

        for (int i = 0; i < Main.projectile.Length; i++)
        {
            if (Main.projectile[i].active)
                Main.projectile[i].active = false;
        }

        for (int i = 0; i < Main.popupText.Length; i++)
            Main.popupText[i].active = false;
    }

    private void RequestSave(string file)
    {
        waitingForSave = true;
        pendingFile = file;
    }

    private void OnPostDraw(GameTime gameTime)
    {
        if (!active || done || Main.dedServ)
            return;

        if (!waitingForSave)
            return;

        waitingForSave = false;
        string path = Path.Combine(captureDir, pendingFile);
        try
        {
            SaveScreenshot(path, Kind is InventoryShot or CraftingShot or AchievementsShot);
        }
        catch (Exception exception)
        {
            Fail($"could not save {pendingFile}: {exception}");
            return;
        }

        Mod.Logger.Info($"{Prefix} SAVED {pendingFile}");
        savedCount++;
        shotIndex = -1;
        phase = 0;
        timer = 0;
        if (savedCount >= plan.Length)
        {
            done = true;
            Mod.Logger.Info($"{Prefix} DONE");
            Main.instance.Exit();
        }
    }

    private static void SaveScreenshot(string path, bool wantsPanel)
    {
        GraphicsDevice graphics = Main.instance.GraphicsDevice;
        int width = graphics.PresentationParameters.BackBufferWidth;
        int height = graphics.PresentationParameters.BackBufferHeight;
        Color[] data = new Color[width * height];
        graphics.GetBackBufferData(data);
        using Texture2D texture = new(graphics, width, height);
        texture.SetData(data);
        using FileStream stream = File.Create(path);
        texture.SaveAsPng(stream, width, height);
        if (wantsPanel)
            CheckInventoryPanel(data, width, height);
    }

    // Samples the back buffer down the left margin, which only the mod's panel draws on: its frame at the
    // edge, matched against the frame sprite, and its navy fill just inside.
    private static void CheckInventoryPanel(Color[] data, int width, int height)
    {
        Texture2D sprite = ModContent.Request<Texture2D>("LegacyConsoleInterface/Common/LegacyPanel", AssetRequestMode.ImmediateLoad).Value;
        Color[] source = new Color[sprite.Width * sprite.Height];
        sprite.GetData(source);
        Color frame = source[sprite.Width * (sprite.Height / 2) + 2];
        Color fill = new(20, 35, 63);
        for (int row = 3; row <= 7; row++)
        {
            int y = height * row / 10;
            Color edge = data[y * width + (int)(2 * InterfaceScale)];
            Color inside = data[y * width + (int)(12 * InterfaceScale)];
            if (!Near(edge, frame) || !Near(inside, fill))
                throw new InvalidOperationException($"the inventory panel is not drawn: at y {y} the edge is {edge} (frame {frame}) and inside it is {inside} (fill {fill})");
        }
    }

    private static bool Near(Color a, Color b) =>
        Math.Abs(a.R - b.R) <= 20 && Math.Abs(a.G - b.G) <= 20 && Math.Abs(a.B - b.B) <= 20;

    private void Fail(string message)
    {
        Mod.Logger.Error($"{Prefix} FAIL {message}");
        done = true;
        Main.instance.Exit();
    }

    private static void ClearPlayer(Player player)
    {
        for (int i = 0; i < player.inventory.Length; i++)
            player.inventory[i].SetDefaults(ItemID.None);

        for (int i = 0; i < player.armor.Length; i++)
            player.armor[i].SetDefaults(ItemID.None);

        for (int i = 0; i < player.dye.Length; i++)
            player.dye[i].SetDefaults(ItemID.None);

        for (int i = 0; i < player.miscEquips.Length; i++)
        {
            player.miscEquips[i].SetDefaults(ItemID.None);
            player.miscDyes[i].SetDefaults(ItemID.None);
        }

        player.selectedItem = 0;
        player.itemAnimation = 0;
        player.itemTime = 0;
        player.velocity = Vector2.Zero;
    }

    private void StageWorld(Player player)
    {
        baseX = Main.spawnTileX;
        groundY = FindGroundY(baseX);
        BuildClearing();
        BuildHouse();
        BuildCamp();
        player.position = new Vector2(baseX * 16f + 8f - player.width / 2f, groundY * 16f - player.height);
        Lighting.Clear();
        Mod.Logger.Info($"{Prefix} staged world baseX={baseX} groundY={groundY}");
    }

    private int FindGroundY(int x)
    {
        int start = Math.Clamp(Main.spawnTileY - 8, 40, Main.maxTilesY - 80);
        for (int y = start; y < Main.maxTilesY - 40; y++)
        {
            Tile tile = Main.tile[x, y];
            if (!tile.HasTile)
                continue;

            if (tile.TileType == TileID.Grass
                || tile.TileType == TileID.Dirt
                || tile.TileType == TileID.Stone
                || tile.TileType == TileID.Sand
                || tile.TileType == TileID.SnowBlock)
                return y;
        }

        return Math.Clamp(Main.spawnTileY, 60, Main.maxTilesY - 60);
    }

    private void BuildClearing()
    {
        int left = baseX - 20;
        int right = baseX + 22;
        int top = Math.Max(5, groundY - 36);
        int bottom = Math.Min(Main.maxTilesY - 10, groundY + 18);
        for (int x = left; x <= right; x++)
        {
            for (int y = top; y <= bottom; y++)
            {
                Tile tile = Main.tile[x, y];
                tile.HasTile = false;
                tile.WallType = WallID.None;
                tile.LiquidAmount = 0;
                tile.HasActuator = false;
                tile.IsActuated = false;
                tile.RedWire = false;
                tile.GreenWire = false;
                tile.BlueWire = false;
                tile.YellowWire = false;
                tile.TileFrameX = 0;
                tile.TileFrameY = 0;
            }
        }

        for (int x = left; x <= right; x++)
        {
            for (int y = groundY; y <= bottom; y++)
            {
                int type = TileID.Dirt;
                if (y == groundY)
                    type = TileID.Grass;
                else if (y > groundY + 6)
                    type = TileID.Stone;

                SetTile(x, y, (ushort)type);
            }
        }
    }

    private void BuildHouse()
    {
        int left = baseX - 16;
        int right = baseX - 5;
        int floor = groundY - 1;
        int top = groundY - 8;
        for (int x = left; x <= right; x++)
        {
            SetTile(x, top, TileID.WoodBlock);
            SetTile(x, floor, TileID.WoodBlock);
        }

        for (int y = top; y <= floor; y++)
        {
            SetTile(left, y, TileID.WoodBlock);
            SetTile(right, y, TileID.WoodBlock);
        }

        for (int x = left + 1; x < right; x++)
        {
            for (int y = top + 1; y < floor; y++)
                SetWall(x, y, WallID.Wood);
        }

        for (int y = floor - 2; y >= floor - 4; y--)
        {
            Tile door = Main.tile[right, y];
            door.HasTile = false;
            door.WallType = WallID.Wood;
        }

        for (int x = left - 1; x <= right + 1; x++)
            SetTile(x, top - 1, TileID.WoodBlock);

        WorldGen.PlaceObject(left + 4, groundY - 2, TileID.Tables, true, 0);
        WorldGen.PlaceObject(left + 3, groundY - 2, TileID.Chairs, true, 0);
        WorldGen.PlaceTile(left + 3, groundY - 5, TileID.Torches, true);
        WorldGen.PlaceTile(right - 2, groundY - 5, TileID.Torches, true);
        WorldGen.PlaceObject(left + 8, groundY - 2, TileID.WorkBenches, true, 0);
        FrameArea(left - 3, top - 3, right + 3, groundY + 2);
    }

    // A furnace, work bench and anvil within crafting reach of the crafting shot's spot.
    private void PlaceStations()
    {
        bool furnace = PlaceNear(baseX + 16, groundY - 1, TileID.Furnaces);
        bool bench = PlaceNear(baseX + 19, groundY - 1, TileID.WorkBenches);
        bool anvil = PlaceNear(baseX + 21, groundY - 1, TileID.Anvils);
        FrameArea(baseX + 13, groundY - 5, baseX + 23, groundY + 1);
        stationsPlaced = true;
        Mod.Logger.Info($"{Prefix} stations furnace={furnace} bench={bench} anvil={anvil}");
    }

    private void BuildCamp()
    {
        bool campfire = PlaceNear(baseX + 6, groundY - 1, TileID.Campfire);
        Mod.Logger.Info($"{Prefix} campfire placed={campfire}");
        WorldGen.PlaceObject(baseX - 2, groundY - 1, TileID.WorkBenches, true, 0);
        WorldGen.PlaceObject(baseX + 13, groundY - 1, TileID.Chairs, true, 0);
        for (int i = 0; i < 2; i++)
        {
            int x = baseX + 4 + i * 7;
            WorldGen.PlaceTile(x, groundY - 1, TileID.WoodBlock, true);
            WorldGen.PlaceTile(x, groundY - 2, TileID.WoodBlock, true);
            WorldGen.PlaceTile(x, groundY - 3, TileID.WoodBlock, true);
            WorldGen.PlaceTile(x, groundY - 4, TileID.Torches, true);
        }

        bool sunflower = PlaceNear(baseX + 9, groundY - 1, TileID.Sunflower);
        Mod.Logger.Info($"{Prefix} sunflower placed={sunflower}");
        FrameArea(baseX - 3, groundY - 8, baseX + 17, groundY + 2);
    }

    private static bool PlaceNear(int x, int y, ushort type)
    {
        for (int dy = 0; dy < 3; dy++)
        {
            for (int dx = -2; dx <= 2; dx++)
            {
                if (WorldGen.PlaceObject(x + dx, y - dy, type, true, 0))
                    return true;
            }
        }

        return false;
    }

    private static void SetTile(int x, int y, ushort type)
    {
        Tile tile = Main.tile[x, y];
        tile.HasTile = true;
        tile.TileType = type;
        tile.TileFrameX = 0;
        tile.TileFrameY = 0;
        tile.HasActuator = false;
        tile.IsActuated = false;
        tile.LiquidAmount = 0;
    }

    private static void SetWall(int x, int y, ushort type)
    {
        Tile tile = Main.tile[x, y];
        tile.WallType = type;
        tile.WallFrameX = 0;
        tile.WallFrameY = 0;
    }

    private static void FrameArea(int left, int top, int right, int bottom)
    {
        for (int x = left; x <= right; x++)
        {
            for (int y = top; y <= bottom; y++)
            {
                if (x >= 0 && x < Main.maxTilesX && y >= 0 && y < Main.maxTilesY)
                    WorldGen.SquareTileFrame(x, y, resetFrame: true);
            }
        }
    }
}
