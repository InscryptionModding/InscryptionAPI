# Talking Cards

This API supports creating new talking cards from scratch, without the need to load up your own Unity prefabs or anything of the sort!

All you have to do is create a class that implements the `ITalkingCard` interface, which contains the following fields:

| Field           | Type                    | Description                                                     |
|-----------------|-------------------------|-----------------------------------------------------------------|
| `CardName`        | `string`                  | The name of an existing card.                                   |
| `Emotions`        | `List<EmotionData>`      | Your talking card's emotions.                                   |
| `FaceInfo`        | `FaceInfo`                | A bit of info about your talking card: blink rate and voice.    |
| `DialogueAbility` | `SpecialTriggeredAbility` | The special ability that controls your talking card's dialogue. |

And after that, all you need to do is register your talking card with the `TalkingCardManager.New<T>()` method as such:
```csharp
TalkingCardManager.New<ExampleClass>();
```

Additionally, as you can see from the last item in the table above, you're gonna need to create a new `SpecialTriggeredAbility` that controls your talking card's dialogue.

Don't worry, I'll explain exactly what you need to do! 

Fortunately for you, this API already supports creating new special abilities. Additionally, you won't have to do all the work: the base game already defines abstract classes you should inherit from when creating a special ability for your talking card:

| Act   | Class To Inherit From |
|-------|-----------------------|
| Act 1 | `PaperTalkingCard`      |
| Act 3 | `DiskTalkingCard`       |

**Additionally**, to make the task of creating Act 1 talking cards even easier for you, I've defined an abstract class that inherits from `PaperTalkingCard`, includes the `ITalkingCard` interface and adds a few small tweaks behind the scenes! It's called `CustomPaperTalkingCard`.

All you have to do is create a class that inherits from `CustomPaperTalkingCard` and implement its abstract fields as such:

```csharp
public class ExampleTalkingCard : CustomPaperTalkingCard
{
    public override string CardName => "example_ExampleCard";
    public override List<EmotionData> Emotions => new List<EmotionData>()
    {
        new EmotionData(emotion: Emotion.Neutral,
            face: "Example_Face.png",
            eyes: ("Example_EyesOpen.png", "Example_EyesClosed.png"),
            mouth: ("Example_MouthOpen.png", "Example_MouthClosed.png"),
            emission: ("Example_EyesOpenEmission.png", "_"))
    };
    public override FaceInfo FaceInfo => new FaceInfo(blinkRate: 1.5f, voiceSoundPitch: 1.1f);
    
    public override SpecialTriggeredAbility DialogueAbility => dialogueAbility;
    
    private SpecialTriggeredAbility dialogueAbility = SpecialTriggeredAbilityManager.Add(
            guid: Plugin.PluginGuid,
            abilityName: "ExampleDialogueAbility",
            behavior: typeof(ExampleTalkingCard)).Id;

    public override string OnDrawnDialogueId => "Example_OnDrawn";

    public override string OnPlayFromHandDialogueId => "Example_OnPlayFromHand";

    public override string OnAttackedDialogueId => "Example_OnAttacked";

    public override string OnBecomeSelectablePositiveDialogueId => "Example_OnSelectedPositive";

    public override string OnBecomeSelectableNegativeDialogueId => "Example_OnSelectedNegative";

    public override Dictionary<Opponent.Type, string> OnDrawnSpecialOpponentDialogueIds => new Dictionary<Opponent.Type, string>();
}
```

And, after that, all you need to do is register your new talking card with the `TalkingCardManager.New<T>()` method as such:

```csharp
TalkingCardManager.New<ExampleTalkingCard>();
```

**Note**: `CustomPaperTalkingCard` can only be used for Act 1 talking cards. If you want to make an Act 3 talking card, you're gonna have to inherit from `DiskTalkingCard` directly!

After looking at the example above, you might be wondering *"What's all of that `DialogueId` stuff about? How do I make my own dialogue events?"*.
Well, check out [this](../dialogue.md) article for more information on all that!

Below I'm going to explain a few important things about talking cards in-depth!

## Emotion Data
The `EmotionData` class is a container for the sprites for one of your character's emotions. It has a constructor that takes Unity Sprites as parameters, and another constructor that takes the path to your image as a string for each image. 

The constructors take the following parameters:

| Parameter | Description                                                             |
|-----------|-------------------------------------------------------------------------|
| `emotion`   | The chosen emotion.                                                     |
| `face`      | A sprite for your character's face.                                     |
| `eyes`      | A pair of sprites for your character's eyes: open and closed.           |
| `mouth`     | A pair of sprites for your character's mouth: open and closed.          |
| `emission`  | A pair of sprites for your character's eyes' emission: open and closed. |

If you ever need to use an empty portrait texture, you can use `TalkingCardManager.EmptyPortrait`!

The string constructor also contains shorthand for an empty texture, if you need it: Just add an "\_" as your string for that given parameter. 

A guide on how to **use emotions** in your card's dialogue can be found [in this section of the Dialouge Events Page](dialouge_events.md#using-emotions-in-dialogue).

## Face Info
The `FaceInfo` class contains a bit of info about your talking card: namely, blink rate, voice pitch, and the sound used for your character's voice in general.

The constructor takes the following parameters:
| Parameter       | Type   | Description                                                 |
|-----------------|--------|-------------------------------------------------------------|
| `blinkRate`       | float  | How often your character blinks.                            |
| `voiceId`         | string | Your character's "voice". Will explain more below.          |
| `voiceSoundPitch` | float  | Your character's voice's pitch.                             |
| `customVoice`     | string | A custom voice for your character. Will be explained below. |

`voiceId` can only be one of these three strings:
1. `female1_voice`
2. `cat_voice`
3. `kobold_voice`

Most talking cards in the game use the first and simply change the pitch.

## Custom Voices
You can add a custom voice to your character instead of using one of the default voices. For that, all you need to is pass the path to your audio file as the `customVoice` parameter.

The supported audio formats are MP3, WAV, OGG and AIFF!

Please use a very short audio file for your voice. Typically, you want only a very short 'vowel' sound for this, since it's going to be played in rapid repetition.

If you pass anything as `customVoice`, then the contents of the `voiceId` parameter will not matter.