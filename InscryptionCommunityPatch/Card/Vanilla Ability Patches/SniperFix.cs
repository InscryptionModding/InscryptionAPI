using DiskCardGame;
using HarmonyLib;
using InscryptionAPI.Card;
using InscryptionAPI.Helpers.Extensions;
using System.Collections;
using UnityEngine;

namespace InscryptionCommunityPatch.Card;

/// <summary>
/// Patches to fix how the Sniper ability works outside Act 3.
/// Fixes visual indicators and opponent AI selection logic.
/// </summary>
[HarmonyPatch]
public class SniperFix {
    [HarmonyPatch(typeof(CombatPhaseManager), nameof(CombatPhaseManager.SlotAttackSequence))]
    [HarmonyPrefix]
    private static bool MaybeOverrideAttack(CombatPhaseManager __instance, ref IEnumerator __result, CardSlot slot)
    {
        if (slot?.Card != null && slot.Card.HasAbility(Ability.Sniper))
        {
            __result = SniperAttack(__instance, slot);
            return false;
        }
        return true;
    }

    /// <summary>
    /// The attack sequence called whenever a Sniper-bearing card attacks.
    /// </summary>
    /// <param name="instance">The instance of <see cref="CombatPhaseManager"/> to reference.</param>
    /// <param name="slot">The <see cref="CardSlot"/> of the card currently attacking.</param>
    public static IEnumerator SniperAttack(CombatPhaseManager instance, CardSlot slot)
    {
        List<CardSlot> opposingSlots = new(); // the slots to attacks
        Singleton<ViewManager>.Instance.SwitchToView(Singleton<BoardManager>.Instance.CombatView, false, false);
        Singleton<ViewManager>.Instance.Controller.LockState = ViewLockState.Locked;
        int numAttacks = GetAttackCount(slot.Card);
        Singleton<ViewManager>.Instance.Controller.SwitchToControlMode(Singleton<BoardManager>.Instance.ChoosingSlotViewMode, false);
        Singleton<ViewManager>.Instance.Controller.LockState = ViewLockState.Unlocked;
        Part1SniperVisualizer visualizer = null;
        if ((SaveManager.SaveFile?.IsPart1).GetValueOrDefault())
            visualizer = instance.GetComponent<Part1SniperVisualizer>() ?? instance.gameObject.AddComponent<Part1SniperVisualizer>();

        // make this its own method to make patching easier
        yield return DoSniperLogic(instance, visualizer, opposingSlots, slot, numAttacks);

        Singleton<ViewManager>.Instance.Controller.SwitchToControlMode(Singleton<BoardManager>.Instance.DefaultViewMode, false);
        Singleton<ViewManager>.Instance.Controller.LockState = ViewLockState.Locked;
        foreach (CardSlot opposingSlot in opposingSlots)
        {
            yield return DoAttackTargetSlotsLogic(instance, visualizer, opposingSlots, slot, opposingSlot);
        }
        instance.VisualizeClearSniperAbility();
        visualizer?.VisualizeClearSniperAbility();
        yield break;
    }

    /// <summary>
    /// Handles what specific logic to run for the attacking card based on the side of the board it's on.
    /// </summary>
    /// <param name="instance">The instance of <see cref="CombatPhaseManager"/> to reference.</param>
    /// <param name="visualizer">The visualiser class for handling the selection target icon(s).</param>
    /// <param name="opposingSlots">List of all slots that can be targeted for attack.</param>
    /// <param name="attackingSlot">The <see cref="CardSlot"/> of the card currently attacking.</param>
    /// <param name="numAttacks">How many times the attacking card will attack.</param>
    public static IEnumerator DoSniperLogic(
        CombatPhaseManager instance, Part1SniperVisualizer visualizer,
        List<CardSlot> opposingSlots, CardSlot attackingSlot, int numAttacks
        )
    {
        if (!attackingSlot.IsPlayerSlot)
            yield return OpponentSniperLogic(instance, visualizer, opposingSlots, attackingSlot, numAttacks);
        else
            yield return PlayerSniperLogic(instance, visualizer, opposingSlots, attackingSlot, numAttacks);
    }

