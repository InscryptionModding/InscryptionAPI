using DiskCardGame;
using GBC;
using HarmonyLib;
using Pixelplacement;
using System.Collections;
using UnityEngine;

namespace InscryptionCommunityPatch.PixelTutor;

/// <summary>
/// Patches in our Act 2 <see cref="Tutor"/> related UI, that way it doesn't break when used in Act 2.
/// </summary>
[HarmonyPatch]
public static class Act2TutorFix {
    [HarmonyPatch(typeof(BoardManager), nameof(BoardManager.Initialize))]
    [HarmonyPostfix]
    private static void AddPixelSelectableArray(BoardManager __instance) {
        if (!SaveManager.SaveFile.IsPart2)
            return;

        if (PixelPlayableCardArray.Instance == null) {
            PixelPlayableCardArray.m_Instance = __instance.gameObject.AddComponent<PixelPlayableCardArray>();
        }
    }
    [HarmonyPrefix, HarmonyPatch(typeof(PixelPlayableCard), nameof(PixelPlayableCard.ManagedUpdate))]
    private static bool DisableManagedUpdateForSelection(PixelPlayableCard __instance) {
        return __instance.OnBoard || __instance.InHand || PixelPlayableCardArray.Instance == null;
    }

    [HarmonyPatch(typeof(PlayableCard), nameof(PlayableCard.OnCursorSelectStart))]
    [HarmonyPrefix]
    private static bool AddSelectedCardToHand(PlayableCard __instance) {
        if (__instance.OnBoard || __instance.InHand || PixelPlayableCardArray.Instance == null || __instance is not PixelPlayableCard card)
            return true;

        PixelPlayableCardArray component = PixelBoardManager.Instance.GetComponent<PixelPlayableCardArray>();
        if (component.displayedCards.Contains(card))
            component.selectedCard = card;

        return false;
    }
    [HarmonyPatch(typeof(Tutor), nameof(Tutor.OnResolveOnBoard))]
    [HarmonyPostfix]
    private static IEnumerator AddStartDelay(IEnumerator enumerator, Tutor __instance)
    {
        if (SaveManager.SaveFile.IsPart2)
        {
            yield return new WaitForSeconds(0.15f);
            if (__instance.Card.OpponentCard || PixelCardDrawPiles.Instance.Deck.Cards.Count == 0) {
                __instance.Card.Anim.NegationEffect(false);
                yield return new WaitForSeconds(0.25f);
                yield break;
            }
        }

        yield return enumerator;
    }
    [HarmonyPatch(typeof(Deck), nameof(Deck.Tutor))]
    [HarmonyPostfix]
    private static IEnumerator PixelTutorSequence(IEnumerator enumerator, Deck __instance) {
        if (!SaveManager.SaveFile.IsPart2) {
            yield return enumerator;
            yield break;
        }

        PatchPlugin.Logger.LogDebug($"[Deck.Tutor (GBC)] Card count: {__instance.Cards.Count}");
        if (PixelPlayableCardArray.Instance == null || __instance.Cards.Count == 0) {
            yield return Singleton<PixelCardDrawPiles>.Instance.ChooseDraw(0);
            yield break;
        }

        CardInfo selectedCard = null;
        yield return ChoosePixelCard(__instance, delegate (CardInfo c)
        {
            selectedCard = c;
        });

        if (selectedCard == null)
            yield break;

        yield return Singleton<CardSpawner>.Instance.SpawnCardToHand(selectedCard);
    }

    /// <summary>
    /// An <see cref="IEnumerator"/> called when selecting a card through the <see cref="Tutor"/> Ability in Act 2.
    /// </summary>
    /// <param name="instance">The current instance of the <see cref="Deck"/>.</param>
    /// <param name="cardSelectedCallback">The call back used when a Card is Selected.</param>
    /// <returns>The callback passed in triggered when a card is selected.</returns>
    public static IEnumerator ChoosePixelCard(Deck instance, Action<CardInfo> cardSelectedCallback) {
        PixelPlayableCard selectedCard = null;

        yield return PixelPlayableCardArray.Instance.SelectPixelCardFrom(instance.Cards, delegate (PixelPlayableCard x)
        {
            selectedCard = x;
        });

        Tween.Position(selectedCard.transform, selectedCard.transform.position + Vector3.back * 4f, 0.1f, 0f, Tween.EaseIn);
        UnityObject.Destroy(selectedCard.gameObject, 0.1f);

        cardSelectedCallback(selectedCard.Info);
    }
}