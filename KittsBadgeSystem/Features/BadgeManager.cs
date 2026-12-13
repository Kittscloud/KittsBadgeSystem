using KittsBadgeSystem.Features.Database;
using KittsBadgeSystem.Features.Enums;
using KittsBadgeSystem.Features.Models;
using LabApi.Features.Wrappers;

namespace KittsBadgeSystem.Features;

/// <summary>
/// Provides extension methods for managing player badges, including their colour, text, enabled state, and rainbow effect.
/// </summary>
public static class BadgeManager
{
    /// <summary>
    /// Sets the player's badge colour.
    /// </summary>
    /// <param name="player">The player whose badge colour will be changed.</param>
    /// <param name="colour">The new badge colour.</param>
    public static void SetBadgeColour(this Player player, Colour colour)
    {
        player.GetBadgeData().BadgeColour = colour;

#if !MONGODB
        DatabaseJson.SaveJsonCache();
#endif
    }

    /// <summary>
    /// Resets the player's badge settings to their default values and disables the badge.
    /// </summary>
    /// <param name="player">The player whose badge will be reset.</param>
    public static void ResetBadge(this Player player)
    {
        BadgeData data = player.GetBadgeData();

        data.BadgeEnabled = false;
        data.BadgeColour = Colour.Clear;
        data.BadgeText = "";

#if !MONGODB
        DatabaseJson.SaveJsonCache();
#endif
    }

    /// <summary>
    /// Sets the player's badge text.
    /// </summary>
    /// <param name="player">The player whose badge text will be changed.</param>
    /// <param name="newText">The new text to display on the player's badge.</param>
    public static void SetBadgeText(this Player player, string newText)
    {
        player.GetBadgeData().BadgeText = newText;

#if !MONGODB
        DatabaseJson.SaveJsonCache();
#endif
    }

    /// <summary>
    /// Sets whether the player's badge is enabled.
    /// </summary>
    /// <param name="player">The player whose badge state will be changed.</param>
    /// <param name="isEnabled">Whether the badge should be enabled.</param>
    public static void SetBadgeEnabled(this Player player, bool isEnabled)
    {
        player.GetBadgeData().BadgeEnabled = isEnabled;

#if !MONGODB
        DatabaseJson.SaveJsonCache();
#endif
    }

    /// <summary>
    /// Toggles the player's badge enabled state.
    /// </summary>
    /// <param name="player">The player whose badge state will be toggled.</param>
    /// <returns><see langword="true"/> if the badge is enabled; otherwise, <see langword="false"/>.</returns>
    public static bool ToggleBadgeEnabled(this Player player)
    {
        player.SetBadgeEnabled(!player.GetBadgeData().BadgeEnabled);

        return player.GetBadgeData().BadgeEnabled;
    }

    /// <summary>
    /// Sets whether the player's badge rainbow effect is enabled.
    /// </summary>
    /// <param name="player">The player whose badge rainbow effect will be changed.</param>
    /// <param name="isEnabled">Whether the rainbow effect should be enabled.</param>
    public static void SetBadgeRainbowEnabled(this Player player, bool isEnabled)
    {
        player.GetBadgeData().RainbowEnabled = isEnabled;

#if !MONGODB
        DatabaseJson.SaveJsonCache();
#endif
    }

    /// <summary>
    /// Toggles the player's badge rainbow effect.
    /// </summary>
    /// <param name="player">The player whose badge rainbow effect will be toggled.</param>
    /// <returns><see langword="true"/> if the rainbow effect is enabled; otherwise, <see langword="false"/>.</returns>
    public static bool ToggleBadgeRainbowEnabled(this Player player)
    {
        player.SetBadgeRainbowEnabled(!player.GetBadgeData().RainbowEnabled);

        return player.GetBadgeData().RainbowEnabled;
    }
}