    /// <summary>
    /// Calls <see cref="CombatPhaseManager.SlotAttackSlot(CardSlot, CardSlot, float)"/> after switching the current view to <see cref="BoardManager.CombatView"/>.
    /// </summary>
    /// <param name="instance">The instance of <see cref="CombatPhaseManager"/> to reference.</param>
    /// <param name="visualizer">The visualiser class for handling the selection target icon(s).</param>
    /// <param name="opposingSlots">List of all slots that can be targeted for attack.</param>
    /// <param name="attackingSlot">The <see cref="CardSlot"/> of the card currently attacking.</param>
    /// <param name="opposingSlot">The <see cref="CardSlot"/> being attacked.</param>
    public static IEnumerator DoAttackTargetSlotsLogic(
        CombatPhaseManager instance, Part1SniperVisualizer visualizer,
        List<CardSlot> opposingSlots, CardSlot attackingSlot, CardSlot opposingSlot
        )
    {
        Singleton<ViewManager>.Instance.SwitchToView(Singleton<BoardManager>.Instance.CombatView, false, false);
        yield return instance.SlotAttackSlot(attackingSlot, opposingSlot, (opposingSlots.Count > 1) ? 0.1f : 0f);
    }

    /// <summary>
    /// The logic for handling player-controlled Sniper cards.
    /// </summary>
    /// <param name="instance">The instance of <see cref="CombatPhaseManager"/> to reference.</param>
    /// <param name="visualizer">The visualiser class for handling the selection target icon(s).</param>
    /// <param name="opposingSlots">List of all slots that can be targeted for attack.</param>
    /// <param name="attackingSlot">The <see cref="CardSlot"/> of the card currently attacking.</param>
    /// <param name="numAttacks">How many times the attacking card will attack.</param>
    public static IEnumerator PlayerSniperLogic(
        CombatPhaseManager instance, Part1SniperVisualizer visualizer,
        List<CardSlot> opposingSlots, CardSlot attackingSlot, int numAttacks)
    {
        for (int i = 0; i < numAttacks; i++)
        {
            instance.VisualizeStartSniperAbility(attackingSlot);
            visualizer?.VisualizeStartSniperAbility(attackingSlot);
            CardSlot cardSlot = Singleton<InteractionCursor>.Instance.CurrentInteractable as CardSlot;
            if (cardSlot != null && opposingSlots.Contains(cardSlot))
            {
                instance.VisualizeAimSniperAbility(attackingSlot, cardSlot);
                visualizer?.VisualizeAimSniperAbility(attackingSlot, cardSlot);
            }
            List<CardSlot> targets = GetValidTargets(attackingSlot.IsPlayerSlot, attackingSlot);
            yield return Singleton<BoardManager>.Instance.ChooseTarget(targets, targets,
                delegate (CardSlot s)
                {
                    PlayerTargetSelectedCallback(opposingSlots, s, attackingSlot);
                    instance.VisualizeConfirmSniperAbility(s);
                    visualizer?.VisualizeConfirmSniperAbility(s);
                }, null, delegate (CardSlot s)
                {
                    PlayerSlotCursorEnterCallback(opposingSlots, s, attackingSlot);
                    instance.VisualizeAimSniperAbility(attackingSlot, s);
                    visualizer?.VisualizeAimSniperAbility(attackingSlot, s);
                }, () => false, CursorType.Target);
        }
    }

    /// <summary>
    /// Retrieves the list of card slots that can be targeted by Sniper.
    /// Defaults to all opposing slots.
    /// </summary>
    /// <param name="playerIsAttacker">If the player is the one attacking or not.</param>
    /// <param name="attackingSlot">The <see cref="CardSlot"/> of the card currently attacking.</param>
    /// <returns>List of all card slots that can be targeted by Sniper.</returns>
    public static List<CardSlot> GetValidTargets(bool playerIsAttacker, CardSlot attackingSlot) => BoardManager.Instance.GetSlotsCopy(!playerIsAttacker);

