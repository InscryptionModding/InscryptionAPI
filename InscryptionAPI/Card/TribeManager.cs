using DiskCardGame;
using HarmonyLib;
using InscryptionAPI.Guid;
using InscryptionAPI.Helpers;
using Sirenix.Utilities;
using System.Collections.ObjectModel;
using System.Reflection;
using UnityEngine;

namespace InscryptionAPI.Card;

/// <summary>
/// A utility class that holds all of the required information about a tribe in order to be able to use it in-game.
/// </summary>
public class TribeInfo {
    /// <summary>
    /// The guid of the mod that added this ability.
    /// </summary>
    public string guid;
    /// <summary>
    /// The name of this tribe.
    /// </summary>
    public string name;
    /// <summary>
    /// The display version of the Tribe Name for use by other mods.
    /// </summary>
    public string displayedName;
    /// <summary>
    /// The description of the Tribe for use by other mods.
    /// </summary>
    public string description;        
    /// <summary>
    /// The unique ID for this tribe.
    /// </summary>
    public Tribe tribe;
    /// <summary>
    /// The Sprite displayed on cards of this tribe.
    /// </summary>
    public Sprite icon;
    /// <summary>
    /// Whether or not this tribe can appear in tribe card choice nodes.
    /// </summary>
    public bool tribeChoice;
    /// <summary>
    /// The cardback texture displayed when this tribe appears in tribe card choice nodes. If null, the API will create one using the icon.
    /// </summary>
    public Texture2D cardback;
}

/// <summary>
/// This class handles the addition of new tribes into the game
/// </summary>
/// <remarks>This manager can currently handle watermarking cards with tribes and having 
/// them appear at tribal choice nodes. Totems are not currently supported.</remarks>
[HarmonyPatch]
public static class TribeManager
{
    /// <summary>
    /// Legacy representation of <see cref="InscryptionAPI.Card.TribeInfo"/>.
    /// </summary>
    [Obsolete("Use InscryptionAPI.Card.TribeInfo instead.")]
    public class TribeInfo : InscryptionAPI.Card.TribeInfo { }
    
    private static readonly List<Card.TribeInfo> tribes = new();
    private static readonly List<Tribe> tribeTypes = new();
    
    /// <summary>
    /// All of the vanilla game's tribes.
    /// </summary>
    public readonly static ReadOnlyCollection<Card.TribeInfo> BaseGameTribes = new(GenBaseGameTribeList());
    /// <summary>
    /// All modded tribes added through the API.
    /// </summary>
    [Obsolete("Use AllModdedTribes instead.")]
    public static readonly ObservableCollection<Card.TribeInfo> NewTribes = new(tribes);


    /// <summary>
    /// All modded tribes added through the API.
    /// </summary>
    public static IReadOnlyList<InscryptionAPI.Card.TribeInfo> AllModdedTribes => NewTribes;
    
    /// <summary>
    /// All modded tribe IDs added through the API.
    /// </summary>
    public static readonly ReadOnlyCollection<Tribe> NewTribesTypes = new(tribeTypes);

    private static readonly Texture2D TribeIconMissing = TextureHelper.GetImageAsTexture("tribeicon_none.png", Assembly.GetExecutingAssembly());

