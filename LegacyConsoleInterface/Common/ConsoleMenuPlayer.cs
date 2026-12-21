using Terraria;
using Terraria.GameInput;
using Terraria.ModLoader;

namespace LegacyConsoleInterface.Common;

/// <summary>Feeds console menu input and keeps the player still while a console menu has the controls.</summary>
public class ConsoleMenuPlayer : ModPlayer
{
    public override void ProcessTriggers(TriggersSet triggersSet)
    {
        if (Player.whoAmI == Main.myPlayer)
            ConsoleMenuSystem.ProcessInput(Player);
    }

    public override void UpdateAutopause()
    {
        // Paused updates skip ProcessTriggers but still draw and accept inventory input.
        if (!Main.playerInventory || Main.ingameOptionsWindow || Main.inFancyUI || Main.blockInput
            || Main.drawingPlayerChat || Main.editSign || Main.editChest || PlayerInput.WritingText)
            return;

        ConsoleMenuSystem.ProcessInput(Player);
    }

    public override void SetControls()
    {
        if (Player.whoAmI != Main.myPlayer)
            return;

        // The crafting screen moves its focus with the movement keys and crafts with Jump.
        if (ConsoleMenuSystem.MenuContentShown)
        {
            Player.controlLeft = false;
            Player.controlRight = false;
            Player.controlUp = false;
            Player.controlDown = false;
            Player.controlJump = false;
            Player.controlUseItem = false;
            Player.controlUseTile = false;
        }

        // The radial hotbar aims with the mouse or the left stick, so neither should act while it is open.
        if (ConsoleMenuSystem.RadialOpen)
        {
            Player.controlUseItem = false;
            Player.controlUseTile = false;
            if (PlayerInput.UsingGamepad)
            {
                Player.controlLeft = false;
                Player.controlRight = false;
                Player.controlUp = false;
                Player.controlDown = false;
            }
        }
    }
}
