# Other Features
This section deals with various other features added by the API that either don't fit neatly into the other categories, or aren't covered in much detail.

Below you'll find some small features that aren't worth having their own separate article on.

## Negative Direct Damage
With the API, it is now possible to make cards deal damage to their owner.
This is done by reducing the value of `CombatPhaseManager.DamageDealtThisPhase` so it becomes negative.
This will cause the current player to lose life at the end of combat.

It's also possible to deal negative damage to the opposing side; this will have the same effect.

## Vanilla Shield Stacking
With the introduction of the ShieldManager, the Nano Armour (Armoured) sigil can now stack, providing multiple shields.

To minimise inteference with the vanilla game, some interactions have been altered as well;
certain vanilla items and sigils that reset shields will now add an additional shield instead, provided a given card doesn't already have a shield.

