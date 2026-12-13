using CommandSystem;
using LabApi.Features.Wrappers;
using System;

namespace KittsBadgeSystem.Features.Commands.BadgeCommands;

internal sealed class BadgeToggleCommand : ICommand
{
    public string Command => "toggle";
    public string[] Aliases => ["t", "to", "tg"];
    public string Description => "Toggle badge";

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        bool newToggle = Player.Get(sender).ToggleBadgeEnabled();

        response = $"Badge {(newToggle ? "enabled" : "disabled")}.";

        Log.Debug("BadgeToggleCommand", Player.Get(sender)?.DisplayName);
        return true;
    }
}