# Multiplayer AI framework and investigation

The [AI experiment framework](Mana-Table-AI-Experiments-Design.md)
implements paired decision evaluation, balanced natural A/B scheduling and a
separate casual-play scorecard. Its first runner produces descriptive private
reports; confirmation statistics and human review remain separate. See the
[runnable examples](../../mana-native/experiments/README.md).
Current release qualification is not a policy-strength benchmark.

## Targeted modal exploration correction

The default source candidate uses `casual-commander.v6.targeted-mode-guard.v1`.
The experiment registry retains original v6, its attachment ablation and the
existing experimental policies with this guard disabled; paired comparisons
therefore keep an explicit unchanged control.

A player reported Gitrog destroying its own Spelunking with Origin of
Metalbending. A four-seat real-rules setup with Spelunking, three Forests and no
creature reproduced the policy decisions from actual owned provider frames:
eight seeds proposed an Origin cast, and all eight selected Spelunking at the
resulting required target prompt. With a creature present, the baseline instead
chose the counter mode in all eight mode replays. These are separate decision
replays, not a recorded natural game or an end-to-end AI-host continuation.
A subsequent controlled seed-zero rules continuation used the real native
decoder and command encoder for each fresh Forge input. Original v6 submitted
four accepted commands, spent two mana and put Spelunking into its graveyard;
the candidate submitted one priority pass, retained Spelunking and tapped no
Forests. This short driver used empty decision history at each step; it does
not exercise the shipping AI host's retained plans or establish full-game quality.

Origin's counter-mode follow-up is unmodeled. That makes its aggregate modal
graph incomplete even when that mode has no available recipient. The generic
cast exploration fallback then assigns a positive score without assessing the
target trade in the usable destroy mode. The modal root itself has no target,
so the earlier guard for directly targeted unknown effects misses it.

The candidate declines this exploration when an unassessed operation graph
contains both mode choices and targets. It retains mandatory-choice handling
and fully assessed favorable modal casts. The corrected policy passes on the
actual no-creature priority frames in all eight replay seeds. This is a
conservative boundary: useful but unmodeled targeted modal spells also wait.
Modeling their individual usable modes is further work. This correction does
not establish general strategy strength, natural-game quality or faster play.

The release evaluation has seventeen controlled engine goldens, followed by four
required natural games. Its typed-return vigilance case verifies current-policy
attack staging, three real blocks, attributed combat damage and an elimination
without treating the partial fixture as a completed game. The exact-source CI
engine suite also requires that targeted golden; see the
[testing contract](Mana-Table-Testing.md) for its evidence boundaries.

## Experimental basic land acquisition

`casual-commander.v7.library-acquisition.v1` is an explicit experimental candidate
for mechanically certified acquisition of offered basic lands from its own
library. The provider binds optional facts to the actual current zone-change
choice; current keyless option faces and indices remain the entire authority.
Supported direct and remembered-bundle shapes are described in the
[frozen experiment plan](Mana-Table-AI-Library-Acquisition-Experiment.md).
Original v6 stays available as the frozen baseline. Replay grades and actual
rules continuations measure this component separately from Commander strength.

A separate [punisher-choice design](Mana-Table-AI-Punisher-Choice-Design.md)
records the reproduced Palantír failure: incomplete life-loss uncertainty can
outrank a known opponent draw. That proposal requires narrowly qualified
recipient/dependency facts and a separate risk-policy experiment.

## Direct attachment capabilities: source candidate

`casual-commander.v6` evaluates the shared
[attachment capability subset](../../contracts/card-capabilities/README.md):
literal signed P/T and a closed set of direct keyword grants on normal creature
Auras. It compares the recipient's current public characteristics before and
after the modifier, counts only newly effective keywords and applies the rules
owned player relationship. Zero toughness and marked lethal damage can make a
modifier harmful; indestructible prevents only the latter in this nominal
comparison. Missing or overflowing characteristics remain unassessed.

The policy does not assign the Aura a second permanent body, infer a direction
from its name or prose, or credit Rancor's future return trigger. Dynamic,
conditional or mixed unsupported continuous modifiers stay wholly unknown.
Known positive attachment choices outrank unassessed fallback scores. An unknown
non-cost target uses current cancellation when completion is unavailable;
required prompts without cancellation retain a legal bounded answer. Unknown
targeted casts no longer receive generic positive exploration value. Selection
costs, existing partial damage evaluation and explicit optional completion keep
their own handling. Work and command-scope limits remain enforced.

The recorded v5 Rancor failure remains intact. Re-evaluating that old Unknown
frame under v6 demonstrates safe cancellation, while controlled actual Forge
observations exercise the new supported modifier path. These prove different
properties; neither establishes that the earlier campaign timeout is fixed.
Archive's first bridge consumes definition exports into potential graphs. Full
strategy packages and a Mana Table strategy-package consumer remain future work.

## Gitrog land-engine audit

The [Gitrog audit](Mana-Table-Gitrog-Audit.md) records two reproduced shared-engine
failures: resolving nonmana costs lost their payment owner, and simultaneous
extra-land-play grants overwrote one another. The corrected payment context uses
the existing typed cost facts; it adds no card-name rule to the policy. Three
ordinary-policy upkeep goldens and a real land-recursion journey cover these
boundaries. A completed full-list sample remains separate from strategic quality
and from coverage of unobserved card branches.

## Private failure provenance

The source candidate retains an optional immutable `AiFailure` on seat views,
decision history and host faults. It records the owned input, task, causal
episode, remaining work and elapsed decision time, with a validated cause code.
Capability gaps, corroborated local/episode work limits, active-time limits,
route saturation, invalid output, policy exceptions, uncertain execution and
accepted-command no-progress remain distinguishable in private evidence.

Public Java fault reasons, terminal behavior, policy choices, budgets and
command/observation timing are unchanged. A policy exception cannot contribute
raw text or card data to the descriptor. Genuine owner cancellation and retired
late results remain non-failures. An independently thrown policy cancellation
retains its precise cause while preserving the existing coarse Cancelled
disposition; that liveness limitation is recorded in the
[reviewed reliability design](Mana-Table-AI-Reliability-Design.md).

Replay format 1 accepts older records without this additive field and verifies
that present evidence belongs to its original decision record. No work-budget
object or executable command is retained by the descriptor. Recovery changes
and qualification of deck versions keep their separate reproduction and
gameplay gates.

## Response preparation is independent of pass consent

An external controller previously requested its availability scan only after a
NoResponse grant. Requiring an authoritative Absent frame before that grant
exposed a bootstrap cycle: ordinary bot frames stayed Unknown and no consent
could start. Unknown remains ineligible; neither an empty action catalog nor
the preparation receipt can substitute for the controller's completed scan.

The optional `automated-priority-responses-v1` host port prepares one exact
current priority input after pacing and observer acknowledgement. Its closed
Prepared receipt confirms only the owned attempt, with no grant sequence, pass
or gameplay receipt. The native adapter retires the preceding rich action scope
and ACK cursor. The host must obtain another owned rich observation before
granting or evaluating a policy. Available and bounded Unknown results preserve
ordinary policy control; older providers keep that fallback without a new RPC.
The attempt latch follows the exact input, source generation and public prefix,
not metadata revisions. Lost current-world receipts remain uncertain; late
epochs and known retired inputs cannot become fresh authority.

That decision scope is separate from the passive audience's lifetime. A stable
process/world-bound audience lease permits owned history before the next rich
read, including immediately after preparation. Valid same-audience refreshes,
concession and a rejected table replacement preserve it. Actual world/process
retirement, authoritative removal or malformed discovery retires the lease;
reappearing identifiers receive a different lease. History checks that exact
lease before dispatch and after the reply, so an old in-flight read cannot
cross removal and re-admission. This never restores stale action offers.

Client host regressions and the native `priority-responses` headless group cover
this lifecycle, including malformed wire receipts and misleading Absent metadata.
The real-engine controlled opportunity also requires an actual Unknown input,
independent preparation, a freshly decoded Absent frame, a certified rules pass
and acknowledged retirement. It reads actual history immediately after Prepared
without first refreshing decision authority. Its basic-land simulation is a transport check;
the varied four-game natural campaign and human UX review remain separate gates.

## Mechanic qualification and internal choices: source candidate

The campaign still has no fully qualified deck lists. Five defining witnesses
previously had no verifier, independently of whether a sampled game finished.
The consuming-artifact slice adds one: an accepted activation of an owned
artifact sacrifices that exact source, resolves, and produces an attributed
one-card draw with public source and hand/library confirmation. It uses the
same bounded causal reader as the campaign, without a card-name strategy.
A controlled real-engine opportunity delegates the activation and payment to
the production policy; it does not establish natural deck execution or general
strategic timing. Equipment remains a separate gap: attaching is not a modeled
effect, and treating every attachment as beneficial would be unsafe for cards
with harmful or triggered consequences. Missing or truncated evidence must not
be reported as a poor decision.

An already-announced stack occurrence can move between resolution, choice and
cost without announcing another action. The cadence comparison now preserves
its original reading beat through those internal steps only when the exact
queue, targets, known execution identity and public events agree. Terminal
outcomes, new public effects or abilities, identity changes and unknown evidence
keep their ordinary reading beats. Every answer still uses fresh decision
authority. `AiRepeatedCadenceRegression` exercises this through the actual host
with a fake clock, including conservative boundary controls; it does not measure
backend or policy compute time.

## Automated waits and payment cadence: source candidate

A friend reported that AI players were stalling games, without a version or
specific decision. The exact cause remains unidentified. The retained local
profile was an older 0.2.348 session; its logs do not establish a defect in
0.2.364. The audit did reproduce a separate boundary failure: held provider
operations ignored caller cancellation, and a late execution receipt could
still be accepted by the host after cancellation.

