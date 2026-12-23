using System.Collections.ObjectModel;
using BepInEx;
using DiskCardGame;
using HarmonyLib;
using System.Reflection;
using UnityEngine;

namespace InscryptionAPI.Helpers;

/// <summary>
/// A Helper Set related to the <see cref="Texture2D"/> and <see cref="Sprite"/>.
/// </summary>
/// <remarks>This class contains a number of helper methods for managing textures.</remarks>
[HarmonyPatch]
public static class TextureHelper
{
    /// <summary>
    /// This is used to indicate what type of sprite you wish to create so that the appropriate size and pivot point can be determined.
    /// </summary>
    public enum SpriteType : int
    {
        /// <summary>
        /// A card's portrait art in Act 1 or Act 3.
        /// </summary>
        CardPortrait = 0,
        /// <summary>
        /// A card's portrait art in Act 2.
        /// </summary>
        PixelPortrait = 1,
        /// <summary>
        /// An ability icon (sigil) in Act 2.
        /// </summary>
        PixelAbilityIcon = 2,
        /// <summary>
        /// A special stat icon in Act 2.
        /// </summary>
        PixelStatIcon = 3,
        /// <summary>
        /// A challenge skull displayed on the challenge UI during the setup of a Kaycee's Mod run.
        /// </summary>
        ChallengeIcon = 4,
        /// <summary>
        /// The texture that displays the card's cost in Act 1.
        /// </summary>
        CostDecal = 5,
        /// <summary>
        /// The large decal used to display multiple/hybrid card costs in Act 1.
        /// </summary>
        OversizedCostDecal = 6,
        /// <summary>
        /// The decal used to display card costs in Act 2, on the top-left of the card.
        /// </summary>
        Act2CostDecalLeft = 7,
        /// <summary>
        /// The decal used to display card costs in Act 2, on the top-right of the card.
        /// </summary>
        Act2CostDecalRight = 8,
        /// <summary>
        /// The starter deck icon displayed on the challenge UI during the setup on a Kaycee's Mod run.
        /// </summary>
        StarterDeckIcon = 9,
        /// <summary>
        /// The decal used by the API in Act 2, comprising the entire card's dimensions.
        /// </summary>
        PixelDecal = 10,
        /// <summary>
        /// An activated ability icon (sigil) in Act 2.
        /// </summary>
        PixelActivatedAbilityIcon = 11,
        /// <summary>
        /// The texture for a button in Act 2 (same kind of button used for the hammer and activated sigils).
        /// </summary>
        PixelStandardButton = 12,
        /// <summary>
        /// The texture for the Act 2 cost when it's on the Left.
        /// </summary>
        Act2CostVanillaLeft = 13,
        /// <summary>
        /// The texture for a Act 2 cost when it's on the right.
        /// </summary>
        Act2CostVanillaRight = 14
    };
    /// <summary>
    /// The Default Pivot to use across most Sprites.
    /// </summary>
    private static Vector2 DEFAULT_PIVOT = new(0.5f, 0.5f);
    /// <summary>
    /// A Dictionary of <see cref="Sprite"/>, <see cref="Sprite"/> representing an Emission Mapping.
    /// </summary>
    private static readonly Dictionary<Sprite, Sprite> emissionMap = new();
    /// <summary>
    /// A Dictionary of <see cref="SpriteType"/>, <see cref="Rect"/> used to define the Rectangular Area for a given Sprite Type.
    /// </summary>
    private static readonly Dictionary<SpriteType, Rect> SPRITE_RECTS = new()
    {
        { SpriteType.CardPortrait, new Rect(0f, 0f, 114f, 94f) },
        { SpriteType.PixelPortrait, new Rect(0f, 0f, 41f, 28f) },
        { SpriteType.PixelAbilityIcon, new Rect(0f, 0f, 17f, 17f) },
        { SpriteType.PixelStatIcon, new Rect(0f, 0f, 16f, 8f) },
        { SpriteType.ChallengeIcon, new Rect(0f, 0f, 49f, 49f) },
        { SpriteType.CostDecal, new Rect(0f, 0f, 64f, 28f) },
        { SpriteType.OversizedCostDecal, new Rect(0f, 0f, 64f, 28f * 4f) },
        { SpriteType.Act2CostDecalLeft, new Rect(0f, 0f, 32f, 32f) },
        { SpriteType.Act2CostDecalRight, new Rect(0f, 0f, 32f, 32f) },
        { SpriteType.StarterDeckIcon, new Rect(0f, 0f, 35f, 44f) },
        { SpriteType.PixelDecal, new Rect(0f, 0f, 42f, 56f) },
        { SpriteType.PixelActivatedAbilityIcon, new Rect(0f, 0f, 22f, 10f) },
        { SpriteType.PixelStandardButton, new Rect(0f, 0f, 26f, 17f) },
        { SpriteType.Act2CostVanillaLeft, new Rect(0f, 0f, 48f, 28f) },
        { SpriteType.Act2CostVanillaRight, new Rect(0f, 0f, 48f, 28f) }
    };
    /// <summary>
    /// A Dictionary of <see cref="SpriteType"/>, <see cref="Vector2"/> used to define the Pivot Point for a given Sprite Type.
    /// </summary>
    private static readonly Dictionary<SpriteType, Vector2> SPRITE_PIVOTS = new()
    {
        { SpriteType.CardPortrait, DEFAULT_PIVOT },
        { SpriteType.PixelPortrait, DEFAULT_PIVOT },
        { SpriteType.PixelAbilityIcon, DEFAULT_PIVOT },
        { SpriteType.PixelStatIcon, DEFAULT_PIVOT },
        { SpriteType.ChallengeIcon, DEFAULT_PIVOT },
        { SpriteType.CostDecal, DEFAULT_PIVOT },
        { SpriteType.OversizedCostDecal, new Vector2(0.5f, (28f * 4f - 14f) / (28f * 4f)) },
        { SpriteType.Act2CostDecalLeft, new Vector2(0.88f, 0.8f) },
        { SpriteType.Act2CostDecalRight, new Vector2(0.55f, 0.8f) },
        { SpriteType.StarterDeckIcon, DEFAULT_PIVOT },
        { SpriteType.PixelDecal, DEFAULT_PIVOT },
        { SpriteType.PixelActivatedAbilityIcon, DEFAULT_PIVOT },
        { SpriteType.PixelStandardButton, new Vector2(0.5f, 0f) },
        { SpriteType.Act2CostVanillaLeft, new Vector2(0.58f, 0.77f) },
        { SpriteType.Act2CostVanillaRight, new Vector2(0.75f, 0.77f) }
    };

