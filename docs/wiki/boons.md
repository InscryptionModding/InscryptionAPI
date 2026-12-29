# Boons
Boons are an interesting mechanic in Act 1.
Outside of Leshy's final battle during Part 1 story mode, the only boons you will encounter are the Bone Lord's Boon and Minor Boon.

Even so, you may want to create your own Boons either for use during Part 1 story mode, or for use in your own custom scenarios.

This article will cover the basics of creating a custom Boon.

## BoonBehaviour
To create a custom Boon, you will need to create a custom `BoonBehaviour` that will implement all of the Boon's logic.

```csharp
// custom boon that forces the player to draw a cursed card from their deck at the start of every battle
public class CursedCardBoon : BoonBehaviour {
    // static reference to the custom boon's ID so we can retrieve it elsewhere
    public static BoonData.Type ID { get; private set; }

    public override bool RespondsToPostBoonActivation() {
        // only activates if the player has the cursed card in their deck
        return !SaveManager.SaveFile.CurrentDeck.Cards.Exists(x => x.name == "Cursed Card");
    }
    public override IEnumerator OnPostBoonActivation() {
        //  forcefully initialise the player's hand and then add the cursed card to it
        CardInfo cursedCard = SaveManager.SaveFile.CurrentDeck.Cards.Find(x => x.name == "Cursed Card");
        Singleton<PlayerHand>.Instance.Initialize();
        base.StartCoroutine(BoonsHandler.Instance.PlayBoonAnimation(CursedCardBoon));
        yield return new WaitForSeconds(0.25f);
        yield return DrawCardFromDeck(cursedCard); // always draw the cursed card at the start of battle
        yield return new WaitForSeconds(0.5f);
    }
}
```

Then, you need to register that custom `BoonBehaviour` with the API's `BoonManager`.

```csharp
internal static void Initialise() {
    CursedCardBoon.ID = BoonManager.New<StainingRoseBoon>(LobotomyPlugin.pluginGuid,
        "Curse of the Cursed Card", "You will start the battle with a cursed card in your hand.",
        TextureHelper.GetImageAsTexture("boonCursedCard.png"),
        TextureHelper.GetImageAsTexture("boonCursedCard_background.png"),
        stackable: false,
        appearInLeshyTrials: false);
}
```

Custom Boons have several fields you can customise:
- **`icon`:** The Boon's icon. Used in the rulebook and on the Boon's card art.
- **`cardArt`:** The Boon's card art that is shown when the Boon is activated. Should be empty in the middle so the icon can appear correctly.
- **`stackable`:** If multiple copies of the Boon can be owned and trigger.
- **`appearInLeshyTrials`:** If the Boon can be offered by Leshy during the story mode final boss trials.

## Adding Boons to the Deck
In order for Boons to be used in-game, they must be added to the player's deck.
This is done during runtime and you must determine yourself when the Boon is added.
This can be done as a reward from a node (similar to Bone Lord's Boons), or as part of a challenge;
it's up to you!

```csharp
// this example uses a Harmony patch to add the Boon to the player's deck at the start of the run if the correct challenge is active
[HarmonyPostfix, HarmonyPatch(typeof(RunIntroSequencer), nameof(RunIntroSequencer.RunIntroSequence))]
public void AddCursedCardBoon() {
    if (AscensionSaveData.Data.ChallengeIsActive(StartingCurse.ID)) {
        RunState.Run.playerDeck.AddBoon(CursedCardBoon.ID);
    }
}
```