All four `IAutomatedSeatProvider` methods now accept an optional cancellation
token: enable, observe, execute and report a fault. The host bounds each provider
operation, including a provider that blocks before returning its task or ignores
its token. The provider and transport use the existing 45-second duration. One
transport deadline covers readiness, the write gate, writing, flushing and the
reply; entering a later phase does not start another 45 seconds. Cancellation
and host shutdown release the host's waits without waiting for late provider work.

Canceling before a write or while awaiting a fully flushed request's reply leaves
transport framing usable. A canceled observation cannot install a late scope or
replace a fresh accepted scope. Interruption during writing or flushing instead
invalidates that process owner, because a partial JSON line cannot safely be
followed by another command. Its write gate is released and abandoned task faults
remain observed. Canceling execution is an uncertain receipt, not retraction or
proof that the rules action failed: the host never replays it or fabricates a
pass, concession or outcome. Existing recovery owns the next step.

Successful polling can also stall: after an accepted command, the same decision
can be returned indefinitely while policy time no longer accumulates. The host
now gives that accepted input 45 seconds to publish fresh authoritative scope.
Only the seat session's full chronology admission retires that wait; identical
polls, stale revisions and regressed offer versions cannot reset it. The check
runs before presentation pacing. Valid input retirement, another player's turn,
table completion and a missing seat retire the wait without borrowing someone
else's decision time. Expiry reports `accepted-no-progress` once, preserves the
known Accepted receipt and stops through the existing fault path. This does not
detect every higher-revision semantic loop or a globally frozen JVM.

The player also reported slow Auto decisions. An authored payment journey
reproduced an independent pacing defect: each separately observed mana tap cost
could restart a 2.4-second announcement. The announcement comparison now excludes
only a typed tap cost matched to a completed Mana occurrence's source and actor,
with no other known consequence or queued occurrence. All events remain in
cohort and ancestry guards. Missing evidence, mana side effects, actual casts,
responses and resolutions retain their ordinary beats. Human Auto has separate
presentation gates; their contribution to the reported session is unmeasured.

The current candidate passed 2,621 client checks, including the reproduced
held-operation, accepted-scope and two-source payment regressions, and five actual child-process transport cases in the
existing configured-simulation group. A separate current-source harness sample
with the released 0.2.364 JAR finished 37 turns in 56.6 seconds. That sample used
no shipping pacing and was not an exact shipping-native-byte test; it does not
identify the friend's issue or qualify a deck. Strategy, game controls and
M1/M2 completion are unchanged. Exact-candidate mixed human/AI review remains
pending.

## Delayed self-defeat commitments: source candidate

A player reported a bot casting a card that made it lose at the end of the
turn, then taking no useful action before losing. The card and original match
are unidentified; local logs did not establish that particular sequence. The
audit found a consistent framework gap: future loss recipes could be absent
from the operation graph, and incomplete casts receive a small exploration
score. An unknown immediate benefit must not erase a disclosed self-defeat.

The existing graph now carries typed `LoseGame`/`WinGame` effects and `Scheduled`
edges for bounded delayed continuations of the exact offered route. A scheduled
recipe is future rules structure, not a committed outcome or a current effect.
Its conditions, future recipients and payments remain unresolved. Projection
neither installs triggers nor mutates the match. The ordinary finite graph
budget and visibility boundary apply to these recipes too.

Before scoring a voluntary action, the policy checks reachable known loss
recipes, including conditional loss and loss beside unknown sibling effects.
It declines when the actor is affected or cannot be excluded. An exhausted or
unsupported graph cannot become a safe exploratory cast. Ordinary incomplete
casts without a disclosed terminal risk remain supported. Current actor-owned
mode choices can retain a safe route when enough safe alternatives satisfy the
published minimum; future choices are not treated as an already selected plan.
Individual modes and mana activations during payment use the same veto.
Mandatory acknowledgments and required legal replies remain available.

Confirmation graphs currently describe parent context, not the consequences of
Yes and No. A free unless-payment can open a confirmation before entering the
cost stack: accepting prevents the parent's loss, while declining causes it.
The terminal veto therefore does not apply to those ambiguous confirmations.
An explicit affirmative/decline consequence boundary remains separate work;
neither display wording nor parent effect type certifies a branch.

There is no protection, future-payment or guaranteed winning-line witness yet.
Even an immediate win headline does not waive a future loss. This conservative
baseline can miss intentional Pact or extra-turn strategies; it does not claim
optimal play. Safe alternative costs are assessed from their own recipe, rather
than being rejected because another route on the physical card has a loss
clause. Scheduled effects are excluded from immediate effect valuation.

The regressions belong to the existing warmed Java projection and graphics-free
native policy lanes. They distinguish actual Forge card recipes from authored
policy fixtures. An additional golden reuses the warmed real-engine gate with a
declared eight-card test-only library: both nominally funded delayed-loss spells must
remain offered while the ordinary policy instead casts and resolves the same
Sol Ring occurrence, then passes with both exact risky spells still offered and
nominally funded on an empty stack in that same main phase. It verifies the current decoded input and accepted real
consequence, not a natural game or Commander-deck qualification. None of these
checks substitutes for observing a complete human/AI game.
Mana-bearing cast offers intentionally retain unknown affordability. The golden
preserves that provider fact and separately requires the existing planner's
nominal funding witness for each current route; it does not relabel a base-cost
plan as an authoritative adjusted payment. Accepted-action, stack, resolution
and public-state comparisons establish the safe actual consequence separately.
Human strategic review remains pending. Deck qualification and M1/M2 completion
are unchanged.

## Development timing and causal mechanic evidence: source candidate

A captured Rhys decision cast March of the Multitudes during its own upkeep,
with an empty stack, no floating mana and a Plains in hand before an unused land
play. The legal, affordable X=1 was not evidence of a payment bug or a globally
maximal investment; Convoke was not assessed. That concrete episode motivates a
bounded timing experiment, not a general claim that upkeep casts are mistakes.

The existing turn planner may defer an unconditional, actor-only developmental
spell from hand, or an ordinary owned battlefield activation, until its own main
phase when a known land opportunity remains.
It does not authorize that future land play. Actual current offers still control
every answer. Responses, floating mana, expiring access and timing-sensitive or
insufficiently described effects keep their existing policy. A deferred
development route requires the provider's explicit `phaseRestricted: false`;
activations allow only mana/source-tap costs. Missing legacy timing facts remain
unknown, so replaying the original file keeps its original assessment; fresh
provider evidence is a separate gate. The property describes declared
restrictions, not all future availability.
There is no card-name strategy exception or new rules evaluator.

Wizards' [The Instances for Instants](https://magic.wizards.com/en/news/feature/instances-instants-2017-06-08)
describes preserving information and options while explicitly explaining combat
and countermagic exceptions. The developmental defer is our adaptation of that
principle and the captured game; the article does not describe Arena's AI.
Captured-policy replays, controlled engine counterfactuals and actual policy
games establish different evidence. Human mixed-table review remains pending.

The campaign and focused Loch Mare journey share one bounded causal evidence
consumer. Accepted source commands anchor attempts; committed cost, draw,
execution-parent, replacement and counter facts prove consequences. An automatic
counter payment needs no additional SelectCard command. A paid cost survives
parent cancellation as cost evidence only. A Toothy/Pir witness requires the
actual draw-producing activation, distinct trigger, applied replacement and
resolved counter mutation on that Toothy occurrence. Shared budget roots, names
or adjacent board changes cannot supply a missing parent relationship.
Detected retention gaps make unproven coverage inconclusive; ambiguous bindings
never receive credit.
Activity has no exported lower-retention watermark, so the reader proves
witnessed positive ancestry rather than exhaustive event history. Natural
turn-based draws without an exported cause remain outside this causal proof.
Other unsupported deck mechanics, power assessment and human review remain open.

## M2 configured team qualification: 2 November 2026 source candidate

The existing whole-seat campaign now accepts explicit two-versus-two team setup
and verifies actual player/deck/team bindings before any policy answer. It keeps
the existing policy, authoritative rules, private replay captures and public
parity checks. The first two team configurations rotate the four existing Rhys,
Pir/Toothy, Balmor and Traxos lists. They are qualification cases, not new shipped
encounters or boss definitions. Arbitrary legal saved decks remain supported.

The campaign pins the workshop's existing semantic version for each saved list,
separately from its assignment token and source list hash. Its version-2 manifest
records configuration and runtime provenance. Mechanic evidence belongs to the
exact deck and actor that executed it; another player's generic token or counter
change cannot qualify that list. Required effects that were not observed stay
explicit. Missing verifier support is reported as `not-instrumented`, distinct
from a supported branch that was not observed. Universal integrity checks are
separate from those defining mechanic requirements. Power remains unassessed, and neither a short prefix nor a timeout is a
natural outcome. Fixture tactics, sampled natural games and mixed human/AI review
are separate evidence; human review remains pending.

The cooperative CI prefix retains the earlier one-game, 16-turn, 35-second budget.
Standalone `cooperative-smoke` and `cooperative-release` profiles use the existing
per-game ceilings. Their results do not by themselves qualify eight decks, meet
the six-encounter/two-boss target, prove all interactions or establish enjoyable
opponents. The detailed [testing guide](Mana-Table-Testing.md) records commands
and how to interpret missing evidence.

## M1 team relationships: 1 November 2026 source candidate

The first slice of the approved [encounter roadmap](Mana-Table-Encounters-Roadmap.md)
uses actual engine team IDs through the common `PlayerRelations` contract.
`casual-commander.v4` values public ally benefits, avoids discretionary ally harm,
assesses enemy threats, and considers offered blocks protecting allies. Its
final-opponent incentive counts known enemies, not every other seat. The
duel-only swarm shortcut stops when live allies or unknown relationships make
that forecast inappropriate.

