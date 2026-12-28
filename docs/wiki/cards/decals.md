# Decals
You probably recognise decals in the vanilla game: the stitched on merged cards from the Mycologist, the bloodstains on the Great White, or the goostains from card copies created by Goobert.
These textures cover the entire card during rendering, allowing you to apply overlays or other static visual effects to your cards.
Decals are also used in a couple places as a sort of extended portrait; namely, the Long Elk.

In short, there are many ways decals can be utilised to better realise your cards' visuals.
Decal textures are `125 x 190` in size, and loading is the same as loading any other texture using the API.
The main hurdle is learning how to apply them.

## Using Decals
To register a texture as something the game will recognise as a decal, you need to create a new resource within the game's `ResourceBank`.
Fortunately, the API's `ResourceBankManager` makes this process a lot simpler.

```csharp
Texture2D decal = TextureHelper.GetImageAsTexture("decal.png");
ResourceData data = ResourceBankManager.AddDecal("MyPluginGUID", "decal_example", decal);
```

This will create a new `ResourceData` object and add it to the `ResourceBank`.
To add the decal to a card, simply add a `CardModificationInfo` object to the card and pass in the name of your resource.

```csharp
// adding an innate decal similar to The Smoke cards
CardInfo cardInfo = CardManager.New(...);
CardModificationInfo mod = new CardModificationInfo();
mod.DecalIds.Add("decal_example");
cardInfo.Mods.Add(mod);

// ...

CardInfo cardInDeck;
CardModificationInfo modForCard = new CardModificationInfo();
modForCard.DecalIds.Add("decal_example");
// modifying a card in the player's deck to have a decal, similar to Goobert's copied cards
RunState.Run.playerDeck.ModifyCard(cardInfo, modForCard);

// you can also add temporary decals to PlayableCard instances in-battle
// these decals will not persist after battle
base.Card.AddTemporaryMod(mod);
```
### Decals in Act 2
Act 2 is always the odd one out when it comes to modding;
its unique style and implementation means many of the usable, vanilla features in the other acts are incompatible.
Decals are one of these unfortunate victims, but not to worry!
With the help of the API, custom decals can be made compatible with Act 2 cards.

To do so, you must first register your custom decal with the API's `PixelCardManager` using its `AddGBCDecal` method.
Once this is done, you simply need to add your pixel decal to your card as you would any other decal and it will appear!

### Using Vanilla Decals
If you want to use vanilla decals, the `ResourceBankManager`'s got your back.

`ResourceBankManager.GetVanillaDecal` will retrieve the vanilla decal associated with the given enumeration value.
These values are identical to the names of vanilla decals, you don't need to worry about memorising all 20+ of them!

```csharp
// get the decal for stitches - used on merged cards
ResourceBankManager.GetVanillaDecal(VanillaDecal.Stitches)
```