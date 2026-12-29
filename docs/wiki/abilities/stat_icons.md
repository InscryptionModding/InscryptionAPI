# Stat Icons
Stat icons are unique abilities that apply specifically to a card's Health and/or Attack stats.

Stat icons require an instance of `StatIconInfo` that contains the information about the ability, but they also require you to write your own class that inherits from `VariableStatBehaviour` and describes how the ability functions.

When you implement a variable stat behavior, you need to implement the abstract method `GetStateValues`. This method returns an array of integers: the value at index 0 is the variable attack power, and the value at index 1 is the variable health.

Here is an example from the base game:

```c#
public class BellProximity : VariableStatBehaviour
{
    protected override SpecialStatIcon IconType => SpecialStatIcon.Bell;

    protected override int[] GetStatValues()
    {
        int num = BoardManager.Instance.PlayerSlotsCopy.Count - base.PlayableCard.Slot.Index;
        int[] array = new int[2];
        array[0] = num;
        return array;
    }
}
```

NOTE: you need to be very careful about how complicated the logic is in `GetStatValues`. This will be called *every frame!!* If you're not careful, you could bog the game down substantially.

## Special Triggered Abilities
Special triggered abilities are a lot like regular abilities; however, they are 'invisible' to the player (that is, they do not have icons or rulebook entries).
As such, the API for these is very simple.
You simply need to provide your plugin guid, the name of the ability, and the type implementing the ability, and you will be given back a wrapper containing the ID of your newly created special triggered ability.

Special triggered abilities inherit from `DiskCardGame.SpecialCardBehaviour`.

```c#
public readonly static SpecialTriggeredAbility MyAbilityID = SpecialTriggeredAbilityManager.Add(MyPlugin.guid, "Special Ability", typeof(MySpecialTriggeredAbility)).Id;
```

And now `MyAbilityID` can be added to `CardInfo` objects.

Special abilities are programmed the same as regular abilities, except they do not have a metadata object associated with them (because they are not described or documented for the player) and they inherit from `SpecialCardBehaviour` instead of `AbilityBehaviour`.

Here is an example from the base game:

```c#
public class TrapSpawner : SpecialCardBehaviour
{
    public override bool RespondsToDie(bool wasSacrifice, PlayableCard killer) => base.PlayableCard.OnBoard;

    public override IEnumerator OnDie(bool wasSacrifice, PlayableCard killer)
    {
        yield return new WaitForSeconds(0.35f);
        yield return BoardManager.Instance.CreateCardInSlot(CardLoader.GetCardByName("Trap"), base.PlayableCard.Slot, 0.1f, true);
        yield return new WaitForSeconds(0.35f);
        yield break;
    }
}
```

Note how the code uses `base.PlayableCard` instead of `base.Card`.
Keep this in mind when making special abilities.