    /// <summary>
    /// Callback method for whenever the player selects a <see cref="CardSlot"/> to target for attack with Sniper.
    /// </summary>
    /// <param name="opposingSlots">List of all slots that can be targeted for attack.</param>
    /// <param name="targetSlot">The <see cref="CardSlot"/> being moused over.</param>
    /// <param name="attackingSlot">The <see cref="CardSlot"/> of the current attacking card.</param>
    /// <remarks>
    /// Adds <paramref name="targetSlot"/> to <paramref name="opposingSlots"/> by default. Add/modify behaviour by patching this method.
    /// </remarks>
    public static void PlayerTargetSelectedCallback(List<CardSlot> opposingSlots, CardSlot targetSlot, CardSlot attackingSlot)
    {
        opposingSlots.Add(targetSlot);
    }

    /// <summary>
    /// Callback method for whenever the player's cursor hovers over a <see cref="CardSlot"/> when selecting targets for Sniper.
    /// </summary>
    /// <param name="opposingSlots">List of all slots that can be targeted for attack.</param>
    /// <param name="targetSlot">The <see cref="CardSlot"/> being moused over.</param>
    /// <param name="attackingSlot">The <see cref="CardSlot"/> of the current attacking card.</param>
    /// <remarks>
    /// This is a stub method by default. Add behaviour by patching this method.
    /// </remarks>
    public static void PlayerSlotCursorEnterCallback(List<CardSlot> opposingSlots, CardSlot targetSlot, CardSlot attackingSlot)
    {
        // empty on purpose
    }

    /// <summary>
    /// The logic for handling opponent-controlled Sniper cards.
    /// </summary>
    /// <param name="instance">The instance of <see cref="CombatPhaseManager"/> to reference.</param>
    /// <param name="visualizer">The visualiser class for handling the selection target icon(s).</param>
    /// <param name="opposingSlots">List of all slots that can be targeted for attack.</param>
    /// <param name="attackingSlot">The <see cref="CardSlot"/> of the card currently attacking.</param>
    /// <param name="numAttacks">How many times the attacking card will attack.</param>
    public static IEnumerator OpponentSniperLogic(
        CombatPhaseManager instance, Part1SniperVisualizer visualizer,
        List<CardSlot> opposingSlots, CardSlot attackingSlot, int numAttacks)
    {
        List<CardSlot> playerSlots = GetValidTargets(false, attackingSlot);
        List<PlayableCard> playerCards = playerSlots.FindAll(x => x.Card != null).ConvertAll(x => x.Card);

        for (int i = 0; i < numAttacks; i++)
        {
            CardSlot targetSlot = OpponentSelectTargetSlot(opposingSlots, playerSlots, playerCards, attackingSlot, numAttacks);
            if (targetSlot == null)
                continue;

            opposingSlots.Add(targetSlot);
            instance.VisualizeConfirmSniperAbility(targetSlot);
            visualizer?.VisualizeConfirmSniperAbility(targetSlot);
            yield return new WaitForSeconds(0.25f);
        }
    }

