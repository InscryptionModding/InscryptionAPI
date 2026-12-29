# Custom Triggers

To give modders finer control over when abilities activate, the API adds a large number of custom triggers that you can add to your abilities or other trigger receivers via interfaces.

It also adds a new class: `ExtendedAbilityBehaviour`, which has several of these interfaces already implemented.

For comprehensive information on all custom triggers added by the API, refer to the documentation. If you want to understand the order all these triggers are called, look at the article on trigger order [here](../resources/trigger_priority.md).

## Passive Stat Buffs
Stat icons are a unique type of ability that modify a card's attack or health. Ants are the quintessential example of stat icons in use, and with the API you can add your very own.

To do this, implement the `IPassiveAttackBuff` or `IPassiveHealthBuff` and implement the required methods. `GetPassiveAttackBuff(PlayableCard target)` or `GetPassiveAttackBuff(PlayableCard target)` are the methods you will use to calculate attack and health buffs respectively.

In battle, the game will iterate across all cards on the board and check whether they should receive the buffs; this is what `target` refers to: the current card being checked, and NOT just the card with the custom sigil.

You will need to write the logic for determining what cards should get the buff, as well as what buff they should receive. For example, if you want the buff to only be given to the card with the custom sigil, you will need to check that `target` equals the base card.

Note: you need to be very careful about how complicated the logic is in `GetPassiveAttackBuffs` and `GetPassiveHealthBuffs`.
These methods will be called *every frame* for *every instance of the ability!!*
If you're not careful, you could bog the game down substantially!

## `TriggerWhenFaceDown`
The API allows you to add custom properties to an ability, using the same methods as for adding custom properties to cards.

The API also allows you to control whether the ability's triggers will activate when the card is face down.
You will need to override `TriggerWhenFaceDown` to return true.

There are also 2 other bools you can override for more control over what triggers should activate: `ShouldTriggerWhenFaceDown`, which controls whether vanilla triggers will activate; and `ShouldTriggerCustomWhenFaceDown`, which control whether custom triggers will activate.

## Modifying What Card Slots to Attack
To do this, you need to override `RespondsToGetOpposingSlots` to return true (like all `RespondsToXXX` overrides, you can make this conditional), and then override `GetOpposingSlots` to return the list of card slots that your ability wants the card to attack.
If you want to override the default slot (the one directly across from the card) instead of adding an additional card slot, you will need to override `RemoveDefaultAttackSlot` to return true.

## Modify What Card Slots Attack
Don't let the similar names confuse you, this is in fact a different section from the above one.
Using the `IGetAttackingSlots` interface, you can modify what card slots will attack each turn.

For example, if you wanted to make a sigil that prevents a card from attacking at all:
```csharp
public class DontAttack : AbilityBehaviour, IGetAttackingSlots
{
    public bool RespondsToGetAttackingSlots(bool playerIsAttacker, List<CardSlot> originalSlots, List<CardSlot> currentSlots)
    {
        return true;
    }
    // returns a list of card slots TO BE ADDED to the list of attacking slots
    public List<CardSlot> GetAttackingSlots(bool playerIsAttacker, List<CardSlot> originalSlots, List<CardSlot> currentSlots)
    {
        // you can modify the currentSlots directly like this
        currentSlots.Remove(base.Card.Slot);

        // if you don't want to add new slots, return new() or null
        return new();
    }

    // used to determine when to trigger this sigil, for when multiple sigils are modifying the attacking slots (e.g., other mods)
    // triggers are sorted from highest to lowest priority
    public int TriggerPriority(bool playerIsAttacker, List<CardSlot> originalSlots)
    {
        // in this example, we don't particularly care if other sigils re-add this slot
        // if we did, we'd return a lower number like -1000 or something
        return 0;
    }
}
```
Importantly, the list of card slots is UNFILTERED, meaning that some card slots may not actually end up in the final list of slots.

The game will automatically remove card slots that are unoccupied, as well as card slots occupied by cards with 0 Power;
if you add any such slots they will be removed.

What this also means is that when checking card slots, you cannot assume that it has a card.
```csharp
public List<CardSlot> GetAttackingSlots(bool playerIsAttacker, List<CardSlot> originalSlots, List<CardSlot> currentSlots)
{
    // this will cause an error
    currentSlots.RemoveAll(slot => slot.Card.HasAbility(Ability.Sharp));

    // this will not
    currentSlots.RemoveAll(slot => slot.Card != null && slot.Card.HasAbility(Ability.Sharp));

    return new();
}

```

## Modify Damage Taken
Using `IModifyDamageTaken`, you can increase or reduce the damage cards take when they're attacked.
Damage cannot go below 0; if it is, the API sets it to 0 after all calculations are done.

```csharp
public class ReduceDamageByOne : AbilityBehaviour, IModifyDamageTaken
{
    public static Ability ability;
    public override Ability Ability => ability;

    public bool RespondsToModifyDamageTaken(PlayableCard target, int damage, PlayableCard attacker, int originalDamage)
    {
        // reduce damage this card takes by 1
        if (base.Card == target && damage > 0)
            return attacker == null;

        return false;
    }

    public int OnModifyDamageTaken(PlayableCard target, int damage, PlayableCard attacker, int originalDamage)
    {
        damage--;
        return damage; // could also return damage - 1 if you want it all on one line
    }

    public int TriggerPriority(PlayableCard target, int damage, PlayableCard attacker) => 0;
}
```