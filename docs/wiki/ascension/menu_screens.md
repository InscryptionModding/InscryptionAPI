# Adding Custom Screens to Kaycee's Mod

This API supports adding new screens to Kaycee's Mod that execute before a run starts. New screens can use the `AscensionScreenSort` attribute to influence their sort order. Custom screens will execute in the following order:

1. Starter Decks
2. Select Challenges
3. Custom Screens
    1. Requires Start
    2. Prefers Start
    3. No Preference (default)
    4. Prefers End
    5. Requires End
4. Start Run

To create a custom screen, you need to write a special screen behavior class that inherits from `AscensionRunSetupScreenBase` (which in turn inherits from `MonoBehavior`). You will be required to override the following:

- `headerText`: The displayed title on the screen
- `showCardDisplayer`: Set this to return true if you want the panel on your screen that shows card information
- `showCardPanel`: Set this to return true if you want the scrollable panel on your screen that shows selectable cards

There is also a virtual method called `InitializeScreen` which you should use to build the content of your screen.

In general, you are responsible for doing all the hard work of building your screen. However, all the boilerplate content is built for you. You will automatically be given the continue and back buttons, the header (which shows the current challenge level), the footer (which displays changes as the challenge level changes), and the title of your screen. You can also optionally be given a scrollable card selection panel and card information displayer panel if you need them (using the properties shown above).

Once you've written the custom screen class, you need to register it with `AscensionScreenManager` like so:

```c#
AscensionScreenManager.RegisterScreen<MyCustomScreen>();
```