    /// <summary>
    /// Determines what <see cref="CardSlot"/> an opponent-controller Sniper card should attack.
    /// </summary>
    /// <param name="opposingSlots">List of all slots that can be targeted for attack.</param>
    /// <param name="playerSlots">List of all player slots that can be targeted for attack.</param>
    /// <param name="playerCards">The list of cards that can be attacked.</param>
    /// <param name="attackingSlot">The <see cref="CardSlot"/> of the card currently attacking.</param>
    /// <param name="numAttacks">How many times the attacking card will attack.</param>
    /// <returns></returns>
    public static CardSlot OpponentSelectTargetSlot(List<CardSlot> opposingSlots, List<CardSlot> playerSlots,
        List<PlayableCard> playerCards, CardSlot attackingSlot, int numAttacks
        )
    {
        
        if (playerCards.Count > 0)
        {
            if (CanWin(opposingSlots, playerSlots, attackingSlot, numAttacks)) {
                return GetFirstAvailableOpenSlot(opposingSlots, playerSlots, attackingSlot, numAttacks);
            }
            else
            {
                // re-check playerCards.Count just to account for the minute possibility of playerCards being modified by modders
                // when calculating each possible target
                PlayableCard killable = GetStrongestKillableCard(playerCards.Count > 0, playerCards, opposingSlots, attackingSlot, numAttacks);
                PlayableCard attackable = GetFirstStrongestAttackableCard(playerCards.Count > 0, playerCards, opposingSlots, attackingSlot, numAttacks);
                PlayableCard noPref = GetFirstStrongestAttackableCardNoPreferences(playerCards.Count > 0, playerCards, opposingSlots, attackingSlot, numAttacks);

                if (killable != null)
                    return killable.Slot;

                if (attackable != null)
                    return attackable.Slot;

                if (noPref != null)
                    return noPref.Slot;
            }
        }
        return playerSlots[SeededRandom.Range(0, playerSlots.Count, SaveManager.SaveFile.GetCurrentRandomSeed() + GlobalTriggerHandler.Instance.NumTriggersThisBattle)];
    }

    /// <summary>
    /// Sorts the given list based on the given <see cref="Comparison{T}"/>.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="unsorted">The unsorted list.</param>
    /// <param name="sort">The comparison to use to sort <paramref name="unsorted"/>.</param>
    /// <returns>A shallow, sorted copy of <paramref name="unsorted"/>.</returns>
    public static List<T> GetSorted<T>(List<T> unsorted, Comparison<T> sort)
    {
        List<T> toSort = new(unsorted);
        toSort.Sort(sort);
        return toSort;
    }
    /// <summary>
    /// Determines the first empty <see cref="CardSlot"/> that can be targeted directly, accounting for Burrower cards.
    /// </summary>
    /// <param name="opposingSlots">List of all slots that can be targeted for attack.</param>
    /// <param name="playerSlots">List of all player slots that can be targeted for attack.</param>
    /// <param name="slot">The <see cref="CardSlot"/> of the card currently attacking.</param>
    /// <param name="numAttacks">How many times the attacking card will attack.</param>
    /// <returns>The first empty <see cref="CardSlot"/> that can be targeted to deal direct damage, or null if one can't be found.</returns>
    public static CardSlot GetFirstAvailableOpenSlot(
        List<CardSlot> opposingSlots, List<CardSlot> playerSlots,
        CardSlot slot, int numAttacks)
    {
        return playerSlots.Find(x => slot.Card.CanAttackDirectly(x) &&
            !playerSlots.Exists(y => y.Card != null &&
                y.Card.HasAbility(Ability.WhackAMole) &&
                !CardIsDeadOrHasRepulsive(y.Card, opposingSlots, slot, numAttacks) &&
                !slot.Card.CanAttackDirectly(y)));
    }

    /// <summary>
    /// Determines if the opponent can win the battle by directly attacking the player.
    /// </summary>
    /// <param name="opposingSlots">List of all slots that can be targeted for attack.</param>
    /// <param name="playerSlots">List of all player slots that can be targeted for attack.</param>
    /// <param name="slot">The <see cref="CardSlot"/> of the card currently attacking.</param>
    /// <param name="numAttacks">How many times the attacking card will attack.</param>
    /// <returns>True if the opponent can deal enough direct damage to the player in order to win.</returns>
    public static bool CanWin(List<CardSlot> opposingSlots, List<CardSlot> playerSlots, CardSlot slot, int numAttacks) {
        return LifeManager.Instance != null &&
            LifeManager.Instance.Balance - (numAttacks * slot.Card.Attack) <= -5 &&
            GetFirstAvailableOpenSlot(opposingSlots, playerSlots, slot, numAttacks) != null;
    }