    /// <summary>
    /// Reads the contents of an image file on disk and returns it as a byte array.
    /// </summary>
    /// <param name="pathCardArt">The path to the card on disk. This can be relative to the BepInEx plugin path, or can be an absolute (rooted) path.</param>
    /// <returns>The contents of the file in pathCardArt as a byte array.</returns>
    public static byte[] ReadArtworkFileAsBytes(string pathCardArt)
    {
        if (!Path.IsPathRooted(pathCardArt))
        {
            var files = Directory.GetFiles(Paths.PluginPath, pathCardArt, SearchOption.AllDirectories);
            if (files.Length < 1)
                throw new FileNotFoundException($"Could not find relative artwork file!\nFile name: {pathCardArt}", pathCardArt);

            pathCardArt = files[0];
        }

        if (!File.Exists(pathCardArt))
            throw new FileNotFoundException($"Absolute path to artwork file does not exist!\nFile name: {pathCardArt}", pathCardArt);

        return File.ReadAllBytes(pathCardArt);
    }

    /// <summary>
    /// Converts an artwork file on disk to a Unity Texture2D object.
    /// </summary>
    /// <param name="pathCardArt">The path to the card on disk. This can be relative to the BepInEx plugin path, or can be an absolute (rooted) path.</param>
    /// <param name="filterMode">Sets the filter mode of the art. Leave this alone unless you know why you're changing it.</param>
    /// <returns>The image file on disk as a Texture2D object.</returns>
    public static Texture2D GetImageAsTexture(string pathCardArt, FilterMode filterMode = FilterMode.Point)
    {
        Texture2D texture = new(2, 2, TextureFormat.RGBA32, false);
        byte[] imgBytes = ReadArtworkFileAsBytes(pathCardArt);
        bool isLoaded = texture.LoadImage(imgBytes);

        texture.filterMode = filterMode;
        texture.name = Path.GetFileNameWithoutExtension(pathCardArt);

        return texture;
    }

