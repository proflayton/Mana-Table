# Read before targeting

The player reported that clicking a legal card during targeting committed the
choice before they could read it. They requested **click to read, then Target**.

Arena's [Forgotten Realms digital notes](https://magic.wizards.com/en/news/mtg-arena/mtg-arena-digital-release-notes-adventures-forgotten-realms-2021-07)
document right-click inspection of venture cards and cycling their dungeon
faces before entering a dungeon. This establishes a separate, noncommitting
reading gesture; it does not establish Arena's exact targeting gesture. Mana
Table adapts that separation to the player's requested left click and its
existing enlarged, upright card reader. The extra Target click is intentional.

The journey is:

1. Intent: read a visible card before choosing the current spell/ability's target.
2. Source: the current required target prompt and its engine-reported source.
3. Gesture: click the physical card; its full reader opens beside the table.
4. Reading sends no game command. Escape closes the reader without canceling
   the prompt. An unchanged observation retains the reader.
5. A currently legal card offers Target beneath its enlarged face. Clicking it
   submits that current occurrence's engine key and current decision scope.
   A selected target instead offers Deselect; existing multi-target confirmation
   and player-target gestures retain their engine-defined behavior.
6. A blocked card remains readable, with the current engine restriction and
   public granting source. It offers no Target action. Lost face visibility
   closes the reader and removes its actions.

This is scoped to card targeting. It does not turn combat assignments or payment
into a second targeting interface. Right-click continues to inspect without
committing. No wire protocol or stored preference changes are required.

Review uses the existing four-seat target-restriction scene at 1000×740 and
1540×980, with real card art, plus pointer checks through the production
application. Authored projected state is not a real-rules simulation. Human
acceptance of the final candidate remains pending.
