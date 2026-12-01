# Native rules engine foundation

The direction is a new authoritative C# engine based on Wizards' public rules
and official card text. This assembly has no Forge, Java, IPC, renderer or AI
dependency. Only the regression harness references it. It is not selectable in
the shipping game and is not a replacement capable of running existing decks.

## Rules sources

The initial reference is the [Comprehensive Rules effective 6 November 2026](https://media.wizards.com/2026/downloads/MagicCompRules%2020261106.txt),
verified through [Wizards' rules page](https://magic.wizards.com/en/rules) on
30 November 2026. Card implementations must use current official card text;
examples are [Lightning Bolt](https://magic.wizards.com/en/news/feature/mystery-booster-release-notes-2019-11-11)
and [Negate in Wizards' release notes](https://media.wizards.com/2026/downloads/TMT_Release_Notes_eM8Yplm3UV/u17aHk8iV1_EN_MTGTMT_ReleaseNotes_20251001.pdf).
These public documents are specifications, not Arena implementation source.
Each additional rules capability needs its numbered-rule references and behavior
checks. Updating the pinned edition requires reviewing affected rules and tests.

## First implemented slice

`RulesKernel` starts from a prepared main-phase position for two to six players.
The current closed instruction set supports basic-land mana abilities, literal
vanilla creature spells, single-target damage, and countering a noncreature
spell. The tests construct the named examples directly; there is no general
Oracle importer or claim of complete card implementations in all environments.

The kernel covers priority rounds (117), exact payment and casting (601),
immediate mana abilities (605), stack resolution and target rechecking (608),
zone-change incarnations (400.7), the literal lethal-damage/life subset of
state-based actions (704), and concession (104.3a). Empty-stack passes return a
typed step boundary for a future turn-structure coordinator. They do not silently
skip untap, draw, combat or cleanup. These references describe the implemented
slice, not compliance with entire numbered rules sections.

A mana activation retains its controller's priority and restarts the consecutive
pass round (117.3c, 117.4). The regression checks that an earlier pass cannot
resolve a spell after another player takes that intervening action.

One serialized owner admits a move against its revision and commits one immutable
state. An invalid payment or stale object reference changes nothing. Distinct
player, physical card, incarnation and stack identities avoid substituting one
kind of handle for another. Life, mana, costs and damage use arbitrary-precision
integers. Seat views disclose only the viewer's hand and public zones. No local
JSON model translation or optional analysis graph participates in rules admission.

Accepted moves return typed causal events. Presentation can animate those events
without controlling rules execution or delaying priority for every observer.
Recording accepted typed moves permits deterministic in-memory replay from the
same prepared position. Durable replays, random-number ownership, save migration
and network serialization remain future work.

Run the focused checks:

```powershell
dotnet run --project mana-native/Mana.Client.Tests -c Release -- --native-rules-checks
```

The ordinary no-argument client regression suite also runs them in CI.

## Next delivery milestones

1. Complete the turn coordinator, opening hands, draws, cleanup, mana expiration,
   combat and a closed playable card set. Prove complete two- and four-player
   games before connecting a player-facing entry point.
2. Implement explicit suspended choices, trigger ordering/APNAP, state-based
   action stabilization, replacements, prevention, continuous-effect layers,
   and last-known information. Add deterministic reproductions before expanding
   the card catalogue. Unsupported definitions must be refused before admission
   to a playable match.
3. Add Commander setup, command-zone moves/tax/damage, multiplayer departures,
   full Oracle-backed definitions and compatibility with saved deck identities.
   Port existing player-reported interactions as rules examples, rather than
   reusing Forge's card-script language as the new engine specification.
4. Connect native rules to the current game presentation and native AI through
   direct typed interfaces. Derive remote audience messages from the same
   committed model. Optional forecasts, animation, logging and networking must
   not be requirements for a local rules transition.

## MTGA experience requirement

MTGA is the interaction reference, while the Comprehensive Rules own legality.
[Wizards' Arena engine explanation](https://magic.wizards.com/en/news/mtg-arena/on-whiteboards-naps-and-living-breakthrough)
describes the duel scene presenting engine-owned choices on battlefield objects,
buttons and dialogs. Our supplied gameplay feedback requires keeping the board
available while reading a card, choosing targets and entering X. Full Control,
stops, response opportunities and observable spell/trigger movement must be
reviewed as complete journeys against Arena footage, not inferred from protocol
round trips. A multiplayer Commander table needs its own framing adaptation;
Arena's duel arrangement does not establish a four-player layout.

No new UI or human UX approval is claimed by this foundation. The commander-name
experiment was rejected and removed. The compact number/text prompt work remains
separate, with screenshot review required before acceptance.
