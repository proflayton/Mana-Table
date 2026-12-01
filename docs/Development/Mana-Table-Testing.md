# Testing Mana Table

## Unassessed optional AI confirmations

The 30 November 2026 report is recorded in the local public match history:
turn 7 of game `0b75e7e1-f9a1-437d-9881-9729917e9e6d`, seat 3's Llanowar
Reborn moved its counter onto seat 0's Nyxborn Unicorn (public records 124–125).
Graft's `MoveCounter` effect is not modeled by the current operation projection;
the C# policy previously accepted an incomplete optional-effect assessment.

`AiDecisionQualityRegression` now checks that unknown, unsupported and missing
optional-trigger descriptions decline, while modeled favorable effects, the
bounded conservative own-benefit fallback, recognized cost confirmations and
required answers keep their existing legal behavior. It runs in the ordinary
client suite and can be isolated with:

```powershell
dotnet <built-tests>/Mana.Client.Tests.dll --ai-decision-quality-checks
```

`OptionalTriggerConfirmationTest` uses a real four-seat game and the actual
graft callback to verify the typed `optionalTrigger` fact and counter outcomes
after declining an opponent's gift or accepting one's own graft. The existing
`PendingOperationProjectionTest` verifies that a commander's replacement choice
is not marked as an optional trigger. These run in ordinary Java API CI.

The counter-transfer policy fixture fails against the previous policy. It is an
authored policy regression, not a complete replay of the archived match. This
conservative fallback does not implement counter-transfer valuation: an
unmodeled beneficial graft may also be declined. Parent context is not proof of
the affirmative branch, and declining an unknown choice is not a guarantee of
the best play. Required choices still receive a legal answer; cost confirmations
and unclassified confirmations keep their separate existing policies. There are
no new UI controls or layout changes.

## Invalid optional stack analysis

`PendingOperationsWireChecks` checks pending graph rejection, per-entry isolation,
current pass authority and continued strict rejection of invalid core snapshots.
`StackAnalysisProtocolProbe` exercises actual child pipes and the production
provider/owned-observation/command path with a contradictory stack description
and a deliberately blocked diagnostic writer. Both run in the normal headless
presentation suite and the focused group:

```powershell
dotnet <built-tests>/Mana.Table.Tests.dll --smoke-headless-presentation --presentation-group pending-operations --profile <fresh-profile>
```

The pre-fix controller-mismatch case reproduces the reported
`ValidateCommitted` exception path. The injected process does not simulate Magic
rules or establish the friend's exact original spell sequence. Existing engine
and natural-game qualification remain separate checks.

## Paid mana filters

`ScalingManaPaymentTest` compares preview and the real human Auto input for
Sungrass Prairie, other fixed-output filter lands and Signets. Cases include
double-colored bills, two/three-filter chains, colorless seed mana, preserving a
required true-colorless unit, a manually floated seed, and an unseeded cycle.
Explicit pool allocation checks reject partial/duplicate bills before spending.
These tests run in ordinary API CI. The initial two-filter Prairie and Signet
cases failed before the fix despite legal funding for `{G}{W}{W}`. The original
`AutoPayExcessManaTest` covers the Lathiel Sol Ring report and its controls. The
shared-source tests also keep better modes on one tapped source; avoiding excess
must not choose its one-mana mode instead of its larger counter-based output.

## Mill card travel

`MillPresentationChecks` runs its public-event checks in `--smoke-presentation`
and its four/six-seat production composition checks in the ordinary
`--smoke-headless-presentation` lane. The `milling` group runs both together:

```powershell
dotnet <built-tests>/Mana.Table.Tests.dll --smoke-headless-presentation --presentation-group milling --profile <fresh-profile>
dotnet <built-tests>/Mana.Table.Tests.dll --capture-mill-animation --size 1000x740 --art-cache <isolated-art-profile> --profile <fresh-capture-profile>
```

Repeat the capture at `1540x980`; add `--reduced-motion` for stationary destination
emphasis. The artwork source caches under `<isolated-art-profile>/art`. Review
the before, travel and settled PNGs and their matching JSON (including missing
artwork, actual elapsed time and painted card/pile poses). Captures use enlarged
text and a hidden, disabled GPU window with synthetic devices; the window PNG
records its real viewport. The fixture authors typed public results and does not
simulate mill rules or establish human acceptance. A hundred-card journal case
checks the bounded launch span while retaining each public card identity.

## Elapsed game-time profile

The source-only `--profile-game-time` route runs four real automated seats using
the production Forge provider, `AiTableHost`, shipping policy and normal
2.4-second host pacing. Each deck contains 99 Plains and Child of Alara, so the
first four turns have land plays but no affordable spells or abilities. It stops
at the first observation of turn five, before policy can consume that turn.

```powershell
dotnet '<built-harness>/Mana.Table.Tests.dll' --profile-game-time --engine-resources '<candidate-package>/engine' --engine-jar '<verified-production.jar>' --profile '<fresh-disposable-profile>'
```

`timing.json` records opening-hand and in-play elapsed seconds separately,
provider/command/control/policy durations and counts, priority/phase transitions,
public event kinds, pacing-blocked time and engine/AI assembly hashes. The
workload requires exactly four land plays and has a fixed 70-second deadline;
cleanup is bounded separately. Use the same production jar, resources, harness
and machine when comparing AI assemblies. Retain both reports. No private card
faces or policy answer payloads are included in the timing report.

The final reusable-harness comparison measured 28.0 seconds before versus 11.2
seconds after the routine-progress correction, from turn one to turn five.
Both reports contain four land plays and identical gameplay command counts;
the production engine hash is the same. An earlier standalone comparison was
25.4 versus 11.0 seconds. These are local samples, not a latency guarantee.
The existing 2.4-second meaningful-play beat remained enabled. Adding `--game-time-unpaced`
is an opt-in diagnostic floor (1.37 seconds with the final harness), not a
shipping preference or a natural-game completion check. Mixed human tables,
network latency and native presentation require their own measurements.

`AiGameTimeRegression` runs in the default client suite and the existing
`--ai-mana-cadence-checks` subset. Its controlled clock catches extra waits for
turns, pregame mulligan counts and anonymous routine draws while retaining the
original meaningful-play deadline. Caused/identified effects, non-draw-step
draws, unpaired movement, unknown events, lost history and legacy metadata keep
the conservative pause. These are correctness regressions; do not turn noisy
wall-clock benchmarks into flaky CI thresholds.

## AI mana tapping with rolling history

`Mana.Client.Tests --ai-mana-cadence-checks` runs the ordinary host and shipping
policy against scoped payment receipts and a controlled clock. The rolling-feed
case failed before the fix: evicting old receipts restarted a 2.4-second beat
between otherwise certified mana tap costs. It now keeps the original beat
through successive source activations, payment and a required number choice,
then starts a new announcement for the actual cast. Retired historical execution
metadata is covered too. Controls retain pauses for real effects, missing
overlap, changed event references and changed current queued sources.

These checks also run in the default client CI inventory. This is controlled
host/policy timing evidence, not a live-network end-to-end speed measurement.
The player's recorded seven-tap Butcher of Malakir payment spanned 14.907 seconds
between first and last tap, with approximately 2.5-second delivery gaps. Journal
delivery times establish that observed wait, not individual engine CPU timings.

## Running attack totals

`CombatPlayerTotalsChecks` runs in the native `match-header` presentation group
and full presentation suite. Its hundred-token fixture splits attacks across
two players, then redirects one token, recalls a defender's entire group and
changes a remaining token's power. At 1000x740 and 1540x980 with 100/130% text,
the actual measured defender captions must update, remain painted and disappear
with combat, without submitting a game command. Existing owner/HUD focus and
overflow-reader checks retain their geometry and interaction guards.

Aggregate controls cover distinct physical token occurrences, unknown power,
negative power, sums beyond an integer, departed defenders and attacks on
planeswalkers/battles. They measure attack strength, not post-block damage.
For authored actual-art review captures, run `--capture-large-table
--capture-view combat-totals --size 1000x740 --art-cache <isolated-cache>
--profile <fresh-profile>` and repeat at 1540x980. The capture uses one hundred
3/3 Saprolings and retains artwork completeness in `combat-player-totals.json`.
Generated profiles, images and private evidence remain outside the repository.
The existing graphics-backed allocation smoke also captures this combat at its
current window size, under `combat-player-totals`, so both CI UI sizes retain the
review images. That lane uses controlled `CardReadingArtFixture` artwork and
marks it explicitly; it needs no remote card downloads. The manual captures
above use actual printing art. `--fixture-art` selects the same offline capture
for a local check. Neither artwork mode supplies a rules or human approval claim.

## Match liveness and bounded recovery

**Source candidate:** `Mana.Client.Tests --gameplay-lifecycle-checks` injects the
same rejected/unknown dispatch, provider timeout, foreign audience and malformed
execution readback through the actual human session and AI host adapters. Shared
core checks cover partial batch acknowledgement, publication exactly once,
retired-owner late facts and a provider cancellation callback which blocks after
the owner has timed out or canceled. These checks run in the default client CI
inventory. They verify infrastructure failure handling; the packaged JVM journeys
below separately establish real rules progress. The release harness overlays the
actual packaged `Mana.Runtime` assembly alongside the policy and adapter assemblies.

`Mana.Client.Tests --match-liveness-checks` runs deterministic monotonic-clock
checks for lost prompts, publication churn, staged progress, simultaneous human
choices, explicit human attention waits, blocked repair providers, stale reads
and late completion fencing. These checks also run in the default client inventory.

`MatchProgressRecoveryTest` removes actual Java adapter publication ownership
while preserving Forge's waiting input. Local/TCP and human/automated cases must
restore a fresh actionable scope without passing priority, changing rules state
or disclosing another seat's prompt. Repeated healthy repair is inert, a queued
command stays consumed, legacy hosts receive no unnegotiated request and capture
failures do not disclose private diagnostics. The Java suite runs in ordinary CI.

The native `--smoke-progress-recovery` journey uses a real packaged JVM with
controlled observation loss around the player and AI ports. It verifies negotiated
IPC repair followed by a fresh owned read, then one legal AI answer; the player
case leaves the real input unanswered. It does not itself delete Java publication
ownership: the Java tests cover that distinct fault. Source-bound
`--smoke-headless-engine` invokes this journey against the production JAR in CI.
A healthy full solo game separately checks that normal progress does not trigger
the guard. Automated results do not establish human approval of recovery text.

The [AI experiment framework](Mana-Table-AI-Experiments-Design.md) separates
behavioral comparisons from release qualification and implements immutable
identity, balanced A/B scheduling, outcome denominators and descriptive analysis.
[Runnable examples](../../mana-native/experiments/README.md) use the built native
harness and Node coordinator. Existing release budgets and gates are unchanged.

Client regressions include the closed registry, preserved default v6 behavior
and experimental attachment ablation; `--ai-experiment-checks` selects them.
The native `ai-experiments` headless group covers exact replay grading,
reservation/artifact boundaries and the natural worker's typed outcome, privacy,
bounded queue and accepted-receipt controls. It also runs in the full headless
inventory. Coordinator, quota, orphan/resume, fixed-denominator, family-weighting
and retained-analysis tests run with the ordinary repository Node test inventory.
These controls include synthetic workers and fixture states; real experiment
results remain separately identified by their actual locks and receipts.

## Upstream card and engine integration checks

**Source candidate:** `AutoPayExcessManaTest` reproduces the payment recorded in
the player's Lathiel game: Radagast reduces Loyal Unicorn to `{1}{W}`, and regular
Auto pay taps a Plains and Sol Ring, leaving `{C}` despite spare one-mana lands.
The real rules-input journey now requires no floating remainder and leaves Sol
Ring untapped using the same two source activations. Controls retain needed
multi-mana production, true colorless requirements, held-color preservation,
tap-damage avoidance and consumable sources. These cases run in ordinary API CI;
the upstream `ComputerUtilManaOrderTest`, filter and sacrifice suites cover the
same shared Forge payment utility. Human review of source choices remains separate.

**Source candidate:** `BundledCardDataImportTest` loads the actual bundled Forge
catalog and imports the frozen public Archidekt deck `28555340` (Homer). Its 79
rows contain 100 cards, including one foil. Every requested name, edition,
collector number and finish must map without substitutions. The committed
fixture keeps only import-relevant public fields; CI does not fetch or modify the
live deck. Separate unavailable-printing and unknown-name controls retain honest
warnings and refusal behavior. Tests stage and apply only in disposable profiles.

`ReplicatorRulesJourneyTest` casts actual Replicators to create both players' Food
tokens, rejects foreign/nontoken targets, pays the activation and observes its
distinct tapped copy. `HomerLandfallJourneyTest` covers two chosen players and a
legal zero-target resolution, counting a multi-type creature once.
`UpstreamCardMechanicsJourneyTest` exercises the changed Station threshold and
actual graveyard Assimilate ownership, control, counters and types. These API
tests use ordinary current inputs and rules resolution; they do not inject live
tokens, counters or outcomes. The existing source-bound headless engine smoke
also checks the formerly missing printings and sticker-sheet catalog identity
through the packaged JVM/resources, then imports a disposable Replicator deck.

`CardCatalogIndexTest` protects printing/foil ordering, distinct face/type/rules
search, Unicode aliases and fresh constructor inputs while normalization reuses
equal raw text within one catalog build. Equal names alone never authorize
reusing different face descriptors. `AiPodSelectionTest` retains its existing
45-second method limits and guest-catalog disclosure checks.

The existing `ExecutionJourneyTest` includes a genuine mandatory landfall loop
and a non-looping control. A rules-driven draw must cancel the prepared addition
before terminal publication without inventing a stack entry or cast announcement.
Run these alongside current-input, cleanup, payment, visibility and certified
Undo regressions, and the upstream sticker/Undo/network tests in their reactors.
Catalog coverage, named rules journeys, native AI performance and human gameplay
acceptance are separate evidence. The existing release limits and exact-source
CI gates are unchanged.

The imported `GameEventSerializationTest` enforces the legacy event transport
contract. `WireDeserializationTest` round-trips all four cause-bearing event
types through the actual object streams and wrapped-event route, using separate
sender and public-only receiver trackers. Public fields and event counts remain
intact; private cause views and sentinel strings never reach the receiver.
The original local cause remains available. `MatchActivityTest`,
`MatchHistoryTest` and `PublicCounterCausesTest` retain native activity disclosure
and hidden-source coverage.

`EndTurnCleanupPriorityTest` pays for a real Indestructibility Aura so Sundial
survives Ultima while the unprotected Hammer is destroyed and the Traveler dies
during state-based checks. It verifies the surviving current source, legal
cleanup activation, actual tap payment and strict absence of extra cleanup
priority or a resolved dies trigger. Its neighboring priority tests retain
turn-based, state-based, mana and resolution-time casting coverage.

## Basic land acquisition checks

The client suite includes 95 focused policy checks for the experimental
`casual-commander.v7.library-acquisition.v1` factory. Full v6 remains the default.
The native `ai-experiments` group also grades the four pinned authentic owned
acquisition captures, compares repeated candidate proposals, validates malformed
wire contexts and checks private fixture isolation. Its independent usefulness
grader does not grant credit to a legal empty selection.

