using InscryptionAPI.Helpers;
using UnityEngine;

namespace InscryptionAPI.Card;

public static partial class TribeExtensions
{
    private static Sprite GetTribeTexture(Texture2D tribeIcon, TextureHelper.SpriteType spriteType, FilterMode? filterMode = null)
    {
        return tribeIcon.ConvertTexture(spriteType, filterMode ?? FilterMode.Point);
    }

    /// <summary>
    /// Sets the Displayed Name to the passed in Name.
    /// </summary>
    /// <param name="info">The TribeInfo to modify.</param>
    /// <param name="name">The name to apply.</param>
    public static void SetDisplayedName(this TribeInfo info, string name)
    {
        if (info != null)
            info.displayedName = name;
    }
    
    /// <summary>
    /// Sets the Description to the passed in Description.
    /// </summary>
    /// <param name="info">The TribeInfo to modify.</param>
    /// <param name="description">The description to apply.</param>
    public static void SetDescription(this TribeInfo info, string description)
    {
        if (info != null)
            info.description = description;
    }
    
    /// <summary>
    /// Sets the ability to appear in tribe choices to the passed in Bool.
    /// </summary>
    /// <param name="info">The TribeInfo to modify.</param>
    /// <param name="value">The bool value to apply.</param>
    public static void SetAppearInTribeChoices(this TribeInfo info, bool value)
    {
        if (info != null)
            info.tribeChoice = value;
    }
    
    /// <summary>
    /// Gets the Displayed Name of the Tribe.
    /// </summary>
    /// <param name="info">The TribeInfo to check.</param>
    /// <returns>The string display name of the Tribe, or null if the info was null.</returns>
    public static string GetDisplayedName(this TribeInfo info)
    {
        if (info != null)
            return info.displayedName;
        return null;
    }
    
    /// <summary>
    /// Gets the Description of the Tribe.
    /// </summary>
    /// <param name="info">The TribeInfo to modify.</param>
    /// <returns>The string description of the Tribe, or null if the info was null.</returns>
    public static string GetDescription(this TribeInfo info)
    {
        if (info != null)
            return info.description;
        return null;
    }
    
    /// <summary>
    /// Gets the AppearInTribeChoices value from the Tribe.
    /// </summary>
    /// <param name="info">The TribeInfo to modify.</param>
    /// <returns><c>True</c>/<c>False</c> based on the value set by the Tribe, also <c>False</c> if the info was null.</returns>
    public static bool GetAppearInTribeChoices(this TribeInfo info)
    {
        if (info != null)
            return info.tribeChoice;
        return false;
    }
}
