# The Basics
STUB

basic region
adding bosses/encounters/tribes

## Creating a Basic Region
Map regions in Inscryption are controlled by their own instance of a `RegionData` object.
This object defines how the region is created and what you will encounter while traversing through it during a run.

In Act 1, the current region is tracked through its 'tier', which functions as an index indicating how far into the run the current region is.
By default, this value ranges from 0-3, corresponding to the four maps you will travel through.
When creating a custom region, you must define its tier, which will determine when in the run that region may appear.
The exception is if the region is marked to appear randomly during a run, in which case it may appear at any point in a run before the final region.

```csharp
public void CreateBasicRegion() {
    // by default, newly created regions are added to the random pool
    RegionManager.New("MyCustomRegion", 0);

    // This region will not appear randomly and will only appear during a run if manually added
    RegionManager.New("MyCustomRegionNoRandom", 0, false);
}
```

## Basic Fields
There are some fields in your new `RegionData` that must or at least should be defined so your region behaves as intended.
This article will cover the basic ones you'll want for your region;
for the other fields, check out the [next article](regions_advanced.md) in this subsection.

### Encounters
When playtesting your region, you may have noticed that battles don't really work.
This is because you need to add encounters to your region that will be used to determine the battles you face.

For more information on creating encounters, check out [this article](.../opponents/encounters.md).
```csharp
public void CreateBasicRegionWithEncounters() {
    EncounterBlueprintData data = EncounterManager.New("CustomEncounter1");
    EncounterBlueprintData data2 = EncounterManager.New("CustomEncounter2");
    // Create a new region and add battle encounters
    RegionManager.New("MyCustomRegion", 0)
    .AddEncounters(data, data2); // this does the same as data.AddToRegions("MyCustomRegion"); use one or the other, not both
}
```

### Starting Terrain
When creating encounters, you may have set some or all of them to create Terrain cards on the board at the start of the battle.
In encounter blueprints, these are just ranges defining how many Terrain cards may be placed at the beginning of each battle;
the actual Terrain cards used are dependent on the region.

```csharp
public void CreateBasicRegionWithTerrain() {
    // Create a new region where encounters that have starting terrain will place down Boulders and Squirrels
    RegionManager.New("MyCustomRegion", 0)
    .AddTerrainCards("Boulder", "Squirrel");
}
```

### Bosses
Every region in Act 1 is completed by defeating a unique boss opponent at the end of the map.
Normally, a region only has one boss, but you can define multiple possible bosses if you desire.

More information on creating custom opponents and, by extension, bosses can be found [here](.../opponents/index.md).
```csharp
public void CreateBasicRegionWithBosses() {
    // Create a new region where you fight either the Prospector or Angler at the end
    // for custom boss opponents, add the custom enumeration ID that you get when registering a custom opponent with the API
    RegionManager.New("MyCustomRegion", 0)
    .AddBosses(Opponent.Type.ProspectorBoss, Opponent.Type.AnglerBoss);
}
```

### Likely Cards and Dominant Tribes
You may have noticed when playing the base game that each region has certain cards and types of cards that they like to offer to you at card reward nodes.
For instance, in the Wetlands you're more likely to encounter cards with the Waterborne sigil or that belong to the Bird tribe.

These are both controlled by the `RegionData`'s `likeCards` and `dominantTribes` fields.
The former defines specific cards that are likely to appear, while the latter defines Tribes to prioritise at tribe card rewards.

```csharp
public void CreateBasicRegionWithCardsAndTribes() {
    // Create a new region where you're more likely to find Oppossums, Cockroaches, and cards belonging to the Reptile tribe
    RegionManager.New("MyCustomRegion", 0)
    .AddLikelyCards("Oppossum", "Cockroach")
    .AddDominantTribes(Tribe.Reptile);
}
```

### Consumable Items
Similar to `likelyCards`, each region has a pool of items that it will prioritise offering at item nodes.
For custom items, this behaviour is controlled by defining their `regionSpecific` and `notRandomlyGiven` fields.
Items where `notRandomlyGiven == false` can appear in any region, assuming `regionSpecific == false` as well.

Check out the article on [items](.../items/index.md) for more information on making items.

```csharp
public void CreateBasicRegionWithItems() {
    // Create a new region where you're more likely to find Pliers over other items
    RegionManager.New("MyCustomRegion", 0)
    .AddConsumableItems("Pliers");
}
```