Java `LibraryAcquisitionOfferTest` and `LibraryAcquisitionJourneyTest` exercise
structural qualification, scoped controller offers and actual rules movement.
The [experiment examples](../../mana-native/experiments/README.md#basic-land-acquisition-candidate)
document the separate native real-provider continuation command and four modes.
The required Windows engine verification runs the staged `bundle` pair with the
matching source-bound private fixture and production JARs. Assertions require
accepted choices, resolved execution, actual acquired identities and destinations;
an acknowledgement or count increase alone is insufficient. Bounded private Hand
audit admission has negative controls in the ordinary headless inventory.

## Uncertain own-life choice continuation

The separate experimental `casual-commander.v6.uncertain-life-risk.v1` policy
does not change the shipping v6 default or combine with the land-acquisition
candidate. Its real-provider continuation uses:

```powershell
dotnet <source-bound-harness>/Mana.Table.Tests.dll --ai-punisher-choice-journey --engine-jar <source-bound-fixture.jar> --production-engine-jar <production.jar> --engine-resources <package>/engine --source-revision <full-commit> --source-manifest <ci-engine-manifest.json> --profile <fresh-profile>
```

`--engine-resources` is the bundle root containing `forge-res` and `runtime`.
This command runs eight independent controlled games: v6 and the candidate at
life12/40 with hidden future mana values0/7. A private pregame artifact copies
the actual tracked Palantír SVar mechanics; a deliberate synthetic activation
supplies four influence counters and the chosen deciding opponent. Opening-hand
keeps and that bootstrap are setup actions, with no AI skill credit. This is not
four natural end steps, an identical-shuffle comparison, or natural win evidence.

Only the actual current owned risk choice receives policy credit. Each case
retains its request, proposal, accepted receipt and same-execution resolved
draw/mill/life evidence before cleanup. Library faces remain absent from every
policy observation. Low-life candidate cases allow the draw in both hidden
worlds; high-life candidate cases and baseline controls take the unknown branch.
The zero-value world intentionally demonstrates that the frozen preference is
not a prediction of damage. Independent games have different authority IDs;
they do not establish byte-identical inputs. Exact same-input no-peek and narrow
recognition/admission controls belong to the focused contract/policy tests.

The required Windows engine suite runs this command using the same clean-source
package, harness, private launcher and production dependency. Private fixture
classes are rejected in the shipping JAR. Any first-attempt or cleanup failure
remains a failure; use a fresh profile after investigating its cause.

## Shared attachment capability checks

After building `Mana.Table.Tests`, the `attachment-capabilities` headless group
exercises actual IPC admission using authored envelopes, malformed/hidden/stale
controls and the four real definition exports under `contracts/card-capabilities`.
It also runs in the full headless inventory. Read-only announcing portraits must
remain unavailable as targets, resources and action handles. The ordinary client
suite includes attachment valuation/selection checks; `--ai-attachment-checks`
selects that group. These tests include negative modifiers, duplicate effective
keywords, partial target knowledge, required versus cancellable prompts,
scope retirement and finite work.

Java `AttachmentCapabilitiesTest` checks the structural extractor and offline/live
parity. `AuraAttachmentJourneyTest` drives actual owned observations, payment,
stack targeting and resolution for supported and unsupported examples. Keep its
raw owned envelopes distinct from authored native wire controls. The actual
owned-envelope diagnostic runs `Mana.Table.Tests --attachment-owned-checks
<directory> --profile <fresh-directory>`: unchanged provider bytes cross native
admission and a bounded v6 policy replay, with exact current-key/controller and
permission assertions. Its empty diagnostic seat history is not captured campaign
history, and replay never submits a gameplay command.

Archive's `test_attachment_capabilities.py` validates the identical schema,
coverage semantics, bounded local JSON reads and potential graph conversion.
Neither conversion nor a definition fingerprint certifies current legality or
resolution. Supported real-engine journeys, historical replay, natural campaign
completion and whole-deck qualification remain separate evidence.

## Reliability ownership checks

The source-only [reliability program](Mana-Table-Reliability-Program.md) adds
regressions to the existing runners and CI lanes. `Mana.Client.Tests` includes
bounded artwork source reads and retained update ownership; `--app-update-checks`
selects the latter. `--smoke-presentation` includes pure artwork accounting,
history ownership and retained updater controls. After the native test build,
`--smoke-headless-presentation --presentation-group history-owner` or
`--presentation-group updates-owner` selects each production ownership journey
with an isolated `--profile`. Updater controls also run in the full headless
inventory; history-owner controls run in the ordinary presentation inventory.

The existing GPU card-reading journey at 1000x740 and 1540x980 now exercises
real PNG, baseline/progressive JPEG decoding, protected frame/capture leases,
pressure fallback, eviction/reload and owner-close disposal ordering. Its local
2,000-face fixture soak reports logical payload/counters separately from process
working set. It does not establish physical VRAM usage or a frame-rate budget.
Malformed/oversized source and fixed total header/body deadline controls avoid
live-network timing. These fixtures establish resource and input ownership,
not Magic rules, complete-game progress or human visual acceptance.

## Reliability workstream checks

The [reliability program](Mana-Table-Reliability-Program.md) records reviewed
designs, implementation scope and baseline evidence. The focused AI provenance
checks run in the normal client suite and can also be selected directly:

```powershell
dotnet run --project mana-native/Mana.Client.Tests/Mana.Client.Tests.csproj -c Release -- --ai-failure-provenance-checks
```

They cover private-cause retention, public fault/dispatch compatibility,
corroborated budgets, exception redaction, cancellation, original receipt scope,
no-progress and older replay JSON. These checks do not qualify a deck or replace
natural mixed-game and human gameplay review.

After building `Mana.Table.Tests`, select process-diagnostic checks with
`--smoke-headless-presentation --presentation-group engine-diagnostics` and a
fresh `--profile`. They also run in the existing configured-simulation group and
full headless inventory. Authored child replies establish actual pipe/storage
liveness under failed or blocked sinks, bounded output and A-to-B-to-C process
replacement. They do not simulate Magic rules or qualify complete games.
## Mixed Explore trigger readability

The existing `pending-effects` native headless group includes the authored
`explore-triggers.v1` journey: Nicanzil's different land/nonland effects, an
interleaved cohort, a changed stack top, an opposing response and 110 retained
occurrences. It runs at 1000x740 and 1540x980, normal/enlarged text and both motion
settings. The group also runs in the ordinary full headless inventory and CI.
It checks actual composed glyph/panel geometry, scoped fan/reader gestures and
zero gameplay commands while reading; it does not establish Explore rules or
approve the visual experience.

The same group checks complete three-source placement and exact full-rule
reading through each source's member fan, including a no-space hover at 130%
text. Oversized authored source furniture exercises the explicit full-stack
fallback, uninterrupted Auto inspection, and required-choice precedence. The
actual 110-trigger replay separately validates both ordinary audiences, both
viewports and both text scales. Its report binds each inspected physical source
to its 55 exact stack and execution IDs; it checks the new current-effect/source
inspection surfaces rather than requiring the retired floating heading's words.
Finite captured events are reported separately from actually painted notices;
pending work owning the reading surface does not manufacture a painted heading.
Continuous playback also records a captured physical source only when its exact
current stack/execution member paints the complete primary name and rules. Earlier
ordinary events and separate inspection checks cannot substitute for that proof.

After building the shipping app, review actual rendered checkpoints with its
existing isolated Experience Lab:

```powershell
ManaTable.exe --experience-lab explore-triggers.v1 --stage 1 --table-study --size 1000x740 --text-scale 1.3 --reduced-motion --capture C:\review\explore.png
```

`--text-scale` accepts 1 through 1.3 and `--reduced-motion` changes only the
disposable lab preferences. Omit `--capture` to inspect and navigate the scenario,
or use `--capture-replay <directory>` for the authored transition keyframes.
Review the larger window too. These flags start no Forge game and alter no saved
player settings. Keep human acceptance separate from agent captures and checks.

## Background automatic progress

After building the native harness, `--smoke-headless-presentation
--presentation-group background-input --profile <fresh-directory>` runs the
existing inactive-input checks and a production application/session witness:
already enabled Auto sends its current automatic pass while inactive, accepts
the continuation's actual fresh required choice and waits there. Auto off, Hold,
own-turn phase stops, response windows and deliberate pinned reading remain
boundaries. Background keys and held activation inputs cannot become commands.
The full headless inventory runs this group in CI as well.

The existing server-managed Auto checks cover the modern acknowledged policy and
observation-credit path separately. These tests use controlled current
permissions and receipts; they do not simulate Commander rules or establish a
natural complete game. Human review should switch applications during Auto,
return at the fresh prompt and confirm that no activation click is replayed.

## Current target restriction feedback

`--smoke-headless-presentation --presentation-group target-restrictions` runs the
actual provider decoder and production pointer/reading paths at 1000x740 and
1540x980. It checks that an engine-reported blocked Omnath explains Shroud and
its public Lightning Greaves source, remains inspectable without a command,
and leaves a legal neighboring target's exact current `SelectCard` unchanged.
The ordinary full headless suite includes these checks.

Wire controls reject malformed, duplicate, legal-card-contradicting, hidden and
non-battlefield references, plus misplaced search/cost annotations. Missing or
null fields from older providers remain empty. A future reason code remains
unknown with no hint; its identities still pass the same visibility fence.
These authored presentation fixtures do not evaluate Magic rules. Java tests
exercise the real target input and rule rejection. Human readability review of
the exact candidate remains separate and pending.

For real GPU review, `--capture-large-table --capture-view target-restrictions`
uses that authored projection and actual hover/click reading, saving separate
`target-restriction-hover.png` and `target-restriction-reader.png` files in the
chosen disposable profile. Use `--size 1000x740` and `--size 1540x980`, with a
populated `--art-cache`, and check the accompanying artwork/completion metadata.

## Varied default AI pods

`SoloOpponentSelectionRegression` runs in the ordinary graphics-free client
executable, or alone with `--solo-opponent-checks`. It checks provider-default
precedence, seeded legacy fallback, catalog-order independence, semantic aliases,
same-name distinct choices, bounded repeats for small pools, immutable reviewed
rosters, deliberate duplicate choices, retirement of automatic seats and stale
committed handles, old-provider JSON and malformed provider references. These
checks establish composition and selection intent, not deck strength or AI skill.
`SoloSetupWireChecks` additionally calls the production Forge adapter mapper:
new fields reach selection, absent/null defaults keep older providers usable,
malformed JSON fails decoding, and foreign/retired references fail current-catalog
selection. Direct contract deserialization alone does not supply that evidence.

`--smoke-headless-presentation --presentation-group ai-pods` runs the production
pregame pointer journey with a controlled provider. It opens the existing AI
picker, pins a saved deck, refreshes a reordered catalog, acknowledges an actual
saved human-deck revision, starts the reviewed roster, and returns from an
authored completed match before preparing the next pod. Automatic choices retire
at those lifetime boundaries; explicit preferences remain. A separate older
provider lacks composition/default metadata but retains a stable playable roster.
The group also protects exact host AI assignment, public saved-deck names and
unchanged human Ready consent. It runs in the full headless suite as well.

The controlled provider's completion is authored presentation evidence, not a
natural-game result. These journeys do not certify power matching, a balanced
win rate, gameplay legality independent of the provider, or human acceptance.
See [the opponent-composition journey](Mana-Table-Experience-Review.md#varied-default-opponents-source-candidate)
for the official game precedent and pending review.

## GPU capture encoding

`--smoke-headless-presentation --presentation-group capture-png` checks the
bounded RGBA8 PNG writer without a graphics device and also runs in the full
headless suite. It independently checks dimensions, pixel count, PNG chunks and
CRCs, zlib rows, lossless Sub-filter reconstruction, and output failures.
Invalid input must fail before writing a header; an I/O failure cannot report a
completed capture.

The rendered card-reading/state journey additionally compares tiny old/new
captures through MonoGame's public decoder, retaining every RGBA channel,
transparent RGB, dimensions and row orientation. Normal capture paths read
pixels once on the graphics owner thread and synchronously encode that owned
buffer. Window captures do not upload CPU pixels into a temporary texture just
to read them back again. The encoder adds only one row and bounded 64 KiB IDAT
storage; no background queue, dependency or native image API is introduced.
All existing screenshots, input boundaries, readiness checks and deadlines stay
in the rendered journey. Local capture microbenchmarks are diagnostic evidence,
not CI timing guarantees or human UX acceptance.
The fixed encoder is deliberately limited to this capture format. A measured
existing Windows `Bitmap.Save(Png)` alternative preserved pixels but produced
much larger files and less improvement on the same authored image; both
alternatives' results remain separate from the rendered CI journey.

## Shared public choice previews

`TableChoiceRegression` runs in the ordinary graphics-free client executable.
It checks exact public source/endpoint identity, acting-seat ownership, hidden
and generic-choice exclusions, context replacement and A-to-B-to-A retirement,
expiry, cancellation and a held provider task. Inspection and consideration use
one actual in-flight exchange and the existing four-per-second dispatch bound.
These controls grant no game command or additional decision time.

`--smoke-headless-presentation --presentation-group table-choices` exercises
production pointer selection, combat dragging, cancellation and public ability
targeting at 1000×740 and 1540×900. Received previews use the exact physical card
occurrence, including another same-named card nearby, and remain there while a
local reader enlarges it. Camera movement moves the existing endpoints. Dashed
lines and an open head remain distinct from the solid staged-combat arrows in
normal and reduced motion. Player endpoints and their seat ring clear the local
phase controls. Private hand, search and missing-authority cases cannot publish
a preview. Controlled frame exports are authored presentation evidence, not
live multiplayer captures or human UX acceptance. This group also runs in the
default full headless suite.

`TableChoiceWireChecks`, reached through the existing `table-presence` group
and full headless suite, checks closed endpoint kinds, canonical player IDs,
bounded frames, malformed/duplicate entries and source-only previews. Actual
child-process pipe fixtures check new capability support and older relays while
retaining a usable ordinary game command. Public choice contexts have their own
snapshot validation; they do not widen `PublicInspectionContext` into required
or secret selections.

Java `MatchChoicesTest` checks the detached latest-value ledger, exact legal
pairs, disclosure, expiry and ordering. `PublicChoiceExperienceTest` uses actual
combat and target inputs, including public card/player aims, private-source
rejection, stale inputs, intermediate resolving audiences and concession. A
playing peer remains a positive control when another audience loses its scope.
Cached public references alone cannot authorize response projection.

The ordinary real polled two-human/two-AI prefix now also holds an actual human
attack declaration. Both human owners must first accept fresh matching public
choice contexts and the real presented, thinking decision clock. The publisher
then shares source, legal defender aim and explicit clear through its actual
host/TCP adapter. The other human must receive those decoded responses; lease
expiry alone cannot satisfy clear. Rules, combat, activity, history cursors and
command counts stay unchanged during the hold while the original clock runs.
The exact ordinary `CompleteAttackers` command must subsequently reconcile.
The original inspection probe follows with its own measurement baseline on the
same presence owner. Both intervals retain the single-task/four-Hz checks and
the prefix's existing 45-second deadline. A green prefix is a bounded transport
and ownership journey, not a full natural game or a private-choice-sharing claim.

The prefix's single foreground owner conserves each locally admitted command as
an exact provider ACK, an explicitly typed retirement before dispatch, or one
still-live attempt. `Submit(true)` can queue a gesture behind the quiet observer
ACK; revalidation can safely retire that original source offer without sending
it to Forge. Reconciliation requires no live attempts, every admission accounted
for, and exact equality between acknowledged inputs and real provider receipts.
Its private evidence retains the original sequence, game/viewer/decision stamp,
dispatch identity or retirement diagnostic/reason. Failed or unknown outcomes
remain fatal. `PolledPlayerAttemptChecks` exercises actual quiet-ACK retirement
then a fresh command, unrelated declines, unmatched command instances and double
accounting through the existing client hooks. These controls run in the full
native suite and the focused `polled-receipt-processing` group; no deadline or
rules gate is relaxed. Historical failures without those terminal diagnostics
cannot establish which retirement reason occurred.

See [the considered-play journey](Mana-Table-Experience-Review.md#seeing-a-player-consider-a-public-play-source-candidate)
for game references, confidentiality limits and pending human review.

## Commander combat lineage and command boundaries

`CommanderCombatWireChecks` exercises the actual Forge snapshot decoder and
command owner. Missing/null commander-combat rules are legacy unknown; a present
`damageLimit: null` explicitly disables that loss rule, while a rules object
missing its required limit is malformed. Public lineage IDs preserve separate
partners and defender totals through name/control changes. Partial old rows stay
unknown rather than becoming inferred zero damage. Tests reject malformed or
unbounded IDs/rows, contradictory owners, private/noncurrent bindings and source
portraits without the exact current public zoned visual. Same-named copies and
commander tax cannot establish lineage. Existing selection/action handles remain
the only command authority, and malformed observations revoke previous grants.
The checks run in the full headless suite and the focused `commander-combat`
group. They verify wire and authority boundaries; Java rules journeys and AI
combat-policy regressions establish their separate behavior guarantees.

## Shared public inspection

The source candidate's `TablePresenceRegression` runs in the ordinary
graphics-free client executable. It holds an actual provider task through
pointer churn, checks the four-per-second dispatch ceiling and latest-only
intent, and retires success across board/input/audience A-to-B-to-A, foreground
and close transitions. Private hand identities, incorrect actors, concealed
occurrences, overlong/expired leases and delayed replies cannot yield visible
attention. Failure/backoff and an unsupported provider stay separate from match
execution.

`--smoke-headless-presentation --presentation-group table-presence` exercises
production composition and physical pointer input at 1000×740 and 1540×900.
The same checks run in the ordinary full headless suite. They inspect the
actual rim geometry, keep attention at the physical slot while a local reader
opens, clear it on concealment/foreground changes, exclude the private hand,
and address distinct pending abilities through their exact stack IDs. Actual
camera key input retains received marks at the moving card pose while clearing
the outgoing subject. Overlays suppress outgoing subjects and covered paint;
optional observation remains independent of gameplay. A held
presence task also survives 350 pointer updates and input-context replacement
without another presence request while the native game path submits priority.
That last test uses independent controlled ports: it does not certify latency
on the real shared IPC/TCP connection.

The same group runs `TablePresenceWireChecks`: strict public-subject decoding
and actual child-process pipes cover absent local capability, an older remote
relay, current card/stack wire values, optional failure, caller cancellation,
audience replacement, and the method-specific superseded outcome. Each process
journey retains a usable explicit rules command. The presence-specific error
code cannot change ordinary command rejection. These are authored protocol
envelopes, separate from Java rules or multiplayer latency qualification.

That group and the default full headless suite also check the real prefix's
presence-hold preparation. An acknowledged command and an older coherent board
cannot supply the next input's clock: both humans must first accept fresh,
matching public priority/clock facts. Replacing the input before its thinking
readback retires that candidate and resynchronizes rather than waiting forever
for the old clock. Both post-presentation polls must arrive before a baseline
can be frozen.
During synchronization, only priority replies are held. A newly published
required choice still uses the existing current-command permission path;
disabled replies do not acquire an answer. Once the measurement baseline is
established, all scripted replies are held and unexpected rules changes fail.

The real inspection gesture sustains subject A until the peer's matching
`Visible` sample, then sustains B. Both samples must qualify within the original
1.75-second hold; the four-Hz, history, rules, clock and resumed-command checks
remain intact. This tests two deliberate latest-value changes rather than
requiring every wall-clock hover oscillation to survive gameplay polling.
`PolledPresenceSequenceChecks`, registered in `table-presence` and the full
headless suite, drives the actual presence owner, post queue and fixture selector
through a fixed polling-gap schedule. Its old-sequence control can receive B at
the endpoint while terminal visible samples still contain only A. Late callbacks
are retained as diagnostics and earn no completion credit. Existing client
regressions separately cover rapid sample coalescing, rate limits and expiry.

Failure evidence records native Stopwatch ticks/frequency, held and sampled
points, bounded desired-subject changes, provider-return ticks and a bounded
128-row posted/applying/returned callback journal with dropped-row counts.
Callback IDs are local diagnostics, not inferred request-sequence links, and a
returned callback does not prove cue acceptance. The original native438 capture
lacked these callback clocks: the controlled schedule demonstrates a reachable
sampling failure, not the exact chronology of that capture.

The focused native profile retains `public-card-inspection.json` drawing-frame
exports under each window-size journey. These are authored projected states;
headless composition loads no GPU artwork and supplies no human UX approval.
Real transport tests and a human review with installed card art have separate
proof scopes. See [the inspection journey](Mana-Table-Experience-Review.md#seeing-another-player-read-the-table-source-candidate).

## Boundary regression checks

The [3 November boundary audit](Mana-Table-Boundary-Audit-2026-11-03.md) identifies
the invariants behind recent regressions. `SourceQueryPublicationTest` runs in
the ordinary Java API collection: a real mana event between publications must
not mint human source offers against the old board. `ExternalObservationRegression`
in the graphics-free client executable holds old command receipts across an
explicit audience replacement, and checks foreign transport receipts enter the
existing recovery path without replacing the accepted audience. Stale rejected
lobby cohorts must remain inert before any recovery error is admitted.
`DesktopReplySerializationTest` compares success replies byte for byte with the
previous encoder, including large integers, escaped content, nested values and
wire records. A late serialization failure must write no partial protocol bytes
before the existing complete error reply.
`SyncTransportTest` checks retained receipt ownership through nested handler and
caller mutation, exact request replay, coded failures, reconnect/revocation and
the existing frame ceiling. Framing cases include fragmented Unicode,
coalesced successor frames, both TCP reader directions, exact UTF-16-character
limits, a one-character excess, malformed JSON and partial EOF. Optimization must preserve every capture and failure
boundary; elapsed-time microbenchmarks do not replace these checks.
An active or prospective finite-yield grant also holds audience replacement at
the old owner until its negative acknowledgement completes; an explicit retry
then accepts the replacement without dropping consent cleanup.

The existing `--smoke-mana-payment --headless` journey also exercises an instant
response while an opponent spell is pending. Its first-exposed child mana target
must retain its scope, bounds and hit through frozen-time hover and the original
press/release, then submit exactly the offered index once. It also runs inside
`--smoke-headless-presentation`; no new engine or CI lane is required.
`PresentationRunChecks` covers repeated composition at identical snapshot,
scope and time, including immutability of the previously published targets.
Ordinary native UI partitions now include both card-state window sizes;
`-ListOnly` inventory checks verify their actual mode, size and result mapping.
Passing these checks does not establish natural AI outcomes or human UX approval.

The follow-up sequence checks in `ExternalObservationRegression` compose two
lifecycle changes around a held direct, Auto or poll result/failure, including
viewer ABA, null/reset followed by a new game and closing after replacement.
`FiniteYieldLifecycleRegression` retains exact old-owner consent across an empty
replica and checks the prospective/held-revocation paths through continuation
and close. These run in the existing graphics-free executable, without random
wall-clock ordering or larger deadlines.
Its bootstrap cases also prevent an unbound poll's late game/null/error from
replacing or faulting a subsequently accepted game, while retaining the existing
initial-plus-next observation prefix from one admitted ingress.

The headless `startup-playback` group runs `StartupPlaybackChecks` and is included
in the full headless suite. It opts into actual non-automated initialization with
controlled ports and clock, preserving the ordinary harness's manual default.
It covers saved Auto off/on, actual Hold/Return/reset, profile reopen and a fresh
scoped dispatch held in flight. No `SetAutomatic` shortcut supplies the expected
startup state; no production startup policy is added.

The ordinary Java collection includes `SourceQueryPurityTest`,
`SourceInvocationLineageTest`, `SourceQueryPurposeTest` and `SourcePaymentActorTest`.
They inspect live ability context as well as published boards, retain and execute
an offered handle after a foreign read, exercise actual activation ledgers and
alternate payments, reject raw query execution, and distinguish payment actor
from viewer. Generated Blitz and additional-mode graphs are controls. These
source-query cases do not certify purity of all legacy static helpers or every
possible generated route.

The next resilience checks compose these boundaries. `ReadAudienceLifecycleRegression`
holds source-action and private-history replies across viewer ABA, clearing and
resetting through `ClientSession`, in both completion orders. It checks late
success, failure and unsupported results, then requires usable fresh reads.
`SourcePaymentReplacementTest` uses real payment inputs and checks resource
outcomes separately from stale child/catalog authority. A canceled cast can
refund reversible mana abilities through Forge; it cannot be treated as a full
rules rollback. These tests belong to the existing client executable and Java
API collection, respectively.
`PaymentTaskOwnershipTest` also injects producer and Auto faults under the real
game owner, checks lock release and the remaining bill, then waits for lawful
parent cleanup. Catching these controlled faults does not establish recovery
from arbitrary engine failures.

Mana Table has one client: the Windows MonoGame app. Use the smallest check that
covers the change. Reuse the existing Java and native harnesses; do not add a
second client or rules simulator to test the shipping app.

Run commands from the repository root. Native development requires the .NET 9
SDK; engine work requires JDK 17+ and Maven 3.8.1+. Node is only for dependency-free
documentation and CI tools. See [native setup](../../mana-native/README.md) for
a complete engine/runtime/resource bundle.

## Team relationships and authoritative outcomes

The first M1 source candidate adds `MatchOutcomeProjectionTest` to the Java
rules checks. Run it with `TerminalProjectionTest`, `MatchFailureTest` and
`PregameConcessionTest` in the existing `forge-api` reactor test suite. These
exercise actual team winners, an earlier eliminated ally, rules draws, ordinary
free-for-all completion and failures; they do not establish a cooperative lobby.
Include `EliminationRegressionTest` for natural elimination and concession of a
lone human: both retain Defeat while cleanup keeps the global outcome absent.
`TerminalProjectionTest` also manifests a real library card in controlled setup,
then causes an actual commander-damage loss and pauses at the surviving player's
required face-down disclosure before the final outcome. Historical battlefield
portraits remain readable but have no current action/payment authority; the
original revealed face, unrelated living handles and exact final-board identities
remain intact. This deterministic control reproduced the stale-handle publication
failure without changing the strict native public-projection guard.
The packaged `AiFrameworkEngineCheck` exercises that same concession through the
native adapter before allowing its next match to start.

The existing graphics-free `Mana.Client.Tests` runner includes
`MatchOutcomeRegression`, `MatchResultPresentationRegression` and
`AiTeamRelationsRegression`. They cover missing facts, strict outcome membership,
ally/enemy valuation, exact ownership, required choices and audience labels.
`MatchOutcomeWireChecks` runs in the existing native headless presentation suite,
alongside six-seat result rendering and same-publication projection comparisons.
Run the compiled native test app with `--smoke-headless-presentation --profile
<isolated-profile>` and inspect `headless-presentation-results.json` for
`passed: true` and no error; the Windows executable exit code alone is insufficient.

The AI release campaign records typed outcomes and actual teams before cleanup.
A nonempty legacy result label cannot pass its natural-completion gate. Global
draws do not by themselves establish an earlier eliminated player's tournament
score. Policy fixtures do not prove private-hand filtering; retain the real
adapter audience/visibility checks and separately review complete multiplayer
journeys as later M1 work.

## Cooperative encounter journey gates

Run `CooperativeEncounterTest` and `EncounterProgressStoreTest` in the existing
`forge-api` reactor suite, together with `EliminationRegressionTest`,
`LobbyTempoTest` and `MatchOutcomeProjectionTest`. These checks use real rules
players for one-, two- and four-human parties, including four humans versus two
AI opponents. They cover actual teams, private observations, setup/tempo Ready
consent, reconnect, host loss with surviving AI allies, real win/loss, rematch,
and receipt/checkpoint failure, retry, replay and conflict handling. Preserve
first-failure logs; correcting a test fixture is not evidence of an engine fix.

The source admission slice also runs `EncounterAdmissionStoreTest` and
`EncounterAdmissionTest` in that reactor suite. Block the opened-attempt writer
while making real local/TCP requests: lobby reads, chat, Ready revocation and
leaving must remain responsive, with no rules launch before acknowledgement.
Exercise cancellation/late callbacks, closed/rehosted tables, same-attempt retry
after an uncertain write, and exact setup/tempo/enrollment/deck fences. Store
recovery must retain opened-without-receipt as unresolved without awarding a
result, reject conflicting identities, recover receipt-before-checkpoint once,
and still read raw 0.2.337 receipts/checkpoints. None of these tests promises live
game restoration or proves that a different journal owner has stopped running.

The graphics-free client runner adds `EncounterSetupRegression`, including
immutable specification/receipt validation and pending -> failed -> saved lobby
updates while the terminal match revision stays unchanged. Native headless
checks include `MatchSetupWireChecks`, `CooperativeLobbyInteractionChecks` and
`LargeTableChecks`. For an efficient diagnosis, use
`--smoke-headless-presentation --presentation-group cooperative-lobby` or
`--presentation-group seated-plane`, each with its own disposable `--profile`.
The `play-access` group also covers five/six seats with a long player name,
external playable cards and full hands. Its assertions use accepted and painted
name/resource bounds, source furniture and actual controls. A counted seat-number
fallback does not establish that the player's full name remains readable.
The `cooperative-opening` group tests the narrow pregame starting-player driver
with nonsequential player IDs and negative card/source/range/scope cases. Real
`ManyPublicationTest` coverage requires the starting-player choice before
explicit Keep and separately pins generic entity-count bounds. The native
journey retains actual accepted choice/Keep witnesses and bounded public-stage
evidence on failure; an unobserved random chooser branch is not called exercised.
The full presentation suite still includes these groups. Wait for both async
work and the existing presentation activity to settle before asserting that a
new lobby control can be pressed. Keep exact missing-hit/bounds evidence when
the assertion fails; do not relax reachability to accommodate an overlay.
The co-op lobby group also uses physical pointer gestures at both window sizes
for pending admission, failed retry, cancellation/late completion, Not ready and
unsupported-host refusal. It keeps ordinary lobby polling active throughout;
no authored provisional game can satisfy its pending-state assertions. The real
adapter journey additionally exercises the new Begin port and awaited Start
compatibility path against the production engine. Inspect GPU pending/failure
captures independently of these authored provider checks and keep human review
pending for the exact candidate.
`EncounterAdmissionRegression` runs in the graphics-free client runner. The
`encounter-start` presentation group exercises strict wire/scope validation and
the actual public `StartAsync` compatibility branch through a test-only process
probe: unsupported co-op emits no start RPC, while legacy free-for-all still
starts normally. This probe supplies protocol responses, not Magic rules; the
real-engine journey remains the pending-to-playing integration gate. The full
presentation suite includes the same group.

The compiled native test app's `--smoke-cooperative-encounter` runs
`CooperativeEncounterEngineJourney` against the real Forge adapter. Supply
`--engine-jar <bundle>/forge-engine-fixtures.jar --engine-resources <bundle>
--profile <isolated-profile>`. The bundle needs the current production and
fixture JARs, `runtime/bin/java.exe`, and `forge-res`. It exercises real setup,
both consent races, loss and saved completion, same-party return/rematch, six
decoded/private audiences, and native AI progress after the human host loses.
It leaves the last unfinished game without inventing a saved result. Inspect
both the standalone summary and inner journey JSON for success and no error;
WinExe exit code alone does not pass this gate.

This standalone route proves local functionality, not packaged source
provenance. The normal source-bound production engine smoke calls the same
journey in its production-JAR gate. Required CI and published-package verification
retain that distinction. Render actual large-table PNGs with the production
capture path and inspect them separately; geometry checks cannot approve visual
legibility. Record human review as pending until the exact candidate's whole
cooperative journey has been tried.

## Package timing checks

The existing native CI fixture runner includes `ci/test-phase-timing.ps1`.
The Windows packaging checks also run it with Windows PowerShell 5.1; the normal
fixture runner uses PowerShell 7. These small isolated fixtures check that the
observer preserves output, caller assignments, native exit codes and original
errors even when its file sink fails. They also check partial-file retention,
bounded phase records and exclusion of the journal from the runtime ZIP.
They do not build the client, run Java or prove a release speed improvement.
The normal exact-source package and release gates supply integration evidence.

## Canonical interaction coverage

`Mana.Client.Tests` reports ordinary assertion failures and their stack traces to
standard error, returning exit code 1 instead of leaving an unhandled exception
to open a Windows crash dialog. Its `--verify-failure-reporting` flag exercises
that failure boundary; the existing native logic CI step checks the captured
message and exit code. Local checks should run the built DLL through `dotnet`
with captured output and isolated artifact/profile paths.

`ExecutionJourneyTest` exercises actual rules-owned activation identities through
Loch Mare's mana/counter payment, a response, repeated activation, cancellation,
real ability copies and draw-trigger descendants. `ExecutionWireChecks` rejects
malformed or dangling projected references. The shared execution cursor and AI
regressions cover sparse audience filtering, reconnect/gap baselines, parent
budgets and time spent waiting on another seat. `ExecutionPresentationChecks`
keeps actual costs/results separate across polls and simultaneous completions.
The existing real-engine native smoke also performs the activation and replays
its unchanged authorized snapshots through the production table renderer. These
checks do not establish human readability or complete causal coverage.

`ExecutionRulesJourneyTest` extends those real rules journeys through lethal
creature damage, a normally cast planeswalker's zero-loyalty death, full damage
prevention, buffered Phantom Flock counter removal, optional replacement
decline/reuse, and Pir's modification of a draw trigger. It checks actual
committed damage, counters and zone changes, including event-time physical and
producing controllers. `ExecutionDisclosureTest` checks public mutation admission
separately from a particular seat's owned private state-based choice. No-op
checks and private changes must not disclose rules occurrences to other seats.

The native Loch Mare journey now includes Pir and Chasm Skulker. It follows the
paid draw into a distinct real trigger and replacement, verifies the committed
two-counter result, and requires a fresh response to that new trigger before
quiet passing resumes. Its authorized observations are persisted and loaded
through the shared read-only projection connection, then prepared by the
production `TableApplication` at the same identities, counters and publication
revisions. `ExecutionPresentationChecks` additionally verifies prevention does
not invent damage or turn a resolved spell into a failed one; declined/no-op
rules work does not announce a phantom ability.

For the focused local journey, use `--smoke-execution-journey` with
`--engine-resources`, `--engine-jar` (the test-only fixture wrapper),
`--production-engine-jar` (its actual dependency), and a fresh `--profile`.
It verifies that launcher/dependency pair and records its hashes, but labels
source/resources unbound. The normal packaged CI gate still runs the same
journey with the exact-source package and receipt; local development evidence
cannot substitute for that gate.

### Proposed gameplay Undo gates

**Implementation candidate; human review pending.** `ReversibleManaActionTest`
checks the closed rules footprint, exact mana provenance, silent mutation and
cached/random stream barriers, permission restoration and unsupported routes.
`CertifiedUndoTest`, `CertifiedUndoTransportTest` and `CertifiedUndoFaultTest`
exercise normal Commander actions, actual local/TCP seats, stale offers, source
queries, clocks, competing departures and post-inverse publication failure.
The local test captures one committed audience cohort and requires exact revision
and restoration-marker equality across it. Rejected-command before/after checks
run together in the existing input query under the state/table boundary. They
compare the entire snapshot, including both publication revisions, so an unrelated
queued publication cannot interleave the comparison. Sequential TCP responses can
straddle a publication. The transport test deliberately retains a real pre-Undo response
beside a real restored response, then waits by observation only for both seats
to receive the original restoration receipt. Every frame is checked immediately
against its own marker, tap and mana state; convergence never answers priority
or retries Undo. Network traces and restoration observations remain under
`target/rules-regressions` so CI failure uploads retain them.
Shared client/AI regressions cover restoration chronology and lost receipts;
native `GameplayUndoWireChecks` and `GameplayUndoPresentationChecks` cover the
negotiated protocol, pointer/keyboard/focus, Auto and one-time scene reconciliation.
The existing real-engine and four-client native smokes include manual tap/Undo.
The real source-query journey also refreshes the availability preference during
the retained manual window; neither that refresh nor a funding preview may
borrow live mana, consume the offer or pass the waiting input.

The four-seat capacity diagnostic uses 400 cards with 40 battlefield permanents.
On the initial local Java 17 run, capture took 29 ms and allocated 5,321,192 bytes
on its thread; restoration took 6 ms and allocated 2,973,200 bytes. Those counts
include temporary validation work and are not a retained-heap measurement or a
portable latency promise. The record rejects more than 1,024 cards, 1,024 mana
units per pool or entries per recorded history table, 16,384 guard entries, or
1,048,576 characters of guard text; individual strings are limited to 8,192
characters. The test reports timing
without a flaky machine-speed assertion and checks oversized records fail closed.

These are focused conformance checks, not a claim of complete Forge rollback.
The [one-step boundary](Mana-Table-Architecture.md#proposed-one-step-gameplay-undo)
requires a private rules-state oracle separate from viewer snapshots. Inventory
authoritative state owners, logical continuations, ordered hidden zones and RNG
before claiming exact restoration. A digest that omits the same fields as the
capture is not an independent oracle. Public multi-view comparisons supplement
that proof; they cannot establish complete rules equivalence.

Use a small deterministic matrix in the existing Java and native journeys:

- Activate a plain tap-for-mana source and a multi-mana source, restore once,
  then compare the complete certified rules footprint with its original state.
  Include exact producer provenance/restrictions, tapped-this-turn history,
  activation/resolution ledgers and costs,
  not just the source's tapped flag. Undoing spent or otherwise changed mana
  must reject with zero additional writes. Preserve the reported artifact
  partial-undo regression as an explicit negative oracle. Activate again after
  restoration and verify subsequent rules behavior matches one activation,
  including conditions which consult the internal histories.
- Queue a tap/land/draw trigger without stacking it; detect a replacement,
  state-based consequence, private disclosure or random use. Each must prevent
  an uncertified offer or invalidate one before any inverse work. Add an
  unclassified-mutation sentinel so missing event coverage cannot grant Undo.
- Race a captured offer with a human or AI command, Auto pass, host timeout and
  concession. Validate at admission and execution; exactly one outcome commits.
  Polling and reading alone keep an otherwise valid offer. Duplicate, consumed,
  foreign-viewer, prior-match and unsupported-provider offers do not mutate.
  Include mana abilities' general cast/ability-resolves triggers, not just
  effects explicitly triggered by tapping or producing mana.
- Inject a late/lost receipt and reconnect. Reconcile the resulting newer state
  without replaying Undo. Compare every local/TCP viewer and spectator in one
  common `BoardRevision`, preserving per-viewer monotonic `Revision` values,
  including a card returned to a hidden zone. Old action handles and cached faces
  must not regain authority. Skip the restoration event in another journey:
  the retained restoration version still reconciles consumers in the same match.
- Subscribe to intermediate rules events and concurrently poll while restoring.
  Observers see only the committed restoration. No artificial enter/leave,
  tap/untap or counter triggers execute during restore; duplicate observations
  do not repeat the result. Old latches/queued continuations cannot act afterward.
- Assert newer board/activity/execution ordering and the original action's
  reversed relationship. Clear abandoned announcements, finite yields and AI
  resource/social consequences without deleting unrelated history; preserve
  configured monotonic clock budgets when regenerated inputs rebind their episode.
  A second Undo cannot expose an older checkpoint or become Redo.

Run focused checks on source changes, then one real packaged local/TCP journey
before enabling the control. Use controlled clocks and bounded small traces;
do not run an exhaustive card-pair matrix or copy the whole game per UI frame.
Measure one checkpoint's memory and capture/restore latency on a large table;
exceeding its budget disables the offer rather than weakening coverage.
Pointer/keyboard journeys at 1000x740 and a larger window with 130% text verify
the full source name, source/stack separation, expiration while hovered, focus
loss and reduced motion. Human gameplay review stays pending until performed.

### Private recorded presentation

`Mana.Scenarios.ProjectionRecording` stores one provider-admitted viewer's ordered
observation window, bounded to 512 observations and 64 MiB. Provider provenance
is required; an absent source revision is explicitly unknown, never assumed to
match a candidate. A declared source uses a full commit ID. Loading checks
schema, viewer/game consistency, nondecreasing publications and shared execution
and public-impact invariants. This does not prove that an arbitrary imported
file was originally filtered correctly. Keep captures private: an authorized
viewer may see their own hand, library choices and other private information.
Never upload them as public spectator traces or release assets.

The developer harness can load an existing capture without launching a live
rules engine:

```powershell
dotnet '<built-harness>/Mana.Table.Tests.dll' --replay-projection '<private-capture>/viewer-private-projection.json' --profile '<fresh-private-profile>'
```

This prepares recorded observations through production presentation and writes
`projection-replay.json`. Playback has no live provider, source-action discovery
or executable answers; even a formerly valid pass or concede is rejected. It is
observation playback, not rules resimulation, a saved game or proof of human
readability. Older format-1 captures without a timeline use explicitly synthetic
60 Hz ticks, two per observation; their original dwell is unknown. An optional
timeline preserves accepted-observation offsets, final dwell and fixed baseline
motion/text/table/viewport settings. Its clock advances without sleeping, at
60 Hz plus exact acceptance boundaries. Equal-time observations arrive in order
through one session pump before a frame is prepared. No background observation
polls run in this composition.

The private acceptance hook and bounded `ProjectionCapture` admit only successful
publications. Changing viewer/game, settings or viewport, reversing time, or
exceeding 512 observations or ten minutes stops a capture rather than silently
certifying a partial window. The fixed settings must also match at completion.
Pointer/camera input, pre-window animation progress and asset-loading timing are
not captured. The existing real-engine Loch Mare capture remains untimed; native
adapter acquisition times must not be relabeled as UI acceptance times.
Timed playback cannot by itself prove that pacing is comfortable.
New evidence uses create-new storage so an earlier capture is never
silently overwritten. The headless presentation suite checks persistence,
provenance mismatch, corrupt/oversized windows, explicit timeline fields, exact
delivery boundaries, final dwell, isolation and production frames at 1000x740 and
1600x900 with normal and reduced motion. Client regressions check bounded external
delivery, revocation, command-epoch fences and unchanged live receipt behavior.
Human review remains a separate gate.

The selected camera/background-input checks, general headless interaction runner,
play-access and source-reader checks, decision dock, priority continuation and
projection replay now share `PresentationRun` for application lifetime,
observation delivery and a controlled session/presentation clock. Fixture scripts
retain their exact elapsed time, pointer/key gestures, preferences and settling;
one step is one production update, including a zero-time update. Exact queued
publications preserve prompt IDs, card keys and disclosure changes. Provider-side
command callbacks still obtain their normal command-receipt observation. The
finished-table, phase-stop observation and lost-acknowledgement cases explicitly
keep ordinary polled delivery and their provider/recovery assertions. Expected
failure journeys opt into retaining error frames for their own exact assertions;
the default still fails on unexpected client errors. Pre-update visibility
revocation tests keep their direct owner acceptance because that ordering is the
regression under test. Not all fixture owners have migrated; audio, pregame and
absolute-time effect fixtures retain their existing setup. Input/pointer/camera
journaling is future work.

The existing graphics-free `Mana.Client.Tests` runner also checks the `Mana.AI`
framework. Scripted policies exercise all fifteen typed decision families and
the same contract permissions, plus source-offer membership, observation/offer
revocation, budgets, late completions, per-seat bounded knowledge and one-shot
host receipts. Missing strategic capabilities are explicit; these checks do not
demonstrate a production bot or enjoyable behavior. The assembly dependency check
keeps AI independent of Forge, rendering and the updater.

Aggregate combat regressions also stage fresh offered declarations against one
defender in an explicitly identified three/four-player free-for-all. The bounded
forecast counts each public block slot once and preserves retained resources.
Eliminating a player must leave nominal life and commander-damage headroom against
all other survivors' ordinary creatures, including bodies which can untap or
phase in. Missing team/damage facts, unsupported mechanics, uncertain capacity
and insufficient shared work retain the existing fallback. This is a narrow
public combat estimate, not a complete multiplayer strategy or prediction of
hidden responses.

`--ai-swarm-combat-checks` also exercises public arithmetic distilled from three
retained first-failure decisions: eight/eight/ten offered attackers against
four/four/five block slots, with a one-life defender and nonlethal separate
returning commander channels. Fresh staged sessions complete minimal five/five/
six-body cohorts within the original 4096-unit episode, leave spare creatures,
reject old keys and require each current receipt. Controls cover real ordinary
and commander lethal damage, partner identities, changed control, an excluded
defender's prior damage, malformed/partial lineage, legacy Command-zone and
eliminated-player lineage, unknown traits, reservations and insufficient work.
The first arithmetic-only iteration still declined the exact private captures
because protection, menace and modular were outside the default helper's
coverage. A separate scoped iteration recognizes only those three traits in a
named full-unblocked-return risk query; default and AfterBlock coverage remain
unknown for them. Checks reject reduced amounts, other traits, infect,
toughness-based damage and global/player/counter uncertainty. Unmodified exact
private replay inputs then propose an additional offered attacker; offline
staging with authored fresh authority completes the same five/five/six-body
cohorts. These are policy/staging controls, not engine combat outcomes or proof
of a natural game finishing before its deadline.

Staged-combat scoring checks include four plus one nominal unblocked flying
damage already aimed at a six-life opponent, with a one-power candidate and a
competing defender. They distinguish a new threshold crossing from already
lethal damage and exclude blocked, unknown, non-life and other-defender
contributions. Current offer scope, retained resources and bounded work remain
independent controls. Archived decision replays preserve the original seed,
history, plan and remaining budgets and evaluate one recorded input without
executing a command or launching a rules game. An improved replay proposal does
not count as a natural game outcome or prove a counterfactual combat result.

Combat budget regressions also put an offered finishing flyer after several
unprofitable ground attacks. They require the policy to reach that candidate
within the original shared allowance, while preserving defensive checks for
potentially positive attacks, required declarations and prior held resources.
Identity, name and order changes must not supply the tactical arithmetic.

The source cancellation candidate extends that same client lane with held
observation, execution and fault-report operations, plus shutdown during
background and directly driven observations, and an observation provider that
blocks synchronously before returning its task. It checks caller cancellation and
bounded host shutdown against providers that deliberately ignore
their tokens, late execution remaining an unknown receipt, no replay, and recovery
only through an independently observed fresh scope. The first baseline failures
are retained separately from the corrected candidate's passing invocation.

The ordinary connected-player and trigger-fanout owners wake immediately after
`ClientSession.Completed`, matching the shipping application's existing handler.
Quiet idle polls retain their 50/120 ms cadence. The focused native
`owner-command-wake` group and the existing configured-simulation/full inventory
prove that a completed foreground command does not leave the owner waiting for
an obsolete poll deadline, while the next exact current decision is prepared
before an idle poll. This changes test-driver scheduling, not production pacing,
policy, command authority or the 90/180-second qualification limits. Controlled
clock fixtures drain legitimate in-flight observations before advancing time or
publishing another authored state; they retain all recovery/authority assertions.

Accepted-input progress regressions cover opening, required payment, selection
and combat, closed presentation pacing, stale snapshots and regressed offer
versions. Repeated successful polls stay quiet through 44 virtual seconds and
fault once at 45, preserving the Accepted receipt without replay. Fresh scope,
retired input, human waiting, completion and missing seats are separate controls.
The payment cadence journey includes two separately observed mana activations
with actual-shaped public tap-cost facts. It keeps payment and a required number
choice within the initial beat while a real cast gets a new beat. Missing or
non-cost evidence and the existing mana-side-effect controls retain ordinary
announcement timing. These authored journeys do not measure the user's session.

`ForgeRequestCancellationProtocolProbe` belongs to the existing
`configured-simulation` group and full headless lane. Its real child-process
cases cover cancellation while queued at the write gate, interrupted large
writes, one virtual 45-second budget spanning gate and reply, late canceled
observations, and late command receipts. The shared-budget case spends 30 virtual
seconds waiting at the gate and 15 awaiting the reply; it cannot pass if a phase
resets the deadline. Reply cancellation must leave the connection usable and its
fresh scope intact; partial-write interruption must explicitly fail that owner.
These protocol cases need no additional CI lane or Java rules run. The optional
`TimeProvider` seams make the existing deadline deterministic without sleeping
for 45 seconds or changing production timing. Client/protocol correctness is
separate from a natural game's progress and mixed human/AI experience approval.
Three local-command journeys also compose the production adapter with
`ClientSession`: live recovery, Reset and Close retain a withheld command reply
through 44 virtual seconds, finish at the existing 45-second deadline, reject
replay and reconcile a late acknowledgement with a fresh current scope. A new
owner starts only after the prior provider operation returns. This verifies the
shipping adapter's deadline; it does not promise safe abandonment of an arbitrary
provider that never completes or honors cancellation.

`CommandExchangeRegression` covers dispatch, readback and pure-observation
failures through the existing direct/source, Auto, quiet, finite and optional
payment paths, with diagnostic subscriptions both enabled and absent. An
Execute-time rejection remains definite; the same exception during readback
quarantines old controls until an ordinary observation reconciles them, followed
by one explicit fresh command. A queued Auto acknowledgement followed by a
newer, same-input observation withdrawing Auto permission must retain the
unanswered decision, prevent automatic replay, and permit one deliberate manual
pass without recovery. Partial batches cannot discard an earlier applied
command behind a later rejection; owner validation is not publication and does
not clear earlier unpublished uncertainty. Changed-prompt
execution-history rollback must fail before a second command, including a held
read valid against its worker prefix but behind a newer owner-thread cursor.
The owner acknowledgement validates continuation without publishing every
passing frame; the existing `AdvanceRegression` keeps its one-presentation-
checkpoint contract. Hold publishes its already-sent result once; Reset and unpumped Close
release the retired wait and retain the exact serialized negative grant cleanup.
`RecoveryRegression` also injects the same exception during discovery, dispatch
and accepted-command readback. It verifies the typed notification, captured
operation context, first recovery cause, later failure facts and reconciliation
without command replay. Held reads exercise reset and audience retirement. The
early notification probe can run against the previous client assembly and must
fail at the lost-phase behavioral assertion, before tests using the new types.
`RecoveryScheduleRegression` exercises a bounded set of event orderings through
the real `ClientSession` and a held connection. A newer or stale same-audience
frame can arrive while dispatch waits, followed by a returned or failed
readback; Reset, viewer round trips and Close can retire work before the owner
pumps its posted completion. The checks
observe command/read counts, accepted state, typed failure context and callbacks;
they do not reproduce the session's recovery implementation as a second model.
Each schedule runs with diagnostics absent, recording, and a throwing subscriber,
and its gameplay transcript must agree. Task gates and the session's queued-work
signal establish ordering without sleep-based timing assertions. A settled
operation cannot add I/O, and recovery permits only a deliberately requested
current action. Closed-session checks do not require `Busy` to clear after its
completion callbacks have been retired. These graphics-free checks run in the
ordinary client executable; they cover these lifecycle schedules, not every
distributed ordering, card interaction or human multiplayer experience.
`PolledFullGameContractChecks` exercises the real two-owner campaign boundary:
an accepted command followed by a failed readback must surface a typed session
failure instead of repeatedly entering the benign discovery catch. A genuine
retired discovery remains noncommitting, and definite rejection still requires
a freshly observed decision. These controlled checks use no rules RNG or full
game reruns; full-game release qualification remains separate.

Native engine verification artifacts retain compressed private decision journals
alongside JSON snapshots and logs. The mixed-lobby journal records the typed
scripted human commands and their targets, including the last accepted action
before a failure. These authored private observations stay in CI artifacts and
are not included in public release downloads.

The owned-observation pipe probe also holds ordinary and rich reads across a
validated command admission. Late newer, null, malformed and server-superseded
replies must not change the provider's current authority. Invalid commands do
not retire a current read; genuinely superseded post-command readbacks still
fail with typed uncertainty and exactly one command dispatch.

The same authored pipe probe holds a poll's lobby discovery until an explicit
command has dispatched and begun its real readback. The obsolete poll must not
then invoke Forge match observation: only the initial read and command readback
enter the pipe, and the command is sent once. On the unfenced client this
controlled schedule admitted a newer poll revision and produced same-admission
`RevisionBehind` uncertainty for the command readback. This reproduces a possible
schedule, not the missing raw reply from the original release smoke failure or
a Magic game. The independent genuine post-command competition control still
expects typed uncertainty, no cache substitution and no hidden discovery retry.
`PollInvocationRegression` runs inside the existing operation-reservation and
full client suites. It covers ordinary polls with and without lobby discovery,
plus held-lobby reset, game/viewer handoff, restoration and lobby-owner
replacement. The no-lobby branch shares the invocation fence; these controls do
not inject a Task.Run scheduler or claim to force its late-start interleaving.
Existing post-invocation Close controls retain the command and metadata wire
lifetime coverage; a closed session does not pump its queued poll-finally action.

`OperationReservationRegression` holds a quiet reading acknowledgement while a
foreground gesture and ordinary poll arrive. A valid newer poll must remain
admissible until the gesture actually owns the lane. Controlled wire and owner
queue barriers check that a current gesture sends once, changed authority
declines before transport, and finite policy consent is not consumed while
waiting. Reset, audience round trips, acknowledgement failure and Close retire
unsent work without treating an active worker as complete. The original-client
control fails at the lost-newer-poll assertion; it does not depend on a missing
new type, a rules RNG seed or a scheduling delay.
Public connection-work checks require exactly one local pre-dispatch rejection
and completion, including reentrant notification observers, so retiring a queued
leave/reconnect request cannot leave a loading activity pending forever.
The unchanged `ClientDiagnosticRegression` also requires a late command receipt
to be recorded as a redacted discarded publication after Reset. The typed
completion result must preserve that evidence while withholding stale effects;
merely dropping the entire completion on an epoch mismatch is insufficient.

`CurrentReadRegression` and the owner-read partial of
`PolledFullGameContractChecks` exercise the same read-admission contract used by
the scripted players. `ReadCurrentDecisionAsync` owns admission, immediate source
invocation and completion validation; deferred attempts invoke no raw discovery.
The same checks exercise its closed Deferred, Retired and Current outcomes.
Held wire and posted-completion gates keep quiet work
visually non-busy while preventing rich discovery. Certain quiet rejection with
no accepted frame must still retire an earlier ticket. Identical frame reaccept,
epoch changes, audience round trips and Close have distinct controlled checks.
Saved enrichment retains its operation lineage through an identical ordinary
poll, but cannot supply policy authority after an intervening operation. These
checks preserve the existing slow-poll decision and accepted-input deadline
oracles.

The original-production controls fail because a rich read starts while quiet
work owns the connection, and because an unsuccessful rich read incorrectly
marks its ordinary frame as already enriched. The corrected reader publishes no
enrichment from either case. Retired and mismatched attempts must schedule an
ordinary poll and converge without a tight rich-read loop or fresh authority
credit from operation completion. Natural games, the mixed-lobby prefix and the
consuming-mana journey use one independent observation-round helper: a pending
owner or bare discovery retirement cannot starve the other audience or count a
completed step. The existing typed `ReadbackUnknown`, genuine-error and
45-second accepted-authority controls remain separate and blocking. These
controlled cases run in the ordinary client and full native `all` groups; focused
receipts do not replace full-suite or real-engine qualification.

`PublicationOwnershipTest` uses real card queries and offered actions to replace
same-board metadata during projection. It checks whole-cohort publication,
bounded abandonment under repeated invalidation, preservation of response
authority, and opaque handles exposed by a nested stack-source read. A failed
capture must preserve the newer owner without certifying an incomplete table.

`DecisionAdvance` defaults to `TimeProvider.System` and the same350 ms /
32-command slice. The immediate four-window fixture supplies a controlled
monotonic clock; explicit349/350 ms checks verify exact prefix return and fresh
slice continuation without replay. Real400 ms late-I/O, waiting, Hold and session
publication checks still use system time. The first four-window observation and
receipt evidence is written before its unchanged assertion, so future failures
retain a measured prefix. The earlier CI failure lacked that evidence; elapsed
slice expiry is a testable explanation, not an established cause of that incident.
Finite policies distinguish a command, a current-input observation and an
acknowledged server-owned progress wait. Only the last case uses a minimum50 ms
read start-to-start interval, identified by the same policy and original grant
terms across worker slices. Actual command readbacks and newly observed required
choices remain immediate; a prospective grant and legacy client-driven waits do
not acquire that cadence. The session's existing injected `TimeProvider` also
governs continuation elapsed time and the cancellable passive delay. This limits
snapshot pressure while the server keeps passing independently; it does not add
a delay to rules execution or change the350 ms /32-command limit.
Ordinary polls and external
provider ingress use that same narrow admission guard; direct acceptance still
throws and presentation callback failures are not swallowed. The existing
source-read protocol child also sends a successful command ACK followed by a
rejected state read, verifies uncertainty without a diagnostic listener and then
reconciles through ordinary polling with no command replay.

The existing `--smoke-headless-engine` process runs a short scripted AI-framework
continuation through real starting-player selection, keeping a hand and playing
an exact offered land route before its normal application journey. It verifies
the later authoritative battlefield rather than treating command acceptance as
resolution. It reuses the same initialized JVM; fixture setup passes are explicit
human test-driver commands, not AI passes inferred from incomplete discovery.
No additional CI job or separate rules simulator is introduced.

After that journey, the shipping-engine gate runs its controlled policy goldens
before starting the stochastic games. The Pir/Toothy case guarantees the actual
draw-trigger and counter-replacement continuation; a natural game need not spare
that commander long enough to reproduce it. Counter events in the natural game
remain diagnostic observations. Failure artifacts retain its public JSONL trace
separately from private seat evidence.

The same JVM then runs four complete `CasualCommanderPolicy`
seats in a bounded contract prefix against different legal commander/basic-land
decks: Goreclaw, Torbran, Rhys and Toothy/Pir. All four seats must resolve an
actual commander, develop lands and reach paid Rhys token creation and combat,
through turn 20 or an earlier natural outcome, within the unchanged 60 seconds.
Deck contents are controlled; Forge's rules RNG is not. This prefix does not
cover competing ordinary spells or normal deck resource ratios. The previous
mixed-preset prefix's first 60-second cutoff remains retained: it progressed to
turn 27 with tokens/combat, but green was mana-starved and red chose other spells
at its first funded commander window. Retrying that shuffle would not establish
the contract. Normal singleton spell and resource coverage stays in the separate
unchanged diverse campaign and release rotations below; the focused Fireball
regressions and ten real-provider goldens also remain mandatory.
No scripted driver answers a bot. A separate public spectator records
the changing board and stack in `whole-seat-ai-public.jsonl`; private decision
histories live separately in `whole-seat-ai.json`. The focused standalone option
is `--smoke-whole-seat-ai` with the same engine and disposable-profile arguments.
The same JVM then runs one diverse cooperative 2v2 campaign match with the
existing 16-global-turn limit and 35-second progress cutoff. Its shared singleton deck manifests contain ordinary spells and
lands for Rhys, Pir/Toothy, Balmor and Traxos, rather than land-heavy isolation
decks. `--smoke-ai-campaign` runs two seat rotations, each with a 32-turn limit
and a 45-second progress cutoff, in one engine process. Time cutoffs are checked
between steps; a pending RPC or teardown can extend elapsed time. Reaching a
natural outcome or the requested turn boundary completes the continuation. A
time cutoff is inconclusive and cannot pass that gate using earlier development
or accepted-command counts; it also does not prove a policy loop. A mechanical
failure stops subsequent rotations and records them as unrun. The campaign records deck/policy/engine
provenance, actual public state, missing mechanic coverage, and separate review
findings. Review findings are not automatically strategy errors: a forced
own-land return is legitimate. Policy seeds do not control Forge's rules RNG.

## Configured team AI qualification

### Connected two-player/two-AI qualification

`--qualify-mixed-game --mixed-game-mode polled-background --campaign-profile natural`
launches an ordinary four-seat lobby with a real host, separate TCP guest, and
two independent host-owned AI seats. Both player sessions use default ordinary
polling, and one production `AiTableHost.StartAsync` worker owns the bot port.
Four rotations put each existing versioned campaign deck in every seat.
Each game retains the existing natural-campaign ceiling of 160 turns/180 seconds;
setup and transport operations have their own bounded waits. The `smoke` profile
is one 16-turn/45-second prefix and never claims natural completion. `release`
uses the same full rotations and additionally requires the causal-mechanic and
role qualification gate to pass; missing evidence makes it inconclusive, even
when a natural winner was observed. `natural-single` samples one varied-deck game
under the same 160-turn/180-second limits. The legacy default mode,
`--mixed-game-mode manual-stepped`, uses externally admitted owned observations
and explicit bot stepping; its full-game evidence does not establish the
polled/background composition. Unknown
profiles fail. Use the normal `--engine-resources`, `--engine-jar`, and disposable
`--profile` arguments; manifests record the exact launch jar and native/policy
assembly hashes. A local overlay remains an overlay, not a clean release build.

The two scripted player drivers receive only their own connection's optional
owned-decision observations, query current source offers, and submit through
`ClientSession` and ordinary `matchAction`. Polled campaigns explicitly select
`ServerAuto`, sharing the shipping client's non-rendering `PriorityAttention`
and `QuietPriorityPolicy`, with no own-turn phase stops. These choose production
server-owned `NoResponse` or bounded `Quiet` continuation using its originally
captured window token. A cast, trigger, declared combat or required choice still
requires attention; Quiet cannot refresh its token to acknowledge that change.
The script neither evaluates a policy nor sends a replacement `PassPriority`
while the server owns that priority. Actual response windows and required
choices still use the ordinary policy. Explicit Take control, inspection, manual mana or
recovery withdraws consent; manual mana waits for that acknowledgement before
dispatch. Grant, withdrawal and observation-credit metadata receipts cannot count
as acceptance of that script action. Both ordinary players must witness actual
server-certified `NoResponse` passes before a completed game qualifies. Version3
manifests and summaries identify the shared `ServerAuto` policy and derive the
bot's `automatedPriorityPolicy` from the actual policy descriptor; earlier
NoResponse-only evidence cannot silently qualify it. Grant/automatic-pass counts
are reported separately by mode and must sum to their existing aggregates.
The shared client retains an armed `NoResponse` policy while a response is
`Available`, `Unknown` or unreported, but sends no new grant and leaves the exact
foreground decision usable. A later accepted `Absent` input enables that same
intent. This does not retire an actual in-flight or Held grant: its original
negative fence and receipt still govern Take control, manual mana and audience
replacement. Bots likewise skip only new impossible grants and continue to
return actual observation credit. Run the efficient client lifecycle group with
`dotnet run --project mana-native/Mana.Client.Tests/Mana.Client.Tests.csproj -c Release -- --priority-continuation-checks`;
it includes current-scope replacement, late receipts, Quiet/finite isolation,
recovery and actual-grant withdrawal controls. The native `server-auto` headless
group also exercises the visible response gesture and ordinary polled owner.
Across all four natural rotations, at least one actual original-token Quiet
window must have accepted consent and certified progress. A seat which never
encounters such a window does not invent one. Exact token, interruption, response
lineage and required-choice controls remain separate from these observed
counters. Distinct captured windows need not equal grants: explicit hold/resume
can re-grant the same unchanged original token. A rich read can supply
policy knowledge only while its full ordinary payload matches the accepted
replica. Additional rich action-source descriptions never replace that replica
or its physical card data. Changed private faces, source keys, audiences and
decision payloads retire the proposal. Their policies never borrow the
host's bot observations. Client admission, provider acceptance and resolved
effects are recorded separately. Scripted human seats do not supply actual
human UX acceptance. The ordinary CI mixed-lobby prefix and its deadline remain
unchanged. The same engine job additionally runs the existing 16-turn/45-second
campaign smoke in polled/background mode, requiring all four roles to develop and
accept commands, public cohorts to agree, and evidence owners to drain and retire.
The polled owner waits for queued client/evidence work or its existing poll,
stale-observation and match deadlines. Notifications never apply work; the same
serial owner still pumps clients and drains the evidence FIFO. The 50/120 ms
poll cadence and match limits remain unchanged. Controls cover both sides of
the enqueue/wait race, cancellation, close/retirement, external ingress, FIFO
application and canceled-timer cleanup.
Like the native update loop, the scripted owner prepares current Auto or local
decision work before starting another due poll. A poll which completes after
its cadence must not immediately start a replacement poll ahead of that accepted
decision. A controlled delayed completion verifies current owned evaluation and
one ordinary command; the previous poll-first order fails that regression.
Full private proposal/receipt records remain in the compressed evidence trace.
Their serializer reuses a UTF8 record buffer instead of allocating a UTF16
string for every large replay. A failed serialization commits no partial row;
the existing decoded records and order remain byte-compatible. Local capture
allocation measurements do not establish a full-game throughput result.
Returned-batch handoffs also retain a bounded private scalar digest of owned
seat/revision/board state and public player IDs/elimination flags, constructed
and serialized by the existing evidence owner. No cards, action/decision handles
or consent tokens are duplicated. The test provider records one scalar control
completion span with its start, return-cycle and captured completion time.
This metadata never changes consent receipts or gameplay acceptance accounting;
overflow or retirement latches an explicit evidence fault while preserving the
original provider result/exception. The normal owner drain still fails incomplete
qualification. The existing FIFO capacity and ordering remain unchanged.
`--smoke-headless-presentation --presentation-group polled-evidence` focuses
these checks; the full native inventory includes them. Its bounded recorder-only
workload writes `polled-full-game-contracts/progress-cost/recorder-cost.json`
inside the chosen profile, with actual raw/compressed bytes and owner-drain
elapsed costs. These costs include serialization, validation/projection and I/O;
they are neither CPU measurements nor a game-throughput comparison.
Observer-lifetime regressions keep a viewer connected after actual elimination,
publish history beyond the ordinary tail, and acknowledge only its consumed
prefix. The delivery window must compact while surviving players continue.
Client and bot controls retain presentation pauses, closed/retired epochs and
replay refusal, and prove that loss never enables policy work or a new grant.
`AutomatedPriorityContinuationTest` exercises the same read-only bot ACK boundary
through actual rules loss, independently of lost-actor grant refusal.
The independent required `mixed-game-qualification` CI job additionally runs all
four `natural` rotations against the exact immutable package and source-bound
harness, then the actual110-trigger rules/presentation workload described below
and the ordinary consuming-source payment witness.
That witness authors one manual Crystal Vein activation while the real Auto
button remains offered. The normal ordinary source reader and client dispatch
must accept its current route without an explicit output; all other decisions
delegate to production policy. It is a manual-path regression, not a policy-strength assertion.
Its20-minute job limit does not change the existing20-minute engine matrix or
either scenario's original limits. `scripts/mana-table/mixed-game-qualification.cjs`
checks retained outcomes, four distinct physical roles/deck rotation, public
cohorts, ordinary receipts, Auto progress, retired evidence owners and exact
engine/harness/package provenance before the Windows aggregate can publish.
Mixed-game results also retain a bounded scalar owner-stage ledger: observation
attempts (including superseded reads before a counted step), separate host/guest
reads and dispatches, automated history drains, owner waits, and the last captured
new public-board cohort. Per-stage maxima survive eviction from its 32-span
tail. Timestamps share the recorded monotonic frequency; these are elapsed owner
intervals, not CPU measurements. `ActiveElapsedMilliseconds` stops before failure
capture or cleanup, while `ElapsedMilliseconds` retains its existing end-to-end
meaning and `CleanupElapsedMilliseconds` reports the difference. Repeated polls
and evidence handoffs do not establish rules progress or game completion.
`MixedGameProgressChecks` covers superseded-read churn, a long stage surviving
tail eviction, immutable snapshots and cleanup-time separation with a fixed
clock in the existing configured/full headless lane. This evidence does not
change the four natural-outcome requirement or any match deadline.
Each ordinary audience retains its own observation turn: a superseded host read
still allows the guest's queued publication/poll/ACK work to run, and vice versa.
That incomplete round receives no new policy-dispatch or comparison credit;
other failures still abort immediately. Controlled real-driver ports check both
directions and repeated retirement without launching another engine game.
The scripted ordinary drivers also retain normal-return acceptance time and a
bounded authority-wait witness. Identical successful polls cannot reset their
45-second fresh-authority guard. A validated newer owned stamp or retired input
ends that wait; metadata freshness does not establish a rules consequence. This
guard belongs to automated test scripts and does not add a human decision timer.
Version4 admission also requires actual acknowledged `NoResponse` grants and
certified automatic passes for both configured bot IDs in every rotation. Their
closed per-owner records carry the exact game and provider epoch, separate
control counts, and retired ownership after disposal; the result and teardown
must agree. These records never count as gameplay acceptances or invent policy
decisions. The controlled fanout's bot port does not expose this optional
capability, so its 220 explicit bot queue passes retain their original meaning.
Failed bot receipt admission identifies the exact rotation, physical seat and
failed fields; valid retirement cannot substitute for missing grants or passes.
Missing rare required-mechanic witnesses remain explicitly Inconclusive; absent
causal integrity/role evidence, any mechanical failure, or any incomplete natural
rotation fails this gate. This never substitutes `natural` for the stricter
`release` causal-mechanic profile or supplies human UX approval.
The separate real 50-trigger cadence journey retains its 30-second/2,048-step
budget and 100 ordinary bot passes. Its two trusted finite clients may submit
finite consent through the scoped automated transport while policy proposals
remain forbidden from granting consent. A rejected client command is captured
and raised from the owner loop immediately, preserving the original cause.
The automated-priority regressions require one rich observation for an unchanged
ACK/grant/held-withdrawal chain and a fresh rich observation before policy work.
They advance the board, action signature and input independently, change pacing
between controls, and deliver actual child-process ACK replies out of order.
Metadata receipts cannot install policy scopes or revive a replaced input.
The optional compact-control wire route must exercise those same owner, cursor,
epoch, withdrawal and fresh-rich-read checks. Require schema-version-1 closed
keys, integer/range/enum validation, malformed and duplicate-field rejection,
negotiated selection and the unchanged older-engine rich-decoder fallback.
Java checks must reject gameplay, Quiet and finite commands before admission,
derive the receipt from the exact captured action result rather than a later
publication, and prove that no private card/action graph enters the receipt.
Unknown or lost current-world replies remain uncertain failures; they cannot
cause an automatic full-action fallback or replay of positive consent.

Bot response preparation must cover the production Java controller and wire
decoder, not merely an authored `PriorityPayload` containing `Absent`. Initial
external `Unknown` becomes an actual completed `Absent` or `Available` scan
through the separately negotiated, current-input preparation control while
continuation remains Idle, sequence stays zero and the actual priority input
remains active. A distinct Prepared receipt cannot become a policy observation:
the host obtains a fresh owned rich frame before granting or proposing an action.
Duplicate attempts and metadata-only revisions do not repeat expensive scans;
changed input/source/activity, stale or foreign scopes, retirement, pacing,
capability absence and lost replies need their own controls. Ordinary human
initial scans and legacy external FullControl remain separate cases. The
natural campaign must still witness actual positive bot grants and certified
passes; completing games through ordinary policy passes does not qualify Auto.
The native `priority-responses` group exercises the actual child-process codec
and host using authored wire frames. The headless engine journey separately
reuses its warm production JVM for a four-bot, basic-land opportunity with a
45-second active watchdog. Ordinary policies must observe initial `Unknown`,
prepare actual facts, obtain a fresh `Absent` read and receive a real certified
pass; preparation's before/after consent fields must remain unchanged. This
small controlled opportunity does not replace varied natural games or certify
strategy. `--smoke-priority-responses` exposes the same journey for diagnosis
with matching harness, production engine and resources; retain its runtime
provenance and result files in a fresh disposable profile.
The same controlled engine journey must read the bot's real history immediately
after Prepared, before another rich observation, while old gameplay/grant scopes
remain retired. Separate process tests hold history replies across same-audience
refresh, audience removal and reappearance, malformed batches and world/process
replacement. Continuous ownership survives an ordinary refresh; an old in-flight
read cannot borrow a new lease after retirement. Foreign audiences and changed
history game/viewer/cursors remain rejected. This distinguishes a journal's
reading lifetime from permission to answer the current decision.

The campaign's `PublicProjectionPreparation` owns bounded derived evidence for
the actual bound audiences. Batch validation, pair comparisons, cohort tracking
and terminal equality share it. A cache hit requires the exact same immutable
`GameSnapshot` object; a fresh object is normalized again even when its game,
board and revision numbers match. Each known audience retains at most one
current frame reference. Unknown audiences use the uncached path so preparation
does not invent ownership or change the caller's refusal order.
Public facts and local execution correlations are prepared independently on
first use, preserving each existing check's order. Every group/pair comparison,
per-owner baseline, cumulative correlation merge and rollback check still runs.
The prepared values carry no private graph or action authority. Their reuse
cannot replace the exact raw rejected batch, original exception or first-failure
capture. Operation-count checks verify reuse and bounded retention, alongside
fresh same-revision contradictions, private-only refreshes, conflicting
correlation unions and failure-capture regressions. Counts describe avoided
normalization work, not additional compared frames or completed games.

`--smoke-polled-mana-output` uses the same source/package arguments as
`--smoke-polled-fanout`. It opens an actual TCP two-human/two-distinct-AI table;
a private pregame bootstrap supplies Foundry Inspector, Wastes, Crystal Vein
and Power Play. The declared fixture script keeps each opening hand and then
delegates every subsequent decision to the production casual policy. Both
ordinary owners use explicit `FullControl`; campaigns explicitly use
`ServerAuto`, and targeted controls retain `ServerNoResponse`. This payment witness cannot supply their required Auto
evidence. The45-second active/90-second total ceilings cover actual payment
through current ordinary source handles: sacrifice Crystal Vein for two
colorless, tap Wastes for one, spend three and resolve one Inspector. Committed
typed history must attribute these resources, both ordinary replicas must stay
coherent, and all admitted inputs need provider receipts without recovery.
Exact candidate engine/fixture/harness/policy hashes and source receipts are
required by CI; its private frames, source queries, commands and history stay
in `polled-mana-output/`, outside release downloads. This controlled resource
fixture establishes neither a natural outcome nor human UX approval. The
graphics-free client suite separately retains the exact CI decision and rejected
command that exposed the consuming-output defect, plus flexible, bundled and
missing-capability controls. Funding descriptions alone never authorize a
`ManaOutput` override; its exact advertised `QuickMana` capability is required.

One bounded, ordered inbox transfers immutable policy, observation and receipt
events to the campaign's evidence owner. No-match polls before the first owned
batch update scalar idle counters without filling the queue. Empty batches after
owned activity withdraw prior bot views and remain visible lifecycle losses.
A returned bot batch becomes processed evidence only on the sole worker's next
observation entry, once per return sequence. Overflow is an explicit evidence
failure. Final captures precede AI cancellation and join, client retirement and
connection disposal; guarded trace closure precedes the saved result. The new
mode does not configure the shipping presentation delay and does not qualify
visual tempo. Focused configured/full checks exercise these actual driver and
inbox paths, including held reads, source queries, rejection and retirement.

Public checkpoints compare exact game/board cohorts across all audiences,
including turn/phase, identities and attachments, graveyard/exile contents,
stack order/controllers/targets, and combat assignments. Hidden hand/library
contents stay private. `StackTargetProjectionTest` uses a real Manifest setup
effect and paid Path to Exile to compare anonymous target references across all
four seats and the spectator. It also exercises actual departure reveals/search,
hidden-zone exclusions and the retired-target guard without rebinding a moved
card to its new occurrence. Hidden hand/library
contents, private offers, prose and source portraits are excluded. A bounded
cohort cache also catches contradictions between repeated observations of one
audience. The comparer processes each accepted immutable frame once, skipping
only the identical retained object. Fresh same-board objects still undergo every
public/correlation check. Per-owner baselines survive bounded global cohort
eviction, and an omitted optional reference cannot erase a prior admitted join.
Forty thousand repeated script samples plus fresh contradictions, private-face
changes, cache eviction and correlation controls exercise this boundary without
making the natural games longer. Stack execution references are optional audience-admitted correlation,
not universal public fields: each supplied reference must join a structurally
valid local admitted frame. Historical actor, source-generation and execution-kind
metadata do not redefine current stack control, visibility or spell-wrapper facts.
References exposed by both audiences must agree; an absent spectator reference
does not erase a previously admitted cohort mapping. Full snapshots, decisions, receipts and policy replay cases stay in
explicitly private artifacts. Typed natural outcomes must be present and agree
across all four audiences before lifecycle teardown. No forced concession,
cutoff, passive-prefix completion or unrun rotation counts as a successful game.

Printed name/type/mana on a current stack spell's portrait are not an independent
comparison gate yet: the existing stack source field can also describe historical
ability sources, and current-spell provenance has not been established for every
producer. Stack occurrence, controller, spell/ability status and public targets
remain strict; this portrait-identity gap is unproven coverage, not a reason to
infer identity from card names.

The collector pins the actual ready lobby's selection identities and exact saved
semantic deck versions, derives physical slot/player mapping from each owned
initial command zone, and reuses the existing bounded causal-mechanic collector.
Ordinary player history is read through its own history connection; bot history
keeps its host-only port. The summary distinguishes supported/observed,
unsupported, missing and contradictory per-deck evidence. Human review stays
pending rather than being inferred from a natural winner. Negative controls
reject missing roles, private leaks even with equal public facts, erased mechanic
requirements, foreign deck versions and cutoffs that otherwise look successful.

The normal full/configured presentation checks include actual child-process
own-observation race/codec controls; Java `OwnedDecisionObservationTest` covers
real mixed TCP ownership, ordinary offered actions, replay rejection and
reconnection. `CostBufferOwnershipTest` covers actual paid tap/counter refunds,
zone/LKI trigger consumers and direct resolution costs under copied-buffer
interference. These focused regressions complement full games rather than
waiting for rare interactions to occur randomly.

`TableCompletionPolicyTest` retains a real drain/phase journey: both connected
humans lose while two bots survive, the next actual phase must continue, and a
later rules loss produces a typed winner. Solo stopping, explicit close and
faults remain separate controls. `CooperativeObservationCompletionTest` overlaps
an actual cooperative terminal completion with an owned state read using latches
in an isolated child. It requires completion, durable progress and actual table
retirement, so a deadlocked rules worker cannot strand the main test JVM or pass
merely because a timeout elapsed. Both run in ordinary Java test discovery.

`SourceActionDomainTest` also follows an actual manifested creature through an
ordinary owner read, source query, payment, reveal acknowledgements and physical
turn-face-up transition. It keeps the public permanent masked until that action,
checks read-only known-face data, opponent denial and old-reader/receipt
compatibility, and rejects invented actions for a manifested noncreature.
`MorphSourceQueryPurityTest` separately records a real morph eligibility query's
copied-card event and unchanged live input; the candidate must retain complete
owned action coverage without that false event. A real live turn-up must still
publish the canonical event and revoke prior authority. The test does not claim
every probe or global allocation counter is pure.

The normal-table private-face reading journey also runs through ordinary
pointer input, `SourceActionSession`, `ClientSession.Submit` and a real connection
receipt in the existing headless presentation harness. Negative controls retain
revoked, stale and opponent-denied behavior; the known printed face never
becomes a physical hit or command source. The existing rendered card-states
queue checks the reader, Rules, physical current stats and concealed opponent
at 1000x740 and 1540x980. It uses an offline patterned art fixture, not production
Scryfall artwork or human UX acceptance. Reader composite occlusion tests retire
covered soft seat-label paint and hit targets while keeping clear readouts and
their stable layout reservations.

The source team-simulation slice reuses that campaign. Java
`ConfiguredSimulationTest` exercises actual registered teams/player bindings,
independent resources and private audiences, invalid-request preservation,
stale scopes, legacy free-for-all and a typed team-concession lifecycle result.
Concession is not natural policy qualification. Native client/wire/process
regressions reject unsupported or malformed configured starts and wrong actual
rosters before any policy answer. Both empty and full `starting` publications
remain unready until the producer commits its owned/public cohort; wrong teams
still fail immediately. Rejected lifecycle requests and delayed old observation
responses must preserve the newer accepted scope. The `configured-simulation` presentation group
and full graphics-free/native suites include those checks.

`ConfiguredSimulationEngineJourney` runs in the existing source-bound production
engine smoke and has a standalone `--smoke-configured-simulation` route. It uses
an explicit symmetry control to check nonadjacent teams, actual slot/player
mapping, all four private audiences, public parity and a real policy action.
That short control does not claim varied-deck quality or natural completion.
The source-bound fixture lane separately exercises useful resolved ally benefit
and useful enemy removal through normal policy, costs and rules. Pregame fixture
setup remains absent from the shipping command pipe.

The cooperative ally-benefit golden follows the actual accepted allied target,
including a creature cast after fixture setup. Its pre-dispatch receipt retains
the counter baseline; exact-source payment, execution-correlated resolution and
counter change, and the target's actual board state must all agree. It does not
require one named starting creature to receive the counter or survive unrelated
combat. Receipt regressions reject foreign seats, non-allies, cost selections
and missing owner, execution, target or baseline facts. The enemy-removal golden
keeps its declared lethal target and surviving ally/nonlethal enemy checks.

The AI release evaluation includes the existing fourteen goldens and three
Gitrog upkeep cases: one legal land, several legal lands, and no legal land.
The ordinary policy must pay a current land cost, keep Gitrog, and resolve its
draw plus the draw step; the no-land control must let Forge sacrifice Gitrog and
continue. These controlled proofs do not claim strategy qualification.
`typed-return-vigilance-elimination` uses a test-only
pregame fixture supplies six printed 2/2 vigilance creatures, Crossroads haste,
Power Play's first turn, three single blockers, and a remaining prowess creature
and zero-power defender. Normal policy inputs must stage six exact current
attackers, commit three real blocks, and produce attributed combat damage and
the target's elimination. Authorized actor activity supplies combat impacts;
the independent spectator supplies board, blocks, elimination and untapped
survivor proof, with spectator activity remaining empty. This controlled partial
game supplies no natural-game or campaign-deck qualification credit.
Attack and block declaration IDs remain separate owned input scopes. Exact
cohort and block pairs, the first actor turn and the declared fixture's absence
of extra-combat/extra-turn effects delimit this combat; the test does not invent
a shared spectator or engine-wide combat identifier.
Diagnostic errors, policy review findings and evidence capture failures prevent
a pass. Graphics-free controls require empty diagnostic evidence and preserve
the original provider exception when a secondary report write fails.

The required CI engine suite also runs `--ai-typed-return-golden` against the
verified fixture launcher, production dependency, packaged resources and exact
source manifest. Its private `typed-return-golden-checks` evidence is retained on
failure through the existing JSON/log/gzip artifact rules. The 30-second golden,
10-second/4096-unit policy allowance, existing thirteen cases, four natural
160-turn/180-second release games, and CI job limits remain required.

For varied team play, run the compiled native test driver with the normal fresh
profile/runtime/resource arguments and:

```text
--smoke-ai-campaign --campaign-profile cooperative-smoke
--smoke-ai-campaign --campaign-profile cooperative-release
```

The first profile runs two 32-turn/45-second cases; the second requires natural
typed outcomes in two cases, retaining the existing 160-turn/180-second ceilings.
Both rotate the four existing versioned campaign decks into different alliances.
The default `smoke` and explicit `release` profiles keep their free-for-all paths.
An unknown profile fails rather than silently selecting another format. Use the
fixture launcher plus `--production-engine-jar` for the existing runtime identity
checks; an external resources path alone remains unbound to a release package.
Exact-source CI supplies package/source binding independently of a local run.

Version-2 campaign manifests record source hashes, workshop semantic versions,
saved assignment tokens, configured teams/bindings and runtime provenance.
Results add per-deck required mechanic evidence. Offers, accepted commands,
observed effects, missing evidence and natural outcomes remain distinct. A
generic board tag from another deck never satisfies a required witness; an
unobserved branch stays unqualified. `not-instrumented` identifies a defining
branch whose verifier is not implemented in this slice; `not-observed` means a
supported verifier received no sufficient evidence. Universal cost/ownership
integrity failures remain separate from applicable per-deck coverage, and an
observed failure fails the overall campaign. Preserve the first failure/cutoff and its
private replay evidence. A cutoff does not score a draw, certify a deck or justify
increasing the budget. Per-deck mechanical coverage, source/runtime binding,
natural games and human review are separate gates. Eight candidates, six families
and future encounter/boss definitions remain targets rather than passed checks.

### Causal mechanics and development timing

`AiCampaignQualificationChecks` also protects the accepted-action evidence pass
while its per-frame execution lookups replace repeated linear history scans.
Keep the original occurrence order, first-occurrence lookup behavior, missing-ID
and transition-boundary results, sibling budget-root associations, independent
roots and later terminal outcomes. All action/event comparisons and the separate
causal ancestry verifier still run. Fixed-input performance diagnostics establish
lookup work and output parity; they do not establish an end-to-end game-speed
claim or permit a wider natural-game deadline.

`AiCausalMechanicEvidenceChecks` runs through the existing `configured-simulation`
headless group and full native suite. It exercises automatic source payment,
explicit choices, cancellation after a committed subcost, fresh occurrence
binding, sibling/foreign/nested draws, redaction, duplicate polls and bounded
retention. Missing execution baselines cannot anchor new attempts. Activity IDs
deduplicate exact events but do not imply a continuous audience history; the
provider has no activity lower-retention watermark. A witnessed positive chain
does not certify that every intervening event was retained.

The normal packaged `ExecutionEngineJourney` now includes Toothy alongside Pir
and Skulker. Its existing `--smoke-execution-journey` local route consumes the
same campaign verifier, requiring automatic Mare counter payment without a
SelectCard callback, an attributed resolved draw and the distinct Toothy/Pir
counter chain. It writes private `causal-mechanic-witnesses.json` below its
`execution-loch-mare` profile directory. The controlled pregame permanents do not
qualify a campaign deck. Java `CounterCostExperienceTest` separately retains the
actual mixed-counter selection/cancellation journey.

`AiDevelopmentTimingRegression` runs in the normal graphics-free client suite.
Java `ActionPhaseRestrictionTest` checks actual current Rhys and draw-step-only
Well of Knowledge routes, including the latter's disappearance in main phase.
Native automated-wire tests preserve absent/null timing facts, round-trip true
and false, and reject malformed values. The additive field never supplies a
future action handle.

Java `AiDevelopmentTimingJourneyTest` compares two scripted rules journeys with
declared identical resources: an early upkeep March and waiting for the actual
draw/main, offered Plains and fresh cast. It records actual X, mana spending,
tokens and untapped Convoke creatures. Its eight-card library is a deliberate
test fixture, not a valid shipping Commander list or deck qualification.
Offline policy evaluation of a captured decision proves a proposal only; the
scripted counterfactual proves those actual rules consequences only. Mixed
human/AI review and general strategic quality remain separate pending gates.

### Historic untaps and explicit colorless payment

`AiCausalResourceEvidenceChecks` extends that same verifier in the existing
`configured-simulation` group. It covers actual historic casts, direct trigger
ancestry, committed untaps, explicit `C` bills and spending, generic-payment
negative controls, restoration, cancellation, redaction, archive gaps and
completion ahead of the current public cohort. `ResourceEvidenceWireChecks`
validates the additive live/archive facts. `AutomatedHistoryProtocolProbe`
exercises actual child-process negotiation, audience validation and delayed
responses across lifecycle replacement. These are evidence and boundary checks,
not another rules simulator or a strategic-quality result.

Java `TraxosExecutionJourneyTest` exercises the real historic trigger, ordinary
upkeep untaps and a stun-prevented untap. It distinguishes an Adventure cast from
the historic creature face of the same physical card. Run it with
`AutomatedHistoryTest`, `MatchActivityTest`, `MatchHistoryTest`,
`PlaytestObservationsTest`, `ExecutionDisclosureTest`,
`ActionOperationProjectionTest`, `SourceActionDomainTest`,
`ConfiguredSimulationTest` and `AutomatedSeatBoundaryTest` in the existing API
reactor lane. Preserve first failures and report results by actual invocation;
stale Surefire files do not belong to a later focused run.

`AiResourceQualificationJourney` reuses the initialized fixture engine in the
normal source-bound headless engine smoke, with an optional local
`--smoke-ai-resources` route. Its declared pregame fixture supplies eight Wastes
and a nine-card runtime library with duplicate Mind Stone and Spatial Contortion
copies, guaranteeing both in the initial eight draws and leaving one real card
to draw. Scripted ordinary commands cast Traxos using
generic mana, then Mind Stone to trigger its actual untap, then Spatial Contortion
with an explicit colorless requirement. Archived receipts must distinguish the
generic negative control from actual `C` consumption. After the original three
casts and eight paid Wastes are verified, the driver plays a genuine hand Wastes.
The unfiltered production policy then chooses and pays for Mind Stone's sacrifice
activation. The shared causal reader requires its exact source sacrifice,
resolved activation, attributed one-card draw and public hand/library change.
`AiConsumingArtifactEvidenceChecks` and the campaign tracker checks protect wrong
actors, sources, stages, unrelated draws, cancellation, retention loss and credit
to another deck. This is the first supported consuming-artifact witness, scoped
to a positive draw; other consuming outcomes remain unproven.
The saved Commander list is legal; the deliberately shortened runtime is a test fixture. This does not
qualify a campaign deck, prove AI strategy, or replace mixed human play review.
External resources alone remain unbound; exact-source CI establishes package
identity separately. No test cutoff becomes a draw or a reason to extend budgets.

`NativeSmoke` then reuses its four warmed clients and original four-minute match
deadline for `MixedLobbyEngineJourney`. Two connections leave after the existing
four-human match; the retained host/TCP guest start another match with distinct
green/red AI decks. Automation is configured before opening the table. The
journey derives actual human IDs from their viewer frames and bot IDs from
host-owned audiences; ordinary free-for-all snapshots do not promise lobby
participant UUIDs. It checks private disclosure, same-board public projections,
owned history access, real bot development, host concession and subsequent bot
progress for the remaining guest. Exact stale TCP source offers are reobserved
within the original deadline, never replayed. `mixed-lobby/prefix-results.json`
is a bounded integration result; private observations stay separately labelled.
The human connections are scripted and supply no human UX, natural outcome or
deck-qualification credit.
The same required `NativeSmoke` route then runs `PolledMixedLobbyEngineJourney`
within that original deadline. Its actual host and TCP guest use default
`ClientSession` lobby/match polling while one background `AiTableHost` shares the
host's provider. Human scripts submit only current ordinary source/decision
commands; they receive no private bot windows or rich observation injection.
A one-shot gate delays delivery of a real host poll while an ordinary command,
guest polling and background bot discovery continue. The prefix requires real
human/bot development, known command receipts, monotonic private-safe player
frames and coherent public boards, then releases the gate and tears down the
owners. `polled-mixed-lobby/prefix-results.json` records this bounded concurrency
evidence; its snapshots and policy receipts remain private. The local
`--smoke-polled-mixed` route invokes the same helper, not an alternative gate.
Its format3 receipt totals are cumulative: a provider ACK is confirmed only
when the sole serialized AI host enters its next ordinary observation, after
processing the prior batch. Neither ACK alone nor zero executing calls is that
confirmation. The default128-record per-seat history remains a bounded
diagnostic ring; its eviction cannot erase a prior processed nonpass witness or
be compared with lifetime ACK totals. Successful counters are frozen at the
qualification check, with a separate pre-cleanup sample. This evidence does not
mean that an input was consumed or authorize reusing an earlier offer.
The same prefix now exercises actual `TablePresenceSession` exchanges through
the host and TCP guest, with the same two real AI decks and unchanged 45-second
prefix/original match deadline. After development, scripts briefly hold a real
human's ordinary priority while polling and AI discovery continue. A Standard
warning clock runs throughout the hold. Two changing public battlefield
occurrences must reach the other human; rules/decision/stack/activity/execution
facts, both history cursors and clock identity/limit/strikes must remain stable,
allowing natural elapsed time. Ordinary reconciled commands then resume.
Its receipt retains single-flight/aggregate four-Hz traffic bounds and measured
provider/command latency. Worker scheduling does not imply a strict physical
250ms gap or a zero head-of-line guarantee, and any actual overlap is recorded
separately. Missing current provider capability fails this gate; older-provider
fallback is tested separately at the optional client boundary.
Background discovery is serialized by one `AiTableHost` per provider. Same
healthy-process world replacement supersedes a read without faulting that host;
engine-process failure, malformed current data and command failures remain
failures. The configured-simulation child probes retain old success, malformed,
superseded and null replies across a new world and its fresh command scope.
These checks do not establish arbitrary independent same-world multi-reader
merging of automated authority; cancellation and retirement still belong to the
single composition owner.

`AiHostLoopRegression` drives the real background loop with timer-controlled
provider replies. An accepted submission immediately requests a new observation;
same-board resolving and the identical old stamp grant no replay and retain the40 ms idle
wait. Fresh authority, the real2.4-second announcement pacer, rejected/unknown
receipts, mixed-seat failures, cancellation and lawful foreign-human waiting
remain separate controls. A clock-only old-loop baseline preserves its
unconditional40 ms wait while exposing the same existing operation clock. These
authored transport checks establish scheduling and authority, not engine input
consumption, throughput or a fix for a retained CI cutoff.

The focused client command `--ai-host-loop-checks` runs that same regression;
the ordinary client inventory and CI still include it. An additional control
retains the initial40 ms wait, then delivers a new public board in an already
bound two-AI game: it requires an independent fresh read at the same clock
instant before a new exact owned prompt can produce one command. A controlled
mixed-table case with actual production policy likewise requires an independent
current priority prompt; it is a scripted C# transport/clock control, not a rules
game. Privately known living owners cannot disappear into a partial batch.
Repeated partial/inconsistent batches followed by B50/B51 cannot erase a retained
B100 high-water; complete catch-up baselines before strict later progress. A
legitimate single living private owner may coexist with humans; proven-eliminated
private viewers may retire. New bindings baseline, and a slow held read stays
serial without timer-driven spinning. Negative controls preserve
backoff for omitted/inconsistent rosters, unchanged or metadata-only
boards, new/retired/reappearing scopes, one remaining player, rollback, faults
and rejections. A shipping two-AI2.4-second pacing case with current priority
observation frames admits no evaluation, command, ACK or grant through2399 ms;
its later known-retired ACK cannot manufacture consent. A separate mutable
pacing control closes during the board step and requires the final readiness
check to suppress the hint. The45-second accepted-input watchdog and all source,
operation and qualification limits remain unchanged. These deterministic checks
prove the responsive-host behavior; the retained CI timing spans mix provider,
automatic-control, scheduling and evidence work and do not identify a measured
share of the cutoff attributable to this change.

The fixture-backed `--smoke-headless-engine` lane also invokes
`PolledFanoutEngineJourney`. Result format3 declares the new phase contract
`setup45-active-match90-total135-stall15`, version1. Setup's fixed45 seconds now
include provider initialization, AI enablement, imports, lobby membership, deck
selection, readiness and binding. Every returned setup operation is checked
before dependent work. The fixed90-second active-match clock begins immediately
before invoking `StartAsync`, including that method's own lobby preflight and
its acknowledgement wait. The acknowledgement is checked before any match
continuation. Capturing the actual110-trigger queue arms the unchanged15-second
semantic-progress watchdog without restarting active time; final history and
resource checks must also finish before completion. The original monotonic
origin and absolute135-second qualification envelope remain unchanged. These
are cooperative qualification deadlines, not forced cancellation of an
in-flight provider call or a limit on teardown wall time.

This is an explicit qualification-policy change: it tightens setup relative to
the former provider-only45-second phase, and relaxes match completion by the
time spent in lobby setup relative to the former provider-return origin. It is
not a demonstrated game-speed fix. Format2's provider-readiness and
active-journey fields retain their old meanings; they are not reinterpreted as
the expanded setup and active-match phases. Native405 remains a failed109/110
cutoff, even though its mutable terminal sets later serialized110 during
cleanup. New metadata records provider initialization separately from setup,
match-start request separately from acknowledgement, the active origin and
the versioned phase contract. Private evidence now copies terminal sets,
source-action lists and receipt/error/trace collections before cleanup. Those
asynchronous samples are pre-cleanup evidence, not an atomic deadline snapshot;
the clock's credited common-terminal count remains authoritative.

The earlier45-second workload cut off an
actual CI run at90 of110 resolved triggers with no provider or AI fault; its
largest observed queue-front receipt gap was conservatively under1.81 seconds.
This is a test case budget correction, not a game-speed fix or a job/opening
watchdog change. A later master396 sample completed provider startup at24.526
seconds, the table at30.631 and its cast at43.641; it was still resolving when
the former combined startup/preparation cap expired at45.171. That failed sample
stays preserved. The subsequent format2 policy separated provider startup and
shared90 seconds between lobby preparation and queue resolution. Under the new
contract, active match preparation has its absolute deadline; it cannot report terminal progress before
the actual queue is captured. Only
new captured terminal execution receipts observed by both ordinary humans reset
the stall timer; polls and board revisions do not. Neither late progress nor
late completion can qualify an expired workload. Fake-clock checks in the
existing configured-simulation/full headless lane retain the historical
healthy-prefix counterexample, revised-phase interval examples, delayed
initialization/capture, absolute and stall deadline controls. Actual start-wrapper
checks reject expired setup without sending Start and reject a late start ACK
before continuation. A capture near active89 seconds cannot reset90 or135, and
a pre-cleanup109 sample cannot mutate when cleanup later admits110.
The original16 assertions and resource receipts are unchanged;
one additional setup assertion verifies the declared starting-player rule.
The background host uses the shipping `TimedAiHostPacing` at2.4 seconds, so the
real optional-payment and counter-trigger cohort must also retain its expected
cadence. Policies still evaluate fresh actual decisions; this integration gate
does not attribute a player's slowdown to pacing without separate evidence. Its test-only
pregame bootstrap supplies Toothy,54Memnites and five Forests to the host,
Mind's Eye with no funding to the real TCP guest, and two distinct legal quiet
AI lists. The host also registers the real Power Play conspiracy: its pregame
rule makes that host the actual turn-one starting player, checked before the
ordinary cast. The first paced sample reached the host's turn four and exhausted
preparation after earlier ordinary turns; that failed sample remains preserved.
This declaration changes neither AI strategy, shipping pacing nor the fixed
clock envelope. The deterministic host library is a controlled fixture, not a legal
deck or deck-qualification witness. Both humans retain default `ClientSession`
polling; the real background AI host shares the host provider. One ordinary
Shamanic Revelation cast must draw55 cards, publish110 distinct triggers and
resolve the exact queue through two independently armed `FiniteResolutionIntent`
owners. Every unpayable optional cost uses its current certified offer; a
previously answered command is rejected against a later real offer without
another RPC. Exact hand/library changes,55Toothy counters,55 declined costs,
220 certified human passes,220 accepted bot passes and typed spell-payment
history are checked separately from trigger outcomes, which must all resolve.
The scenario selects the existing1024-record per-seat AI history option to
retain its complete bounded receipt window; the production128-record default
is unchanged. Aggregate ACK totals cannot be compared against an evicted ring.
The existing real cadence journey also covers the clock-based presentation
policy separately.
`polled-fanout/result.json` records the bounded result and runtime provenance;
hands, current handles, bot history and full audience snapshots remain in its
private evidence files. The nested fixture launcher is derived only after
verifying the original fixture/production dependency, retains byte-identical
allowlisted fixture classes and records both original and derived manifests and
hashes. It never enters the shipping package or substitutes its hash for the
original source receipt. The local `--smoke-polled-fanout` flag invokes this
same maintained journey. These checks establish this declared mass-trigger
composition, not natural-game completion, strategy quality, all interactions or
human gameplay approval.

The ordinary human clients retain every distinct complete accepted immutable
playing payload from before the cast, with its original first-callback monotonic
offset. The receipt callback only queues the reference/time into a64-entry pending
journal; a separate consumer compares fresh same-identity payloads. Reference-equal
adjacent callbacks need no comparison. Other adjacent callbacks share a checkpoint
only when the complete serialized payload is equal; changed private faces,
activity or execution correlations remain separate, even at the same revision.
The consumer caches the previous comparison payload to avoid serializing both
sides again on every duplicate. The pending journal cannot block receipt delivery.
Overload, comparison failure or whole-stream exhaustion records an explicit
capture fault, surfaced by the journey owner's next guard. A fault cannot become
a passing truncated replay. Admission freezes when the rules clock stops, before
consumer draining, persistence, display replay or cleanup.

This finite fanout now has an explicit whole-stream quota of two512-checkpoint
windows per human (1024 distinct references), at most16 storage parts and512MiB
of serialized recording files. Two windows are the smallest page allocation that
retains the observed513th checkpoint; these are evidence resource limits, not
more rules work or more completion time. The generic ProjectionRecording and
ProjectionTimeline remain limited to512 observations and64MiB per file.
A reference quota bounds object retention, not exact process memory: payload
shape and shared immutable structures affect RAM. Capture diagnostics report
pending high-water, retained references, alias/duplicate callbacks, serializer
calls/wall time, callback wall time and unretained callbacks on failure; archive
part byte counts report the separate serialized footprint. These measurements
do not establish CPU time, human latency or a causal explanation of older CI.
The pending high-water includes a just-dequeued entry until the consumer updates
its bookkeeping, so it can report65 for the64-entry channel plus that one entry.

One per-human archive stores complete payloads once across both authored review
viewports. Each page is independently validated within512 observations/64MiB;
its private manifest binds contiguous ordinals, original global timing, byte
lengths and SHA256. Playback reads pages sequentially through one unchanged
observation-only connection, application and display clock, validating monotonic
scope/execution seams. It never reconstructs an oversized generic recording or
restarts presentation at a storage boundary. Controls include the actual513th
checkpoint, same-identity payload changes, equal-time seams, stable physical
owners, changed bytes, foreign paths, bounded pending/aggregate failures and
cleanup cutoff. Overflow fails evidence rather than dropping a cast or trigger.
The closed JavaScript release gate checks the same whole-stream and individual
part limits independently. Its boundary controls admit513 checkpoints across
two bounded files, reject513 in one file, and reject1025 total checkpoints,
17 parts or an aggregate above512MiB. The original110 terminal receipts,
90-second active limit,15-second stall limit and source/package hashes remain
required.

Projection reports also retain versioned `workloadInspection` evidence from the
actual-pointer reading checks at100% and130% text in each review viewport.
Admission requires the exact two physical sources, their110 disjoint stack and
execution identities, the matching finite announcement source/execution, full
rules and exact fan inspection, current-primary glyph checks and protected
controls. A source name or the former floating-heading phrase cannot substitute
for that completed semantic inspection. These remain authored reading checks
over actual accepted snapshots, separate from original live input or human UX
acceptance. Exact55 finite-event bindings are recorded separately from painted
notices; an ordinary earlier one-event notice cannot prove captured-work paint.
Both captured physical sources must also paint their exact current primary
effect during continuous replay, identified by captured execution and source
membership with complete name/rules glyph bounds.

Both
private windows replay through production presentation at1000x740 and1540x980
with normal motion. The explicit `ClientSessionAuthority.ObserveOnly` composition
validates original snapshots while owning no commands, source discovery,
observation credit or adoption/revocation of recorded grants. Display-only finite
grouping comes from the recorded member identities and source equivalence; it
cannot create transport consent. Checks retain all110 distinct terminal IDs,
complete scene/cohort membership and physical ownership, settled Toothy counters,
the Revelation announcement and both actually painted55-trigger source headings without an
individual110-entry display backlog. These complement the separate actual
gesture/hover/Take-control interruption checks.

Replay timestamps describe actual client acceptance callbacks, with authored
viewport/settings. They do not record original pointer/camera input, GPU/artwork
timing, the original finite gesture or live presentation-credit timing. A declared
12-second final display-only drain gives queued announcements time to be checked;
it contributes no rules outcome and does not extend the unchanged45-second setup,
90-second active match,135-second total or15-second semantic-stall limits. Private
`projection-human-*/result.json` reports record that scope. CI supplies
`--source-revision` and `--source-manifest` to `--smoke-polled-fanout`, additionally
requiring exact release-package provenance; local unbound overlays remain local
diagnostic evidence.
When real rules already completed and only projection persistence/checks failed,
`--check-polled-fanout-projection '<retained-polled-fanout-directory>' --profile '<fresh-replay-directory>'`
stream-loads the retained accepted windows and reruns only production presentation.
It records original result/evidence hashes and cannot manufacture another rules
completion, change its deadlines or supply clean release provenance. CI still
runs the complete workload afresh against its unified exact-source package.

The required native verification `engine` case now runs this existing `--smoke`
route after the headless engine suite, using the verified **production** engine
JAR and resources. It keeps the four warmed clients and original four-minute
deadline; it adds no job or deadline extension. CI requires the canonical bounded
prefix report (at most 1 MiB), no recorded failure, host concession, remote
ownership checks and subsequent continuation. The engine artifact retains
`mixed-lobby-checks` JSON/log evidence even on failure. Its per-seat snapshots,
policy observations and test hands are private CI evidence and must not enter
public release assets. Source CI execution does not imply human UX acceptance.

The earlier four-client guest-Undo check waits for the actual restoration marker
and a shared newer board revision in both sequential TCP observations before
asserting exact restored sources and mana. A matching persistent restoration
marker alone does not establish a shared board cohort. The original deadline,
poll cadence and consumed-command rejection remain unchanged. The private
`guest-undo-restoration-observations.json` records the exact initial, tapped and
restored audience frames before that assertion, including timeout evidence.
The test executable also writes its exception to stderr, while retaining
`native-error.log`, so a failed CI command exposes its actual cause.

## AI release evaluation

The graphics-free client suite includes `AiDamageTargetRegression`: known five
damage against a 40/40 and a 1/1, complete versus partially known operation
graphs, candidate/seat order and seeds, marked damage, indestructible, zero
damage, and unknown or distributed recipient amounts. These compare production
policy commands against exact current target permissions. They establish
nominal recipient choice, not prevention coverage or a guaranteed resolution.
Thirteen staged-bundle checks distinguish optional unassessed damage expansion
from required targets and fully modeled fixed damage. `AiRouteRetryRegression`
adds eight lifecycle checks for accepted start, unfunded cancellation, renewed
source disclosure, distinct provider routes/copies, new turns, diagnostic
eviction and absent stable identity. Both run in the same graphics-free suite.
These guard the retained first integrated Fireball loop; they do not claim to
price additional-target costs or replace the packaged whole-seat game gate.

The repeated-activation follow-up extends those same checks through actual
session submission and typed execution observations. A completed source-tap
cycle must reopen its exact currently offered route once, while cancellation,
other-route events, missing correlation, metadata changes and restoration must
not. Controls cover observations before acknowledgement, untap before terminal
completion, repeated full cycles and retention/diagnostic-eviction boundaries.
The host control must observe progress that arrives between owned decisions.
Format1 compatibility retains the conservative guard without a witness.

Java's existing source-domain, execution-journey, disclosure and ancestry checks
cover the shared stable identity calculation and its actual preparation-to-result
projection. Native `ExecutionWireChecks` covers additive live metadata, older
frames, disclosure constraints and malformed values. `HistoryWireChecks` and
Java serialized-history controls preserve the existing schemas 1/2 without the
new field, including under serializers that emit nulls. These tests
run through their existing normal suites; source and execution identifiers never
replace current command handles. Full natural games and human multiplayer
review remain separate acceptance evidence.

The source-admission regression also retires a previously admitted execution
source while its face remains readable. The retained execution must redact its
route with its source ID. Real-engine qualification covers resolution after a
spell leaves the stack. Java history helpers decode the serialized schema2 wire
records before inspecting them; an incidental runtime map/record representation
is not the protocol contract. Privacy, cursor and behavioral assertions remain
in place across that decoding boundary.

`AiBlockRepairRegression` covers the retained packaged-game failure: an invalid
singleton with no unassigned blockers. Twenty-six policy checks exercise fresh
scopes, accepted versus rejected repair, episode boundaries, retained and foreign
assignments, unknown/malformed witnesses and 64 removals in one 1,024-unit budget.
`BlockRepairWireChecks` adds 17 decoding checks. Java `BlockRemovalRepairTest`
covers bounded search, forced blocks, bands, foreign assignments, live-state
purity and an actual InputBlock removal-to-completion journey. These certify a
bounded removal witness, not every reassignment or optimal combat strategy.

`AiDecisionQualityRegression`, `AiActionOutcomeRegression` and
`AiCombatContextRegression` add 91 bounded policy checks for complete known
optional consequences, known versus incomplete modes, physical-source versus
cast-outcome value, staged trample blocks and player versus planeswalker attack
incentives. Control cases preserve required choices, disabled declines,
card/mana choices, exploration, true permanent value and legal finishing attacks.
Seed and order permutations use the same small facts without starting a JVM for
each probe. These regressions do not supply a conditional prompt's missing
affirmative branch, combined mode-bundle utility or full-game release evidence.

The short campaign checks progress. AI release evidence also needs completed
games, controlled outcomes and recorded human review. Keep these gates separate:

| Gate | Required evidence | Insufficient evidence |
| --- | --- | --- |
| Provider and rules conformance | Exact-source Java/native checks of real current decisions, costs, allowed resources, visibility and subsequent rules outcomes | A plausible-looking frame, accepted command or a policy's own prediction |
| Policy and tactical continuations | Controlled production-policy journeys, including positive X investment through actual payment and outcome; deterministic funding/tactical regressions | A manually supplied X value alone, an offline proposal alone, or a rare draw absent from a campaign |
| Whole-game completion | Four different Commander decks in four cyclic seat rotations, each reaching a verified engine outcome before cleanup | Earlier battlefield development, a turn count, a forced concede, or a stopped simulation |
| State, authority and lifecycle integrity | Exact-board public comparisons, private-window and fault checks, plus fresh-RPC rejection of consumed scopes for every exercised seat | Cached command receipts, retained historical disclosure, or a client-only rejection before the request reaches Java |
| Human gameplay review | Recorded review of the exact candidate and findings, with reviewer, artifact identity and disposition | Pending review, passing automation, win rate, or equal damage/target distributions |

Run the manual long profile with immutable test and production artifacts in a
new private profile:

```powershell
dotnet '<immutable-harness>/Mana.Table.Tests.dll' --evaluate-ai-release --engine-resources '<candidate-package>/engine' --engine-jar '<test-fixture-wrapper.jar>' --production-engine-jar '<shipping-engine.jar>' --source-revision '<full-40-character-commit>' --source-manifest '<ci-engine-manifest.json>' --profile '<fresh-private-profile>'
```

`--engine-resources` must identify the `engine` directory of the exact candidate's
release package. The runner checks its `build.json` source revision, release
marker and engine hash, and compares the packaged `Mana.AI`, `Mana.Planning`, `Mana.Contracts`
and `Mana.Forge` assemblies with the loaded harness dependencies. It records
the actual rules-resource path and build-metadata hash. Retain the verified
package/source receipt which binds the complete runtime archive. An older
installed resource bundle or a preview assembled from external resources does
not establish exact-candidate release evidence. The packaged headless CI lane
uses these same provenance checks.

The wrapper is a test-only launcher for controlled positions using the exact
production engine. It is checked against the shipping JAR and never supplies a
shipping scenario API. The existing process initializes one JVM for the declared
controlled native goldens and subsequent games. The release campaign uses four
cyclic seat rotations, each bounded by 160 global turns and 180 seconds. This is
at most twelve minutes of nominal game budget, separate from fast CI. Limits are
checked between completed steps; an in-flight request and cleanup can extend
wall-clock time. These are test limits, unrelated to a player's decision timer.
Neither ceiling passes the natural-outcome gate. A legitimate engine-reported
draw can pass; the driver does not invent individual loss reasons which the
provider omits. It records the public state and outcome before its only
`StopSimulation` cleanup call. Forced cleanup, aborts and automation faults cannot
manufacture a finish.

The manual all-AI driver keeps its original one-millisecond idle timer. After
the existing independent spectator/privacy/parity checks and all stop checks,
strict public board progress can instead use `Task.Yield`. A per-Match helper
binds the actual game and original public roster, baselines the first validated
spectator read, and retains revision/board/restoration ceilings through invalid,
foreign or rolled-back input. Catch-up first baselines; metadata-only or
unchanged reads restore the timer. This changes no policy, private ownership,
provider request, consent, watchdog, presentation beat or qualification limit.
The next host step still obtains its own current scoped observation.

`--presentation-group ai-campaign-wait` exercises that shared wait boundary with
the actual manual host, production policy and authored independent spectator
stream. The behavior-preserving extracted timer baseline blocks at two reads;
the identical valid fixture with active yielding reaches its third independent
read and one current command without advancing the fake driver timer. An
unchanged follow-up waits again. Separate controls cover static metadata,
public roster/identity changes, B100/rollback/catch-up recovery, restoration
epochs, bounded yield counts, original wait exceptions and scalar summaries.
They reuse existing continuation/profile grading checks, not a new deadline API.
These are scheduling controls, not a rules-game result or proof of a cutoff fix.

Each game adds a constant-size `Scheduling` result with branch counts and actual
Stopwatch elapsed around the awaited timer/yield. These durations include
continuation dispatch and are neither CPU nor pure blocked time; no threshold
affects qualification. The first frozen d55 cutoff did not contain these spans.
Separate timer calibration and sparse checkpoints cannot establish its saved
time, and all previous first-attempt evidence stays unchanged.
`Scheduling` is optional additive test-report data: older reports may omit it;
persisted player profiles and IPC protocols are unchanged.

The initial real-provider conformance driver discards explicitly expired source
reads and requires a strictly newer observation of the same game before querying
again. It retains its 25-second deadline and a 16-refresh cap. An offer must match
the observed revision; no accepted command is replayed and engine revision
fences remain enforced. `SourceActionsTest` covers the queued display-publication
interleaving which can expire an otherwise unanswered priority input.
Its human and automated journeys also attempt nested mutation of actual source
query values, retain the original reply, and then execute a current Forest mana
action once while rejecting replay. `AutomatedObservationTest` replaces a real
input during the last preview funding query without first changing the displayed
revision. A separate nested source read must retain its completed domain and
usable handles after the outer read is rejected, without requiring another
publication. These cases use the real engine and existing state boundary;
descriptive values never grant additional command authority.
The resolving-publication regression casts normal Mulldrifter for its actual
four-generic/blue cost through five Island abilities and explicit pool spending.
After its real trigger receives the final priority pass, it holds the next GUI
display before publication while the actual rules occurrence has completed.
Reads must retain the committed board, activity and execution frame without
advancing revision or reviving the answered prompt. Releasing that display must
publish the empty stack, completed trigger, actual draw-two history and new
priority for every audience; a fresh pass proves normal continuation. The barrier
uses the existing state suspension and GUI callback, without authored execution
events, explicit publication or relaxed validation.
The Stack-source journey casts Lightning Storm from its deterministic first-main
hand (the real opening seven plus first draw), retains its extra portrait and
matching action domain, then activates that
exact source by discarding a land. Its real charge-counter event refreshes the
new portrait without mutating the retained old query. The small fixture ends
before the next draw; it does not alter shuffle or card rules.

The controlled journeys cover funded/unfunded X, funded/short consuming sources,
optional effect-cost decline/payment, flexible-output payment, and mana
contribution completion. The flexible-output journey
starts with Temple of Epiphany and blue-only sources: the normal policy must
execute its exact red output, shrink Balmor's actual bill from blue/red to blue,
then pay blue and observe the same source on the stack and resolved battlefield.
Immediate spending can consume produced mana before the next publication, so a
transient floating red pool is not required. The fixture supplies only declared
pregame permanents; no test driver answers the policy's choices.
Cast-offer witnesses also retain the accepted command's exact source, seat,
active player, first own turn and main phase. A slower outer poll can miss the
policy's pre-command frame; it cannot invalidate that copied offer witness.
The existing headless receipt checks reject foreign, missing and later-turn
evidence while the unfunded journey still requires land play, passing, the
declared turn ending and no cast or X selection.
The contribution journey casts Kasla through actual convoke with six selected
creatures and a seventh unused creature. It requires positive then exact-empty
progress, current Done, no further contribution offer from the unused creature,
and the same public source resolving as 5/4. Real Java checks also cover undo,
positive bills with incompatible candidates, projection purity and a nested
multicolor choice observed while its UI callback waits for the answer.
The partner-counter golden uses a valid Pir/Toothy deck and harmless opposing
commanders. The normal policy must pay for both real commanders, establish the
same Toothy at zero counters, then cross the next natural draw and its trigger
to observe exactly two +1/+1 counters and 3/3 with Pir present. No scripted seat
answer or pre-seeded counter stands in for that continuation.
The tap-cost funding journey activates Selesnya Evangel before any land play
using Birds of Paradise and another creature. Concordant Crossroads supplies a
real passive haste grant because variant pregame creatures otherwise stay sick
through their first turn; the first upkeep must publish that effective readiness.
It observes the actual payment,
stack occurrence and resolved Saproling without a cancellation. Engine cost
ordering remains authoritative; focused native checks separately require an
intervening nonmana selection to preserve the sole remaining mana source,
including sacrifice, exile, discard, alternative witnesses and unknown context.
`TapCostPaymentExperienceTest` exercises creature-first and source-first ordering
through real provider inputs and proves three distinct taps and one token.
`TapCostExecutionTest` covers current occurrence/readiness, whole-selection
preflight, adjusted and nested payments, pending untaps, explicit original hosts,
shared creature types and total power. Native checks distinguish the selected
cost index from separate unpaid source commitments and retain unknown fallback.
The consuming-source journey fails immediately if its initiated cast is canceled,
while still requiring the actual stack, resolved commander and exactly one
consumed Crystal Vein. Cost-order regressions cover typed default permutations
separately from ordinary card ordering and exercise legal tap-before-sacrifice
payment plus rejection of the reversed order through the real engine.

The fixed 16-turn/35-second CI prefix and the two-rotation 32-turn/45-second smoke
remain unchanged. Do not rerun a failed sample until one happens to pass, lower
its target, or enlarge its budget to relabel it green. Preserve the first
failure/cutoff; investigate the actual scopes and progress. A source correction
requires new candidate artifacts and new evidence, with prior results retained.

`ai-release-evaluation.json` reports `automatedReady` separately from
`releaseApproved`. The runner always records human gameplay review as pending
and never approves itself. Review must identify the source commit and SHA256
hashes of the actual production/wrapper engine, policy and test driver. The
required source revision must match the harness's exact informational-version
SHA. The engine artifact manifest also binds that revision to the production
and fixture-launcher hashes and byte counts. CI supplies both arguments;
`--source-manifest` is optional for a locally asserted run, whose weaker
provenance is recorded separately from receipt-verified evidence. The release
package checks still apply. A local source assertion and embedded metadata
alone do not independently prove a clean build; retain the
CI artifact receipt when available. Older captures with predecessor metadata
remain diagnostics, not exact-candidate release proof. A policy seed controls
policy choices only. Forge's rules RNG remains uncontrolled, so these rotations
are not identical-shuffle experiments or reproducible engine replays.

Policy review also holds an accepted zero-X announcement which resolved and
whose same public source was later seen in the graveyard with nonpositive
toughness. That observation requires an explanation of intent; it does not make
all legal X=0 actions wrong or prove which effect caused the card's later state.
Up to four original numeric requests are retained in `private-critical-replays`
even when the ordinary sixteen-case replay budget is full. Mechanical state and
authority results remain separate from these strategic review findings.

Typed match results separate completion, mechanical failures, missing mechanics,
numeric proposal/receipt/outcome facts and payment provenance. An explicit own
optional triggered/effect-cost decline is distinct from abandoning a spell or
activation cost. Unknown provenance remains reviewable. Release-only stale
probes resubmit a previously accepted closed payload with a fresh transport
request after that seat has a different decision. Any acceptance or uncertain
transport result fails the evaluation; the probe supplies no new strategic
answer. All private decisions, scopes, probes and replays remain private test
artifacts and must not be attached to public release downloads.

The [AI guide](Mana-Table-AI.md#ai-quality-work-before-merge-or-release) explains
the supported scope and research basis. The
[release guide](Mana-Table-Releases.md#ai-candidate-evidence) distinguishes this
candidate evaluation from the required packaging/publication checks.

Private campaign evidence includes compressed decision records and standalone
`AiDecisionReplayCase` JSON for suspicious/failing decisions. Run the native
test driver with `--replay-ai-decision <case.json> --profile <fresh-directory>`
to evaluate the current policy on the same authorized observation, history,
evaluation seed and allowance. This mode needs no engine bundle and cannot
execute a command. Its `ai-decision-replay.json` is private diagnostic output;
an offered proposal does not imply acceptance or resolution. The graphics-free
client suite tests replay roundtrips, scope and knowledge isolation, exhaustive
small mana assignments, and controlled tactical/effect-graph expectations.

`AiImpactHistoryRegression` follows committed damage, own repeated focus and a
resolving battlefield loss through 384 draw/counter events in a real
`AiSeatSession`. The ordinary 128-event diagnostic ring rotates while the
independently bounded impact channel preserves those facts. It also checks
duplicate polls, immutable snapshots, unknown producing control, paid costs and
nonharm exclusion, seat isolation, the unchanged two-round aging boundary, and
eviction by genuinely newer impacts. Private JSON replay retains the separate
facts after the diagnostic ring loses them, supports captures missing the new
field, and rejects future, duplicate, foreign, nonimpact and oversized entries.
These are controlled memory regressions, not evidence that a particular live
match made tactically sound or socially engaging decisions.

Source candidate: available-mana and maximum-X checks run in the default
`Mana.Client.Tests` and full headless presentation inventory used by CI. Focus
the calculation with `Mana.Client.Tests --mana-maximum-checks`, and the owning
wire, numeric input, resource refresh and legacy fallback with
`Mana.Table.Tests --smoke-headless-presentation --presentation-group mana-maximum
--profile <fresh-profile>`. The existing
`Mana.Table.Tests --smoke-mana-payment --headless --profile <fresh-profile>`
also checks totals beside the normal hand-cost preview and actual payment.
The calculation suite compares repeated-X/fixed-cost results with exhaustive
small assignments and checks source reuse, floating mana, reserved taps, partial
knowledge and work limits. Presentation checks use physical pointer input at
1000x740 and 1540x980, 130% text, reduced motion, and verify that a resource refresh
updates the estimate while retaining typed X and sending no action.
`Mana.Table.Tests --capture-mana-maximum --size 1000x740 --profile <fresh-profile>`
renders an authored Hydroid Krasis X prompt to `mana-maximum-window.png` and a
regular payment to `mana-available-payment-window.png`; repeat
with `--size 1540x980`. These fixture captures establish layout, not real rules
or human UX approval. CI's mana-payment UI suite renders both sizes after loading
its software graphics driver and retains their PNGs in native UI evidence.
The headless presentation lane keeps its four graphics-free modes.
Java's numeric publication check independently verifies
that the owning public prompt and private numeric facts share the retained copy.

Numeric investment checks use typed announcement ownership and read-only
funding facts. They cover fixed and repeated-X costs, physical-source reuse,
partial/unsupported funding, bounded work and current source identity. Java's
`NumericDecisionProjectionTest` exercises real scripts and projection purity;
`NumericPublicationTest` enters the controller's actual announcement callback
to check deeply immutable retained facts without live ability/funding reads,
same-dialog refreshes, reentrant all-audience publication and stale answers
across sequential numeric owners. It keeps unavailable metadata distinct from
an unrelated integer dialog and does not turn a funding estimate into authority.
`AutomatedPaymentJourneyTest` follows an actual variable-cost cast through
manual payment, the stack and its resolved counters. These checks share the
existing runners and engine process paths. Campaign numeric records separately
retain accepted choices, same-source payment/public events and observed
counters/power/toughness; source correlation alone does not prove invocation
ownership or that a chosen value caused every later counter. A bounded campaign
which never draws the relevant card reports missing coverage. Cancellation
replays link earlier same-source context, not an inferred owning cast or trigger.

The same finite-resource and color-assignment oracles exercise the neutral
`Mana.Planning` core directly and through the AI adapter. Native
`ManaFundingWireChecks` decode actual payment/source-preview shapes and reject
foreign resources, invented pool units, injected action handles and malformed
metadata. Explicit current pool applicability remains distinct from legacy
missing knowledge and from a nominal funding witness. Client-session checks
revoke source previews on revision changes and preserve exact command permissions.
Real Java payment journeys exercise manual source use and floating-pool spending,
checking that each publication shrinks the unpaid bill without mutating it during
a source-catalog read. The authored `mana-payment.v1` presentation journey uses
those contracts and ordinary pointer input; it is not a second rules simulator.
`OptionalManaPaymentTest` also forbids live payment-fact reads after publication,
then republishes a changed bill on the same input to require fresh human and AI
facts while preserving the earlier snapshot. `AutomatedPaymentJourneyTest`
checks their agreement through real optional payments and nested color choices.
These purity comparisons run inside one existing input/state boundary.
Controlled reentrant reads and publications check that the newer seat/spectator
cohort survives and the next observation succeeds without another publication.
Its geometry and interaction assertions support actual rendered review at both
small and large windows, which remains necessary to assess readability.
The real two-color source journey also checks explicit output intent through
priority and payment, invalid/stale intent rejection before mutation, and the
human callback's distinct producer and original paying source. Native
`ManaColorPaymentWireChecks` rejects malformed bill/payer data, action handles
in read-only context and parent payment commands during the color choice.
The authored child continuation retains the bill while ordinary pointer hover
reads the producer and an offered color orb answers only the current child.
`ManaReductionWireChecks` distinguishes unknown progress from exact zero, rejects
injected handles and unrelated prompts, and proves that covered cost metadata
cannot enable disabled Done or parent payment commands. The source-query
integration journey opens the real reader and waits for its current action
generation before establishing its strict repeated-read baseline. Cached state
observation is not a UI-queue barrier; a rejected purity read is retained and
fails that attempt rather than being retried unchanged.
Golden payment and contribution witnesses come from the exact immutable frame
used for each accepted command. A separate outer poll may miss an intermediate
bill already answered by the policy; it is not that command's observation.
Ordered current-cost receipts and independent public stack/battlefield results
remain separate requirements.
Cooperative goldens bind their actual activated stack occurrence to an accepted
source/target execution and its public activation event. A sacrificed source
may have a portrait without a current card ID; neither that portrait nor a
resolved/damage event alone supplies the stack witness. Negative controls for
every binding run in the full headless inventory and the focused
`--smoke-headless-presentation --presentation-group cooperative-stack --profile <fresh-profile>`
group. Both actual cooperative journeys retain their primitive stack witness
and keep the existing two-round and eighteen-second limits.
The real `PlaneswalkerCombatRegressionTest` follows lethal combat through the
defending permanent's departure and checks every audience's surviving attacker,
blocker relations, absent defender and continued rules progress. Native wire,
presentation and policy checks distinguish explicit absence from the legacy
player fallback, retain blocker links, reject malformed real identities and
avoid player arrows, life-threat estimates or commands for the absent target.
`TerminalProjectionTest` also checks a pending loss reveal: every audience keeps
the actual original defending player's historical ID while reporting no current
defender, and preserves blocked status without departed card references. The
focused native decoder and presentation controls run with
`--smoke-headless-presentation --presentation-group departed-defender --profile <fresh-profile>`;
the full headless inventory includes those same controls.
These regressions use the existing Java and headless lanes rather than another
randomized deck, golden fixture or JVM.

On failure, `private-failure-manifest.json` identifies the last completed raw
observation batch, exact seat scopes, stage and original exception before teardown.
If decoding failed before that batch could be accepted, the separate
`private-rejected-observation.json` retains the actual rejected wire batch.
If decoding succeeds but public projection validation rejects the supplied batch,
`private-rejected-public-projection.json` retains that exact batch before rejection.
Its `public-invariant-validation` phase is distinct from `adapter-decode`; it
records only the audiences actually supplied, including their private faces.
The first artifact is committed atomically and cannot be replaced by a later
failure. The evidence inbox preserves the original exception object and stack
through subsequent faulted operations. Controls cover failed private export,
two- and four-audience batches and separate last-valid observations.
The last completed batch can be valid and must not be mistaken for the failing
input. These are host-private diagnostics, never policy inputs or capabilities.
The manifest labels
`last-before-mechanical-failure.json` as the last policy-evaluated request, which
can precede a frame-validation failure. The raw batch is diagnostic data without
execution authority; it can reproduce contract validation without replaying a
command. Secondary artifact errors do not replace the original failure.

`CurrentZonePublicationTest` uses real rules zone moves, loss and final outcomes
under one and two tracker freezes. It checks zone counts, disclosed faces,
occurrence IDs, private-hand visibility, retained incidental cohorts and terminal
progress without another input. The same cases fail against the prior engine.
This establishes the publication defect class; a previously unretained rejected
batch cannot establish which particular face caused that historic failure.

Campaign disclosure checks compare the bot's private-zone windows with its
current disclosed faces and action permissions. They are consistency checks,
not an independent proof that the provider correctly granted every entitlement.
Real rules-side privacy and revocation scenarios remain necessary.
Current anonymous option faces and explicit read-only disclosures share one
face/multiplicity budget across hidden zones. They do not authorize extra
physical identities, selection flags or source catalogs. A prior reveal is not
permission for the next choice. The mixed-hand Thought-Knot Seer fixture in
`ScryVisibilityTest` checks eligible nonlands separately from a currently
disclosed land, other audiences, and immediate revocation while rules cleanup
is held. Decoder checks keep that readable land outside the selectable indices.
An optional search offer or search-cancellation confirmation may retain one
independently disclosed own top card, with its exact readable face and no
selection or source-action authority. Cancellation can carry search intent
without a search descriptor; the current read-only confirmation and exact top
disclosure still establish the same bounded window. That does not authorize any
library contents during an entered search. The
native disclosure regressions cover this distinction and extra-card, foreign-owner
and mismatched-face negatives in the existing headless lane; the real
`PlayAccessPublicationTest` checks continuous top permission before accepting a
search and its suppression during the actual search.

This checks actual development, paid abilities and combat, without treating
progress counters as evidence that the opponents are fun. Java
`AutomatedSeatBoundaryTest`, `SourceActionDomainTest` and
`AutomatedPaymentJourneyTest` cover the controller role, public/private audiences,
complete source discovery and restricted/colored/floating mana. The client runner
also covers the host's no-replay/error handling and stable per-turn route memory.

Optional decision timing runs in existing suites. `DecisionTempoTest` advances
fake monotonic time through presentation, paused processing, simultaneous seats,
grace, warning-only expiry and repeated unattended priority windows without
waiting real minutes. `DecisionTempoIntegrationTest` uses real Forge priority and
opening decisions, checks stale scope/foreign acknowledgement rejection and
normal elimination, and asserts clock reads leave the board revision unchanged.
`LobbyTempoTest` covers host/setup authority, invalid changes, Ready consent and
policy retention. The existing three-player native journey now selects timing
and readies remote peers with the exact policy revision; no extra CI process is
added. Native presentation checks cover neutral clock decoding/interpolation and
the lobby gesture/consent path. `decision-tempo.v1` is the authored visual case
for quiet/urgent clocks, off-turn responses, grace, expiry and resolving. It is
not a rules simulation or human approval of the presentation.

The shared client check runs `InteractionContractMatrix`: named cases cover every
concrete `GameCommand` variant, `DecisionIntent` and `DecisionPurpose`, with a
closed-command/enum coverage guard, fixed-seed permission/visibility transitions, authority rejection and
required continuations. It uses production command builders and `ClientSession`
with a finite scripted authority. Its two-provider alias case verifies that
provider handles cannot be replayed as semantic commands. It is interaction-contract
coverage, not a Magic rules simulator or proof of every possible card combination.
The matrix uses no JVM, graphics device or network; it prints its measured runtime.

Real Forge goldens use the existing `canonical-interaction` TestNG group: paid
casting/payment, private partner search, Toothy's last-known counters and draws,
prepared-spell casting, counter-source cost payment, Convoke assignment versus
ordinary mana, pending versus prevented damage, combat allocation, persistent Speed,
and creature-type land entry with token-producing cards available for ranking. The
partner search retains four recipient variants. These methods already run once
in normal Java CI; grouping them adds no duplicate engine startups. The focused
command selects their classes as well as the group so upstream modules do not
start empty TestNG processes:

```powershell
mvn -pl forge-api -am test '-Dgroups=canonical-interaction' '-Dtest=SourceActionsTest,PartnerChoiceExperienceTest,ToothyLeavesBattlefieldTest,CounterCostExperienceTest,PaymentCandidateExperienceTest,TargetCounterExperienceTest,PendingEffectTest,AllocationProjectionTest,PlayerStatesExperienceTest,MatchFailureTest,ManaAvailabilityExperienceTest' '-Dsurefire.failIfNoSpecifiedTests=false'
```

`MatchFailureTest` also exercises engine interruption outside that canonical
group: every seat retains its last synchronized board, has no pending answer and
receives no defeat from cleanup concessions. `DeckTokensTest` covers ownerless
rules prototypes followed by real deck-configured token creation. The native
`--smoke-headless-presentation` lane covers interruption with an old engine's
stale defeat, local card inspection and a genuine completed defeat. These are
failure/authority checks, not approval of the outcome screen's visual design.

`ManaAvailabilityExperienceTest` compares current cues with actual payment using
floating colorless mana, Wastes, mixed mana, explicit colorless requirements and
Victory Chimes' manual recipient choice. It also follows Omnath's landfall mana
from a real pending trigger to production, while `CounterCostExperienceTest`
checks a paid activation's classification. `HeadlessPresentationSmoke.StackArrival`
uses the production application to cover announcement lifetime, effect hover,
current source state, leaving the stack, an already-running clock and provider
classification validation. Its authored observations test presentation and
command safety; the Java journeys supply the rules evidence. Window captures
and human readability review remain separate.

**Source candidate:** `UltimaPlayabilityExperienceTest` covers the distinct
`Ultima, Origin of Oblivion` (five generic mana), with four versus five Wastes and
five Forests. It retains timing-legal source offers, checks query resource purity,
and follows the actual payment/cancellation and stack outcome before checking
the current private funding cue. An intervening mana event and unverified input
withdraw cached evidence; a completed current scan can establish it again.
Another case retains a known funded route while Prismite's real manual payment
route remains outside the automatic planner and leaves the full scan incomplete.
It checks that the omitted route can activate and produce a color useful to the
actual unpaid bill; that does not certify absence for Auto. Other
audiences cannot borrow this viewer's funding fact.
Native hand/source presentation checks distinguish a legal manual action and
hover focus from positive affordable-card paint. Legacy, invalid, stale and
foreign occurrence facts cannot create that paint; MDFC route costs remain
independent of a card-level witness. These tests do not establish human approval
of the availability cue.

`QuietPublicCardProjectionTest` keeps private and future input fields outside
quiet consent at both snapshot and event refresh. It also checks all declared
public card fields, identities, relationships, nested mechanic keys and detached
containers, including a public change that returns to its prior value.
The existing `QuietYieldTest` retains its original token-continuity and real
interruption assertions; adding a private presentation fact must not weaken them.
`PublicCardCharacteristicsTest` also requires the selector to retain every
captured physical field, so a future public field cannot be silently omitted.

`ScalingManaPaymentTest` exercises real The Eternity Elevator abilities through
the human `InputPayMana` Auto path at 19, 20 and 32 charge counters. It checks a
small generic bill, a bill larger than the base output, colored and explicit
colorless requirements, one-color production alongside a second source, exact
remaining pool quantities and one physical tap without removing charge counters.
Astral Cornucopia covers a different counter producer and variable name. The
same class checks optional-payment funding, preserved manual mode selection,
destructive-cost exclusion and read-only quantity facts without RNG, pool, tap
or undoable-state mutation. It runs in the normal Java test suite; the focused
command also retains the existing projection and payment guard checks:

```powershell
mvn -pl forge-api -am test '-Dtest=ScalingManaPaymentTest,ActionOperationProjectionTest,OptionalManaPaymentTest,ManaAvailabilityExperienceTest' '-Dsurefire.failIfNoSpecifiedTests=false'
```

`ManaPoolPaymentQuoteTest` exercises the internal fixed-bill pool query with real
mana provenance. It checks exact unit identity and occurrence counts, unchanged
pool order, events, rules timestamps, reversal barriers and ability metadata;
conversion snapshots and tied choices require no controller. Unsupported input
and an adversarial greedy allocation stay unknown, while complete witnesses
agree with ordinary payment. The availability journey distinguishes a fresh
manual source offer from bulk affordability knowledge and completes real paid
casts; explicit unpaid color requirements reject Continue without spending the
wrong mana. `MandatoryManaQuoteTest` exercises the actual required-payment
constructor and its Cancel button through a real controller: a supported positive
quote leaves exact pool units and mana events untouched, while restricted and
hybrid unknowns retain the ordinary forced-payment check. An ineligible restricted
unit cannot force payment of a noncreature spell. These tests do not certify the
broader live availability planner as pure or replace its manual Undo deferral.
The small-window full card-reading journey also runs in the fast native release
set, sharing the AI-seat shard. It waits for the actual automatic pass after a
visible stack announcement, rather than assuming the earlier shorter animation
duration. The existing headless arrival check separately verifies that unchanged
observations do not restart that announcement.

`PriorityAvailabilityLeaseTest` covers the controller-owned availability scan and
actual queued `passIfNoResponse` input. Its seven cases retain a verified empty
window, reject a queued resource change or lost verification, prevent same-input
republication from renewing a stale scan, and complete the newly funded real
cast. A mutation during the scan remains uncertified until a clean scan; ordinary
unpayable-color and exact floating-mana preview controls remain usable. Existing
ability-ignore, quiet-yield, finite-yield and source-publication tests run beside
it. This does not certify every legacy discovery query as pure or implement
standing server Auto intent.

`VisibleAutoPriorityChecks` exercises the physical Auto pass, Take control and
Resume Auto journey from a saved-off profile in the existing headless
presentation lane. Its first start holds presentation time fixed while a
controlled request is in flight, then checks exact token scope, one command
lane, reading, new-response interruption and first-land confirmation. It also
checks the F and portrait-toggle path after a temporary hold. These checks use
the actual controls rather than enabling Auto through a test hook; they do not
establish human discoverability or real JVM latency. Review the rendered
priority action at 1000 x 740 and 1540 x 980 with enlarged text.

`PriorityContinuationChecks` runs in the existing headless presentation lane.
Source candidate: `AbilityAutoPassTest` now uses real March of Swirling Mist
games to check per-copy skip/restore, private visibility, fresh rules scans and
manual casting into the ordinary X choice. `--smoke-headless-presentation
--presentation-group priority-abilities` also exercises the held-card reader's
Skip/Stop pointer path without submitting a cast or pass. The full inventory
includes that group; existing activation, expiry, stale scope and incomplete-scan
controls remain in the same CI runners.
Source candidate: its routine-Auto journey and the existing
`PriorityAbilitySmoke` journey cover the larger portrait-adjacent
Take control action and visible **Auto · Stops · N** button. The headless
artwork handoff also keeps that button reachable for current unskipped options
when ordinary Auto has no decision dock, and checks its measured control surface.
Opening the entry or reading a row must send no command or change a preference.
Each expanded row has a separate direct **Skip until next turn** or **Stop for
this play** button, while its name/rules open the complete noncommitting reader.
Pointer checks must exercise direct Skip and Stop without entering that reader,
distinguish its full-reader actions and Back to table, preserve a second
ability's preference, retain manual activation, and close an expired selected
ID without retargeting. A source face requires its exact disclosed card handle;
missing handles retain full name/rules. Reading pauses Auto while the host's
decision clock remains authoritative. Take control during polling or send holds
the current turn without replaying or undoing an already submitted pass.
Use the existing headless and window lanes at 1000 x 740 and 1540 x 980 with
130% text. Expanded-list checks keep all twenty exact abilities reachable with
complete names/rules and separate nonoverlapping reading/preference hits. The
required window journey also rejects a stale direct Skip after ability replacement,
restores a retained ability between prompts, and leaves a required choice manual.
The existing `priority-1280` window case is included in the ordinary
four-shard CI partition as well as the extended inventory; no new CLI mode or CI
lane is introduced. Checks for this source revision and human gameplay acceptance
remain separate; see the exact candidate's PR for completed run evidence.
Actual pointer journeys at 1000x740 and 1540x980 with 130% text cover default
opponent Auto with an available instant, explicit own/opponent waiting, fresh
decisions retaining one original permission, cast/trigger interruption, no silent
rearming, an action arriving during acknowledgment and Take control during send.
The accepted-response journey clicks Pass once while the actual authored stack
item is still pending, then verifies that its correlated resolution returns to
fresh-token waiting without another click and that a later child trigger stops
it again. `PriorityAcknowledgmentChecks` exercises the production attention owner
with retained execution fixtures: intermediate completion before the local
priority offer, older remaining stack items, new executions/required choices,
stale commands, local mode toggles, missing metadata, gaps and unattributed changes.
These fixtures do not simulate Magic or prove provider causality.
Turn-history cases distinguish a routine new turn from a simultaneous cast or
trigger. First-land checks retain Keep/Escape/stale-input protection around the
new bounded Wait action. The draw-trigger journey also checks deliberate finite
stack rearming after Take control; Hold must not make that consent inaccessible.
`QuietYieldTest` adds real own-main priority, an opponent's actual spell, required
combat and queued required-choice invalidation; `QuietPriorityRegression` checks
the corresponding immutable native permissions. These cases extend existing lanes
without a new engine startup or a duplicate broad interaction campaign.
The Omnath regression retains actual black mana through own-turn combat into
the second main phase, with an opponent-turn control. Availability checks must
preserve the quiet permission and publish no hypothetical pool events. Companion
cases cover exact floating-unit order, nested true/false preview scopes,
exception restoration, an exact detached pool, a still-usable certified Undo,
and genuine resource changes that must still interrupt waiting. The mandatory
quote fallback checks that an inconclusive detached quote still uses the full
rules check without changing the actual bill or mana inventory. These cases run
in the existing Maven tests on Java 17 and 21. They establish the bounded pool
preview contract, not full-world rollback or exhaustive card interactions.
`ExecutionEngineJourney` adds that independent causal check in the existing
packaged-engine smoke: it records the successfully submitted real Loch Mare
stack response and feeds its subsequent authorized native snapshots into the
same production attention owner through the fresh quiet permission. The
ordinary draw/result, unchanged interruption fence and terminal execution must
all agree. This reuses the already initialized JVM. It does not validate the
separate captured-stack batch's terminal handoff or replace human pacing review.
`SourceActionsTest` also checks that named and generic priority Undo aliases
are rejected without untapping a real Sol Ring or changing its produced mana.
Legacy native Undo offers expose no rollback gesture or executable permission.

`StackResolutionRegression` in the existing client suite exercises a frozen
71-entry intent through individual presentation boundaries, ordinary guarded
passes, Take control, inspection pause/resume, required choices, retargeting,
new entries, stale scopes and connection failure. `StackResolutionTest` is the
real Java counterpart: Blue Sun's Zenith draws 35 with Skulker, Toothy and Pir,
creating 70 independent triggers; another real response brings the stack to 71.
It verifies every actual resolution and Pir's resulting counters, response and
immediate-mana interruption, and a required choice between pass acceptance and
execution. These are authority and rules checks, not proof of readability.

`FiniteResolutionRegression` covers 71 ordinary captured passes, 55 supported
optional declines, mixed 110-entry queues with only 55 negative answers, every
intermediate publication, actual terminal outcomes, refreshed prompt identities,
lineage/terms/membership changes and unsupported decisions. `FiniteYieldLifecycleRegression`
checks provider capability fallback, exact grants, reading and Take control,
reset/close/recovery ordering, unknown acknowledgements and explicit match-work
revocation.
`FiniteResolutionProgressRegression` keeps worker-ahead outcomes separate from
accepted progress, retains confirmed receipts across accepted history eviction,
and checks capture-revision, execution identity and atomic rejection fences.
`OptionalPaymentRegression` covers quiet engine-certified unpayable costs,
explicit source modes, exact offer permissions, partial funding with fresh
decisions and the original bill, unchanged-receipt deduplication, reading,
Take control during dispatch, unknown continuations and source/match/recovery
lifecycle. It also composes unpayable costs with captured priority yielding;
payable or unknown costs still stop that consent. Java `OptionalManaPaymentTest`
checks actual Mind's Eye and Mana Vault inputs, floating/restricted mana,
untapped/manual/hidden-zone routes, safe ordinary funding and resource changes.
`OptionalPaymentPresentationChecks` runs in the existing headless presentation
lane with enlarged text and reduced motion at both window sizes. It follows
source choice through the marker and reader reset, rather than merely asserting
button labels. Authored checkpoints establish interaction safety, not live
rules correctness or human approval.
`CombatAssignmentRegression` stages 100 reviewed pairs with current
handles, bounded command chunks, constrained-edge matching and separate final
confirmation. These tests run without starting a JVM for each case.

Java `FiniteResolutionProjectionTest` follows 55 real Nadir Kraken optional
payments interleaved with Toothy triggers. Its separate Mind's Eye case follows
55 actual optional payments in the other player's seat alongside 55 Toothy
triggers, with four independent grants, 440 actual priority passes, exact
negative-answer lineage and terminal receipts, unchanged payer hand/mana, and
55 added Toothy counters. MSC collectors 288 and 447 identify Panther Idol as
Mind's Eye; the test checks that catalog mapping. This script has no
`OptionalDecider` parameter, so the real input's payment authority and producing
trigger must certify it. It also exercises four independently
consenting human seats against 50 real Toothy/Pir triggers,
including actual automatic pass counts, result receipts, action/choice fences,
explicit revoke and bounded evidence retention. `FiniteStackYieldTest` checks
the bounded consent state machine. Transport-generation checks
exercise disconnect/reconnect ownership independently of rules behavior.
Native wire checks reject malformed facts and legacy omissions remain unknown.
`FiniteResolutionPresentationChecks` and `CombatGroupPresentationChecks` exercise
production pointer hits, session pumping and actual card cohorts at 1000x740 and
1540x980, including source reading, interleaving, stopping and 100 staged blocks.
The finite server-stop case gates worker completion before its publication can
enter the current pump prefix. It checks accepted-only counts, retained Take
control, blocked normal commits and the subsequent provider-stop reason, and
writes its frame/progress/grant timeline before the assertion for first-failure
diagnosis. Explicit-stop coverage also retains a later committed receipt.
A controlled continuation predicate ends during evaluation and requires the
automatic presentation decision to await queued accepted publications while
the command lane is busy. The old ordering retires too early. This boundary
control adds no sleeps or test hook; the actual 55-outcome/109-publication
journey still requires its visible final count within the existing 20 seconds.
Their authored snapshots establish presentation behavior; Java establishes the
real rules transitions. Neither supplies human UX approval or all-card coverage.

The source candidate adds a first-dispatch regression to the same
`FiniteResolutionPresentationChecks` in the existing `pending-effects` group
and full headless lane. Physical Resolve these clicks at 1000 x 740 and
1540 x 980, with ordinary and reduced motion, begin with an unaged announcement.
Presentation time stays frozen while the real session worker reaches the first
current grant/pass dispatch. A held receipt checks that only one RPC is active
and Take control remains available; a newly published response interrupts the
capture, keeps its own reading beat and cannot acquire another pass or replay.
Companion checks retain deferred-metadata and ordinary Auto queue boundaries.
The first baseline run failed the intended no-first-grant assertion, and the
focused candidate run passed. The full headless lane and GPU reading journeys at
both window sizes passed; the rendered first-request allowance is 0.6 seconds.
No new
test lane or process is introduced. These checks measure virtual-clock
click-to-dispatch behavior, not JVM callback elapsed time, availability-scan
cost or a human mixed-table review.

`AdvanceRegression` keeps one `DecisionAdvance` owner while resuming bounded
batches through duplicate, resolving and stale observations. It checks the
ordered unique command prefix after every batch and final progress separately.
A controlled 400 ms first observation exercises the unchanged 350 ms batch yield;
that scheduling budget is not a delay before passing. Per-batch journals retain
returned revisions, decision IDs, commands, observations and elapsed time before
assertions, so a legal early yield cannot masquerade as command replay.

`FiniteCombatStagingTest` issues 100 actual attack toggles and 100 actual block
toggles with fresh offered authority, checks every staged count, and requires a
separate final confirmation under its unchanged 180-second limit. Its bounded
scale trace keeps compact command/offer receipts and initial, previous, current,
final and first-failure frames; ordinary scenarios retain full traces.
`CombatChoiceScopeTest` and `CombatChoicePublicationTest` distinguish unknown
domains from certified empty ones, reject stale owner/input/sequence/rules
versions, and prove that a same-input rules event withholds stale authority then
recovers through the actual input callback. `BlockRemovalRepairTest` compares
each single-build query domain to ordinary live `canBlock` across flying,
protection, menace, bands, foreign assignments, tapped state, extra block capacity,
forced blocks and taxes, including mutations between builds. These checks guard
pure scoped reuse without authorizing a cache across rules changes or weakening
live command validation.

`AiRepeatedCadenceRegression` runs two human `ClientSession` finite executors and
two actual `AiTableHost` seats against an authored provider with fifty trigger
occurrences. It uses the real `TimedAiHostPacing` and a monotonic test clock:
no bot evaluates before the initial 2.4-second beat, then all 200 fresh priority
answers complete without adding 2.4 seconds per trigger. Controls retain ordinary
beats for new responses, retargeting, reordering, controller/source changes,
unrelated public events and unknown ancestry. Action/owned-choice fences and
phase-only changes end the captured cohort without restarting an announcement;
an unchanged poll cannot recapture it, and its next real completion gets a fresh
beat. Explicit parent progress and translated prose are separate positives;
an originally disclosed parent aging out of the public event tail is separate
from contradictory known reparenting or a private intermediate ancestor.
Legacy evidence and queues above 256 remain conservative. This fixture checks
host cadence, fresh authority and receipts; real Forge rules coverage remains in
the separate Java and packaged-engine journeys above.

The same fixture follows ordinary mana/payment and required-choice progress
through the production snapshot-to-cadence projection and host. It preserves the
remaining time of an existing public beat, then requires fresh current commands
without a pause for every private payment step. The eventual cast and actual
public mana-ability consequences retain their readable pauses. These are
controlled-clock host checks, not a wall-clock performance claim about a live
player's game.

`AiRepeatedCadenceEngineJourney` also runs inside the existing
`--smoke-headless-engine` JVM. Its test-only pregame factory supplies Grim
Haruspex, Pestilence, one Swamp and fifty Memnites to a legal Commander deck.
Ordinary offered activation and mana inputs kill the Memnites and create fifty
forced draw triggers. Two `ClientSession` finite drivers and two actual
`AiTableHost` drivers then use the production adapter and shipping 2.4-second
monotonic-clock pacing. The fixed 30-second setup and 30-second/2,048-step
workload budgets require fifty actual draws, all terminal execution receipts,
one initial readable beat and one fresh policy evaluation for each bot input.
The actual pacer's `Ready` results must never restart a wait for the captured
queue after the first accepted bot command; elapsed command timestamps are
retained separately. One host owns private discovery and publishes copied seat
replicas for both client drivers, whose receipts wait for a later publication.
This is a four-seat real-rules simulation with two finite client drivers and
two AI drivers; it does not prove networked mixed-lobby behavior. The standalone
`--smoke-ai-repeated-cadence` route uses the same declared fixture with explicit
fixture/production JARs and a disposable profile. Its local evidence is not
exact-source release-package verification.

Adding `--tribute-batch` exercises Springleaf Parade for X=28 and Tribute to the
World Tree with one finite client driver and three actual AI drivers. It uses
the production 2.4-second pacing clock and requires one initial beat, zero renewed
waits after progress starts and all 28 independent counter results within the
unchanged 30-second workload bound. Three production no-response grants must
account for 84 certified engine priority passes, with zero per-input bot policy
evaluations or PassPriority commands. Observer acknowledgements still maintain
current delivery/response fences. The result keeps elapsed time, grants, control
requests and the certified pass count; it does not call those acknowledgements free.
The finite client must send exactly one grant and zero individual priority passes.
The native engine smoke lane runs both variants. Neither local simulation is a
network-latency benchmark or proof that a remote human will yield priority.

`AiHostRegression` also checks fresh authority after a public pacing beat,
divergent viewer-local event sequences and retention of original host failures.
`AutomatedWireFailureChecks` verifies the shipping provider's private diagnostic
quarantine separately from accepted replay frames and public exception text.
`ActionOccurrenceCoherenceTest` also follows an actual warped Haliya into its
simultaneous delayed/draw triggers while a Swords to Plowshares offer has current
target candidates. Every candidate must bind to an entitled current occurrence;
historical portraits cannot rotate its identity. `MatchActivityTest` separately
protects equal-physical-ID historical views, exact event-time movement anchors
and real concealment. The occurrence fixture also rotates a real command-zone
Rhys cast through every seat: its transient pre-stack payment portrait must
share its payment-owner identity after all audience visibility updates, remain
readonly, survive repeated publications and finish through actual mana payment.
The original floating-mana lifecycle checks preserve the same card's visual
identity from hand through payment and stack to battlefield; a missing original
identity must fail rather than be hidden by advancing into a later turn.
The final commander-damage loss regression checks retained final rules-zone
views, shared public IDs and revoked input scopes. The native terminal journey
renders the result and another terminal update with readonly legacy faces;
active public battlefield faces missing their identity still fail the batch gate.
The campaign's
Forge-specific batch check compares same-board public occurrence projections
before policy evaluation, rather than waiting for a policy frame to validate.
Different private hands, game/revision boundaries and historical stack portraits
remain separate. This adds no second rules model or extra random campaign.
The real multi-seat target-continuation regression checks current restrictions
after one target is chosen, selected-card undo, pure queries, a valid subset's
completion and its actual resulting zone changes. `AiTargetContinuationRegression`
checks that existing policy consumes these current facts and that fresh prompt
UUIDs cannot renew a single actual input's work allowance. These protect a
no-progress loop independently of wall-clock campaign timeouts.
The same policy regression covers unknown optional card/player selections with
legal completion, including 57 eligible cards and a 42-card staged subset.
Renamed/reordered candidates, known counter labels and fixed policy seeds cannot
turn absent effect knowledge into an extra recipient. Required additions and
positive typed estimates remain actionable. These authored cases reproduce the
decision shape retained in the native437 cutoff; they do not prove that this
behavior caused its elapsed time or qualify counter redistribution as a fully
modeled strategy.
The crowded-field window journey also joins the fast release set, sharing the
three-player lobby shard. It uses the production battlefield faces at the former
threshold, mixed states, duplicate tokens, distinct names and the canonical
480-permanent checkpoint. It exercises actual player focus, wheel zoom, card
reading, middle-drag and Home. Its occurrence checks establish retention and
command safety; they do not establish human readability. The former dense-tile
exposure assertions and pixel hunting are removed with that renderer.
The same window journey includes nine lands with mixed tap states and three
fully tapped lands at each seat. Its counts cover physical state, not mana
availability; the presentation checks separately include animated lands,
nonland mana sources and concealed identities. Inspect the actual counted piles
and seat summaries in both window sizes; assertions do not approve their clarity.

The uniform-mat source candidate extends `SharedTableStudyChecks` across two,
three and four players and every viewer: independently undoing each physical
quarter turn yields the same mat dimensions, area, 16:9 proportions and role-row
frames, including actual duels. Role lanes and complete families fit inside the
hem; prepared personal/counter spaces stay clear of card families. Neighbouring
mats retain a bare-table gap, and empty fields keep their seat and mat bounds.
The seated-plane source candidate after 0.2.322 also checks the actual mat/card
quads against one shared projection, half-pixel rectangle centers, tapped
silhouettes, inscribed upright text, attachment edges and stable occurrence
placement. The existing presentation lanes run these regressions in CI; no new
engine campaign or CI process is required. A focused local journey is:

```powershell
dotnet run --project mana-native/Mana.Table.Tests -- --smoke-headless-presentation --presentation-group seated-plane --profile "$env:TEMP\ManaTableSeatedPlane-$([Guid]::NewGuid())"
```

The `match-header` presentation group covers the measured fixed player-state
HUD at both review sizes, 100%/130% text and two/three/four seats. Land/combat
facts and complete counter labels remain readable through focus, pan, zoom and
Home; explicit overflow opens every omitted state through the current player's
noncommitting detail target. No-fit placement is exercised deliberately rather
than allowing an unchecked overlapping origin. Real long preset/deck names at
130% text exercise the bounded seat marker and complete owner details. A truly
impossible placement must return a typed no-fit result and leave an explicit,
current resource-reading nameplate target; it must not throw or claim an
intersecting plan is clear.
The identity follow-up requires one actual measured name/land header and its
exact current focus hit, without a duplicate portrait caption. Existing focus
journeys click that header. Only its own intentional hit shares the header's
bounds; other player controls and fixed resources remain protected. The hand
count remains once because its visible fan is bounded to seven cards.
Existing sparse/dense/tapped checks and `AttachmentStackChecks` protect complete
assemblies in two-, three- and four-player games and foreign-controlled
attachments without changing their controller or individual permissions. Actual
phase controls and prepared priority reservations remain separate from faces;
pile and dual-commander checks still protect every neighbouring mat.
The source zone-ownership prototype after 0.2.326 adds `SeatZoneChecks` to that
same `seated-plane` group and the full headless lane. It covers two/three/four
players and every viewer, both actual partner commanders, hundred-card exposed
stack clearance, current concealed faces, measured full zone captions, and real
caption/commander inspection at both window sizes with 130% text. The current
player and zone must survive opening, reading, closing and camera movement with
no gameplay command. The centered-portrait revision also combines a full seven-card
hand, both partners, six floating mana colors and two public counter types. Actual
pile, caption, commander backing/shadow and count paint must clear the prepared
portrait/phase/mana/hand targets; public state and zone hits retain their owner.
Every personal station is checked on the wood outside all mats, closest to its
own mat. Actual commander/pile faces and upright captions must clear the owner's
cloth as well as foreign cloth. The same checks cover five/six-seat rows, full
libraries, six/seven painted held backs, multi-digit mana, owner-aligned complete
readouts, local hand/priority controls and both supported window sizes.
Thin exposed attachment edges use a physical pixel that round-trips through the
actual viewport mapping, and still fail if no real pointer pixel reaches them.
Automatic focus includes
the complete physical setup, and the wood support check consumes the prepared
pile plan rather than rebuilding an obsolete label. Explicit table-placement
checks also keep a public spread,
play-access fan and full reader separate from its physical origin. These checks
do not establish human acceptance of the prototype or cached artwork quality.
For authored native review, run `Mana.Table.Tests --capture-large-table
--capture-view zones --size 1000x740 --profile <fresh-profile>` and repeat at
1540x980. `--art-cache <copied-art-profile>` can reuse existing artwork without
writing to a live game profile. This saves `four-seat-overview-window.png` and
an artwork-completeness receipt; missing art remains explicitly reported. The
default table capture still covers six seats. These images establish layout,
not rules correctness or human acceptance.
The old assertion that every card must avoid an always-empty action rectangle
is replaced by the actual pending-attention/source/target journeys: temporary
attention must retain current legal card targets and their real displayed hit
geometry without reflowing the physical scene. `PendingEffectPresentationChecks`
also covers a crowded placement where even one pixel of required-recipient
overlap must lose to a larger unrelated background overlap; a numeric weight
alone cannot guarantee that ordering. Scute Swarm's four state cohorts retain
nine exact occurrences, disjoint front faces and positive contained family/input
geometry without requiring a horizontal strip. Side-hand checks retain all seven
anonymous cards and their shadows while protecting actual support-card faces
from the held-hand input region. The existing `match-header` headless group
also checks measured readouts with six mana colors, two commanders, two public
counter types and incoming combat at both text and window sizes.
Existing `FullBattlefieldSmoke` assertions retain actual 3/3 and counter-label
visibility in the mixed field. `CardPlayChecks` keeps one moving stack occurrence,
its canonical inspectable source hit and response-target continuity;
`ManaPaymentSmoke` keeps source colour choices aligned with the producer and the
exact bill separate. The shared family packer and continuous-face inscription
corrections do not weaken those assertions or certify extreme dense-board clarity.
The native camera journey retains its actual W pan, then uses Home before the
deliberate zoom. Capturing a larger window cannot change that zoom's starting
position through time spent holding W. Player-state paint and hit targets stay
in the same measured HUD coordinates instead of disappearing behind a portrait.
The attachment group also exercises actual automatic focus at both window sizes
with two local typed states and six mana colors: a crowded foreign-host field,
an ordinary three-player top field and the local four-player field. Displayed
card and attachment backing/shadow footprints must clear actual local controls;
the foreign edge must open its exact current upright reader. Physical host
placement is checked independently of the attachment's controller. Focus and
Whole table return retain the exact snapshot and canonical poses with no game
commands. `EquipmentSmoke` retains the original exposed-edge checks and writes
the actual intercepting hit and frame when one fails.
The pending-effect journey keeps the full printed preview's aspect and readable
minimum size while protecting the exact source, target, counter recipient,
pending amount and current answer. Actual D input then moves the target into
the old preview bounds; the held preview must revalidate against the changed
geometry without changing the snapshot or submitting a command. Failure-only
observations retain the previous/current rectangles and complete frame.
`DrawingFrameChecks` covers balanced/copied nested world transforms, known
sprite/triangle coordinates, transformed clip rounding, canonical measurement,
pixel-snapped text density and rejected invalid scopes. Drawing groups cover
nested visible/hidden paint, complete rollback, publication rejection for open
groups and protection of enclosing camera/clip scopes.

`CanvasPrimitiveChecks` additionally paints actual recorded commands on the GPU
in the required `canvas-primitives` CI suite. Empty/inverted rounded
bounds must paint no pixels; one- and two-pixel panels must survive an empty
border inset, and ordinary fills must remain intact. The focused
`--smoke-canvas-primitives --profile <fresh-profile>` route uses an offscreen
window and synthetic input, writing `canvas-primitives-results.json`. This
catches painter exceptions that GPU-free frame preparation cannot exercise.
The native catalog fixture requires this exact mode and result in both the
four-shard release subset and the extended inventory.

Opponent resource checks compare actual fixed counter hits and text observations during camera movement,
including reachable state-detail controls, while preserving the anchored portrait,
mana, public piles and local resource HUD. Dense overview captions that cannot
fit at full font require a physical hover-to-reader journey; glyphs must not
escape their surface. These checks do not establish human readability or motion
acceptance. Review the actual rectangular-table play sequence and focused battlefield at
both window sizes with realistic art, ordinary/reduced motion and tapped cards.
The existing full-battlefield GPU journey also checks a small projected Llanowar
Elves with current 3/3 and one counter at both sizes. The composed regression
checks measured font height, full quantities, quad containment and separate
state rows. Correct projected data alone does not prove those glyphs were drawn.
Fallback-face regressions also inspect actual title text and keyword-circle
paint for Serra Angel, Luminarch Aspirant and Tireless Tracker at both sizes and
100%/130% text. Their complete source hover, reader and return gestures submit
no game actions; missing artwork must not make state glyphs overwrite identity.
`FullBattlefieldSmoke` (the existing
`--smoke-full-battlefield` mode) appends a three-player journey through the actual
reduced-motion setting, keyboard pan, wheel zoom and Home. It checks unchanged
authorized occurrences, canonical poses, no game command and no playmat hits;
captures `11` through `15` retain both fitted-surface and physical-window views.
**Human review is pending.** Inspect normal and reduced
motion at 1000x740 and a larger window, including mat/card alignment while moving,
visible table gaps, tapped silhouettes and side-pile separation. These checks do
not certify dense-board readability; existing packing still shrinks dense faces.

The existing cluttered-changes journey also uses the production renderer in
headless and windowed modes. It retains the full source/delta/activation checks
and zooms to the actual activation card before reading it; it no longer demands
480 simultaneously exposed tiny pointer patches or labels on every overview face.

This is a representative real-rules lane alongside enumerated coverage of the
current interaction command variants. Neither replaces visual review of the corresponding
window journeys, nor supplies the complete authoritative Forge oracle needed to
establish another rules provider's equivalence. Record the case, seed, provider
and first differing boundary when diagnosing a failure; use existing scenario
evidence rather than starting a JVM for each generated contract row.

## Choose the relevant check

| Change | Starting point |
| --- | --- |
| Client/session, contracts, persistence or updates | `dotnet run --project mana-native/Mana.Client.Tests/Mana.Client.Tests.csproj -c Release` |
| Presentation and scoped input | Build `mana-native/Mana.Table.Tests/Mana.Table.Tests.csproj`, then run the relevant headless mode |
| Java projection, rules or synchronization | `mvn -pl forge-api -am verify`, or the affected Java test selection |
| Actual Forge/native boundary | Native `--smoke-headless-engine`, startup, adapter or multiplayer journey relevant to the change |
| Visible layout, artwork or motion | Relevant real-window journey and human review |
| Repository documentation/CI tools | `node scripts/mana-table/check-docs.cjs`, `node scripts/mana-table/check.cjs`, and affected `scripts/mana-table/tests/*.test.cjs` |

Do not rebuild or repeat unrelated journeys after the relevant checks pass.
A new source or package change, failed check, or unresolved concern can justify
another run. Controlled projections verify presentation and commands; they do
not prove Magic rules. Mechanical results do not establish visual clarity or a
comfortable interaction.

`StateEffectsConcessionTest` covers real concession during participant traversal
and terminal cleanup. Its focused controller regression also checks timestamp
ordering, removal fallback and nullable search overrides through public APIs on
an unstarted table, including bounded concurrent reads while overrides change.

`RulesScenarioPriorityRefusalTest` distinguishes admission from input consumption
through the real API. The driver retains an admitted decision's scope; only an
admitted positive automatic pass can reopen that same input after independently
observed permission withdrawal. A non-consuming finite grant acknowledgement or
incidental publication must not cause that seat to be granted again. An automatic
pass rejected at admission is treated as superseded only when a passive read
independently witnesses the same owned priority input, newer publication and
withdrawn permission. Unchanged observations and invalid commands remain errors;
a replacement required payment is never answered implicitly. The original
`FlashbackRefreshConcessionTest` and `CardQueryConcessionTest` retain their traversal,
privacy, continued-play and terminal assertions and deadlines.
The Flashback journey uses a real setup mill and Muldrotha's first-turn graveyard
permission to admit a concession during an actual changed view. Unchanged player
views may refresh without emitting a zone event.

## Native headless checks

Build the separate test executable once:

```powershell
dotnet build mana-native/Mana.Table.Tests/Mana.Table.Tests.csproj -c Release
$driver = 'mana-native/Mana.Table.Tests/bin/Release/net9.0-windows/Mana.Table.Tests.dll'
dotnet $driver --smoke-presentation --profile '<fresh-profile>'
```

The test flags belong to `Mana.Table.Tests`, not the shipped `ManaTable.exe`.
Choose an explicit fresh `--profile` for every independent journey.

`ForgeCommandBoundaryChecks` in `--smoke-presentation` controls two observation
completions without sleeps or a Java process: the displayed replica and provider
command context must retain the newer revision when the older read finishes.
The current command remains valid, the retired prompt remains rejected, and
same-revision refresh, replacement-match revisions and foreign scopes retain
their separate semantics.

The existing `--smoke-headless-presentation` lane includes `TokenArtworkChecks`:
enter Tokens through the production builder, save/reset exact printing choices,
retain the save acknowledgement and card count, reject an old revision's hit,
and switch definitions while an obsolete gallery response is held in flight.
It runs at small and large sizes with enlarged text, without another CI process.
`DeckTokensTest` in the Java API suite covers newest-first exact definitions,
reprint image addressing, save/reopen/duplicate, undo/redo/reset, stale edits,
unchanged playable versions and actual `TokenInfo` creation with two independent
deck choices. These checks do not approve the gallery's visual clarity; inspect
real token images in the game window as well.

- `--smoke-presentation`: presentation, card-reader, scope, focus, geometry and bounded priority-batch regressions over a controlled provider.
- `--smoke-headless-presentation`: production `TableApplication` composition and pointer input over controlled snapshots.
- `--smoke-headless-priority-flow`: authored stack, responder, recipient and library-choice handoffs.
- `--smoke-headless-clutter`: controlled crowded-field representation and reported effect targets.

These modes create no game window or graphics device. They exercise the same
application and typed-frame composition used by the real window. Preserve their
result/trace JSON when diagnosing a failure; submitted drawing data does not
prove that a physical window is clear or correctly clipped.

`LobbyStateRegression` in the client checks covers ordered lobby ownership,
same-table reconnect fences, saved-file identity, scoped acknowledgements and
explicit retry. `PregameFlowChecks` in the existing headless presentation lane
switches and renames saved decks before Ready, rejects both thrown and returned
save failures, shares incomplete drafts without readiness, and refreshes public
remote/AI artwork when only another seat changes. Java `LobbyDeckProjectionTest`
covers actual host/guest assignments, private-data filtering, saved-token/table
guards and readiness legality; the native mixed-seat journey captures the same
shared commander previews. These checks do not supply human portrait-legibility
or gameplay acceptance.
The same Java class uses held/injected LAN and external-address futures with an
actual listening host and guest to check nonblocking polls, one lookup per host,
ordered immutable results, failure fallback/rehost retry and rejection of late
results from an older endpoint. Local-only hosts and guests must not start either
lookup. These fixtures perform no adapter enumeration, external lookup or UPnP.
The native mixed-seat snapshot probe temporarily stops scheduling new polls,
waits for the actual in-flight observation to finish, then composes the guest
view and restores the host. It does not rebind the lobby or retire observation
ownership to manufacture idle state; the strict snapshot guard and existing
quiescence/journey time limits remain in force.

The headless lane also reads a modal spell/land card, checks both offered-action
orders and rejects a land offer replaced between press and release. It also
checks that the reader's printed-cost caption persists after the pointer leaves
the card; an action without cost metadata cannot borrow that printed cost. The
GPU `--smoke-hand-placement` journey covers the same explicit land choice and
its authored tapped result at both CI window sizes. It accepts `--art-cache`
for local artwork review; uncached images use the deterministic fixture pattern.
These controlled-provider checks preserve command authority without simulating
land rules or supplying human approval of the action hierarchy.

Quick mana checks in the client and headless presentation lanes follow a real
single-click inspection with a second click on the same battlefield occurrence.
They cover one-output dispatch, pointer-local multi-output selection, no menu
click-through, stale publications, grouped copies, required choices, focus loss
and admitted-but-not-consumed input. `SourceActionSessionRegression` rejects
invented bundles and malformed shortcut descriptors while retaining legacy
manual actions. Java `QuickManaSourceTest` checks provider-authored eligibility
on actual source catalogs and follows Forest activation into floating mana and
an explicit phase change with and without Omnath. Native controlled snapshots
do not prove those mana rules; the Java journey does not approve the gesture's
visual clarity. Inspect the current chooser at both window sizes separately.

The presentation lane also runs the existing `AdvanceRegression` cases and writes
`advance-results.json`: required decisions, visible checkpoints, stale/duplicate
observations, bounded waiting, cancellation and retired-session results. They
start no JVM or graphics device. `--smoke-advance` remains available to run those
same cases alone. Client checks cover separate Auto/quiet intent authority and
their shared batch lifecycle; no additional CI job is needed.

The same presentation lane runs `PublicActivityCursorChecks` for join/reset,
repeated observations, bounded-history gaps and shared feedback consumption.
Its production application journey runs in `--smoke-headless-presentation` and
switches the viewed seat within one game, checking that readers and retained
feedback from the previous seat are revoked. Existing board checks cover held
cards and repeated pose preparation across frame-buffer swaps.

`MatchPresentationLifecycleChecks` shares that presentation lane and verifies
baseline, viewer/rematch reset, mana/priority revocation and public departures.
The existing seat-switch application case also checks revocation immediately
after acceptance, before preparing another frame, so stale hit intents cannot
survive until the next paint.

`HeadlessPresentationSmoke.RulesReader` checks the counter lab's opening source
with an ordinary center press/release, an actually empty stack, read-only rules
flips, current counter/P/T updates, and disclosure revocation between press and
release. Geometry and command safety checks do not establish that a player can
discover the action. Native review should use the shipping `ExperienceLabLauncher`
path, ordinary artwork/center clicks, both window sizes and the full payment
continuation. Lab profiles retain `input-trace.jsonl` for physical input diagnosis.

`PresentationReadChecks`, `DecisionSessionChecks` and `DeckInteractionChecks` run
in the same presentation lane. They cover repeated frame reads without advancing
state, publication on Update, revoked or altered intents, prompt/viewer draft
resets, bounded selections/allocations and deck navigation/reader lifetimes.
The decision checks also replace payload families, option bounds, numeric bounds,
initial values, recipient identities and disclosed face sets under the same prompt
ID. Incompatible drafts and private readers must retire; unchanged observations
must preserve the player's edits. `DecisionSession` owns that local state.
Its numeric-step cases cover an empty first step, an explicit initial value,
nonzero minima, bounded maxima, integer limits, invalid intermediate text and
ordinary text payloads in the existing `--smoke-presentation` lane.
The full `--smoke-headless-presentation` journey also decodes Crackle's actual
announcement shape (no initial value, range 0 through `int.MaxValue`), clicks
plus twice and submits exactly one current `ChooseNumber(2)` only after Confirm.
It retains the raw prompt, current painted value, hit ownership and commands
before each assertion, then continues the existing target-selection journey.
The window only reads the prepared frame. Headless timing measures Update,
including frame preparation; reading the cached frame is not a new composition
or an FPS measurement. These checks supply behavior evidence, not UX acceptance.

The priority artwork-handoff case also runs in that lane. It retains the exact
priority prompt while loading owns the screen, then verifies that the same
ability control becomes available without a command when artwork settles.
Its window journey uses deterministic artwork and waits for that handoff rather
than asserting on gameplay controls behind the loading screen.

The shared client runner includes `LatestReadRegression`,
`DeckWorkspaceRegression` and `AppUpdateSessionRegression`. Controlled completion
gates cover coalesced reads, stale failures, deck revision/metadata/fingerprint
admission, delete/restore epochs, explicit review retry, notify-first discovery,
download cancellation races, prepared-release identity, blockers changing during
verification, explicit restart and cancellation cleanup on shutdown. These use
the existing runners and CI jobs; they add no JVM startup or graphics window.

Its decision-contract cases cover all fifteen payload variants through JSON
round trips, deeply immutable subtype graphs, malformed/null/unknown payload
rejection, and closed command coverage. Allocation checks use normalized typed
recipients and the same constraints as command admission. These are finite
interface checks, not coverage of every Magic interaction.

`NumericTextboxProducerTest` calls Forge's real numeric textbox producer and
compares the checked-in `numeric-text-prompt.json` fixture (apart from its UUID).
The native boundary checks decode that same fixture as unbounded integer entry
and preserve its initial value. This runs inside the existing Java/API and native
presentation suites rather than adding a separate process or CI job.
Window journeys for Build/Tune/Test, printings and Updates still exercise the
production application over those owners. Passing lifecycle checks establishes
transition safety, not human visual clarity or approval.

Shared client checks also run `SourceActionSessionRegression`: delayed provider
reads, seat/source/revision revocation, explicit unsupported versus empty results,
timeouts, manual retry and shutdown use one scoped action-query lifecycle. Native
journeys consume semantic `DecisionPurpose` values; Forge prompt class names stay
inside the adapter. The real-engine opening/payment journey verifies that mapping.

Prepared-spell regressions reuse `SourceActionsTest` and the existing native
presentation lane. The real engine creates Emeritus of Ideation's copy in exile,
casts that exact spell through the source, then checks unpreparing and revoked
links. The `prepared-spell.v1` Experience Lab case provides authored four-seat
checkpoints for source reading, the actual spell face, cancellable targeting,
priority, the draw result and preparing again. Its scripted transition checks
are not a rules implementation. Review the visible prepared marker and linked
spell affordance at the small and large window sizes; passing the lifecycle
checks does not establish visual clarity or human acceptance.

The same presentation lane exercises paired-deck editing through the production
app: discover an absent named partner, add it, select the compatible pair, wait
for the persistence acknowledgment, return to Play and reopen. Delayed saves,
rejection/retry, stale responses and library-list failures retain their distinct
states. The real `DeckCommandersTest` checks discovery metadata independently of
the existing legality checks. No extra CI job or JVM per UI case is required.

`ImmutableStateChecks` traverses the entire match graph and every request/result
of the catalog, printing, deck/workshop/analysis, setup and conversation ports,
rejecting writable nested collections/properties. Provider construction buffers
and consumer casts cannot change an accepted revision or queued metadata edit.
It retains preceding match and workshop views while publishing new revisions,
checks JSON array/object round trips and distinguishes omitted metadata fields
from explicit empty clears. It runs in the existing graphics-free client lane.
The native
presentation lane inspects the emitted UI dependency closure and rejects a
provider/host reference or use of the aggregate engine by `Mana.Game`.

The existing `--smoke-headless-engine` journey also verifies the actual Forge
metadata mapping: a plan-only patch preserves roles and Considering categories,
and explicit empty collections clear the overrides without changing playable
deck contents or their version. It reuses that journey's initialized engine
before starting the same Commander game; it adds no separate JVM or CI job.

That same initialized engine also covers explicit setup association: repeated
setup preserves editor revision, undo and an active practice sample; switching
setup reports the requested document and rejects a write for the former owner at
the same numeric revision. `DeckWorkshopTest` covers those transitions with small
offline fixtures, explicit-open practice invalidation and failed/missing setup
switches preserving the current document. The existing presentation lane tests
the production ready-message validator's required `explicit-deck-setup`
capability without another process.

The production headless run includes saved-deck deletion and Undo through the
actual controls, delayed observations, restart recovery and stale-command guards.
The existing `--smoke-deck-experience` window journey covers that same lifecycle
against Forge, including restoring the original saved bytes and preserving an
unrelated open deck. Deletion requires the optional `deck-library` capability.

The existing presentation run includes `DecisionDockPresentationChecks` and the
two-player continuity checks in `SharedTableStudyChecks` and `StudyFocusChecks`.
They cross the old seven-group boundary from both viewer seats and exercise the
shipping live-table entry, required opponent targeting and battlefield inspection.
Use `two-player-table.v1` for immediate visual review of those projected states.
The same run checks explicit pan/zoom and reversal in `BoardViewChecks`, live
counter/P/T updates during movement, Escape, current player targets and stable
canonical occurrences in `StudyFocusChecks`. `DrawingFrameChecks` rejects leaking
clip scopes; `EffectTransitionChecks` protects the camera-mapped family captions
from counter receipts. No additional CI process is introduced. Review actual
motion in `four-player-table.v1` and `crowded-counters.v1`; checks cannot approve it.
The existing `--smoke-headless-presentation` run includes `KeyboardCameraChecks`:
held WASD/arrows, equal diagonal speed, Shift, frame-rate independence, release,
Home, automatic-pass pauses and text/modal/inspection/window-focus guards use the
production application. It also checks the unfolded collection's actual displayed
poses, keeping navigation separate from commands and canonical card placement.
`BackgroundInputChecks` in that same run checks inactive clicks, all mouse
buttons, wheel/shortcut/text isolation, immediate deactivation, preserved drafts,
cancelled captures, held-input quarantine and fresh foreground target commands.
It also checks that authoritative snapshot updates still render while inactive.
`PriorityNotificationChecks` records production mixer voices without an
audio device. It checks the attention grace, cohort deduplication, cooldown,
global and temporary mute, silent expiry, foreground mute gestures and permitted
background reminders. The actual portrait bell must remain separately reachable
from phase/Auto/Hold controls at both supported review sizes. These checks do not
establish that a listener finds the bundled cue quiet or pleasant.
The focused `priority-notifications` group also holds an actual automatic pass
inside the controlled provider, crosses the reminder grace while it is held,
then requires the real reply and adopted no-decision observation within the
existing five-second guard. An idle `Busy` flag before dispatch cannot count as
a receipt. Retained stage evidence distinguishes initial presentation, in-flight
dispatch and adopted completion; no product notification timing is changed.
**Source candidate:** the same headless lane includes `AudioSettingsChecks`:
legacy mute migration, normalized full-mix roundtrip, live master gain through
the real settings pointer path, release-only persistence, decision replacement,
mute-retained levels, keyboard steps, outside release and foreground loss. It
also checks 0%-suppressed reminders are not replayed after volume is restored,
and control reachability at both review sizes with 130% text. The always-run
`Mana.Client.Tests` includes `AudioMixerRegression`, which uses fake voices to
check gain multiplication, independent bus mutes, live updates, rejection,
completion cleanup and teardown without an audio device. Packaging fixtures
reject missing, changed or unbound `Mana.Audio.dll` and a changed archive entry
even if its external checksum is updated. Device playback and human loudness
review remain separate.
The `--smoke-audio-settings` CI window journey runs at 1000x740 and 1540x980
with 130% text in the fast native UI partitions. It uses controlled snapshots
and real pointer input to capture default volume, a drag to 40%, and muted audio
retaining 40%. Each state saves the fitted surface, physical window and matching
frame observation; the journey checks stable controls and no game commands.
These captures support visual inspection and do not establish audible quality.
The same run also includes the
scoped authored `DecisionFlowLabChecks`. The production headless run includes
`DecisionDockInteractionChecks`: an actual stop-removal gesture clears only that
saved stop, dispatches an authorized Auto pass and leaves another player's
required choice unanswered. Reading a current card pauses dispatch without
introducing a temporary priority surface. Delayed replies, fresh polls, Hold,
rejection and uncertain acknowledgements exercise the real serialized command
path. Quiet-pass controls retain their heading and position through handoffs;
required local targets preempt them immediately. The existing `--smoke-auto-dock`
window journey captures routine Auto, a real response and required blockers.
`decision-flow.v1` supplies the corresponding window-review
sequence; authored replies and passing checks do not supply rules or UX proof.

`optional-decisions.v1` covers real-player library targeting, a sole legal target,
search/decline at another deciding seat, free/paid opening hands, a general
confirmation and the same library choice over 480 permanents. Load stage 7
directly for a settled crowded observation. The existing headless presentation
lane exercises pile gestures, named choices for seats outside the rendered
viewport, stale press/release scopes, peer alternatives, noncommitting source and
hand reading, and actual remaining stack items. `PartnerChoiceExperienceTest`
checks the live target → optional search → private-library journey, absence of
a matching partner, accepted shuffle versus refusal, and Solemn Simulacrum's
optional search without a player picker. These tests do not approve the UX.

`play-access.v1` places source-distinct exile grants, a graveyard flashback card,
an opponent-owned exiled card and an exiled land beside the unchanged hand.
Its authored stages include retained access off priority, grant expiry,
two routes for one card, physical stack/resolution transitions and larger
collections: 37 cards in hand and 60/200 access cards. `PlayAccessPresentationChecks`
and the existing headless presentation lane cover exact source offers,
noncommitting reading, explicit unfold/return and spatial focus/pan/zoom gestures,
withdrawn disclosure and permission between press/release, and normal/reduced
motion. `PlayAccessTest` uses real Forge grants, flashback, library-top land
access and same-turn Plot access. These checks establish the boundary and gesture
behavior; inspect actual artwork at both window sizes before assessing clarity.
Large collections open at play distance. At the deliberate whole-collection
overview the card text is intentionally not a reading surface:
review moving to readable scale, inspecting and playing the first, middle and
last physical occurrences, then returning to the same source packet. A count
of 200 represented cards cannot establish that the journey is understandable.

Source candidate after 0.2.297: cleanup hand reduction has a typed, atomic
selection path. `HandReductionTest` starts a real 35-card cleanup, rejects
malformed or stale batches without changing the hand, then discards 28 physical
occurrences in one command and checks their discard triggers.
`CleanupHandReductionRegression` covers contract admission, AI resource choices
and bounded work; `HandReductionWireChecks` covers decoder validation.
The existing headless collection journey covers choosing seven keepers at both
window sizes, inspection without commitment, stale drafts and one complementary
28-card reply. The existing `--smoke-card-states` journey also captures the
35-card spread, reading and the ready-to-confirm keep selection. These are
automated checks; actual human review of this candidate remains pending.

`CounterCostExperienceTest` follows actual Loch Mare activation through mana,
counter removal and draw, and retains explicit mixed-type/distributed choices,
removal restrictions and cancellation. `PaymentCandidateExperienceTest` uses
actual Convoke assignment and its zero-assignment route to ordinary mana.
`TargetCounterExperienceTest` checks actual Battlegrowth additions, Thrull
Parasite removal and Proliferate subset/empty choices. These distinguish
already-working engine effects from input-publication and native routing faults.
`TargetPublicationTest` checks that published target facts stay readable without
reopening the live ability, retain literal-only AI amounts separately from
supported captured damage amounts, and survive a newer reentrant publication.
It also checks that stopping the real target input cannot reopen it during GUI
cleanup. `TargetSelectionProgressTest` follows a real multi-opponent selection
through select, deselect and queued rejection, comparing the human board and AI
facts at each committed publication. Existing player-target, counter-target,
pending-effect and occurrence tests retain legality and visibility coverage.
`ManyPublicationTest` extends that boundary to multiple-entity and cost choices:
retained reads avoid live reconstruction, same-input refreshes keep earlier
copies unchanged, and reentrant publication preserves the newest audience
cohort. Replacing a cost-stack entry cannot relabel its old funding query.
Its publication observer case copies four actual controller views and the public
spectator from one callback, checks distinct real hands remain private, and then
answers the current selection. A one-shot observer also publishes reentrantly:
the next observer receives the newer completed cohort once, without an obsolete
outer notification. These check the internal completion boundary; independent
transport observations retain their own publication timing.
Cleanup tests exercise the actual discard input's waiting callback and require
completion before highlight cleanup without duplicate notifications. Existing
Evangel, Convoke/nested-color and counter-cost journeys retain real payment and
resolution coverage; allocated counters remain distinct from unique donors.
`SourceActionsTest` also exercises a real stopped-priority handoff under the
existing state boundary. Its actual waiting callback invokes the global table
publisher before the successor display runs. Every seat and the spectator must
advance to the same fresh board, retire the old prompt and source actions, and
resume ordinary next-seat priority without spending mana. This distinguishes
input retirement from queued-work scheduling and catches an audience silently
retaining an older board while execution facts advance.
The complete decision context uses one retained publication owner, including
ordinary number, numeric-text and allocation callbacks. Three parameterized
`ChoicePublicationTest` cases open actual GUI callbacks inside a genuine
`CostPayment` and `HumanCostDecision` input. Changing the pushed cost's amount
without publishing must leave both the human snapshot and complete AI observation
unchanged; republishing must update the copied cost while preserving that exact
dialog's answer future. Restoring the cost and answering the child must resume
the original payment and tap its chosen permanent once. These reuse the existing
fixture and source/rules boundary, with no second engine or snapshot simulator.
`ChoicePublicationTest` enters actual controller choice callbacks to check copied
option facts, retained-read purity, deep immutability and a superseded option
query across all seat and spectator views. A choice nested inside a real cost
payment checks that replacing the active cost entry yields Unknown classification
without stranding its response future; answering still resumes the actual payment.
Existing cost-order, library-search, physical hand-choice, counter-type and nested
color journeys retain their original index, privacy and resolution assertions.
`ConfirmationPublicationTest` uses actual controller confirmation callbacks to
check retained immutable facts, private information and superseded publication
across the complete audience cohort. Lifecycle cases retire the real input
before a queued OK or Cancel dispatch and exercise its waiting callback while
the finished input is still queued: the original default survives, the waiting
transition occurs once, and neither a stale answer nor trailing publication can
reopen the question. Existing partner-search, commander-replacement portrait,
nested payment and observation journeys retain their real rules outcomes.
The existing native headless presentation lane also follows an inspected source
through activation/payment and a keyless historical source face: missing physical
candidate permission stays read-only; an authoritative candidate enables only
its exact current `SelectCard`, then an explicit counter-type option. The same
lane exercises legacy focused-battlefield selection and own/opponent counter
targets without turning an ineligible read-only tile into a command.

`CounterCostExperienceTest` also covers a two-counter cost with one counter
allocated at a time, and a Soul Diviner host distinct from its chosen donor.
The exported type-choice debit is one; available quantity accounts for pending
allocation while the permanent's actual counter total stays unchanged until
payment completes. Native decoder/immutable-state checks retain those facts,
reject inconsistent metadata and preserve the original scoped answer.

For the visual journey, launch `--experience-lab counter-payment.v1 --table-study`.
Start at 0 for forced Loch Mare payment, 4 for mixed types, 9 for Soul Diviner,
or 13 for the crowded donor choice. Read the source, activate, pay or select a
donor/type, inspect the pending debit/current stats, then continue to the draw.
Repeat both counter-type branches and each same-name donor. Use actual small
and large windows, enlarged text and reduced/normal motion. These interactive
checkpoints are authored; compare their semantics with real Forge tests and
record human acceptance separately. A passing command path cannot approve the
workspace, its source visibility or its result feedback.

The same canonical case includes actual public piles with mostly unplayable
cards, separate opponent zones, masked exile, a count-only concealed zone and
an empty graveyard. The public-pile journeys open from the real pile, read and
navigate without commands, preserve the exact source offer for an explicit
play, return through current anchors, and withdraw lost disclosures/actions.
Required-task interruption and reopening must preserve the existing decision
draft. Counts, hidden faces and opponent ownership must never manufacture an
action. Use actual-window captures to assess whether the purpose and physical
return are understandable; passing these checks does not settle that question.

The pending-effect journey in `--smoke-headless-presentation` distinguishes a
captured `+3` counter addition/three damage from a current total of twenty, keeps
unknown damage unknown, preserves the context on the stack, and checks read-only
source inspection and exact target-key/prompt submission. These use controlled
snapshots, not the rules engine.

The source-only actual-result checks reuse these modes rather than adding a
separate runner. `ImpactFeedbackChecks` in `--smoke-presentation` covers explicit
damage recipients, damage versus life loss, activity-ID deduplication, public
departures, concealment, anonymous recipients, older payloads and JSON round trips.
`EffectTransitionChecks` also composes the actual application to distinguish a
`+2 Charge` increment from six settled counters and unchanged current 6/7. It
checks receipt collision handling, blocked marker gaps, reduced motion and expiry.
`--smoke-headless-presentation` invokes `ImpactFeedbackChecks.RunPresentation`
for recipient-attached damage/life results, death between observations and the
absence of routine success/public-outcome panels. Grouped-recipient checks cover
uniform per-copy amounts, exact subsets, different amounts, repeated hits,
latest-burst replacement and offscreen focused recipients. These assertions protect
state and drawing relationships; they do not establish visual clarity.

## Real Forge coverage

Java API, rules and synchronization regressions live in
[`forge-api/src/test/java/forge/api`](../../forge-api/src/test/java/forge/api).
The Maven reactor builds the adapter and its required engine modules. For a
focused selection, retain `-Dsurefire.failIfNoSpecifiedTests=false` so dependency
modules without that test do not fail:

```powershell
mvn -pl forge-api -am verify '-Dtest=ToothyLeavesBattlefieldTest,SyncTransportTest' '-Dsurefire.failIfNoSpecifiedTests=false'
```

`QuietYieldTest` reproduces explicit passing with an affordable Lightning Bolt
through upkeep, the normal draw and empty combat, including another seat
choosing no attackers. It also checks interruption by draw triggers, effect
draws, land plays, actual combat and queued required choices. The native
`--smoke-headless-presentation` journey clicks the real Pass for now control,
observes other seats without answering them, submits the next same-token pass,
and leaves a new stack response unanswered. Client checks cover older activity
payloads and conservative defaults. These establish command behavior, not human
approval of the presentation.

`PendingEffectTest` exercises All Will Be One with Chandra entering at three
loyalty, then adding one to reach four, and a nonloyalty counter case. Projection
checks cover unknown amounts, known zero, divided totals and concealed sources.
Its prevention regression casts Chandra normally into All Will Be One while an
opponent controls Urza's Armor: the captured trigger and pending stack report
base three, then the real engine reports actual two damage and life `40 → 38`,
including the other seats' public projections. `MatchActivityTest` covers the
typed event payload and visibility boundaries separately. Run this focused
selection when modifying the base/actual contract:

```powershell
mvn -pl forge-api -am verify '-Dtest=PendingEffectTest,MatchActivityTest' '-Dsurefire.failIfNoSpecifiedTests=false'
```

The corresponding native lab cases remain authored; they cannot establish these
rules results or replace this real-engine regression.

Native real-engine journeys use the bundled Java runtime, the actual adapter
protocol, and matching card resources:

```powershell
dotnet $driver --smoke-headless-engine --engine-resources '<package>/engine' --engine-jar '<verified-current.jar>' --profile '<fresh-profile>'
```

`--smoke-headless-engine` operates a real Commander opening, a land play, a paid
command-zone cast and concession through production input without a GPU. Its
observation producer uses the existing external ingress and waits for a pointer
command's normal readback to retire before sampling again. Frames still enter
through the production update pump and audience/epoch/revision fences; a second
background polling owner cannot race these deliberate samples. Separate client
regressions cover ordinary polling, including superseded discovery and uncertain
command readback. This journey does not substitute for default-polling timing or
human playtesting. While preparing a card reader, the explicit producer continues
ordinary observations through that same ingress so a changed revision can enter
the normal source-query lifecycle. The later primed/repeated direct source reads
still require unchanged scope and revision and fail unexpected rejection without
retry. The opening watchdog remains 90 seconds. A bounded source-read diagnostic
tail records typed reasons and numeric scope generations on failure; it does not
infer a successful command or expose provider exception text.

`SmokeSourceReadChecks` in the configured-simulation and full headless groups
also drives production pointer/composition with authored external observations.
A same-revision source reply becomes ready directly. A newer-revision reply,
adapter rejection or typed supersession stays stopped during Tick-only updates;
one ordinary fresh publication starts the normal current query. Reading and
publication send no gameplay command. Fixed case artifacts belong to the
caller's profile. These controls establish a reachable external-producer
deadwait; the original CI fixture did not retain its exact source-read reason.

The opening takes two Commander mulligans: the first returns directly to
Keep with seven cards, and the second projects exactly one required bottom card.
It verifies that reading a
bottom-card candidate does not select it, its explicit reader action selects it,
and final confirmation removes it from the kept hand. Headless presentation
checks cover the same noncommitting hand reader for engine inputs and staged
card lists, including deselection and prompt replacement during a press. It
opens the commander's current source actions, drags it into play and activates
a Forest during its actual mana payment. Startup, workshop adapter
and multiplayer modes cover their own boundaries; choose them when affected.
Their entry points are in [Program.cs](../../mana-native/Mana.Table.Tests/Program.cs).

`--smoke-lobby-three-player` stops opening replies when any seat first observes
`MAIN1`, then waits for all three private views to agree on the playing game,
turn, active seat and usable priority owner. A transient phase label alone is
not readiness. Its existing 45-second opening deadline retains the latest views
on failure; it does not pass the first main phase while gathering them.

Use an immutable engine JAR whose source/hash is known. Rebuilding
`forge-api/target/forge-engine.jar` does not refresh an existing package. Do not
replace a JAR or package while another process uses it. A controlled UI fixture
cannot substitute for a real engine regression.

### API test process ownership, CI and timing trial

The API Surefire listener owns one fresh workspace per JVM. It initializes the
existing headless services with that workspace's profile and cache before tests
run, then verifies the actual cached Forge paths. Methods and data providers stay
serial inside each process. Fixed scenario traces and profiles use fresh attempts
below their process owner; existing unique temporary directories remain separate.
This is test support and does not change the shipping engine's profile contract.

Local verification keeps its serial configuration. Its process records live
below `forge-api/target/rules-regressions/api-jvms`. Each process writes a new
`process-start.json`, flushes invocation results to `invocations.jsonl`, and writes
one final `receipt.json` on JVM shutdown. Reused Surefire forks can create several
TestNG executions, so ending the first class cannot finalize the process. Failure
stacks are retained immediately; a crash without a final receipt is incomplete.

The Java workflow enables the separate `api-ci` profile for normal and extended
verification. Only the API module uses two reused JVMs, with reports separated
by actual fork owner. Upstream modules and methods within each process stay
serial. Preparation binds a fresh run to committed source, the exact JDK and
compiled reactor/test inventories. After Surefire completes, the existing
accounting machinery validates both actual process owners, complete selected
class coverage, executed class bytes, receipt/journal equality, report ownership
and real overlapping class execution. Failed, skipped, incomplete or foreign
evidence cannot certify the run. This finalizer runs in the test phase, including
an extended `mvn test`; no second API test execution is added.

Manual extended and timing-trial dispatches skip the early Java17 engine package
and shared-engine upload. Their selected test reactors and source-bound JDK
reports remain required; these dispatches provide test evidence rather than a
consumable native engine artifact. Normal PR/push runs and quick manual dispatches
with both options disabled retain the existing package and upload steps.

Normal accounting trusts TestNG to execute the selected classes, as serial CI
does. It validates every retained invocation and does not claim an independent
enumeration of all possible data-provider rows. Same-source serial/parallel
trials below provide the stronger invocation-multiset equivalence check. A fixed
case count cannot replace either form of evidence.

CI retains compact accounting even when Surefire fails before the finalizer;
raw run reports and process evidence are retained on failure. An incomplete
receipt stays a failure rather than being reconstructed from a test count.
Local focused `-Dtest` runs remain on the default serial path. The CI and timing
profiles are mutually exclusive.

Run the complete CI profile from a clean committed worktree with a fresh identity:

```powershell
$ciRevision = git rev-parse HEAD
mvn -B -ntp -pl forge-api -am test -Papi-ci '-Dmana.tests.trialId=local-ci-first' "-Dmana.tests.sourceRevision=$ciRevision"
```

Evidence lives below `forge-api/target/api-test-runs/<trialId>`. The successful
test-phase finalizer writes `accounting.json`; the workflow's always-run retention
step writes `retention.json` without promoting an incomplete accounting result.
Keep this root before changing a failed candidate, and use another fresh identity
for a cause-directed verification run.

Tests of read-only observation purity must capture both complete batches within
one existing `HeadlessPlatform.query(table, ...)` state boundary. Comparing
separately unlocked batches can mistake an intervening input publication for a
mutating read. Keep exact equality and all domain assertions; retain serialized
evidence outside the boundary and leave deliberate publications between checks.

The opt-in `api-test-trial` Maven profile compares the complete API suite in one
reused JVM and in two reused JVMs over one compilation. Upstream module tests run
once. The first mode uses the normal test phase; the second runs at integration
test; final comparison runs at verify. Packaging between modes is outside their
measured windows. Inherited JVM opens, assertions and timeouts remain in force.
There is no TestNG thread parallelism. See the pinned
[Surefire 3.1.2 fork contract](https://maven.apache.org/components/surefire-archives/surefire-3.1.2/maven-surefire-plugin/examples/fork-options-and-parallel-execution.html).

Run from committed source. Retain earlier evidence before cleaning any existing
target output, or use a fresh worktree. A clean reactor invocation compiles once:

```powershell
$trialRevision = git rev-parse HEAD
mvn -B -ntp -pl forge-api -am clean verify -Papi-test-trial '-Dmana.tests.trialId=first-pair' "-Dmana.tests.sourceRevision=$trialRevision"
```

The manual [Java workflow](../../.github/workflows/test-build.yaml) offers
`api_test_trial` and `api_trial_order`. It runs the pair on Java 17 and 21 with
fresh targets, skips the separate early engine build for the experiment, and
uses a separate concurrency group and check names. It cannot cancel or substitute
for normal required source CI. Push and PR verification keep their existing full
reactor checks and engine producer. A failed trial does not cancel its sibling
JDK; evidence from both is uploaded even on failure.

Evidence lives below `forge-api/target/api-test-trials/<trialId>`: an exact-source
manifest, mode timing boundaries, separate mode/fork reports and process
workspaces, and a final `comparison.json`. Compiled reactor bytes are checked
before, between and after modes. The comparator requires the same selected class
set and invocation multiset, including overloaded method signatures and typed,
canonical parameter values. It rejects missing/duplicate/foreign evidence,
failures, skips, configuration failures, stale or linked workspaces, unbound
journals and test processes outside their measured window. Two nonempty trial
processes must actually overlap while executing classes. The serial run at the
same source defines the expected cases; the case count is not a permanent golden.
Each fork requires root Surefire TEST XML reports. Direct `junitreports/` mirrors
for that fork's owned classes are recognized TestNG diagnostics; they do not
count as additional invocations or replace the root reports and journals.
Fork numbers are Surefire allocator labels reused across executions: after the
parallel mode, the serial process may legitimately use `fork-2`. Ownership means
exactly one serial process and two parallel processes, with each report directory
and receipt bound to the same actual label, PID and workspace.

The output records wall time, bootstrap time and per-pool peak heap usage. Heap
pool peaks are diagnostics, not process RSS or a simultaneous total. Equivalence
is distinct from a speedup. Adopting two API processes requires a pair that passes
and improves on both JDKs, then an explicit reverse-order confirmation with the
same source. Local default verification remains serial after CI adoption.
Do not change a timeout or retry a failure into a timing success. Preserve its
first journal, receipt, reports and failure cause before changing the candidate.

`ApiTestIsolationTest` and the repository's Node tests cover workspace ownership,
typed parameter identity, reused-JVM accounting and fail-closed orchestration.
Those fixtures do not replace the complete serial/two-JVM experiment.

## Experience clarity and recovery

Use [Experience review](Mana-Table-Experience-Review.md) to open the shared,
versioned Experience Lab cases and review actual screens and transitions.
The lab uses authored projections, cached art and an isolated profile. It does
not run Magic rules or mutate real decks.

The source-only `damage-results.v1` case follows a surviving creature's reported
three damage, another damage event with a public departure between observations,
then a pending base-three player target and authored actual-two result at 38 life.
Its final pair makes two Bears take one damage each and merge with an already
damaged third Bear; the shared face must show one per-copy amount and two-of-three
membership rather than an invented two-damage hit.
`counter-damage.v1` retains the separate captured increment versus current loyalty
journey. Review their actual target gesture, pending state, impact and settled
current values at small and large windows, with realistic artwork and reduced
motion. Confirm that increment receipts leave names, counter totals and P/T
uncovered, and that a crowded field does not become overlapping transient labels.
Record graphical and human review for the exact candidate; these new journeys
remain pending human review and release verification until that evidence exists.

The equipment window journey uses the production renderer and `attachments.v1`.
It reads actual exposed edges, checks the host's authoritative P/T and attached
counters, follows re-equipping/detaching, distinguishes a tapped host from its
Equipment, and navigates to a foreign-controlled Aura amid 480 permanents.
It replaces the retired layout's connection-line and badge-pixel assertions;
its real pointer gestures establish interaction behavior, not visual clarity.

The existing headless presentation lane also runs `AttachmentStackChecks` over
the production shared layout. `SharedTableStudyChecks` additionally runs the
`tapped-resources.v1` checkpoints for every viewer, verifying that the same
resource dimensions turn into a different outline without moving their centers
or crossing reserved lanes. The lab case is the visual tap-recognition review.

`AttachmentStackChecks` covers
the production shared layout: exact occurrence/controller retention, exposed
pointer targets, switching and closing readers, counter-bearing Equipment,
seat-facing layouts for every viewer, upright readers from actual left/top/right
pointer gestures, independently tapped faces and rotated attachment edges,
re-equipping/detaching, nested and foreign-controlled attachments, distinct
reference/visual ID domains, malformed links, two-player views and crowded fields.
It does not start another CI process. Use `attachments.v1` for real-window review
at 1000 x 740 and a larger window, including enlarged text, motion/reduced motion
and camera focus. Agent screenshots and automated invariants do not establish
human acceptance of the fan or its small exposed targets.

For a relevant graphical regression, use the same test driver, for example:

```powershell
dotnet $driver --smoke-card-reading --size 1000x740 --profile '<fresh-profile>'
dotnet $driver --smoke-mana-payment --size 1000x740 --profile '<fresh-profile>'
dotnet $driver --smoke-mana-payment --fixture-art --size 1000x740 --profile '<fresh-profile>'
dotnet $driver --smoke-mana-payment --headless --profile '<fresh-profile>'
dotnet $driver --smoke-headless-presentation --presentation-group mana-pool --profile '<fresh-profile>'
dotnet $driver --smoke-headless-presentation --presentation-group match-header --profile '<fresh-profile>'
dotnet $driver --smoke-headless-presentation --presentation-group attachment-stack --profile '<fresh-profile>'
dotnet $driver --smoke-headless-presentation --presentation-group pending-effects --profile '<fresh-profile>'
dotnet $driver --smoke-headless-presentation --profile '<fresh-profile>'
```

The mana journey includes hovering one floating colorless mana while blue remains
unpaid, inspecting that pool without a command, then continuing through the dual
source. Its exact-colorless checkpoint separately hovers and spends the current
usable pip. The headless presentation lane covers missing/legacy facts, foreign
owners and payers, generic versus colorless bills, restricted-pool exclusions,
changed bills/scopes and an exhausted pool at 130% text. The scenario supplies
authored eligibility; real engine mana-availability journeys retain rule authority.
For actual-window review, also run the same smoke at a larger size with an
isolated profile's text scale set to 1.3; preparation preserves that setting.
The default window run loads real Magic artwork through `MagicArtSource`.
The CI inventory explicitly passes `--fixture-art` to use the existing encoded-image
`CardReadingArtFixture` in the ordinary window and both counted windows. All
texture-readiness, pointer and geometry checks remain required, without a live
artwork-service dependency. Results and capture metadata identify the artwork
source; fixture pixels establish decoded/GPU-backed geometry, not printed-card
legibility. Use the default real-art mode for that separate visual review.
The source-output checks also use funded public-counter values of 100 and 1024
on Everflowing Chalice, plus a simultaneous C129/U3 bundle, with small remaining
bills. They compare complete measured quantities and adjacent symbols with the
actual recorded paint bounds at 100% and 130% text in small and large viewports.
Reading and fresh source cohorts must preserve pool, tap state and command count.
One keyboard-camera journey also moves a mixed source partly past the right
edge and then fully offscreen, keeping the observation and command count intact.
The same window smoke captures each counted source at both text scales after its
ordinary pointer journey, with loaded card artwork, fitted-surface and physical
window images, and matching state/frame observations in `counted-outputs-*`.
Each of those windows then hovers an actual {1}{U} hand card with C4 floating
and one Island, captures the quiet pool/source estimate, replaces the exact
offer with an unreported cost and captures withdrawal, then expands that same
seat's resources and dismisses the reading. The card is pinned before inspection;
opening and closing must retain that exact current key/occurrence and bill
without another hand click. Captures are `pool-preview-funded`,
`pool-preview-withdrawn`, `pool-preview-inspect` and `pool-preview-after-close`;
the funded and inspection frames also record state and composition in matching
JSON files. The full actual C4 quantity and inspection intent survive the entire
continuation with zero commands. The headless journey
enables the shared table and compares the unknown-cost bill with actual current
frame card bounds. Each GPU withdrawal checkpoint makes the same independent
viewport/face assertion and records `pool-preview-withdrawn.json`, preserving
physical card space even after funding metadata disappears. These sparse-frame
checks do not claim overlap-free placement on a fully packed battlefield.
Further headless coverage checks pool-only and mixed witnesses, repeated steps of one color,
unrelated positive colors/seats, ambiguous modes, missing/unsupported/X/bounded
previews, stale revisions, hidden sources, empty pools and foreign/unknown priority.
Beginning the current cast must retire the estimate; the actual payment's
existing Spend ring and permission then take over with its full actual count.
The contextual-reading candidate additionally checks the excluded C1/unpaid-blue
payment continuation, current pinned reader and chosen rules face through
CloseView and Escape, exact
full-name/count text bounds and separation from physical cards and turn controls.
Same-decision authored publications exercise mixed colors and 1024, literal
extra keys, decreases, removed colors and an empty pool. Privacy loss retires
the old reader without restoration. Remote-seat loss closes its reading while
preserving a still-valid owned source; actual game/viewer/decision changes revoke
their old scopes. A real polled observation failure covers recovery without a
new accepted snapshot. A connected variant in the existing header checks uses
the real late Social painter with an open drawer and unsent text. An exposed
remote-seat pip must close that drawer/focus while preserving the draft, current
owned reader and bill. Dismissal returns the chat toggle without reopening the
drawer; only a new deliberate chat click opens the preserved text. Typing/Enter
while reading cannot capture or send that draft. F1 guide takeover verifies the input filter
runs after every producer while higher views retain their own close controls.
The same after-close continuation also checks the entire current Rules/Artwork
button and its actual panel shadow against the visible phase arc, current cards,
source actions and bill. It copies the completed frame before asserting, then
uses the actual footer center to flip to complete rules and back. A real phase
click toggles and restores its own saved stop while the exact card key, decision,
bill and zero-reply boundary remain intact. The existing Loch Mare reader repeats
the same frame oracle with its current live-state/ability column before and after
its rules flip. No new fixture or CI mode is needed. The counted physical windows
reuse that oracle and gesture continuation at both text scales, saving
`reader-controls-rules` and `reader-controls-artwork` images and checkpoint JSON.
The test-only baseline at `624dc0bff6f1dd2b6fe5c665da3d29fff1af715f` compiled
against unchanged production and failed the first whole-footer clearance check
after nine prior checks. Its center diagnostics were true; the later new flip
and phase gestures were unexecuted. That first failure remains preserved.

These checks reuse existing runners and keep geometry, final-hit isolation and
old-action/ResolveHit assertions separate. The geometry oracle measures complete
name/count text inside each resource token, reserves actual current card and
bill bounds, and retains the same 500-pixel seat-proximity requirement.
The generic bounded workspace prefers fully clear candidates before its weighted
collision fallback. Its five preferred placements can project horizontally and
vertically into clear intervals: two solid-axis sorts and ten linear scans, then
the original nearest 24 edges and viewport endpoints, at most 681 scored slots.
One generic decision-dock visibility predicate owns both existing draw gates and
both reservation copies. Renderer defaults still reserve the dock for ordinary
board arrangement and camera calculations; a suppressed painter contributes no
phantom dock. Physical cards, bills, resources, portraits, turn controls, piles
and command areas retain their reservations. This remains a finite heuristic;
a fully packed table may have no clear nearby region.
For a focused iteration, append `--presentation-group mana-pool`,
`--presentation-group match-header`, `--presentation-group attachment-stack` or
`--presentation-group pending-effects` to the existing
`--smoke-headless-presentation` invocation. These call the same pool/payment
clarity and lifecycle group, connected header/Social group, attachment pointer
group or `PendingEffectPresentationChecks`, respectively, with that exact receipt
label. The pending-effects selector includes the required-recipient placement
counterexample and actual pending-source/target journeys.
An omitted selector runs the unchanged full sequence labeled `all`. Unknown
selectors fail. CI retains its literal full invocation, protected by the existing
exact argument-array check in `ci/test-native-verification.ps1`; focused receipts
are partial evidence and cannot replace the required full suite.
Failure-only mana-runner snapshots preserve the current frame, measured text,
resource parts, physical and control reservations, and final hit intent types
without composing a new frame or invoking actions. The connected Social fixture
also copies its checkpoint before the first assertion or old-hit activation.
It checks the real centered button label inside its original bounds, then
drawer/draft, current reader/bill, final isolation and stale-hit behavior.
Local code candidate `7b345c4544175c7711ec133e12f123e6714b5961` passed 2623 full
headless checks (`all`), 101 focused pool checks (`mana-pool`) and 44 ordinary
pointer/payment checks. Each actual window suite passed 84 canonical checks:
44 ordinary payment checks and 20 counted/preview/reader-control checks at each
text scale. Both 1000 x 740 and 1600 x 900 cover C4 inspection, dismissal,
Rules/Artwork and phase-toggle restoration at 100% and 130% with reduced motion;
the ordinary C1 payment capture is 100% only. The reader continuation sends no
engine reply; the ordinary payment journey retains its 21 authored replies.
Social/guide and lifecycle coverage is headless. All eight new Rules/Artwork
window images received agent visual review; human acceptance remains pending.
The footer clears the phase arc in those scenes. The separate full-card body
audit and its subsequent candidate are recorded below.
Source/compiled hashes, first logs, 44 capture pairs per window and receipts
remain in the ignored `reader-control-layout-checks-20261030` evidence directory,
including `candidate7b34-first.json` and the original `baseline624d-first.json`.
The earlier contextual-reading receipts and correction addendum remain unchanged
in `contextual-mana-reading-checks-20261030`; reconstructed scenes are not passing
integration evidence. These bounded placements do not guarantee a clear footer
on a fully packed table: the retained-region fallback can still overlap.
Final exact-head CI and human UX acceptance remain separate and pending.

The full-body continuation copies the actual loaded artwork, contiguous
backing/shadow surfaces and emitted frame-stroke bounds before its first
clearance assertion. It checks the phase arc and actual phase hits, retaining
the exact card, bill and zero-reply boundary. Its test-only baseline `d798ec8f`
failed against unchanged production. An initial union-based correction also
failed the existing attachment pointer assertion; failure-only copied facts
identified the retained reader covering another card's physical target.
The original assertion remains intact; the focused attachment selector exercises
that same group without replacing full-suite CI.

Each after-close, Rules and Artwork checkpoint also independently measures the
actual emitted land text and current player-nameplate targets against the bill.
It saves those facts before asserting. Test-only baseline `b15a6673` reproduced
the enlarged-text bill overlap after the body correction; its original failure
and the earlier body/pointer failures remain preserved, without retries.
Executable candidate `0f5c3d63dddada13e8749df75944f197c5b84237` passed 2623 full
headless checks, 101 focused pool checks and 280 focused attachment checks.
Each actual 1000 x 740 and 1600 x 900 window passed 94 canonical checks:
44 ordinary payment checks and 25 counted/reading checks at each text scale.
The reading continuation retained zero replies; ordinary payment retained 21.
Current source and compiled-output hashes stayed unchanged across those runs.
The earlier 45-check ordinary-motion reading run belongs to `1d7d9df4`, before
the two-file bill/readout correction; it does not prove body clearance throughout
animation. Human review remains pending for the exact candidate. Sparse-scene
clearance does not establish universally clear packed placement.

The normal native UI inventory runs this window journey at 1000 x 740, including
both text scales. Only after the ordinary journey and both counted-source/preview
windows finish does the producer write `mana-payment-ci-results.json`: one
ordinary array receipt containing their actual checks. The shared UI runner
keeps its existing result contract; wrapped per-window diagnostics remain
separate. Run the larger window locally for the additional scale review.
These are controlled presentation facts, not another mana rules implementation;
inspect the physical frames separately and keep human clarity review pending.

Other focused modes include `--smoke-priority-flow`,
`--smoke-cluttered-changes`, `--smoke-recovery`, `--smoke-state-clarity`,
`--smoke-allocation`, and `--smoke-deck-experience`. Consult the
[native guide](../../mana-native/README.md#focused-verification) and driver rather
than running every mode for every change.

The existing `TargetSelectionProgressTest` casts the real Crackle with Power at
X=2, selects a legal one-of-two player subset and confirms it explicitly. It
checks the actual eight-mana payment, stack entry and ten-damage result. Progress
coverage adds selection/deselection and retirement; `TargetPublicationTest`
checks the same decision cut, immutable retained values and private audiences.
The first unchanged-production cast passed. This is a bounded reproduction,
not proof of the cause of a secondhand player report.

Additional real casts cover maximum-target auto-completion for two players or
a player plus a creature, eleven manual mana activations, and partial manual
payment followed by a still-payable Auto remainder. A retained failing cast
exposed stale Auto availability after Shivan Reef's colorless activation left
two red symbols but only one red source; one offered Auto attempt left payment
unfinished. The regressions require the existing `InputPayMana` owner to refresh
its current Auto plan after payment changes, withholding an unpayable offer while
preserving payable remainders. This reproduces a concrete payment failure path;
the original player's precise cause remains unconfirmed.

`PendingEffectPresentationChecks` follows a real exposed player click through
an authored current prompt refresh and a separate confirmation-center click.
Its test-only baseline `962af4eb` fed the new optional progress field through the
old decoder and failed the missing-summary assertion after 2480 prior checks;
the captured frame retained one SelectPlayer and no CompleteSelection. The
original failure and pre-assert state/frame/hit facts remain preserved. Schema
checks distinguish unknown from zero and reject malformed or misplaced facts.
Use the existing full headless lane for these checks; no focused receipt can
replace it. The existing `--smoke-state-clarity` window journey exercises the
staged-target summary and explicit completion at both text scales. Run it once
at 1000 x 740 and a larger window, then review the actual captures. Those authored
GPU scenes establish presentation and gestures, not a second rules engine or
human acceptance.

For layout/input changes, inspect the smallest supported physical window and a
larger window, including affected text-size and motion settings. Look at actual
`-window.png` captures and perform the relevant clicks, not only the design
surface. Preserve the observed problem and manual follow-up; test totals,
screenshots, and timing measurements are not human acceptance.

### Capture a real saved deck workspace

The existing native driver also supports `--capture-deck-workspace`. Prepare an
isolated seed profile using the app: import and select a realistic saved deck,
set text size to 130%, and let its authorized artwork populate that profile's
`art` cache. Close the app, then copy that isolated seed to a separate profile
for each window size. Do not point this journey at a player's installed profile.
It requires a saved selected document and a complete real Forge engine bundle;
it does not create the synthetic analysis fixture used by other regressions.

After building the same driver above, run:

```powershell
dotnet $driver --capture-deck-workspace --profile '<isolated-seeded-profile-1000>' --engine-resources '<package-engine-directory>' --size 1000x740
dotnet $driver --capture-deck-workspace --profile '<isolated-seeded-profile-1540>' --engine-resources '<package-engine-directory>' --size 1540x1000
```

The journey follows actual pointer targets through Home, Build, Tune, an engine
relationship (or a card-linked finding when available), full-card reading, Test,
a draw-only sample and Home again. It saves `workspace-*-window.png` native-window
captures, matching design surfaces/state JSON and `workspace-capture-results.json`
in the chosen profile. Missing optional analysis content is not invented. It can
save a practice sample, so use a fresh copy of the seed for another capture.
Its bounded wait and accepted-pointer checks are capture safety only; inspect
the native windows and interact manually before recording human acceptance.

For gesture changes, retain the actual before, held, release and result states.
Exercise cancellation arriving with release, and changes to the exact action key,
permission or visibility during the gesture. Slow background observations must
not flicker controls or retarget a held press or armed intent. Check cold and
warm image caches when image loading affects the journey. Use the relevant
existing harness and record human feedback separately from these assertions.

`HostConcessionTest` exercises a real mixed human/policy table and TCP guest
continuation after the host concedes. Its controlled loss-revelation cases require
the concession receipt before acknowledging any survivor's disclosure, preserve
an already waiting survivor choice, and check continued current-scope decisions.
The existing headless presentation lane separately runs
`ConcessionLifetimeChecks`: actual confirmation clicks and ordinary session polls
keep both host and guest watching the active table, with private hands filtered
and table departure still explicit. These checks do not establish human UX
acceptance or reproduce an unrecorded player's exact match.
`StartupLifecycleTest` controls the existing rules-state boundary to hold queued
startup while the table closes or a real seat concedes. It waits for the actual
queued worker, checks departed in-game zones stay empty and surviving players
retain their registered decks, then answers current decisions until normal play.
Companion checks retain the original outside-game sideboard object and reject
resumed setup or stale answers. The tests also preserve unexpected setup failures
and require no timing race or retry.
`MatchCompletionRegression` runs in the existing client suite and uses a
controlled clock to verify the dependent local-return barrier, exact game/viewer
scope, stale publications, cancellation and both delayed and hung observations.
Real native journeys retain their original watchdogs while waiting for actual
departure or completion, including conformance-to-rematch and workshop returns.

## Keyword explanation checks

The keyword-help candidate extends the existing presentation lanes.
`KeywordHelpChecks` exercises exact engine-label matching, qualified mana costs,
wrapped multiword phrases, original Unicode offsets and missing/unknown facts.
The headless presentation journey uses real composed hit geometry to hover
keyword rows and Rules text, transfer into the popup, dismiss it and revoke
changed or concealed descriptions without a gameplay command. Normal dwell and
reduced motion remain distinct. These checks certify presentation behavior,
not a second rules engine or human readability approval. All source descriptions
come from current `PublicState` records; unrelated prose and absent catalog facts
must not acquire guessed help.

## Local command diagnostics

The source implementation after 0.2.290 adds a journal for ordinary `Submit`
and `DecisionAdvance` commands; connection, lobby and internal finite-revocation
cleanup operations are outside its coverage. The files are
`<profile>/diagnostics/client-decisions.jsonl` and one previous file. A new run
records a schema/build header. Events include a local sequence and timestamp,
command family and outcome stage, submitted numeric value, current target
progress, counted remaining mana and execution step when disclosed. The source
name is only the current decision's visible portrait; this can be a card the
local player chose from their hand. Review excerpts before sharing them.

The ability-control follow-up adds disclosed turn, received automatic-pass and
quiet-permission availability, and available/ignored ability counts. Older logs
without those fields cannot explain why Auto stopped. No tokens, ability IDs,
card handles or ability rules are recorded. A permission change is retained even
if the outer revision and decision ID remain equal; identical polls still coalesce.

The journal does not collect complete zones, raw snapshots, live action handles,
chat, arbitrary text replies or exception messages. Nothing uploads automatically.
Unknown or truncated bill evidence remains labelled unknown. Retention is bounded
to 64 event records and 256 KiB per file, with at most one previous file; each
encoded event is capped at 8 KiB. A 64-entry background queue may drop older
records under load, recording loss and sequence gaps. The background writer
flushes each record's application buffer; it does not guarantee disk persistence
after power loss. Closing drains only within
a bounded grace period; a crash or storage failure can lose the tail. Absence of
an event never proves that nothing happened.

`ProviderReturned` describes dispatch acknowledgement, not an applied effect.
`ProviderObservationReturned` is not replica acceptance. Accepted/discarded
publications are separate, uncorrelated facts, and identical polling is coalesced.
Only a rejection from dispatch receives the command-stage `ProviderRejected`; a later failed
observation cannot retroactively reject an acknowledged command. Observations
returned after their epoch retires do not supply new decision/source facts.

Source reads now reach this same journal through `SourceRead` events. Their
payload contains a closed outcome reason and numeric request/current generation,
epoch, viewer and revision stamps. No source face, game/decision/action handle,
query result or provider exception text is recorded. `SourceActionSession` owns
its query generation; `ClientSession` checks the central exact current-source
context on the owner thread. Completion for a retired read preserves its old
numeric attribution with `Current=false` and cannot describe the new viewer's
decision. Throwing listeners and journal failures cannot alter read state,
capabilities, command admission or recovery.

The existing client runner includes `SourceReadDiagnosticRegression`. Controlled
requests cover current unsupported/rejected/timeout/cancelled/unavailable/
unexpected results, empty and malformed catalogs, response-context mismatch and
the three method-specific source signals. Actual `ClientSession` viewer ABA,
Reset and null transitions combine held success/failures with a fresh reader;
privacy canaries, exact occurrence negatives, sink isolation and the real bounded
journal writer are checked separately. A safe `source-read-superseded` signal
makes only the catalog stale; `source-read-changed` remains failed. Neither
starts another query for an unchanged context or dispatches a command.
Unexpected query work uses fixed-text `source-read-failed` and an unexpected
failure category; private cause details never enter this journal.

The configured-simulation native group also runs the existing child-process
probe's source-read cases. Actual IPC checks distinguish both typed source
outcomes and old untyped rejection, then require an ordinary fresh observation
before one explicit current source command. The same codes on command,
ordinary observation and history methods remain rejections. These authored
envelopes test process/session boundaries, not a Magic source mutation or the
cause of the earlier intermittent Forest revision rejection; that cause remains
unclassified. No source-read retry or fence relaxation is inferred from it.

The existing `Mana.Client.Tests` runner includes `ClientDiagnosticRegression`
and `ClientDiagnosticJournalRegression`. They cover command stages, unchanged
polls, definite/uncertain failures, stale completion, automatic dispatch,
subscriber containment, sparse disclosure, real-file retention, loss accounting
and harmless storage failure. These are client/fake-provider and local-file
checks; they do not establish a real Forge cast, human UX acceptance or recovery
of a historic incident which was never recorded.

## Profiles and artifacts

The payment/history source slice after 0.2.317 extends the existing tests rather
than adding a replay harness. `MatchHistoryTest`, `ScalingManaPaymentTest`,
`ExecutionJourneyTest`, `ExecutionDisclosureTest` and `SyncTransportTest` cover
actual bills, output/spending, preview suppression, refunds/restoration,
audience filtering, pre-eviction capture, cursor bounds and capability negotiation.
Run them with the normal `forge-api -am` Maven test selection on Java 17 and 21.

`Mana.Client.Tests` registers `MatchHistoryRegression` and
`MatchHistoryArchiveRegression`: typed admission, stale generations, gaps,
background storage, restart, late final chunks, unobserved tails, corruption,
byte limits, public/private export and safe report focus. The existing headless
presentation runner includes `HistoryWireChecks`. The real headless-engine
journey calls `HistoryEngineJourney` through the actual Java RPC/native decoder;
use a freshly packaged matching engine, not an older release JAR. Both existing
card-reading native CI sizes exercise the History reading journey at 130% text,
including stable selection, card inspection/return, disclosure revocation,
saved-match navigation and zero game commands. Preserve first failures and
physical captures; human readability review remains separate.

The announced-target source slice registers `HistoryAnnouncementRegression` in
the same graphics-free client lane: ordered original/retarget snapshots, legacy
absence versus known empty/unknown, strict typed bounds, immutable duplicate
admission, actual archive write/restart, and public/private export closure and
explicit omission. `HistoryAnnouncementPresentationChecks` runs in the existing
configured and full headless groups at both maintained window sizes and 130%
text. It reads the production History detail surface with no current cards and
proves the recorded names/controller/type/zone and divided allocation cannot
become a source reader or game reply. The existing wire and actual-child history
checks cover optional schema-two requests, legacy downgrade and unrequested
future-schema rejection. These authored checks do not establish that a live
match which predates this schema retained targets; missing old facts stay
unreported and are never reconstructed from a later board.

The normal app profile is `%LOCALAPPDATA%\ManaTableNative`. Development and test
runs use `--profile <fresh-directory>`; never use a player's installed profile
or production installation for lifecycle tests.

Retain the exact source revision, package/build metadata and engine hash with
reproduction steps. A dirty candidate also needs the reviewed assembly hash,
base commit and retained diff identity; the base commit alone cannot identify
the tested binary. Useful artifacts include:

- `native-error.log`, `client.log`, and `engine.log` in the selected profile;
- bounded `diagnostics/client-decisions*.jsonl` excerpts when that build records them;
- the journey's result, observation or semantic-trace JSON;
- physical-window captures or a recording for visual/input failures;
- Maven Surefire reports and engine decision traces for Java failures.

Keep profiles, caches, packages and test output out of commits. Inspect the first
failure before rerunning, weakening an assertion, or adding a retry.

## Packaged verification

Use a fresh extracted native package or a newly built matching preview, as
described in [Releases](Mana-Table-Releases.md). Check `SOURCE.txt`, `build.json`
and the engine hash before attributing a result to a revision.

Real-engine test modes accept `--engine-resources <package>/engine` and an
optional explicitly verified `--engine-jar`. The production executable accepts
its documented app options, not test harness flags.

Installer and updater lifecycle scripts use separate smoke application
identities and profiles. Follow the [release guide](Mana-Table-Releases.md) for
the applicable installer, managed migration and installed-update checks.
Fixture downloads do not establish real release bandwidth, and a command-line
patch reconstruction does not establish installed restart behavior.

## CI and review

Keep a PR in draft until its final head passes the applicable required checks:

| Check | Responsibility |
| --- | --- |
| `desktop` in [Mana Table](../../.github/workflows/mana-table.yml) | Lightweight repository tools, documentation and CI contracts; the historical check name does not denote a second client |
| `Verify and package Windows x64` in [native Windows release](../../.github/workflows/mana-table-native-release.yml) | Shipping native package and its required client, engine, UI and installer/update evidence |
| `Test with Java 17` and `Test with Java 21` in [Test build](../../.github/workflows/test-build.yaml) | Engine/API reactor verification on both JDKs |
| Applicable [iOS compatibility gate](../../.github/workflows/ios-compat-gate.yml) | Upstream iOS/MobiVM compatibility when affected |

The explicit workflow steps and `mana-native/ci/native-ui.ps1 -ListOnly` define
automatic coverage. A local mode's existence does not mean CI runs it. The
extended inventory remains available for targeted investigation; it is not the
default local checklist.

The package producer builds the source-bound harness, overlays the actual
packaged policy/boundary assemblies, and shares immutable runtime, source and
harness artifacts before either native verification suite runs. The required
`native-verification` matrix has exactly two cases. `presentation` runs the
unchanged `--smoke-presentation`, `--smoke-headless-presentation`,
`--smoke-headless-clutter` and `--smoke-headless-priority-flow` modes with their
existing profiles and assertions. `engine` runs the unchanged
`--smoke-headless-engine` journey against the verified packaged runtime and
resources, then the existing `--smoke` four-client TCP and mixed-lobby journey
against the production JAR. Both restore the source-bound harness; the engine case additionally
requires the bound launcher. Neither rebuilds the application. UI and installer
jobs proceed alongside them. A failure does not cancel the sibling suite, and
separate reports, logs and provenance manifests are retained even on failure.
The normal Windows aggregate requires both cases, every UI shard and all
existing lifecycle checks; available artifacts do not establish success.

Within native verification, the installed SDK update lifecycle starts after the
immutable tools artifact is available. It can run alongside packaging. The
product's managed migration lifecycle still waits for both tools and the actual
package and verifies the real Forge-backed application. Both jobs remain required
by the Windows aggregate and upload separate failure evidence. This scheduling
change retains the full lifecycle tests; runner availability still affects time.

`test-native-ci.ps1` also runs `test-source-receipt.ps1`. These cheap fixtures
exercise production rejection of receipt-only input and smoke rejection of
missing, changed or mismatched source, version, build metadata, archive hashes,
sizes and runtime-embedded metadata. Production installers continue using the
actual source ZIP; only isolated smoke identities use its producer-bound receipt.
Both paths run in the existing native checks and installer/migration jobs.
Launcher fixtures additionally reject missing/altered launcher bytes, wrong
lengths, missing or foreign source receipts, an unverified harness and a reused
launch directory. A positive case places an unrelated engine beside the inputs
and verifies that the actual launch pair still uses the packaged dependency.
The test-only launcher stays outside the extracted shipping inventory. These
small byte/metadata fixtures use no JVM, graphics, downloads or installed code;
the engine matrix suite supplies the actual gameplay execution evidence.

The [orchestration fixtures](../../mana-native/ci/test-native-verification.ps1)
execute the actual PowerShell restore and run blocks
extracted from the workflow, with controlled command stubs. They verify the four
presentation invocations and distinct profiles, both engine commands and their
distinct fixture/production JAR requirements, immediate stop on a failed mode,
and rejection of missing, malformed, failed or non-continuing mixed-lobby prefix
evidence. They also reject inflated UX/outcome/qualification claims and
empty, unknown or differently cased suite names before any command runs. They
do not replace the controlled assertions or real-engine journey in CI.

The installer workflow has a read-only PR caller and a master-only staging
caller. The required Windows aggregate rejects missing or foreign job results,
expects exactly its authorized caller to succeed and the other to be skipped,
and requires every remaining dependency to succeed. Repository tests execute
that actual aggregate script for both contexts, remove each required result,
inject a foreign result and reject failed/cancelled/skipped matrix results. They
exercise release staging/promotion failures through injected API fixtures.
Private drafts do not establish a successful release or bypass final source CI.

`test-previous-update.ps1` exercises actual request construction without network
access: only the fixed release-list API request receives the supplied token,
public assets remain anonymous, and foreign or credential-bearing URLs fail.
Its existing fixtures retain previous-package identity, source, size and hash
rejection. These checks run in the required native logic job; they do not replace
the production discovery and installer journey.

The existing repository lane also exercises the shared read-only GitHub transport
with fake clocks and responses: timeout recovery, bounded transient HTTP/socket
retries, rate-limit pauses, original-deadline exhaustion, and immediate rejection
of malformed, oversized or unauthorized responses. Discovery/publication fixtures
retain the exact source, repository, producer-attempt and artifact checks; failed
provenance is never a retry condition. No external API, rerun or release mutation
is used by these tests.

`source-export.test.cjs` calls the same PowerShell source-export helper used by
production packaging against a tiny real Git commit. Opposite host EOL settings
must produce identical members, LF defaults, explicit committed CRLF exceptions
and unchanged binary bytes. A dirty checkout, different HEAD or local attribute
override must fail before output. Existing archive hash/size and receipt checks
remain required; this fixture does not build an application or approve a release.

The [manual transport benchmark](Mana-Table-Releases.md#measuring-artifact-transfers)
is outside the required aggregate and never runs on ordinary PRs or releases.
Its exact-byte checks and action timings compare wrapped versus raw transport;
they do not replace native or installer tests. Record the benchmark run and
payload identity when reporting results, separately from full-build wall time.

Record the exact tested head and completed workflow links. Earlier-commit
success, an uploaded intermediate engine artifact, or an unpublished release
draft does not establish success for the final source. Native publication checks
the merged master revision and matching artifact identity again. Human review
remains separate from these automated gates.
