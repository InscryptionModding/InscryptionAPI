using DiskCardGame;
using GBC;
using HarmonyLib;
using System.Collections;
using UnityEngine;

namespace InscryptionCommunityPatch.Card;

// Fixes a number of warnings that get spammed in Act 2 by removing the cause of the warnings
[HarmonyPatch]
internal class Act2LogSpamFixes {
    // For parts of the game that aren't needed in Act 2
    [HarmonyPrefix]
    [HarmonyPatch(typeof(GameFlowManager), nameof(GameFlowManager.UpdateForTransitionToFirstPerson))]
    [HarmonyPatch(typeof(ViewManager), nameof(ViewManager.UpdateViewControlsHintsForView))]
    private static bool DisableInAct2() => !SaveManager.SaveFile.IsPart2;

    // Since GameFlowManager is null in Act 2, there's no point in checking for that
    [HarmonyPatch(typeof(ConduitCircuitManager), nameof(ConduitCircuitManager.UpdateCircuits))]
    [HarmonyPrefix]
    private static bool RemoveConduitManagerSpam(ConduitCircuitManager __instance) {
        if (!SaveManager.SaveFile.IsPart2)
            return true;

        __instance.UpdateCircuitsForSlots(Singleton<BoardManager>.Instance.GetSlots(getPlayerSlots: true));
        __instance.UpdateCircuitsForSlots(Singleton<BoardManager>.Instance.GetSlots(getPlayerSlots: false));
        return false;
    }

    // Prevents log spam when you open a card pack with an activated sigil in it
    [HarmonyPrefix]
    [HarmonyPatch(typeof(PixelActivatedAbilityButton), nameof(PixelActivatedAbilityButton.ManagedUpdate))]
    private static bool RemovePixelActivatedSpam() => SceneLoader.ActiveSceneName == "GBC_CardBattle";

    [HarmonyPatch(typeof(TurnManager), nameof(TurnManager.SetupPhase))]
    [HarmonyPostfix]
    private static IEnumerator RemoveSetupPhaseSpam(IEnumerator enumerator, TurnManager __instance, EncounterData encounterData) {
        // moved here from PassiveAttackBuffPatches - always instantiate ConduitCircuitManager on setup
        if (ConduitCircuitManager.Instance == null)
            BoardManager.Instance.gameObject.AddComponent<ConduitCircuitManager>();

        yield return enumerator;
    }
}
