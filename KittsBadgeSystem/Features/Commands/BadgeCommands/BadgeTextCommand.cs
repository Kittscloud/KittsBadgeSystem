using CommandSystem;
using LabApi.Features.Wrappers;
using System;

namespace KittsBadgeSystem.Features.Commands.BadgeCommands;

internal sealed class BadgeTextCommand : ICommand
{
    public string Command => "text";
    public string[] Aliases => ["tx", "te"];
    public string Description => "Set badge text";

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        if (arguments.Count == 0)
        {
            response = "Usage: badge text <text>";
            return false;
        }

        Player.Get(sender).SetBadgeText(string.Join(" ", arguments));

        response = $"Badge text updated to {string.Join(" ", arguments)}";

        Log.Debug("BadgeTextCommand", Player.Get(sender)?.DisplayName);
        return true;
    }
}