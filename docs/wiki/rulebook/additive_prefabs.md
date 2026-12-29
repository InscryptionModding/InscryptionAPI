# Additive Prefabs
Additive prefabs are what Inscryption calls prefabs that are overlayed on top of rulebook pages in order to modify their appearance.

The vanilla examples of these would be the rulebook page for Mighty Leap, which has an additive prefab showing the safe code on it; and the rulebook pages for stat icons related to the tentacle cards, which are covered in ink to obscure their function.

As of API 2.25.0, you can now add your own additive prefabs to further customise rulebook pages using the `RuleBookManager`.

## Adding Prefabs
Since the rulebook is split into different sections, the API adds several methods and extensions specific to what type of rulebook page you want to add prefabs to.

```csharp
public static void AddAdditivePrefabs() {
    GameObject prefab = ...; // load your custom GameObject prefab
    // add to custom ability
    AbilityManager.New(...).AddAdditivePrefab(prefab); // pass it to the API via extension method

    // alternatively (or if you want to modify a vanilla/other mod's pages)
    // ex: adding prefab to item page
    GameObject prefab2 = ...; // load your custom GameObject prefab
    RuleBookManager.AddAdditivePrefabToItemPage("Squirrel In A Bottle", prefab2);
}
```

### Methods
- **`AddAdditivePrefabToAbilityPage`**
- **`AddAdditivePrefabToStatIconPage`**
- **`AddAdditivePrefabToBoonPage`**
- **`AddAdditivePrefabToSlotModificationPage`**
- **`AddAdditivePrefabToItemPage`**
- **`AddAdditivePrefabToCustomPage`**

## Vanilla Additives
If you want to use the base game's ink splatter additive prefabs, you can do so similarly to using custom prefabs:

```csharp
public static void AddInkSplatterToPage() {
    // use the first ink splatter prefab
    RuleBookManager.AddInkSplatterToAbilityPage(Ability.Sentry, useInkSplatter1: true);
    // use the second ink splatter prefab
    RuleBookManager.AddInkSplatterToStatIconPage(SpecialStatIcon.Ants, useInkSplatter1: false);
    // add ink splatter to a custom ability
    AbilityManager.New(...).AddInkSplatterPrefab(true);
}
```

## Modifying Additives
Let's say you don't like how the stat icons rulebook pages are all inked up and want to remove them.
Well, the API adds a way to do just that!
By adding a listener to the event `RuleBookManager.ModifyPageRangeInfo`, you can gain access to the vanilla page templates and, by extension, any additive prefabs they add.

```csharp
public static void RemoveInkSplatters() {
    // this event is called for each PageRangeInfo;
    ModifyPageRangeInfo += delegate (PageRangeType rangeType, PageRangeInfo rangeInfo) {
        if (rangeType == PageRangeType.StatIcons && rangeInfo.additivePrefabs.Count > 0) {
            rangeInfo.additivePrefabs.RemoveAll(x => x.statIcon == SpecialStatIcon.Mirror);
            rangeInfo.additivePrefabs.RemoveAll(x => x.statIcon == SpecialStatIcon.Bell);
            rangeInfo.additivePrefabs.RemoveAll(x => x.statIcon == SpecialStatIcon.CardsInHand);
        }
    };
}
```