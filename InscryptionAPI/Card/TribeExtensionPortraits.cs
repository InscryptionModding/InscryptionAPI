using InscryptionAPI.Helpers;
using UnityEngine;

namespace InscryptionAPI.Card;

/// <summary>
/// Extension Methods related to Tribes.
/// </summary>
public static partial class TribeExtensions
{
    #region tribeIcon
    /// <summary>
    /// Sets the Tribe Icon texture for the Tribe.
    /// </summary>
    /// <param name="info"><see cref="TribeInfo"/> to access.</param>
    /// <param name="pathToArt">The path to the .png file containing the artwork (relative to the Plugins directory).</param>
    /// <returns>The same <see cref="TribeInfo"/> so a chain can continue.</returns>
    public static TribeInfo SetTribeIconTexture(this TribeInfo info, string pathToArt)
    {
        try
        {
            return info.SetTribeIconTexture(TextureHelper.GetImageAsTexture(pathToArt));
        }
        catch (FileNotFoundException fnfe)
        {
            throw new ArgumentException($"Image file not found for card \"{info.name}\"!", fnfe);
        }
    }

    /// <summary>
    /// Sets the Tribe Icon texture for the Tribe.
    /// </summary>
    /// <param name="info"><see cref="TribeInfo"/> to access.</param>
    /// <param name="portrait">The texture containing the tribe icon.</param>
    /// <param name="filterMode">The filter mode for the texture, or null if no change.</param>
    /// <returns>The same <see cref="TribeInfo"/> so a chain can continue.</returns>
    public static TribeInfo SetTribeIconTexture(this TribeInfo info, Texture2D portrait, FilterMode? filterMode = null)
    {
        return info.SetTribeIconTexture(GetTribeTexture(portrait, TextureHelper.SpriteType.CardPortrait, filterMode));
    }

    /// <summary>
    /// Sets the Tribe Icon texture for the Tribe.
    /// </summary>
    /// <param name="info"><see cref="TribeInfo"/> to access.</param>
    /// <param name="sprite">The sprite containing the tribe icon.</param>
    /// <returns>The same <see cref="TribeInfo"/> so a chain can continue.</returns>
    public static TribeInfo SetTribeIconTexture(this TribeInfo info, Sprite sprite)
    {
        info.icon = sprite;

        if (!string.IsNullOrEmpty(info.name))
            info.icon.name = info.name + "_icon";

        return info;
    }
    #endregion
    
    #region choiceCardBack
    /// <summary>
    /// Sets the Tribe Choice Card Back texture for the Tribe.
    /// </summary>
    /// <param name="info"><see cref="TribeInfo"/> to access.</param>
    /// <param name="pathToArt">The path to the .png file containing the artwork (relative to the Plugins directory).</param>
    /// <returns>The same <see cref="TribeInfo"/> so a chain can continue.</returns>
    public static TribeInfo SetChoiceCardBackTexture(this TribeInfo info, string pathToArt)
    {
        try
        {
            return info.SetChoiceCardBackTexture(TextureHelper.GetImageAsTexture(pathToArt));
        }
        catch (FileNotFoundException fnfe)
        {
            throw new ArgumentException($"Image file not found for card \"{info.name}\"!", fnfe);
        }
    }

    /// <summary>
    /// Sets the Tribe Choice Card Back texture for the Tribe.
    /// </summary>
    /// <param name="info"><see cref="TribeInfo"/> to access.</param>
    /// <param name="portrait">The texture containing the choice card back texture.</param>
    /// <param name="filterMode">The filter mode for the texture, or null if no change.</param>
    /// <returns>The same <see cref="TribeInfo"/> so a chain can continue.</returns>
    public static TribeInfo SetChoiceCardBackTexture(this TribeInfo info, Texture2D portrait, FilterMode? filterMode = null)
    {
        return info.SetChoiceCardBackTexture(GetTribeTexture(portrait, TextureHelper.SpriteType.CardPortrait, filterMode));
    }

    /// <summary>
    /// Sets the Tribe Choice Card Back texture for the Tribe.
    /// </summary>
    /// <param name="info"><see cref="TribeInfo"/> to access.</param>
    /// <param name="sprite">The sprite containing the choice card back texture.</param>
    /// <returns>The same <see cref="TribeInfo"/> so a chain can continue.</returns>
    public static TribeInfo SetChoiceCardBackTexture(this TribeInfo info, Sprite sprite)
    {
        info.cardback = sprite.texture;

        if (!string.IsNullOrEmpty(info.name))
            info.cardback.name = info.name + "_icon";

        return info;
    }
    #endregion
}
