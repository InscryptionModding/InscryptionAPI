# Dialogue Events

After looking at the example above, you might be wondering *"What's all of that `DialogueId` stuff about? How do I make my own dialogue events?"*. 

I'm gonna explain everything to you in detail now!

## Dialogue Triggers
Talking cards can respond to a variety of game events. If you want your card to respond to a given event, you can override that property and return the ID of your new dialogue event.

Some properties are abstract and *must* be implemented: namely, `OnDrawnDialogueId`, `OnPlayFromHandDialogueId`, `OnAttackedDialogueId`, `OnBecomeSelectablePositiveDialogueId` and  `OnBecomeSelectableNegativeDialogueId`.

And here's a full list of triggers you can override, and a small explanation of each.

**Note**: All of these names end in `DialogueId`, so I've omitted that last part of the name to be concise.

| Trigger                    | Description                                                    |
|----------------------------|----------------------------------------------------------------|
| `OnDrawn`                    | Plays when your card is drawn.                                 |
| `OnPlayFromHand`             | Plays when your card is played.                                |
| `OnAttacked`                 | Plays when your card is attacked.                              |
| `OnBecomeSelectablePositive` | Plays when your card becomes selectable for a positive effect. |
| `OnBecomeSelectableNegative` | Plays when your card becomes selectable for a negative effect. |
| `OnSacrificed`               | Plays when your card is sacrificed.                            |
| `OnSelectedForDeckTrial`     | Plays when your card is selected in the deck trial node.       |
| `OnSelectedForCardMerge`     | Plays before your card receives the sigil in the sigil node.   |
| `OnSelectedForCardRemove`    | Plays when your card is selected for removal.                  |

Additionally, the `OnDrawnSpecialOpponentDialogueIds` dictionary lets you add special dialogue when your card is drawn in a specific boss battle, like this:

```csharp
public override Dictionary<Opponent.Type, string> OnDrawnSpecialOpponentDialogueIds => new Dictionary<Opponent.Type, string>()
{
    { Opponent.Type.ProspectorBoss, "Example_TalkAboutProspector" }
};
```

## Creating a Dialogue Event
You can create your own dialogue events with this API's `DialogueManager.GenerateEvent()` method, like this:

```csharp
DialogueManager.GenerateEvent(
    pluginGUID: Plugin.PluginGuid,
    name: "Example_OnPlayFromHand",
    mainLines: new List<CustomLine>() { "This is a main line." },
    repeatLines: new List<List<CustomLine>>()
    {
         new List<CustomLine>() { "This is a repeat line!" },
         new List<CustomLine>() { "This is another repeat line!" }
    }
);
```

A brief explanation of each parameter:

| Field       | Description                                                                     |
|-------------|---------------------------------------------------------------------------------|
| `pluginGUID`  | Your mod's GUID.                                                                |
| `name`        | The name for your dialogue event; this is what you'll use to refer to it!       |
| `mainLines`   | A set of lines that plays in the very first time this event runs.               |
| `repeatLines` | Multiple sets of lines that are played after the first time this event has run. |

## Dialogue Codes
A really neat feature of Inscryption's dialogue events are dialogue codes. They add a lot of life to dialogue!

The dialogue codes most relevant to talking cards will be explained below. All of these work with talking cards.

## Wait (`[w:]`)
This is by far the dialogue code you'll wanna use the most. It's also the one the game itself uses the most in all of its dialogue.

The `[w:x]` dialogue code adds a pause of x seconds before the rest of a sentence plays.

You can use it like this:
```
"Hello.[w:1] How are you?"
```
In this example, after saying "Hello.", the character waits 1 second before saying "How are you?".

The number of seconds does not have to be an integer. Using `[w:0.2]` to wait only 0.2 seconds is valid, for example, and used often throughout the base game's dialogue.

This being said, I'd advise you not to go below `[w:0.1]`, as I don't know how small the number can go before issues arise. (And there's no point in going below that, anyhow.)

## Color (`[c:]`)
The `[c:]` dialogue code changes the color of a portion of your text.

You can use it like this:
```
"[c:R]This text is red.[c:] This text is not."
```
In this example, the part after `[c:R]` is colored in the color that matches the code `R`, which is the color red, and the part after `[c:]` has the default text color. You can think of this as "switching on" the colorful text mode and then switching it off.

*"But how do I know the codes for each color?"*
Fear not! Here's a comprehensive table of all available colors and their respective codes:

| Code   | Color             |
|--------|-------------------|
| `B`    | Blue              |
| `bB`   | Bright Blue       |
| `bG`   | Bright Gold       |
| `blGr` | Bright Lime Green |
| `bR`   | Bright Red        |
| `brnO` | Brown Orange      |
| `dB`   | Dark Blue         |
| `dlGr` | Dark Lime Green   |
| `dSG`  | Dark Seafoam      |
| `bSG`  | Glow Seafoam      |
| `G`    | Gold              |
| `gray` | Gray              |
| `lGr`  | Lime Green        |
| `O`    | Orange            |
| `R`    | Red               |

(For the record: These are the colors the game has available, built-in. I did not choose them. Yes, it's a very odd selection of colors.)

### Custom Colors
I have added a way to use custom colors with dialogue codes. In place of one of the color codes in the table above, you can instead use a [hex color code](https://htmlcolorcodes.com/color-picker/), and this mod will parse the code into an usable Color for the text.

Here's an example:
```
"You must be... [w:0.4][c:#7f35e6]confused[c:][w:1].",
```
In this example, the word "confused" is colored in the color #7f35e6. Which, if you don't wanna look it up, it's [this color!](https://g.co/kgs/JPHV5v)

Please note that for compatibility reasons, your hex color code **should include the '#'**.

## Making Leshy Talk
The `[leshy:x]` dialogue code makes Leshy say `x`. This color code is very useful for making Leshy and your card talk a bit between each other!

You can use it like this:

```
"We're all doomed.[leshy:Quiet now.][w:2]",
```

In this example, the character says "We're all doomed." and then Leshy says "Quiet now." right after. The text remains on the screen for 2 seconds.

There are a few things to note from that example:

1. You don't need to put quotation marks around the line Leshy is going to say.
2. The "Wait" dialogue code is still usable with Leshy's lines.

## Using Emotions in Dialogue
You can change your character's emotion in their dialogue lines with the dialogue code `[e:x]`, where `x` is the name of an emotion. You can look at the table above for the names of all the available emotions.

This mod adds patches to make the emotion names not case-sensitive, which means the following lines are all equally valid:

```
"[e:Anger]I'm angry."
"[e:anger]I'm angry."
"[e:AnGeR]I'm angry and my keyboard is acting up."
```

If you prefer, you can use the numeric value associated with an emotion instead of its name! This is perfectly valid, for example:

```
"[e:2]I'm angry."
```