Mana, costs, private hands and session memories remain owned by the acting seat.
Helping a teammate does not authorize spending its resources or reading its
hidden zones. Missing/invalid relationships receive no invented ally/enemy value;
only an isolated policy compatibility path retains free-for-all preferences when
every team field is absent. That fallback does not certify team-format support.

Real-engine/public projection and tactical checks establish bounded correctness.
They do not establish enjoyable cooperative play, shared turns, a completed M1,
or human acceptance. The cooperative lobby, durable checkpoints and end-to-end
party journey are implemented in the cooperative preview; full human M1 review
remains pending. The older investigation entries below
retain the source/release status that applied to their individual candidates.

Investigated 26 October 2026 against source `c801eaf9b70b53f07f7234148def4f1811fa5db7`.
The source implementation now includes a complete seat driver and an initial
casual policy. This is not in the published installer yet. The reported live
games have not been replayed, so their individual decisions are not diagnosed.
Human review of a replacement policy is pending.

## Damage target uncertainty: 28 October 2026

A player reported five damage being aimed at a creature with more than forty
toughness while an opposing partner commander had one toughness. The running
0.2.197 build retained no successful decision trace, so the exact spell and its
legal alternatives cannot be reconstructed. A controlled regression does expose
a matching policy failure: when an unrelated follow-up makes the operation graph
incomplete, the old harmful-target fallback assigns the large body full removal
value instead of comparing what five damage can accomplish.

The source fix keeps complete graph estimates first. An active known damage
operation can supply a partial nominal comparison even when another operation
is unmodeled. That comparison requires a known per-recipient amount and a current
target-domain member; a legacy scalar alone cannot establish either. Unknown
amounts receive no invented removal value. The same existing public-stat damage
model recognizes marked damage and effective indestructible, without claiming to
simulate prevention, regeneration, shields, alternate damage sources or future
responses. Optional zero-utility damage choices decline; required choices still
answer with an engine-authorized target. No commander-name bonus or new control
is involved.

This change is source-only until a containing build is published. Automated
regressions and independent inspection do not establish human acceptance of AI
decision quality. Exact-candidate release evaluation and human gameplay review
remain separate gates.

## Decision-quality audit: 28 October 2026

The follow-up audit reproduces five more source-policy gaps in small current
decision fixtures. Each command still passes the existing engine-offer and
visibility boundary; the failure is strategic use of the supplied facts:

| Reproduced gap | Shared policy correction |
| --- | --- |
| An optional confirmation accepts a fully known draw/life-loss sequence that would be self-lethal | Consult the existing complete consequence estimate before accepting; preserve required acknowledgments and disabled-decline constraints |
| An incomplete draw headline outranks a modeled favorable scry mode | Rank completed positive estimates before unmodeled fallbacks; do not manufacture effect utility from a headline |
| A nonpermanent alternate cast borrows its physical creature source's body value, while a real permanent can count that body twice | Attribute body value to the offered permanent outcome once, preserving low-confidence exploration separately |
| Staged blocks remove all of a trampler's damage from the remaining threat | Retain nominal player damage from the existing one-blocker exchange; multiple-blocker trample remains unknown |
| Attacking a planeswalker counts as eliminating its controller and bypasses retaining a needed blocker | Restrict player-lethal and final-opponent win incentives to actual player defenders |

These are source-only policy changes until a containing build is published.
Ninety-one bounded regression checks cover the failures, controls, order/seed
variations and current command authority. They do not establish human acceptance
or full-game outcomes. The earlier short campaign cutoffs remain inconclusive.

The integrated candidate's first packaged-engine run exposed an additional
failure: a Fireball announced X=1, selected six targets, cancelled its unaffordable
bill, then repeated the same route 123 times before the unchanged canonical-game
deadline. All ten controlled goldens passed; public projections agreed, but that
did not establish useful whole-game progress. The original failure artifact and
first cutoff remain retained; this is a source correction, not a timeout waiver.

Retry equivalence now uses the provider's stable rules-occurrence route and turn,
rather than also requiring the renewed UI source disclosure. Distinct physical
copies and genuinely different routes retain distinct stable identities. The
original source identity remains in evidence and planning; missing stable route
identity retains only the prior exact-source fallback. Evicting diagnostic
records cannot reopen a guarded route.

The source follow-up separates that failed-attempt guard from the lifecycle of
a successful repeatable ability. The first slice covers nonmana abilities whose
only known cost is one source tap, with a committed damage, draw or life-gain
effect. It binds the submitted stable route to the provider's explicit execution
route identity, rather than inferring an invocation from its source or polling
time. Accepted submission, exact committed cost/effect facts, resolved completion,
later untap and a currently payable offer are all required. Untap can arrive
before the execution's terminal observation. Normal policy evaluation still
decides whether using the refreshed route is worthwhile.

Each complete lifecycle permits one new consideration and is consumed when the
next command is taken. The same logical route occupies one bounded history entry
through repeated cycles; diagnostic eviction cannot reset its guard. Other costs,
missing/ambiguous correlation, cancelled or ineffective executions, unknown
acknowledgement, incomplete retained evidence and restoration stay conservative.
Format1 private decision replays can omit the optional witness and keep the old
guard; historical evidence supplies no live action authority. These focused
guarantees do not establish optimal combo planning or a full-game winning line.

Optional staged damage additions require a complete nominal recipient estimate.
Partial local damage and unknown/divided amounts can still compare an initial
recipient, and required next recipients remain legal, but those estimates cannot
justify growing an already engine-completable bundle. Fixed, fully modeled
damage can still add productive optional recipients. This is conservative
behavior under missing facts, not a claim to price target-dependent costs:
incremental target funding and composed target-set consequences still need
explicit provider data and a bounded bundle assessment.

The first exact-package evaluation of the corrected cast candidate then stopped
on an invalid block declaration at turn 46: every blocker was already assigned,
including a singleton against menace. The policy considered only unassigned
blockers, so it could neither repair nor complete. All ten goldens passed and
all four stale-command probes were rejected correctly; the remaining rotations
never ran. That first mechanical failure remains retained separately from the
earlier cast loop, and neither run supplies release readiness.

Block repair follows the existing attack-repair boundary. The rules provider may
certify a complete subset of the current defender's assignments by validating a
detached combat projection, preserving every other defender's blocks. Its search
is bounded; null means no witness supplied, while an empty witness certifies
removing all of this defender's blocks. It is a legality witness, not a tactical
solver or permission to execute a stored identity. The policy removes only an
extra currently offered pair, using fresh action keys, and completes a valid
declaration after accepted repair in the same stable combat episode. Refreshed
prompt UUIDs cannot make it rebuild the invalid plan. Required blocks remain
governed by the engine validator; no error prose or keyword-name classifier
stands in for those constraints. A removal-only search does not claim to find
every legal reassignment or the strongest defense.

Three next abstractions need separate work. An optional confirmation needs an
explicit affirmative/decline consequence: current provider graphs intentionally
mark some optional operations conditional, so this audit does not reinterpret
those as known branches. Multiple chosen modes need a composed bundle valuation,
including shared recipient bindings and cumulative draws, rather than adding
independent mode scores. Optional action commitment also needs quantified cost
utility: source-bound counter removal currently has no signed resource value.
Unknown quantities, donors and counter purposes must remain explicit instead of
being treated as free. None of these gaps is declared solved by this patch.

## Choosing decks for AI seats

Solo opponent selection and the host's existing **Add AI / Change deck** gesture
offer valid saved or imported decks alongside the built-in precons. The host's
saved library supplies hosted choices; a guest's local deck ID is never resolved
against that host by accident. Both paths use `AiDeckCatalog`, the same detached
deck preparation and format/legality validation, including dual commanders.
Invalid, wrong-format, removed and unsuccessfully saved lists are excluded.

A saved choice identifies the exact committed file version. If that file changes
before selection, the provider rejects the old choice and the player selects the
current version. Assigning it copies that validated deck into the AI seat;
refreshing the lobby or subsequently editing the original does not change the
selected snapshot. Selecting a different AI deck affects only that seat and
preserves the humans' Ready consent. These selections live with the current
table, including returning to its lobby; they are not persisted as application
preferences across closing and reopening the app. Only the host receives its
saved-deck catalog and opaque library references. Guests see the assigned seat's
public deck name and readiness, without unselected saved names, commander labels,
library IDs, private hands or deck contents.

The player's intent is to assign an existing saved list to one AI seat: open that
seat's existing deck picker, choose the saved list, then see its name retained at
the seat. The human's deck and the other seats stay selected. This extends the
existing game menu rather than introducing controls or changing its visual
design. The [experience review](Mana-Table-Experience-Review.md) retains the
game-reference and deck-catalog ownership guidance; a descriptor alone is not
evidence of commander artwork. `AiDeckSelectionTest` covers real committed documents and
host authority; `PregameFlowChecks.AiDecks` covers the production click path and
Quick Play. Automated checks do not constitute human UX approval.

## What explains the targeting pattern

There is a concrete mechanism for multiple independent AIs to concentrate on
one player without a shared vendetta or a human-targeting rule:

- [Player](../../forge-game/src/main/java/forge/game/player/Player.java)
  defines `getWeakestOpponent()` and `getStrongestOpponent()` using life totals.
  These names do not mean weakest board or greatest likelihood of winning.
  Opponents are returned in turn order relative to the acting player;
  [PlayerCollection](../../forge-game/src/main/java/forge/game/player/PlayerCollection.java)
  uses `Collections.min/max`, which retain the first tied element.
