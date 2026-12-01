# Gitrog land-engine audit

The reported 0.2.516 game sacrificed The Gitrog Monster to its own upkeep on
turn 23. The saved 100-card Commander list matches the revealed cards in that
game. Its complete private list and decision logs remain local test evidence.
This audit separates wrong rules/decision facts from strategic limitations.

| Finding | Evidence and correction |
| --- | --- |
| Resolving nonmana payment lost its owner | A real Forge upkeep published the land payment as `selectionIsCost: false`, with unknown effect intent. The ordinary policy could cancel that choice. Resolution payments now retain their actual cost part, payer, ability and remaining bill in the shared payment context until the callback completes or cancels. |
| Simultaneous extra-land grants collided | Gitrog and Icetill Explorer entering together allowed only two land plays. Grants were keyed only by timestamp. Finite and unlimited grants now include the granting static ability's identity, including removal. |
| Utility-land opportunity cost is incomplete | In a completed full-list sample with Ashaya active, the policy preserved creature lands but chose a utility land over available basics on one upkeep. Its generic land valuation does not price every activated ability or future recursion interaction. This is a strategy limitation, not proof that every such sacrifice is wrong. No named-card valuation exception is added. |

The corrected upkeep path has real rules tests for one land, several lands,
explicit cancellation and no legal land. The actual native policy also pays
one/several-land upkeeps and continues correctly when no land exists. These
three goldens run in the existing release evaluation.
Actual sacrifice/destruction controls also remove one finite grant while the
other remains, and remove two simultaneous unlimited grants independently.

The recursion regression pays Gitrog's upkeep, then replays the graveyard land
through Icetill Explorer. Each play mills one land, produces one Gitrog draw,
updates Elven Chorus's exact library-top occurrence and preserves the opponent's
hidden library. The real three-land limit ends the sequence. Existing actual
MDFC, alternate-face inspection, visible-Hydra milling and play-access regressions
remain part of the audit checks.

An ordinary-policy four-player sample imported the full list and reached a
natural result at turn 36: 655 accepted commands, four developed seats and
3,360 same-revision public projection comparisons. It exercised actual Six,
Ashaya, Lumra and Gitrog play, including three paid Gitrog upkeeps while Ashaya
made creatures legal land-payment candidates. Gitrog eventually died in combat,
rather than being declined during upkeep. Forge randomness was not seeded.
This is one completed sample, not a win-rate or whole-deck strategy qualification.
Unobserved optional, saga, class-level and recursion branches remain coverage
gaps; a finish does not convert them into passes.

Run the focused native audit against a locally built production dependency and
its matching private fixture launcher:

```text
dotnet <harness>/Mana.Table.Tests.dll --audit-gitrog-deck --engine-resources <engine-directory> --engine-jar <forge-engine-fixtures.jar> --production-engine-jar <forge-engine.jar> --profile <fresh-private-profile> --deck-file <private-Commander-list.txt>
```

Omit `--deck-file` for only the three controlled upkeep proofs. The optional
full-list sample retains a natural outcome, explicit failure or inconclusive
cutoff; it never fabricates a completed game. Runtime hashes are retained, and
local source/resources without a CI source receipt remain explicitly unbound.
The supplied list and all private observations stay out of published artifacts.

Human review is pending for the corrected upkeep and recurring-land journeys;
this change adds no controls or visual arrangement.
