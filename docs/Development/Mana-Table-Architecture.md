# Mana Table architecture

## Optional stack analysis: source candidate after 0.2.540

The 30 November host report supplied an `ActionOperationValidation.ValidateCommitted`
failure during an otherwise running game. A contradictory optional graph reproduced
the same exception path against the released decoder: rejecting analysis rejected
the entire observation and forced synchronization recovery. The supplied trace
does not identify the original card or exact violated graph condition.

Pending operation graphs describe effects for readers and AI assessment; they
grant no input permission. The provider now decodes and validates these separately,
replacing a rejected graph with explicit `Unknown` before publishing to either
audience. Valid stack membership, choices, targets, revisions and other entries
remain authoritative and unchanged. Core match validation and prospective/current
decision validation still fail closed. Metadata rejection uses the existing bounded
diagnostic sink and cannot wait on file IO or create an unbounded logging queue.

`StackAnalysisProtocolProbe` injects the reported exception class through real
process pipes. It keeps a file sink deliberately blocked, admits the waiting state
and next owned response, dispatches the exact current pass, then observes the same
game advancing. This proves isolation of this failure class, not reproduction of
the friend's unknown original card sequence or complete engine rules coverage.

## Native rules replacement: initial foundation

The 30 November direction is a new C# rules engine using Wizards' Comprehensive
Rules and official card text, with MTGA as the gameplay interaction reference.
The [native foundation](../../mana-native/Mana.Rules/README.md) records sources,
the tested initial main-phase slice and explicit missing capabilities. It has no
Forge dependency and is referenced only by tests. The shipping composition still
uses Forge; existing decks are not admitted to the incomplete native kernel.

## Fixed-output filter payment: source candidate

Human Auto pay uses Forge's payment utility. A bounded forward witness now admits
chained stable tap filters such as Sungrass Prairie and Signets: reserve the
activation's exact pool units, produce the fixed output, then pay the outer bill.
This prevents counting output before funding activation, spending the next
filter's seed on the spell, or mistaking an unseeded cycle for mana. The same
witness drives read-only availability and actual source ordering.

`FilterManaPayment` covers ordinary colored/generic/colorless bills up to 32 mana,
at most 48 eligible source cards and 8,192 search work units, literal fixed output,
generic activation costs and normal unrestricted pool mana. It requires at least
two distinct filter sources; shorter ordinary routes retain existing preferences.
Dynamic output, conversion, replacement/tap triggers, destructive costs,
restricted mana and unsupported or exhausted searches retain the existing path.
This is not a completeness claim for every mana ability. Source facts use query
copies and never run production during a preview.

The existing internal `PaymentDecision.mana` allocation can now pay `CostPartMana`.
The rules cost validates every allocated current unit, its spending restrictions,
and the whole adjusted bill before removing anything. An insufficient or duplicate
allocation cannot partially drain the pool. Execution retains normal cost
ownership, tap payment, mana production and spending receipts. No wire schema,
card script or UI control changes.

## AI payment cadence and retained history: source candidate

The host's public announcement timer compares newly reported activity, rather
than mistaking a bounded feed's expired prefix for another play. An unchanged
retained suffix plus certified mana tap-cost events preserves the original beat.
Historical execution references can retire with that prefix; current queue
membership, retained identity changes and actual new effects still retain their
ordinary announcement guards. Captured resolution cohorts continue to use the
full progress comparison, so this does not extend consent or reuse an input.

The initial announcement remains 2.4 seconds. Every source, payment and required
choice still comes from a fresh owned observation. Missing overlap, rewritten
history, unclassified mana effects and changed queued sources retain the pause.
This affects scheduling only; no rules command, priority permission or visual
control changes.

Mana Table's sole client is MonoGame (`mana-native`), backed by the Java adapter
(`forge-api`). Forge remains the installed rules engine. Switching a seat between local and remote must not change game logic,
decisions, visibility, or presentation.

This map describes the current source, which can be ahead of the public installer.
Use the package's `SOURCE.txt`/`build.json` and release notes to identify its behavior.
The [native development guide](../../mana-native/README.md) is the build/run entry
point for the Windows client.

The [gameplay reliability program](Mana-Table-Reliability-Program.md) records the
reviewed artwork, process diagnostics, AI failure, history presentation and
update-operation designs. Its implementation and qualification states are
tracked separately from the larger cooperative and live-update milestones.

The first Archive/Mana Table capability bridge shares a versioned, MIT-licensed
[definition contract](../../contracts/card-capabilities/README.md) for direct
Aura modifiers. Forge extracts a closed structural subset, Archive maps exports
into potential graphs, and native AI consumes current bound modifier facts.
Definition coverage, live binding, legal commands and strategic evaluation stay
separate. A current prompt's read-only source portrait can supply attachment
provenance without entering the target/resource occurrence catalog. Full
strategy packages and broad interaction discovery remain unimplemented.

Rules-process diagnostics have a process-owned bounded stderr drain and an
independent optional file worker. A slow or failed `engine.log` sink cannot
backpressure the child through that drain. Fixed queue/tail storage, explicit
omission accounting and one half-second retirement grace bound optional work.
After a noncooperative file worker is abandoned, that engine instance suppresses
later file workers while continuing each process's drain. Retired status is
text-free and immutable; diagnostics never acquire command or failure authority.
See the [diagnostics design](Mana-Table-Engine-Diagnostics-Design.md) for the
retention limits and process-liveness evidence.

The [3 November boundary audit](Mana-Table-Boundary-Audit-2026-11-03.md) follows
recent regressions across published source facts, client audience lifetimes and
current native composition. Those values have separate invalidation rules:
game identity alone cannot certify an audience response, and a live input alone
cannot certify the publication attached to a source-action query. Native HUD
reservations are captured explicitly before placement; source readers and mana
choices consume their current owners' measured geometry afterwards, without a
lazy cache of the preceding composition's painter output.

Resilience belongs to the owner of each capability. A mana color choice must
retain its current dialog and captured payment parent; a matching prompt ID alone
is not authority. An executing producer owns its input's busy lifetime; restoring
the parent's display cannot end that operation. Read sessions use generations,
including when a viewer leaves and returns to identical context values.
Client retirement fences results without
canceling rules work already sent. Providers bound transport waits; losing a
command reply remains uncertainty until a fresh observation reconciles it.
The boundary audit maps these contracts to ordinary CI journeys and separates
stale-authority refusal from resource refunds and live-game recovery.

Published views also need a committed rules cut. Forge's zone collections can
change while frozen card properties still describe the preceding state. A
validated waiting input, required dialog or completed rules outcome may flush
those committed properties through `Tracker.flushForCommittedObservation`,
preserving every enclosing freeze. Incidental refreshes retain the previous
coherent cohort while frozen. Speculative queries cannot request that cut, and
historical portraits never acquire new current occurrence identities.

Public rules lineage has a different lifetime again. The source candidate's
`CommanderCombat` fact carries the rules engine's applicable loss threshold;
`Card.CommanderId` joins a current public commander to each recipient's separate
damage record. The table owns that lineage across zone and control changes,
while current visual IDs and input handles retain their existing revocation.
Names, controller IDs and commander tax cannot substitute for the lineage.
Private or concealed faces receive no binding. Missing legacy rules or damage
bindings remain unknown. The AI shares one bounded nominal combat assessment
between blocking and reserving defenders; it does not turn this forecast into
rules authority or claim to simulate every prevention/replacement effect.

The optional free-for-all elimination forecast uses that same assessment for
ordinary return attacks by the other surviving players. Ordinary life damage
stays aggregated; commander contributions join prior damage by `CommanderId`,
including under changed control. Partner commanders never share a damage bill,
and the defender being eliminated contributes no future attack. Unknown helper
coverage declines the optional cohort. Its named risk-only unblocked-return
query additionally recognizes exactly menace, protection and modular, which do
not change full current-power player damage when no own blockers are credited.
It requires each supplied amount to equal the source's full nominal damage;
default current-damage, blocking and retention assessments keep their original
coverage. Already-terminal prior damage also declines.
The former pooled commander upper bound remains only for genuinely legacy
frames: missing rules and no typed lineage in any retained player's bounded
Battlefield, Command zone or damage rows. Partial typed data cannot enter that
fallback. Those scans, assessment construction and risk channels are charged
to the existing search slice and reserved again for later staged inputs.

Standing Auto also separates desired policy from wire ownership. A retained
`NoResponse` intent reserves the automatic progression route, but an available
or unknown response does not become a pending grant or block the foreground
decision. Fresh authoritative absence makes a new grant eligible. An actual
instruction, its Held receipt and its withdrawal fence retain their existing
lifetimes; Quiet continues to require its exact captured token. The bot owner
uses the same absence requirement before starting a new grant.

Input staging is different from completion. A combat toggle can leave its
current prompt identity unchanged; drivers must witness the exact staged
assignment before completing that declaration. Likewise, optional combat work
reserves future effort from the current declaration's bounded search size,
including completion and its mechanical allowance. A changed world requires
fresh evaluation, rather than inheriting a previously proposed attack group.