    private static List<Card.TribeInfo> GenBaseGameTribeList() {
        List<Card.TribeInfo> baseInfos = new() {
            new() {
                displayedName = "Bird",
                description = "Vanilla bird tribe",
                tribe = Tribe.Bird,
                tribeChoice = true,
                icon = ResourceBank.Get<Sprite>("Art/Cards/TribeIcons/tribeicon_bird"),
                cardback = ResourceBank.Get<Texture2D>("Art/Cards/RewardBacks/card_rewardback_bird")
            },
            new() {
                displayedName = "Canine",
                description = "Vanilla canine tribe",
                tribe = Tribe.Canine,
                tribeChoice = true,
                icon = ResourceBank.Get<Sprite>("Art/Cards/TribeIcons/tribeicon_canine"),
                cardback = ResourceBank.Get<Texture2D>("Art/Cards/RewardBacks/card_rewardback_canine")
            },
            new() {
                displayedName = "Hooved",
                description = "Vanilla hooved tribe",
                tribe = Tribe.Hooved,
                tribeChoice = true,
                icon = ResourceBank.Get<Sprite>("Art/Cards/TribeIcons/tribeicon_hooved"),
                cardback = ResourceBank.Get<Texture2D>("Art/Cards/RewardBacks/card_rewardback_hooved")
            },
            new() {
                displayedName = "Insect",
                description = "Vanilla insect tribe",
                tribe = Tribe.Insect,
                tribeChoice = true,
                icon = ResourceBank.Get<Sprite>("Art/Cards/TribeIcons/tribeicon_insect"),
                cardback = ResourceBank.Get<Texture2D>("Art/Cards/RewardBacks/card_rewardback_insect")
            },
            new() {
                displayedName = "Reptile",
                description = "Vanilla reptile tribe",
                tribe = Tribe.Reptile,
                tribeChoice = true,
                icon = ResourceBank.Get<Sprite>("Art/Cards/TribeIcons/tribeicon_reptile"),
                cardback = ResourceBank.Get<Texture2D>("Art/Cards/RewardBacks/card_rewardback_reptile")
            },
            new() {
                displayedName = "Squirrel",
                description = "Vanilla squirrel tribe",
                tribe = Tribe.Squirrel,
                tribeChoice = false,
                icon = ResourceBank.Get<Sprite>("Art/Cards/TribeIcons/tribeicon_squirrel")
            }
        };
        return baseInfos;
    }

    /// <summary>
    /// Adds a new tribe to the game.
    /// </summary>
    /// <param name="guid">The guid of the mod adding the tribe.</param>
    /// <param name="name">The name of the tribe.</param>
    /// <param name="displayedName">The display name of the tribe for use by other mods, if not present <c>name</c> will be used.</param>
    /// <param name="description">The description of the tribe for use by other mods, if not present it will be left as an empty string.</param>
    /// <param name="tribeIcon">The tribal icon that will appear as a watermark on all cards belonging to this tribe.</param>
    /// <param name="appearInTribeChoices">Indicates if the card should appear in tribal choice nodes.</param>
    /// <param name="choiceCardbackTexture">The card back texture to display if the card appears in tribal choice nodes. If no texture is provided, a placeholder will be generated from the tribal icon.</param>
    /// <returns>The unique identifier for the new tribe.</returns>
    public static Tribe Add(string guid, string name, string displayedName = "", string description = "", Texture2D tribeIcon = null, bool appearInTribeChoices = false, Texture2D choiceCardbackTexture = null)
    {
        Tribe tribe = GuidManager.GetEnumValue<Tribe>(guid, name);
        Texture2D cardbackTexture = choiceCardbackTexture ?? (appearInTribeChoices ? MakePlaceholderCardback(tribeIcon) : null);
        Card.TribeInfo info = new()
        {
            guid = guid,
            name = name,
            displayedName = (displayedName.IsNullOrWhitespace() ? name : displayedName),
            description = description,
            tribe = tribe,
            icon = tribeIcon?.ConvertTexture(),
            cardback = cardbackTexture,
            tribeChoice = appearInTribeChoices
        };
        tribes.Add(info);
        tribeTypes.Add(tribe);
        return tribe;
    }

