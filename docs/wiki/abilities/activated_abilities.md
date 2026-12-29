# Activated Abilities
Activated abilities are an Act 2-exclusive type of ability that is manually activated by the player clicking on the ability's icon and paying a cost of some sort.
Thanks to the work of the modding community, activated abilities may now be used outside Act 2.

Activated abilities inherit from the vanilla class `ActivatedAbilityBehaviour`, which requires you to override the method `Activate`.
This method controls what happens when you click on the ability and pay the cost, which you must set yourself by overriding either `BonesCost` or `EnergyCost` or both.
Other ability triggers can still be used with activated abilities (except for `ResolveOnBoard` due to protected vanilla logic).

Critically, when registering your ability with the API you must mark it as `activated` in its `AbilityInfo`.
This can be done easily using the `SetActivated` extension method.
If you don't do this, Inscryption will treat the ability as a regular one, and you will not be able to click on it.

## Additional Functionality
The API adds a new class `ExtendedActivatedAbilityBehaviour` that adds additional functionality for use when making activated abilities.

This new class changes how activated abilities are made a bit.
As an example, if you were inheriting from the vanilla `ActivatedAbilityBehaviour`, you would override `BonesCost` to set the... Bones cost.
`ExtendedActivatedAbilityBehaviour` moves that functionality to the virtual int `StartingBonesCost`, and `BonesCost` is now used to keep track of the total cost, modifiders included.

Put simply, to set the starting cost(s), you override `StartingBonesCost`, `StartingEnergyCost`, or `StartingHealthCost`.

There is also a new override `IEnumerator` `PostActivate()` that triggers after the main body of code.

### Blood Cost
This behaves exactly like the Blood cost for playing cards, where you have to sacrifice other cards on your side of the board in order to trigger an effect.

The card info and card slot of sacrificed cards will be stored in the dictionary `currentSacrificedCardInfos`, with the `CardInfo` as the Key and the `CardSlot` as the Value.
Use this if you want to manipulate sacrificed cards once they're gone, but do note that the dictionary is cleared once the ability's effect has finished.

```c#
public Dictionary<CardSlot, CardInfo> currentSacrificedCardInfos = new();

public override IEnumerator Activate()
{
    // Create new copies of the sacrificed cards in their original board slots
    foreach (KeyValuePair<CardSlot, CardInfo> valuePair in currentSacrificedCardInfos)
    {
        yield return Singleton<BoardManager>.Instance.CreateCardInSlot(valuePair.Value, valuePair.Key);
    }
}
```

### Health Cost
This is easy enough to understand, it's a way of making an activated ability cost Health to use.
If the cost is equal to the card's current Health, then it will die.

You can set this by overriding `StartingHealthCost`.

### Dynamic Activation Costs
Using `ExtendedActivatedAbilityBehaviour`, you can change the cost of an activated ability during battle.

By overriding `OnActivateBonesCostMod`, `OnActivateEnergyCostMod`, `OnActivateBloodCostMod`, or `OnActivateHealthCostMod`, you can make the ability's activation cost increase after it has been activated.
```c#
public class ActivateRepulsive : ExtendedActivatedAbilityBehaviour
{
    public static Ability abiliy;
    public override Ability Ability => ability;
    
    public override int StartingBonesCost => 2;
    public override int OnActivateBonesCostMod => 1;
    
    public override IEnumerator Activate()
    {
        yield return this.Effect();
    }
}
```
You can keep changing these modifier fields as well, if you want the cost to increase exponentially.

```c#
public override IEnumerator PostActivate();
{
    OnActivateBonesCostMod += 1;
}
```
You have basically no limits on how or when you can change the activation cost.

```c#
public override IEnumerator OnUpkeep(bool playerUpkeep)
{
    bonesCostMod -= 1;
}
```
This will reduce the Bones activation cost by 1 on upkeep.

Note that `bonesCostMod` was used here instead of `OnActivateBonesCostMod`; The `OnActivate...` fields are used for changing the cost every activation, while the `...CostMod` fields are used for everything else.
Importantly, the `...CostMod` fields keep track of the current cost modifier.

```c#
bonesCostMod = 0;
```
This resets the current Bones cost modifier.

An additional note to make is that you're not limited to only modifying a single cost; you can increase any cost you want, even those that aren't initially required for activation.

### Keeping Track of It All
With the ability to modify a card's activation cost, the question of how to keep track of the new costs comes up.
While it's entirely possible you have an incredible memory and can just hoof it from there, the API provides a simpler way for you to keep track of it all by updating the Rulebook description of your ability.

When right-clicking the ability icon of a card, the API will grab the current activation costs and display them.
This is unique to each card, so don't worry about keeping track of multiple activation costs.

To tell the API what part of the Rulebook description should be modified, you must use `[sigilcost:X]` where X is the initial activation cost.
```c#
string rulebookDescription = "Pay [sigilcost:1 Bone, 1 Energy] to do a thing, then increase its activation cost by 1 Energy."

AbilityManager.New(pluginGuid, rulebookName, rulebookDescription, typeof(T), "artpath.png");
```

### Triggering `OnResolveOnBoard`
In Act 2, upon playing a card with an activated ability you will trigger a tutorial explaining how they work.
In order to ensure this code runs, you are prevented from overriding `OnResolveOnBoard`, both in the vanilla behaviour and in this extended version.

Worry not however, for there is a workaround: the new virtual methods `RespondsToPostResolveOnBoard()` and `OnPostResolveOnBoard()` can be overridden instead to the same effect.

```c#
public override IEnumerator RespondsToPostResolveOnBoard()
{
    return true;
}

public override IEnumerator OnPostResolveOnBoard()
{
    // put your code here
}
```

### Customising Sigil Colours
With the most recent API update, you may have noticed that activated abilities outside Act 2 change colour when you hover over them and click them.
This was actually always intended behaviour that was only recently fixed, but it does open up a new avenue for niche customisation:
custom colours!

Activated ability icons are handled by the community patches's `ActivatedAbilityIconInteractable` class.

Within this class, there are two events you can add code hooks to in order to modify the colours of activated abilities' sigils.
These work identically to the event hooks used by the `AbilityManager` and `CardManager`, so if you've read the articles on making abilities and cards, you should be familiar with how this works.

**`ModifyOnEnterColour`:** Modifies the colour of the icon when the cursor hovers over it.

**`ModifyOnSelectColour`:** Modifies the colour of the icon when the player clicks on it.

Important to note: the colours used for the 'enter' and 'select' actions are Lerped with the icon's original colour, meaning the final colour won't be identical to your custom value.
This is to account for the ability's `AbilityInfo.colorOverride` field, which you can also use if you don't want or need to define specific custom colours.