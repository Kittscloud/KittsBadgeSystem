using CommandSystem;
using LabApi.Features.Wrappers;
using System;

namespace KittsBadgeSystem.Features.Commands.BadgeCommands;

internal sealed class BadgeRainbowCommand : ICommand
{
    public string Command => "rainbow";
    public string[] Aliases => ["rn"];
    public string Description => "Toggle rainbow mode";

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        bool newToggle = Player.Get(sender).ToggleBadgeRainbowEnabled();

        response = $"Rainbow {(newToggle ? "enabled" : "disabled")}.";

        Log.Debug("BadgeRainbowCommand", Player.Get(sender)?.DisplayName);
        return true;
    }
}