    /// <summary>
    /// Adds a new tribe to the game
    /// </summary>
    /// <param name="guid">The guid of the mod adding the tribe.</param>
    /// <param name="name">The name of the tribe.</param>
    /// <param name="displayedName">The display name of the tribe for use by other mods, if not present <c>name</c> will be used.</param>
    /// <param name="description">The description of the tribe for use by other mods, if not present it will be left as an empty string.</param>
    /// <param name="pathToTribeIcon">Path to the tribal icon that will appear as a watermark on all cards belonging to this tribe.</param>
    /// <param name="appearInTribeChoices">Indicates if the card should appear in tribal choice nodes.</param>
    /// <param name="pathToChoiceCardBackTexture">Path to the card back texture to display if the card should appear in tribal choice nodes.</param>
    /// <returns>The unique identifier for the new tribe.</returns>
    public static Tribe Add(string guid, string name, string displayedName = "", string description = "", string pathToTribeIcon = null, bool appearInTribeChoices = false, string pathToChoiceCardBackTexture = null) {
        // Reason for 'is not null' is because if we pass 'null' to GetImageAsTexture, It will throw an exception.
        return Add(guid, name, displayedName, description, pathToTribeIcon is not null ? TextureHelper.GetImageAsTexture(pathToTribeIcon) : null, appearInTribeChoices, pathToChoiceCardBackTexture is not null ? TextureHelper.GetImageAsTexture(pathToChoiceCardBackTexture) : null);
    }
    
    /// <summary>
    /// Adds a new tribe to the game.
    /// </summary>
    /// <param name="guid">The guid of the mod adding the tribe.</param>
    /// <param name="name">The name of the tribe.</param>
    /// <param name="tribeIcon">The tribal icon that will appear as a watermark on all cards belonging to this tribe.</param>
    /// <param name="appearInTribeChoices">Indicates if the card should appear in tribal choice nodes.</param>
    /// <param name="choiceCardbackTexture">The card back texture to display if the card appears in tribal choice nodes. If no texture is provided, a placeholder will be generated from the tribal icon.</param>
    /// <returns>The unique identifier for the new tribe.</returns>
    public static Tribe Add(string guid, string name, Texture2D tribeIcon = null, bool appearInTribeChoices = false, Texture2D choiceCardbackTexture = null)
    {
        return Add(guid, name, "", "", tribeIcon, appearInTribeChoices, choiceCardbackTexture);
    }

    /// <summary>
    /// Adds a new tribe to the game
    /// </summary>
    /// <param name="guid">The guid of the mod adding the tribe.</param>
    /// <param name="name">The name of the tribe.</param>
    /// <param name="pathToTribeIcon">Path to the tribal icon that will appear as a watermark on all cards belonging to this tribe.</param>
    /// <param name="appearInTribeChoices">Indicates if the card should appear in tribal choice nodes.</param>
    /// <param name="pathToChoiceCardBackTexture">Path to the card back texture to display if the card should appear in tribal choice nodes.</param>
    /// <returns>The unique identifier for the new tribe.</returns>
    public static Tribe Add(string guid, string name, string pathToTribeIcon = null, bool appearInTribeChoices = false, string pathToChoiceCardBackTexture = null) {
        return Add(guid, name, "", "", pathToTribeIcon, appearInTribeChoices, pathToChoiceCardBackTexture);
    }

    /// <summary>
    /// Unregisters a custom tribe with the given ID.
    /// </summary>
    /// <param name="tr">The ID of the custom tribe to unregister.</param>
    /// <returns>True if the custom tribe was successfully unregistered.</returns>
    public static bool Remove(Tribe tr) => NewTribes.Remove(NewTribes.FirstOrDefault(x => x.tribe == tr));
    /// <summary>
    /// Unregisters the given custom tribe.
    /// </summary>
    /// <param name="tr">The custom tribe to unregister.</param>
    /// <returns>True if the custom tribe was successfully unregistered.</returns>
    public static bool Remove(Card.TribeInfo tr) => NewTribes.Remove(tr);

    /// <summary>
    /// Determines if the given <see cref="Tribe"/> was added by a mod.
    /// </summary>
    /// <param name="tribe">The <see cref="Tribe"/> to check.</param>
    /// <returns>True if <paramref name="tribe"/> is not from the base game.</returns>
    public static bool IsCustomTribe(Tribe tribe) => tribeTypes.Contains(tribe);