    /// <summary>
    /// Converts an artwork file stored as a resource in an assembly file to a Unity Texture2D object.
    /// </summary>
    /// <param name="pathCardArt">The name of the artwork file in the assembly.</param>
    /// <param name="target">The assembly to pull the artwork file from.</param>
    /// <param name="filterMode">Sets the filter mode of the art. Leave this alone unless you know why you're changing it.</param>
    /// <returns>The image file from the assembly as a Texture2D object.</returns>
    public static Texture2D GetImageAsTexture(string pathCardArt, Assembly target, FilterMode filterMode = FilterMode.Point)
    {
        Texture2D texture = new(2, 2, TextureFormat.RGBA32, false);
        byte[] imgBytes = GetResourceBytes(pathCardArt, target);
        texture.LoadImage(imgBytes);
        texture.filterMode = filterMode;
        texture.name = Path.GetFileNameWithoutExtension(pathCardArt);

        return texture;
    }

    /// <summary>
    /// Converts a Unity Texture2D object to a Sprite that conforms to the expectations for the given sprite type.
    /// </summary>
    /// <param name="texture">The Texture2D object to convert.</param>
    /// <param name="spriteType">The type of sprite to create.</param>
    /// <param name="filterMode">Sets the filter mode of the art. Leave this alone unless you know why you're changing it.</param>
    /// <returns>A sprite containing the given texture.</returns>
    public static Sprite ConvertTexture(this Texture2D texture, SpriteType spriteType, FilterMode filterMode = FilterMode.Point)
    {
        texture.filterMode = filterMode;
        Sprite retval = Sprite.Create(texture, SPRITE_RECTS[spriteType], SPRITE_PIVOTS[spriteType]);
        retval.name = texture.name;
        return retval;
    }