- [DamageDealAi](../../forge-ai/src/main/java/forge/ai/ability/DamageDealAi.java)
  begins `damageChoosingTargets` with the lowest-life targetable opponent.
  Subsequent branches may instead choose a creature, planeswalker, or another
  mandatory fallback. It is not correct to say every damage effect hits that
  player. [DamageAiBase](../../forge-ai/src/main/java/forge/ai/ability/DamageAiBase.java)
  also reasons about a weakest opponent when deciding whether to burn a player.
- [AiAttackController](../../forge-ai/src/main/java/forge/ai/AiAttackController.java)
  scores every opponent, then adds `(min(20, startingLife) - life)^2` when that
  opponent is alive and below the threshold. At 12 life in this fixture the
  bonus is 64, even when there is no lethal attack or threatening permanent.
  Combat also values monarch/initiative and considers life-loss restrictions.
  It randomly chooses among opponents within `10 + turn` of the best score.
- [ComputerUtil.evaluateBoardPosition](../../forge-ai/src/main/java/forge/ai/ComputerUtil.java)
  includes hand count, lands, evaluated creatures, planeswalkers, other
  permanents and predicted damage to the AI. Combat is therefore more nuanced
  than simply attacking the lowest life total. It still mixes threat and
  elimination opportunity into one score.
- The combat controller retains its chosen defender during attack planning.
  Planeswalkers, battles, requirements and an unavailable attack can change it.
  Several other effect handlers call the defender helper independently.
  [DiscardAi](../../forge-ai/src/main/java/forge/ai/ability/DiscardAi.java), for
  example, shuffles opponents for one path and prefers low life for another.
  There is no single opponent-ranking function governing all these choices.

The likely feedback loop is: an initial hit or life payment makes a player a
preferred target for some effects; more damage lowers their life further; combat
eventually gives them a large elimination bonus; several bots independently
converge. This is an inference from the code and probe, not a replay of the report.
The inspected selectors do not distinguish a human from another AI. That does
not establish that every Forge heuristic is free of role-sensitive behavior.

## Reproduction, scope and provenance

[MultiplayerAiProbe.java](../../scripts/mana-table/MultiplayerAiProbe.java)
calls the real combat-preference and mandatory damage-targeting routines in an
isolated engine process. It creates four AI seats, empty boards/hands/libraries,
40 starting life, main phase and turn 8. Every case resets seed 261026. Each
actor samples the unchanged combat preference 256 times and a one-damage,
opponent-only mandatory targeting choice 16 times. No attacks or damage resolve.
All seats are AI; changing the low-life seat separates life preference from a
special human or fixed absolute seat identity.

| Life totals | Observation for the other three seats |
| --- | --- |
| 40 / 40 / 40 / 40 | Combat samples vary across opponents. Mandatory pings consistently select the first opponent in each actor's turn order. |
| 30 / 40 / 40 / 40 | Combat remains varied. All 48 ping samples select seat 0. |
| 12 / 40 / 40 / 40 | All 768 combat-preference samples and all 48 ping samples select seat 0. |
| 40 / 12 / 40 / 40 | The concentration follows seat 1: all 768 combat samples and 48 pings from its opponents select it. |

These are repeated selections from static fixtures, not independent games,
population estimates, measured unfairness rates or evidence of actual attacks
on an empty battlefield. The forced ping does not exercise payment or optional
casting. This probe characterizes current behavior; it deliberately does not
assert that these outcomes are desirable or lock them into regression tests.

The initial run used the locally installed **0.2.122** engine, source
`e1694825da82975798f16b55d4f6fc6c7a580f34`, with a separate disposable profile.
The inspected combat, damage, collection, profile and controller code is
unchanged between that source and the audited master. The `Player.java` changes
in that interval concern land-play access, not opponent enumeration/comparison.
This is not a claim that the latest release was exercised end to end. The output
records the actual engine JAR path/hash, Java version, seed and fixture limits.

Run against an explicit built or installed engine bundle with JDK 17+, from the
repository root. Supply the resource directory containing `cardsfolder` and `ai`,
usually `engine/forge-res`; do not pass the parent `engine` directory. Use a new
profile under `.tools`, never a player's active profile:

```powershell
$engineJar = 'C:/path/to/bundle/engine/forge-engine.jar'
$engineResources = 'C:/path/to/bundle/engine/forge-res'
$probeClasses = "$PWD/.tools/ai-targeting/classes"
$probeProfile = "$PWD/.tools/ai-targeting/profile"
javac -cp $engineJar -d $probeClasses scripts/mana-table/MultiplayerAiProbe.java
if ($LASTEXITCODE -ne 0) { throw 'AI probe compilation failed' }
java -cp "$probeClasses;$engineJar" forge.api.MultiplayerAiProbe $engineResources $probeProfile
if ($LASTEXITCODE -ne 0) { throw 'AI probe failed' }
```

The generated `targeting-probe.json`, engine caches and logs stay outside source
control. Run the probe as its own process: Forge's RNG and AI cache are global.
This diagnostic is optional and adds no CI shard or player-facing control.

## What the previous controller supplied and restricted

