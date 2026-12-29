# Dynamic Play Costs
Normally, a card's play costs are constant and unerring.
A card that costs 3 Blood will cost 3 Blood, no ifs, ands, or buts about it.
However, there exist circumstances both in the vanilla game and in modding where this does not hold true.

The immediate example is Act 3's gemify mechanic, where a card's Energy cost can be reduced by 1 when in possession of a blue gem, but it's possible for mods to introduce temporary cost changes during combat via temporary card modifications.

In order to account for these temporary adjustments, the API has introduced new extension methods for correctly calculating the play costs of any given `PlayableCard`.

Like the vanilla getter `PlayableCard.EnergyCost`, you can access these new extensions like so:
- `PlayableCard.BloodCost()`, `PlayableCard.BonesCost()`, `PlayableCard.GemsCost()`

These new methods are used by the API to account for all changes to a card's play cost that can reasonably be expected in a modding environment.

The API will also attempt to link a `CardInfo` to its `PlayableCard` instance, for cases where the game tries checking for the underlying `CardInfo`'s play costs.

___

What does this mean for you?

Unless you're playing with modifying play costs during battle and aren't using Gemify, nothing.

Though that does bring up the question: how does gemify work with play costs other than Energy?

## Expanded Gemify Logic
In order to provide modders with all available options, the API makes some changes to how gemify affects cards' play costs.

Gemify can now affect all of a cards' play costs with the given priority:
- Energy -> Bones -> Gems -> Blood

What this means is, for cards with multiple play costs, gemify will attempt to reduce the Energy cost before reducing the Bones cost, and will attempt reduce Bones before Gems, etc.

### Modifying Gemify Logic
If you want to modify how the API handles cost reduction for gemify, you can patch the methods used to do so, found in the API's `CostProperties` class.
Do note that these methods are effectively called in reverse priority to determine which cost should be reduced. For instance, Blood cost will not be reduced unless there are no other costs on the cost to reduce.

**`ReduceGemifiedBlood`:** Returns true if Mox, Bones, and Energy cannot be reduced.
**`ReduceGemifiedMox`:** Returns true if Bones and Energy cannot be reduced.
**`ReduceGemifiedBones`:** Returns true if Energy cannot be reduced.
**`ReduceGemifiedEnergy`:** Returns true if the card costs Energy.