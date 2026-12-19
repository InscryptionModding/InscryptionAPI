using DiskCardGame;
using HarmonyLib;
using InscryptionAPI.Card;
using Pixelplacement;
using System.Collections;
using UnityEngine;

namespace InscryptionCommunityPatch.Card;

/// <summary>
/// Fixes Latch abilities to work outside Act 3.
/// </summary>
[HarmonyPatch]
public class Act1LatchAbilityFix {
    private class SelectTargetHolder : MonoBehaviour {
        public bool isSelectingTarget;
    }

    /// <summary>
    /// Static reference to the game object used for the Latch claw prefab.
    /// Defaults to the vanilla latch claw prefab, but can be modified if desired.
    /// </summary>
    public static GameObject _clawPrefab;
    private static GameObject ClawPrefab
    {
        get
        {
            if (_clawPrefab == null)
                _clawPrefab = ResourceBank.Get<GameObject>("Prefabs/Cards/SpecificCardModels/LatchClaw");

            return _clawPrefab;
        }
    }

    [HarmonyPatch(typeof(BoardManager), nameof(BoardManager.ChooseTarget))]
    [HarmonyPostfix]
    private static IEnumerator ReEnableSlots(IEnumerator result, BoardManager __instance, List<CardSlot> allTargets)
    {
        List<CardSlot> validSlots = __instance.currentValidSlots == null ? new() : new(__instance.currentValidSlots);
        __instance.currentValidSlots = null;
        (__instance.GetComponent<SelectTargetHolder>() ?? __instance.gameObject.AddComponent<SelectTargetHolder>()).isSelectingTarget = true;
        List<CardSlot> toDisable = new();
        foreach (CardSlot cs in allTargets.Where(cs => !cs.Enabled))
        {
            cs.SetEnabled(true);
            toDisable.Add(cs);
        }
        yield return result;
        foreach (CardSlot cs in toDisable)
        {
            cs.SetEnabled(false);
        }
        (__instance.GetComponent<SelectTargetHolder>() ?? __instance.gameObject.AddComponent<SelectTargetHolder>()).isSelectingTarget = false;
        __instance.currentValidSlots = validSlots;
    }

    [HarmonyPatch(typeof(CardSlot), nameof(CardSlot.OnCursorEnter))]
    [HarmonyPostfix]
    private static void NoSacrificeMarker(CardSlot __instance)
    {
        if (__instance.Card && BoardManager.Instance
            && (BoardManager.Instance.GetComponent<SelectTargetHolder>()?.isSelectingTarget).GetValueOrDefault())
        {
            __instance.Card.Anim.SetSacrificeHoverMarkerShown(false);
        }
    }

    [HarmonyPrefix, HarmonyPatch(typeof(Latch), nameof(Latch.OnPreDeathAnimation))]
    private static bool PrefixPassStateOnPreDeath(ref IEnumerator __result, ref Latch __instance) {
        __result = LatchSequence(__instance);
        return false;
    }

    /// <summary>
    /// Wrapper method for aiming the claw object. If this is Act 3, calls <see cref="DiskCardAnimationController.AimWeaponAnim(Vector3)"/>.
    /// </summary>
    /// <param name="diskAnim">The animation controller for Act 3 cards.</param>
    /// <param name="tweenObj">The parent object of the claw. Only used outside Act 3.</param>
    /// <param name="target">The position that the claw should point towards.</param>
    public static void AimWeaponAnim(DiskCardAnimationController diskAnim, GameObject tweenObj, Vector3 target) {
        if (diskAnim != null) {
            diskAnim.AimWeaponAnim(target);
        }
        else {
            Tween.LookAt(tweenObj.transform, target, Vector3.up, 0.075f, 0.0f, Tween.EaseInOut);
        }
    }



