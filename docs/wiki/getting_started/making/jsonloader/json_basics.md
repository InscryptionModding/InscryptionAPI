# Basics of JSON

To use JSONLoader properly, you'll need knowledge of the `JSON` file format.
Some basic information: `JSON` stands for `JavaScript Object Notation` (not to be confused with Java).
It's scripting language that, in our case, can be best thought of as a specially formatted text file.
This is the language that JSONLoader uses, and is what you'll be writing your files in.
Before we can dig into that however, we need to introduce you to `JSON Syntax`.

## Your First JSON File

To get started, create a new JSON file.
Depending on your platform, this can be done by creating a text file then changing the file extension to `.json`.
Now open it in your text editor of preference and add a pair of curly braces: `{}`.
This will mark the file as being written in JSON, allowing programs to read it correctly.

The curly braces are what tells the reader that the contents within the `{}` are an `Object`.
To be precise the opening `{` opens the `Object`, and the closing `}` closes the object. 

**EVERY CURLY BRACE NEEDS AN OPENING AND CLOSING BRACE**

If you leave a hanging opening or closing brace, the JSON will be malformed and won't be read correctly.

The text fields you will add inside the braces are called `Properties`, and they define the data the `Object` holds.
You can think of `Properties` as defining what each piece of the `Object` is meant to do.
A `Property` consists of a `Key` and a `Value`. The `Key` will always have the same syntax.
The `Value` will change syntax based on the `Property`'s `Type`. For example, a `String` and a `Boolean` will have different ways of defining its `Value`'s syntax, and by extension, what the `Value` of the `Property Key` can be.

You can open a `Key` the same way you would an `Object`, except with a `Key` you use a pair of quotation marks (`""`). What goes within the quotation marks are the `Property Key` in plaintext.
When working with `JSON`, the `Schema` associated with the `JSON` will define what goes in the `Key`.
A `Schema` is basically a set of rules that extend the rules of how a given `Property` can be defined, and can also be used to see what kind of `Value` is expected to go alongside a given `Property Key`.

*Note: `Property Key`'s are case-sensitive.
When defining one, ensure the casing matches the original `Key` found with the `Schema`.*

Now there's a plethora of things you can add into this newly created `Object`.
Open up your braces to look like the following code block; make sure there's a tab's worth of spacing in the middle.
You won't be penalized if you don't, but it make the file easier to read.
Within these braces is where we will be putting our `Properties`.

```json
{

}
```

The following subsections will go over each `Property Type` that we can use when making a `JSON`.
It will go over both what the rules of the `Property Type` are, and what it be used for.

### String

### Integer

### Boolean

### Array

### Object

### Null