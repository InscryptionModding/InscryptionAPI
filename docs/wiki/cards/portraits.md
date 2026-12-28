## API Portraits
In Inscryption, there are some situations where a card's portrait is changed.
`SteelTrap`, for example, changes the base card's portrait to the 'closed trap' portrait, and Mud Turtle switches its portrait upon losing its shield.
However, these cases are very limited; `SteelTrap` changes *all* cards to the closed trap portrait, even if it's not on the vanilla trap card;
and only Mud Turtle can change its portrait upon losing its shield.

So the API changes this. Each added CardInfo can now be assigned custom sprites specific to the effects of `SteelTrap` and losing a shield, using `SetSteelTrapPortrait()` and `SetBrokenShieldPortrait()` respectively.
These are stored separately from a card's base portrait and alternate portrait, giving you greater freedom in what cards you can make.

| Name                   | Description                                                                             | Setter Methods                                                                         |
| ---------------------- | --------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------- |
| `PixelAlternatePortrait` | The portrait used when calling `SwitchToAlternatePortrait` in Act 2.                      | `SetPixelAlternatePortrait`                                                              |
| `SteelTrapPortrait`      | The portrait used when the Steel Trap sigil activates.                                  | `SetSteelTrapPortrait`, `SetEmissiveSteelTrapPortrait`, `SetPixelSteelTrapPortrait`          |
| `BrokenShieldPortrait`   | The portrait used when this card has lost all of its shields.                           | `SetBrokenShieldPortrait`, `SetEmissiveBrokenShieldPortrait`, `SetPixelBrokenShieldPortrait` |
| `SacrificablePortrait`   | The portrait used when this card is on the board and the player is choosing sacrifices. | `SetSacrificablePortrait`, `SetEmissiveSacrificablePortrait`, `SetPixelSacrificablePortrait` |