    //[HarmonyPostfix, HarmonyPatch(typeof(Latch), nameof(Latch.OnPreDeathAnimation))]
    //private static IEnumerator Postfix(IEnumerator enumerator, Latch __state, bool wasSacrifice) {
    //    yield return LatchSequence(enumerator, __state, wasSacrifice);
    //}

/*    /// <summary>
    /// The fixed logic for Latch accounting for usage outside Act 3.
    /// </summary>
    /// <param name="originalSequence">The original IEnumerator wrapper logic. Called in Act 3.</param>
    /// <param name="__state">The current Latch instance.</param>
    /// <param name="wasSacrifice">If the Latch card was sacrificed. Not used.</param>
    public static IEnumerator LatchSequence(IEnumerator originalSequence, Latch __state, bool wasSacrifice) {
        yield break;
        // return default logic for Part 3
        //if (SaveManager.SaveFile.IsPart3) {
        //    yield return originalSequence;
        //    yield break;
        //}

        //List<CardSlot> validTargets = BoardManager.Instance.AllSlotsCopy;
        //validTargets.RemoveAll(slot => slot.Card == null || slot.Card.Dead || __state.CardHasLatchMod(slot.Card) || slot.Card == __state.Card);

        //if (PatchPlugin.configDisplayCompleteDebugLogsInConsole.Value) {
        //    PatchPlugin.Logger.LogDebug($"[LatchFix] Started death, latch name: [{__state.name}]");
        //    PatchPlugin.Logger.LogDebug("[LatchFix] Count of Valid Targets : " + validTargets.Count);
        //}

        //// break if no valid targets
        //if (validTargets.Count == 0)
        //    yield break;

        //ViewManager.Instance.SwitchToView(View.Board);
        //__state.Card.Anim.PlayHitAnimation();

        //yield return new WaitForSeconds(0.1f);

        //CardAnimationController anim = __state.Card.Anim;

        //GameObject latchParentGameObject = new GameObject {
        //    name = "LatchParent",
        //    transform =
        //        {
        //            position = anim.transform.position
        //        }
        //};
        //latchParentGameObject.transform.SetParent(anim.transform);

        //Transform latchParent = latchParentGameObject.transform;
        //GameObject claw = UnityObject.Instantiate(ClawPrefab, latchParent);
        //Material cannonMat = null;
        //try {
        //    cannonMat = new Material(ResourceBank.Get<GameObject>("Prefabs/Cards/SpecificCardModels/CannonTargetIcon").GetComponentInChildren<Renderer>().material);
        //}
        //catch { }
        //if (cannonMat != null) {
        //    Renderer[] renderers = claw.GetComponentsInChildren<Renderer>();
        //    foreach (Renderer rend in renderers.Where(rend => rend)) {
        //        rend.material = cannonMat;
        //    }
        //}

        //CardSlot selectedSlot = null;

        //if (__state.Card.OpponentCard) {
        //    yield return new WaitForSeconds(0.3f);
        //    yield return __state.AISelectTarget(validTargets, s => selectedSlot = s);

        //    if (selectedSlot != null && selectedSlot.Card != null) {
        //        AimWeaponAnim(latchParent.gameObject, selectedSlot.transform.position);
        //        yield return new WaitForSeconds(0.3f);
        //    }
        //}
        //else {
        //    List<CardSlot> allSlotsCopy = BoardManager.Instance.AllSlotsCopy;
        //    allSlotsCopy.Remove(__state.Card.Slot);

        //    yield return BoardManager.Instance.ChooseTarget(allSlotsCopy, validTargets,
        //        s => selectedSlot = s, // target selected callback
        //        __state.OnInvalidTarget, // invalid target callback
        //        s => // slot cursor enter callback
        //        {
        //            if (s.Card == null)
        //                return;

        //            AimWeaponAnim(latchParent.gameObject, s.transform.position);
        //        },
        //        null, // cancel condition
        //        CursorType.Target);
        //}

        //claw.SetActive(true);

        //CustomCoroutine.FlickerSequence(
        //    () => claw.SetActive(true),
        //    () => claw.SetActive(false),
        //    true,
        //    false,
        //    0.05f,
        //    2
        //);

        //if (selectedSlot != null && selectedSlot.Card != null) {
        //    LatchCard(__state, selectedSlot);

        //    yield return new WaitForSeconds(0.75f);
        //    yield return __state.LearnAbility();
        //}
    }*/

