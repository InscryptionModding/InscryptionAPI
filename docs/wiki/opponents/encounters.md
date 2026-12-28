# Encounters
Unlike abilities, encounters are encoded into the game's data through a combination of enumerations and strings.
For example, Opponents are enumerated by the enumeration `Opponent.Type`, but special sequencers and unique AI rules are represented as strings buried in each encounter's data.

To create a custom encounter (for example, a custom boss fight), you will need some combination of opponents, special sequencers, and AI.

### Encounter Turn Plans
When you're creating an encounter, you'll want to also create a turn plan that determines what cards are played during the encounter.

The API adds a number of methods to make this process easier for you.

In this example, we will create a turn plan that is 14 turns long with the following card sequence:
```
Turn 1 - Play 2 Bonehounds; the slots they spawn in are chosen by the game; you have no control of it when making a turn plan
Turn 2 - Play nothing
Turn 3 - Play nothing
Turn 4 - Play 1 Bonepile
Turn 5 - Play 1 Bonepile that is replaced with a Bonehound at difficulties >= 10
Turn 6 - Play nothing
Turn 7 - Play 1 Bonepile
Repeat turns 1-7 one time.
```

```c#
using static InscryptionAPI.Encounters.EncounterManager;

private void AddEncounters()
{
    CardBlueprint bonePile_rp = NewCardBlueprint("Bonepile").SetReplacement("Bonehound", 10);
    
    List<List<CardBlueprint>> turnPlan = new()
    {
        CreateTurn("Bonehound", "Bonehound"),
        CreateTurn(),
        CreateTurn(),
        CreateTurn("Bonepile"),
        CreateTurn(bonePile_rp),
        CreateTurn(),
        CreateTurn("Bonepile")
    };
    
    EncounterBlueprintData blueprint = New("ExampleEncounter").AddTurns(turnPlan).DuplicateTurns(1);
}
```

## Adding Encounters to a Region
Once you've created an encounter blueprint, you need to add it to a region in order for it to appear in battles.
There are a few ways to do this, so we'll showcase all of them here:

```csharp
using static InscryptionAPI.Encounters.EncounterManager;

private void AddEncounters()
{
    CardBlueprint bonePile_rp = NewCardBlueprint("Bonepile").SetReplacement("Bonehound", 10);
    
    List<List<CardBlueprint>> turnPlan = new()
    {
        CreateTurn("Bonehound", "Bonehound"),
        CreateTurn(),
        CreateTurn(),
        CreateTurn("Bonepile"),
        CreateTurn(bonePile_rp),
        CreateTurn(),
        CreateTurn("Bonepile")
    };
    
    EncounterBlueprintData blueprint = New("ExampleEncounter").AddTurns(turnPlan).DuplicateTurns(1);

    // for adding to vanilla regions, this method is the simplest to understand:
    blueprint.AddToRegions(RegionManager.VanillaRegions.Forest);

    // for custom regions, you can pass in the RegionData:
    RegionData customRegionData = RegionManager.AllRegionsCopy.FirstOrDefault(x => x.name == "MyCustomRegion");
    blueprint.AddToRegions(customRegionData);
    // the above is preferred if you're creating your own custom region since you'll already have access to the RegionData
    // for adding encounters to other people's custom regions, you can simply pass in the region's name like so:
    blueprint.AddToRegions("SomeoneElsesCustomRegion");


    // The RegionManager also has its own method for adding encounters to vanilla regions, if needed:
    RegionManager.AddEncounters(RegionManager.VanillaRegions.Wetlands, blueprint);
}
```


## Extensions
The following methods are provided for convenience:
- **`New`:** Creates a new instance of `EncounterBlueprintData` and adds it to the API (does not add the `EBD` to any regions).
- **`NewCardBlueprint`:** Creates a new `CardBlueprint`.
- **`CreateTurn`:** Creates a new `List<CardBlueprint>` that represents a single turn in an encounter's turn plan. Can pass card names through or `CardBlueprints`, or nothing if you want an empty turn.

The following extensions are available for making turn plans, sorted by what class they affect:
- `EncounterBlueprintData`
    - **`SetDifficulty`:** Sets the minimum and maximum difficulties at which the encounter can be used.
    - **`AddDominantTribes`:** Used in Totem battles to determine the potential Totem top that will be used.
    - **`SetRegionSpecific`:** Unused by the game, just here for posterity (unless you want to use it for something yourself).
    - **`AddRandomReplacementCards`:** When making a card blueprint, you can set whether the card can be randomly replaced. This field determines the cards that can potentially replace that card.
    - **`SetRedundantAbilities`:** Sets what abilities can't be chosen by Leshy to be used for his totem during Totem battles.
    - **`SetUnlockedCardPrerequisites`:** Sets what cards have to be unlocked in order to be used in this encounter.
    - **`AddTurnMods`:** Used in Part 3 to overclock played cards above the specified difficulty on the specified turn.
    - **`AddTurn`:** Adds a turn to the turn plan.
    - **`AddTurns`:** Adds turns to the turn plan.
    - **`DuplicateTurns`:** Duplicates all turns currently in the turn plan by the specified amount.
    - **`SyncDifficulties`:** Sets the minimum and maximum difficulties of all cards in the turn plan.
-  `CardBlueprint`
    - **`SetDifficulty`:** Sets the minimum and maximum difficulties at which this card can be played.
    - **`SetReplacement`:** Sets the card that will replace the base card at and above the specified difficulty.
- `List<CardBlueprint>`
    - **`SetTurnDifficulty`:** Sets the minimum and maximum difficulties of each card in the list.
    - **`DuplicateTurn`:** Duplicates the list the specified number of times. Designed to be used with `EncounterBlueprintData.AddTurns()`.