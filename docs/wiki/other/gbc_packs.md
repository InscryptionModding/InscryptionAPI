# GBC Card Packs
In Act 2/GBC, new cards are obtained by opening card packs.
By default, custom cards will appear in these packs according to their assigned Temple (assuming the card's been marked to appear in GBC packs).

As a modder, however, you are allowed further customisation and control over what cards a pack can give you via the API's `GBCPackManager`.

Within this manager is the event `ModifyGBCPacks` that you can add hooks to, similar to the event hooks present in the `CardManager` and `AbilityManager`.
This event gives you access to all possible cards a card can give you, and allows you to modify it further beyond just the vanilla behaviour mentioned above.

Importantly, this event is run AFTER singleton cards are removed from the possible pool, and the pool won't contain any non-GBC cards by itself.