    /// <summary>
    /// Retrieves the <see cref="TribeInfo"/> object associated with the given <see cref="Tribe"/> enum value.
    /// </summary>
    /// <param name="tribe">Tribe to retrieve the <see cref="TribeInfo"/> of.</param>
    /// <remarks>Only custom tribes have an associated <see cref="TribeInfo"/>; returns null for vanilla tribes.</remarks>
    [Obsolete("Use GetModdedTribeInfo Instead.")]
    public static TribeInfo GetCustomTribeInfo(Tribe tribe) {
        Card.TribeInfo info = AllModdedTribes.FirstOrDefault(x => x.tribe == tribe);
        return (TribeInfo)info;
    }

    /// <summary>
    /// Retrieves the <see cref="Card.TribeInfo"/> object associated with the given <see cref="Tribe"/> enum value.
    /// </summary>
    /// <param name="tribe">Tribe to retrieve the <see cref="Card.TribeInfo"/> of.</param>
    /// <remarks>Only custom tribes have an associated <see cref="Card.TribeInfo"/>; returns null for vanilla tribes.</remarks>
    public static InscryptionAPI.Card.TribeInfo GetModdedTribeInfo(Tribe tribe) => tribes.Find(x => x.tribe == tribe);

    /// <summary>
    /// Returns the icon texture associated with the given <see cref="Tribe"/>.
    /// </summary>
    /// <param name="tribe"><see cref="Tribe"/> to get the icon of.</param>
    /// <param name="useMissingIconIfNull">If true, return the missing icon texure when the checked <see cref="Tribe"/> has no icon texture.</param>
    public static Texture2D GetTribeIcon(Tribe tribe, bool useMissingIconIfNull = true) {
        Texture2D texture2D = null;
        if (IsCustomTribe(tribe)) {
            foreach (Card.TribeInfo tribeInfo in NewTribes) {
                if (tribeInfo.tribe != tribe)
                    continue;

                if (tribeInfo.icon != null && tribeInfo.icon.texture != null)
                    texture2D = tribeInfo.icon.texture;

                break;
            }
        }
        else {
            // Vanilla tribe icon
            string str = "Art/Cards/TribeIcons/tribeicon_" + tribe.ToString().ToLowerInvariant();
            Sprite sprite = ResourceBank.Get<Sprite>(str);
            if (sprite != null)
                texture2D = sprite.texture;
        }

        if (texture2D == null && useMissingIconIfNull)
            texture2D = TribeIconMissing;

        return texture2D;
    }

    private static Texture2D MakePlaceholderCardback(Texture2D tribeIcon)
    {
        Texture2D emptyCardback = TextureHelper.GetImageAsTexture("empty_rewardCardBack.png", InscryptionAPIPlugin.APIAssembly);
        if (tribeIcon == null) // if no tribe icon, return the empty card texture
            return emptyCardback;

        // we want the tribe icon to be in the centre of the card texture
        int startX = (emptyCardback.width - tribeIcon.width) / 2;
        int startY = (emptyCardback.height - tribeIcon.height) / 2;

        for (int x = startX; x < emptyCardback.width; x++)
        {
            int tribeX = x - startX;
            if (tribeX > tribeIcon.width) // prevents the icon texture from wrapping around
                break;

            for (int y = startY; y < emptyCardback.height; y++)
            {
                int tribeY = y - startY;
                if (tribeY > tribeIcon.height)
                    break;

                Color bgColor = emptyCardback.GetPixel(x, y);
                Color wmColor = tribeIcon.GetPixel(x - startX, y - startY);
                wmColor.a *= 0.9f;

                Color final_color = Color.Lerp(bgColor, wmColor, wmColor.a);
                emptyCardback.SetPixel(x, y, final_color);
            }
        }

        emptyCardback.Apply();
        return emptyCardback;
    }