    /// <summary>
    /// Converts a Unity Texture2D object to a Sprite with the same dimensions as the texture.
    /// </summary>
    /// <param name="texture">The Texture2D object to convert.</param>
    /// <param name="pivot">The pivot of the sprite. If null/default, the pivot will be the middle of the texture.</param>
    /// <returns>A sprite containing the given texture.</returns>
    public static Sprite ConvertTexture(this Texture2D texture, Vector2? pivot = null)
    {
        pivot ??= new Vector2(0.5f, 0.5f);
        Sprite retval = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), pivot.Value);
        retval.name = texture.name;
        return retval;
    }

    /// <summary>
    /// Converts an image on disk to a Sprite that conforms to the expectations for the given sprite type.
    /// </summary>
    /// <param name="pathCardArt">The path to the card on disk. This can be relative to the BepInEx plugin path, or can be an absolute (rooted) path.</param>
    /// <param name="spriteType">The type of sprite to create.</param>
    /// <param name="filterMode">Sets the filter mode of the art. Leave this alone unless you know why you're changing it.</param>
    /// <returns>A sprite containing the image file on disk.</returns>
    public static Sprite GetImageAsSprite(string pathCardArt, SpriteType spriteType, FilterMode filterMode = FilterMode.Point)
    {
        return GetImageAsTexture(pathCardArt).ConvertTexture(spriteType, filterMode);
    }
    /// <summary>
    /// Converts an artwork file stored as a resource in an assembly file to a Sprite that conforms to the expectations for the given sprite type.
    /// </summary>
    /// <param name="pathCardArt">The path to the card on disk. This can be relative to the BepInEx plugin path, or can be an absolute (rooted) path.</param>
    /// <param name="target">The assembly to pull the artwork file from.</param>
    /// <param name="spriteType">The type of sprite to create.</param>
    /// <param name="filterMode">Sets the filter mode of the art. Leave this alone unless you know why you're changing it.</param>
    /// <returns>A sprite containing the image file from the assembly.</returns>
    public static Sprite GetImageAsSprite(string pathCardArt, Assembly target, SpriteType spriteType, FilterMode filterMode = FilterMode.Point)
    {
        return GetImageAsTexture(pathCardArt, target).ConvertTexture(spriteType, filterMode);
    }

    /// <summary>
    /// Sets the emissive sprite for a given sprite. This is used when an Act 1 card receives an ability from a card merge.
    /// </summary>
    /// <param name="regularSprite">The normal sprite.</param>
    /// <param name="emissionSprite">The emissive sprite.</param>
    public static void RegisterEmissionForSprite(this Sprite regularSprite, Sprite emissionSprite)
    {
        emissionSprite.name = regularSprite.name + "_emission";
        emissionMap[regularSprite] = emissionSprite;
    }

    /// <summary>
    /// A Function used to Get the Emission <see cref="Sprite"/> from the Card Portrait <see cref="Sprite"/> at first through the <see cref="emissionMap"/>, and if that fails, from the <see cref="ResourceBank"/>.
    /// </summary>
    /// <param name="sprite">The Card Portrait <see cref="Sprite"/>.</param>
    /// <returns>An Emission <see cref="Sprite"/> associated with the passed Card Portrait <see cref="Sprite"/></returns>
    public static Sprite GetEmissionSprite(this Sprite sprite)
    {
        if (sprite == null)
            return null;

        if (emissionMap.TryGetValue(sprite, out Sprite emission))
            return emission;

        string text = sprite.name + "_emission";
        emission = ResourceBank.Get<Sprite>("Art/Cards/Portraits/" + text);
        if (emission != null)
        {
            return emission;
        }

        emission = ResourceBank.Get<Sprite>("Art/Cards/GrimoraPortraits/" + text);
        if (emission != null)
        {
            return emission;
        }

        return null;
    }

    /// <summary>
    /// Sets the emissive sprite for a given sprite. This is used when an Act 1 card receives an ability from a card merge.
    /// </summary>
    /// <param name="regularSprite">The normal sprite.</param>
    /// <param name="emissiveTexture">The emissive texture to register.</param>
    /// <param name="spriteType">The type of sprite to create.</param>
    /// <param name="filterMode">Sets the filter mode of the art. Leave this alone unless you know why you're changing it.</param>
    public static void RegisterEmissionForSprite(this Sprite regularSprite, Texture2D emissiveTexture, SpriteType spriteType, FilterMode filterMode = FilterMode.Point)
    {
        Sprite emissionSprite = emissiveTexture.ConvertTexture(spriteType, filterMode);
        regularSprite.RegisterEmissionForSprite(emissionSprite);
    }

    /// <summary>
    /// Sets the emissive sprite for a given sprite. This is used when an Act 1 card receives an ability from a card merge.
    /// </summary>
    /// <param name="regularSprite">The normal sprite.</param>
    /// <param name="pathToArt">The path to the card art.</param>
    /// <param name="spriteType">The type of sprite to create.</param>
    /// <param name="filterMode">Sets the filter mode of the art. Leave this alone unless you know why you're changing it.</param>
    public static void RegisterEmissionForSprite(this Sprite regularSprite, string pathToArt, SpriteType spriteType, FilterMode filterMode = FilterMode.Point)
    {
        Sprite emissionSprite = GetImageAsSprite(pathToArt, spriteType, filterMode);
        regularSprite.RegisterEmissionForSprite(emissionSprite);
    }

    /// <summary>
    /// Sets the emissive portrait for the card's alternate portrait using the same emission as the default portrait.
    /// </summary>
    /// <param name="info">The card to set the emission for.</param>
    /// <param name="alternatePortrait">The alternate portrait for the card.</param>
    public static void TryReuseEmission(CardInfo info, Sprite alternatePortrait)
    {
        if (info.portraitTex != null)
            if (emissionMap.ContainsKey(info.portraitTex) && !emissionMap.ContainsKey(alternatePortrait))
                emissionMap[alternatePortrait] = emissionMap[info.portraitTex];
    }

    /// <summary>
    /// A patch to <see cref="CardDisplayer3D.GetEmissivePortrait"/> to allow for usage of Custom Emissions instead.
    /// </summary>
    /// <param name="mainPortrait">The Card Portrait <see cref="Sprite"/>.</param>
    /// <param name="__result">The returned result in this case the Emission <see cref="Sprite"/> associated with the Card Portrait <see cref="Sprite"/> within <see cref="emissionMap"/>, if not found it lets vanilla handle it normally.</param>
    /// <returns>A false if the <see cref="emissionMap"/> contains an Emission correlated with the Card Portrait <see cref="Sprite"/>, otherwise false to let the game handle it.</returns>
    [HarmonyPatch(typeof(CardDisplayer3D), nameof(CardDisplayer3D.GetEmissivePortrait))]
    [HarmonyPrefix]
    private static bool GetCustomEmission(Sprite mainPortrait, ref Sprite __result)
    {
        if (emissionMap.ContainsKey(mainPortrait))
        {
            __result = emissionMap[mainPortrait];
            return false;
        }
        return true;
    }

    /// <summary>
    /// Reads the contents of an image file in an assembly and returns it as a byte array.
    /// </summary>
    /// <param name="filename">The name of the art file stored as a resource in the assembly.</param>
    /// <param name="target">The assembly to pull the art from.</param>
    /// <returns>The contents of the file in filename as a byte array.</returns>
    public static byte[] GetResourceBytes(string filename, Assembly target)
    {
        string lowerKey = $".{filename.ToLowerInvariant()}";
        string resourceName = target.GetManifestResourceNames().FirstOrDefault(r => r.ToLowerInvariant().EndsWith(lowerKey));

        if (string.IsNullOrEmpty(resourceName))
            throw new KeyNotFoundException($"Could not find resource matching {filename} in assembly {target}.");

        using (Stream resourceStream = target.GetManifestResourceStream(resourceName))
        {
            using (MemoryStream memStream = new())
            {
                resourceStream.CopyTo(memStream);
                return memStream.ToArray();
            }
        }
    }

    /// <summary>
    /// Combines multiple textures into one, using a tiled approach.
    /// </summary>
    /// <param name="pieces">The individual textures to combine into the base texture.</param>
    /// <param name="baseTexture">The background texture for the combined texture.</param>
    /// <param name="xStep">Used to set the position for individual textures.</param>
    /// <param name="yStep">Used to set the position for individual textures.</param>
    /// <param name="xOffset">Used to set the position for individual textures.</param>
    /// <param name="yOffset">Used to set the position for individual textures.</param>
    /// <returns>The modified texture (the same Texture references as <paramref>baseTexture</paramref>).</returns>
    /// <remarks>
    /// This helper has a very specific purpose. The pixels in <paramref name="baseTexture"/> will be iteratively replaced with the pixels
    /// in the <paramref name="pieces"/> array. The X position for the i-th texture will be 
    /// <paramref name="xOffset"/> + <paramref name="xStep"/> * i. The Y position for the i-th texture will be
    /// <paramref name="yOffset"/> + <paramref name="yStep"/> * (<paramref name="pieces"/>.Count - i - 1).
    /// 
    /// <b>Note</b>: <paramref name="baseTexture"/> will be modified in-place!
    /// </remarks>
    public static Texture2D CombineTextures(List<Texture2D> pieces, Texture2D baseTexture, int xStep = 0, int yStep = 0, int xOffset = 0, int yOffset = 0)
    {
        if (pieces != null)
        {
            for (int j = 0; j < pieces.Count; j++)
                if (pieces[j] != null)
                    baseTexture.SetPixels(xOffset + xStep * j, yOffset + yStep * (pieces.Count - j - 1), pieces[j].width, pieces[j].height, pieces[j].GetPixels(), 0);

            baseTexture.Apply();
        }

        return baseTexture;
    }

    /// <summary>
    /// Creates an identical copy of a given texture
    /// </summary>
    /// <param name="texture">The texture to copy.</param>
    /// <remarks>This code originates from <see href="https://web.archive.org/web/20231210210621/https://support.unity.com/hc/en-us/articles/206486626-How-can-I-get-pixels-from-unreadable-textures-"/></remarks>
    public static Texture2D DuplicateTexture(Texture2D texture)
    {
        RenderTexture tmp = RenderTexture.GetTemporary(texture.width, texture.height, 0, RenderTextureFormat.Default, RenderTextureReadWrite.Linear);
        Graphics.Blit(texture, tmp);
        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = tmp;
        Texture2D myTexture2D = new(texture.width, texture.height, TextureFormat.RGBA32, false);
        myTexture2D.ReadPixels(new Rect(0, 0, tmp.width, tmp.height), 0, 0);
        myTexture2D.Apply();
        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(tmp);
        return myTexture2D;
    }
    
    #region CustomAppearences
    
    ///// <summary>
    ///// All Base Game Custom Appearance Items, these are handled by mods themselves, not by us.
    ///// </summary>
    //internal static Dictionary<string, Texture2D> BaseGameCustomAppearances = new  Dictionary<string, Texture2D>();
    ///// <summary>
    ///// All Base Game Custom Appearance Items, these are handled by mods themselves, not by us. This version is exposed publicly.
    ///// </summary>
    //public static ReadOnlyCollection<KeyValuePair<string, Texture2D>> BaseGameCustomAppearancesPublic => new ReadOnlyCollection<KeyValuePair<string, Texture2D>>(BaseGameCustomAppearances.ToList());
    ///// <summary>
    ///// All Modded Custom Appearance Items, these are handled by mods themselves, not by us.
    ///// </summary>
    //internal static Dictionary<string, Texture2D> ModdedCustomAppearancesDictionary = new Dictionary<string, Texture2D>();
    ///// <summary>
    ///// All Modded Custom Appearance Items, these are handled by mods themselves, not by us. This version is exposed publicly.
    ///// </summary>
    //public static ReadOnlyCollection<KeyValuePair<string, Texture2D>> ModdedCustomAppearancesDictionaryPublic => new ReadOnlyCollection<KeyValuePair<string, Texture2D>>(ModdedCustomAppearancesDictionary.ToList());
    ///// <summary>
    ///// All Custom Appearance Items, these are handled by mods themselves, not by us. This version is exposed publicly.
    ///// </summary>
    //public static ReadOnlyCollection<KeyValuePair<string, Texture2D>> CombinedCustomAppearancesDictionaryPublic => new ReadOnlyCollection<KeyValuePair<string, Texture2D>>(BaseGameCustomAppearancesPublic.Concat(ModdedCustomAppearancesDictionary).ToList());

    ///// <summary>
    ///// Initializes the Base Game Custom Appearances List
    ///// </summary>
    //internal static void InstantiateBaseGameCustomAppearances()
    //{
    //    BaseGameCustomAppearances.Add("CardDecal_Blood1", GetImageAsTexture("decal_blood_1.png", InscryptionAPIPlugin.APIAssembly));
    //    BaseGameCustomAppearances.Add("CardDecal_Blood2", GetImageAsTexture("decal_blood_2.png", InscryptionAPIPlugin.APIAssembly));
    //    BaseGameCustomAppearances.Add("CardDecal_Blood3", GetImageAsTexture("decal_blood_3.png", InscryptionAPIPlugin.APIAssembly));
    //    BaseGameCustomAppearances.Add("CardDecal_Blood4", GetImageAsTexture("decal_blood_4.png", InscryptionAPIPlugin.APIAssembly));
    //    BaseGameCustomAppearances.Add("CardDecal_Child", GetImageAsTexture("decal_child.png", InscryptionAPIPlugin.APIAssembly));
    //    BaseGameCustomAppearances.Add("CardDecal_Fungus", GetImageAsTexture("decal_fungus.png", InscryptionAPIPlugin.APIAssembly));
    //    BaseGameCustomAppearances.Add("CardDecal_Smoke", GetImageAsTexture("decal_smoke.png", InscryptionAPIPlugin.APIAssembly));
    //    BaseGameCustomAppearances.Add("CardDecal_SmokeAbilityHole", GetImageAsTexture("decal_smoke_abilityhole.png", InscryptionAPIPlugin.APIAssembly));
    //    BaseGameCustomAppearances.Add("CardDecal_Snelk1", GetImageAsTexture("decal_snelk_1.png", InscryptionAPIPlugin.APIAssembly));
    //    BaseGameCustomAppearances.Add("CardDecal_Snelk2", GetImageAsTexture("decal_snelk_2.png", InscryptionAPIPlugin.APIAssembly));
    //    BaseGameCustomAppearances.Add("CardDecal_Snelk3", GetImageAsTexture("decal_snelk_3.png", InscryptionAPIPlugin.APIAssembly));
    //    BaseGameCustomAppearances.Add("CardDecal_Snelk4", GetImageAsTexture("decal_snelk_4.png", InscryptionAPIPlugin.APIAssembly));
    //    BaseGameCustomAppearances.Add("CardDecal_Snelk5", GetImageAsTexture("decal_snelk_5.png", InscryptionAPIPlugin.APIAssembly));
    //    BaseGameCustomAppearances.Add("CardDecal_Snelk6", GetImageAsTexture("decal_snelk_6.png", InscryptionAPIPlugin.APIAssembly));
    //    BaseGameCustomAppearances.Add("CardDecal_SnelkMain", GetImageAsTexture("decal_snelk_main.png", InscryptionAPIPlugin.APIAssembly));
    //    BaseGameCustomAppearances.Add("CardDecal_Stitches", GetImageAsTexture("decal_stitches.png", InscryptionAPIPlugin.APIAssembly));
    //}

    ///// <summary>
    ///// Utilize this function to add your Custom Appearance Into the Public Dictionaries.
    ///// </summary>
    ///// <param name="type"></param>
    ///// <param name="GUID">The GUID representing the mod in which the Appearance Came from.</param>
    ///// <param name="appearancesToAdd">A tuple representing the Appearence we want to add to the Dictionary.</param>
    ///// <returns>We error if any of the passed in fields are Null, and for strings if they are Whitespace as well.</returns>
    //public static void AddCustomAppearanceToDictionary(string type, string GUID, (string name, Texture2D texture2D)[] appearancesToAdd) 
    //{
    //    foreach ((string name, Texture2D texture2D) in appearancesToAdd)
    //    {
    //        if (texture2D != null && (!name.IsNullOrWhiteSpace() && !type.IsNullOrWhiteSpace() && !GUID.IsNullOrWhiteSpace()))
    //        {
    //            ModdedCustomAppearancesDictionary.Add(type + "_" + GUID + "_" + name, texture2D);
    //        }
    //        else
    //        {
    //            InscryptionAPIPlugin.Logger.LogError($"Failed to add KVP {type + "_" + GUID + "_" + name} to dictionary.");
    //            if (texture2D == null)
    //            {
    //                InscryptionAPIPlugin.Logger.LogError($"Texture2D associated with {type + "_" + GUID + "_" + name} was null.");
    //                InscryptionAPIPlugin.Logger.LogError($"Ensure you are passing a non-null Texture2D.");
    //            }
    //            if (name.IsNullOrWhiteSpace())
    //            {
    //                InscryptionAPIPlugin.Logger.LogError($"Name ({name}) associated with {type + "_" + GUID + "_" + name} was null.");
    //                InscryptionAPIPlugin.Logger.LogError($"Ensure you are passing a non-null or empty name.");
    //            }
    //            if (type.IsNullOrWhiteSpace())
    //            {
    //                InscryptionAPIPlugin.Logger.LogError($"Type ({type}) associated with {type + "_" + GUID + "_" + name} was null.");
    //                InscryptionAPIPlugin.Logger.LogError($"Ensure you are passing a non-null or empty type.");
    //            }
    //            if (GUID.IsNullOrWhiteSpace())
    //            {
    //                InscryptionAPIPlugin.Logger.LogError($"GUID ({GUID}) associated with {type + "_" + GUID + "_" + name} was null.");
    //                InscryptionAPIPlugin.Logger.LogError($"Ensure you are passing a non-null or empty GUID.");
    //            }
    //        }
    //    }
    //}

    ///// <summary>
    ///// A function that gets a Dictionary of all Custom Appearances associated with the passed in Type.
    ///// </summary>
    ///// <param name="type">A unique identifier in which you want to get a list of textures that are instantiated with. For example <c>CardDecal</c> for a Card's Decal.</param>
    ///// <returns>The results of <see cref="Enumerable.Where{TSource}(IEnumerable{TSource}, Func{TSource, bool})"/> with the check of <c>x.Key.StartsWith(type)</c>. We return in the form of a new <see cref="Dictionary{TKey, TValue}"/> containing KVPs from <see cref="CombinedCustomAppearancesDictionaryPublic"/>.</returns>
    //public static Dictionary<string, Texture2D> GetCustomAppearanceTypeFromDictionary(string type)
    //{
    //    return CombinedCustomAppearancesDictionaryPublic.Where(x => x.Key.StartsWith(type)).ToDictionary(x => x.Key, x => x.Value);
    //}

    #endregion
}