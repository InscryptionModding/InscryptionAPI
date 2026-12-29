# Card Appearance Behaviours
Card Appearance Behaviours are special classes that modify a card's appearance in-game.
They can be built into a `CardInfo`, or added to a card mid-game.

Appearance behaviours are implemented similarly to special abilities (for more information on those, see [here](ability_management.md#special-triggered-abilities)).

```c#
public readonly static CardAppearanceBehaviour.Appearance MyAppearanceID = CardAppearanceBehaviourManager.Add(MyPlugin.guid, "Special Appearance", typeof(MyAppearanceBehaviour)).Id;
```

Appearance behaviours implement the `CardAppearanceBehaviour` class.
There is an abstract method called `ApplyAppearance` that you must implement - this where you'll override the default appearance of the card.
There are also three other virtual methods: `ResetAppearance`, `OnCardAddedToDeck`, and `OnPreRenderCard` that give other hooks for changing the card's appearance.

Here is an example from the base game; this forces a card to always have a red emission enabled:
```c#
public class RedEmission : CardAppearanceBehaviour
{
    public override void ApplyAppearance()
    {
        base.Card.RenderInfo.forceEmissivePortrait = true;
        base.Card.StatsLayer.SetEmissionColor(GameColors.Instance.glowRed);
    }

    public override void ResetAppearance()
    {
        base.Card.RenderInfo.forceEmissivePortrait = false;
        // reset to the default Act 1 emission colour
        base.Card.StatsLayer.SetEmissionColor(GameColors.Instance.glowSeafoam);
    }
}
```

## Pixel Appearance Behaviours
One limitation of `CardAppearanceBehaviour`s is that they don't work in Act 2.
With the API's `PixelAppearanceBehaviour` class, this issue is resolved.

This custom class functions identically as `CardAppearanceBehaviour`, with added functionality for Act 2.
This means that, if you want your custom appearance to work across all Acts, you can just use `PixelAppearanceBehaviour` as an all-in-one solution.

Customising your custom appearance in Act 2 is done by overriding the following methods in the `PixelAppearanceBehaviour` class:

**`virtual Sprite PixelAppearance`:** Adds the returned Sprite to the card, functioning as a decal. See the article on [Decals](decals.md) for more information.

**`virtual Sprite OverridePixelPortrait`:** Overrides the card's portrait with the returned Sprite.

**`virtual Sprite OverrideBackground`:** Overrides the card's background with the returned Sprite.

**`virtual Sprite OverrideQueuedBackground`:** Overrides the card's background when it's in the opponent's queue with the returned Sprite.

An example is provided below:
```csharp
public class BonelessCardBackground : PixelAppearanceBehaviour {
    public override void ApplyAppearance() {
        // used for cards outside Act 2; replaces the background texture used
        base.Card.RenderInfo.baseTextureOverride = TextureHelper.GetImageAsTexture("boneless_background.png");
    }
    public override Sprite OverrideBackground() {
        // used for cards in Act 2; does the same as above
        return TextureHelper.GetImageAsSprite("boneless_background_pixel.png", TextureHelper.SpriteType.PixelDecal);
    }
}
```