    [HarmonyPatch(typeof(CardDisplayer3D), nameof(CardDisplayer3D.UpdateTribeIcon))]
    [HarmonyPostfix]
    private static void UpdateTribeIcon(CardDisplayer3D __instance, CardInfo info) {
        if (info == null || __instance.tribeIconRenderers.Count == 0)
            return;

        foreach (Card.TribeInfo tribeInfo in tribes) {
            if (tribeInfo?.icon == null || info.IsNotOfTribe(tribeInfo.tribe))
                continue;

            bool foundSpriteRenderer = false;
            foreach (SpriteRenderer spriteRenderer in __instance.tribeIconRenderers) {
                if (spriteRenderer.sprite == null) {
                    spriteRenderer.sprite = tribeInfo.icon;
                    foundSpriteRenderer = true;
                    break;
                }
            }

            // create new sprite renderer to hold custom tribe icon if all current renderers are full
            if (!foundSpriteRenderer) {
                SpriteRenderer last = __instance.tribeIconRenderers.Last();
                SpriteRenderer spriteRenderer = UnityObject.Instantiate(last);
                spriteRenderer.transform.parent = last.transform.parent;
                spriteRenderer.transform.localPosition = last.transform.localPosition + (__instance.tribeIconRenderers[1].transform.localPosition - __instance.tribeIconRenderers[0].transform.localPosition);
            }
        }
    }

    [HarmonyPatch(typeof(CardSingleChoicesSequencer), nameof(CardSingleChoicesSequencer.GetCardbackTexture))]
    [HarmonyPostfix]
    private static void GetCardbackTexture(ref Texture __result, CardChoice choice) {
        if (choice != null && choice.tribe != Tribe.None && __result == null) {
            __result = tribes.Find(x => x?.tribe == choice.tribe)?.cardback;
        }
    }

    [HarmonyPatch(typeof(Part1CardChoiceGenerator), nameof(Part1CardChoiceGenerator.GenerateTribeChoices))]
    [HarmonyPrefix]
    private static bool GenerateTribeChoices(ref List<CardChoice> __result, int randomSeed) {
        // create list of chooseable vanilla tribes then add all chooseable custom tribes
        List<Tribe> list = new()
        {
            Tribe.Bird,
            Tribe.Canine,
            Tribe.Hooved,
            Tribe.Insect,
            Tribe.Reptile
        };
        list.AddRange(TribeManager.tribes.FindAll((x) => x != null && x.tribeChoice).ConvertAll((x) => x.tribe));
        // create a list of this region's dominant tribes
        List<Tribe> tribes = new(RunState.CurrentMapRegion.dominantTribes);
        // get a list of cards obtainable at choice nodes
        List<CardInfo> obtainableCards = CardManager.AllCardsCopy.FindAll(c => c.HasCardMetaCategory(CardMetaCategory.ChoiceNode));
        // remove all non-chooseable tribes and all tribes with no cards
        tribes.RemoveAll(t => (TribeManager.tribes.Exists(ct => ct.tribe == t && !ct.tribeChoice)) || !obtainableCards.Exists(c => c.IsOfTribe(t)));
        list.RemoveAll(t => tribes.Contains(t) || !obtainableCards.Exists(c => c.IsOfTribe(t)));
        // if list is empty, add Insect as a fallback
        if (list.Count == 0)
            list.Add(Tribe.Insect);

        while (tribes.Count < 3) {
            Tribe item = list[SeededRandom.Range(0, list.Count, randomSeed++)];
            tribes.Add(item);
            if (list.Count > 1) // prevents softlock
                list.Remove(item);
        }
        while (tribes.Count > 3) // if there are more than 3 tribes, reduce it to 3
            tribes.RemoveAt(SeededRandom.Range(0, tribes.Count, randomSeed++));

        // randomise the order the Tribes will be displayed
        List<CardChoice> list2 = new();
        foreach (Tribe tribe in tribes.Randomize()) {
            list2.Add(new CardChoice {
                tribe = tribe
            });
        }

        __result = list2;
        return false;
    }
}