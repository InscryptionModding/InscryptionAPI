# Setting Up

To begin, we need to get some initial setup for the JSONLoader environment out of the way.
The sections on this page, shown under `IN THIS ARTICLE` on the right hand side of the screen, will focuse on how to set up JSONLoader's environment.
Why?
We want to reduce the frictions you may run into when working with JSONLoader before you run into them yourself.
If you already have the environment you will be using setup, than feel free to skip ahead to the next article.

## What Do I Need?

First off you will need a text editor program of some variety.
A basic notepad app can do the trick.
However, if you want an easy-to use program with some more oomph and support for JSON and CSV files, we recommend grabbing either [Visual Studio Code](https://code.visualstudio.com/download) or [Visual Studio Code Insiders](https://code.visualstudio.com/insiders).
There are also a plethora of other text editors that could work too, such as [Notepad++](https://notepad-plus-plus.org/downloads/), or [Atom](https://atom-editor.cc/).

Once you've got the given editor you want to use installed, proceed to the next section.

## File Explorer Setup for Windows

If you're not a `Windows` user, skip this section.
Otherwise, follow closely as we want to ensure that the file extensions of the files you're making are correct.
The following steps will help you to enable File Explorer to show extensions of your files.

1. First things first, you'll want to open your File Explorer.
You can do this by pressing the `Windows` key, than searching for `File Explorer`, and lastly pressing `Open`.

2. Below the `Navbar` at the top of the window, press the button that looks like `...` or `three dots vertically centered and in a row`.

3. After having pressed the button, click on `Options` from the popup menu.

4. Once you're in the menu, three tabs will be present at the top of the pop up.
You will want to press the one labeled `View`.

5. Under `Advanced Settings` toggle the following setting off: `Hide extensions for known file types`; and toggle this setting on: `Show hidden files, folders, and drives`.
This one is less needed, but it may come in handy when looking for your `AppData` folder if it ever becomes needed.

6. Now press `Apply to Folders` followed by `OK`.

With that, we are now set to proceed to the next section!
If you ever find yourself unable to view your file extensions, just follow the above steps to fix it.

___

## Fetching the Relevant Paths

Next up we'll want to grab a few paths to use as a quick reference.
If you ever need them you can also come back here for where they are as well.
Namely, we'll need to navigate to your game or profile's `plugins` folder a lot during development of your JSON/CSV Packs.

### Manual Installations

If you're modding the game manually, first off refer to [Playing With Mods](../../playing/index.md) for how to set up the basics.

1. Navigate to Inscryption's local install folder:
    * For XBOX Gamepass, the path is roughly `C:\XboxGames\Inscryption\Content`; the drive may differ based on where you installed it to.
    * For Steam, navigate to where Steam is installed, than follow this path: `\steamapps\common\Inscryption`.
2. The `plugins` folder can be found in the `BepInEx` folder.
3. Now store the full path to this folder somewhere you can easily reference.

### Mod Manager Installations

For mod managers, we'll need to navigate through the UI of the mod manager to find the folder we'll need.
Specific instructions on how to locate this for each mod manager can be found below.

#### R2ModMan and Thunderstore Mod Manager

For R2ModMan and Thunderstore Mod Manager, the process is as follows:

1. Navigate to `Settings`. 
2. Under `Settings`, find `Directories` in the table of contents, than click it.
3. Find `Profile Folder`, then press `Browse`. File Explorer (or an equivalent) should now be open.
4. The `plugins` folder can be found in the `BepInEx` folder.
5. Now store the full path to this folder somewhere you can easily reference.

#### Gale Mod Manager

For Gale the process is as follows:

1. Click `File` in the `Navbar`, then click on `Open Profile Folder`. File Explorer (or an equivalent) should be open.
2. The `plugins` folder can be found in the `BepInEx` folder.
3. Now store the full path to this folder somewhere you can easily reference.

## Adding the JSON/CSV Loader File Extensions to the Context Menu on Windows 11

If you're not on `Windows 11`, unfortunately this won't be able to apply to you, but if you find anything similar for your OS we could include, feel free to let us know that way we can add it. Anyways, the following is a `Registry File` that you can use to add the File Type's needed for JSON/CSV Loader directly in your `New File` under the `Windows Context Menu`.

So first of all you're going to want to create a new file, namely a text file. You can use Notepad or one of the aforementioned text editors for JSON Editing to do this. Once you're in the new file, you'll want to paste the following into it. You can copy it by pressing the `Clipboard` icon in the top right corner of the code box. Note you don't need to have [Visual Studio Code](https://code.visualstudio.com/download) to use this, that's namely there for the purpose of giving you pretty icons for the filetypes.

```ini
Windows Registry Editor Version 5.00

[HKEY_CLASSES_ROOT\.md]
@="markdownfile"

[HKEY_CLASSES_ROOT\.md\ShellNew]
"NullFile"=""

[HKEY_CLASSES_ROOT\markdownfile]
@="Markdown Document"

[HKEY_CLASSES_ROOT\markdownfile\DefaultIcon]
@="\"C:\\Users\\Chaos\\AppData\\Local\\Programs\\Microsoft VSCode\\a44adf7f53\\resources\\app\\resources\\win32\\markdown.ico\""

[HKEY_CLASSES_ROOT\.json]
@="jsonfile"

[HKEY_CLASSES_ROOT\.json\ShellNew]
"NullFile"=""

[HKEY_CLASSES_ROOT\jsonfile]
@="JSON File"

[HKEY_CLASSES_ROOT\jsonfile\DefaultIcon]
@="\"C:\\Users\\Chaos\\AppData\\Local\\Programs\\Microsoft VSCode\\a44adf7f53\\resources\\app\\resources\\win32\\json.ico\""

[HKEY_CLASSES_ROOT\.jldr]
@="jldrfile"

[HKEY_CLASSES_ROOT\.jldr\ShellNew]
"NullFile"=""

[HKEY_CLASSES_ROOT\jldrfile]
@="JSONLoader File"

[HKEY_CLASSES_ROOT\jldrfile\DefaultIcon]
@="\"C:\\Users\\Chaos\\AppData\\Local\\Programs\\Microsoft VSCode\\a44adf7f53\\resources\\app\\resources\\win32\\json.ico\""

[HKEY_CLASSES_ROOT\.jldr2]
@="jldr2file"

[HKEY_CLASSES_ROOT\.jldr2\ShellNew]
"NullFile"=""

[HKEY_CLASSES_ROOT\jldr2file]
@="JSONLoader2 File"

[HKEY_CLASSES_ROOT\jldr2file\DefaultIcon]
@="\"C:\\Users\\Chaos\\AppData\\Local\\Programs\\Microsoft VSCode\\a44adf7f53\\resources\\app\\resources\\win32\\json.ico\""

[HKEY_CLASSES_ROOT\.jldr3]
@="jldr3file"

[HKEY_CLASSES_ROOT\.jldr3\ShellNew]
"NullFile"=""

[HKEY_CLASSES_ROOT\jldr3file]
@="JSONLoader3 File"

[HKEY_CLASSES_ROOT\jldr3file\DefaultIcon]
@="\"C:\\Users\\Chaos\\AppData\\Local\\Programs\\Microsoft VSCode\\a44adf7f53\\resources\\app\\resources\\win32\\json.ico\""

[HKEY_CLASSES_ROOT\.csv]
@="csvfile"

[HKEY_CLASSES_ROOT\.csv\ShellNew]
"NullFile"=""

[HKEY_CLASSES_ROOT\csvfile]
@="CSV File"

[HKEY_CLASSES_ROOT\csvfile\DefaultIcon]
@="\"C:\\Users\\Chaos\\AppData\\Local\\Programs\\Microsoft VSCode\\a44adf7f53\\resources\\app\\resources\\win32\\html.ico\""
```

Once you have that pasted into the new file, you'll want to save it as a `.reg` file, you can also rename it to have the `.reg` extension as well. The files name itself does not matter. Once you have it saved as a `.reg` file all you need to do now is run it. Which you can either do via right-click, or by double-clicking the file. For it to apply you'll want to restart your Windows Explorer via Task Manager.

Now you should see the following File Type's appear when you go to make a new file: `Markdown File`, `CSV File`, `JSONLoader File`, `JSONLoader2 File`, `JSONLoader3 File`, and `JSON File`. The `JSONLoader(X) File` will be what you care about for current JSONLoader, namely the `JSONLoader2 File` for Stable, the rest are applicable for Nightly (including CSV). 

The `Markdown File` is included in this for the purposes of making your packages `README`, `CHANGELOG` and any other documentation you'd want to include. Your Package will be addressed in a later section of the Wiki. But for now, just note that you have it now.

___

Alright, now that we have the environment setup, press `Next` to proceed into the [Basics of JSON](json_basics.md).