    /// <summary>
    /// Determines if the given card can be killed by an opponent-controlled Sniper card.
    /// </summary>
    /// <param name="pc">The <see cref="PlayableCard"/> being checked for kill-ability. Cannot be null.</param>
    /// <param name="numAttacks">The number of attacks that can be made.</param>
    /// <param name="slot">The <see cref="CardSlot"/> of the attacking card.</param>
    /// <param name="overrideAttacks">Nullable integer that takes priority over <paramref name="numAttacks"/> if not null.</param>
    /// <returns>True if <paramref name="pc"/> can be killed by the attacking card.</returns>
    public static bool CanKillCard(PlayableCard pc, int numAttacks, CardSlot slot, int? overrideAttacks = null)
    {
        int realNumAttacks = overrideAttacks ?? numAttacks;
        int availableAttacksToKill = realNumAttacks - pc.GetTotalShields();
        return slot.Card.HasAbility(Ability.Deathtouch) && !pc.HasAbility(Ability.MadeOfStone) ? availableAttacksToKill > 0 : availableAttacksToKill * slot.Card.Attack >= pc.Health &&
            !slot.Card.CanAttackDirectly(pc.Slot);
    }

    /// <summary>
    /// Determines the number of times the given <see cref="PlayableCard"/> is present in <paramref name="opposingSlots"/>.
    /// </summary>
    /// <param name="pc">The <see cref="PlayableCard"/> to check for.</param>
    /// <param name="opposingSlots">The list of card slots to check for <paramref name="pc"/>.</param>
    /// <returns>The number of times <paramref name="pc"/> appears in <paramref name="opposingSlots"/>.</returns>
    public static int NumCardTargets(PlayableCard pc, List<CardSlot> opposingSlots) {
        return pc == null ? 0 : opposingSlots.Count(x => x.Card == pc);
    }

    /// <summary>
    /// Determines if the given <see cref="PlayableCard"/> is dead, null, or Repulsive.
    /// </summary>
    /// <param name="pc">The <see cref="PlayableCard"/> being attacked.</param>
    /// <param name="opposingSlots">List of all slots that can be targeted for attack.</param>
    /// <param name="slot">The <see cref="CardSlot"/> of the card currently attacking.</param>
    /// <param name="numAttacks">How many times the attacking card will attack.</param>
    /// <returns>True if <paramref name="pc"/> is null, dead, or has the Repulsive sigil.</returns>
    public static bool CardIsDeadOrHasRepulsive(PlayableCard pc, List<CardSlot> opposingSlots, CardSlot slot, int numAttacks)
    {
        return pc == null || pc.Dead || pc.HasAbility(Ability.PreventAttack);
    }

    /// <summary>
    /// Determines if the attacking card will die from Sharp Quills when striking <paramref name="pc"/>.
    /// </summary>
    /// <param name="pc">The <see cref="PlayableCard"/> being attacked.</param>
    /// <param name="slot">The <see cref="CardSlot"/> of the attacking card.</param>
    /// <returns>True if attacking <paramref name="pc"/> will kill the attacking card.</returns>
    public static bool WillDieFromSharp(PlayableCard pc, CardSlot slot) {
        int attacksFromSpiky = pc.GetAbilityStacks(Ability.Sharp);

        if (slot.Card.HasShield())
            attacksFromSpiky -= slot.Card.GetTotalShields();

        attacksFromSpiky = Mathf.Max(0, attacksFromSpiky);
        return pc.HasAbility(Ability.Deathtouch) ? attacksFromSpiky > 0 : attacksFromSpiky >= slot.Card.Health;
    }

    /// <summary>
    /// Determines the strongest attackable, killable card in the given list of cards.
    /// </summary>
    /// <param name="anyCards">If <paramref name="anyCards"/>'s count is greater than 0.</param>
    /// <param name="playerCards">The list of cards that can be attacked.</param>
    /// <param name="opposingSlots">List of all slots that can be targeted for attack.</param>
    /// <param name="slot">The <see cref="CardSlot"/> of the card currently attacking.</param>
    /// <param name="numAttacks">How many times the attacking card will attack.</param>
    /// <returns></returns>
    public static PlayableCard GetStrongestKillableCard(bool anyCards,
    List<PlayableCard> playerCards, List<CardSlot> opposingSlots,
    CardSlot slot, int numAttacks) {
        if (anyCards) {
            return GetSorted(playerCards.FindAll((x) => !CardIsDeadOrHasRepulsive(x, opposingSlots, slot, numAttacks) && !WillDieFromSharp(x, slot)  && CanKillCard(x, numAttacks, slot)), (x, x2) => x2.PowerLevel - x.PowerLevel).FirstOrDefault();
        }
        return null;
    }