[Upstream's AI guide](https://github.com/Card-Forge/forge/blob/master/docs/AI.md)
describes heuristic play, with stronger aggro/midrange behavior and weaker combo
play. The local [AI guide](../AI.md) provides headless self-play commands.

`PlayerControllerAi` delegates decisions to `AiController`, combat controllers
and `SpellApiToAi`. The latter dispatches semantic effect APIs such as damage,
draw, counters, animation and zone changes to shared handlers. `AILogic` script
hints and `SpecialCardAi` add exceptions. Missing API handlers can fall back to
`CannotPlayAi`; legal rules support is not equivalent to competent AI support.
`AiDeckStatistics` derives mana/cost information from cards rather than choosing
a separate executable strategy for each preset.

The legacy [MatchTable.ai](../../forge-api/src/main/java/forge/api/MatchTable.java)
passes a normal deck to `LobbyPlayerAi` with the `Default` profile and an empty
simulation-option set. It also disables the rules' AI-card warning. Our
[MatchSession](../../forge-api/src/main/java/forge/api/MatchSession.java) and
[SyncLobby](../../forge-api/src/main/java/forge/api/SyncLobby.java) restricted deck
selection to opponent/preset IDs. That preset list was our product restriction;
Forge's controller already accepts a deck. Removing that restriction alone
would not make difficult combo/control decks play well.

Forge has `SpellAbilityPicker`, `GameCopier` and `GameStateEvaluator` for search.
We do not select hybrid/full simulation in `MatchTable.ai`. Turning it on is not
a multiplayer/social fix: the evaluator uses its own utility, the copier has
`PRUNE_HIDDEN_INFO = false`, and copying cards can be expensive. The existing
controller holds live engine objects, so information isolation needs an actual
boundary. This observation does not prove that the shipping heuristic AI uses
every private card it can reach. Similarly, `Default.ai` enables mana smoothing,
but `GameRules` defaults its required cheat-shuffle gate to false and our table
does not enable it; the profile line alone does not establish cheating.

`AiCardMemory` tracks tactical cards, reserved mana and revealed cards. It is
not a table-wide model of pressure, player relationships or recent harassment.
Adding a permanent vendetta would make the reported experience worse.

## Useful reference boundaries

The [Hearthstone AI Competition's tutorial](https://hearthstoneai.github.io/tutorial.html)
separates the agent from a partially observed game, offers available moves,
executes a move and returns a refreshed observation. Its simulator supports
forward evaluation of offered choices. This is a useful contract pattern, not
Blizzard's production AI implementation. It does not solve Magic's priority,
costs, targeting chains or multiplayer social behavior.

[OpenSpiel](https://openspiel.readthedocs.io/en/latest/intro.html) separates
game dynamics, player information and algorithms, including multiplayer and
imperfect-information settings. Its explicit
[legal actions](https://openspiel.readthedocs.io/en/latest/api_reference/state_legal_actions.html)
and [player information state](https://openspiel.readthedocs.io/en/latest/api_reference/state_information_state_string.html)
are the relevant ideas. Adapting those concepts does not require replacing Forge
with OpenSpiel or imply its algorithms immediately handle arbitrary Magic decks.

[Wizards' Commander introduction](https://magic.wizards.com/en/news/feature/introduction-commander-2016-10-28)
explicitly describes social interaction and consideration of everyone's game.
That establishes the product goal; the policy below is our proposed adaptation,
not an existing Arena multiplayer bot algorithm.

## Functional seat and all-AI simulation

Native composition owns `AiTableHost`; `Mana.AI` depends on the neutral
`Mana.Contracts` and shared `Mana.Planning` libraries. The host enables the rules provider's optional
`automated-seats` capability before creating a table. Each bot uses the normal
input/cost/target/stack machinery through an explicitly automated controller,
with human auto-yield preferences and Forge strategic auto-payment disabled.
`isAI` is deliberately not used for that role: upstream code uses it to select
and cast to its own strategic controller. There is no runtime fallback to it.
Legacy callers which never negotiate this capability retain their old behavior.

`IAutomatedSeatProvider` is a host-only port. The renderer and remote seat receive
neither bot hands nor bot commands. Each bot has its own snapshot, command scope,
seed, history and policy evaluation. Public stack events establish observed
outcomes; accepting a command does not establish resolution. Unknown receipts
stop execution rather than replaying. A rejected unchanged decision or an
unsupported policy capability produces an explicit table diagnostic instead of
silently stalling, passing, or conceding.
An engine failure's original exception remains in private host diagnostics;
public seat and spectator errors cannot expose a bot's private card or choice.

`DecisionActionDomain` enumerates all timing-legal routes in engine-owned source
zones, separately from highlight/auto-pass scanning. It caches each domain for
the current input and rules-event version. Opaque route IDs remain scoped; a
stable route identity is used only for planning memory. Action semantics include
effect categories, target viability, resource production and typed cost parts.
Base costs are estimates: modifiers and commander tax are applied by the engine
when paying. `Unknown` affordability is retained explicitly, not treated as an
absent action. The current payment exposes exact unpaid shards, usable producer
colors and legal floating-pool colors, including colorless. Spending existing
pool mana is a scoped `SpendPoolMana` command. These paths do not invoke Forge's
strategic mana planner. A face-down route is available only when the actual
viewer's engine permission allows knowing it; its public face stays hidden.

Current sources outside player-zone presentation, such as a spell with a legal
stack activation or an owned companion, use explicit scoped `ActionSources`.
A historical stack face alone never grants an action. Library searches expose
their authorized, canonically indexed choices in the decision, not a parallel
ordered library or an accidental top-card disclosure in zone state.

Combat completion is also a rules fact. An invalid joint attack declaration
includes a legal requirement witness from the engine's constraint solver; the
policy can repair its assignments without parsing a warning or repeatedly
accepting a rejected completion. A causal episode ID keeps the decision budget
across replacement input handles, with distinct identities for extra combats.

`CasualCommanderPolicy` handles all fifteen decision families. It uses public
board resources, current characteristics, typed effects and recent observed
pressure. Low life alone is not a threat bonus. It makes legal choices from the
provider's domains, not names or rules-text matching. This is a bounded baseline,
not a combo solver or a promise of competent play with every card. Unknown
required effects can receive a legal generic choice; an unrestricted text task
without a legal domain is explicitly unsupported. Activated routes are currently
attempted conservatively once per turn. The independent per-turn attempt set
cannot be evicted by the diagnostic ring; a hard bound stops further planning
instead of permitting an infinite cast/cancel loop.

In the current source, `AiObservedEvent` retains copied event IDs, execution steps
and typed committed results, without faces, names, rules prose or action handles.
Events deduplicate by ID within the configured history capacity (128 by default,
maximum 4096); evicted facts are not a complete account of earlier play. Damage
uses the disclosed producing ability's controller; only actual combat can fall
back to the physical source's captured controller. Those controllers can differ
when a permanent changes control after its ability goes on the stack. The
affected activity seat is never a substitute actor, and a source leaving play
does not erase or reattribute earlier damage. Unknown noncombat causes and older
missing attribution remain unknown.

Actual battlefield departures to graveyard, exile, hand or library contribute
bounded resource-loss pressure only with a disclosed producing controller and a
reported resolution step. Costs, unknown steps, arrivals and source-less
state-based deaths do not become aggression. Distinct departures remain distinct
facts; the policy does not price a removed card by looking up a later incarnation.
Recent pressure/focus decays over two table rounds and remains capped. This is a
limited social heuristic, separate from current board/resource assessment and
not proof that the action was strategically hostile or that play feels human.
Accepted commands and proposed targets never manufacture committed outcomes.

`IAutomatedSimulation` starts an explicit four-bot Commander table. Normal live
tables still require a human. The simulation ends through the rules engine's
normal outcome; losing a nonexistent human does not terminate it. Its public
spectator is an independent audience with ID -1, not one bot's private snapshot.
It has no decision, action keys, private activity, hand faces or library order.
Observations copy cached state published at input boundaries and cannot advance
the game. Private seat diagnostics are retained separately from public traces.
Card rules wording includes current granted abilities, but excludes Forge's
unscoped remembered-object debug text, which can contain a hidden library card.

The main real-game check uses four different decks: green starter, red starter,
a saved Rhys token deck and a saved Toothy/Pir partner deck. Identical decks can
serve a small isolation fixture; they are not the main strategy evaluation.
Saved opponents use `deck:<saved-id>` and pass the same detached-deck format and
Commander/partner validation as a human deck. Deck contents are pinned at start;
the policy does not receive shuffled library order or an opponent's saved list.

Run the existing native test driver with `--smoke-whole-seat-ai`, a current
engine bundle/JAR and a fresh `--profile`. It writes `whole-seat-ai-public.jsonl`
for public observations. `whole-seat-ai.json` and
`whole-seat-ai-private-final-observations.json` are host-private diagnostics:
they contain seat decisions, command evidence and failures. The same check runs after the
normal `--smoke-headless-engine` journey in its existing JVM. Automated progress,
privacy and legality checks remain separate from human judgments of engaging play.
Use `--ai-complete` with the standalone mode to continue to a natural winner,
with a two-minute/160-turn diagnostic limit. The shorter CI continuation covers
five table rounds, paid token creation, partner searches, counters and combat.
The policy seed is recorded; Forge's shuffle and rules randomness are not
controlled by that seed. An archived state sequence is not a claim of identical
engine re-execution from a seed.

## Replaying state and presentation

The public JSONL timeline retains complete snapshots at published board revisions,
with a format version, host step and monotonic elapsed capture time;
seat-private decisions and receipts have a separate diagnostic audience. Compare
public facts only at the same game and board revision: input revisions can differ
between seats, and two sequential reads can straddle an actual game transition.
Agreement detects synchronization regressions; independent canonical rules
assertions are still needed to establish that a particular result is correct.
The public spectator currently omits activity entries and structured pending
effects. These are sampled checkpoints, not a complete causal event stream;
transient stack entries can occur between reads. Exact animation replay needs
an ordered, audience-filtered event capture alongside the checkpoints.

For UI regression work, the next step is feeding that timeline into the existing
native renderer, preserving occurrence identities, camera state and elapsed animation
time. Pair a rendered frame with its authoritative checkpoint, window size and
input gesture. Capture both transitions and settled frames: a final battlefield
alone cannot show whether a played card traveled through the stack, a counter
change was visible, or a camera move preserved spatial context. The existing
`--fixture` path can inspect a single saved snapshot without granting it action
authority. Interactive replay must use the correct actor's filtered observation,
not invent private choices from the public spectator.

Mechanical checks can compare visible current stats/counters to their source
occurrences, detect stale or missing objects and verify that a hit region answers
the displayed decision. Retain representative screenshots at 1000×740 and a
larger window, then review the source → pending effect → target → settled result
as an actual sequence. These checks and image diffs do not establish readable
grouping, clear attention or a pleasant game. Record human visual feedback and
the exact candidate separately from conformance results.
The player's MTG Arena references motivate the journeys: an announced card
remains readable on hover, attachments sit beneath their host, and changing
counters remain attached to the creature whose current stats changed. Replay
those gestures on the four-seat and crowded battlefields as well; Arena's
two-player framing does not settle our multiplayer spatial design.

## AI quality work before merge or release

The released framework separates automated correctness from decision quality and
human gameplay review. The player's 26 October direction prioritizes developing
and testing this framework before UI clarity work. Passing build checks or
reaching a natural winner does not establish enjoyable opponents.

The [release gate matrix](Mana-Table-Testing.md#ai-release-evaluation) separates
provider conformance, policy continuations, whole-game completion, state and
authority integrity, and human gameplay review. The manual release evaluator
runs ten controlled journeys followed by four cyclic seat rotations of the
varied decks in one initialized JVM. Every rotation must reach an engine outcome
before cleanup, within the 160-turn/180-second ceilings. A cutoff remains
inconclusive; the 45-second smoke profile is not a whole-game release test.
The aggregate records actual engine, policy and driver hashes and keeps
`automatedReady` separate from `releaseApproved`. It always leaves human review
pending, with the exact candidate and private evidence identified.
Unexplained payment abandonment and an observed zero-X/nonpositive graveyard
body hold policy review separately from state and authority conformance. These
are bounded review criteria with retained requests, not universal rules that
zero-valued actions are illegal or strategically wrong.

The source now separates a finite operation graph from a strategic estimate.
Graph nodes retain their actor, source, recipient bindings, target domains,
quantities, costs and sequence/mode/conditional links. A later effect can refer
to the same targets or their controllers instead of independently choosing a
beneficial recipient. Unknown quantities, token characteristics, conditions and
resource coupling stay explicit. The adapter exports rules facts; the policy
prices their consequences. Semantic candidate IDs do not become action handles.
The current finite assessor estimates supported public effects and selected
branches, and reports incomplete, unsupported or exhausted work separately.
It is not a forward rules simulator or a forecast of opponents' responses.
Optional optimization uses local work slices. A completed plan can retain a
partial estimate when further search reaches its limit, without claiming an
optimum or exhausting the whole seat episode. Required target selection reserves
enough work to finish its known minimum, then uses current authorized candidates
when optimization cannot continue.
Combat comparisons use the same bounded approach: completed attack/defender
estimates and block pairs survive a local search limit, while incomplete
defender scans are discarded. A legal staged declaration can finish without
spending the entire causal allowance on further tactical comparisons.

Mana production preserves alternatives and simultaneous bundles. The bounded
assignment planner chooses at most one route per physical source, keeps exact
colored/colorless and hybrid requirements, and excludes a source reserved for
the initiating action's tap cost. It returns a nominal witness, shortfall,
unknown or budget result. Base action costs can be reduced or replaced, so a
base-cost shortfall cannot certify that a cast is unavailable. The remaining
bill in an actual payment input is stronger evidence. Source dependencies,
spending restrictions and replacements which are not modeled remain unknown.
The chosen finite output travels with the exact current offered mana action as
optional `ManaOutputChoice`; the adapter validates that whole bundle before
mutation and the rules controller executes its matching production-part choices.
That choice also requires a matching `QuickMana` capability on the current
source-action offer. A funding description estimates resources; it cannot grant
permission to choose an output. Owned policy offers and ordinary source queries
share the same cheap capability builder, independently of optional cost previews.
The client and AI use the same exact-output predicate. A consuming or otherwise
unsupported shortcut retains its ordinary activation, costs and subsequent
owned choices, without attaching an unauthorized output to the initial command.
Planning red from a dual land and then letting an express shortcut choose blue
would break this boundary. The flexible-output golden follows that exact case
through the real remaining bill and resolved commander. Human source actions
without this intent retain the actual typed color choice and its owning bill.
Optional mana contribution uses the current public entity input's counted
`ManaReductionProgress`. Exact empty progress plus enabled Done ends that
selection; positive or unknown progress does not become an invented zero. The
rules input offers only productive current contributors, retaining selected cards
for undo. The same input's private causal token survives refreshed decision
scopes and nested color callbacks, preserving its bounded work allowance.
If no unselected contributor can help a positive bill, the policy can finish
that optional selection and leave the remainder for normal payment. This does
not relabel the remaining bill as covered or enable a disabled completion.
Known output and a guaranteed consuming tap can still establish a nominal
capacity upper bound for a paid filter. Insufficient capacity rules out that
nominal assignment; sufficient capacity does not solve its dependencies.
The policy waits on nominally unfunded optional actions, including casts with
uncertain effective costs, rather than repeatedly opening and abandoning their
payments. This strategic choice does not remove or relabel the provider's
offered route. Authoritative payable knowledge overrides the estimate. Until
effective-cost facts improve, the policy can miss discounted or alternate casts.
Exploratory payment also checks a producer's own positive or unknown mana cost
before starting another bill, and retains a nominal first unit for that cost
instead of spending it on the outer bill. This prevents an unseeded paid source
from being cancelled and retried through fresh inputs. These witnesses remain
nominal: current-bill spending permissions do not certify a different nested
bill, and restricted cross-bill dependencies still need a stronger model.
An exact `Count$CardCounters.<built-in type or ALL>` quantity, directly or
through one SVar, can use current visible source counters for a tap-only mana
ability with no other effects. A disclosed empty bundle means known zero,
not unknown production. Counter-changing costs, arithmetic, concealed sources
and active mana/tap replacements or triggers keep this projection unknown.
It describes nominal current output rather than simulating resolution.

The exact `Combo ColorIdentity` production operator also expands the current
public commander identity, including partner unions, through that bounded
tap-only guard. Each alternative consumes the same physical source. A colorless
identity supplies no colored choice and does not invent colorless output;
restrictions, added effects and mana/tap interactions remain unknown.

Numeric announcements now preserve the actual callback's source, announced
symbol and nominal costs. `AnnounceX` is distinct from an unknown numeric
purpose; prompt wording and earlier same-source actions never classify it.
Read-only funding resources describe current entitled own-battlefield producers
and unrestricted floating mana, without executable action handles. This subset
can establish a nominal witness, not an exhaustive shortfall. Tapped or sick
sources cannot supply a tap, even when full-control preferences permit starting
an unpaid action. Source restrictions, coupled costs and unknown outputs cannot
become free funding. Fixed colored costs, repeated X symbols and a source's own
reserved tap use the same physical-source assignment core as other payments.

The initial investment policy bounds variable spending at six mana, prefers
retaining one generic unit when a positive investment remains possible, and
keeps the best completed witness when its local work allowance ends. This is a
generic tempo heuristic after the policy has initiated an action, not a model
of the benefit of every X effect. Unknown numeric purposes preserve their
ordinary initial value or minimum. Broader numeric purposes, effective costs,
non-mana X costs and effect-sensitive investment still require richer planning.
Before initiating an optional mana-X route, the policy also requires a nominal
positive-X funding witness, including fixed costs and commander tax. This avoids
casting a zero-sized X permanent simply because X=0 is legal. It is a conservative
sequencing preference: discounts or unsupported dependencies can hide a useful
route, and effect-specific reasons to choose zero are not modeled. The provider
continues to offer legal zero-valued actions; policy preference grants no rules
authority.

Controlled tactical cases establish specific expectations independently of
self-play: preserve a necessary early land when discarding, account for an
animated land's creature body, avoid a losing first-strike/deathtouch exchange,
block to prevent player lethal, distinguish attacks at a planeswalker, avoid
known self-lethal bundled effects, and keep modal target requirements on the
selected branches. Small exhaustive mana assignments provide an independent
oracle. Enumeration and display-text transformations check that decisions
depend on typed knowledge rather than names, prose or input order.

The diverse campaign uses four shared singleton Commander deck manifests with
normal spell/land ratios: Rhys green-white tokens, Pir/Toothy green-blue
counters, Balmor blue-red spells, and Traxos colorless artifacts. It reuses one
initialized JVM, rotates seats, bounds turns/time, and separates mechanical
failures, witnessed mechanics, missing coverage and review findings. Only a
natural outcome or the requested turn boundary completes its continuation gate;
a time cutoff is inconclusive regardless of earlier accepted-command counts.
It does not establish whether the unfinished turn was slow or looping. An accepted
command is not an observed effect. A compulsory return of one's own land is a
review finding, not proof of bad targeting. Missing rare draws are coverage gaps.
Policy seeds are recorded; rules randomness remains uncontrolled, so rotated
runs are not identical-shuffle paired experiments.

`AiDecisionReplayCase` retains one seat's exact state, domain, semantics,
history, retained plan/version, evaluation seed and remaining allowance. `AiDecisionReplay` runs a
candidate policy through the production scoped session without an engine
connection. The native test driver accepts `--replay-ai-decision <case.json>`
and writes a private `ai-decision-replay.json` in its disposable profile. The
result is a proposal, never an accepted receipt or resolved outcome. Captures
and reports are host-private. Repeating decision evaluation is distinct from
replaying an entire rules game or reproducing wall-clock timing exactly.
Prior commands survive serialization as immutable kind/payload evidence; they
are not executable commands and do not grant new or historical action authority.

This extends the partial-observation, offered-move and refreshed-observation
pattern documented by the
[Hearthstone AI Competition](https://hearthstoneai.github.io/tutorial.html).
Its single-action simulator is a reference boundary, not Blizzard's production
controller or a solution for Magic's nested priority/cost choices. Its
[competition rules](https://hearthstoneai.github.io/rules.html) distinguish agent
computation from move execution and evaluate varied deck matchups. Our bounded
decision work, test runtime and player decision timers likewise need distinct
accounting; competition win rate does not establish casual Commander quality.

OpenSpiel's [developer guide](https://openspiel.readthedocs.io/en/latest/developer_guide.html)
recommends simulation tests and stored playthrough regressions. Its
[common test utilities](https://github.com/google-deepmind/open_spiel/blob/master/open_spiel/tests/basic_tests.h)
allow assertions at every simulated state, including terminal states, while
warning that exhaustive game-tree checks suit small games. We use that pattern
for continuous public/private consistency checks and exact decision regressions,
then inspect actual continuations. This is sampled evidence, not a claim to
enumerate all Magic interactions. Evaluation must also match the game:
OpenSpiel's
[exploitability implementation](https://github.com/google-deepmind/open_spiel/blob/master/open_spiel/python/algorithms/exploitability.py)
explicitly restricts that metric to two-player constant-sum sequential games.
It cannot be copied as a complete quality measure for casual four-player Commander.

Before promotion, inspect captured poor decisions, retain tactical regressions,
and distinguish remaining planning limitations from engine faults. Important
open work includes mana-ability dependency chains, uncertain effective costs,
joint attack/block plans and rules-provided block-repair witnesses,
retaliation/commander-damage planning, own-deck plans,
broader numeric purposes and effect-sensitive X investment, conditional effects and belief/forward
search. Human assessment of enjoyable
opponents remains necessary; win rate or equal targeting cannot substitute.
Current source extends causal grouping beyond combat with rules-owned execution
occurrences. A decision's exact occurrence supplies its budget root across
refreshed choices, costs and nested mana; unrelated prompts do not renew an
already observed root's work or seed. Per-seat elapsed allowance counts active
policy evaluation, excluding another seat's decision and ready/transport waits.
Unmigrated inputs retain the existing combat/input fallback. This first slice is
source-only until release and does not claim complete replacement or indirect
rules-path coverage.
Ordinary damage history currently identifies its recipient separately from its
source occurrence, but lacks an explicit event-time source controller. The
policy must not reconstruct that historical controller from current ownership;
its social pressure/focus estimates remain incomplete until that fact is supplied.

Track the following boundaries through retained regressions and explicit gaps;
a listed boundary is not itself an outstanding defect. They are not a demand
to finish the entire research roadmap before every release: candidate acceptance
uses the concrete [gate matrix](Mana-Table-Testing.md#ai-release-evaluation),
retained regressions, observed failures and recorded review. Each coverage claim
needs a concrete continuation rather than a larger action counter:

| Boundary | Required regression before claiming coverage |
| --- | --- |
| Invocation lifetime | Start an optional action, enter nested costs and required targets, cancel and refresh inputs: all retain the correct parent allowance. A separate successful action gets a new root; another seat's choice consumes no waiting-seat active time. |
| Resource investment | An empty variable producer never funds a cast. A funded X action chooses a useful investment and completes payment; optional costs do not spend resources that the chosen continuation still needs. |
| Partial production | Represent fixed-size `ColorIdentity` mana choices as finite alternatives. One untapped producer must not motivate several unfunded casts just because that rules operator is still projected as unknown. |
| Joint combat | Individually legal blocks which violate a joint requirement receive a rules-provided repair witness and finish without an assignment/undo loop. |
| Social memory | Damage and removal retain the source controller at event time. Changing control afterward cannot rewrite who exerted that pressure. Review justified repeated threats separately from marginal pile-on. |

Use exact private decision replay for the local choice and a short authoritative
continuation for its outcome. A public campaign can discover these cases, but a
rare draw or missing witness cannot certify their behavior. Human gameplay
review remains a separate gate after the mechanical and tactical regressions.

## Decision framework foundation

The player's clarified scope is **all AI behavior**, with a framework built
before replacement policies. The combat/damage findings are canonical regression
cases, not the boundary of the new controller. A targeting-only production patch
does not meet this scope. Published releases still predate this implementation.

The initial implementation is [Mana.AI](../../mana-native/Mana.AI/Mana.AI.csproj),
a graphics-free library depending only on `Mana.Contracts`. It reuses the existing
fifteen closed decision payloads instead of adding a second AI move protocol:
priority, opening hands, payment, attacks, blocks, targets, entities,
confirmations, ability/options choices, ordering, reveals, numbers, text and
allocations. A whole-seat policy must declare every family. That declaration is
not evidence of good strategy; unavailable situations remain explicit results.

`AiDecisionFrame` binds an authorized snapshot to a game, seat, input, observation
revision, board revision and source-offer version. Changed catalogs need a new
offer version even within one snapshot revision. Catalogs must name the exact
disclosed occurrence and action IDs. A policy cannot manufacture an offered route
or turn an unspecified card click into an action. Combat requires its actual
combat constraints. Current contract permissions still validate every answer.

Priority/payment source coverage is explicitly partial by default. A complete
domain is a provider claim requiring conformance evidence, not something the
policy or caller can infer from an empty array, highlighted cards or `CanAutoPass`.
Known offered actions can be used under partial coverage; passing cannot be
justified through it. Existing per-card `ISourceActions` reads alone do not certify
a complete domain for a seat. The automated provider supplies its separately
verified complete discovery.

`AiSeatSession` owns one game's one seat. Immutable requests contain the current
frame, copied history, an episode seed, remaining time and a cooperative work
allowance. Refreshing an input does not renew its budget or seed. Where the
provider supplies a causal episode, replacement input IDs retain that episode's
budget. Migrated inputs use their execution's budget root; legacy inputs retain
a stable opaque token for each actual controller Input,
including nested GUI choices, rather than renewing it for each published prompt
UUID. Combat declarations retain their turn/phase/actor/combat-ordinal grouping.
Providers without episode metadata still fall back to the decision ID. Cancelled, replaced, closed
or late computations cannot publish a command. The await is time-bounded even
if a policy fails to return; this is not a process sandbox or forced termination
of arbitrary computation. Implementations must cooperate with cancellation/work
limits; isolated model workers can enforce stronger resource limits later.

Target offers describe current joint admissibility. `InputSelectTargets` uses
one read-only predicate for both published additions and actual clicks, including
controller/type/value restrictions imposed by targets already chosen. Selected
cards remain independently available for undo. Policy consumes those facts,
adds productive unselected targets and completes a valid subset only when the
current Complete offer permits it. It does not parse a rejection message or
reimplement targeting rules. A same-input refresh preserves its work/seed even
after an unproductive gesture, preventing prompt churn from bypassing the budget.

Policies return proposals and never receive the engine connection. A ready
proposal has one host handoff; the host uses the existing scoped command path.
The host reports an accepted, rejected or uncertain execution receipt. An
uncertain receipt blocks further commands until host recovery, and never means
retry, pass, concede or defeat. A refreshed observation can arrive before the
receipt without relabelling it as the next decision's result.

History bounds both typed decision records and deduplicated observed event facts.
It retains the proposed/accepted semantic answer and its original stamp, seed
and policy reason separately from later observed effects. Those old handles do
not grant current authority. Retained events omit printed names, faces and prose;
they preserve exact typed changes/impacts and causal IDs already supplied to that
seat. A new game/seat needs a new session. Evidence stays seat-private, not in a
shared bot brain or a player-facing stream of explanations.

The existing headless client suite covers every family plus scope/offer changes,
work/time exhaustion, late answers, one-shot submission, uncertain acknowledgements
and bounded private history. The existing real-engine journey also exercises a
scripted framework policy through starting-player selection, keeping a hand and
a current offered land action, then observes the authoritative battlefield.
Scenario setup uses explicit test-driver passes where needed; it does not pretend
partial action discovery authorizes AI passing. No new CI shard or JVM startup
is added. This verifies framework mechanics, not casual play quality.

The initial baseline and bot-seat host now exercise this boundary. A strategic
deck planner, belief model and forward search are still future work. The bounded
turn-intent planner described below is a resource preference, not those systems. They
must consume the same contracts and execution lifecycle as the full replacement,
with no fallback to Forge strategic handlers presented as our own implementation.

## Pending effects and session-owned intent

The engine projects each pending stack occurrence's committed operation graph:
actual chosen targets and modes, disclosed quantities, and explicit Unknown for
conditional, concealed or unsupported effects. This uses the existing operation
grammar, with shared validation in `Mana.Contracts`; neither provider decoding
nor the bot can invent rules from names or prose. `SemanticEntity.StackItemId`
identifies an exact occurrence even when spell copies share one physical source.
Stack-selection options carry that same typed target identity. Legacy unique
source matches remain conservative; ambiguous matches are incomplete.

The casual v3 policy estimates a counter by negating the pending effect's public
utility, rather than pricing the source card's body. An opposing removal aimed
at another opponent differs from the same removal aimed at our own permanent.
Countering a counter recursively evaluates the affected occurrence with a shared
work allowance and an eight-level depth limit. Unknown effects stay incomplete;
the policy declines optional blind counters rather than assigning every enemy
spell a flat positive score. This does not predict replacements or guarantee a
spell resolves.

`AiTurnPlan` is immutable, private memory owned by one `AiSeatSession`, scoped to
one game, seat and global turn. It holds a purpose, response or follow-up source/semantic route,
nominal bill, a funding witness and retained blocker occurrences. It holds no
connections, executable action handles or old permissions. A policy proposes an
optimistic versioned transition with its answer; only a current valid answer's
Accepted receipt may commit that memory. Submitted, rejected, cancelled, stale or
unknown execution cannot advance it. Accepted means submission progress, not a
resolved effect. New observations invalidate unavailable resources, changed zones,
control, tapped witnesses, depleted pool or a new turn. An invalidated in-flight
proposal cannot return through a late receipt. Replay and private decision evidence
include both the input plan and proposed transition.

Memory validation distinguishes the resource's role. A retained blocker needs
the current owned physical creature, untapped, unphased, not attacking and with
no explicit zero blocking capacity. A masked creature can meet those public
conditions without a grant to read its printed face. A reserved response or
funding source retains its stricter known-face requirements. The planner filters
retained blockers through the same predicate before proposing new memory, so a
legal answer cannot fault the seat by carrying an unavailable annotation. This
does not authorize a block or activation; the current engine decision still
owns those permissions.

The first planner reserves one known offered instant interaction route. When no
response is held, a chosen cast can instead preserve one other positively valued,
known cast as a same-turn follow-up. Both goals use the same reservation construction,
validation, payment and receipt lifecycle, with an explicit strategic purpose.
A joint
mana assignment checks the development bill plus response bill, followed by a
check that development can preserve the pinned witness. Payment follows the
current engine bill without using those sources or pool units. Pool permissions
authorize one current spend at a time; when a whole-bill witness is unknown, it
can spend an applicable unreserved unit and re-observe rather than consuming the
held response to manufacture a complete assignment. If the actual
bill changes and cannot preserve them, it explicitly abandons the reservation
before spending normally. Strong development may also intentionally relinquish
the reserve; this is a soft opportunity cost, not a prohibition. Follow-up funding
prevents a generic bill from consuming every source of a color needed by the next
known play. The unchanged real Pir/Toothy golden exposed this: Toothy could consume
all three Forests as generic, delaying Pir until after the required natural draw.
The planner retains that green funding rather than adding resources to the test.
Bundled producers
are conservatively reserved as whole occurrences, so partial residual output is
not yet planned. Routes absent from the current authorized catalog are unknown;
the bot does not infer a hidden future route from card text. Deck-wide plans,
multiple simultaneous reserves, longer horizons and contingent production remain
future work behind this same boundary.

Nonmana cost selections also preserve the current initiating action's funding.
The rules provider supplies `CostPaymentFunding` from the actual parent payment,
including its remaining adjusted parts, exact selected part index and read-only
resources. A distinct unpaid source tap excludes consuming that source first;
tap then sacrifice remains possible. Missing indices, unknown coupling and a
pending source untap do not establish a conflict. The shared
assignment core checks the remaining bill after excluding a proposed consumed
resource, selected resources and pending source costs. A funded alternative is
preferred to tapping the only mana creature; absent or unsupported context does
not manufacture a witness or grant a producer action.
For a typed cost-order prompt, the policy retains the engine's published default
permutation before any card/effect valuation. This keeps a source tap ahead of
its sacrifice. Unknown or ordinary card-order prompts retain their existing
strategy; the policy does not infer payment dependencies from labels or names.

Attack preferences compare public incoming damage with and without a proposed
blocker, considering evasion, trample, visible strike characteristics and vigilance.
Tapped enemy creatures are included because they may untap before their next
combat. A creature unable to help is not retained as a phantom defense. Eliminating
one of several opponents does not waive self-preservation; winning against the
last opponent can. Estimates are cached per attacker, bounded independently of
required declarations, and incomplete comparisons do not manufacture lethal
certainty. Engine-required assignments and repair witnesses remain authoritative.
Ordinary blocking and retaining a possible defender share a bounded nominal
survival assessment. It preserves each attacking source instead of collapsing
all incoming damage into life loss. The rules provider supplies the applicable
commander-damage limit and an opaque registered-commander lineage shared by
the visible card and cumulative damage rows. Previous damage is joined only by
that lineage: partners stay separate, control/name changes preserve the actual
commander, and a same-name copy gains no commander status. Missing legacy rules
or cumulative rows remain unknown; commander tax and printed names are never
substitutes. A provider-declared absent limit means the rule does not apply.

Reducing known nominal defeat ranks before material value. A necessary offered
chump block cannot lose to an arbitrarily valuable body merely because the old
finite survival bonus was smaller. A block that clears the currently known
nominal defeat ranks ahead of one that only reduces a still-lethal modeled
exposure; neither rank certifies actual survival. Single-block
trample and strike timing reuse the existing exchange estimate; current staged
blocks are included before the next assignment is valued.

This is not complete combat simulation or proof of actual survival. Unknown
prevention/replacements and poison channels remain explicitly unknown. Infect
is not treated as ordinary life loss, but a separately known commander threat
can still justify a block. Unsupported multi-block trample, hidden pumps, future
removal, multi-block optimization and political promises remain outside the
estimate. Current engine offers, joint repair witnesses and work reserves keep
their existing authority.
Plain menace requires two available blockers; a mixed menace/trample forecast
stays incomplete instead of pretending a single-block exchange applies.
Final duels also have a bounded group forecast. It uses currently offered
attacker/defender assignments and an engine-projected `BlockingCapacity` upper
bound, assigning the available block slots to the cohort's largest hits and
crediting blocked attackers with zero damage. This avoids letting one blocker
veto every creature in a large army. Missing, unlimited or unsupported facts
retain the ordinary policy; each staged attacker still needs current command
authority. The forecast does not predict hidden responses or resolved damage.

The free-for-all elimination path reserves later staging work from the actual
declaration size. After the first assignment fixes its defender, each later
search has bounded creature, commander-row, staged-assignment, option and
candidate scans. Their sum includes policy entry, completion and the final
mechanical allowance. Charging the full 384-unit search ceiling for every
sparse stage wrongly excluded a twelve-body cohort from a 4096-unit episode.
Both limits remain unchanged. One persistent session now checks that the group
fits while current offers, capacity changes and genuinely insufficient work
still govern each next answer. This is not a retained certificate after an
unrelated world change, or an expansion of the existing forecast's trait model.

Graphics-free checks exercise last-blue versus spare-blue spending, lethal
responses, third-party removal, exact copied-spell identity, unknown effects,
retaliation/evasion/vigilance, receipt races and plan lifetime. Real-engine
continuations assert committed damage/draw/removal targets and counter choices,
then observe the actual prevented effects. These cases establish specific
behaviors, not a win rate or proof of humanlike Commander play. Human gameplay
review remains pending.

## Proposed AI boundary

Build on the [action-execution migration](Mana-Table-Architecture.md#action-execution-the-next-boundary-migration).
The same source, costs, choices, targets, pending effects and outcomes should
support both a human's presentation and an AI's decisions. Do not build a second
rules model from card text or give a model arbitrary engine-object access.

```mermaid
flowchart LR
    R[Rules provider] -->|Authorized observation and current choice domains| F[Immutable decision frame]
    F --> P[Seat policy: tactics, deck plan, table behavior]
    P -->|Scoped candidate choice and decision record| V[Provider validation]
    V --> R
    R -->|Committed action and observed outcome| H[Seat knowledge and bounded history]
    H --> P
```

| Boundary | Required meaning |
| --- | --- |
| Seat observation | Authorized current state, own private cards, public history and explicitly remembered disclosures. Knowing one's own deck composition does not reveal its shuffled order. Host access to all decks or a preset ID must not reveal an opponent's hidden list. |
| Decision frame | Actor, game/revision/answer scope, execution episode, source, mandatory/optional status, current candidate domains and constraints. Reading material never grants action authority. |
| Action description | Structured effect/cost/target semantics and available routes, with explicit unknown/unsupported features. Preserve those routes; do not hide a card because the strategy evaluator cannot understand it. |
| Choice proposal | One offered choice, allocation, ordering or bounded continuation, bound to its exact scope. It does not invent card IDs, targets, mana or a pass during a required choice. |
| Forecast | Budgeted isolated branches, uncertainty and terminal outcomes under the seat's knowledge. Unknown hands/order use explicit hypotheses, not the live host's hidden truth. Branch handles cannot execute on the live table. |
| Decision record | Candidate features, estimated utility, uncertainty, chosen route, tie/random seed, policy version and fallback. Link eventual execution/results separately from proposals. |

The decision frame/session, bounded effect graphs and live whole-seat execution
are implemented in the neutral .NET library. Semantic coverage is incomplete;
causal joining currently covers combat, and forecasts remain proposed.
Forge-specific objects, `AILogic` dispatch and mutations stay outside that
library. Replacing Forge then requires a conforming provider, not rewritten
deck personalities or renderers.

The current native `GameSnapshot` is an observation, not a clonable engine.
`AvailableActions.ActionScan` is a bounded auto-pass/discoverability aid whose
`complete` flag can be false; it is not the full AI action space. Generating all
target permutations, X values, payment plans and attacker subsets up front is
also impractical. Publish current choice domains incrementally, preserve engine
constraints, and report candidate-search coverage separately from rules legality.
An unevaluated route is not an illegal route or permission to auto-pass.

## Social play without arbitrary targeting

Evaluate actions, not just players. Removing a dangerous engine, attacking an
undefended monarch and dealing one incidental damage have different purposes.
Separate immediate danger to the bot, table-wide winning threats, profitable
actions and genuine elimination opportunities. Life is one feature, not a
universal ordering of opponents.

Keep a small per-seat ledger of publicly observed committed pressure: incoming
attacks, damage, removal and previous discretionary choices, with source,
recipient, turn and reason. Decay it across turns. It can reduce repeated
low-value pressure when comparable alternatives exist, without imposing a turn
rotation, damage quota, permanent grudge or an invisible alliance among bots.
Each bot's private knowledge, policy state and RNG remain independent.

Forced targets, goad/attack restrictions, required defensive responses and a
verified winning line override variety preferences. Eliminating one opponent is
not the same as winning the game: model the remaining opponents and exposure.
Persistent real threats can justify repeated attention. Casual table behavior
and competitive win-seeking should be explicit policy settings, not hidden
rubber-banding based on which seat is human.

Deck understanding and personality are separate. Derive a provisional deck plan
from the bot's own list and current effect relationships: resource development,
card advantage, combat, tokens, counters, sacrifice, recursion and combinations.
Update it as the game changes. Personality can tune risk and interaction timing;
it must not require a hand-authored script for each commander or ignore legality.
A future learned ranker or language model can suggest plans or rank offered
choices behind this same boundary. Neither should invent executable rules.

Accepting any engine-supported legal deck is an achievable input contract.
Playing every unseen interaction expertly is not a credible blanket promise.
Measure planning gaps, unsupported semantic features and fallback use by mechanic,
including composite mechanics; do not silently substitute a known preset.

## First implementation and efficient evaluation

1. **Strengthen the framework alongside evaluation.** The library supplies typed
   requests, scoped proposals, budgets, history and host receipts. Live seats use
   complete action domains and bounded semantic facts. Extend invocation-level
   execution identities beyond combat before claiming costs and nested choices
   share one evaluation allowance.
2. **Build a full casual policy and exercise every task.** Opening hands, play
   sequencing, abilities, costs, combat and required effects belong to the same
   policy system. Use the combat/damage pile-on cases to verify consistent table
   reasoning. Correlate committed actions and observed effects; target probes
   mutate tentative abilities and must not manufacture harassment history.
   Merely changing `getWeakestOpponent` or delegating unimplemented tasks back
   to Forge's strategic AI does not meet the replacement goal.
3. **Allow saved deck versions on AI seats.** Reuse deck storage/legality,
   format and partner validation. Pin the assigned version, keep Ready/host
   authority, and separate deck choice from personality/skill. Show unsupported
   AI coverage as such instead of hiding warnings and implying expert play.
4. **Add bounded search or learned ranking after the seam is demonstrated.**
   Cache semantic features per relevant revision, update a small history per
   committed event, cancel stale work and budget simulations per decision episode.
   Safe fallback must still answer the actual legal task; inability to decide is
   an explicit diagnostic, not a silent concession or fabricated action.

Use a small reusable canonical set: equal opponents; incidental life loss;
a low-life player beside a genuine leader; a newly emerging lethal threat;
repeated marginal pings; forced targeting/hexproof/goad; a real finishing line;
elimination invalidating a plan; counter-cost and multi-step targeting choices;
and an imported partner/counter/token/recursion deck the evaluator has not seen.
Add seat/role permutations and hidden-card/order substitutions: information the
seat cannot know must not alter its policy inputs or choices. These are semantic
properties, not a request to enumerate all possible Magic interactions.

Start with cheap fixed-state probes and short real-engine continuations. Use
paired seeds where rules randomness is controlled, and seat rotations for deeper
self-play where needed, with limits on wall time, branches and turns. The
implemented all-AI runner uses an explicit simulation capability and independent
spectator; the live-table requirement for a human remains intact.

Measure legal completion, response latency, candidate coverage, stale/fallback
rates, concentration of discretionary pressure, reaction to changed threats and
deck-plan execution. Separate required effects and justified lethal/defensive
choices from discretionary targeting. Wins and target-count equality cannot
establish engaging play. Review actual four-player sequences with humans before
calling a replacement fair or enjoyable.

Decision records initially belong in local development evidence. Player-facing
understanding should use the game's existing source/target/stack announcements
and hover inspection. This proposal does not add a running wall of AI prose,
extra dialogs or a promise of diplomatic deals the policy cannot honor.