    /// <summary>
    /// Logic for when a card is successfully latched.
    /// </summary>
    /// <param name="instance">The <see cref="Latch"/> instance.</param>
    /// <param name="selectedSlot">The <see cref="CardSlot"/> of the card being latched.</param>
    public static void LatchCard(Latch instance, CardSlot selectedSlot) {
        CardModificationInfo mod = new() {
            // these control rendering, so only set to true if said rendering won't butt everything
            fromCardMerge = SaveManager.SaveFile.IsPart1,
            fromLatch = SaveManager.SaveFile.IsPart3
        };
        mod.SetExtendedProperty("LatchMod", true);

        if (instance.LatchAbility != Ability.None) {
            mod.abilities.Add(instance.LatchAbility);
        }

        if (PatchPlugin.configDisplayCompleteDebugLogsInConsole.Value) {
            PatchPlugin.Logger.LogDebug($"[LatchFix] Selected card name [{selectedSlot.Card.name}]");
        }

        selectedSlot.Card.AddTemporaryMod(mod);
        selectedSlot.Card.Anim.LightNegationEffect();
        instance.OnSuccessfullyLatched(selectedSlot.Card);
    }

    /// <summary>
    /// The full logic for latch sigils, with fixes so they work outside Act 3.
    /// </summary>
    /// <param name="instance">The <see cref="Latch"/> instance.</param>
    public static IEnumerator LatchSequence(Latch instance) {
        List<CardSlot> validTargets = Singleton<BoardManager>.Instance.AllSlotsCopy;
        validTargets.RemoveAll((CardSlot x) => x.Card == null || x.Card.Dead || instance.CardHasLatchMod(x.Card) || x.Card == instance.Card);
        
        if (PatchPlugin.configDisplayCompleteDebugLogsInConsole.Value) {
            PatchPlugin.Logger.LogDebug($"[LatchFix] Started death, latch name: [{instance.name}]");
            PatchPlugin.Logger.LogDebug("[LatchFix] Count of Valid Targets : " + validTargets.Count);
        }

        if (validTargets.Count <= 0) {
            yield break;
        }

        Singleton<ViewManager>.Instance.SwitchToView(View.Board);
        instance.Card.Anim.PlayHitAnimation();
        yield return new WaitForSeconds(0.1f);
        
        CardAnimationController anim = instance.Card.Anim;
        DiskCardAnimationController diskAnim = instance.Card.Anim as DiskCardAnimationController;
        Transform latchParent;

        if (diskAnim != null) {
            latchParent = diskAnim.WeaponParent.transform;
        }
        else {;
            latchParent = new GameObject("LatchParent") {
                transform = { parent = anim.transform, position = anim.transform.position }
            }.transform;
        }

        GameObject claw = UnityObject.Instantiate(ClawPrefab, latchParent);

        if (diskAnim != null) {
            Material cannonMat = null;
            try {
                cannonMat = new Material(ResourceBank.Get<GameObject>("Prefabs/Cards/SpecificCardModels/CannonTargetIcon")
                    .GetComponentInChildren<Renderer>().material);
            }
            catch { }
            if (cannonMat != null) {
                Renderer[] renderers = claw.GetComponentsInChildren<Renderer>();
                foreach (Renderer rend in renderers.Where(rend => rend)) {
                    rend.material = cannonMat;
                }
            }
        }

        CardSlot selectedSlot = null;
        if (instance.Card.OpponentCard) {
            yield return new WaitForSeconds(0.3f);
            yield return instance.AISelectTarget(validTargets, delegate (CardSlot s) {
                selectedSlot = s;
            });
            if (selectedSlot != null && selectedSlot.Card != null) {
                AimWeaponAnim(diskAnim, latchParent.gameObject, selectedSlot.transform.position);
                yield return new WaitForSeconds(0.3f);
            }
        }
        else {
            List<CardSlot> allSlotsCopy = Singleton<BoardManager>.Instance.AllSlotsCopy;
            allSlotsCopy.Remove(instance.Card.Slot);
            yield return Singleton<BoardManager>.Instance.ChooseTarget(allSlotsCopy, validTargets, delegate (CardSlot s) {
                selectedSlot = s;
            }, instance.OnInvalidTarget, delegate (CardSlot s) {
                if (s.Card != null) {
                    AimWeaponAnim(diskAnim, latchParent.gameObject, s.transform.position);
                }
            }, null, CursorType.Target);
        }

        claw.SetActive(true);

        CustomCoroutine.FlickerSequence(delegate {
            claw.SetActive(value: true);
        }, delegate {
            claw.SetActive(value: false);
        }, startOn: true, endOn: false, 0.05f, 2);

        if (selectedSlot != null && selectedSlot.Card != null) {
            LatchCard(instance, selectedSlot);

            yield return new WaitForSeconds(0.75f);
            yield return instance.LearnAbility();
        }
    }
}