    /// <summary>
    /// Determines the strongest attackable card in the given list of cards.
    /// </summary>
    /// <param name="anyCards">If <paramref name="anyCards"/>'s count is greater than 0.</param>
    /// <param name="playerCards">The list of cards that can be attacked.</param>
    /// <param name="opposingSlots">List of all slots that can be targeted for attack.</param>
    /// <param name="slot">The <see cref="CardSlot"/> of the card currently attacking.</param>
    /// <param name="numAttacks">How many times the attacking card will attack.</param>
    /// <returns>The <see cref="PlayableCard"/> determined to be the strongest attackable card, or null if <paramref name="anyCards"/> is true.</returns>
    public static PlayableCard GetFirstStrongestAttackableCard(
        bool anyCards,
        List<PlayableCard> playerCards, List<CardSlot> opposingSlots,
        CardSlot slot, int numAttacks) {
        if (anyCards) {
            return GetSorted(playerCards.FindAll(x => !slot.Card.CanAttackDirectly(x.Slot) && !CardIsDeadOrHasRepulsive(x, opposingSlots, slot, numAttacks) && !WillDieFromSharp(x, slot)), (x, x2) => x2.PowerLevel - x.PowerLevel).FirstOrDefault();
        }
        return null;
    }

    /// <summary>
    /// Determines the strongest attackable card in the given list of cards. Does not check <see cref="WillDieFromSharp(PlayableCard, CardSlot)"/>.
    /// </summary>
    /// <param name="anyCards">If <paramref name="anyCards"/>'s count is greater than 0.</param>
    /// <param name="playerCards">The list of cards that can be attacked.</param>
    /// <param name="opposingSlots">List of all slots that can be targeted for attack.</param>
    /// <param name="slot">The <see cref="CardSlot"/> of the card currently attacking.</param>
    /// <param name="numAttacks">How many times the attacking card will attack.</param>
    /// <returns>The <see cref="PlayableCard"/> determined to be the strongest attackable card, or null if <paramref name="anyCards"/> is true.</returns>
    public static PlayableCard GetFirstStrongestAttackableCardNoPreferences(bool anyCards,
        List<PlayableCard> playerCards, List<CardSlot> opposingSlots,
        CardSlot slot, int numAttacks)
    {
        if (!anyCards)
            return null;

        return GetSorted(playerCards.FindAll((x) => !slot.Card.CanAttackDirectly(x.Slot) && !CardIsDeadOrHasRepulsive(x, opposingSlots, slot, numAttacks)), (x, x2) => x2.PowerLevel - x.PowerLevel).FirstOrDefault();
    }

    /// <summary>
    /// Counts the number of times that a card with sniper should attack.
    /// </summary>
    /// <param name="card">The <see cref="PlayableCard"/> with the Sniper ability.</param>
    /// <returns>An integer indicating the number of times the card should attack.</returns>
    public static int GetAttackCount(PlayableCard card)
    {
        // Let's do this the easiest way possible
        // Assign the card to each slot, count the number of opposing slots, and use the highest number
        // This way we always use the most up-to-date logic and patches for GetOpposingSlots
        CardSlot currentSlot = card.Slot;
        List<CardSlot> slots = card.OpponentCard ? BoardManager.Instance.OpponentSlotsCopy : BoardManager.Instance.PlayerSlotsCopy;
        int highestCount = 1;
        foreach (CardSlot slot in slots)
        {
            card.Slot = slot;
            int opposingSlots = card.GetOpposingSlots().Count;
            if (opposingSlots > highestCount)
                highestCount = opposingSlots;
        }
        card.Slot = currentSlot;
        return highestCount;
    }
}
