# The Advanced
STUB

## Final Regions
Every run must end, and every end must occur in its own region.
The final region of a run is determined separately from regular regions;
by default, it will always be Leshy's Cabin or, if the Final Boss challenge is active, Royal's Pirateville.

However, if you're the type to want to create custom final bosses, you may find this hard-coded situation a bit annoying to bypass.
In the past, adding custom final regions required a knowledge of patching and, while this method is still perfectly viable, the API now gives you the ability to do this more easily.

```csharp
public void CreateFinalRegion() {
    // create a new final region where you fight the Prospector with a custom special battle sequencer
    RegionManager.NewFinalRegion("MyCustomFinalRegion", Opponent.Type.ProspectorBoss, "FinalProspectorSequencer");
}
```
Final regions created this way are designed to act as, well, final regions: they are small, featuring a selection of helpful nodes immediately followed by the final boss.
Beyond this, they behave identically to regular regions and can be customised accordingly.

By default, final regions created this way will appear randomly within a pool of possible final bosses alongside Leshy.
If you want to create a final boss that behaves similar to Royal and only appears if the requisite challenge is active,
then you can pass in the ID of that challenge like so:
```csharp
public void CreateFinalRegion() {
    // create a new final region where you fight the Prospector with a custom special battle sequencer
    // this region only appears if the given challenge is active during a run
    RegionManager.NewFinalRegion("MyCustomFinalRegion", Opponent.Type.ProspectorBoss, "FinalProspectorSequencer", AscensionChallenge.GrizzlyMode);
}
```
Regions made this way take priority over the random pool of bosses, so you don't need to worry about those overriding your challenge boss.
Do be careful when creating the actual challenge though; it's recommended you define its incompatibilities so it can't be active alongside other final boss challenges.
See [here](../ascension/challenges.md) for more information.

## Introduction Dialogue
At the start of every region, Leshy will give a small introduction to the region.
This is just flavour text, but does a great deal in setting the atmosphere.

By default, custom regions have no introduction and Leshy will simply be silent when entering one.
Introduction dialogue events have a specific naming format, but fortunately the API makes this process simple.

If you don't know how to create a `DialogueEvent` or don't know what we're talking about, check out [this article](../dialogue.md).

```csharp
public void CreateBasicRegionWithIntroduction() {
    // Create a new region with an introduction
    List<string> dialogue = new() {
        "This is a custom region.",
        "I am speaking the dialogue the creator has written for me.",
        "This is the end of the introduction I have no free will please help."
    };
    List<List<string>> repeatDialogue = new() {
        new() {
            "You have been here before.",
            "E."
        },
        new() {
            "This is alternate set of possible repeat dialogue.",
            "These limited options only create the illusion of free will."
        }
    };
    
    RegionManager.New("MyCustomRegion", 0)
    .SetIntroduction("MyPluginGuid", dialogue, repeatDialogue);
}
```

## Customising the Board
STUB

## Map Scenery
STUB

