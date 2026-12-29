# Stat Text Colours
In Inscryption, the colour of a card's stats may change under certain conditions.
Health text becomes red when a card is damaged, and attack text becomes green when it has been modified by a passive buff sigil like Leader.

In most cases, this is sufficient.
However, you may in your modding experience come upon scenarios where you would want some more control over how a card's stat texts' colours will change.

This can be done through the `CardRenderInfoManager`, which implements two events you can add code hooks to in order to modify the attack and health stat text colours.

```csharp
// adds delegates to the event hooks that modify the attack and health text colours for cards that have a specific appearance behaviour
// this custom appearance makes the card background black, so the text colours are modified to appear more easily
internal static void AddTextOverrides() {
    CardRenderInfoManager.ModifyAttackTextColour += delegate (Color defaultCol, PlayableCard card, bool hasPassiveBuffs) {
        if (card.Info.appearanceBehaviour.Contains(appearance)) {
            // if the card's attack is being modified by passive attack buffs, make it blue
            if (hasPassiveBuffs) {
                return GameColors.Instance.blue;
            }
            // otherwise make it white
            return Color.white;
        }
        return defaultCol;
    };

    CardRenderInfoManager.ModifyHealthTextColour += delegate (Color defaultCol, PlayableCard card, CardRenderInfo renderInfo, bool notInjured) {
        if (renderInfo.baseInfo.appearanceBehaviour.Contains(appearance)) {
            // if the card isn't injured, make the text white - otherwise make it fuschia (appears reddish in Act 1)
            return notInjured ? Color.white : GameColors.Instance.fuschia;
        }
        return defaultCol;
    };
}
```

## Basic Text Colour Changing
If you just want to change a card's base text colours, you can do so very easily by modifying the card's `RenderInfo`.
It's recommended to do this using a `CardAppearanceBehaviour` (check out [this article](../cards/appearances.md) to learn how to make one of those).

```csharp
public class WhiteTextAppearance : CardAppearanceBehaviour {
    public override void ApplyAppearance() {
        // sets the text colour for attack, health, name to white
        // also sets the default ability icon colour to white
        base.Card.RenderInfo.nameTextColor
            = base.Card.RenderInfo.attackTextColor
            = base.Card.RenderInfo.healthTextColor
            = base.Card.RenderInfo.defaultAbilityColor
            = GameColors.Instance.brightNearWhite;
    }
}
```