Java CI isolates API tests in two process-owned workspaces while keeping methods
and upstream modules serial. Its opt-in Maven profile and shared accounting
checker bind current compiled inputs, process owners, reports and invocation
journals; they do not alter shipping rules state or release gate identities.
Normal accounting and controlled serial/parallel equivalence trials have
different proof scopes. See the [testing guide](Mana-Table-Testing.md#api-test-process-ownership-ci-and-timing-trial).

## Ephemeral public inspection

The source candidate adds optional `ITablePresence`, supplied by composition in
`TableServices`. It is distinct from `IMatchConnection` and `ITableSocial`:
inspection updates contain neither commands nor chat, and do not mutate rules
state, snapshots, history or decision clocks. `GameSnapshot.PublicInspection`
is the authority's public context for the current ordinary-priority actor; only
that actor may publish. A subject is a closed battlefield-card or stack-item
reference, never a private hand position, action key or remote pointer coordinate.
The authority and recipient each check current disclosure and occurrence.

`ClientSession.WaitForQueuedWorkAsync` is a passive owner notification. Posted
completions, admitted external ingress and closure wake its waiters; waking
neither pumps callbacks nor adopts observations or authorizes a command. Each
waiter can cancel independently. Headless campaign owners combine this signal
with their ordered evidence inbox, next ordinary poll and existing health/match
deadlines instead of adding a timer delay after every useful completion.

`Mana.Client/TablePresenceSession` owns one actual provider operation at a time,
with at most four dispatches per second and no queued pointer history. The
native owner yields dispatch to commands, automatic continuation and polling.
Already dispatched work retains its ownership until the underlying task ends;
client retirement never cancels shared rules work. Scope generations cover
game, audience, board, public input context, foreground and close, including
leaving and returning to identical context values. Returned leases are anchored
at dispatch so delayed replies shorten their visible lifetime. The provider
returns a closed current/unsupported/superseded result: transport retirement
cannot impersonate absent capability when public context values are unchanged.
Unsupported providers quietly disable the optional feature for that binding;
joining a new game or audience resets this optional capability decision.
This latest-value port does not promise delivery of every transient hover.
Qualification therefore holds a subject until the peer's current `Visible`
projection admits it, then sustains the next subject. Provider return, a queued
completion, owner application and visible sampling are separate observations;
none can stand in for another or grant a game command. The real prefix retains
its original hold limit rather than extending a lease or adding a late pump to
credit an unseen subject.
The optional authoritative `HumanPlayerIds` roster uses actual registered player
IDs, not seat ordinals or the viewer-relative legacy player `human` flag. With a
known roster containing no other active human, the native presence owner sends
no cosmetic exchanges. Entering/leaving that condition retires old results; an
absent legacy roster preserves previous polling behavior.
Superseded work clears activity and its retired revision cursor, permitting a
fresh exchange. Failures clear activity and
back off without entering match recovery or an error overlay.

`Mana.Game` resolves a current pointer/reader against prepared public objects,
then paints returned cues using the current table geometry. A cue cannot revive
a newly concealed card or borrow another pending ability's physical source.
Camera navigation and dragging suppress outgoing inspection rather than retire
the receiving audience; received marks follow the same moving physical poses.
Covered board surfaces hide their paint without changing transport ownership.
Presence changes never replace a game publication or become a command receipt.
`PublicInspectionFacts` supplies the same pure context predicate to every native
provider consumer and the Forge snapshot decoder. Its closed violation reasons
identify a refused field relationship without retaining context IDs, action
handles, card faces or prompts. The decoder's fixed exception includes only that
reason; it does not dump the rejected observation or add a journal/API. An
absent legacy context remains a valid snapshot, without authorizing inspection.
The shared ordered transport can still impose head-of-line latency; `Task.Run`
and an independent fake port are not evidence of transport latency isolation.
Desktop success replies encode their ordered ID/result envelope directly into a
complete string before writing it. This avoids an intermediate full JSON tree
without changing the wire shape or exposing partially encoded replies. Encoding
failure still returns the existing complete error envelope.
Synchronization retains one privately owned captured receipt tree for exact
replay. Its owner exposes only detached local values or framed writes, preserving
caller mutation isolation without cloning the retained tree. Sequence, connection
generation and revocation checks still precede replay. The existing network
ceiling remains 8,388,608 UTF-16 characters, checked at the same read/write boundary.
Its connection-owned buffered reader retains characters after a newline for the
next frame. Fragmented UTF-8, coalesced frames, trailing carriage returns,
partial EOF and oversized frames keep their existing framing semantics; bulk
reads do not replace the bound with an unbounded `readLine`.

### Tentative public plans: source candidate

The source candidate extends the same optional `ITablePresence` exchange through
`table-choices-v1`; it does not introduce a second transport lane, rules command
or combat replica. `GameSnapshot.PublicChoice` is a separate authority-issued
`{id, boardRevision, playerId, kind, source?}` context for supported attack, block
and explicit public-source target inputs. It does not broaden ordinary-priority
`PublicInspection`. The actor supplies a latest public source and optional legal
public target, not pointer coordinates, action keys or an assignment list.

Engine-staged attacks and blocks already appear in the normal combat publication
before final declaration confirmation. This extension only projects the actor's
currently selected source and considered target. Ordinary scoped commands still
own staging, removing and confirming assignments. A received preview never
authorizes a command or becomes a snapshot, history record, acknowledgement of
staging, timer update or AI action.

The provider admits only the current decision owner and binds every endpoint to
that input's captured public occurrence and legality set. Targeting requires the
authority's explicit battlefield/stack source. A hand source, search, generic
chooser, simultaneous/secret input or face-down occurrence cannot acquire this
context. Admission and each audience projection recheck disclosure, the board,
source input and connection lifetime. Context retirement clears previews rather
than preserving plans across a changed or cancelled decision.

`TablePresenceSession` coalesces both cosmetic activities into its existing one
actual operation at a time and four-dispatches-per-second budget. The native
owner paints a seat-colored source rim/number and a thin dashed connection with
a hollow arrowhead between current physical poses. Receiving views do not move
cards or cameras. A local enlarged reader leaves the peer's cue at the table
slot, and private/off-board input produces no free-floating arrow. Unsupported
hosts retain the existing inspection behavior without publishing choices. No
persisted-data migration is required. Tests, exact-source release qualification
and human UX review remain pending for this source candidate; the shared
serialized transport supplies no independent-lane or server-performance claim.

## Local command diagnostics

The [match history and evidence design](Mana-Table-History.md) distinguishes the
implemented payment/history slice from the remaining experience migration.

The source implementation after 0.2.290 adds viewer-local command diagnostics at
`Mana.Client/ClientSession`. Its optional typed callback describes admission,
dispatch, provider return, observation return and actual replica acceptance as
different stages. A provider return is not proof that a command applied, and an
accepted publication does not certify that a spell resolved. Definite dispatch
rejection stays distinct from an unavailable observation or uncertain outcome.
Accepted publications have no invented command correlation; stale returned
observations cannot supply new decision facts or borrow the new session's scope.

Ordinary `Submit` and `DecisionAdvance` emit only bounded summaries. Connection,
lobby and internal finite-revocation cleanup operations are outside this journal.
The current disclosed decision portrait may contribute its name, including a local
player's chosen hand card. Face-down portraits, other audiences' decisions, zone
collections, raw snapshots, live command handles, chat and free text are excluded.
Identical polling does not append another accepted-publication record. Diagnostic
subscribers cannot change command admission, recovery, replay or presentation.

Source queries use this same diagnostic pipeline. `SourceActionSession` captures
an immutable numeric request stamp before dispatch, then classifies completion
after posting to its session owner. `ClientSession` supplies its central exact
`CurrentSourceContext` predicate; diagnostics never inspect mutable replicas on
the provider worker. Source-read records carry only closed reasons and captured/
current generations, epochs, viewer IDs and revisions. Retired requests cannot
borrow a replacement viewer's facts, and the journal strips all portraits,
handles, rule text and exception messages from this event family. Logging or
subscriber failures cannot interrupt read admission or coalescing.

Only the method-specific `source-read-superseded` signal from
`matchSourceActions` makes the current catalog stale without actions. A
`source-read-changed` response after discovery began remains a failed read.
Unexpected query-work exceptions use `source-read-failed` with fixed wire text;
their original cause remains in private provider diagnostics.
Generic rejection, unavailable transport and unexpected failures keep distinct
closed diagnostic categories. Neither result retries the same context or proves
that a gameplay command failed, succeeded or should be replayed. A later ordinary
observation may admit a new source context through the existing reader lifecycle.

External observation delivery assigns that publication work to its explicit
producer. Updating presentation only drains what the producer has already
posted; it cannot refresh a stale source context by itself. An external driver
therefore keeps ordinary observation/ingress active while preparing reader
readiness, then leaves the subsequent direct read-purity sequence quiescent.
Source catalogs remain read results rather than replacement snapshots or retry
permission. The real-engine smoke retains a bounded tail from the existing
privacy-safe source-read diagnostics to distinguish these refusal paths.

Shipping composition supplies a `ClientDiagnosticJournal` callback through
`TableServices`; neither the renderer nor the rules provider owns file storage.
Its bounded queue keeps writes off the game loop. The callback may run on the
session owner or transport worker and must be fast and thread-safe. A single
file worker owns build headers, loss accounting, prompt buffer flushing and
bounded rotation. Logging failures are contained. The journal is operational
evidence, not a durable match
save, rules replay, public activity stream or automatic upload. See
[local command diagnostics](Mana-Table-Testing.md#local-command-diagnostics) for
limits and tests.

Priority diagnostics also retain the received automatic-pass flag, whether a
quiet permission is offered, and current/ignored ability counts for the local
disclosed decision, plus its turn. They retain no permission token, ability ID,
card handle or rules text. Missing fields in older logs remain unknown. These
facts describe a received offer; they do not establish that an automatic pass
executed or explain an unrecorded attention-state transition.

## Match history and archival records

The source candidate after 0.2.317 adds the optional `IMatchHistory` port and
`match-history` capability. `MatchHistory` captures immutable audience-scoped
activity, execution and committed payment facts before the ordinary 120/512 live
tails expire. Its archival ordinals are separate from activity and execution
cursors. Read-only local/TCP chunks expose retention bounds and progress; they
do not acknowledge durable storage. Older hosts negotiate absent capability,
while malformed responses remain errors rather than unsupported fallbacks.

`MatchHistorySession` belongs to `Mana.Client` and fences queries by accepted
game/audience generation. It owns deduplication, gaps and the immutable
`MatchHistoryReadModel`; it cannot issue a gameplay command. Historical identities
never enter the live action catalog. The renderer's existing feedback consumers
are not yet migrated to this new reader. The source-only P1 extraction places
selection, pages, retained detail formatting and archive requests in
`HistoryPresentationSession`. It publishes one immutable view after measured
page reconciliation. Composition retains global overlay and current disclosure
checks, recording and archive closure; historical identities grant no commands.
One actual storage pipeline and one replaceable pending read bound outstanding
work. Logical cancellation or the ten-second UI limit revokes results without
freeing a still-running I/O slot. Export is explicit and never queued for replay.
An in-progress destination write can finish after the reader closes. Actual I/O
settlement alone does not prove private callbacks have drained for future unload.

Composition constructs `MatchHistoryArchive` and injects it through `TableServices`.
Accepted history batches feed its bounded background writer. Archives use local
GUID directories under the profile's `history`, with `manifest.json` and
`receipts.jsonl`; provider IDs never become paths. Defaults are ten retained
matches, 30 days, 32 MiB per journal and 256 MiB total journal bytes. Provider
retention is 16,384 records/8 MiB, chunks at most 128 records/512 KiB; native reading
is bounded separately by 32,768 records/32 MiB. Exceeding a bound marks missing
coverage. SHA-256 chains detect local corruption, not signed authenticity.

The announced-target source slice adds `history-announcements` negotiation.
New clients request `historySchemaVersion: 2` only when advertised; schema-one
responses remain readable, including an explicit downgrade through an older
remote host. New hosts preserve every sequence when projecting schema one.
Schema two adds execution-linked announcement and retarget facts, with copied
target group/slot, controller, type, zone and divided allocation at the actual
announcement. The rules event freezes disclosure before any later reveal,
concealment, control change or movement. Hidden targets make coverage unknown;
an empty known target set is distinct from unknown and from older unreported
data. Historical identities never authorize current card reading or commands.
The existing 64 KiB record and 512 KiB chunk bounds still apply.

Accepted, queued and written states remain distinct. A finished match closes
after history catches up; leaving earlier marks an unobserved tail. Late accepted
final chunks can append to a retained closed archive. Unfinished manifests after
restart report interrupted closure. Storage failure cannot disconnect the match.
Default JSON exports allowlist public facts and close private causal references;
including the viewer's private choices requires explicit consent. Unclassified
raw activity detail is not certified public. No snapshots, live action handles,
private AI observations, chat or profile-directory bundles are exported.
Announcement facts remain complete in the original viewer archive and explicit
own-private export. A public export conservatively omits an announcement whose
affected execution lacks an independently retained public occurrence, including
when that defining row was evicted. Existing omitted-record/focus indicators
report this loss; a reference never certifies its own disclosure. Public redirect
causes use the same existing reference closure. No current board data backfills
missing historical targets.

The resource-qualification slice adds the optional `IAutomatedMatchHistory` port
and `automated-match-history` capability. It reads the same `MatchSession` ledger
and `HistoryBatch` contract for an already observed, host-owned bot audience;
it does not create another payment log or expose bot history to policy knowledge.
The provider fences each response by process owner, accepted match generation,
game and seat, both before and after the asynchronous read. Successful world
replacement invalidates those audiences before completing the lifecycle response.
Rejected requests preserve them; conceding a player does not retire a continuing
table. Remote human connections cannot read the host's private bot ledger.

Committed tap transitions carry actual before/after state and the current
execution when available. Only the exact occurrence still on the battlefield
can supply that anchor. No-op or prevented untaps supply no transition; these
entries do not interrupt quiet passing. Cast activity also carries nullable
`HistoricSpell`, captured from the actual cast state rather than the physical
card's other face. Missing facts remain unknown. Both live and archival contracts
validate these shapes. The fields are additive within history schema 1; absent
capability remains explicitly unsupported rather than an empty successful read.

## Keyword explanations

Keyword help is a read-only presentation of existing `Card.States` ability
descriptors. `CardPresentation.KeywordDescriptions` retains each exact public
`Id`, title, reminder and qualifier; it supplies no client rules dictionary.
`SourceActionTextLayout` preserves original UTF-16 offsets through wrapping and
mana atoms, allowing Rules-face hover regions to match the actual painted runs.
The help owner composes those regions after current cards and controls, admits
only exposed source hits, and binds retained reading to the current scope,
occurrence and descriptor content. Its hit surfaces carry no gameplay intent.
Inspection pauses local Auto, while the authoritative decision clock continues.
Absent descriptors, catalog records and alternate faces provide no inferred help.
This adds no RPC, action permission or persisted preference.

## Optional payment consent

Legacy affordability checks still borrow from live floating mana inside the
existing `ExecutionTracker.PaymentPreview` scope. The first mutation checkpoints
each exact owned `ManaPool`; only the outer preview exit restores its original
immutable units and order, including exceptional exits. Nested helpers retain
their partial-payment semantics until that exit. Hypothetical pool mutations
publish no mana events, view changes, spending receipts or Undo invalidations.
The direct mandatory-payment fallback uses this same scope. Actual payments and
resource changes keep their ordinary publications and interruption behavior.
This boundary protects floating-unit inventory and notifications; it is not a
full-game rollback or a guarantee that every legacy planner side effect is pure.
The detached bounded `ManaPoolPaymentQuote` remains preferred where supported;
an inconclusive quote still requires the ordinary rules check.

Optional human payment preferences belong to `Mana.Client/ClientSession`, not
the renderer, AI policy or Forge's strategic controller. The rules provider
certifies the actual original fixed bill, current optional input provenance and
current safe funding support; `Mana.Contracts` carries those immutable facts and
the closed `AutoPayOptionalPayment` command. Each accepted command rechecks its
exact offer and live resources, executes one ordinary funding gesture and then
reobserves. Failed bounded funding searches mean unknown, never unpayable; only
a separate absence proof permits a quiet decline. The client owns match-local
source/ability consent, accepted-snapshot lifecycle and interruption. Its existing
serialized finite runner owns dispatch and reconciliation. Source preferences do
not grant priority yields, persist across matches or authorize arbitrary choices.
The game projects those preferences onto the actual source and reader controls.

Regular human **Auto pay** still invokes Forge's actual payment utility through
`InputPayMana`. **Source candidate:** when only one generic unit remains, its
ordinary ordering can promote a stable, noncreature, tap-only one-mana source
ahead of a tap-only bundled producer. The actual remaining bill, rather than the
printed card cost, controls this preference. Existing held-color, explicit mana
preference and tap-damage ordering retain their precedence. The refinement grants
no additional source authority and does not change native policy funding previews
or the separate optional-payment consent path.

## Published decision facts

Source-action enumeration separates detached query graphs from executable
invocations. Query purpose propagates through derived alternatives; current
source/input validation precedes invocation materialization. The invocation
retains the selected route's current parameters and original activation-ledger
lineage. Payment uses the input's actual payer, captured at admission, which can
differ from the viewer answering it. Raw query graphs cannot be submitted to
the priority/payment execution inputs. This boundary does not make every legacy
ability enumeration or static helper pure.

Client lifecycle ownership also survives an empty displayed replica. Explicit
null retires match work before clearing state; outstanding negative yield consent
keeps its old owner until acknowledgement. An unbound bootstrap poll can bind only
while the replica remains unbound. It cannot replace a match accepted through
another source, and initial binding preserves the existing ordered ingress prefix.

Every current decision has one publication owner. After all seats reconcile
visibility, `MatchSession` stages a `CurrentDecisionProjection.Capture` for the
exact decision, board cohort, source-action version and execution step. Human
prompt fields, complete private AI semantics, numeric context, player choices
and usable pool colors are copied into that one retained value. Payment,
selection and numeric projectors supply family-specific facts without owning
separate stamped lifetimes. Observation reads the committed value; it does not
reclassify an ambient cost stack after publication.

Number, text and allocation callbacks retain their actual current cost context,
as do priority, combat and mulligan inputs. Unknown context stays unknown; it
is not a substitute for a known cost. An unavailable announced-numeric value
remains distinct from an ordinary number with no announcement. The existing
input lifecycle or exact unfinished response future remains answer authority.
Republishing the same input replaces its capture; an outdated capture cannot
establish a zero bill or certify an unpayable cost. A nested color choice retains
its explicit parent payment context without inheriting the parent's commands.
Transient source portraits and physical funding-source identities retain their
separate visibility rules. Captures contain projected values, never a stored
funding witness; command admission and execution still validate live rules state.
The existing table board generation fences publication too: a superseded outer
publication cannot overwrite a newer seat capture or finish an older spectator
cohort. Rejecting a superseded AI read preserves the newer published capture.
Seat publication also owns its reserved view revision and previous committed
view. Same-board metadata can supersede that owner without changing the rules
board. A detached prepared view holds the replacement snapshot, response handles,
decision capture and inspection/choice domains until its final ownership check.
That owner includes the handle allocation frontier: a nested read which exposes
a new opaque action handle cannot have it dropped or reused by an older builder.
The table prepares every seat and the spectator before committing any audience;
the commit copies staged values and performs no rules queries or callbacks.
Metadata invalidation permits one fresh nonrecursive whole-cohort capture. A
second loss fails closed while preserving the prior coherent views and their
response authority, including the newer nested metadata. It does not restore
old snapshots over a newer owner or roll back rules state.
Metadata-only writers recheck their owner after callback-capable stack queries,
and decision refresh stops before touching later seats when its board or decision
cohort changes. These are internal ownership fences; the wire actions and saved
data formats do not change.
Normal publication observers and finite-stack pass scheduling run only after all
seat views, public decision metadata and the spectator have completed. Each
callback rechecks that publication: a reentrant newer publication supersedes the
remaining older callbacks and passes. A seat which cannot commit its capture
does not announce a completed table. Independent polls can still span separate
committed publications. Lifecycle fault and closure notifications remain separate.
A stopped or replaced controller input retires its question without withholding
that audience's fresh passive board and matching execution frame. Source,
selection and publication guards share the actual queue/proxy and active-input
check. A queued action alone is not proof that its input has retired; required
dialog futures and combat refresh keep their separate ownership.

An audience's board, activity and execution frame remain one committed value.
Accepting a command can retire its prompt before the next publication, but polling
does not merge newer event frames into the retained board or advance its revision.
Event subscribers collect the bounded history independently; the next coherent
input or terminal publication presents it with the matching board. Legacy
autonomous Forge AI history can wait longer for that boundary, without changing
what wakes or runs its rules work. Its older ordinary events can be evicted by
the unchanged bounded history before publication; finite retention and overflow
guards remain separate. Native AI seats remain externally controlled.
Tempo enrichment is a separate clock read and does not republish game facts.

Source queries have one completed value owner alongside that decision capture.
The automated action domain and its extra Stack/Sideboard source portraits are
copied together with `PublishedDecisionFacts`; human action previews use the same
value-copy boundary. Catalogs and additional card handles are staged locally,
then installed only after the entire query retains its input, source version,
publication and observed catalog/query identities. A nested completed query
keeps its result and handles when the outer read is discarded. In particular,
the final human preview check follows funding queries: a real input replacement
can invalidate a reply before its queued display changes the revision.
These retained descriptions cannot be mutated by an observer. They contain no
stored funding witness and do not replace live command admission or execution.

Targets, multiple-entity selections, indexed choice/reveal dialogs and ordinary
confirmations stage their family facts in that same publication.
The current input's existing player choices, staged selections, effect or cost
context and private AI semantics are copied together after visibility
reconciliation. Target limits, Convoke progress and counter-payment allocations
retain their separate meanings. Observation reads that capture rather than
reconstructing a second selection from live rules. Refreshing the same input
replaces its capture while retaining the input episode. Card offers remain part
of that published board; command admission and queued execution recheck the
actual input's current selectable membership. Counter-payment source counts do
not stand in for allocated counter quantities or authorize deselection.
A projected operation graph describes an effect, not permission to select its
future targets. Cost facts follow the exact current cost-stack entry across
funding queries. A changed entry withdraws the old scope coherently; it cannot
reuse an earlier capture or relabel the old query with a new cost. Nested color
choices retain their separate payment ownership. Selection completion retires
the existing input flag before cleanup callbacks and starts its waiting
transition once.
Cleanup hand reduction has an explicit engine-owned full-hand capability.
It publishes an exact unordered indexed choice with typed owner, hand size and
effective hand limit. Human keep selections remain local; their offered-index
discard complement is submitted once through the existing choice command.
Admission and queued execution recheck the original input, candidate identities,
counts and unchanged hand before a bulk input method mutates its selection and
finishes once. Generic entity selections grant no complement or batch authority.
The native draft and command guards verify that the typed fact still names the
viewer's entire current hand; masked or incomplete disclosures retain the
ordinary indexed-choice fallback.

Indexed dialogs stage option facts and the provider's actual cost order locally,
then commit them with the same audience capture. A superseded option query cannot
write through to the pending dialog. Their exact offered indices, bounds and
unfinished response future remain answer authority. If the ambient cost entry
changes during projection, its classification becomes Unknown while the dialog
stays answerable; discarding that pending future would strand its caller.
Option descriptions retain their own operation graph scope without running
discarded affordability or funding probes.
Decision classification uses the existing effect and literal-amount classifiers
without repeating a source action's cost, affordability and funding analysis.
Ordinary confirmations stage their actual ability, current cost classification
and library-search descriptor in that same capture. Cost-entry classification
keeps precedence over ability classification; a changed entry becomes Unknown
without dropping the question. A readable source portrait is still distinct
from a current semantic entity. Finishing the confirmation retires its existing
input flag before waiting/cleanup callbacks. Accepted queued OK/Cancel commands
recheck the exact active input and cannot restore a consumed question. Mulligan
inputs retain their separate lifecycle.

## Shared gameplay lifecycle

**Source candidate:** `Mana.Runtime.GameplayExchange` is the common lifecycle
used by human `ClientSession` operations and `AiTableHost` submissions. An owner
captures its generation, game and viewer. Each dispatch retains acknowledgement
separately from validated observation and final owner-side publication. A later
rejected command in a multi-command continuation cannot erase an earlier accepted
command. Readback failures after dispatch remain uncertain; they never grant replay.
Publication requires validated readback and is terminal and idempotent. Retired
owners may retain returned facts for discard diagnostics, but cannot publish or
dispatch another action. Intermediate streamed observations do not complete a
continuation; its owner still controls the final handoff.

`GameplayObservation` validates audience, execution chronology, restoration,
finite-yield, priority-continuation, participation and progress facts before either
adapter uses readback. Each adapter additionally admits the result against its
current owner and retained high-water marks. AI batches validate completely before
changing pacing or policy state. Human presentation callbacks run after the
accepted replica and its final publication receipt have committed.

`ProviderWork` puts synchronous provider entry on a worker and bounds the owner's
wait to 45 seconds. The provider has a separate cancellation token: its cancellation
callbacks cannot block the owner's timeout or teardown. Timeout does not prove
that the underlying provider stopped or that a command failed to run. Late faults
are observed, uncertainty is retained and recovery observes fresh authority.
Ordinary client polls and automatic repair also use this runner. No deadline
answers a human choice or consumes a rules input.

This lifecycle surrounds the authoritative Forge state boundary; it is not the
MTG rules stack. Mana abilities, replacement effects, state-based actions, input
choices and observation reads retain their proper rules and ownership paths.
Completion here means validated handoff, not resolution of a spell or the game.
The existing `MatchProgressWatch` separately monitors automatic rules progress,
permits one safe repair and reports a fault when progress cannot be restored.
Human gestures, AI policy evaluation and host-only consent retain their separate
ports. There is no wire protocol or saved-data migration for this internal change.

## AI policy boundary

AI seats use `Mana.AI` through the same scoped decisions as human players;
Forge supplies the rules and current legal choices. The lobby offers bundled
opponents and validated, committed saved decks through the same seat picker.
Deck selection, legal rules support and competent strategy are separate concerns. The
[multiplayer AI investigation](Mana-Table-AI.md) records the observed low-life
targeting feedback loop, an isolated reproducible probe, and the proposed
boundary for authorized observations, current choice domains, forecasts and
reasoned decisions. The scope is replacing the entire seat's strategic behavior,
including opening hands, sequencing, payment choices, combat and required effects.
Build the framework first; replacing targeting alone is not that migration.

`Mana.AI` references the provider-neutral `Mana.Contracts`, `Mana.Runtime` and `Mana.Planning`
libraries, with no renderer or rules-engine dependency.
It reuses all fifteen typed decision families and semantic commands, checks exact
source-offer membership, owns per-input budgets and bounded seat-private history,
and revokes late/foreign answers. A policy receives no connection. The host
submits a one-shot handoff through its existing connection and reports acceptance,
rejection or an uncertain receipt; acceptance never implies effect resolution.
Unknown execution requires host recovery, not an automatic retry or concession.
Explicit catalog completeness cannot be inferred from an auto-pass scan.

The source candidate gives all four `IAutomatedSeatProvider` methods optional
cancellation tokens. `AiTableHost` owns lifetime/caller cancellation and a
45-second bound around each provider operation, even when an implementation
blocks before returning a task or ignores its token. Cancellation during execution
records an unknown receipt; late work cannot publish host acceptance or authorize
a replay. Shutdown cancels those waits before acquiring the host's gates.
An accepted command also starts a bounded expectation of fresh authoritative
observation. The host owns only its elapsed timestamp; `AiSeatSession.Observe`
owns full revision/offer chronology and admission. Identical or stale polls
cannot erase that expectation, and presentation pacing cannot mask expiry.
Expiry reports one fault while retaining the original Accepted receipt. It is
neither a command retry nor a claim that a new rules outcome occurred.
`ForgeEngine` forwards the token and uses one unchanged 45-second transport
deadline across readiness, write-gate acquisition, writing, flushing and reply.
Before-write cancellation and canceled reply waits preserve a healthy owner;
pending canceled replies are discarded and observation decoding/scope admission
checks cancellation again. A partial write or interrupted flush invalidates the
owner before another queued writer proceeds, then performs failure cleanup after
releasing the gate. Only that broken framing owner is stopped before closing its
writer. Typed transport timeouts keep a generic public message and stable private
operation/phase diagnostics without request arguments or private cards. These are
connection and authority boundaries, not another game-state model or rules rollback.

Cadence retains all public execution and activity evidence for ancestry/cohort
guards. A separate announcement comparison can omit a certified mana tap cost
whose completed Mana occurrence matches its source and actor, has no other known
consequence, and is absent from the queue. That changes waiting only. Unknown
evidence and real side effects retain a beat; action offers, required choices and
rules authority remain owned by their existing boundaries.

Mana Table explicitly enables a per-game `GameAction` state boundary. Rules
tasks, owned input work and publication acquire it before the table gate; all
seat and spectator copies of one board revision are produced inside that same
boundary. Latches, decision futures and synchronous UI waits release every
reentrant hold while waiting and restore them afterward. Copying several live
views under the adapter gate alone is insufficient: a mana task can otherwise
change a card between two audience projections. Other upstream hosts retain
their default behavior unless they opt in and instrument their waits.
That guarantee applies to one committed publication, not a batch of independent
network reads. Sequential responses can legitimately have different board
revisions. Transport convergence correlates the retained operation receipt and
checks each frame's facts without granting a new action or retrying the inverse.
Publication first revokes lost visibility for all seat audiences, then allocates
identities for their new snapshots and the spectator. A stale audience can revoke
only the identity generation it previously observed. This ordering also covers
rules rollback which restores a card to a hidden zone without a movement event;
later source catalogs and effect graphs must reference that same published
occurrence. Historical activity keeps its copied event-time identities.
Pending choices retain exact source views until that post-revocation projection
step. Source portraits, payment ownership, numeric context and allocation links
must use the same identity generation; capturing a portrait before publication
and computing its semantic reference afterward can produce an invalid frame.
Readonly event history can copy an already observed anchor for that exact view,
but cannot allocate or borrow an identity from another incarnation.
Activity visibility retains the exact tracked `CardView` and its generation per
physical key. A hidden historical portrait with an equal physical ID cannot
revoke the currently published view; actual concealment and rollback still do.
The visibility prepass may retain an existing display ID across an entitled
public-zone replacement only after consulting the actual current card. This
preserves hand-to-stack-to-battlefield tracking without making an old view
actionable or accepting a historical graph entity.
Finished tables may retain the last loser's actual registered-player rules zones.
Those exact final views remain readable display state, with no pending input or
action scope. They are distinct from a historical copy and from an active seat.
Before the outcome exists, a rules-required loss disclosure can also retain
eliminated-player portraits while a surviving viewer acknowledges the reveal.
Every card-state authority field uses the same exact current-occurrence boundary:
historical faces receive no prompt handle, selectable/highlighted flag or payment
certificate. Reading the original face does not reauthorize the departed card.
Absent card identities use empty strings; decoding never invents identifiers.
Operation entities canonicalize a rules card only when its game timestamp
matches the current incarnation, and semantic references reject historical view
objects. A retained portrait is not a current entity or a new opaque-ID allocation.
Play-access projection uses the exact audience publication's disclosed-card map,
including its existing visual identities. If a library search temporarily hides
another seat's top card, the same publication also suppresses that card's access
reference before allocating routes. The entitlement can return when that face is
published again; an independent visibility guess must not leave detached access.
Consuming a choice also ends its temporary hidden-card window in the resolving
receipt, before a queued rules callback removes temporary display permissions.
Persistent rules grants, such as looking at the library's top card, remain
readable; consumed card keys and selection flags no longer grant current offers.

Source native composition now owns an `AiTableHost` and a baseline
`CasualCommanderPolicy`. A private `IAutomatedSeatProvider` supplies separately
scoped bot knowledge and complete timing-legal source domains; remote players
and the renderer cannot access it. Normal authoritative input controllers execute
all bot choices, including manual producer and floating-pool payment. Forge's
strategic controller is never a fallback for that negotiated mode.

Attack scoring reads the current declaration as a group. A bounded, call-local
assessment derives nominal unblocked life damage already assigned to each player
before valuing another attacker. Its cached facts belong only to that immutable
owned frame; they retain no action keys or authority across observations.
Missing, blocked or unsupported contributions cannot create finishing credit.
The additional group-finishing value applies only to a newly crossed life
threshold; an already lethal group grants no extra group credit. This remains a
current public estimate, not a
prediction of hidden responses; current offered commands and existing resource,
defense and mechanical-work guards still control the actual proposal.

Optional attack comparison preserves work for candidates that can still beat
declaring no attack. After complete exchange and finishing estimates, the score
including its social adjustment is an upper bound before defensive retention:
that remaining refinement can only lower it. A nonpositive optional candidate
therefore needs no expensive retention search. Required declarations keep their
existing ranking. Skipping that search retains previously held defenders until
a fresh assessment replaces the old fact; it cannot free a reserved response or
its funding. The shared work limit remains unchanged. This pruning improves
coverage within that limit, without claiming an exhaustive or optimal search.

The optional host-only `IAutomatedPriorityContinuation` port represents only
observation acknowledgement, scoped response preparation, `NoResponse` consent and withdrawal. It cannot
carry gameplay, Quiet or finite-yield commands. The policy descriptor explicitly
opts into `NoResponse`; custom policies default to full control. `AiTableHost`
owns sequence fences and observed certificates per game, seat and provider epoch,
separately from policy decisions and gameplay receipts. A known retired control
requires fresh authority; an unknown affirmative receipt cannot authorize another
play. Reading and pacing gates still control progression. A provider without the
dedicated `automated-priority-continuation-v1` capability retains its ordinary
policy path; human continuation support alone does not imply bot support.
Policy proposals cannot grant either standing or finite consent. Existing trusted
finite-client adapters still use the scoped automated transport; policy intent
checks do not remove that transport capability from a different owner.
Accepted controls return closed consent receipts, retaining their actual provider
epoch, seat, input and publication metadata. An unchanged ACK can chain a grant,
and a held grant can chain a withdrawal, with at most three controls per observed
seat cycle. Each control rechecks pacing. These receipts cannot enter gameplay
scopes or policy observations; gameplay always needs a fresh owned rich read.
The adapter keeps a separate metadata cursor anchored to that rich observation;
late replies cannot replace a newer cursor or revive an advanced input.
Response preparation has a distinct `Prepared` receipt and the separate optional
`automated-priority-responses-v1` capability. An external controller initially
reports `Unknown`; requiring `Absent` before the operation which requests its
first scan would deadlock discovery. A paced owner therefore acknowledges its
observed delivery prefix, requests preparation for the exact current priority
input, then obtains a new owned rich observation. Preparation does not grant
passing, advance a sequence, queue a rules input or install a gameplay scope.
The host bounds attempts by the current decision/domain and public activity;
metadata-only revision changes do not request another expensive scan. Java
separately binds the actual input instance, sequence and source generation.
Only a later rich frame's authoritative `Absent` permits a new grant.
`Available`, incomplete/invalidated `Unknown` and unsupported providers retain
ordinary policy work. Reading a snapshot never requests preparation, and
ordinary human response scans remain independent of bot preparation.
Automated history reads have a separate registered audience lifetime, bound to
the actual process, table world, game and seat. A complete validated owned batch
reconciles those private leases atomically. A continuously present audience
keeps its lease through preparation, ACKs, consent changes and ordinary refreshes;
retiring a decision scope cannot remove permission to read its journal. History
captures that exact lease before its RPC and requires the same live lease after
the reply. Removing and later reintroducing the same game/seat cannot revive an
in-flight read from the retired audience. This read lease carries no action
domain, card handles or permission to answer a decision.
Actual world/process retirement, stop/leave, authoritative audience removal and
malformed or uncertain ownership retire read leases. A failed rejected table
replacement or concession does not itself retire the table. A superseded
decision read in the same healthy world can retire current command scopes while
preserving established audience ownership. Unknown audiences are never minted
from metadata receipts or unvalidated observations.
The optional `automated-priority-metadata-v1` capability makes that separation
explicit on the private process wire. `automatedPriorityControl` accepts only
the three closed continuation controls and, when separately negotiated, scoped
response preparation. Continuation controls return a versioned metadata receipt
from that action's exact committed audience publication. It carries no cards,
action domain, timer or provider epoch. Native code supplies its captured process
epoch and validates the closed receipt before reconciling consent. An unchanged
priority certificate needs an active player, positive turn and exact current
decision and priority owners. Older engines keep the existing rich
`automatedAction` response and full snapshot decoder. Neither receipt path can
install a policy observation or gameplay scope.
`IAutomatedSimulation` supports explicit all-bot tables with a separate public,
non-acting spectator. Live tables retain their human requirement. Forecasting,
deeper deck planning and human evaluation of the policy remain future work.
The source configured-simulation slice adds an optional capability and distinct
start method, reusing `MatchSetupSpecification` for four-seat free-for-all or
two-versus-two cooperative teams. Its immutable receipt contains the accepted
ordered deck plan and actual slot-to-player bindings. Java sets registered teams
before creating the game, then verifies the real registrations before launch.
Native code waits for the actual roster and checks those identities and teams;
it never derives player IDs from array order. The campaign validates every public
poll and every bot-owned batch before policy execution. Allies retain independent
hands, decks, mana and decision permissions. Qualification simulations have no
party, encounter journal or progression side effects. Legacy simulation start
and its bare spectator response remain compatible.

Campaign version-2 manifests distinguish source list hashes, the workshop's
existing semantic deck version, saved assignment tokens, configuration digests
and engine/resources/policy/harness provenance. Per-deck required mechanic
observations supplement global board witnesses. Missing or unobserved mechanics,
unfinished games and unbound resources do not certify a deck. The short CI prefix
keeps its existing budget; natural team games and human play review remain
separate evidence.
This builds on the action-execution migration rather
than reconstructing rules from card prose or exposing live Forge objects to a
nominally neutral policy.

The campaign's causal mechanic verifier is a bounded evidence consumer shared
with the actual-engine journey, not another rules adapter. Accepted source
commands anchor attempts; actual cost and resolution events establish payment
and effects. Trigger/replacement ancestry follows disclosed execution ParentId
links across separate budget roots. Duplicate observations, gaps, ambiguous
occurrences and redacted identities cannot create qualification credit. Its
immutable evidence never becomes a current command permission. Developmental
spell timing remains policy-owned in the existing turn planner and consumes only
the actor's accepted knowledge and current offered action domain.

The campaign's generic accepted-action evidence pass derives call-local execution
lookups from each owned frame: the first occurrence for an ID and the greatest
transition sequence for an ID. Candidate discovery still walks the original
occurrence order. Its existing budget-root association includes siblings; the
separate causal mechanic verifier continues to require disclosed parent ancestry.
Every action/event pair, source/controller check, terminal outcome and witness
limit remains in the evidence owner. The lookups end with that observation, so
later frames supply their own execution facts and outcomes.

The mixed-game test host owns a separate bounded progress ledger. It records
closed owner stages, observation attempts and superseded reads, without retaining
state graphs or command handles. Board-cohort capture, accepted input, fresh
authority and transport activity remain distinct evidence. Its active-run clock
stops before cleanup; aggregate stage maxima survive the bounded recent tail.
This ledger cannot issue commands, choose retries or alter release qualification.

The same verifier now consumes bounded owned-seat history for historic-cast
untaps and explicit colorless payment. It requires a fresh accepted cast,
disclosed execution ancestry, actual committed effects or spending, and an
independently published board cohort. Traxos credit requires its own resolved
trigger and actual tapped-to-untapped transition; subsequently countering the
historic spell does not undo that cast trigger. Explicit colorless credit requires
a reduced explicit `C` bill, an actual `C` spending receipt and a resolved spell;
colorless spent on a generic bill is insufficient. Cancelled or known-restored
payments and countered roots cannot earn that payment credit. Conflicting immutable records fail;
gaps and bounded retention loss revoke the incomplete evidence baseline.

The test host drains at most two ordinary history chunks per changed owned
publication, continuing a known backlog on later polls. The verifier retains at
most 1,024 records/4 MiB per audience. Archive completion alone cannot establish
the current board, and unknown spending stays distinct from known empty spending.

Backend failure is a table interruption, separate from a player's concession.
The provider revokes all seat inputs before terminalizing rules work and
releasing waits. It cannot start new reveal acknowledgements during abort or
publish a victory/defeat result for that failure; original errors stay private.

Queued match startup uses that same rules-state boundary. Closing the table or
ending the game revokes preparation that has not started. Zone preparation uses
each player's retained registration, rather than indexing a shrinking live seat
list against the original roster. A departure during a setup choice ends that
player's remaining setup work; it cannot repopulate their in-game zones or move
another seat's deck into their place. Their existing outside-game sideboard keeps
its actual identity. Unexpected setup faults still interrupt the table.

The private automated observation port reads under the same rules-state boundary,
without joining the UI queue. A nested choice can be published by a UI callback
which is waiting for its answer; queueing observation behind that callback would
prevent the bot from ever seeing it. Current input, proxy and publication-version
checks remain mandatory. Unpublished rules changes revoke the previous input
instead of pairing fresh actions with an older copied frame. Human source reads
retain their independent input-owner dispatch and exact revision fences.

The source AI semantics also retain finite operation graphs: sources, recipient
and target-group bindings, exact/unknown quantities, costs and branch links stay
distinct from strategic utility. `AiSemanticValidation` bounds the graph and
checks current audience references before evaluation. Mana output alternatives
preserve one-of colors versus simultaneous bundles. `Mana.Planning` owns the
bounded funding assignment and scoped resource validation shared by bots and
human presentation. Its witness tracks physical resources, including consuming
sources, instead of counting each alternative as independent mana.
`AiManaPlanner` maps current offered actions into that core;
`CasualActionAssessment` and the
public combat exchange estimate price supported consequences with bounded work.
Unknown adjusted costs, conditions and resource dependencies cannot become
fabricated legality. These components remain heuristic policy inputs, separate
from the authoritative rules provider and any future forward-model port.

Damage target comparisons prefer the complete operation graph. If an unrelated
unmodeled operation makes that estimate incomplete, a known active damage node
can supply an explicitly partial comparison using its per-recipient amount and
current target domain. It cannot bypass an unsupported graph or an exhausted
search. The legacy decision scalar may describe a distributed total and never
fills an unknown recipient amount. Unknown damage earns no full-body removal
value; card and player recipients retain the same bounded social preference.
Current toughness, marked damage and effective indestructible inform nominal
damage utility. Prevention, replacement and future responses remain unmodeled;
only later engine observations establish actual damage and departures.

Confirmation and mode selection consume that same bounded effect assessment.
A completed nonpositive consequence can decline an optional confirmation;
mandatory acknowledgments retain their own authority. Positive modeled modes
rank before unmodeled headline fallbacks. Physical source characteristics do not
become an outcome of every cast route: permanent outcomes price their body once.
Combat likewise distinguishes damage to a player from damage to a planeswalker
and retains staged single-blocker trample in nominal incoming damage. Missing
multi-blocker knowledge remains unknown. Explicit confirmation branches,
composed mode-bundle utility and quantified counter-cost commitment remain
separate follow-up boundaries, not assumed consequences of these estimates.

Joint combat repair belongs to the rules provider. Optional `Combat.BlockRepair`
is a certified complete subset of this defender's current assignments, produced
by bounded removal search against the real validator on detached assignment
maps. Null is unknown; an empty array is a certified own clear. Shared contract
validation runs at decoding and AI admission; the witness grants no new command
authority. Policy reconciliation uses fresh offered block toggles and the same
stable combat episode, then completes a valid declaration after accepted repair.
It does not infer constraints from warning text or claim a complete block solver.

Numeric announcements retain the exact callback's source and declared cost.
Their private facts are captured once for each audience publication, after
visibility reconciliation, and committed with the exact pending dialog, board
cohort and source version. Observation reads the frozen capture rather than
querying live abilities or funding again. A newer reentrant publication replaces
the capture without letting the older query overwrite it. Unavailable metadata
remains a valid null projection, distinct from a missing or stale capture.
These synchronous dialogs can occur inside a queued action; they do not inherit
target-input queue checks. The current dialog and its declared number range
remain response authority, independently of the read-only funding estimate.
`NumericDecision` distinguishes announcing X from an unrelated number. Its
`ManaFundingContext` contains read-only physical resources and production
alternatives, without action keys. The same assignment core evaluates those
facts without constructing a pretend priority input or granting activation
permission. The current Forge projection covers a partial own-battlefield and
unrestricted-pool subset: a usable subset can witness nominal funding, but its
absence cannot prove an overall shortfall. The actual payment remains authority.
The owning human number prompt can carry the same captured `NumericDecision` as
optional `NumberPayload.ManaInvestment`. Legacy providers and ordinary integer
dialogs leave it absent. Validation binds it to the current disclosed source,
viewer-owned resources and actual pool, rejecting action handles. No additional
live rules query or command is introduced by rendering this context.

`ManaMaximumPlanner` uses the existing bounded assignment core to estimate total
available mana and affordable X. It counts alternatives once per physical source,
includes floating mana, reserves a tapped initiating source, and expands every X
while retaining fixed generic and colored requirements through the shared
`ManaInvestmentBill`. The AI uses that same bill expansion. Unknown dependencies,
partial funding, nominal costs and exhausted work bounds cannot certify a maximum.
The UI marks incomplete totals with `+` and nominal X results as estimated. It
memoizes by the immutable funding/numeric objects and number range, so a resource
refresh updates the caption without replacing the same dialog's typed draft.
Regular cost previews and payments use the same total beside their existing bill;
if space is insufficient, the normal bill and controls retain precedence.

An optional cast or activation with unknown affordability requires a funded
nominal witness before this baseline policy commits. Current rules-certified
payability remains a separate fact. The prospective action and later numeric
announcement use the same resource projection, avoiding a commitment which the
numeric planner then cannot support. Unsupported costs remain unknown rather
than being silently treated as free.

Forge's internal `ManaPool.quoteFixedPayment` is a separate, bounded read query
for an already fixed bill and already floating mana. It copies the conversion
matrix behind `ManaPaymentMatrix` and walks a detached bill and unit inventory
using the actual payment weighting. It never borrows or refunds live units,
invokes a controller to break a tie, activates a producer or rewrites the paying
ability. A complete witness is `PAYABLE`; every inconclusive result is `UNKNOWN`.
Unsupported restrictions, unresolved X, hybrid/snow costs and oversized inputs
cannot become a negative payability claim. A partial residual describes one
greedy allocation, not proof that another allocation cannot pay. This internal
witness supplies no command handle or additional client protocol.

The fixed-bill manual-route fallback uses that query instead of borrowing pool
mana. Mandatory payment inputs use its complete positive witness, retaining the
ordinary rules check for every unknown result so an inconclusive quote cannot
enable cancellation of a required payment. This is a focused migration: the
primary `ComputerUtilMana` planner still mutates temporary live payment state,
and its existing `test=true` borrowing contract remains unchanged. Controller
swaps, cost calculation and manual-producer discovery are not certified pure.
The bulk planner must therefore remain deferred during a manual Undo window.

`forge-game/ManaSourceFacts` owns the bounded current counter amount and stable
tap-source facts shared by `ComputerUtilMana` and the API's
`ManaProductionProjection`. A known zero differs from unknown. These reads do
not evaluate the general amount DSL, resolve an ability or grant permission to
pay. Counter-changing costs, coupled effects, restrictions and ambient mana/tap
interactions retain the conservative fallback.

After legacy source and mode ordering, `ComputerUtilMana` copies supported
tap-only output quantities once and stably reorders eligible positions on the
same physical source by greater output. Equal quantities retain the prior color
preference; complex modes keep their positions. This avoids a mixed-domain
comparator cycle and leaves different sources and live bill legality with their
existing owners. `OptionalManaPayment` uses greater output only to break a tie
between stable routes that reduce the current bill equally. Its actual remaining
bill still takes precedence, including explicit colorless requirements and the
single-color nature of an `Any` output.

Human source catalogs carry a smaller `ManaCostPreview`, not the bot's private
action semantics. It contains nominal costs, cost knowledge and read-only funding
facts bound to the observed source-query revision. Payment publications separately
carry the current unpaid bill, actual payer, bounded funding facts and usable
floating-pool colors. These are refreshed at the input-owner publication boundary,
so a paid symbol disappears with the source's authoritative tap and pool change.
The public unpaid bill counts distinct mana shards, allowing large generic or
colored multiplicities to remain exact without allocating a symbol per unit.
The display reads those counts directly; bounded planning can remain unknown for
a very large bill while normal manual payment continues.
The actual payer may differ from the viewing decision owner; resource scope does
not grant another seat command authority. A missing field from an older provider
remains unknown.

Intermediate nonmana selections can carry `CostPaymentFunding` from their
still-owned parent payment. It retains only the current payer/source, remaining
adjusted costs, the exact current part index and bounded read-only funding facts.
The index distinguishes the selected part from another unpaid source tap;
absence retains unknown semantics. The policy uses the shared
assignment planner after excluding a proposed consumed resource and already
selected resources, preferring a candidate which preserves funding. An old
action offer or remembered portrait cannot establish this context; absent or
unsupported facts retain the ordinary unknown fallback.

Tap cost feasibility, offered selections and execution share current physical
eligibility in the rules engine. Execution validates the entire selection before
mutation and rechecks a source tap after earlier costs. The active remaining
payment owns source reservations; paid parts release them and a pending untap
leaves ordering open. A replacement of a legal cost action can still count as
payment under [Comprehensive Rules 118.11](https://media.wizards.com/2026/downloads/MagicCompRules%2020260925.txt).
Cost-part ordering carries an explicit purpose and the current engine default
permutation. The policy preserves that order rather than applying card-value
ranking, which could sacrifice a source before its own tap cost. These indices
only answer the current ordered prompt; they grant no action or payment rights.

`Mana.Game` uses the shared planner to suggest specific physical sources alongside
the inspected card's mana symbols. Its witness cannot create an action handle,
tap a source, prove adjusted affordability or disable manual play. The existing
source, pool and Auto-pay commands retain their own current permissions. This
keeps human previews, AI strategy and the rules provider behind distinct boundaries.

A funding witness also retains its chosen production bundle at execution.
`UseOfferedAction.ManaOutput` is optional, closed data checked against a Known,
finite alternative of that exact current mana action before any tap or input
mutation and again on queued execution. The Java projection retains the matching
per-mana-part choices. It cannot grant a producer, combine alternatives or invent
mana. Human source use without an output intent opens the actual color choice,
including a two-color source, rather than silently selecting the first needed
color. A nested color choice carries read-only `ManaColorPaymentContext` from
its still-owned parent: actual payer, exact remaining counted bill and original
paying card. The ordinary decision source remains the producer. Only the child's
offered color indices are executable; this context grants no parent Pay, Cancel,
source activation or pool-spending command and expires with that choice.

Mana contribution selections carry optional `ManaReductionProgress` on the
current `EntitySelectionPayload`. Its counted remaining bill is shared by player
presentation and policy: absence is unknown, while an explicit empty bill means
the contribution goal is covered. It does not enable Done or authorize a card.
Convoke and improvise eligibility comes from the actual input probing a defensive
copy of its remaining bill with current card colors; already selected cards stay
available for undo. A generic contribution uses `{1}`, distinct from producing or
paying exact `{C}`. Nested color choices retain the same owning bill and spell.
The AI's episode token follows the actual input through refreshed scopes and its
nested choice, so reissued decision IDs cannot reset the causal work allowance.

Pending stack operations use the same neutral operation grammar as prospective
actions, but contain committed targets/modes rather than candidate alternatives.
An opaque stack occurrence ID distinguishes copies independently of their source
card. `Mana.Contracts.ActionOperationValidation` validates both adapter and policy
inputs; unknown effects remain unknown. The engine describes mechanics, the policy
estimates consequences, and neither estimate grants a command.

For an optional non-cost recipient selection, legal completion supplies a valid
subset. Unknown effect direction cannot justify adding another card or player
through a seeded tie or social preference; a positive typed target estimate can.
Required additions keep their bounded legal fallback, and known productive
optional additions remain available. A counter type alone does not describe a
coupled transfer's donor budget, recipients or quantities. Unsupported transfer
facts stay unknown rather than being projected as free counter creation.

`AiSeatSession` also owns immutable versioned `AiTurnPlan` memory. Policies propose
transitions alongside current answers; only accepted, still-valid submissions can
retain them. Observed resource loss or turn changes invalidate memory and prevent
late receipts from reviving it. Reservation identities and nominal bills are
preferences, never historical action handles. New reservations must originate in
the current offered semantic catalog; unchanged valid reservations can cross a
payment or combat input where that route is not currently offered. The bounded
planner and payment policy share `AiManaPlanner`, so a preservation claim has both
a joint bill assignment and an intact witness rather than two independent
affordability guesses. See [AI intent and limits](Mana-Table-AI.md#pending-effects-and-session-owned-intent).

Committed damage and resolving battlefield departures also have a separate
`AiSeatHistory.ImpactEvents` channel. It uses the same configured capacity as the
diagnostic event ring, independently, so a draw/counter burst cannot erase recent
social evidence. Both channels admit each observed event once and retain copied
event-time attribution; neither infers an actor from current card control or
treats an accepted command as a resolved result. Actual newer impacts can evict
older impacts at the bound. The policy's existing two-round aging and utility
remain unchanged. Private replay validates this channel's bounds, event order,
known players and chronology; older captures without it use their original
event history, without inventing evidence already lost from that capture.

`AiDecisionReplayCase` captures one seat's authorized knowledge, plan/version and evaluation
allowance. Offline `AiDecisionReplay` reuses the scoped session and exact policy
seed without receiving an engine connection. Campaign traces and replay cases
remain private; repeating an individual proposal is not an execution receipt or
a claim of deterministic rules-game replay. The AI change remains draft while
policy quality and campaign evidence are developed, even if CI is green.

## Rules-provider boundary

Forge is the installed rules provider; replacing it later must not require a new
renderer, interaction policy or multiplayer client. The shipping `Mana.Table`
executable owns provider construction, startup and disposal. `Mana.Game` contains
the application and window and cannot reference `Mana.Forge` or the executable,
directly or transitively. A build target checks resolved dependencies, and native
checks inspect emitted assemblies. `TableServices` supplies separate catalog,
table-setup and match ports plus explicitly named optional services. Gameplay
never receives `ICardEngine` or discovers capabilities through provider casts.

The window supplies foreground ownership alongside raw device samples.
`TableApplication` admits all physical input through one local gate before
dispatching clicks, shortcuts, text or an unfinished released-card intent. Losing
focus cancels captures; returning consumes a neutral device sample before fresh
gestures can act. Cursor updates and the window's fullscreen shortcut obey that
same admission. Network observation, committed commands and explicitly enabled
automatic progression retain their separate lifecycle while the window is inactive.

Priority notification is separate presentation state: current authorized human
priority, local control policy and a bounded attention cohort determine a quiet
cue. It never dispatches an action. Its temporary match-local mute, grace and
cooldown do not alter global sound preferences, Auto or rules timing; background
audio does not bypass physical-input admission.

**Source candidate:** `Mana.Audio` owns the device-independent audio boundary.
One immutable `AudioMix` contains master and Effects, Notifications and Music
levels, each with an independent retained volume and mute. `AudioMixer` applies
master × bus × authored cue gain once, including to voices already playing.
Gameplay cues route to Effects; the quiet priority cue routes to Notifications.
Music is a reserved route, not a music transport or playlist implementation.
The mixer owns voice lifetime and reaps completed one-shots. `IAudioOutput`
creates an `IAudioVoice`; the renderer's MonoGame adapter owns decoded assets and
reports unavailable hardware or voice capacity without affecting the match.
`TableApplication` creates the mixer after the window attaches its output and
disposes voices before `TableAssets` disposes the device resources. There is no
parallel fire-and-forget callback or process-global volume setting.

`PlayPreferences.Audio` persists this mix in `play-preferences.json`. Loading a
legacy file without `Audio` migrates `Sounds=false` to master mute; new saves
write only the mix. Missing channels default to full volume; levels normalize
to 0–1. Mute preserves all volumes. The current Settings surface exposes master
volume only; future channel controls can edit the same model. A captured slider
previews live and saves on release, close, focus loss or shutdown. Its local
settings scope survives a new engine decision but cannot submit one. Audio
preferences do not change passing policy or cancel a bounded continuation.
Priority reminder admission uses effective Notifications gain, so 0% consumes a
suppressed reminder and raising volume cannot replay it later. Temporary bell
mute remains separate, match-local notification policy.

`IMatchConnection` publishes deeply immutable `GameSnapshot` values and accepts a
closed family of semantic `GameCommand` variants. Arrays and dictionaries in the
entire match graph, including nested decision previews and event causes, use
standard immutable collections. A provider's construction buffers and a
consumer's inspection cannot rewrite a published revision. New observations may
share unchanged values while preserving the preceding frame for transitions.

The same ownership rule applies to catalog, deck, workshop, analysis, pregame
and conversation services. Their results and collection-valued requests use
`ImmutableArray` and `ImmutableDictionary` throughout the nested graph, including
roles, printings, recommendations, test hands and lobby seats. Providers freeze
construction buffers at their boundary; the application retains accepted values
without copying the graph each frame. A new revision replaces a value rather
than editing a previously published document. Immutable values do not grant
authority: document/revision, metadata/fingerprint, table and prompt admission
checks still determine whether a result or command is current.

Commands carry only their variant's required payload: keeping an opening hand,
paying mana and passing priority are different types. Combat pair commands
explicitly describe toggles. `GameCommandPermissions` checks current scope,
semantic task, disclosed candidates and supplied constraints before dispatch;
the provider remains authoritative and revalidates at execution. `Mana.Forge`
alone translates these meanings into its private wire actions. There is no
public nullable reply bag. This does not provide live engine migration or an
installed second rules engine.

An attacker can remain in combat after its defending permanent leaves. The
neutral `Attack.HasDefender` fact separates that state from a live target and
from the legacy omitted `Defender` player fallback. Explicit absence preserves
the attacker, defending-player relation and blocker links, while granting no
target identity or command. Providers discard internal placeholder entities;
the decoder still rejects malformed real targets and contradictory presence
facts. Presentation and AI must not turn an absent defender into a player attack.

Optional table timing has a separate `ITableTempo` port and closed neutral
settings/clock states in `Mana.Contracts`. Lobby policy, Ready consent and
monotonic expiry belong to the host. `DecisionTempo` owns budgets without rules
objects or transport dependencies; `MatchTable` owns its scheduler/lifetime, and
`MatchSession` binds actual input episodes to normal scoped passes/concessions.
Accepted-action processing pauses the clock; a refreshed input scope does not
create a new budget for the same underlying choice. Presentation acknowledgements
have bounded authority to start the current seat's clock, never to reset it.
`Mana.Game` waits for artwork/motion before acknowledging and interpolates portrait
paint only. Clock observations neither advance the board revision nor replace
the match command family. A renderer reaching zero cannot play a card or pass.

Replacing a provider also requires resolving deck contents and printings into
that provider's catalog. Catalog identifiers, match occurrences and current
action handles are different identities; copying opaque saved/provider IDs is
not a migration strategy. Match handles expire at their declared scope and are
never cross-provider replay commands.

| Layer | Owns |
| --- | --- |
| Rules provider and adapter | Legal actions, decision constraints, costs, targets, resolution, effective state, event-time results and viewer filtering. `forge-api` and `Mana.Forge` translate Forge into the shared contracts. |
| `Mana.Contracts` and `Mana.Client` | Provider-neutral state, scoped actions/decisions, command scheduling, observation ordering and stale-result rejection. Opaque handles grant only their declared current authority. |
| `Mana.Runtime` | Shared gameplay exchange ownership, bounded provider waits, acknowledgement/uncertainty retention, observation validation and terminal publication/retirement. References only `Mana.Contracts`. |
| `Mana.Planning` | Bounded read-only mana assignment and resource-scope validation shared by policy and presentation; no action execution or rules legality. |
| `Mana.Magic`, `Mana.Game` and `Mana.Renderer` | Magic presentation language, local inspection/focus, gestures, grouping, layout and visual timing. These layers consume permissions; they do not establish rules legality. |
| `Mana.Table` | Shipping composition, provider lifetime, installation health and update bootstrap. |

`Decision` carries an opaque answer scope, shared source context and one typed
`DecisionPayload`. The Java provider classifies its actual input once; the native
adapter constructs the corresponding payload. Unknown or contradictory tasks
fail explicitly. Forge input-class names and context remain private diagnostics
and never become shared decision types. A provider supplies explicit candidates,
limits and permissions rather than asking the client to recognize card names or
reconstruct a rule from prose.

The current source-action slice moves asynchronous catalog reads into
`Mana.Client.ClientSession.SourceActions`: it coalesces source changes, publishes explicit
loading/ready/unsupported/stale/failed states, freezes accepted catalogs and checks
game, decision, revision, viewer and source context before creating a command for a
catalog member. The UI supplies its currently inspected source; the client session
owns the catalog lifetime and independently checks membership, revision, viewer
and current physical disclosure at submission. Accepting a changed/revoked frame,
resetting or closing revokes that authority. The adapter revalidates every command.
Timeout ends the client's wait, not the underlying provider operation; late
completions are discarded. Query capability does not determine whether a card
can be inspected. Current disclosed locations include a revealed library top;
an embedded historical decision face cannot retain action authority after the
occurrence disappears. Cross-zone play gestures use a current offered cast/play
action rather than a UI list of permitted zones. Hand-placement and Auto still
consume their separate explicit provider permissions.

Cost-selection inputs must publish the actual current selectable candidates,
not only provide an engine-side activation callback. Missing publication caused
Loch Mare's removable counter source to arrive as read-only after mana payment.
`InputSelectManyBase` now requires a candidate provider and owns publication and
cleanup once for all its concrete inputs, including counter costs and
Convoke/Improvise/Waterbend. The native app continues to
treat undeclared objects as read-only. Forced fixed-source/unique-counter-type
payments are simplified inside the engine cost owner; native code never guesses
a cost source or bypasses a real choice from formatted text.
Legacy battlefield-focus tiles likewise preserve explicit interaction intent:
a current required candidate gets `UseCard`; ordinary inspection keeps
`ReadFocusedCard`. Reading is not silently turned into a command.

Source-action descriptions can include a visible linked `Card` and its `Zone`.
The face is reading material, not a second action handle. The current use is a
prepared permanent's spell copy in exile: the client submits the original
source key and offered action ID. Forge validates the exact source, linked spell,
timestamps, locations, permission and current input again before selecting the
real spell ability. The prepared designation is an independent public status;
it remains visible when casting is unavailable. A copied spell's artwork uses
its actual face, never incompatible printing metadata inherited from its source.

`CardViews.InZones` enumerates current player-zone occurrences with their owner
and zone, including a disclosed top and masked card envelopes. Occurrence-ID
lookup and current action-key lookup are separate queries. Source authorization,
reader reconciliation and ability placement share this traversal; historical
stack and decision faces remain explicit reference views. They cannot restore a
departed source's action authority. Display reconciliation keeps a current masked
face rather than falling back to an older revealed report. None of these queries
cache a previous snapshot or match a printed name.

Forge internally distinguishes Undo, pass turn and no priority alternative.
Gameplay Undo is currently disabled: the Java adapter rejects both its named
command and generic priority Cancel, and native permission checks reject the
retained legacy command even if an older provider advertises it. Pass-turn
commands never emulate Forge's overloaded Cancel button. The Java adapter
validates current meaning both before queueing and on the input thread. Ordinary
priority passing also invokes the explicit pass operation, independently of a
Forge yield-suggestion button. The private IPC uses version 3 and includes the
required `semantic-priority-actions` capability; new clients reject older jars.
An `expectedTask` discriminator prevents a typed answer being interpreted as a
different task by the private wire's generic confirmation operation. Persisted
decks and profiles do not change.

Keep three kinds of data separate. **Current state** describes the viewer's
authorized present board, effective P/T, resources and mechanics. **Event-time
facts** describe what actually changed, with event identity, affected occurrences
and a reported cause when available; they must not be reconstructed by looking up
an object's later state. Pending base damage remains distinct from actual damage
after prevention or replacement. **Presentation state** describes hover, focus,
travel, receipts and timing. It cannot mutate the board, grant a target or delay
the authority's next state. All three obey current visibility: historical facts,
cached readers, art preloading and debug output cannot restore a face or private
choice the viewer is no longer entitled to inspect.

Payment discovery must preserve uncertainty. The bounded `AvailableActions`
scan distinguishes a planned payment, an unavailable payment and a relevant
manual route outside the AI planner's supported operations. The latter keeps
the card discoverable and leaves the scan incomplete, so it cannot authorize
automatic passing. It is not a proof that every cost can be paid. Manual routes
are discovered once per scan, only after a failed plan; floating-mana probes
refund partial test payments. Actual source actions, costs, recipients and
spending restrictions still execute through the current engine input. Victory
Chimes' choose-player-before-mana chain is the real regression: a deliberate AI
planner exclusion had incorrectly hidden a human payment route.

**Source candidate:** a positive card availability cue consumes separate cached
funding evidence from that same scan. Conservative actionable-card fallback and
timing-legal source offers continue to support inspection and manual attempts;
neither establishes affordability. An assessed route with its original rules
generation and still-owned priority input can publish private `playAffordability`
as `Payable`. Unlike complete absence evidence for Auto, a positive witness may
remain useful while an unrelated remainder is incomplete; fallback or manual
cards without that witness stay unknown. Native `CardAffordability` reads the
current physical occurrence and
requires that positive fact for priority play-card paint. Unknown, old-provider
or retired evidence stays unlit; choice, combat and payment selection retain their
own cues. The fact remains outside shared public characteristics and history.
Card-level funding describes at least one route and must not be copied onto an
unassessed face or alternative cost. No renderer cost arithmetic, new planner or
per-card query loop supplies this cue.

Quiet consent compares a closed immutable public-card value at both initial
capture and card-refresh callbacks. Its physical fields come from
`PublicCardCharacteristics`, with explicit public occurrence, relationship,
alternate-face and printing descriptors. Private input metadata cannot enter
that value through later portrait enrichment. Public mechanic keys and real
transient changes remain meaningful; a refresh that only changes funding
knowledge does not revoke the original quiet permission.

Stack entries now carry `StackActionKind` from the actual owned ability: spell,
activation, trigger or an otherwise unclassified ability. Native `Ability` is
derived from that closed kind. The private version-2 wire adds `kind`; older jars
remain conservatively unclassified for abilities, and contradictory explicit
classifications fail at decoding. This is additive wire data, not a new action
capability or persisted-deck migration. It does not yet join the independent
execution identities described below.

Accepted new stack occurrence IDs and exact event-time `ActivityEntry.StackId`
links drive an ordered, noninteractive announcement queue and source emphasis.
The queue retains public identity/text only, never card faces, answer keys or
actionable historical snapshots. Joining does not replay retained history;
unchanged polling does not restart a beat. A bounded backlog or missing history
is reported as incomplete rather than pretending every action was observed.
Current required decisions remain live and take foreground immediately. Hovering
the pending effect reads the chosen spell/ability with source artwork, complete text
and current source statistics/counters. Hovering its source or targets retains
their separate full-card inspection. Readers resolve current stack membership
each frame and disappear when that occurrence leaves. Emphasis gates local Auto
and the existing bounded presentation acknowledgement; it cannot reset a host
decision clock. Reading pauses local automatic interaction while the host's
thinking/grace clock continues to run and enforce its configured expiry policy.

Shipping composition also injects `IAiHostPacing` into `AiTableHost`. The host
projects `AiTableProgress` (game/seat, turn, active seat, stack IDs and latest
public action ID) for every observed bot before checking readiness. No private
faces, offers or policy proposals cross that port. The timed implementation
tracks each viewer's feed separately: activity sequences are audience-local and
must not reset another seat's timer. Waiting withholds a command and re-observes
on the next step; it never retains an answer across the beat. Headless campaigns
use the fast default without this presentation cadence. A local client's Auto
pause alone cannot govern AI progression or actions inside one rules execution.

The [priority continuation contract](Mana-Table-Priority-Continuation.md)
describes the implemented source candidate for server-owned ordinary Auto,
explicit Quiet and finite consent. `IMatchConnection.SupportsPriorityContinuation`
defaults false. Forge enables the new path only with negotiated
`priority-continuation-v1` and the actual host's private frame; older remote
hosts retain the client runner. Current controller scans expose closed
`Absent`/`Available`/`Unknown` response evidence. One existing server dispatcher
owns the real priority operations, with input/resource/scan leases rechecked
at execution and mutually exclusive finite/standing consent.

Native grants and prompt-free sequence-fenced withdrawals use the existing
closed `GameCommand` lane. `ClientSession` coalesces desired intent, retains
negative authority across reset/close/handoff, and never falls back to a local
Auto worker while server ownership is pending or uncertain. Ordinary required
answers may retain NoResponse consent; Take control, reading, manual mana and
recovery withdraw it. Quiet never refreshes its original token automatically.

Accepted-frame `PriorityObservationState` and prompt-free
`AcknowledgePriorityObservation` provide bounded publication credit. Every active
human registers; then at most 64 meaningful public events may lead an observer.
Audience-safe activity retention is bounded at 4,096 and overflow holds Auto.
The native owner registers once and coalesces after 16 events or a server hold,
gated by the actual game's presentation readiness. One optional metadata task
does not set user-action Busy/Polling, consume inputs, reset clocks or create
history/undo intent; stale results still obey the replica epoch and audience.
The provider's decoded cache cannot mint this accepted-frame credit.
Observation consumption follows the audience connection, independently of actor
eligibility. An eliminated player who continues watching still acknowledges
presented history so its delivery journal can release that prefix. Registered
bot readers do the same after any outstanding consent is withdrawn and a fresh
observation is accepted. Loss never permits another grant, policy answer or
rules command. Closed/retired worlds, replay readers, unconsumed presentation
and unpublished prefixes retain their existing refusal boundaries.

`ClientSessionAuthority.ObserveOnly` is an explicit read-only composition for
recorded projection replay. All immutable-frame validators remain active, while
manual/automatic commands, source-action reads, server ACKs and orphan-grant
cleanup are disabled. Recorded grant fields remain intact. This source slice's
release and exact-candidate human review are separate pending gates.

`AiResolutionProgress` adds read-only public occurrence evidence to that cadence
port. `TimedAiHostPacing` can retain the initial 2.4-second announcement beat for
at most 256 originally observed queue members when typed `StackRepetition`
identifies repeated triggers. Only ordered surviving members and their actual
public execution progress can share the elapsed beat. Current controller,
source, targets, action/owned-choice fences and phase must remain unchanged;
ancestry requires explicit parent links. A new response, unrelated public event,
unknown ancestry, unsupported input or ordinary nonrepeated resolution starts
the ordinary beat. The bounded cohort retains immutable parent/root evidence
already disclosed for its original members when old public events leave the
retained tail. A contradictory newly disclosed parent/root stops it; newly
arrived children still require their current explicit public parent chain.
Private preparation, faces, names, offers and proposed answers
are excluded from this projection. Legacy/missing evidence keeps ordinary timing.
This is host cadence, not a bot strategy, human consent or server grant: every
automated input still receives a fresh observation and policy evaluation.
The background loop separately distinguishes an accepted submission that needs
a fresh observation from a cycle with no current work. Acceptance skips the
40 ms idle backoff before that read; it proves no input consumption or resolved
effect. Same-board resolving, unchanged authority and presentation holds keep
the backoff, and rejection or failure overrides another seat's refresh hint.
An already-bound game can also request one fresh read when a living privately
owned view observes public board progress, including while humans remain. This
requires at least two living players, one living private owner, identical
complete player-ID/elimination rosters across the views and retained game
binding, monotonic per-seat revision/board watermarks, and pacing readiness
before and after the step. Private ownership comes only from the host port;
player names cannot establish it. Every previously certified living owner must
remain present. A missing private view is allowed only when the complete public
roster proves that owner eliminated. New owners require a baseline. Incomplete
or inconsistent batches retain the ownership certificate and scalar high-waters;
lower restored boards cannot invent progress, and a complete catch-up baseline
precedes the next hint. Command/session retirement remains independent. Initial,
retired, regressed, metadata-only and unchanged scopes keep ordinary backoff.
The initial private port cannot prove an unseen owner's existence. Retained
read state is bounded by the game roster and cleared with game/whole-scope
retirement and disposal. Staggered owned rows may advance independently; this
is at most one hint per eligible advanced batch, not one per global board.
This scheduling hint neither reuses a batch nor supplies an answer, observation
credit, accepted receipt, rules consequence or renewed decision allowance.
The existing operation clock schedules the idle wait; announcement pacing and
all current actor, offer and command permissions remain separate gates.

The separate manual all-AI campaign has no background host timer or configured
presentation pacing. Its test-driver wait follows the existing independent
spectator checks and natural/turn/time stop checks. A small per-Match helper may
cooperatively yield after validated strict public board progress, while its
original one-millisecond timer remains for baseline, idle, metadata-only,
foreign or invalid input. Bound game/roster and scalar revision, board and
restoration high-waters prevent rollback from manufacturing progress; recovery
first requires a complete baseline. This helper never inspects private scopes
or changes a command, provider call, policy allowance, consent or grade. It
records only aggregate wait counts/elapsed ticks through the existing result
writer. Await elapsed includes continuation scheduling and supplies no CPU or
historical throughput claim.

The source implementation after 0.2.292 separates announcement timing from
cohort validity. With complete typed public progress, a phase, action-version or
owned-choice-version change alone ends a captured cohort without restarting its
reading pause. It cannot recapture the same queue on the next unchanged poll.
This lets ordinary mana taps and private required cost steps proceed through
fresh inputs without inserting a full pause at each step. Public stack members,
targets, executions, outcomes and activity remain announcement evidence; visible
consequences of a mana ability still receive the ordinary beat. An existing beat
keeps its remaining duration, and missing or invalid evidence stays conservative.
The shipping 2.4-second duration and rules/command permissions are unchanged.

`IAiHostDiagnostics` is a separate host-only failure sink. Shipping composition
retains original exception chains in `diagnostics/ai-host.log`; the provider
quarantines the last decoded private bot batch and any rejected wire batch in
distinct failure-only files. Those files have no replay/action authority and
may contain private hands. Stable reason codes alone cross the public fault
port. Storage failure cannot prevent fail-closed automation shutdown. The
historical `provider-failed` report without its original exception cannot by
itself establish a rules, strategy or wire-decoding cause.
Campaign public-invariant validation separately retains its exact first rejected
decoded batch before throwing. It does not relabel the last valid batch as the
failure, invent other audiences or replace the original exception with a storage
error. Later evidence-inbox operations preserve that original validation stack.

A real mixed-deck investigation reproduced a different boundary outcome:
`automatedState` can lose its owned input during source discovery. The adapter
maps only that method's typed `observation-superseded` result to
`EngineObservationSupersededException`, clears cached source scopes, and returns
no frame. `AiTableHost` discards that read and obtains a complete fresh batch on
its next ordinary tick. It never retries a command or treats matching prose as
recoverable. A stale signal during execution remains an unknown receipt and
fails closed. This preserves the distinction between superseded observations,
rejected commands, lost receipts and fatal provider defects.

An ordinary `ClientSession` background poll makes the same narrow distinction:
typed supersession from its discovery read publishes nothing and retires that
poll. The current replica and its synchronization timestamp remain unchanged;
the next ordinary poll can discover fresh authority. A command or post-command
readback still uses the normal uncertain-receipt failure path. Catching a safe
read at this owner must not turn a possibly executed command into a retry.

Before a poll worker invokes match observation, it rechecks its captured session
epoch, bootstrap audience and lobby owner under the same session gate used by
command admission. This check follows the optional awaited lobby discovery and
also covers a late-starting poll without lobby discovery. The shipping Forge
adapter captures its provider read lease synchronously during that invocation;
the returned task is awaited outside the session gate. Thus an obsolete worker
cannot acquire a post-command Forge lease and race the actual command readback.
Already-invoked reads retain their existing provider and publication fences.
This adds no observation retry, command replay or timeout extension. It does not
impose synchronous lease capture on arbitrary `IMatchConnection` implementations:
a wrapper that delays its underlying invocation must preserve its own ownership.
`BindLobby` remains an owner-thread operation with the existing reply-side owner
reference check; this gate is not a general concurrent lobby-writer contract.

The Forge provider also fences its own command-authority cache. An ordinary or
owned read captures its audience, command-admission sequence and observed anchor
as one immutable lease. Validated command mapping advances that sequence under
the same gate. An earlier read can no longer replace or clear authority after
that admission, including when its reply is null or malformed. Current reads
retain the revision and world/audience guards. This protects provider admission
independently of the client's callback epoch and does not retry commands or
substitute a cached rich view for an ordinary observation.
Superseded-observation diagnostics can retain a closed reason and numeric
lease/revision facts. Their ordinary message stays generic; private logs receive
no raw response, card, player, game, decision or command identifiers from these
facts. The parameterless exception constructor remains available to older callers.

The session's operation lane reserves both the wire exchange and its posted
owner-side application. A background reading acknowledgement uses that same
lane while staying visually quiet. One explicit foreground request can wait
behind it, with pending/busy feedback; it acquires a new command epoch only
when the prior owner has applied its result and released the reservation.
The queued request must still match its current audience, decision and source
authority before transport. Failed acknowledgements and lifecycle retirement
decline unsent work without replay. A retired queued connection request also
finishes its loading activity with a certain local rejection and completion;
notifications run outside the observation gate while their terminal owner still
prevents reentrant admission. Ordinary discovery polls remain independent
readers. Closing includes the acknowledgement's active wire task when waiting
to withdraw existing consent; retiring callbacks alone does not certify that
the provider worker has finished.
Completion distinguishes immutable returned observations from current-only
bookkeeping. A command receipt still reaches normal admission with its original
operation context after retirement, producing a redacted discarded-publication
fact. Revocation, acknowledgement and other scoped effects run only for their
current owner. Recording a returned receipt does not grant it authority to
replace the current replica.

External decision enrichment uses `ClientSession.ReadCurrentDecisionAsync` rather
than treating `Busy == false` as a settled connection. The session admits the
read only after active, queued and retiring operations and negative consent have
settled, immediately invokes the supplied discovery port, and validates ownership
after completion. Callers cannot separate capture from invocation. Closed
Deferred, Retired and Current results distinguish work not started, obsolete work
and a validated result. Bare discovery supersession retains its original typed
cause; provider faults and uncertain command failures remain errors.
Retired means the captured context is no longer current; it does not certify
session health. The scripted owner checks recovery before interpreting a result.

The result's opaque witness captures the session's epoch, accepted-publication
version, successful-operation generation and exact immutable ordinary frame.
Polled sessions apply queued completions before validating the read; external
delivery retains its existing pump boundary. A quiet operation cannot revive an
old witness by finishing without accepting a frame. The witness grants no action
permission or transport reservation. Foreground work and ordinary polling keep
their existing admission rules; callers still validate the returned payload and
recheck current ownership after subsequent asynchronous work.

`HasSameOperation` checks only open lifetime, epoch and operation generation.
Saved enrichment combines this lineage with the full current ordinary payload
before reuse or policy dispatch. An identical ordinary poll can therefore retain
valid enrichment while any intervening connection operation retires it.
`HasNewerPublication` separately measures accepted-publication progress; an
operation's completion is not an ordinary observation. A retired rich attempt
waits for a subsequent accepted ordinary publication, and a payload mismatch
also waits for a changed ordinary payload. Each fresh attempt supplies its own
refresh baseline, so earlier publications cannot satisfy a later retirement.

The connected-player scenarios share `ConnectedPlayerObservationRound` for rich
discovery. A deferred or retired read leaves the round incomplete while the
other ordinary owner still pumps. Such a round supplies no comparison, policy
dispatch or game-step credit. Only bare read-discovery supersession follows this
path; a failed command or uncertain post-command readback remains fatal. The
reader commits its queried marker and saved enrichment only after current
ordinary ownership and the complete rich payload have both been validated.

`CommandExchange` owns the phase of each serial game-command operation,
independently of diagnostic subscriptions. Only a first Execute-time rejection
with no earlier applied command is a definite rejection. Read-only observation
failure requires recovery without inventing a submitted command; failed
post-dispatch readback requires recovery and uncertainty even if its exception
type normally represents rejection. Each batch read validates the existing
execution-history progress rules against its immutable preceding frame, then
awaits the session owner's current-cursor validation before another command.
This check does not commit a snapshot or notify presentation. Existing observed
and final checkpoints still publish readable results, so empty passing phases
do not become visible frames. Earlier unpublished dispatches remain uncertain
if a later command or read fails; validation alone cannot make the old rendered
state actionable. Neither failure replays work. Full immutable-record equality
suppresses unchanged checkpoint copies without confusing equal headers with
equal payloads. Hold still reconciles an already-sent result before stopping;
Reset and Close release a retired validation wait even without another pump.
The session rechecks the same rules before any posted publication.
Only pre-commit contract failures enter this phase-aware recovery path; public
direct acceptance and post-commit presentation callback exceptions keep their
existing explicit failure behavior.

Session failure notifications preserve that phase as `ClientOperationFailure`,
alongside the diagnostic cause and the epoch, audience and decision context
captured when the operation starts. Consumers must not reconstruct dispatch
knowledge from the cause's exception type. `ClientSession` owns the recovery
state; its compatibility flags are projections of that state. The first
`RecoveryOrigin` remains attached to an active reconciliation episode even if
later reads fail, while `LastFailure` retains the latest reported fact. A fresh
accepted observation clears active recovery without replaying a command or
erasing the last diagnostic fact. Reset and completed retired-world cleanup
retain their explicit clearing behavior; pending negative consent still follows
its existing acknowledgement and ownership guards.

The ordinary client, renderer and mixed-game driver consume this same contract.
A definite rejection still retires its exact scripted proposal and requires a
fresh current decision before another command. A command/readback failure cannot
escape as the raw supersession cause and enter the campaign's benign discovery
catch. The driver holds no independent permanent exception latch. Failure logs
retain the phase and captured context; a supersession catch count alone does
not establish a count of provider RPCs or publication changes.

`IOwnedDecisionObservations` is the corresponding narrow on-demand read port for
an ordinary connection. The provider chooses its bound audience; the caller
cannot name a player. Java shares the immutable fenced publication builder with
the automated wrapper. Native shares the row decoder while keeping automated
ownership, human command scopes and command routes distinct. An unsupported
older host is explicit, and a superseded discovery withdraws only its captured
current authority. Lifecycle/audience generations fence held observations and
source queries, including a viewer A-to-B-to-A round trip with identical values.
World replacement invalidates scopes while receiving its successful receipt,
before asynchronously scheduled request continuations can re-install old work.

Cost copies also have an explicit boundary: copied paid lists, zone-table
containers and counter multisets are independent containers containing the same
canonical card/LKI/player references. They preserve paid evidence, not a fresh
empty transaction and not cloned rules entities. Clearing or mutating a copied
ability's buffers cannot change an already paid input's cancellation/refund or
zone-trigger evidence. This is narrower than copying the entire cost/ability
graph or restoring the game world. Direct resolution-cost consumers retain
their normal payment and cleanup ownership.

Table completion is selected by composition through `MatchTable.CompletionPolicy`.
Solo explicitly requests `STOP_AFTER_LAST_HUMAN`, retaining its individual defeat
display without inventing a global AI winner. Multiplayer, simulations and
cooperative encounters use `RULES_OUTCOME`: losing the last human does not stop
the remaining AI contest at the next phase. Explicit close and fault retirement
remain separate lifecycle operations, and cannot supply a natural outcome.

Cooperative terminal completion crosses back onto the exact start reservation's
existing coordinator before capturing/committing encounter progress. The rules
worker never waits for the lobby monitor while holding the rules-state boundary.
This prevents an ordinary owned observation (lobby then rules state) from
deadlocking terminal completion (rules state then lobby). The captured table
identity and durable-progress retirement barrier still reject stale completion
or return-to-lobby requests; no additional executor or common-pool lifetime is
introduced.

Private reading material is also separate from physical card state. The optional
`private-action-faces` projection adds `KnownFace` to an explicitly current own
Battlefield action-source occurrence. Its source remains the masked permanent
with its live characteristics and opaque physical identity. The known printed
face contains no action/physical handles; inspection and artwork may use it,
while queries, input hits and commands retain the original physical context.
Revoking that current grant withdraws private reader paint and source queries.
It does not expose the face in normal board paint or to another viewer. Native
and synchronization readers explicitly opt in; legacy readers retain their old
source-zone schema. This models a decision-bound reading grant, not a general
permission to inspect hidden cards outside that input's lifetime.

Player and spectator card projections share one detached
`PublicCardCharacteristics` capture for current physical facts. Commander tax,
piece category, visible type, counters, stats and combat descriptors cannot gain
separate formulas in each consumer. The capture uses the caller's existing face,
stat and audience disclosure inputs and retains no live engine view. Its map and
nested collections are immutable. Facts keep that audience's privacy scope;
an entitled private-hand portrait does not become public through this helper.
Consumers still own visibility admission,
opaque identities, action keys, selection, private reading grants and attachment
policy; those permissions are never inferred from the shared characteristics.
`CombatDefenders` supplies the same guarded current-defender descriptor to both
readers, while combat's typed player/permanent target topology stays separate.
Committed stack references likewise use one immutable `StackTargetProjection`
value for both audiences, including a disclosed card target's controller. Its
display set deduplicates kind/opaque-ID pairs across subinstances. It does not
replace target offers, per-effect recipients or divided allocations: three
effects may still act on the same displayed target.
`CurrentCardViews` distinguishes exact rules-object membership from a visibility
refresh's lookup of the current physical card. A committed target must pass the
exact-view check before receiving an audience identity. Moving a card to a public
zone cannot rebind an old target to the new object with the same physical ID.

Eligibility probes must not announce a physical change from a last-known card
copy. `Card.setState` retains local copy/view updates but publishes no global
characteristic-change event for an LKI card. Morph eligibility checks can
turn a temporary copy face up while rebuilding static abilities; emitting that
copy's event falsely revoked an unchanged source input. The fix belongs at that
producer, rather than ignoring events during all action discovery. Actual live
changes still invalidate offers and Undo. This establishes event/authority
isolation for that state-change path, not bitwise purity of every rules query or
a rollback of allocation counters.

`PublicActivityCursor` consumes the accepted observation's event IDs once and
publishes one immutable `PublicActivityBatch` to the feedback consumers. The batch
binds its new entries to the same before/after snapshots. Initial observations,
game changes and viewer changes establish a baseline without replaying retained
history; a viewer change also clears the previous seat's readers and feedback.
The cursor retains only the game/viewer scope and an event watermark. Consumers
own cue timing and current visibility checks, not separate history cursors. A
bounded-history gap invalidates uncertain old card-impact anchors while preserving
reported new facts. `PresentationPacing` still inspects tentative advancement
checkpoints before publication; it does not consume this accepted event stream.

Projection playback and rules resimulation are different capabilities. Existing
authored scenarios replay projected observations through the production client;
they do not execute Magic rules. A future recorded projection needs ordered,
viewer-filtered observations, event/decision scope and schema/provider versions.
Running those actions through a rules provider again additionally needs a valid
initial rules state, controlled random outcomes and fresh action capabilities;
recorded prompt handles are not portable commands. The existing conformance
runner can compare canonical checkpoints, but current Forge journeys do not
establish another provider's rules equivalence or a complete Forge state oracle.

Recorded projection playback uses `ClientSession`'s existing completion pump and
replica. Its explicit external-delivery composition disables polling and admits
only a bounded, game/viewer-bound ingress. Replacing, resetting or closing that
ingress revokes queued payloads; command epochs still reject observations queued
before a command. Ordinary live polling and command receipts retain their existing
path. A recording connection itself cannot execute commands or discover actions.

`ProjectionRecording` format 1 can optionally retain acceptance offsets, final
dwell and baseline motion/text/table/viewport settings. Missing timing remains
unknown for older recordings. The table's private diagnostic hook reports only
successfully accepted publications on its presentation update clock; capture
stops on changed scope/settings, reversed time or the 512-observation/ten-minute
bounds. Playback drives both presentation and session synchronization from one
controlled clock, delivering equal-time observations in order before composing a
frame. It preserves exact acceptance boundaries between resampled 60 Hz updates.
This does not record pointer/camera input, pre-window animation progress or asset
loading. Timed playback reproduces the observation timeline, not the full session
experience. Captures remain viewer-private, including decision dwell information.

Selected native camera, foreground-input, general interaction, play-access,
source-reader, decision-dock, priority-continuation and recorded-replay
checks share one test-only `PresentationRun`. It owns the application, controlled
clock and observation ingress; callers own preferences, scripted devices, fixture
services and settling. One driver step performs exactly one production update.
Only the replay scheduler resamples time. Terminal background polls, in-flight
phase-stop observations and lost-acknowledgement recovery explicitly select
ordinary polled delivery; other migrated fixtures queue exact
observations before the pump. Authored audience-change tests post their explicit
handoff through that pump without granting an old ingress a new viewer's scope.
This consolidates test composition, not all existing test fixtures or a second
client. It records no input journal and owns no rules-provider lifetime.
Failure journeys explicitly retain their expected error frames for their own
assertions; ordinary journeys still fail immediately on unexpected client errors.
Fixtures that test visibility revocation before the next update keep their direct
owner acceptance boundary rather than being converted to queued observations.

The boundary is informed by inspected primary material; the mapping above is our
design inference, not a claim about complete proprietary implementations:

- [WotC's rules-engine account](https://magic.wizards.com/en/news/mtg-arena/on-whiteboards-naps-and-living-breakthrough)
  describes finalized legal-action lists, explicit client decision constraints,
  headless scripted rules tests and the need to retain historical values.
- [Blizzard's VFX account](https://news.blizzard.com/en-us/article/22552047/developer-insights-the-art-behind-the-science)
  separates supplied results from mostly client-side visuals and shows how
  targets, gestures and persistent effects require readable visual feedback.
- [HearthSim's protocol documentation](https://hearthsim.info/docs/gamestate-protocol/)
  documents entity state, private options and nested causal blocks. This is the
  maintainers' reverse engineering, not Blizzard-confirmed internal design.
- [HSReplay's maintained format](https://github.com/HearthSim/hsreplay-xml/blob/master/hsreplay.dtd)
  preserves state changes, nested effects, choices, submitted input and build/schema
  identity; replay is more than a prose activity log.
- [SabberStone's public game implementation](https://github.com/HearthSim/SabberStone/blob/master/SabberStoneCore/src/Model/Game.cs)
  supplies a comparable headless input/state loop and explicit cloning/RNG policy.
  It is an independent simulator, not Hearthstone's proprietary engine.

## Action execution: the next boundary migration

The organizing unit is an **execution occurrence**: one particular play,
activation, trigger or rules action progressing through the engine. A printed
ability, a stack entry, an answer capability and a rendered card are different
objects. The stack is one part of that execution. Mana abilities, paying costs,
replacement effects and state-based actions also need representation when they
do not use the stack.

The current source implements the first slice in `ExecutionTracker`: common
spell/activation preparation, choices, costs, nested mana, stack entry,
resolution and terminal outcomes, with distinct occurrences for real copies and
repeated activations. Deferred triggers capture their actual parent when queued.
The adapter's former pending-effect/counter-cause identity maps and live-stack
cause search are removed. Current answer scopes and physical card/stack IDs keep
their separate purposes. This is source-only until its verified release.

`MatchExecutions` admits viewer-filtered occurrences and ordered transitions at
rules emission. The optional `executions` frame joins current decisions, stack
entries and committed activity by exact execution reference. The shared client
cursor baselines reconnects and lost retention windows; filtered sparse sequence
numbers do not imply missing events. Unmigrated changes retain no fabricated
execution. Current source extends shared replacement processing and state-based
checks with optional typed `RuleKind`/`RuleResult` metadata. A replacement's
application result is separate from the calling spell's outcome; buffered
aggregate follow-ups have distinct occurrences without inventing one individual
application's result. This does not claim coverage of all indirect rules paths.
Extend the common hooks with observed rules journeys,
never joins based on names, prompt prose, nearby events or final totals.

The source candidate adds optional `ExecutionOccurrence.StableRouteId` to link
an actual execution to the equivalent route published in action semantics.
`SpellAbilityRouteIdentity` owns the unchanged identity calculation in the rules
module; action discovery and execution preparation share that calculation.
Preparation captures it once, and audience projection applies the existing
event-time source-disclosure rule. Historical correlation does not authorize a
new input. Missing metadata remains unknown, including in older history frames.
The current history schemas 1/2 keep their original wire shape: an explicit
occurrence projection omits this new live-only field even when nulls are
serialized. Same-protocol peers are not required to share an application build,
so adding an optional property to their strict history reader is not compatible.
Private AI evidence can retain it without widening the public history format.
Route disclosure follows the actual admitted source identifier. A last-known
face can remain readable after its old view loses identity admission; that does
not justify retaining the route or resurrecting an obsolete source identifier.

The AI's attempt history owns route retry safety, separately from its diagnostic
ring and transport acknowledgement. A successful tap activation can become
eligible for reconsideration only after the accepted route's exact execution
commits its cost and effect, resolves, and its source subsequently untaps with a
current legal offer. Cancellation, uncertain acknowledgement, restoration and
incomplete evidence preserve the guard. A renewal is consumed at submission;
it is not a standing permission or a cached action handle.

Source-less state-based checks remain lazy. `MatchExecutions` admits an exact
occurrence after an audience-visible committed mutation, or privately when that
session publishes its validated owned required input. Empty/private-only checks
cannot reveal an execution to other audiences. Earlier filtered transitions stay
filtered; no retrospective sequence, source, player or last-stack parent is
invented. Hidden ancestry is redacted independently for each audience. Execution
admission precedes the activity copy without reversing their lock order.

A resumed input retains its rules owner. A mana-payment input belongs to the
ability being paid for, even when a nested mana callback is publishing the input
again. The current callback scope cannot replace that relationship. Likewise, an
inner effect can record a declined result before cleanup; its lifecycle owner
publishes completion only after the action's committed changes. Execution and
activity frames must be captured coherently so completion cannot overtake them.

The provider must publish the following meanings from their actual rules owners:

| Meaning | Required relationship |
| --- | --- |
| Execution | Game-scoped occurrence ID, action kind, actor and authorized source reference. Repeated activations and copied triggers get separate occurrences. |
| Current step | Preparation, target/mode choice, cost payment, waiting on the stack, resolution, or a terminal result. These are branching transitions, not a mandatory linear list for every action. |
| Decision | Exact step/execution reference plus the existing current answer scope, candidates, limits and legal alternatives. Execution identity grants no command authority. |
| Stack entry | Exact execution reference, controller, targets and response window. Joining or leaving the stack does not create an unrelated action. |
| Cause | A reported parent execution/event and relationship, such as a trigger caused by an entry. Cost sub-actions and mana activations can nest; unrelated pending stack entries are not their parents. |
| Committed change | Ordered event-time old/new values, affected occurrences and producing execution/step. Preserve simultaneous groups and distinguish planned values from results after replacement or prevention. |
| Completion | Resolved, declined, cancelled, countered or failed, as applicable. Transport shutdown and engine interruption are separate from rules victory/defeat. |

Capture transitions on the rules thread at play/activation setup, cost ownership,
trigger creation, stack insertion/resolution/removal and mutation commit. Preserve
the relationship across ability copies and reuse; a permanent's identity or a
random ID generated independently for each mutation cannot stand in for an
execution. Viewer filtering happens before publication, including causal links,
private decisions and historical source faces. Observation order and revision
remain independent of animation time. Reconnection establishes a baseline;
replaying retained history must not replay commands or fabricate unseen steps.

An accepted stack response can settle through disclosed, explicitly linked rules
descendants without asking for that same response again. The attention owner
walks every parent link back to the exact passed occurrence, rather than matching
only a budget root. Historical automatic cost processing alone is not a player
choice; an active cost step, committed cost mutation, required choice, hidden or
missing ancestry, new stack action, or lost history still requests attention.
A new trigger is a new response even if the accepted action caused it.

`Mana.Contracts` owns the immutable, provider-neutral projection. `Mana.Forge`
translates actual engine execution into it. `Mana.Client` admits ordered
observations and current capabilities. `Mana.Game`/`Mana.Renderer` derive source
emphasis, legal target gestures, travel, counter/resource changes and camera
framing from that same projection. They retain local inspection and timing only.
The UI should not display the execution as a list of internal steps or another
explanatory panel. The player's supplied Arena examples show the intended
surface: a source, affected cards/players, live state and a clear current gesture.

The first migration follows one real activation through source choice,
mana payment, counter payment, stack insertion, a response, resolution and its
result. Its regressions extend that journey to cancellation, a copied/repeated trigger and
a nested mana activation. Canonical traces must execute the rules engine and
feed the production presentation path; authored snapshots alone cannot prove
the relationship. Keep those focused journeys fast. A state/trace assertion can
verify authority and ordering, while human review separately judges readability.
Remove superseded identity and inference paths as each slice migrates rather
than maintaining a parallel presentation protocol.

This design inference follows the inspected
[Arena rules-engine account](https://magic.wizards.com/en/news/mtg-arena/on-whiteboards-naps-and-living-breakthrough)
(rules processing and finalized legal actions) and
[HearthSim's documented nested causal blocks](https://hearthsim.info/docs/gamestate-protocol/#blocks)
(state changes alone do not express why they happened). The latter is independent
protocol research, not Blizzard's description of its private implementation.
Neither source establishes Mana Table's implementation or validates its UX.

### Failure and rules-query boundaries

The reported interrupted game exposed two concrete boundary violations. Creature
type ranking deliberately constructs ownerless token prototypes, but deck-token
art selection dereferenced their nonexistent owner. Rules-only prototypes now
bypass deck cosmetics and per-game artwork pins. A query cannot choose the art
of a later actual token. A real creature-type land-entry journey covers the path.

`MatchSession.fail` retains its last synchronized board with no rules result.
Finalizer concessions release engine waiters, but cannot overwrite that board or
become defeat. Native error presentation also overrides a stale legacy defeat
and allows local battlefield inspection. The stopped rules thread cannot resume
that game. Technical details remain in the engine log rather than becoming its
outcome label. This fixes the failure boundary; it does not implement the full
execution projection described above.

## Proposed one-step gameplay Undo

**Implementation candidate, 29 October 2026; human review pending.** The first
slice supports one certified manual, fixed, unrestricted tap-for-mana activation
at retained priority, outside another payment. The generic rules below also
constrain future extensions; they do not claim a complete Forge checkpoint.
This supersedes the earlier request to remove gameplay Undo while retaining
its partial-artifact regression. Deck-history Undo and cancellation of an
unfinished choice remain separate operations.

### Player journey and game precedent

The documented [Magic Online controls](https://www.mtgo.com/getting-started/getting-started-tips-tricks)
use Ctrl+Z for the most recent mana activation and permit revising unfinished
multi-choice sequences. They prohibit undoing a spell already on the stack or a
mana activation that moved a card from a hidden zone. MTGO supports repeated
mana reversals; our proposal deliberately retains only one opportunity.
[Arena's mobile guide](https://magic.wizards.com/en/news/mtg-arena/mtg-arena-state-game-january-2021-01-21)
documents a contextual Undo arrow, without specifying a complete safety matrix.
These are documented behaviors, not a new direct playtest. Paper Magic's
[MTR 4.8](https://media.wizards.com/ContentResources/WPN/MTG_MTR_2026_Feb27_EN.pdf#page=26)
also requires no information gained; it is discretionary judge policy, not an
automatic software rollback specification.

Our first journey is: manually tap a fixed, unrestricted mana source
while retaining priority, outside an in-progress payment, see its tap and exact
produced mana, then choose the contextual
`Undo tap <full source name>` or Ctrl+Z. The complete activation is restored:
the source, exact mana provenance and every associated rules ledger. Keep the
control beside the existing priority/payment interaction, clear of the stack;
do not add another modal. Reading and camera movement do not consume the offer.
The control disappears when authority expires, and an already captured gesture
is revalidated. No peer confirmation, redo, turn rewind or automatic replay.
This gesture and one-step limit are our adaptation, not claims about Arena.

Undo does not introduce a confirmation or timed delay for every play. A voluntary
manual activation retains its certified correction window even when ordinary
Auto could pass; an explicit pass or next game action closes it. Automated seats
never receive an Undo offer. This is continuation of the player's manual control,
not a pause before every cast or an opportunity after another seat can respond.
Bare Ctrl commits the existing Hold toggle on release; Ctrl+Z consumes the chord
without toggling Hold or clearing unrelated consent. Focus/overlay/text fences
still apply, and only the offer actually drawn can authorize a captured gesture.

The human runner retains an explicit priority input during that correction
window and leaves bulk availability unverified. Forge's existing availability
planner temporarily borrows real pool mana while testing affordability; it is
deferred, rather than allowing those writes through the reversal barrier.
Individual source actions and the neutral funding preview remain available.
After restoration, the offer is consumed and the same waiting input receives a
fresh ordinary availability scan and new action handles.

### One action, one private checkpoint, one current offer

The rules provider owns the reversible unit: one completed player gesture,
including its nested choices, cost payment and consequences. Existing execution
identities explain its causal work; they do not grant reversal permission. A
command admission receipt also does not prove the action finished. Capture a
checkpoint before an eligible action and offer Undo only after that action has
settled at a known rules/input boundary. Never capture on every frame or poll.

Keep at most one bounded private checkpoint per match. A subsequent accepted
player or automated action invalidates it before that action's rules work;
the next eligible completed action may replace it. Undo consumes the checkpoint
without exposing an earlier one. Oversized captures or incomplete state coverage
mean no offer, while the ordinary action remains playable. Capture and restore
latency and memory need explicit measured budgets before enabling the feature.

The neutral contract needs only an optional, viewer-scoped `UndoOffer` with an
opaque one-use ID, action/execution reference, authorized source description and
current rules/input version. Submission names that exact offer through the
closed command family. The host, including remote-seat admission, rechecks it
under the same rules-state boundary at admission and execution. A publication
revision, an empty stack, a visual card ID or Forge's `canUndo` flag cannot supply
this authority. Do not reactivate legacy `UndoLastAction` payloads: negotiate a
new capability and keep older providers conservatively unsupported.

`UndoOffer` is public authority for its owning viewer, not the checkpoint itself.
Provider-specific objects, hidden zones and restoration data stay behind the
provider. A replacement engine must implement the same observable semantics or
offer no Undo; neither `Mana.Client` nor the renderer may invent an inverse.

### Close the window on information or causal progress

An authoritative barrier advances before any subsequent accepted command and
at each relevant rules change. It must cover work queued before a corresponding
event is published. Invalidate on a newly detected or queued trigger, a related
replacement or state-based change outside the certified action footprint,
another decision/response, priority handoff, phase/turn change, concession,
timeout or terminal/fault transition. Also invalidate on drawing, revealing,
searching, shuffling, random consumption or any other new private information,
including information newly disclosed to a different seat. A trigger that is
waiting for placement already closes the window, even if the stack is empty.

Unknown coverage, event gaps or an unclassified write are barriers. Polling,
inspection, camera gestures and connection latency are not themselves rules
progress. A reconnect discards retained client offers and reconciles current
authority; it never resubmits an uncertain Undo automatically. These limits are
our conservative policy, stricter than paper's discretionary immediate takeback.

### Restore rules state atomically; keep history moving forward

A checkpoint must cover every authoritative partition it can affect: ordered
zones and occurrences; card state, counters, marked damage and attachments;
mana units with producer/spending restrictions; player resources and commander
tax; turn/activation/cast/land-use ledgers; continuous/replacement/delayed effects;
stack and waiting triggers; logical pending choices and deferred work; and
match-owned random state. State owners need explicit capture/restore coverage
or a complete reversible write journal. Existing public activity is filtered,
bounded evidence and cannot serve as that journal. Unknown legacy mutation
paths must forbid an offer before use; absence of a published event is no proof.

Validate a complete restoration plan before applying it. A supported restore
must have an all-or-nothing commit boundary, including buffering intermediate
events and observations; the existing state lock alone is insufficient because
rules callbacks can publish synchronously. Reversal is administrative state
restoration, not a new untap/move/counter game action which fires fresh triggers.
Never rewind threads, latches or futures: retire their generation and reissue
the restored logical decision with fresh scoped handles.

Return a truthful applied/rejected result through the existing serialized
command/reconciliation path. An unknown receipt requires observation and cannot
be blindly retried. An unexpected internal failure must interrupt the table,
never publish a partially restored board as a successful Undo.

Publish the restored board as a newer revision in the same match. Invalidate
old input/source/automation scopes and visibility identities as needed. Retain
a monotonic restoration version and original action reference in current state,
so a reconnect or skipped observation can detect reversal even after bounded
activity history loses the event. Process that marker inside the existing
client acceptance boundary before notifying consumers; resetting/retiring the
match is not reconciliation. Append a viewer-filtered restoration fact;
activity and execution sequences never run backward or erase what observers
saw. Do not relabel an already completed execution as a cancellation.
Consumers stop old queued cues/AI proposals/yields, reconcile to the new board,
and treat the original action as reversed rather than another resolved effect.
AI resource and social projections must stop counting its reversed consequences.
Retain immutable decision/receipt history, actual knowledge and unrelated social
evidence. Unknown/missing ancestry requires rebasing derived projections, not
inventing an inverse impact. Host clocks remain monotonic and do not regain
thinking time. Rebind the fresh input to the existing logical tempo episode,
preserving its remaining budget, strikes and preparation allowance; a new input
object must not create a fresh clock. Old queued expiry still needs its exact
authority check. Local audio/camera preferences and chat/history are not rolled
back.

### Current implementation and limits

The current [experimental Forge snapshot](../../forge-game/src/main/java/forge/game/GameSnapshot.java)
is not a certified checkpoint: it omits state, retains aliases, and restores
some ledgers incompletely. `MagicStack.undo()` instead compensates selected mana
costs and can return true even when its inner inverse fails. Neither provides
the required full-action proof. The existing game-state boundary, immutable
snapshots and execution/activity streams are useful foundations, not a complete
mutation ledger or atomic restoration facility.

`ReversibleManaAction` is an opt-in rules owner with one bounded private record.
Its closed mana path captures/restores tap history, card activation/resolution
tables, stack activation/legacy refund history, exact mana unit identities and
ability provenance, the player's land-mana flag, ability bookkeeping and LKI.
Pure command-zone casting permission is audited separately through the actual
static-effect and card-permission owners. Unrelated active traits, unsupported
costs or script parameters, pending/deferred work and unknown mutation paths
mean no offer; normal play is unaffected. This is deliberately more conservative
than granting Undo merely because no trigger was observed.
Advanced upstream controller choice flags also exclude the route at capture and
validation, because their availability planner can open further required choices.
Those flags are separate from the native client's ordinary Auto/full-control policy.

The normal human rules runner owns capture and settlement. Actual mutation and
random-consumption fences retire stale records, including changed-then-restored
source state and cached RNG references used under the game boundary. Existing
affordability stability checks and filtered activity are not certificates.
`MatchUndo` projects the optional `certified-one-step-undo` capability into neutral
`UndoState`; `UndoAction` uses the existing command lane and exact offer/decision
fences. Legacy Undo stays rejected. Core restoration emits no inverse game
events. The adapter holds the rules/table boundary through fresh legal-action
scanning and all-audience publication, retaining the actual waiting input and
clock. A publication fault restores the last committed immutable audience copies
and interrupts, rather than exposing a new marker with an old board or retrying
the inverse. Fault finalization cannot publish partially restored live rules.

Client acceptance revokes abandoned work before notifying consumers. The native
scene rebases once without replaying entrances or stale readers, while camera,
chat and immutable history remain. AI keeps receipt/event evidence and reconciles
only affected derived plans, resources and social contributions. Missing ancestry
forces a conservative derived baseline. These mechanisms do not serialize or
rewind arbitrary threads, private knowledge, RNG, timers or the whole Forge game.

Nested payment, sacrifice/counter/life costs, land drops and general spell/ability
reversal remain unsupported until their complete footprints pass the same
positive and adversarial [Undo gates](Mana-Table-Testing.md#proposed-gameplay-undo-gates).

## Deck and pregame journey ownership

Home and pregame share a deck stage rather than a welcome page followed by a
separate setup workflow. Catalog services own the saved document and its
revision, validity and save result. Local selection determines which actual
commander(s), complete names and known art to present; it does not grant a match
action. `DeckSummary` currently contains identity/name/library token, so browsing
the library cannot manufacture commander metadata or open every document just
to paint a thumbnail. Opening another saved document can affect provider deck
selection and connected readiness. Home is ordinary app navigation, with no
separate welcome state or persisted first-run flags to block its controls. The
optional table guide owns only its explicitly opened local overlay state;
opening or closing it writes no completion preference.

One solo Play intent captures the selected saved document and selection
generation, obtains compatible AI setup when needed and starts the exact list.
The shared preparation helper is also used when the player explicitly customizes
an AI seat. It retains compatible chosen opponent IDs and validates the returned
deck association. A later selection cannot silently replace an in-flight Play;
stale completion is rejected. The provider revalidates the actual start.

Host/Join connects the table and brings a valid current list without setting
Ready. A successful connection remains visible if a later deck assignment fails.
Explicit Ready selects the current list if needed, sets readiness and consumes
the returned roster. Start still requires the current host, local readiness and
the provider's CanStart. Choosing another list or editing withdraws readiness;
reading the same list preserves it. The old `confirmedDeckId` name remains an
internal preparation/synchronized-selection cache, never a player role or an
additional confirmation stage. The optional deck-list reader and its Back action
perform no setup mutation.

Build/Tune/Test presentation consumes the same selected document and versioned
workshop/analysis services. Recommendations, questions, manual notes, draw-only
samples and actual rules-game records retain their distinct meaning and exact
version association. Reading a sampled card is presentation state, not a cast,
test outcome or another game decision. Tune keeps its list, selected relationship
and scrollable evidence in place beside a separate full-card reading region.
The read-only card retains the relationship/sample context and cannot edit,
cast or start a game. Persisting a note is not evidence that the engine measured
that outcome.

Start test game captures the selected saved revision, workshop version/question,
seat count and opponent choices in one operation. It prepares compatible defaults
if no current setup exists, checks the captured intent again, starts the versioned
test and observes the opening state. Choosing AI opponents prepares the same
compatible setup for optional customization; it is not a required earlier step.
Draw-only sampling remains separate from this actual rules-game path.

Play controls and Updates share `SystemDrawer` composition. It retains the game
visually, replaces underlying hit targets, and owns backdrop/close input without
committing the underlying game gesture. Update work retains its separate lifecycle:
closing a drawer does not cancel a chosen download, authorize installation or
bypass the actual game/save/input blockers before an explicit restart.

These source changes and their remaining interaction/visual review are mapped in
the [whole-game experience audit](Mana-Table-Experience-Review.md#whole-game-audit-and-redesign-22-october-2026).
The established session/provider/rendering boundaries remain in use; this does
not introduce a second scene framework or give UI layouts rules authority.

## Shared match and synchronization

`MatchTable` owns one Forge game and a `MatchSession` for each participating seat.
Solo and network matches use that same session, including activity, commander
damage, legal combat choices and private information filtering. Forge remains
the rules authority; the native AI host chooses through the same offered-action
boundary for automated seats. The old `NetworkMatchSession` and its separate
network GUI projection have been removed.

The source implementation for the approved
[encounter roadmap](Mana-Table-Encounters-Roadmap.md) projects actual game-scoped
`Player.TeamId` and a viewer-independent `GameSnapshot.Outcome`. The outcome
names the exact game, global win/draw, actual winning player/team IDs and an
opaque rules reason. It is absent until a genuine rules conclusion; engine
failure and host cleanup do not create a completion receipt. Every audience
receives the same public team and outcome facts.

The adapter validates the outcome against known participant/team identities.
`PlayerRelations` keeps missing facts unknown; only the AI's legacy policy path
retains its previous free-for-all preference when every team field is absent.
Mixed unknown teams receive no invented enemy/ally value. Supporting a teammate
does not transfer its mana, cards or private observations to the acting seat.

Actual winning players and members of a winning team remain distinct: a teammate
eliminated earlier is not inserted into the individual winner list. Client result
labels may show that team's victory while retaining individual elimination.
A global draw also does not classify an earlier eliminated participant for
tournament scoring. Per-participant scoring facts/policy remain M3 work.

Existing viewer-local `Status`/`Result` labels and concession admission retain
their separate roles. Old providers may omit the new fields without gaining
outcome authority from their display text. The
release campaign now requires a validated typed outcome for natural-completion
evidence, and same-publication comparisons include teams and outcome identity.

When Forge stops a solo table after its only human loses, the eliminated viewer
retains its actual Defeat label and playtest result. That `AllHumansLost` cleanup
leaves the unfinished AI contest without a typed global outcome. Both the
published board and playtest observation use this same result mapping; an engine
error cannot acquire a defeat/win from it. Individual loss, concession admission
and completed rules competition remain different facts.

### Cooperative setup and encounter completion

`ITableMatchSetup` is an optional application port. The process capability and
the authoritative lobby's `MatchSetupCapabilities` must both support the requested
rules. The UI submits an immutable `MatchSetupSpecification` against an exact
lobby revision; the provider validates it before changing enrollment. The first
cooperative ruleset supports up to four party seats and two AI opposition seats,
with individual turns and separately owned life, mana and cards. It assigns real
Forge teams. It does not implement Two-Headed Giant's shared turns or life.

An opaque `ParticipantId` identifies an enrollment, independently of its slot,
rules player ID, team, display name or controller. Replacing an open place with
a human/AI, or releasing an AI place, changes that identity. Reconnect, deck/name
edits and a rematch preserve the same enrollment. The frozen encounter captures
each participant's actual player/team mapping and public `DeckSelectionId`.
Neither private deck documents nor a deck name stand in for this assignment.

Cooperative Ready acknowledges the displayed setup consent and tempo revision
in one command. Actual enrollment or rules changes revoke readiness and rotate
setup consent. A stale acknowledgment cannot accept a new side or new timing
rules, and an older client without this capability cannot ready for co-op.
Unready remains a revocation. The native composition root supplies the optional
port; game presentation does not discover Forge implementation types.

`EncounterContext` supplies party/encounter identity to the rules snapshot.
The optional `ITableEncounterStart` port separates admission from rules state.
The host submits the displayed table, setup consent and tempo revision. The
lobby publishes `StartState` while a private coordinator prepares an unstarted
match and records its exact game/player/enrollment/deck-selection identities.
Neither preparation, journal I/O nor rules-worker launch runs inside lobby or
transport command monitors. Only durable acknowledgement and a fresh validation
of the captured inputs permit launch. Chat/name changes do not revoke consent;
Unready, deck, enrollment, setup or tempo changes before launch cancel admission.
Retries retain the same prepared game and immutable attempt. A late completion
cannot revive a cancelled reservation or a closed table. The native app retains
the party lobby throughout this work and observes the actual match afterward;
it never constructs a provisional rules player or snapshot to represent waiting.

`PartyProgress` belongs to the lobby, outside `GameSnapshot`. After an actual
rules conclusion, the provider copies immutable outcome and enrollment facts
into an `EncounterReceipt`. `EncounterProgressStore` performs journal I/O on its
own serialized worker, outside rules and transport monitors. It writes and
flushes the receipt before atomically replacing the party checkpoint. Replay is
idempotent by game identity; conflicting receipts fail instead of awarding twice.
The host profile's `encounters-v1` directory owns this local journal.
The initial starting publication and a failure before the first full board may
carry encounter linkage with an empty roster. They carry no outcome or
participant authority; the client retains the actual startup error rather than
inventing players. Playing and finished publications require the full identities.

The client derives `EncounterCheckpoint` from exact party, encounter, game,
participant/team and outcome facts. A terminal rules state alone cannot enable
return while a receipt is pending, failed or mismatched. The host can explicitly
retry a failed save; guests observe the authoritative progress. The existing
client polling loop continues to accept lobby updates while the result overlay
is open, even when the terminal match revision is unchanged. Return retires the
completed encounter only after persistence and keeps the same lobby roster.
If finished progress cannot be verified, the existing Leave table confirmation
remains reachable without granting normal return or retry authority. Its provider
operation still enforces the save guard, and rejection retains the current table.

An eliminated human can keep observing while AI allies continue playing. Host
concession does not close the hosting lifetime. Interruption and unfinished
cleanup do not increment played or victory counts. Journal replay recovers
committed completion work; selecting a previous party across application launches,
restoring invites, and restoring live rules state are separate, unimplemented
capabilities. Expeditions, rewards and circuit scoring remain later milestones.
The source admission slice adds versioned opened-attempt records under
`encounters-v1/attempts` before gameplay. Recovery preserves an opened attempt
without a receipt as unresolved: its outcome is unknown and it grants no count,
reward, automatic takeover or live-game restoration. This is durable boundary
evidence, not proof that another process died. New versioned terminal records
must match their admission; raw 0.2.337 receipt/checkpoint files remain readable
through an explicit legacy path. Selecting a saved party or run remains M4 work.

### Seat connections and lifetime

`SeatConnection` carries observe/reply/concede operations through `SyncTransport`.
Solo uses a local connection. A lobby can mix local and TCP connections; all receive
complete seat-filtered snapshots from the authority. Networking contains no card,
combat or decision interpretation. `SyncLobby` manages deck selection, readiness
and seat ownership. `PortForwarding` is an independent reachability service.

The source implementation after 0.2.292 separates address advertisement from
routine lobby/game polling. A network host starts one asynchronous LAN lookup
and the existing external-address lookup for its listening endpoint. Projection
reads completed results without enumerating network adapters or waiting on those
lookups under the lobby/transport monitors. The pending flag covers both lookups.
Local-only tables and guests do not discover host addresses.

The LAN result is a bounded ordered immutable snapshot for that endpoint;
projection combines it with loopback, the current port and the latest completed
external address. Closing clears that ownership, and late results from an older
host cannot populate a new endpoint. Rehosting refreshes changed network adapters;
a guest reconnect only reads the host's current advertisement. Discovery failure
retains loopback for this endpoint and does not prevent retry on the next host.

Concession admission revokes only the departing seat's current authority and
returns before rules-driven disclosure acknowledgements. Loss cleanup runs as
rules work, outside transport and adapter monitors. Read-only revelations retain
their captured faces and wait for their own acknowledgements without replacing
another outstanding dialog. Loss membership and ownership cleanup finish before
those revelations wait. The host's eliminated seat can keep observing while its
server and automated-seat driver serve the surviving human players; leaving or
closing that hosted table retains its separate lifetime operation.

Native local exits and returns to the deck workshop use the shared client
`MatchCompletion` observation barrier before replacing the game or reopening
its workspace. It binds the original game and viewer, retains the newest
revision, and waits for actual terminal state within a bounded, cancellable
deadline. It never answers a choice or resubmits concession. Normal multiplayer
concession instead keeps polling the surviving table.

Concession cleanup can remove a player-control override while the game thread
reads it. `Player` keeps those overrides in timestamp order in a concurrent map
and reads one entry snapshot, falling back to the base controller when empty.
Search-control entries use a synchronized ordered map because a latest entry
with a null player is meaningful and must keep masking older entries.

Sync protocol 3 negotiates its version before joining. Ordered sequence numbers
and cached command receipts prevent replay after a lost response. A resume token
restores the existing seat, followed by a complete snapshot; leaving revokes the
token. Resume covers an interrupted connection while the host process remains
alive, not saved games or host migration. All friends need the same protocol build.

The IPC ready message publishes protocol version and capabilities. `Mana.Forge`
checks both. Snapshots retain publication and board revisions; prompt handles
remain scoped capabilities, separate from opaque card presentation identities.

Public role fields distinguish the priority holder, a required decision owner,
simultaneous choices and resolution without exposing another seat's private
options. Stack controllers and visible decision sources let the client name
the actor and explain the current choice. Named recipient buttons use exactly
the same scoped player handles as portraits; the client never chooses one itself.

## Native client boundaries

The window and application have separate lifetimes. `TableWindow : Game` owns
MonoGame, GPU textures, sound, input sampling, letterboxing and captures.
`TableApplication` composes the shared client session, screen navigation and input
policy. Feature lifecycles have explicit owners; render partials consume their
views rather than independently accepting asynchronous results.
Capture reads stay on the graphics owner thread. `CapturePng` receives the
complete owned CPU pixel buffer and writes bounded, lossless RGBA8 PNG data;
it cannot access a texture, graphics device or game state. The window and probe
share this encoding boundary without a temporary GPU upload, another readback,
an asynchronous capture queue or a change to input/frame timing.

Floating-mana hover captions derive from the currently accepted payment payload.
A negative explanation requires an explicit own payer and usable-color set;
missing facts remain unknown. The existing positive spend route and scoped input
admission retain their authority, including legacy compatibility. Captions add
no commands or retained payment state and use the existing portrait reservations.

| Owner | Authority and lifetime |
| --- | --- |
| `ClientSession` | Accepted engine observations, current command scopes, serialized commands and recovery. |
| `MatchPresentationLifecycle` | One public activity cursor and the match's effects, presence, pacing, resolution, changes, impacts, mana, priority and departure feedback. A game/viewer boundary revokes readers, poses and transient feedback before baselining the next seat. |
| `DecisionSession` | One game/viewer/prompt's prepared presentation and applicable choice, reveal, value or allocation draft. Replacing its scope, payload family, candidates or constraints retires incompatible local state; rendering cannot initialize or edit it. |
| `DeckInteractionState` | Analysis navigation, selected evidence, related-card filters and the workspace reader. Selection changes and deletion reset the owner; closing the editor closes its reader. |
| `DeckWorkspaceSession` | Workshop, analysis, test history and practice results for the selected deck/revision/epoch. One refresh lifecycle coalesces requests; mutation completions require a captured stamp, and reports must match accepted workshop metadata and playable fingerprint. |
| `LatestRead` | Replaceable catalog/printing reads. One active provider request, one latest pending intent, explicit caller-controlled start after debounce, and generation-scoped success/failure admission. Clear and close revoke late results. |
| `AppUpdateSession` | One serialized discovery/download/preparation/verification/install workflow, cancellation, prepared-release identity, persisted startup policy and safe explicit restart. The UI supplies its current installation blocker. |

Changing viewers immediately revokes the published hit frame and retained card
context, including before the next update. A visual occurrence or a retained
intent cannot preserve the previous viewer's authority. UI navigation resets
remain separate from feedback reset, so resetting a control does not baseline or
clear a newly accepted event batch a second time.

Deck workspace refreshes and writes use the same admission boundary. A late
failure cannot replace a newer selection's error, and delete/restore cannot revive
an old workspace stamp even if document identity and revision match again. A
foreground analysis review can finish while ordinary background reads are gated
by application activity. Its deck service graphs are deeply immutable, so a
retained workspace view and a queued metadata edit cannot change through shared
provider buffers or consumer casts. Optional metadata collections retain their
patch meaning: null leaves a field unchanged; an explicit empty collection clears
it. These C# contract changes require providers to rebuild; JSON arrays/objects,
IPC and synchronization versions, saved decks and profiles retain their existing
formats and require no migration. The Java host's single current editor remains
a separate ownership constraint; immutability does not create independent open
backend documents.

`DeckDocumentSession` owns that provider's active document: its identity, editor,
format, save failure and attached practice state. It implements the actual
selection, editing, history, persistence, library and workshop operations.
`DesktopEngine` decodes requests and retains network/game lifetime and lobby
permissions; it cannot independently replace an editor or its associated ID.
Durable game-test records remain in `DeckPlaytests`, separate from the document's
revocable opening-hand attachment.

Solo setup names its requested deck explicitly. Preparing the current ID reuses
its editor, revision, undo history and practice sample. Preparing another saved
ID uses the guarded open transition and cannot discard an unsaved document.
An explicit Open still reconstructs the editor and clears attached practice.
Writes validate their current document/revision and never open their target.
Match startup captures detached deck contents, format and document scope once;
switching, reopening or editing revokes that capture before it can start a game.
The native adapter validates the returned setup identity/revision and no longer
keeps a second active-deck cache or changes selection while mapping a response.

The private IPC uses version 3 with required `explicit-deck-setup` capability;
new native builds reject older jars before startup succeeds. Legacy callers may
omit the setup's deck ID to read the selected document. Saved decks, workshop
data, profiles and multiplayer synchronization require no migration.

Updater discovery never starts a download. Becoming safe after a deferred restart
requires another explicit install gesture; verification rechecks the blocker
before launching. Shutdown cancels and joins the provider's actual task, including
file cleanup, rather than abandoning writes through a cancelled client wait.
An update provider must honor cancellation and finish its cleanup. This lifecycle
does not change update manifests, installed profiles or transport protocols.

The application still owns navigation and transient layout caches. Update applies
input and reconciles feature navigation before emitting the frame; command
emission can populate temporary geometry and painter queues, but must not change
the selected page, reader or decision draft. This is not a full rules-state replay
or proof that another rules engine can replace Forge.

`DecisionDockPresentation` projects the current decision and public acting seat
with explicit local control facts. The application shares its inspection/chat/
interaction gate between Auto dispatch and the dock; a background observation
does not become an action or pause. Transport flags are excluded from this
projection: an in-flight reply cannot replace the actual prompt with a submitted
or passing announcement. Its explicit surface is quiet for routine automatic
priority, beside the portrait for manual responses and bounded pass intent, and
a workspace for required choices. Another seat's required workspace can coexist
with the local Take control action. These presentation facts grant no permission:
replies still require the current engine decision and token.
It can initialize, update and compose with no `Game`, window or graphics device.

Default live tables with two, three or four players use the shared card
presentation path. Two-player tables frame the actual opponent above the viewer
and reserve distinct role lanes, portrait resources and the pending-effect area.
Their complete rows stay centered independently; controller identities, action
keys and command scopes remain unchanged. The classic compatibility renderer's
global seven-group fallback does not participate in default two-player play.

The portrait turn controls shipped in 0.2.83 consume these same facts and shared
pause gate. Six local phase markers represent recurring own-turn stop preferences;
the active opponent's phase is read-only. Current phase, saved stop, Auto/Hold and
bounded-yield state remain separate facts even when composed beside one portrait.
Moving the priority-pass action there does not move required target/search/payment
decisions or authorize answers. Saved stops prevent local automatic passing at
an offered priority opportunity, not engine-scheduled waypoints. New guaranteed
phase pauses or wider yield permissions would require a separate authority
contract. The user accepted the presented native preview at revision
`adac239e1d2b11f86afe90a384415051411e274b`; individual review gestures and window
settings were not recorded. This does not close the remaining dense-field audit.
Its optional `PresentationResources` supplies textures and sound for a real window;
an empty resource set uses the production rules-text and neutral-surface fallbacks.

`TableApplication.ArtPreload` prepares exposed snapshot faces and the selected
local deck before their first paint. `CardArt` prioritizes reading over visible
faces, then warms the selected deck's disk cache. One worker deduplicates exact
printing/face requests, replaces obsolete speculation and bounds pending image
bytes and GPU uploads. Face-down objects and effect markers never request art;
preloading never consults an opponent's deck or guesses hidden library order.

Table entry uses `TableArtworkPreparation` as a central presentation handoff for
solo, hosted/guest and workshop games. Engine starting is a separate waiting
state: an empty snapshot or absent viewer cannot release the table on a zero-of-
zero image count. After the first playable seat-filtered snapshot, the opening
waits for actual GPU textures, not downloaded bytes queued for upload. Failed or
missing faces settle to their readable fallback; the artwork wait is bounded to
eight seconds per opening handoff. A required pre-deal choice can appear after
its public cards prepare; when the player's first readable hand is dealt during
pregame, that hand gets its own preparation. This neither waits for a future deal
before answering its prerequisite nor consumes the hand's preparation on cached
commanders alone. Fresh polls do not restart the budget, and ordinary later
observations do not reopen loading. A changed game or
viewer, or a reset, invalidates the previous handoff. The remaining known local
deck continues warming the disk cache in the background.

`PresentationResources.Artwork` reports device readiness from `CardArt` to the
application. This progress belongs to rendering/presentation, independently of
rules-provider command completion; it grants no action or access to hidden
cards. `MagicArtSource` writes downloaded bytes to a unique temporary file and
publishes the cache entry with a same-directory move only after the write
completes. Cancellation removes that temporary file rather than leaving a
partial payload at the trusted cache path. Decode/upload failure still uses the
readable fallback.

The production pipeline is:

```mermaid
flowchart LR
    Engine[Seat-filtered engine snapshot] --> Session[ClientSession]
    Input[Pointer / keyboard / time / viewport] --> Application[TableApplication]
    Session --> Application
    Application --> Intents[Typed intent dispatch + feature state]
    Intents --> Layout[Update prepares TableScene + card poses]
    Layout --> Frame[PresentationFrame]
    Frame --> GPU[Canvas GPU replay]
    Frame --> Observe[Copied FrameObservation]
    Observe --> Checks[Headless replay and state checks]
```

`TableApplication.Update` prepares and publishes ordered typed `DrawCommand` data through
`DrawList`, a frozen `InteractionFrame`, prepared card occurrences, a scene and
the exact game/revision/decision stamp. `ReadPresentation` only returns that
completed frame; it requires an update first. `TableWindow.Draw` reads and replays
it without reconciling navigation, advancing animation or running interactions.
Nonpositive rounded/panel bounds have no visible surface and paint nothing.
The painter checks that boundary before radius arithmetic, including an inset
that collapses a valid tiny panel. Frame preparation alone cannot certify this
GPU replay contract; a required GPU primitive suite paints these cases directly.
Application preparation owns one deferred list
pairing each lifted card with its painter; it drains in stable layer order before
frame publication. The card controller owns poses, reading and layers, without a
second queue or sequence-key join. CPU font geometry and GPU text rasterization use
the same `TextLayout`; measuring a label creates no texture. Card readers and
travel belong to `CardPresentationController`, and indexed scene seats and
occurrences avoid rebuilding layouts or scanning the whole battlefield per card.
Hit regions use those same displayed poses, including connected metadata and the
original hand anchor.

The card context supplies current visible local turn-control reservations.
`CardPresentationController` keeps one full-size `ReaderTarget`, using shared
`CardPaintGeometry` frame/shadow pieces and rigid row/column translation.
`TurnControlLayout` exposes individual padded phase bounds while preserving its
aggregate arc. Targeting omits hidden toggles; suppressed controls reserve no
reader space. Rendered source anchors reuse the matching prepared reader target;
the bill follows its current displayed face. Earlier ability-layout preparation
retains its preparation cut.
The world painter measures current land text and records painted nameplate
bounds; only the later bill painter passes those frame-local footprints as
additional workspace reservations. Prepaint consumers do not borrow this list.
A new table composition clears it. The fixed-size translation can return no
placement, retaining the existing target without resizing or new action authority.

Published controls carry closed `MatchIntent`, `DeckIntent` or `ShellIntent`
records instead of executable callbacks. Their explicit scope kinds select the
current game/viewer/prompt, source, or feature-modal lifetime. Dispatch requires
both a current scope and membership in the latest published interaction frame;
a retained control from a removed panel cannot execute. Debug IDs identify
controls for diagnostics and automation; they do not select a scope or replace
engine validation. Intent handlers own navigation and call the existing
permission-checked command builders for rules actions. Hit-shape predicates and
temporary painters describe geometry and painting only; they are not actions.

Current and previous displayed card poses each share a buffer with their
coordinate-space flag. `BeginFrame` swaps and clears those buffers instead of
copying every pose and pruning a separate space map. Reader/drag transitions
rebase from the previous frame's pose, while repeated preparation within the
current frame retains its latest space. Canonical `SceneMotion` remains separate
from displayed poses, so reading or holding a card does not alter board layout.

`RenderViewport` maps logical composition to the integer fitted backbuffer area
and maps mouse pixels back through the same transform. `TableWindow` keeps one
MSAA surface at that area's actual pixel dimensions, recreates it on size or
scene-aspect changes, and copies it to the backbuffer at 1:1. Logical coordinates
remain 1600x900 for games and 1600x1000 for setup. Sprite and triangle painting
share the same output transform.

Text measurement and wrapping remain logical. `Canvas` includes output density
in its glyph-cache keys, rasterizes at destination density, and paints each text
texture with inverse scaling at a snapped physical origin. Accessibility
`TextScale` stays independent. Physical surface readback must map logical crops
with `RenderViewport.ForSurface`; it must not fit an already fitted surface.

`FrameObservation` copies public text commands, card values, full projected poses,
controls and scope into serializable records. It retains no action callbacks,
engine connection or graphics resources. It describes submitted presentation
data; pixel clipping, texture appearance and physical-window readability still
need human review of actual screens, transitions and manual interaction.
Frame publication does not answer the engine's pending
decision. Every command still passes current game/decision scope checks.

The native launcher selects `SharedTableStudy` by default when building
`TableScene` for two through six seats. `--classic-table` retains the previous layout,
and the Experience Lab offers the study through `--table-study`. It uses fixed controller role lanes
and complete source-card faces without global density/stack repacking. Multiplayer packing
uses seat-local coordinates and turns complete assemblies into their stable
world lanes: left/right quarter turns, far seat half turn, local seat upright.
Two-player framing keeps its upright faces. Tap rotation is relative to that
baseline; state labels and full readers stay viewer-readable. The same turned
pose drives texture, footprint and pointer geometry.

`TableSeatFrame` owns the physical seat descriptor, including the shared
512-by-288 mat template, facing, hero/hand anchors and personal zones.
`PlayerPlaymat` uses its role rows, personal readout area and counter band.
`Project` places that 16:9 template with
an exact integer quarter turn and translation. Every seat has the same physical
width, depth and area in two- through six-player games; neither density nor
priority stretches a mat or its rows. `SharedTableStudy` and `DuelTableStudy`
pack those owner-relative rows before any viewing transform. Duels retain their
established card facing. A 12-design-unit hem and constant bare-table gaps keep
neighbouring materials distinct, including an empty battlefield.

The source candidate after 0.2.322 applies one `TableSurfaceProjection` to cloth,
permanent faces, attachments and family envelopes. It reuses `TableWorld`'s
seated plane and projection origin; the outer `BoardView` pan/zoom follows once.
`SeatGeometry` exposes canonical placement and the actual projected mat surface
and bounds. The same composed card pose owns texture, outline, motion and pointer
geometry; upright state text fits inside its projected face. The rectangular
tabletop and wood grain share that plane, with close far/near edges, measured
side support for the existing card rails and wider constant mat gaps around the center.
Painting adds no rules state or command authority.

Permanent state stamps measure the actual chosen font and reserve its real
line height. Each row uses the horizontal slice of the projected quadrilateral
at both row edges; a small tilted card must not lose its counter marker because
a central inscribed rectangle or guessed padding is narrower. The selected
font is painted as measured instead of being silently reduced to a short badge.
Missing-art identity and live state consume that same face plan. A complete
fallback title is painted only when it fits beside essential P/T and counters;
optional keyword glyphs yield to its measured footprint. Compact identity uses
the complete source-attached hover and full reader instead of a clipped or
overwritten title. Hand/reader fallback painting keeps its separate full-card path.

Player status is a separate fixed HUD layer. `SeatReadoutPlan` measures an
opponent's land totals, incoming combat and public states at the actual text
scale. One immutable plan supplies paint, current scoped detail targets and
camera/attention reservations. Its measured name/land header is the sole visible
identity and the existing battlefield-focus target; the old portrait caption
and separate ordinal yield when this header is placed. The relative plan starts
beside the actual portrait, with land/tap facts before state rows. Placement
releases that seat's obsolete caption reservation, retaining it on no-fit.
Full-font arrangements precede an explicit counted state-detail fallback with
one bounded seat label; full deck/player names remain in normal arrangements
and details.
A genuine no-fit result is explicit: the existing nameplate offers resource
reading instead of publishing overlap or throwing for valid content. That
workspace retains the full owner, land/combat facts and all public states.
Detail inspection resolves the current player and does not answer a game
decision. Portraits and unspent mana retain fixed seat geometry. Local counter
space remains reserved while empty.

Five/six-seat HUD identities use the full player name at the existing primary
size, with relationship and land/tap facts in the existing smaller resource row.
Optional state-chip fallback cannot replace that name with a seat number. Their
final measured pieces stay inside their own portrait region. Owner readouts
reserve a stable source pocket before external playable-card placement, avoiding
a cycle between those layouts.

Combat's existing incoming caption includes a per-player attack-strength total.
`CombatGuide.PlayerAttackTotals` sums the nonnegative current public power of
each actual attacking occurrence directed at a player. Token cohorts remain a
presentation grouping; the representative face never substitutes for members.
Unknown power keeps the total partial, and a missing defender or a card defender
cannot be reassigned to a player's total. The caption is measured in the same
seat readout plan as owner/resources and appears in its existing player reader.
It is not a damage forecast or allocation: Forge still owns blocks, damage
amounts, replacement/prevention and every committing choice. A fresh snapshot
recomputes the total; no local attack ledger or additional command is introduced.

The corrected source candidate gives command cards and the library, graveyard
and exile piles one `SeatZoneLayout` on the wood outside every mat. Far seats
use an outer row; side seats use an outer column with upright captions above
their piles. The local seat retains its near-left row, leaving the portrait
centered above the hand. It binds the current player ID,
distinct piles, both actual commander occurrences and upright captions to that
seat's physical frame. `PileGeometry`
prepares the exposed top, layers, caption, quantity, exact hit and reservation.
The native application maps that complete geometry through the current camera
once. Zone ownership is the snapshot's containing player; neither a card's former
controller nor the player allowed to play it can relocate its destination pile.

`SceneCard.TableAnchored`, `PilePlan.TableAnchored` and the copied presentation
request describe placement space, not permission or a new zone. The ordinary
zone-name camera default stays unchanged: required-choice faces, public spreads,
play-access fans, held cards and full readers keep their own fixed placement.
A public spread retains an explicit physical entrance anchor while its expanded
cards reset that placement policy. Close, draw and departure transitions use the
same current pile top; a departure interpolates all projected-pose fields.
Moving station objects join canonical camera footprints and are excluded from
fixed obstacles. Fixed readout preparation does not chase the current camera.
Focus enlarges the complete setup when it fits; if a longer external row would
force a zoom-out, it frames the battlefield in the clear shared workspace.
Overview and panning still reach the same adjacent physical zones. The combat
group workspace uses those current faces and captions as placement reservations.

The local portrait and phase controls retain their centered seat anchor.
`SeatGeometry` owns that position and the separate land readout reservation.
Mat dimensions, battlefield lanes, card dimensions and the counter band remain
unchanged. `PersonalArea` is outside the canonical cloth. The wood perimeter
supports those rows, and large-table overview framing uses the same projected
physical corners as tabletop painting. Five/six-seat near identities leave the
local hand room; far held backs overlap more tightly at their unchanged face
size, with the same prepared poses used for paint and HUD clearance.
Command name/quantity rectangles are explicit: stacked beside side stations
and inline for near/far rows. This is an experience
prototype with human review pending; automated ownership and input checks do
not approve its spatial clarity.

`TableViewGeometry.PlayerSetupBounds` includes the mat and its physical zone
footprints. Those same zone footprints feed ordinary camera admission. The
shared `CardPaintGeometry` now belongs to `Mana.Renderer`; painting, readers and
framing use its same backing/shadow/frame rather than copying those dimensions
into a second layer. Automatic focus first translates the complete setup clear
of prepared controls and measured HUD pieces at normal focus zoom. The near
seat uses the width between both side portraits to include its adjacent row.
If it cannot fit there,
it uses an aspect-preserving clear region rather than a strip that assumes all
obstacles are below the camera. Manual camera control retains precedence;
neither path repacks cards or changes the accepted match snapshot.
`DrawList` records balanced
`BeginTransform`/`EndTransform` scopes; `Canvas` composes nested views through
`BoardView.Compose` before the viewport scale for sprites, triangles and clips.
Text measurement remains in canonical units while raster density includes world
zoom and its origin snaps in final pixel space. Station captions and the
side held hands clear neighbouring material and card input. Cross-controller attachments still follow their
host spatially without changing their actual controller index or permissions.
All study roles and player counts use the same constrained family-block packer,
trying row and balanced cohort shapes before reducing face scale. The separate
guillotine path is removed. Dense fields retain the existing shrinking fallback;
this change adds no density threshold or alternate renderer.

Resource faces reserve their complete turning footprint before packing. Their
portrait dimensions stay constant through a tap; only their angle changes.
Compact noncreature paint reserves its tap cue before fitting a complete name.
State inscriptions fit within the continuous physical face before integer
rounding, avoiding a second rounded-bound reduction without changing font or padding.
`SceneCard.ScanFace` selects battlefield painting; full readers retain a canonical battlefield anchor
and share its exact scoped hit geometry. Their current P/T and typed state come
from the same authorized occurrence. Pending-effect attention is a temporary
presentation over the prepared scene, rather than a permanently empty rectangle
that changes physical mat proportions. The source candidate prepares current
decision/turn facts with `PrepareMatchFacts`, then owner readouts and the table
view, before `PrepareStudyAttentionArea` measures and places the complete
priority controls, combat context, pending stack and announcements. Painters and
hit registration consume those prepared rectangles, including additional action
rows and shadows; `StudyActionArea` reads that frame's placement. Draw order does
not supply another layout or use a previously painted dock as current geometry.
`StudyHudObstacles` supplies projected physical objects and measured fixed HUD
pieces. Its `StudyAttentionObstacles` copy excludes unpinned stack flights owned
by that destination, preventing a moving spell from repelling its own resting
position; focused and pinned readers remain reserved. Placement prefers clear
physical cards, then permits unrelated background overlap while protecting
owner facts, current controls and required sources/recipients. Same-font width
alternatives can change the measured context height; a constrained no-fit result
is explicit best effort, not a universal nonoverlap guarantee. Active readers
and newly placed bill/action footers consume the prepared reservations without
source-inspector painting recalculating them. This presentation boundary uses
no automatic camera movement and alters no engine permissions.
Pending reference previews reserve current sources, targets, counter recipients
and response controls. The shared free-space geometry can fit the complete
printed portrait proportionally, with a 300-unit minimum width; measured rules
faces retain their original text layout. A held portrait first retains its
physical reading region when camera movement invalidates the previous fit.
Current geometry is revalidated independently of the requested preview size.
In the study, source mana choices use the existing rigid `Translate` planner
with measured title/orb pieces in the producer's column; the generic workspace
remains the fallback when that complete source-aligned placement cannot fit.
The native launcher enables this layout for live games through `TableWindow`;
it does not enable automation or inject
authored state. `StudyBattlefieldFamily` associates same-name
public occurrences while preserving strict state/availability cohorts and exact
member IDs; required candidates are separated before packing. A bounded copy fan
does not grow with the number of matching tokens or lands.

`BattlefieldAttachments` resolves visible public attachment references into scene
occurrences before packing. Combat-reference IDs, visual IDs and action keys keep
their separate domains. Valid chains form one measured host assembly; cycles,
ambiguous references and missing hosts leave the actual cards independent.
`SharedTableStudy` reserves the shallow fan's full extent, and the global
`BattlefieldDrawOrder` paints attachments beneath their host across controller
boundaries. `SceneSeat` still indexes each card under its actual controller.
`BattlefieldAttachment` describes spatial root, immediate host, layer and exposed
edge and assembly facing; it grants no group action. The card reader uses that edge as its retained
anchor, avoiding invisible covered-body targets. Source effect anchors and counter
receipts use the exposed edge. Re-equipping keeps the same occurrence/motion ID;
the renderer never recomputes bonuses or changes attachment rules. The classic
comparison layout retains its old connector treatment.

Manual battlefield inspection changes `BoardView` instead of rebuilding a duel
layout. `TableScene` retains every controller's canonical role lanes, card
occurrences and seat IDs throughout. `BoardViewMotion.Navigate` eases a uniform
pan/zoom over those positions and the table surface. Retargeting samples the
currently displayed camera; returning reverses it. It holds while a card is
pressed, dragged or read and scopes its state to the game/viewer. Required
player targets take precedence over navigation. Reduced motion settles directly.

The hand, portraits, player resources and zone controls remain in screen space.
Card presentation applies the camera after canonical pose smoothing and maps
projected perspective as well as size/position. Reading stays in screen space;
its live battlefield anchor, family captions and counter-effect obstacles use
the displayed camera. Draw-command clips constrain battlefield painting to the
same viewport that filters board input; clipping is preserved by both sprite
and triangle painting and cannot leak into a published frame. The actual
two-player match retains its dedicated canonical rows; multiplayer inspection
no longer drops other fields or creates a second layout.

Camera framing and crowded recognition still require human review. A scoped
geometry or command check does not establish an understandable spatial journey;
see the [experience review](Mana-Table-Experience-Review.md).

Simulations inject elapsed/total time and pointer/keyboard state into the same
application methods used by the window. Recovery checks and recovery text share
an injectable `TimeProvider`; use a controlled provider when replaying connection
failures. That same session clock governs bounded continuation elapsed time and
acknowledged server-progress read cadence. Background engine completion order and artwork availability are inputs,
not promises of deterministic asynchronous scheduling. Controlled projection
scenarios check scoped input and projection behavior; separate real-Forge journeys
check rules and transport behavior. Both support human review of the experience.

`Mana.Scenarios` holds versioned authored projections shared by the explicit
Experience Lab and regression drivers. The lab runs those snapshots through the
same `TableApplication`, composition, hit testing and `TableWindow` as normal
play. It starts without Forge, uses an isolated temporary profile and reads
already-cached art without a network request. Its controls advance authored
stages, not Magic rules. Reset/back creates a fresh scope and replays the baseline
before later changes. See [Experience review](Mana-Table-Experience-Review.md) for one-click
launching, transition captures and the required human review. Automated command,
geometry and privacy checks cannot establish readability, clear causality or a
comfortable interaction; those require actual screens, transitions and manual play.

### Experimental multiplayer turn orientation

The current source implements the shared board-view boundary and opt-in
**Follow turn** diagnostics in the Experience Lab's two turn-orientation cases.
It has not yet produced meaningful camera movement on the current table layouts:
the ordinary four-player layout's requested 28-design-pixel horizontal shift
would overlap fixed controls, so the path guard leaves it stationary. The crowded
case also remains stationary. A stable layout with reserved travel space is
needed before a useful stationary/follow human comparison. That comparison has
not been reviewed or accepted; there is no production setting or changed default.

`TableApplication.BoardView` can request a small translation at a reported turn
boundary. Priority handoffs alone do not move the view. Only battlefield cards,
their board labels and connected presentation geometry participate. The hand,
portraits, player resources, Command/Library/Graveyard/Exile controls, stack,
decision dock and reader remain anchored. Zoom and seat orientation stay fixed.
Two-player and reduced-motion automatic follow remain stationary; an unsafe
path also leaves the view in place rather than concealing another seat or control.

Hover, reading, board pointer activity, a held pointer, dragging, a modal/focused
battlefield workspace, combat, stack activity or a required choice suppress or
interrupt motion. The current turn stamp is consumed even while blocked: closing
the reader or completing a choice does not cause a delayed shift. A later eligible
turn boundary can request movement again, subject to the same space guard. An
extra turn with the same desired framing does not repeat the movement. The lab
header's **Whole table** restores the stationary
view and disables following until **Follow turn** is enabled again. Opening or
resetting a case establishes a baseline before any subsequent turn movement.

Canonical `TableScene` coordinates remain separate from immutable `BoardView`
presentation pan/zoom. `BoardViewMotion` consumes public match/turn/active-player
identity, supplied time and interaction state. Card presentation applies the view
after canonical pose smoothing, then publishes matching draw and hit geometry.
Reader/returning-card transitions convert presentation spaces once rather than
applying the view twice. Path checks include card and label footprints against
fixed reservations; cards are not repacked during movement. `PresentationFrame`
and its copied `FrameObservation` include the effective view and enabled mode.
`TableWindow` retains its existing viewport/letterbox transform.

Follow controls submit no engine commands and change no priority, pass policy,
ownership or visibility. The authored ordinary/crowded journeys currently expose
the layout constraint; they do not demonstrate a successful follow experience.
The lab distinguishes **Follow: limited space** from **Follow: full table** rather
than implying that enabling the toggle guarantees movement. Finding the relevant
seat still depends on grouping, source feedback and explicit response ownership.
Reconnect and elimination need live-game review before any production proposal.
Zoom, rotation, seat swapping and per-spell tracking remain outside this increment.
See the [turn-orientation comparison](Mana-Table-Experience-Review.md#experimental-turn-orientation-comparison)
for the diagnostic captures and human review needed after the layout is ready.

The normal native Commander setup defaults to four seats or starts one human with
three AI opponents. Source composition now uses the external whole-seat policies
described above; the published installer still uses Forge strategy. A friends'
host can choose two, three or four seats;
three humans can play without filling a fourth seat. The builder's Test workspace
offers two- or four-seat Commander experiments. Existing non-Commander decks use
a two-seat AI setup.
The host of a friends' table can fill open seats with AI using the same compatible
opponent catalog, including a three-human/one-AI Commander game. AI slots are
separate from occupied human connections, show the chosen deck to every guest,
and ready automatically. Only the host can switch open/AI slots before play;
human readiness survives AI deck changes. Return-to-lobby keeps those AI choices
while humans ready again. Connected humans and mid-game departures cannot be
replaced by this control.
Changing total seats uses a separate host/setup operation bound to the current
table ID. It cannot remove an occupied human slot. Same-format changes preserve
selected decks and reset human readiness; compatible AI stays ready. The backend
does not renumber connected seats to fill a gap.
The Java API supports broader format/seat configuration, including two through
six Commander seats. The Mana Table lobby's size controls stop at four.

In the game-home source candidate, native startup opens the ordinary shared deck
stage, with Solo/Friends modes and library navigation. Choosing a mode or browsing
the library never imports a deck, hosts a table or readies a seat. The obsolete
welcome state, invisible input gate and `experience.json` loader/writer are
removed; existing files are ignored. Games open directly at their current
decision. `ControlGuidance` remains available to the explicitly opened F1
reference, with its own input scope; opening it preserves the underlying
decision and play policy and writes no first-run/completion flag.

Native priority controls offer a per-play pass preference until the player's
next turn. `AvailableActions` produces complete activation and casting lists alongside
the normal actionable card set. `PriorityAbilityPass` owns opaque handles for an
exact card timestamp and zone. Activations retain their individual ability key;
spells group the casting alternatives of one physical card, including alternatives
whose copied ability IDs change between scans. Its controller expires preferences at the
start of that player's next turn and revokes changed sources on the next scan.
Ignoring a play leaves its card usable and highlighted. The engine's
`canAutoPass` permission considers every other available action and treats a
partial scan as a reason to stop. Required decisions remain manual.

`MatchSession` projects available stops on the priority prompt and current
preferences in each seat's snapshot. Setting a preference preserves its decision
and board revision; Undo also works between prompts by updating the seat's copied
snapshot without reading a running board. The native dock places the setting
beside Pass, explains the selected ability, and keeps an Undo indicator visible.
`ClientSession` serializes Undo behind any in-flight pass and cancels further
buffered passes. Full control, Hold and saved phase stops retain precedence.

**Pass for now** is a separate explicit policy for empty-stack priority on an
opponent's turn. The engine issues a private `quietYieldToken` for a copied public
situation. Every `passUntilPublicAction` command supplies that original token and
the current session/prompt scope. The engine rechecks both at acceptance and on
the owned input thread; a revoked queued action restores the unanswered prompt.
Public state changes, interrupting events between snapshots, a new turn or a
required choice revoke the permission. Empty combat setup and another seat
choosing no attackers retain it; actual attackers, defenders and blocks remain
part of the baseline. Other required choices still revoke through public
decision ownership/class without disclosing their options.

The draw step marks its exact turn-based draw in engine movement/draw events.
An opponent's normal draw advances only the expected Hand/Library counts in
the copied baseline; visible faces, revealed library tops and all other state
remain compared. Effect and replacement draws retain ordinary interruption
behavior. History retains both movement and draw entries, with an additive
`interruptsQuietYield` flag (missing means true). A separate monotonic history
sequence and the shared native interruption predicate use that classification.
Draw triggers and their required choices still stop passing. Unchanged stat
recomputation and retained-mana refreshes do not count as actions.
`DecisionAdvance.RunQuietlyAsync` observes ordinary priority handoffs but submits only against
a current local priority prompt with that exact token. It never adopts a replacement
token or consumes targets, payment, searches or other required decisions. Hold,
Take control and manual game actions stop further quiet passes; an already submitted
command is reconciled before the connection is reused. Inspection pauses passing.
Routine background observations leave the control enabled and its pointer state
stable. Arming during a poll records local intent; submission waits for the poll
and revalidates the original token against the accepted state.
This policy is match-local intent, not a saved F6/end-turn preference, and does not
broaden the existing `canAutoPass` availability permission.

`TableApplication.Loading` tracks explicit operations separately from session polling and
gameplay replies. Startup stages advance only after each awaited engine request.
Setup commands acknowledge input immediately and own a scoped foreground surface;
game entry and host/join use the same full-screen table motif as startup. Routine
deck saves use inline feedback. A short minimum presentation time prevents fast
operations flashing or accepting clicks through the handoff; slow requests hand
off as soon as they finish. Failure surfaces retain the destination and require an
explicit Back or startup Retry. Retry reuses a healthy Forge process or drains a
failed process and its reader tasks before creating a new process generation.

`ClientSession` retains the last accepted replica and its synchronization time
after a failed request or a stalled poll. `NeedsRecovery` blocks commands and
Auto until an ordered fresh state arrives, while inspection remains available.
The recovery dock shows the age, reconnect state and whether the last action's
acknowledgement is uncertain. Reconnection observes the authority rather than
resubmitting that action. Queued priority-setting changes wait for recovery.
Local action failures remain acknowledged until dismissed or a new action starts;
a successful background poll does not erase them. Host/guest departure confirms
its consequence; an eliminated seat can watch or leave.

### Bounded match progress and input recovery

`MatchProgressWatch` gives automatic match work a 45-second monotonic progress
budget. New rules activity, actual input changes and staged selections count
as progress. Revision numbers, board publications and successful polls do not.
The player session and AI host share this reducer. Explicit human choices and
human-owned observation waits remain untimed; a closed pacing gate alone does
not excuse stalled automatic work.

The engine publishes optional `matchWaits` facts for actual unfinished controller
inputs and dialogs: owner, episode generation and whether the decision was
published coherently. Multiple simultaneous human choices are legitimate waits.
An unpublished input is automatic recovery work even while another human is
choosing. Its generation remains stable through publication loss and repair, so
unrelated activity cannot indefinitely renew its budget. These public facts carry
no options, card identities, decision IDs or command authority.

`matchReadingWaits` names only registered living human readers whose actual
delivery credit is exhausted. A human's presence or an `awaiting-observation`
reason alone cannot suspend the progress budget. Held bots acknowledge a newer
actual board even below the ordinary activity batch threshold, then reobserve.
Credit release refreshes continuation metadata for every seat, so an available
response cannot remain hidden behind a stale observation hold. Unchanged boards
neither repeat acknowledgements nor authorize a manual pass through human credit.

After the budget expires, a capable provider gets one bounded reconciliation
attempt. `match-progress-recovery-v1` republishes the existing unanswered input
under current ownership; it never passes, chooses, concedes, enables Auto or
replays an uncertain command. A fresh owned observation is required before
gameplay resumes. Unchanged successful polls cannot hide the interruption.
Provider timeout, repeated superseded reads and late completions are bounded or
fenced by the existing operation, session and engine-generation owners.

If safe repair cannot restore progress, the player retains the last board and
the existing recovery/leave controls. The AI host reports an explicit match
fault instead of waiting forever. This does not reconstruct corrupted rules
state or resume an arbitrary deadlocked JVM. Durable checkpoints and deterministic
replay would be a separate recovery mechanism. Human review of the changed
recovery text is **pending**; no controls or geometry were added.

`ClientSession.WaitForQueuedWorkAsync` is a passive owner notification for posted
callbacks and external observation ingress. It never pumps, accepts snapshots,
polls or dispatches commands. Closure wakes pending waiters, and canceling one
waiter leaves the shared queue signal intact. The mixed-game campaign waits on
both clients and its evidence FIFO until work arrives or an existing poll,
stalled-poll health check or match deadline is due. It retains the ordinary
50/120 ms poll cadence and strict five-second recovery threshold; event-driven
waiting does not create a second command or state owner.
The scripted owner follows the native loop's precedence: prepare work for the
accepted current decision before starting another due observation. A delayed
poll completion cannot starve that decision by immediately starting a new poll.

The Forge connection's observed command context also rejects a lower revision
within the same game. RPC read continuations may finish out of order; an older
response must not retire the displayed current scope or restore an answered
prompt. Equal revisions may refresh facts, a new match starts its own sequence,
and explicit lifecycle clearing still revokes all local command authority.
This ordering does not retry commands or relax current-offer validation.

| Project | Responsibility |
| --- | --- |
| `Mana.Contracts` | Catalog, deck, setup and match-connection interfaces; typed seat snapshots and commands; visibility enumeration and art-source contract |
| `Mana.Client` | Generic versioned replica, command scheduling, stale-poll protection, main-thread completion delivery and local artist asset loading |
| `Mana.Planning` | Contracts-only bounded funding solver and scoped resource validation shared by AI and human mana presentation |
| `Mana.AI` | Whole-seat policy, bounded knowledge, current offer mapping, strategy and automated-seat lifecycle |
| `Mana.Magic` | Phase language, legal-target interpretation, click/drag command construction, Auto priority, Magic card classification and Magic art provider |
| `Mana.Forge` | Process lifetime, protocol negotiation and Forge-to-contract mapping |
| `Mana.Renderer` | GPU replay, typed draw commands, CPU font metrics, immutable table layout, projection, motion and effects |
| `Mana.Game` | Headless application, interaction publication, card presentation, screen composition and thin native window |
| `Mana.Scenarios` | Versioned authored projections and isolated Experience Lab sessions shared with presentation checks; no Magic rules simulation |
| `Mana.Conformance` | Test-only semantic scenarios, canonical full checkpoints and first-divergence reporting for two engine adapters |
| `Mana.Client.Tests`, `Mana.Table.Tests` | Headless behavior checks and separate native test/automation executable |

`TableScene` describes battlefield groups, command cards, piles and hand placement.
Every projected battlefield occurrence retains its normal card presentation as
the field grows. The count-triggered text-tile renderer, its label measurements,
density flags and separate owner headers have been removed. Live games use the
same seat-facing card families at every count; the crowded-field window check
now uses that production path too. Wheel zoom and middle-drag pan the existing
board transform; Home returns to the shared table. These are local camera
gestures and never confer a game action. The hand, portraits and decision
controls stay anchored. A new game/viewer retires the manual camera.
Matching public-state
copies share small fans; every occurrence stays rendered and independently hit.
Each scene seat prepares group membership and occurrence lookup once. Effect
transitions and impacts use the same group front and members instead of rebuilding
groups from paint order. Focused tiles expose their displayed membership and art
pose through the same layout owner. Event attribution, departure visibility and
counter landing remain with their existing consumers. Long hands and
selection/inspection galleries still page. Release 0.2.39 introduced unpaged
battlefields at revision `c11a3094be6c95ba1bddbafbe54aa7ad8fe3a7db`; current packing
includes later changes. Inspect package metadata before attributing source
behavior to an installed release.
Painting and input use the same displayed pose. Card names never identify an
occurrence. Client inspection, effects and interactions enumerate the same allowed
views, so revoked information is removed consistently. Artist image loading is
separate from GPU texture creation; the default Magic provider is replaceable.

The table renders to a 1600x900 design surface, while setup uses 1600x1000.
`TableWindow` scales and letterboxes that surface into the actual backbuffer and
maps physical pointer coordinates through the inverse transform. A design-surface
capture does not establish physical-window readability. Review the actual window
at the supported small and large sizes as well as the underlying layout.
`Canvas` uploads rendered text through `BitmapPixels.ReadArgb32`, preserving
signed-stride row order and premultiplying alpha once, without an image-codec
round trip. `SceneMotion` caps pose smoothing after a hitch but advances its
bounded travel arc using the full finite elapsed interval.

The native setup's **Deck builder** opens after file or clipboard import and is
available for saved decks and new drafts. Its library, deck list and large face
preview share one workspace. `IEngineCatalog` exposes paged name/rules/type search,
color-identity and mana-value filters, deck creation/editing, undo/redo, text export, and
authoritative commander candidates/partner compatibility. Search is debounced
and runs independently of deck edits; generation checks discard stale results.
The contract preserves exact printing IDs, alternate faces, mana values and
color identities. The view provides quantity edits, Main/Sideboard moves, deck
filtering, commander roles, nonland mana curves, live validation and save retry.
Each saved edit returns structured engine issues with codes, affected sections,
and opaque printing IDs. The builder marks affected rows, explains the selected
card's issues beside its controls, and keeps deck-wide checks visible while editing.
Fixes, undo and redo refresh these annotations automatically. Save status remains
separate from deck conformance; neither requires a review dialog. Back to setup
returns directly to the lobby, where deck selection and readiness remain explicit.

`TableApplication.Decks` routes every mutation through the same readiness, persistence
and refresh path. Each native edit carries both the deck ID and revision; the
adapter rejects commands for a different active document or an older revision.
Opening the builder refreshes its document explicitly. Match setup preserves an
already-current editor; only selecting a different requested deck opens it.
Forge's `DeckCommanders` moves existing occurrences between Main, Sideboard and
Commander in one `DeckEditor` batch; replacing a commander returns the old card
to Main. Duplicating creates a separate persisted deck with identical printings.
The optional `IDeckTokens` port supplies exact token definitions and cosmetic
printing choices independently of playable catalog entries. `Mana.Forge`
negotiates `deck-tokens`; providers without it expose no Tokens control. The
native gallery uses existing `LatestRead` owners for deck/revision and selected
definition/page, rejecting late results and old hits. Full-face selection uses
the existing persistence session and Undo/Redo; there is no confirmation stage.
`Deck.tokenPrintings` survives detached match copies and seat synchronization,
while playable fingerprints, legality and test versions ignore it.
`DeckDocumentSession` owns token reads, revision-guarded edits and persisted
cosmetics alongside the existing deck document; the command host only dispatches.
Forge `TokenInfo` chooses the exact printing per token owner/definition at creation;
the adapter projects that actual image key rather than applying client-side art
substitution. Selected-deck `tokenPreviews` feed the existing preload queue.
Unknown token artwork stays readable without a same-name image guess. See the
[API contract](../../forge-api/README.md#desktop-transport-and-deck-commands)
for additive save and older-peer compatibility.
The optional `IDeckLibrary` handles saved-deck deletion and restoration. It binds
deletion to the saved bytes through `LibraryToken`, independently of the currently
open editor. The adapter negotiates `deck-library`; older engines hide these
controls. Deleted files leave the active library while retaining the same ID and
all workshop/analysis/test metadata. Restore receipts survive restart and never
select a deck over the user's current choice. Delete/restore require an offline
library with no active game; they do not silently leave a lobby or change readiness.
The same saved list feeds solo and network setup. Validation remains authoritative
in Forge, and invalid or unsaved decks cannot enter setup.

`Mana.Client.DeckPersistenceSession` owns the active document's save
acknowledgment, pending mutation and failure. Captured document/revision/generation
stamps reject obsolete responses. Admit an authoritative mutation before the
independent saved-library refresh: a failed list read must not discard a saved
revision or cause retries against an obsolete editor. The UI consumes this state
beside its return-to-play control. Commander pairing hints come from the
provider's rules metadata; only actual compatible IDs authorize selecting a pair.

Deck validation separates structural conformance from bundled format eligibility.
The editor, analysis candidate filter and match setup use the shipped format
definitions when available, with restricted-copy totals across printings and
playable sections. Considering is outside the playable list. Missing format data
stays unknown, and a successful bundled check does not assert live tournament
legality.

The native Build, Tune, Test and Results tabs share one saved deck and workshop
metadata. Analysis starts with useful defaults and exposes optional preferences
as questions. Its automatic land target uses the highest positive commander
mana value or turn three; an explicit player target takes precedence. Limited
availability combines entered pool names and unused Sideboard cards, excluding
Considering. Inferred defaults are explained without being saved as player choices.

Recommendation review retains the latest decision per suggestion and playable
fingerprint; Reopen returns it to undecided without deleting history. Results
retain the frozen list from each test. Read-only saved-list inspection and
section/name quantity comparisons never restore or save a deck. Question answers
remain the player's notes alongside observed aggregates. Each workshop dialog
owns its page state, so background lists cannot reset a source or history review.
Archidekt import/manual refresh requires a whole-list confirmation of quantities
and source-baseline effects before an existing token-guarded application. It
does not authenticate, continuously synchronize or write back to Archidekt.

`TableApplication.LobbyFlow` separates selecting, playing, readying and starting.
The deck chooser and builder return to the shared deck stage. Optional Deck list
reading is noncommitting; there is no Review/Confirm preparation gate. One solo
Play prepares the captured valid deck if needed, then starts it. In multiplayer,
the saved list is shared as soon as it is selected or changes. Selection and builder entry await
ordinary `SetReadyAsync(false)` before opening or changing a document. Browsing
the chooser or reselecting the current document preserves readiness. Ready is
separate consent, never an implicit result of saving or publishing a list.

`Mana.Client.ClientSession` owns the ordered `Lobby` replica. Only explicit
connect/disconnect binds a table; ordinary receipts and observations must match
that table and cannot lower its provider revision. Existing command epochs and
the captured lobby binding revoke older polls, including a same-table reconnect.
The UI does not retain an independent mutable roster.

`LobbyDeckSession` tracks which acknowledged saved document is shared, without
owning transport. Its identity includes the bound table, saved deck ID and exact
file token; an editor revision can restart on reopen. One generation-stamped
attempt reaches `ITableSetup.SelectDeckAsync(LobbyDeckSelection)` through the
existing command queue. The request guards the table and saved bytes; its receipt
identifies the public assignment. Failed persistence withdraws the old assignment;
a saved incomplete draft remains visible but cannot Ready or start. Failed
publication waits for an explicit retry instead of resubmitting every frame.

`SyncLobby` owns captured deck assignments and derives immutable public
`LobbyDeckPreview` values from them. Each seat's name, commander faces and readiness
come from that same provider roster, whether local, remote or AI. Assignment IDs
are opaque and unrelated to saved document IDs or game action handles. Main-deck
contents and detailed private legality diagnostics are not public previews.

`TableApplication.LobbyView` renders the four-seat roster, commander preview, saved/precon
chooser, optional Deck list, native invite entry, and connection details. Its hit
scopes include the active reader, selected deck, lobby revision, mode, readiness and
start permission. Scoped input cannot reach controls behind it. Friends Start
requires the local host's readiness and the engine's CanStart state. Builder edits
retain compatible selected AI opponent IDs when the updated deck is prepared.
Returning from a network game
refreshes the lobby before showing its controls; readiness must be declared again.

`TableApplication.LobbyDecks` shares the searchable chooser between saved/precon lists
and engine-owned AI opponent choices. Its read-only deck review browses the loaded
document by section, name, type and rules text, with exact-printing previews.
Browsing or reselecting the current deck makes no engine mutation and preserves
readiness. Entering the builder from a reviewed card first withdraws readiness,
refreshes the editor revision, and selects that printing in its original section.
`TableApplication.DeckPresentation` shares the main-deck curve and alternate-face rendering
between building and review. Search and page state participate in hit scoping.

Table social features use the optional `ITableSocial` contract independently of
`IMatchConnection`. `sync.TableConversation` owns a bounded 200-entry transcript,
stable participant IDs, display names and a monotonic social revision. The same
`SyncTransport` dispatch supplies the authoritative sender seat for local and TCP
connections; a client cannot nominate a different sender. Every social command
is scoped to its table ID, and ordered transport receipts prevent duplicate sends.
Names, text, message kinds, fixed emotes and rate limits are checked at the host.
Ready/deck/join/leave/start/return events share that transcript without changing
rules or game decisions. Names enter the existing RegisteredPlayer setup.

`ConversationReplica` rejects old/table-mismatched snapshots and calculates
unread state and local mutes using participant identity rather than reusable seat
numbers. Social polls and sends use their own asynchronous state, never the
game-command epoch or Busy flag. The native drawer uses a separate input scope,
consumes its own pointer area, and isolates text entry from gameplay shortcuts.
The rest of the table remains interactive. Full messages can be expanded, and
older pages retain an anchor while new messages arrive. Chat exists only while
connected to a human table; solo AI does not simulate human conversation.

Native hover highlights cards at their compact size. During ordinary priority,
clicking a visible hand, battlefield or command-zone card opens a persistent
410x574 reader. The same scene occurrence animates upright and is painted once;
its displayed pose supplies its hit region, while original hand slots remain
available for browsing. Clicking the same card or empty space, pressing Escape
or starting a drag dismisses the reader. Escape dismisses the reader before its
parent workspace. Pointer exit alone does not dismiss it or replace it with
another card. The reader retains the complete original card image. Source-aware
hosts expose concrete authorized actions beside the face, together with current
effective P/T, damage and typed counters. Reading has no previous/next pages;
unusually long action lists scroll in their adjacent area. There is no separate
Close card control. A hand drag begun on the enlarged reader requires 32 logical
pixels of deliberate movement, then shrinks the held face to 132x185 at pointer
offset `(0, -72)`. The former reader area permits a legal drop; the original hand
slot must still be left. Ordinary hand and combat drags retain their 9-pixel
threshold. Current UI/control scopes and engine permissions gate every drop.
Escape or right-click cancels a drag. Subtle corner marks share the legal-drop
geometry, and the held card lights when its drop is legal; there is no duplicate
narrow lane or large drop panel. Clicking still reads. An available hand land's
secondary Play land shortcut uses quiet text with hover feedback.
The local portrait and life total sit at the center above the hand, using the
same seat anchor as incoming combat lines, commander entrances and life effects.
The fan sits behind the portrait, with local battlefield ranks shifted forward
to leave room. Enlarged faces and state panels keep the local target area clear;
the portrait is painted after the hand so travelling cards cannot obscure it.
Revealed gallery faces use the same reader through an explicit click. Required
choices remain compact and use clicks for selection; right-click inspection
preserves the chosen set. Anonymous faces have presentation identities scoped to
the decision and original item slot; names never identify an occurrence. Paging,
search and Continue/Confirm stay available. Changing a choice's scope, page or
granted visibility removes its old reader or private inspection.
Pointer hover uses a neutral light rim, soft edge glow, dark separation and
corner marks without moving the card or opening a reader. Selection has a
separate gold edge and selection mark or ordered number; engine-authorized
availability uses a quiet blue edge. Pinned reading state is separate from
pointer hover. `TableApplication.Controls` shares the button and custom-surface
painting used by text choices, pass policies and phase stops. Resting
importance or selection stays separate from hover and pressed feedback.
Shield-only panel backgrounds do not advertise a clickable action. Source-aware
readers keep printed rules intact and place concrete engine actions outside the
card image. Reading and choosing an action remain separate. Human
acceptance remains open; see [Experience review](Mana-Table-Experience-Review.md).
Combat connections and pointer aiming share a straight, filled arrow in the
renderer: a tapered shaft, broad directional head and dark separation from card
art. Attacks are red and blocks blue. Endpoints use the displayed card edges or
portrait rim; short connections scale the head down, and aiming inside the source
card hides the arrow. The renderer contains no combat legality or input logic.
The battlefield groups creatures, support and lands. Ordinary cards carry an
attached strip for current power/toughness, marked damage and a compact dice/count
marker. The marker shows the leading counter amount; an ellipsis means additional
counter types, whose qualified names and amounts remain available in the reader
and inspector. Dense cells connect the thumbnail to its name and one combined
stats row; counter types share that row instead of adding detached rows. Only
matching public states share a fan. Connected metadata extends the same
occurrence's hit region rather than clicking through to a neighbor.

`PaintInteractionCard` shares this current-state presentation across source,
choice, stack, combat and allocation previews. `CardViews` resolves exact
public occurrence IDs against the current snapshot for display, including a
current face-down projection. It never matches printed names or changes the
original choice index, action handle, allocation threshold or reply. If an
occurrence is absent, only the face already disclosed in that current interaction
is available as a fallback. Power/toughness always comes from the engine and is
never recomputed from counters: continuous effects can change P/T while the
counter amount stays the same. Counter rows use the measured text height at the
current text scale. Text-only ability choosers also show the current source
preview. Inspection of an alternate printed face remains separate from
the current battlefield face.
Public player counters, progress and statuses share persistent seat ribbons and
paged context in the player inspector. `forge-game`'s `PublicPlayerStateRegistry`
declares typed public providers; the API forwards immutable snapshots and native
rendering uses their kinds and declared progress maxima. Current coverage is
positive counters, Speed, monarch, initiative and the city's blessing. New public
mechanics require a descriptor and visibility/lifetime review; private fields are
not discovered automatically. Generic `GameSnapshot.States` carries table-wide
mechanics, currently Day/Night, to persistent header indicators and a complete
detail view. Cached font metrics bound ribbons at 100%, 115% or 130% text.

Decision instructions use the rendered font metrics to grow upward above their
action buttons. Overflow exposes Read all for the exact current engine message.
Help pages are measured to fit above navigation controls and retain all text;
opening or paging help never answers the decision.

Public attachment references link visible battlefield occurrences by opaque
`combatId`, with face-down names/types redacted. Shared-table artwork fans, host
highlights and inspection show those relationships without treating attached cards as one
occurrence or recalculating the host's current characteristics. Grouping preserves
attachment differences so identical card names do not hide separate equipped
states. Phasing retains the public relationship; leaving visible zones removes it.
Cards publish typed `PublicState` descriptors from the engine's effective keyword
view, including qualified costs, protection restrictions and repeated instances.
The engine copies descriptors before keyword-set deduplication; older published
snapshots cannot change when an ability changes. Native presentation recognizes
some keys for familiar icons and uses the engine's label/detail for every other
ability. No native keyword allowlist determines whether an ability exists.
`Card.States = null` supports older adapters through `combatKeywords`; an empty
typed array authoritatively means no current descriptors. Grouping includes the
complete typed state, so different Ward costs or protection qualities do not
collapse into the same fan. Long qualified labels keep a compact table marker
and remain complete in inspection. Public face-down characteristics do not
expose printed identity, text, artwork or hidden abilities.
Familiar keys drive distinct markers for flying, reach, trample,
first/double strike, deathtouch, lifelink, menace, vigilance and indestructible.
Summoning sickness has an hourglass marker. On ordinary projected boards, flying
raises the same card pose used for hit testing and combat arrows, with separated
shadow and air trails; reduced motion keeps its height while stopping idle
movement. Dense cells use compact state markers without lifting faces into
neighboring labels. Losing an ability
or removing counters updates the existing occurrence, without interpreting
printed rules text or retaining markers after the projection revokes them.
Reduced motion uses the same poses without tweening. A reader's concrete action
submits only the current engine-owned handle; a legal hand drag remains an
alternative. Older adapters without source actions retain their existing reader
tab. Zone browsers and inspection retain explicit use actions. Required card
selections and combat keep direct clicks; source-aware mana payment permits
reading a mana source before choosing its actual ability. These surfaces
still have different reading and selection gestures, which need review together.
Card choices may include an optional `cardId` linking a currently visible
battlefield, command-zone or own-hand occurrence. `TableChoices` validates those
links against the current snapshot. Eligible table choices stage their engine
indices on the original cards and use the normal action button (or Space) to
confirm. Ordered sets require battlefield links and at most twelve choices;
larger sets and ordered hand/command choices use the numbered gallery. This
changes the choice surface, not which battlefield cards are rendered. Unordered
sets retain their existing routing without that twelve-item limit. Ordered
choices use click order; minimum/maximum counts come from the engine. Their task
line reports the count, order requirement and selected total without a repeated
click tutorial. Gallery faces remain anonymous, and library searches, private
reveals and non-card
choices retain their chooser.
Selecting a gallery face retains its compact geometry. Card selection decisions
collapse an existing reader so it cannot intercept the next adjacent choice.
Selection uses the original prompt-scoped index, independently of names and reflow.

`ISourceActions` is an optional, capability-negotiated engine boundary. A lazy
`matchSourceActions` query runs on the input owner, preserves the current prompt
and board, and returns opaque handles plus genuine action descriptions for one
disclosed source. The catalog is separate from the conservative Auto-pass scan,
which intentionally excludes mana abilities. `useSourceAction` validates the
exact input, source instance, game version and handle before calling the engine's
existing priority or mana-payment ability path. Costs, targets and resolution
continue through Forge. No native rules-text parser determines legal actions.
An optional expected revision correlates the read to its observation without
advancing the board. A cost preview requires the reply's exact revision; a stale
reply cannot paint a funding witness or retain current execution authority.

`Mana.Client.SourceActionSession` owns read-query coalescing, catalog freshness and
scoped reply creation; `TableApplication.SourceActions` supplies the current
readable occurrence and presents that session's state. Action hits include their query
generation and binding so a held press cannot activate a refreshed first option.
An optional provider-authored `SourceAction.QuickMana` describes only supported
tap-only mana outputs on that same offered action. The native double-click
gesture and pointer chooser use this ordinary catalog, never the automated-seat
port or a rules-text parser. A selected output must equal a current advertised
bundle and uses the existing `UseOfferedAction.ManaOutput`; provider admission
and execution still validate the exact input, source, action and output. Missing
or unknown metadata keeps ordinary inspection. A pending gesture remains bound
to its physical occurrence and publication. A bounded retired click can consume
the matching second release without retaining action authority; it cannot fall
through into an unrelated current activation. An accepted submission fences the
whole publication, including other grouped copies, until a concrete fresh
context arrives. A request acknowledgement cannot authorize replay. Manual
tapping takes control before gathering floating mana.
The selected canonical occurrence is composed by `SourceActions.View` using its
complete original face, with current counters, P/T, damage and authorized action
rows alongside it. Rare overflow scrolls without replacing the face or paging
through rules and actions. A genuine empty result gives
no invented action. Only an explicit unsupported-method response from an older
table host disables the optional capability; stale queries do not.
Graveyard and Exile zone browsers support the same current-occurrence reader;
reading preserves the browser until an explicit use action. Eligible hand-card
placement options, including Gaea's Touch, retain the existing `HandPlacements`
and `UseHandPlacement` route, followed by Forge's required card selection.

`GameSnapshot.PlayAccesses` separately describes this viewer's retained cast or
land-play permissions from disclosed external zones. Each entry references its
actual zone owner, zone and occurrence; routes carry an engine identity, visible
granting source and description. `CanStart` means the current engine input permits
initiating that route, not that mana payment will succeed. Route IDs never become
command handles. Permission membership can persist while another player acts or
a required choice suspends casting, and disappears when the grant expires.

Forge separates ability variant generation from current timing/payment filtering
for this projection. Existing legal-action consumers retain their original
filters. The native decoder requires each referenced face to be disclosed in the
same snapshot and rejects stale, hidden or contradictory references. No extra
faces, library order or inferred permission cross this boundary. Older producers
that omit the additive collection retain ordinary zone inspection.

`TableScene.PlayAccess` prepares adjacent card fans without changing hand
membership or ownership. Groups retain their zone and permission-source identity;
multiple routes do not duplicate a card. The plan owns its footprint and the
nearby priority-control reservation. The hand retains all occurrences, with no
eleven-card page boundary. Explicit expansion prepares `CardSpreadPlan` over the
same canonical cards. Its world arrangement, overview and focused `BoardView`
share one pure layout for hand and access collections; camera navigation changes
neither actual zones nor the other seats' layout. Source packets keep their full
captions and artwork. Large collections open at play distance, with a deliberate
overview instead of automatic shrinking. Camera painting and input cover the
same full-width table band. Only occurrence IDs and world poses are retained to
detect reflow; membership/layout changes restore ordinary scene motion.
Returning restores those same
cards to their anchors through the existing presentation owner. The spread is
not an overlay dialog, a second renderer or another source of action authority.
Reading and dragging reuse the ordinary card/source-action pipeline, including
current-scope revalidation. A drag retains its original expanded anchor and must
leave it before commitment. A played occurrence then travels from its actual
displayed position into the stack. There is no access scrollbar or hand paging.

For five/six seats, prepare owner identities against the fixed source pocket
first. Complete the access fan against accepted text, actual hidden backs and
hand-count captions, then prepare collection/camera/priority from that final
scene. `TableScene.PlaceAccessBesideHand` and `CardSpreadPlan.ReanchorAccess`
copy the physical access anchors while preserving world-card identity and
camera state. The final priority placement includes those actual access pieces;
the old access-preferred position cannot overwrite its collision result.

The same collection owner also handles deliberate Graveyard/Exile pile
inspection. `CardCollectionTarget` is a closed local family for hand, access,
one source packet or a public zone with a typed owner/zone reference. It is not
a rules target or command. Public packets use current disclosed zone members in
engine order and the actual pile as their origin; counts cannot produce faces.
Current reading policy permits inspection only for that exact public collection
during an existing required task. A new required task returns control to its
normal decision surface without discarding the current draft. Folding retains
only IDs/geometry and re-resolves current disclosure/location before composing
the return through the shared card owner. A card also present in an access fan
has one painted occurrence and returns to that current fan anchor. The Command,
library, private-hand, stack and required-choice readers keep their separate
semantics; this does not turn disclosed zone membership into play permission.

A released play can await its one pending source query without submitting a
speculative action. The retained intent pauses automatic passing and is cancelled
by changed scope, permission, disclosure or a new explicit gesture. Submission
uses the exact returned offer; multiple routes require a choice. After acceptance,
only the disclosed card's presentation pose can survive a prompt-free resolving
observation. Its previous command authority retires immediately. Face-down foretell
disclosure is outside this slice. Modal cards retain their existing two-face
reader and face-naming action; the access fan represents the physical occurrence,
not a new per-route face preview.

Target choices use the provider-neutral `TargetSelectionPayload`. Their
source is highlighted on the table, pointer aiming links it to legal cards or
portraits, and the dock retains engine-permitted cancellation without calling a
mixed card/player decision "Choose a player" or synthesizing a stack card.

Its optional immutable `TargetSelectionProgress` reports the exact selected count
and selected public player IDs inside the controller's private prompt. Forge
copies those facts from the actual target collection into the existing decision
capture; the native decoder validates their shape and registered player IDs.
Missing progress remains unknown. The existing dock projects the current
count/range, selected names and explicit completion label without a local target
draft or a private AI observation. The engine's completion and eligibility gates
retain command authority; even known zero does not complete an optional choice.
Payment, resolution and other decisions carry no target-progress object.

Counter-cost selection can carry a validated `CounterPaymentContext` with total
and remaining allocation. A subsequent `OptionsPayload.CounterPayment` describes
the exact donor separately from the activating source, the debit of that one
choice, and the exact offered type indices/labels/available quantities. These
are immutable descriptions, not action handles. Face-up donors use current
disclosed identity; face-down battlefield donors retain only their anonymous
public position. `ChooseOptions` still answers the original scoped choice.
Older engines without these optional fields retain the generic choice path.

The counter workspace uses the existing source/donor occurrence and measured
action placement. Choices remain on the table with current quantities beside
the donor, rather than acquiring a gallery. Pending allocated counters are not
subtracted from projected characteristics. The engine's completed payment
publishes the real counter/stat changes; inspection retains the affected card's
own receipt while deferring unrelated bursts. Placement protects the source
before minimizing overlap with other battlefield objects.

The shared contract has fifteen sealed payload variants. Priority has pass
permission and optional ability offers; choices have indexed options and a
validated selection range; allocation has normalized recipients and explicit
constraints. Those fields cannot be combined into an unrelated decision. The
former flat field bag, task enum and independent ordering/numeric flags are gone.
`Mana.Forge` validates the private task and constructs this contract directly from
the immutable JSON frame. It no longer rewrites a mutable JSON tree into a match
snapshot. The same observed frame owns source-query authority and command scope;
failed decoding revokes both. `expectedTask` is encoded only at the final wire
boundary. No native component parses prompt prose to recover game meaning.

`DecisionDockPresentation` prepares the applicable surface, reading permissions
and typed selection once for the local owner. `DecisionSession` retains that
presentation and only the draft applicable to its payload. Gallery layout and
source placement have dedicated owners rather than sharing the general overlay
switch. Commands still validate current scope and provider permissions at use.

Number entry can have explicit bounds or no published range. Forge's numeric
textbox publishes an initial value without bounds; the adapter preserves that
fact instead of inventing limits. Allocation units, minima, caps, lethal thresholds
and recipient identities belong to `AllocationPayload` and `AllocationRecipient`;
shared constraints validate both command admission and the editable draft.

`LibrarySearchTarget` carries the destination and public exact-name criterion
while the player target remains unresolved. `LibrarySearchOffer` names the chosen
library's actual owner at confirmation. Neither authorizes private contents or an
answer. The rules effect carries this context through
the human-controller input instead of dropping it at a generic confirmation.
`OpeningHandContext` likewise comes from the active mulligan policy. The UI owns
source/library/hand placement and peer alternative controls; the engine retains
target legality, search optionality, hidden information and redraw policy.

`TableApplication.AbilityChoices` handles genuine later single-select
`AbilityChoicePayload` choices beside the actual source occurrence. This includes abilities and
casting modes. Pending engine input is separate from visual overlays: the table
and source reader stay available while unrelated gameplay commands are blocked.
An explicit action click submits its original index; optional Cancel submits an
empty choice. Inspection and outside clicks never answer the prompt. The source
must be currently disclosed before its board position is used; an embedded
historical source alone cannot establish a live board anchor.
If that occurrence is not displayed, actions use its current zone or controller
as context. Opening an ability does not manufacture a stack copy. Choosing the
action collapses the reader so the engine's resulting board state is visible.

`TableApplication.Allocation` presents numeric assignments using `AllocationGuide` and
the engine's source, units, recipient occurrences, limits and optional required
amounts. Each row keeps public art/name/seat, current stats, marked damage,
counters and the proposed amount visible. Detail inspection preserves the draft.
Confirmation copies a fresh scoped `values[]` reply in original recipient order.
The UI never computes lethal damage or predicts death; an engine-provided
threshold constrains assignment before the defender only where supplied.
`HandPlacements` likewise consumes projected hand/source/target handles rather
than recognizing printed card names. Its real gesture can lead to an engine
source choice or later required input, which remains a separate scoped decision.

Auto uses `Mana.Client.DecisionAdvance` through the same seat connection locally
and over TCP. It drains engine-authorized empty priority windows, publishing only
the next actionable decision, visible checkpoint, or bounded wait (350 ms / 32
passes). Engine rules and every command receipt still run in order. Duplicate
prompts are not resubmitted; stale revisions and retired-session results are rejected.
Hold, Full control, changed stops, typing, inspection and pointer gestures cancel
further passes; an already submitted command is reconciled. Required decisions,
including blocks, payment and cleanup, are never consumed by Auto.

Auto and explicit waiting use one bounded executor and one `ClientSession`
cancellation/acceptance lifecycle. Auto has two distinct authority paths:
`CanAutoPass` permits `AutoPassPriority`; an original quiet token permits
`PassForNow` over unchanged empty opponent windows even with a playable instant.
Explicit Auto pass can use that token on either player's turn. Tokens never
broaden ordinary `CanAutoPass`, and each path retains its own submitted-prompt
history. The session still owns submission and reconciliation.

Renderer-independent `Mana.Client.PriorityAttention` observes public interruption history,
the stack-interruption fence and replacement quiet tokens before physical input.
The game and ordinary connected-player qualification each own an instance of
the same attention state machine and use its automatic-Quiet start predicate.
The driver retains the original window token through `QuietPriorityPolicy`,
records NoResponse and Quiet provider grants/pass certificates separately, and
does not count consent metadata as an accepted scripted gameplay input.
New work blocks silent quiet rearming until the player explicitly acts or passes;
acknowledging one displayed response does not acknowledge a new action arriving
in flight. A new turn establishes a new quiet opportunity. Normal engine-authorized
Auto may continue when no response is available, with existing readable pacing.
Reading pauses continuation without answering anything. Take control also holds
Auto for the current turn; deliberate Resume Auto or enabling Auto can resume it.
The prepared decision view projects saved Auto and a temporary hold separately,
so the visible start/resume label and named mode control agree. The HUD owner
places the priority surface and complete mode target after seat identities and
reserves both actual bounds. A preferred mode slot cannot displace a player name
as fixed scene furniture. An admitted explicit
quiet start enables saved Auto only after first-land confirmation. Its immutable
presentation receipt covers the current known announcement prefix and presentation
generation for the first serialized request. New/deferred material, a changed
presentation generation or scope falls back to ordinary reading readiness.
Consuming or retiring that one receipt does not alter ordinary Auto pacing,
engine quiet-token authority or response consent.
An accepted single `PassPriority` can retain one exact top-stack response receipt:
the observed game/viewer/revision/decision must match the submitted command and
its current published permission. This receipt records the stack occurrence,
execution, targets and interruption fence; it is never an action handle. Only
correlated resolution/complete changes and a retained terminal resolved execution
can carry it into an empty stack's fresh quiet permission. Completion can arrive
before the local priority offer, so that proof survives the intermediate resolving
publication. The eventual automatic pass still requires the new current decision
and provider-issued quiet token.

A newer cast or child trigger, required choice, older remaining stack item,
changed fence, history gap, missing execution data or uncorrelated public change
retires this receipt and preserves attention. An execution's parent relationship
does not extend the acknowledgment to its descendants. Playback mode changes
clear local attention separately; they do not pretend that a stack response was
submitted. A current empty-window pass after resolution can acknowledge that
window, but a stale command cannot retroactively acknowledge the earlier action.
The UI never arms Forge's engine-owned end-turn latch: that legacy protocol route
has no native cancellation/status contract. Compatibility retains its semantic
command, while the current player journey uses individually authorized passes.

`StackResolutionIntent` adds a separate finite policy: capture the current exact
stack occurrences, their order, controller, kind and targets, plus game/viewer,
turn/phase and `StackInterruptionVersion`. It issues only currently offered,
fenced `PassPriority`; it does not broaden Auto or reuse quiet-yield tokens.
Surviving entries may form an order-preserving subsequence. A new entry,
retarget, required choice, provider intervention, scope boundary or exhausted
queue retires the intent. Mutable source characteristics do not. Each actual
effect boundary returns to presentation; reading pauses a batch while Take
control ends the intent. Cancellation reconciles one already-sent command.
The Java adapter checks the fence at acceptance and again at execution to catch
an action or required choice that appeared and disappeared between observations.
Older providers without the fence cannot arm this feature.
The single-response receipt above does not cover this batch executor's terminal
handoff. If a response remains available after a captured batch finishes, an
additional attention stop can remain. Extending that handoff requires an explicit
captured-queue completion receipt, rather than treating the mode toggle as consent
for later work.

`FiniteResolutionIntent` composes two separately captured permissions: priority
yielding for an exact queue and, only after an explicit additional gesture,
negative answers for one provider-certified optional payment family. Mixed
queues retain a distinct decline subset. Structural `StackRepetition` and
`OptionalDeclineOffer` facts bind source incarnation, rules structure, recipients,
actual producing execution, payer, complete supported cost terms and input
lineage. Names, formatted text and a common budget root grant no authority.
Unknown or changed facts stop the continuation. The first supported negative
family is optional mana-only trigger costs; this is not a generic choice solver.

Providers may advertise `FiniteStackYieldState`. The closed command family adds
an exact current-priority grant and an out-of-prompt, grant-bound revoke. Java
stores at most 256 captured executions for that seat, rechecks queue membership,
turn/phase, actual priority-action and owned-choice fences on the input thread,
and uses the ordinary rules input for every pass. Other seats grant their own
consent. A grant never pays, declines, selects or controls another seat. Supported
captured optional costs pause it; only the exact negative completion can resume
it. A new response, unsupported choice or transport-generation change revokes it.
Legacy providers keep the bounded client executor without claiming fewer RPCs.

Explicit Resolve these and the existing captured optional-decline gesture
acknowledge the current presentation through `MatchPresentationLifecycle`.
That owner releases only the current `PresentationPacing` deadline and known
`StackArrivalPresentation` announcement prefix; grouping does not restart an
existing animation. New arrivals and announcements awaiting reading metadata
are not acknowledged. The finite/legacy continuation may therefore dispatch its
first current command without another reading delay, while ordinary Auto's
`Ready` gate still waits for the ordinary queue. This local acknowledgment is
not an engine receipt, a progress outcome or consent for future effects. It
changes no command, protocol, Java rules or AI policy.

`ClientSession` owns the single command lane, queued revocations, recovery and
immutable observation delivery. Reading/Take control withdraw server consent;
an already sent operation is reconciled. Reset and close cannot resurrect an old
snapshot to acknowledge its revoke. Match-changing operations use the explicit
`RunMatchOperation` boundary; catalog reads do not gain mutation authority.
Missing or malformed revoke evidence remains uncertain. Grouped announcements
are presentation membership only: actual execution outcomes and event-time
public facts remain the authority for progress and history.
The worker policy's completion is not a presentation publication. An external
pump can accept an earlier FIFO prefix after the worker has already stopped.
GAME keeps the finite presentation reserved until the command lane's queued
receipts and completion are accepted; explicit Take control remains immediate.
Automatic retirement checks this boundary after evaluating continuation as well
as when the policy was already ended. A policy can end during that evaluation;
its result is then Continue, Await accepted publication, or Retire. Local
negative fences still withdraw immediately rather than waiting on presentation.
`FiniteResolutionProgressProjection` separately captures the queue and optional
subset, then consumes only owner-accepted snapshots. It retains confirmed
terminal outcomes across history eviction and rejects stale, foreign or changed
execution identity/outcome evidence atomically. Displayed counts never read
the worker's mutable progress. A retained projection can reconcile an operation
already sent after manual control returns; it grants no command permission.
If Reset has retired the game before negative cleanup becomes uncertain, an
explicit `RunMatchOperation` may reobserve its exact pending revokes. Only when
all are acknowledged under the current command epoch and the replica remains
empty can it clear that cleanup uncertainty. It cannot restore the retired
snapshot, replay an action or clear a live game's unrelated uncertainty.
Per-audience execution and activity projections retain grant members and proven
parent-linked descendants so a fast burst cannot outrun the ordinary history
tail. Additional retained activity and descendant metadata each have a 4,096-item
bound. Overflow stops further automatic passes and reports a history gap; one
rules resolution can itself exceed a storage bound, so complete retention is not
claimed in that case. New consent replaces that bounded pin set. Hidden events
are never admitted merely because their execution is related to a public source.

`CombatAssignmentPreview` computes a bounded one-to-one pairing over disclosed
current legal edges. `CombatAssignmentIntent` applies the reviewed exact pairs
through the same finite executor using fresh ordinary toggles. It preserves
foreign assignments, stops on changed declaration/membership/permissions, and
never confirms combat. Individual pair eligibility does not prove the whole
declaration legal or strategically desirable; engine validation and the player's
separate final confirmation remain required.

Forge's actual input publishes `CombatInputState` as the sole offered combat
domain. The adapter binds it to the exact input, owner, input sequence and rules
version; unknown or invalidated facts withhold the executable decision until a
fresh input callback. A private block-domain factory reuses pure blocker and
attacker/defender subqueries only during that one immutable publication. The
query cannot escape or survive a mutation. Pair commands use the existing
sequence-checked input primitives and ordinary live rules predicates; the
projection never substitutes its retained domain for command validation.

`StackWorkloads` is a source census over current entries, including interleaved
triggers. Exact physical source, controller, effect and target identity bound a
cohort. It never reorders or combines engine effects. The actual first entry
alone determines NEXT, and expanded references retain real absolute positions.
Pending counts are work counts, not forecasts of counters or damage: Pir's
replacement is a concrete case where one trigger creates two counters. Actual
settled characteristics and typed event receipts remain the result authority.

`PresentationPacing` pauses for visible events, not empty phase changes. Board
changes get 1.1 seconds, ordinary stack changes 1.25, targeted spells or retargets
2.5, resolution 2.6, combat/damage 1.6, and turn changes 1.2. Repeated polls and
new decision handles do not extend a beat. Real choices remain immediately
available during animation. The dock has one stable following state for automatic
empty windows and waits; Auto, Hold and phase stops use a match-scoped input
identity so prompt churn cannot cancel those clicks.

`CardActions` retains availability highlighting and legacy inspection routes.
Source-aware readers use engine-owned action descriptions in the live card's
adjacent action area. Neither path infers playability from rules text.
Stack projections include viewer-safe card/player targets (including subabilities).
`TableApplication.Priority` composes one effect surface per actual stack item.
The expanded row normally leads with `StackItem.Text`, a source thumbnail, controller,
order and reported targets with direct arrows; later items retain ordered rows.
The surface fits measured content. Its background has no hit or hover fill.
Only overflow and secondary-effect summaries open complete effect inspection
by the exact current item ID. Genuine stack-target decisions retain their engine-owned
selection path. The former separate stack-card copy, Details button and stack-count
opener are removed. Payment and recipient source context remain separate from the
actual pending effects. Human acceptance of this iteration remains open.
`TableApplication.PendingReferences` makes the source art/name and individual
target names references to their public cards. Hover highlights the actual
displayed battlefield face when present and shows a full read-only card with current stats and
counters beside the effect. The preview holds its position while being read,
shields the cards underneath and offers no actions; canonical card poses and hit
regions never move. A player reference highlights the actual portrait instead.
Auto pauses while a card reference is being read. Visibility and the current
stack-item identity bound the reference's lifetime.

Optional `Decision.Effect` and `StackItem.Effect` carry the same typed pending
damage context. `forge.api.PendingEffects` copies only allowlisted constants,
captured trigger amounts and paid-X bindings; target-dependent or unknown values
remain null. Every amount precedes replacement and prevention. Captured counter
context is omitted when its card recipient cannot be disclosed. Only standalone
simple targeted damage replaces the full description; chained, conditional and
unmodeled effects retain their existing presentation. Captured counter
additions retain their authorized recipient and increment, independently of its
current total; the renderer never evaluates rules strings or subtracts totals to
recover them. Single, per-recipient and divided-total amounts stay distinct.
`TableApplication.PendingValues` replaces the typed targeting prose with a
source-linked value and full counter-origin context, plus an attached board
receipt when space permits outside card faces. Required target limits and
confirm/cancel permissions still come from the current prompt. The same value
body appears in the existing stack face. Source/origin hover reuses read-only
reference previews, bounded by the current decision or stack item and its
disclosed faces. This context is not a game command or a resolved-damage event.
The smaller target-adjacent marker retains the `base` qualifier and tries free
recipient gutters, then arrow gaps, without covering card faces or controls.

The responder band states `Your priority` or names the actual priority holder;
it does not frame holding priority after your own action as a reply to another
player. `TableApplication.PendingConnections` binds a gold source → effect link
only to a currently disclosed, displayed occurrence. Red effect → target links
use current card poses or player portraits. Same-side ports follow the endpoints'
vertical order; adjacent cards move a port to a feasible edge position without
reversing that order. `PanelConnection` routes stay outside the complete panel,
including its responder band and later rows. Missing live source occurrences are not
reconstructed from the stack's retained source face.
`MatchActivity` retains public resolution descriptions and spell rules, plus
token arrival names. Routine successful resolutions and draw/shuffle outcomes
remain in History rather than opening a detached result panel over the table.
`ActionFeedback` still retains resolution details, and an engine-reported failure
can produce a timed notice. Recent changes are reported without inferring causality.
Typed resolution outcomes distinguish resolved from not resolved. Actual public
draw/shuffle events supply counts; a library-to-hand movement alone does not
produce a draw cue. Repeated snapshots do not replay those event IDs, and absent
legacy outcome data remains unspecified rather than inferred from message text.

The optional `ActivityEntry.Impact` (`impact` in JSON) carries actual event-time
damage, a signed life change or one reported battlefield movement. It is separate
from `Decision.Effect` and
`StackItem.Effect`: base damage can be three while the engine reports two dealt
after prevention. Damage identifies its recipient explicitly; the legacy
activity-level card ID is not a reliable recipient. Source references are
optional disclosed occurrence IDs, not a resolution/ability identity. No client
joins an impact to a pending effect by its name, amount or neighbouring event.
Damage, life loss and marked damage remain distinct; infect and loyalty loss do
not authorize the renderer to subtract from life or current P/T.

Physical source/LKI control (`SourceControllerId`) and the producing ability's
controller (`Cause.ControllerId`) are separate copied facts. A movement's
`RecipientControllerId` retains departing control, not destination ownership;
its `FromZone`/`ToZone` can remain useful after concealment removes the card anchor.
Neither AI history nor presentation resolves historical ownership or removed-card
value through the current board. `PublicActivityFacts` validates disclosed seat
IDs and typed zone transitions while permitting departed historical occurrences.
Older/missing source, cause and rule metadata remains explicitly unknown.

`ImpactFeedback` consumes the shared accepted activity batch and expires its
short cues without extending them on polls. Baselines and history gaps come from
`PublicActivityCursor`, rather than another independently maintained event cursor.
It revalidates recipient visibility against the current snapshot. Public
graveyard/exile departures retain an occurrence; a hidden transition revokes its
anchor, and an anonymous battlefield recipient acquires no disclosed face.
Older hosts can retain an observed life-total transition without an invented
damage amount or source. Typed impacts suppress the duplicate marked-damage
cue; formatted activity text is never a numeric fallback.
`TableApplication.Impacts` places actual damage/life receipts beside the current
recipient or its brief public departure, preserving current characteristics and
life totals. Same-observation receipts can aggregate actual amounts for the same
recipient/kind, without attributing the aggregate to one inferred source.
Equal per-copy amounts across a displayed group share an `each` receipt with
exact affected-subset membership; different amounts remain separate, never
summed into one hit on the front card. A newer observed burst replaces that
recipient's older transient cue while retaining both in History. Covered or
offscreen focus occurrences cannot reuse their old whole-table positions.
Retained public event text and details remain available in History. This damage-result path is
source-only pending release verification and human review.

New public battlefield occurrences receive arrival cues. Departures to public
graveyard/exile travel briefly from the former position to their actual public
pile; reduced motion places the cue at that pile. Hidden transitions
immediately revoke it. No extra game rules or multiplayer-specific path is added.
Reported counter changes use their engine-supplied cause and exact affected
occurrences. Feedback travels from the source as a small spark and lands at the
owning card's actual counter marker. Brief signed increment receipts include the
counter property (the familiar +1/+1 type uses the settled badge's counter glyph),
retain per-copy versus affected-subset meaning, and reserve
free space outside faces, current totals, P/T, focused tile details and decision
controls. Hovered recipients and local fronts take precedence when space is
limited; a blocked receipt never hides a permanent or its settled state. Reduced
motion keeps static increments without travelling sparks. This presentation does
not infer a cause from neighbouring timestamps or add the reported delta to a
card's authoritative current stats. The new receipts are source-only; their
clarity and comfort still need human review, and the crowded whole-table layout
remains an open design problem.
`TextureFiltering` builds GPU mipmaps once per loaded image; anisotropic card
sampling handles angled minification, and table surfaces request 4x MSAA.
Full-resolution artwork and rendered rules text remain available for inspection.

The source-only artwork residency policy admits checked PNG/JPEG dimensions and
encoded lengths before GPU decoding. `CardArt` accounts complete RGBA mip chains,
evicts unpinned LRU entries and bounds resident payload, transient upload peak,
texture count, queued bytes and metadata. `DrawingFrame` inventories its texture
references. Window composition pins the exact completed frame before releasing
the previous one, and Draw consumes that retained frame/lease pair. Mandatory
roles and optional captures have separate fixed quotas. Shutdown revokes every
lease before disposing textures. Queue, source-held and device-upload byte
counters exclude decoder/source copy buffers and driver allocations; they are
not total CPU/VRAM measurements. See the [residency design](Mana-Table-Artwork-Residency-Design.md).

The source-only U1 update workflow belongs to `TableWindow` composition through
`AppUpdateSession`. `TableApplication` borrows one revocable `AppUpdateViewBinding`;
retiring it cannot cancel an accepted download or retain restart authority.
One completion slot and one coalesced progress slot feed a composition pump after
application update, using fresh install blockers. Byte-only progress preserves
control scope. Close fences commands and joins actual provider work independently
of Game/session callbacks; Program retains provider disposal. This preserves the
existing possibly indefinite join for a noncooperative SDK. It supplies no live
assembly loading or authenticated live-update store.

Native updates are separate from engine commands. Supported managed installations
use `IncrementalAppUpdates` and the pinned Velopack SDK for selected full/delta
packages, verified preparation and explicit restart. The user chooses when to
download. Older installer clients retain `GitHubAppUpdates` and the compatible
Inno bridge through `WindowsUpdateInstaller`; the bridge establishes the managed
layout before patch updates become available. Stable checks require a versioned
release package. Preparation verifies exact source/artifact identity; restart
requires leaving the game/friends table, completing work and saving the deck.
Profiles remain outside installation roots. The
[release guide](Mana-Table-Releases.md#compatible-migration-and-portable-copies)
defines supported layouts, migration and update verification; a portable or
legacy path must not be described as already using the managed SDK.

`TablePresence` turns public hand/library counts and life changes into seat cues.
Opponent draw cues contain no card identities; the local hand animates only its
authorized visible cards. `SceneMotion.Hold` keeps direct manipulation attached
to the pointer, then continues from the held pose when a new snapshot arrives.
Spells rise into the central response area before settling onto the battlefield.
These effects never submit input, postpone snapshots, or hold game priority.
Reduced motion skips travel, entrance delays, anonymous draws and impact rings.

The [rules-provider boundary](#rules-provider-boundary) supports selecting another
backend while retaining the native client. The conformance runner requires
canonical occurrence aliases, controlled random outcomes and complete rules/seat
checkpoints from each adapter. A complete Forge rules-state oracle remains
separate work from the existing test-only seat-view audit.

```mermaid
flowchart LR
    Native[MonoGame table] --> Client[Mana.Client and Mana.Magic]
    Native --> Planning[Mana.Planning]
    Client --> Adapter[Mana.Forge adapter]
    Adapter <-->|private IPC| Host[DesktopEngine]
    Host --> Connection[SeatConnection]
    Connection <-->|local or TCP synchronization| Table[MatchTable]
    Table --> Seats[MatchSession per acting seat]
    BotHost[Native AiTableHost] --> Policy[Mana.AI policy]
    Policy --> Planning
    Planning --> Contracts[Mana.Contracts]
    BotHost -->|private automated-seat port| Adapter
    Seats --> Rules[Forge rules]
```

## Where to change things

| Area | Owner |
| --- | --- |
| Window, GPU, input sampling and captures | `mana-native/Mana.Game/TableWindow.cs` |
| Application composition and interaction | `TableApplication` and its feature partials |
| Snapshot ordering, commands, assets and updates | `mana-native/Mana.Client` |
| Typed DTOs and capabilities | `mana-native/Mana.Contracts` |
| Shared bounded mana assignment and resource validation | `mana-native/Mana.Planning` |
| Forge process and protocol mapping | `mana-native/Mana.Forge` |
| Magic presentation and projected action guides | `mana-native/Mana.Magic` |
| Typed drawing, layout, geometry, motion and effects | `mana-native/Mana.Renderer` |
| Shared authored experiences | `mana-native/Mana.Scenarios` |
| Command host, deck tools and seat-filtered snapshots | `forge-api/src/main/java/forge/api` |
| Authoritative rules and card scripts | Existing Forge modules and `forge-gui/res` |
| Automated policy and seat lifecycle | `mana-native/Mana.AI`; composed by `Mana.Table` |

See the [native layer map](../../mana-native/README.md#where-to-change-things)
for project responsibilities and the [API contract](../../forge-api/README.md)
for protocol fields. Repository documentation/artifact/publication tools live
under `scripts/mana-table`; they are not an application runtime.

## A game action, end to end

1. Forge publishes an immutable snapshot for the trusted human viewer.
2. `ClientSession` accepts its game, revision and current decision scope.
3. `TableApplication.Update` prepares the visible cards and controls into one frame.
   Drawing and hit testing use the same displayed occurrences.
4. A deliberate input dispatches its current published typed intent, then resolves
   the occurrence and prompt-scoped handle.
   `Mana.Forge` sends the command over the private process protocol.
5. The host validates the session, prompt and permission before dispatching to
   the shared human controller. The client reconciles the next snapshot.

Serial command ownership, stale-result rejection and Auto cancellation belong
to the client session. Required decisions remain explicit. Animation never
grants permission, submits an answer, or delays authoritative state.

## Identifiers with different jobs

| Value | Use | Lifetime |
| --- | --- | --- |
| Catalog printing `id` | Deck entries and printing lookup | Supplied catalog; opaque and case sensitive |
| Deck `revision` | Reject stale edits and setup previews | Current deck editor; monotonically increases |
| Match `id` / action `sessionId` | Bind an answer to the active game | One session |
| Prompt `id` / action `promptId` | Bind an answer to the pending decision | One prompt |
| Card `key` | Select an engine-authorized card for that decision | One prompt; never reuse it |
| Card `visualId` | Correlate visible cards for presentation | Session visibility; not an action capability |
| Card `combatId` | Correlate combat positions, including redacted face-down cards | Visible combat position; not a rules identity |
| `revision` / `boardRevision` | Refresh status versus the last stable board | One session |
| Activity event `id` | Deduplicate displayed history | One session; not a replay or save cursor |

Hidden zones publish counts, not identities or ordered placeholders. Library
searches expose only the engine's temporary selection/reveal set. Face-down
objects and alternate faces must follow the adapter's visibility rules. Do not
serialize live Forge objects, raw logs, or mutable views directly to the renderer.

## Extending the app

**Presentation:** use the current typed projection and existing scoped action
path. Keep domain layout, card presentation and application interaction separate;
publish final drawing and input geometry together. Review visible changes in
the real window with the [Experience Lab](Mana-Table-Experience-Review.md).

**Commands:** update Java dispatch/validation, `Mana.Contracts`, `Mana.Forge`
mapping and the API contract together. Verify the shipping process boundary with
the relevant native real-engine journey.

**Projected state:** capture immutable, visibility-reviewed data at stable
engine/controller boundaries. Do not read live mutable views from transport or
rendering threads, infer permissions from card names, or retain a face after its
visibility is revoked. Add a focused engine regression for the changed contract.

## Upstream boundary and current limits

Card scripts live in `forge-gui/res`; core rules and AI stay in their existing
modules. The adapter reuses the shared human controller without starting Swing
or LibGDX. Existing integration touchpoints include event unsubscription,
explicit resource/profile paths, and reusing initialized `StaticData` through
`FModel.getMagicDb`. `IGuiGame.chooseColor` retains the source card in API color
prompts while its default delegates to the existing picker for other clients.
Keep further shared changes small and reviewable.

Public state remains a reviewed engine projection, not serialization of every
internal field. `PublicPlayerStateRegistry` supplies generic player mechanics.
`CardView.getPublicStates` copies effective public keyword labels, reminders,
qualifiers and repeated instances into immutable descriptors; `MatchSession`
projects them as card `states`. Native `CardPresentation` uses that typed list,
including Shroud, qualified Ward/Protection/Hexproof and unfamiliar keys. A null
typed list supports an older adapter's `combatKeywords`; an empty typed list is
authoritative. The former seventeen-keyword adapter filter has been removed.
The compatibility `combatKeywords` array still carries presence keys only, so
older consumers that read that field do not gain qualified rendering merely
because the engine now exports the descriptors. Review each projection consumer.

Table-scoped `GameSnapshot.States` currently includes day/night. Storm,
Ring-bearer and dungeon/room relationships need their own typed, visibility-
reviewed projections rather than entries invented in the player-state collection.
Public face-down characteristics remain available without printed identity, rules
text, artwork or hidden faces. Raw keyword scripting strings and live mutable
engine views are never a fallback for missing public coverage.

## Proposed shared ability traversal refactor

**Follow-up proposal, not implemented by the trigger-batch change.** Cost previews,
action metadata, repetition groups and finite-stack witnesses currently traverse
SpellAbility graphs separately. Tribute's named branches were understood during
execution but excluded by the repetition projection. The Great Henge preview
also required its own conservative read path. Supporting a rule shape in one
consumer does not currently establish support in the others.

The next refactor should provide one read-only traversal of subabilities, named
additional abilities and ordered ability lists, with explicit edge identity,
cycle/alias handling and bounded work. Forge continues to execute all rules.
Audience filtering, current occurrence identity and detached-query ownership
remain explicit inputs to projections. Traversal must never call controllers,
change live faces or update continuous effects.

Move one consumer at a time onto that traversal, beginning with repetition and
finite-stack witnesses. Keep cost certainty, resource funding, visibility and
automatic-answer eligibility as separate validations over the shared structure;
recognizing a branch must not authorize its choices or payments. Preserve current
wire fields and legacy fallback behavior until each migration is verified.

Retain real-engine branch, X-cost and queue regressions as migration contracts.
Add shared cases for changed nested outcomes, reordered named edges, aliased or
cyclic graphs, hidden nested targets and work limits. Keep native tests for
new-response/required-choice interruptions and accepted completion receipts.

The performance contract for finite batches is separate from their rule count:
the 28-trigger regression retains all 112 four-seat priority checks while requiring
one client grant, three bot grants, no individual priority commands and no renewed
AI response beats. Preserve bounded observation acknowledgements and interrupt
fences. Profile execution, observation/projection and IPC separately before caching
or coalescing further work; fewer clicks alone does not establish lower latency.
