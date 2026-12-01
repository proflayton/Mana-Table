# Review the Mana Table experience

## Milling follows the cards: source candidate

**Player report: missing movement; replacement human review pending.** The player
asked to see the cards being milled into the graveyard. Their earlier Icetill
Explorer/Elven Chorus report also made the library-to-graveyard relationship
important: a public card's settled zone must be distinguishable from its former
library-top location.

Reference arrangement: the [Arena graveyard capture](https://steamuserimages-a.akamaihd.net/ugc/2425840210370129478/12B05629F57967FB80B3196BFE0466638CD409BE/)
already used in the public-pile review shows actual overlapping card faces in a
named player's graveyard. This still establishes the physical collection and
readable identity, not mill-animation timing. Arena's [2024.39 developer notes](https://mtgarena-support.wizards.com/hc/en-us/articles/28955866497940-Patch-Notes-2024-39-00)
also describe bundling a large sacrifice-for-mana animation so it plays faster.
That is a different action; the inferred adaptation here is to preserve actual
cards while bounding a large result's visual stream. The arc, reveal size and
stagger below are Mana Table's candidate, not a claim of copying Arena's mill.

Journey: resolving an existing effect is the gesture; its committed typed
Library → Graveyard results are the authority. Each currently public destination
card rises from that owner's prepared library pile, travels face up and settles
on the same owner's graveyard. An opponent milling another player never borrows
the effect controller's pile. Existing graveyard inspection retains the actual
cards after the brief travel. No new control or engine instruction is added.

Small bursts stagger at 180 ms per card. Larger bursts compress that launch span
to at most 900 ms; each flight takes 900 ms and fades at its destination. This is
local result presentation, with no extra engine/policy/response delay. Reduced
motion shows a stationary destination emphasis. A replacement to exile does not
pretend the card went to the graveyard. A card leaving/concealing its graveyard
occurrence immediately loses its portrait; scopes, restoration and reconnects
clear/rebase the same presentation owner. Historical card names never supply a
hidden library face. The bounded retained feed cannot reconstruct omitted moves.

`MillPresentationChecks` covers event consumption, owner mapping, repeated polls,
MDFCs, anonymous results, exile replacement, whole-library scale and visibility
revocation. Its production composition journey exercises four and six seats,
normal/reduced motion and enlarged text without submitting commands.
`--capture-mill-animation` captures authored result keyframes through actual card
artwork and the GPU at the maintained small and large viewports. Those captures
and agent inspection remain separate from human acceptance and real mill rules.

## Measure elapsed time through quiet turns: source candidate

**Player report: issues; mixed-table human review pending.** The player still
sees priority moving around the table and waits through routine progress. A
server-owned pass and fewer client commands do not establish a fast turn.
Wizards' [Smart Priority explanation](https://magic.wizards.com/en/news/mtg-arena/announcements-october-27-2025#a-quick-guide-to-smart-priority-for-powered-cube)
describes Arena advancing through ordinary upkeep/end-step windows, with stops,
Full Control and card-specific exceptions for responses. That is the reference
journey; it does not specify our timer durations or multiplayer presentation.

The adaptation here adds no control: keep the existing AI play journey moving
through routine phase changes. The shipping AI host was starting new 2.4-second
reading beats for turn announcements, pregame mulligan counts and ordinary
draw-step history. Narrowly identified, anonymous, uncaused progress now keeps
the existing clock. A real play, effect, queued occurrence or uncertain history
still gets its ordinary announcement. Existing response authority and finite
cohort guards remain separate from this timing classification.

With four real automated seats, each using 99 Plains and Child of Alara, the
first four turns took 28.0 seconds before and 11.2 seconds after this change
with the final reusable harness, excluding opening-hand setup. Both made four
land plays, with the real-play 2.4-second beat retained. Disabling all host pacing
for diagnosis took 1.37 seconds; that diagnostic is not a proposed shipping
default. See the [repeatable profile](Mana-Table-Testing.md#elapsed-game-time-profile).

This controlled workload does not measure a human TCP table or establish that
all slow edges are fixed. Native announcement/read gates and the moving priority
cue are unchanged. Agent timing and regression checks do not supply human
approval of the resulting cadence.

## Preserve visible feedback while reducing waits

**Player requirement, 29 November 2026; human motion review pending.** Faster
gameplay still needs animations and clear UI feedback for meaningful events.
The [supplied Arena references](#mtga-references-reviewed-21-october-2026) show
source/recipient emphasis, recognizable cards and mana beside its player.
Those stills establish spatial relationships, not animation durations. The
following timing and review requirements are Mana Table's adaptation.

Follow the whole journey: the player starts or observes a play, sees its source
and any targets, follows the actual engine transition, then reads the settled
result. Source inspection of the pacing candidate found these existing paths:

| Event | Feedback to preserve and review at normal play speed |
| --- | --- |
| A card is played or changes zones | Keep its recognizable face and source/destination continuous where visibility permits; an ability does not move its source permanent. Milling's explicit library-to-graveyard flight remains a separate pending change in [PR #160](https://github.com/proflayton/Mana-Table/pull/160). |
| Mana is produced or spent | Show any actual source activation/tap, update its player's pool immediately and emphasize the reported change. A pool decrease alone does not prove payment rather than conversion or emptying. |
| An effect resolves | Connect the reported source to affected occurrences and show damage, life, counters or other reported results at their recipients. Retain current state and inspectable detail after the transient cue ends. |
| Many equivalent events happen | Use a bounded shared wave and accurate counts/per-recipient results. Preserve distinct causes and required choices; check that faster host progress neither drops feedback nor builds an unread animation queue. |
| A real response or required choice is waiting | Keep the current responder, source and decision understandable and reachable. Routine automatic handoffs should remain quieter than actual actions. The existing travelling priority cue is still an open review item. |
| Reduced motion is enabled | Keep source/recipient emphasis, quantities and the settled result without requiring travelling cards or chips to explain the action. |

The host's reading clock and the presentation's event/motion lifetimes are
separate. Removing a redundant host wait must not discard event receipts or
shorten an unrelated reading opportunity. Concurrent cues should share time
where possible; a whole table or a large batch must not acquire one full pause
per observer or equivalent occurrence. Visibility and current action authority
continue to govern every face and interaction.

Review the faster candidate at 1000x740 and a larger window, including 130% text,
normal/reduced motion, and a crowded batch. Capture before/during/after frames
or a short clip at actual game speed: screenshots alone cannot establish timing.
The acceptance question is whether a person can identify what acted, what it
affected and what changed without developer narration. Source inspection and
automated geometry/timing checks do not supply that human approval.

## Keep a payment moving as history rolls: source candidate

**Player report: AI mana tapping too slow; human review of the fix pending.**
The recorded Butcher of Malakir payment used seven sources with about 2.5 seconds
between them and 14.907 seconds from first to last tap. The existing journey is
unchanged: one announced play, its actual sources tapping and pool/cost updating,
then the spell reaching the stack. The casting/auto-tapping references in the
AI mana cadence review below remain the precedent; they do not prescribe the
host's timer duration. No new gesture or control is added.

A bounded activity window expiring old receipts is bookkeeping, not another
action to announce. The regression reproduces that expiration through the
ordinary host and shipping policy, preserving fresh authority for every tap and
choice. Real responses and side effects retain their normal pacing. Agent checks
do not establish the new end-to-end time in the player's multiplayer game or
human acceptance of its cadence.

## Running totals while assigning attackers: source candidate

**Player report: issues; replacement human review pending.** Adding a token army
to several opponents makes it difficult to track how much strength is assigned
to each player. The existing readout only counts incoming creatures.

[Legends of Runeterra's official Oracle's Eye guide](https://support.riotgames.com/en-us/legends-of-runeterra/gameplay/oracle-s-eye)
demonstrates inspecting the consequences of a staged attack before committing,
using an orb between the two Nexuses. Mana Table adapts that pre-commit reading
journey to the existing per-defender readouts and select/drag attack gestures.
The opponent caption now reads, for example, `180 power · 60 attackers`.
Adding, redirecting or recalling a creature updates that defender's caption from
the next authoritative snapshot; the existing confirmation still commits combat.
This multiplayer caption placement is our adaptation. The reference's two-Nexus
prediction does not establish either a multiplayer layout or an exact MTG damage
forecast, and no new eye/preview control is added.

Totals use every actual public attacking occurrence, including all members of a
token pile. They sum nonnegative current power, count double-strike power once,
and mark incomplete/unknown totals. A planeswalker or battle keeps its own
defender relationship and contributes no power to its controller's direct player
total. Blocks, damage assignment, replacement/prevention and final damage remain
Forge's decisions. The label deliberately says power. Its larger measured type
and opaque backing keep same-colored attack arrows from hiding its digits.
Existing portrait reading
opens the same number in the complete player workspace if its table HUD cannot
fit. There is no retained local assignment ledger and reading sends no command.

Review one and several defenders, large token groups with changed power,
redirect/recall, a defending permanent, focus/Home, enlarged text and combat
departure at 1000x740 and 1540x980. Automation and agent visual inspection do not
establish human acceptance of the exact candidate.

## Readable Explore and repeated triggers: source candidate

**Player feedback: issues; revised candidate pending human review.** The reported
Hakbal/Nicanzil screenshot places long trigger announcements directly over card
faces above a second Next to resolve panel. Repeated-trigger overview tiles also
allow multiline names to collide with fixed controller/count captions. The player
needs to identify the next actual effect, its source and recipients, then inspect
waiting work or respond without losing the table.

The observed [official Arena Sylvan Library screen](https://media.wizards.com/2026/images/daily/uV4gKhqzHC.webp)
uses one bounded source-art ability face beside the battlefield, a separate
current prompt and a source permanent that stays on the table. The accompanying
[developer diary](https://magic.wizards.com/en/news/mtg-arena/dev-diary-sylvan-library)
explains the contextual choice journey and its rules-sensitive fallback. Our
adaptation keeps one current effect body with source/controller/targets, normal
reading type and an opaque backdrop. Waiting work stays behind a pending-count
control. Opening it replaces the overview with measured source rows; that grouping
is our multiplayer adaptation, not a claim
about Arena's repeated-trigger UI. The reference does not demonstrate large
four-player workloads or justify skipping any resolution or response window.

The actual stack top owns Next to resolve. A live announcement naming any current
stack occurrence uses that existing surface and arrival emphasis, rather than
printing another rules paragraph over the board. An event whose occurrence has
left the stack stays in History while current work needs the reading space;
with an empty stack it can use a distinct measured, opaque historical notice. Lifecycle
records, pacing and every underlying trigger remain intact. Source rows count
current members and expose their actual absolute positions through the existing
fan; they do not make interleaved triggers consecutive or simultaneous.

Hover reads the exact current effect, source or recipient. The current effect's
count opens its matching member fan; the pending-total control opens the source
overview. Opening a source row exposes its separate member references; returning
restores the current queue. This deliberate inspection can occupy the table's
existing reading space, rather than forcing every waiting effect into the live
HUD. Full names and ordinary type stay intact.
When a full ability reader cannot fit beside the current controls, its source
thumbnail can sit beside the measured name/type header. The header grows for
long names; full rules, live footer and reading fonts retain their sizes. Printed
permanent readers keep their existing card form.
The complete opaque source overview is placed around the current owner readouts
and response controls. Three sources use one wider row at the same source-row
reading width; two sources keep their existing arrangement. If no complete
overview fits, the pending-count control explicitly opens the existing full-stack
inspector. An already-open overview transfers that same reading intent without
an unpaused Auto frame; a fresh required choice takes precedence over this fallback.
Ability readers can use the whole visible canvas while retaining every protected
control and owner reservation. If a full ability face cannot fit beside an open
overview, hover does not paint an unsafe face. Open that source group, then hover
its exact member to read the complete effect at the same font. The overview states
that gesture. Ordinary printed-card readers retain their existing behavior.
Reading sends no gameplay command. Required choices and existing priority/Take
control gestures retain their engine authority and reserved space. Unknown
causality cannot be deduplicated by a matching card name or effect text.

Review Explore/Nicanzil mixed effects, long source/controller names, interleaved
71/110-trigger workloads, a new response, a removed member, historical settlement
and required-choice interruption at 1000x740 and 1540x980 with 100/130% text and
normal/reduced motion. Check rendered glyphs inside their own backgrounds and
separate name/count/controller/body regions, exact-source hover, deep-member
inspection, return and current priority controls. Automated geometry and agent
inspection remain separate from the player's acceptance of the revised visual.

## Auto across window focus changes: source candidate

**Reported behavior: issues; revised candidate pending human review.** With Auto
enabled, switching from Mana Table to another application stops automatic
priority progress. The input-focus gate also withheld observation credit and
cancelled or withdrew automatic continuation, although the application continued
to receive and compose current game observations.

The journey uses Mana Table's existing Auto, Hold, phase stops and inspection
gestures: enable Auto, switch applications, let already-authorized priority work
continue, then return to the same table or its next required choice. Window focus
only controls device input. Hold, required choices, meaningful response windows,
saved own-turn phase stops and deliberate pinned reading/overlays retain their
existing pauses. Returning with held mouse buttons or shortcut keys still
requires a neutral input sample before a fresh manual gesture.

This corrects the reported Mana Table gesture; it adds no new visual arrangement
or controls. The current engine permission and acknowledged continuation policy
still own every pass. Background updates admit actual command receipts and fresh
owned observations; tabbing away cannot enable Auto, grant another seat's
authority or answer a required choice. Review Auto on/off, Hold, an own-turn stop,
a response, a pinned reader and a fresh required choice across Alt+Tab and return.

## Understanding a blocked target: source candidate

**Source candidate; human review pending.** A player tried to use Staff of
Domination on Omnath, Locus of the Void, then confirmed that equipped Lightning
Greaves granted Shroud. The intent is to understand why that actual card cannot
be selected while preserving the current targeting decision.

The player's supplied MTG Arena battlefield references show legal-action light
on the actual card and source-attached full-card reading. This candidate adapts
that spatial vocabulary: hovering a blocked public permanent adds a quiet red
rim and an adjacent engine-written explanation; a currently public granting
card receives a gold rim and its complete name appears in the explanation.
The exact red treatment and reason panel are Mana Table adaptations, not a
claim that the supplied Arena images demonstrate this precise blocked-target
interaction. Arena's [secret-selection correction](https://mtgarena-support.wizards.com/hc/en-us/articles/31307518959252-Patch-Notes-2024-42-00)
also supplies the privacy limit: this feedback stays in the acting player's
current prompt and never broadcasts hidden choices or granting sources.

Clicking the blocked card retains the existing card inspector used during
targeting, with the current explanation first in its details. No selection,
activation, payment or cancellation is caused by reading. Legal cards retain the same current target
command. New inputs, concealed occurrences, and lost public source bindings
withdraw the old explanation. Cost selections and library searches do not
inherit targeting rules. The client displays rules-provider facts and does not
recalculate Shroud, Hexproof, protection or ward.

Review the exact candidate with Staff/Greaves/Omnath, a legal neighbor, selected
target deselection, intrinsic Shroud, opponent Hexproof, protection, a source
that changes visibility, crowded attachments, both supported window sizes and
normal/enlarged reading. Confirm the explanation fits without hiding the
target or decision controls, that opening the reader remains easy, and that the
game's decision clock continues while the player reads.

Use the Experience Lab to reproduce a presentation problem immediately, then
review the corresponding live-game behavior. Automated checks establish scoped
command safety, state projection, privacy and geometry invariants. They do not
approve the UX. A count of passing checks, represented cards or captured frames
does not establish that a person can understand or use the screen.

## Varied default opponents: source candidate

**Source candidate; automated validation, release qualification and exact-candidate
human review pending.** The intent is to start a different, readable Commander
pod without manually replacing the newest saved decks on every AI seat. The
source is the engine's current legal opponent catalog; the gestures remain Play,
the existing AI deck picker, and the host's existing seat controls. Preparation
captures default decks once, the picker shows those actual choices, and starting
the game submits the reviewed opaque deck handles. Refreshing a picker or lobby
does not reroll the table. Explicit choices survive into the next preparation;
automatic choices retire when the human deck revision or solo game changes.
The existing Add AI gesture fills an open hosted seat immediately from the
provider's default composition. Change deck on that enrolled AI opens the
existing manual picker, preserving the host's ability to override that choice.

Arena's [May 2026 Brawl matchmaking announcement](https://magic.wizards.com/en/news/announcements/banned-and-restricted-may-18-2026)
describes an experimental preference for similar commander tiers to align play
expectations. It does not publish a scoring algorithm and concerns a two-player
queue. Wizards' [February 2026 Commander brackets update](https://magic.wizards.com/en/news/announcements/commander-brackets-beta-update-february-9-2026)
describes pregame expectations as guidance and explicitly separates precons from
a single bracket. Neither source establishes that our saved decks, card counts,
mana curves or precons have equal power. No new gameplay video was viewed here.

Our adaptation prefers different committed deck compositions and commander
groups, with pseudorandom selection among equal choices. Semantic copies and
different printings do not multiply a composition's share of the default pool.
Small pools can repeat; an explicit duplicate remains the player's decision.
An older provider falls back to shuffled current catalog identities without
inventing a power estimate. Review solo, two-human/two-AI and cooperative pods,
especially multiple copies of one precon, deliberate mirrors and a saved deck
changing while its picker is open. Automated ownership and lifetime controls
remain separate from whether people find the resulting games enjoyable.

## Server-owned passing and readable large queues: 6 November 2026

**Implemented source candidate; release qualification and exact-candidate human
review pending.** The player wants to choose how play continues once, see new
casts/triggers, and interrupt that intent from the same portrait controls.
Repeated empty priority windows should not require repeated clicks or full
table refreshes.

The supplied Arena portrait/phase screenshots establish the spatial arrangement.
Wizards' [Smart Priority explanation](https://magic.wizards.com/en/news/mtg-arena/announcements-october-27-2025#a-quick-guide-to-smart-priority-for-powered-cube)
documents selective response opportunities, phase stops and full control, with
exceptions that players still need to manage. MTGO's [September 2025 update](https://www.mtgo.com/news/through-the-omenpaths)
documents one gesture yielding to the current stack and a fresh gesture for new
arrivals. These are interaction precedents, not evidence for either game's
server implementation or four-player reading cadence. No new gameplay video
was viewed for this slice.

Our source is the current portrait Auto control or the actual captured queue.
The gesture remains **Auto pass**, **Wait for action**, **Resolve these**, or
**Take control**, using the existing stable response position. Ordinary Auto
registers only verified response-free passing; explicit quiet waiting keeps
its original unchanged-window permission. A response, uncertainty, own-turn stop
or required choice visibly holds ordinary Auto. Take control withdraws even
while another player acts; its pending acknowledgement never promises to undo
an already committed pass.

The engine still performs every real priority handoff. Captured queue progress
can share its established reading beat, while a new unrelated action must become
readable before presentation returns more progression credit. This credit and
the server's bounded lead are Mana Table adaptations, not Arena behavior claims.
Reading, manual mana, backgrounding and recovery withdraw active continuation;
optional payment decisions retain their separate consent. Solo play suppresses
cosmetic presence polling when the authority confirms there is no other active
human, without changing game rules or AI policy.

Review both window sizes with real artwork: start Auto while holding an instant,
see a new response, take control during an in-flight receipt, read an unrelated
spell during a captured draw burst, switch to/from Resolve these, and reconnect.
Automated dispatch/resource/privacy and stale-authority checks supply mechanical
evidence; they do not establish that the new pace is understandable to people.

## Seeing another player read the table: source candidate

**Source candidate; exact-candidate human review pending.** The intent is to
see another person considering a public card while that person holds ordinary
priority. Arena already shares hover presence: Wizards' [2024.42.00 patch
notes](https://mtgarena-support.wizards.com/hc/en-us/articles/31307518959252-Patch-Notes-2024-42-00)
describe suppressing it for selections that must remain secret. This is evidence
for shared attention and its confidentiality limit, not evidence for a specific
color, timing or tentative-target gesture. Tabletop Simulator's [pointer
settings](https://kb.tabletopsimulator.com/getting-started/configuration-menu/)
also document other players seeing a spatial pointer. Its free-moving pointer
is more visual traffic than this four-seat adaptation needs.

The source is an actual, currently public battlefield card or exact stack item.
The gesture is hovering that object or retaining its public card reader. A quiet
seat-colored rim and numbered seat mark appear at that same object for the other
viewers. Opening your own reader does not move another person's mark onto your
enlarged face. No camera change, sound or new dialog accompanies this activity;
the indicator is steady with either motion preference. These choices are our
adaptation, not a claim that Arena uses this exact presentation.

There is no engine transition: inspection does not cast, activate, target, pass,
extend a timer or become match history. The authority publishes a separate
ordinary-priority context before a seat can share inspection. A public identity
alone cannot authorize sharing a secret choice. Inspection does not share
hand/library activity, private reveals or a pending choice. Separately permitted
public pointing is described below; the AI does not manufacture a pretend
inspection sequence. An overlay, background
window or retired game/audience/input/board context suppresses sharing, and
short leases remove abandoned marks after disconnection. Panning clears the
local proposed inspection but keeps other players' current attention attached
to their objects as the camera moves. A covering menu hides that paint without
turning a camera move into an audience replacement.

Review both 1000×740 and a larger window with real artwork, a rotated/tapped
card, crowded permanents, two abilities of the same source, a locally pinned
reader, alt-tab, and a public card becoming concealed. Controlled native frames
and safety checks do not replace this pending human review or establish the
latency of real friends' connections.

## Seeing a player consider a public play: source candidate

**Source candidate; release qualification and exact-candidate human review
pending.** Automated controls are described in the [testing guide](Mana-Table-Testing.md#shared-public-choice-previews).
The intent is to follow another person's considered attack, block or
public target while they change their mind, as people can watch a player point
across a physical table. Hearthstone's [developer panel
recap](https://hearthstone.blizzard.com/en-gb/news/16421344/fireside-chat-developer-panel-recap/)
describes spectators watching a friend hover cards and point a targeting arrow
while considering a move. This is a historical spectator-view precedent, not
evidence that current opponents see every draft selection. Arena's [secret
selection correction](https://mtgarena-support.wizards.com/hc/en-us/articles/31307518959252-Patch-Notes-2024-42-00)
supplies the confidentiality limit. The exact line treatment and four-seat
ownership marks below are our adaptation; no gameplay video was viewed for this
candidate.

Combat already publishes the engine's staged attack and block assignments before
the final declaration confirmation. Those remain authoritative staged combat,
with their existing solid relationships. They are different from the locally
selected combatant and the legal target currently under the pointer. The new
gesture shares only that latest considered source/target pair, rather than
creating another copy of combat or a list of draft assignments.

The player selects or drags an actual combatant using the existing gesture, then
points at a currently legal public defender or attacker. Explicit targeting from
an authority-disclosed battlefield or stack source uses the same public pointing
grammar. A quiet seat-colored rim and numbered marker identify the source. A
thin dashed connection with a hollow arrowhead joins its physical card edge to
the considered public card, stack item or player portrait. A source without a
current target retains only its mark. Changing the target replaces the line;
cancellation or loss of the current decision clears it. A viewer's enlarged
reader does not move that line away from the physical table occurrence. The
existing solid combat relationships remain distinct without relying on color
alone. No new button, camera move, sound, notification panel, history entry or
timer extension accompanies pointing.

Player aims end outside the portrait's surrounding phase controls and mark the
seat with a quiet ring. A real-art capture caught an earlier arrowhead hidden
behind those controls; the retained regression checks the whole open head at
both window sizes, rather than merely checking that a target ID was present.

The authority grants a separate current public-choice context for supported
attack, block and explicit public-source targeting decisions. A public card
alone is insufficient. Hand/private sources, searches, generic choice galleries,
simultaneous or secret inputs and face-down occurrences do not publish a preview.
An unknown or older host quietly omits the optional feature. Changing, concealing
or removing either occurrence, changing the source audience/input/board, leaving
the window or disconnecting retires its cue. AI decisions gain no fabricated
consideration sequence, and recipients do not gain permission to answer someone
else's decision.

Review two humans plus two AIs at 1000×740 and a larger window: select, point,
retarget and cancel attacks and blocks; inspect the same card locally while its
peer cue remains at the table; target from a public ability; verify hand/search
and concealed-source negatives; navigate the camera and lose focus; and include
crowded token groups. Automated permission, lifecycle and geometry checks do not
supply human approval or establish connection latency. The existing ordered
transport remains shared with gameplay; this is not a separate low-latency lane.

## Tap mana at its source: source candidate

**Source candidate; exact-candidate human review pending.** Manually floating
mana for Omnath currently requires opening and choosing an action on every land.
The intent is to activate one particular resource without starting a spell or
passing priority. Magic Online documents clicking a controlled mana source to
tap it, with a menu when it can produce multiple colors ([Activate Mana
Abilities](https://www.mtgo.com/getting-started/getting-started-gameplay)).
Its shortcut can choose the first listed option while paying. We retain explicit
color choice instead. The double-click gesture and pointer-local chooser are our
adaptation of that direct source interaction, following the player's suggestion;
the reference does not establish Arena's exact gesture or implementation.

Single-click still reads the card. Double-click the same physical battlefield
source to request its current ordinary source actions. One certified tap-only
action/output pair activates directly; several pairs open a small mana chooser
beside the pointer. Choosing a bundle submits that exact current action and
output through the ordinary engine input. The source turns and floating mana
changes only after the authoritative result. Manual tapping takes control so
Auto cannot immediately leave the phase while the player is gathering mana.
Each copy in a land group remains its own source; this does not tap the group.

The provider certifies the shortcut's bounded eligibility and exact output
bundles. A single action may still offer several colors or quantities. Unknown
production, extra payments, sacrifice, other recipients and unrelated actions
retain the full source reader. Printed text, a land type or a single catalog
entry cannot certify a shortcut. Older providers omit the optional fact and keep
the normal reader. Revisions, occurrence identity, decision ownership and input
focus fence the pending gesture and menu; the release that opens a menu cannot
also choose its first item. If the source changes between clicks, the matching
second click cancels the gesture rather than activating a different current
action. An accepted request is not proof of a consumed input.
Review single and grouped basics, dual lands, any-color sources, payment, a
crowded table, keyboard dismissal and focus loss at both supported window sizes.

## Light a card only with current funding evidence: source candidate

**Source candidate; exact-candidate human review pending.** The player reports
Ultima, Origin of Oblivion glowing despite insufficient mana. The intent is to
recognize which current card actions can be paid, then read or deliberately play
the physical card. The supplied [Arena hand and exile reference](#cards-playable-beside-the-hand)
keeps the glow attached to the recognizable card. Requiring authoritative funding
for that cue is our adaptation; the screenshot does not establish Arena's
internal affordability algorithm or a rule for every alternate cost.

The candidate keeps inspection and manual cast offers available. A positive cue
requires the current engine's cached payment witness for at least one route on
that occurrence. A timing-legal offer, conservative selectable fallback, nominal
cost preview or retained play access cannot create the glow. Unknown or expired
evidence stays unlit. Hover focus remains distinct, and a card-level witness is
not proof that every face or source option is funded. The engine still owns the
actual cost, targets, payment and resulting stack entry. There are no new controls
or per-card funding requests. Review the unaffordable card before and after
inspection, then its funded state and actual payment; include alternate faces,
external-zone access and an older provider without the new fact. Automated draw
and rules checks do not supply human approval of this journey.

## Read a permitted hidden face without turning it up: source candidate

**Source candidate; exact-candidate human review pending.** A full mixed-table
run found that an ordinary owner could not use the action catalog for their own
face-down creature, although the automated-seat path had that permission.
The intent is to read that particular card and deliberately choose an offered
turn-face-up action. Hover/click uses the existing full-card reader; inspecting
never commits the action. The source remains the same masked battlefield
occurrence, with its current characteristics. Only the accepted rules action
changes its face on the table.

The supplied MTGA inspection references, recorded under
[one physical card grammar](#one-physical-card-grammar-across-the-battlefield-27-october-2026),
show a complete printing alongside live state. We adapt that existing reading
gesture to a face the engine explicitly permits this viewer to know. Wizards'
[manifest explanation](https://magic.wizards.com/en/news/feature/duskmourn-house-of-horror-mechanics)
separates the face-down creature from its later revealed characteristics and
preserves the same permanent through that change. This supports keeping reading
material separate from physical state; it is not evidence for Arena's exact
face-down inspection controls. Opponents retain the concealed face. Current
priority/payment grants do not establish a general out-of-priority reading
lifetime; that remains a separate coverage limit. Agent captures and passing
automation do not supply human approval of this journey.

## Start Auto where priority is waiting: source candidate

**Source candidate; exact-candidate human review pending.** A player reports
holding priority while searching for Auto, with friends waiting for the pass.
The intent is to continue through quiet windows from that current response,
then take control and resume without visiting Settings. The source is the
player's owned empty-stack priority prompt. The gesture uses **Auto pass**
beside the ordinary pass action, changes to **Take control** while following,
and offers **Resume Auto** after the temporary hold. The running heading says
**Auto · Stops for new actions**. Hovering the start action explains that spells,
abilities, combat and required choices stop the continuation.

The player's Arena references show the Next action in the same response area
as turn advancement, with phase stops attached to the portrait. That stable
action location is the spatial reference. MTGO's documented
[yields and automatic decisions](https://www.mtgo.com/getting-started/getting-started-tips-tricks)
separate passing from optional answers. The named start/resume journey is our
adaptation; those references do not establish Mana Table's four-player layout
or grant consent to answer future choices.

Starting the current quiet window enables saved Auto only after the engine's
current permission and any first-land confirmation are admitted. It retains
the original quiet token and acknowledges only presentation already known at
the click. New actions, new tokens, deferred reading material, inspection and
required choices keep their independent fences. Current-stack **Resolve these**
and per-ability skips remain distinct permissions.

Auto preference and a temporary hold are projected separately. The priority
heading distinguishes a temporary hold from a new response. The mode control is labelled
**Auto off**, **Auto on** or **Auto paused** and reserves its full named target
with the priority actions. Both surfaces are placed after the player identities;
the preferred Auto slot is not fixed table furniture. The mode normally sits
just below the actions and can use a nearby free pocket without shrinking cards
or text. Each actual painted target reserves space for later HUD content. It
stays visible when a stack response or saved phase
stop prevents quiet startup. That control and F resume a temporary hold instead
of turning the already-enabled preference off. The
start label and visible state come from the prepared decision view; they
confer no engine permission. Physical-click checks must start from a saved-off
profile, without aging away the presentation beat, and cover start, takeover,
resume and interruption at both window sizes. Automation cannot establish
that a person will discover or understand these controls.

Required choices and payments retain the compact portrait timing control and F.
The named mode is planned with an actual priority surface. Eagerly planning a
new mode panel for a source-owned payment sampled the previous reader's obstacle
bounds and moved a mana-color target after hover. The existing payment gesture
regression caught that movement; limiting mode planning to priority preserves
the original source-choice layout and its click target.

## Start an explicitly chosen resolution queue promptly: source candidate

**Source candidate; exact-candidate mixed-table human review pending.** The
player reports that Resolve these sits before it begins passing. The intent is
to proceed through the current queue after choosing that existing control. Its
source is the disclosed current stack, and its target is the exact captured
occurrences. Resolve these still sends the current finite-yield grant or fenced
priority pass; the existing Decline 55 gesture retains its separately certified
negative-answer scope. The engine still validates every command and supplies
all actual progress and results.

MTGO's September 2025 [Through the Omenpaths update](https://www.mtgo.com/news/through-the-omenpaths)
describes yielding the current trigger group while requiring another gesture
for new triggers. That observed bounded consent is the reference. Promptly
dispatching our explicit gesture is our adaptation; the source does not specify
MTGO's internal timing or promise instant rules resolution.

Previously, capturing the queue restarted its announcement timer and imposed a
new presentation delay before the first dispatch. The candidate acknowledges
only the current known announcement prefix and current pacing deadline for
that explicit gesture. Regrouping keeps the existing animation age. Later
arrivals and deferred reading material retain their own reading beat, and
ordinary Auto still waits for its ordinary announcement queue. Reading, Take
control and required-choice interruptions keep their existing behavior.

The frozen-time physical pointer regression failed on the baseline and the
focused candidate run passed. It checks first dispatch without advancing the
presentation clock, including a held first receipt and a new response while it
is in flight. The full headless lane and rendered click journeys at both window
sizes passed, with the rendered first-request allowance reduced to 0.6 seconds.
This measures client
dispatch, not engine callback time or end-to-end resolution speed. Rules
availability scans remain a separate profiling question, and automated checks
do not supply human approval.

## Read the pending effect and keep the response clear: source candidate

**Source candidate; exact-candidate human review pending.** A reported combat
frame put the Mithril Coat trigger, attacking/blocked counts, another player's
land summary and Pass once / Resolve these over one another. The intent is to
read what will resolve while keeping combat, ownership and the next response
understandable. The source remains the actual current stack entry and its
disclosed card; hover reads that effect without committing a game action.
Combat still opens the existing review. Pass once answers the current priority
prompt, and Resolve these retains its existing captured-queue scope. The rules
engine receives those same commands and permissions.

The player's Arena screenshots earlier in this conversation show **Next / To
Combat** in a stable lower-right action area and **Stop on my end step** beside
the hovered phase control. Those are observations of response placement and
source-attached explanation. Sharing that clarity among four players, combat
and several pending effects is our adaptation; those images do not establish a
four-player arrangement or readability of a large trigger queue.

One prepared frame now measures the complete priority controls, combat context,
pending effect and announcements before painting their text, shadows and hit
regions. Effects use their natural content height at the existing font size;
width alternatives retain that size. Cards keep their portrait proportions.
Owner/resource readouts and current required objects participate in placement;
an explicit constrained no-fit result is best effort, not proof that every
full-size surface can fit simultaneously. No camera move, new gesture or rules
transition supplies space.

Validation is being run at 1000 x 740 and 1540 x 980, normal and 130% text,
reduced and ordinary motion, focused views and long names with distinct suffixes,
including actual GPU captures. This entry records the intended journey; it does
not claim those checks have passed or supply human approval.

## Keep mana payment within its cast: source candidate

**AI mana cadence candidate; mixed human/AI review pending.** The player intent
is to watch an opponent pay for and announce a cast while keeping real response
windows readable. Sources remain the engine's current offered mana producers;
targets and required choices retain their existing authority. This adds no
control or gesture and changes no payment or casting permission.

Wizards' [January 2021 Arena State of the Game](https://magic.wizards.com/en/news/mtg-arena/mtg-arena-state-game-january-2021-01-21)
describes auto-tapping within casting. Its [Brothers' War State of the Game](https://magic.wizards.com/en/news/mtg-arena/mtg-arena-state-game-the-brothers-war)
describes pausing for strategic mana choices. Treating certified internal payment
steps as part of that same announced action is our inference and adaptation;
neither source documents a 2.4-second timer or multiplayer AI cadence.

The candidate avoids restarting that announcement for certified tap-cost
progress within one `Mana` execution. A true cast, response or side effect keeps
its existing attention and full public-event guards. An unrelated or
insufficiently described transition cannot inherit this exception; actual
offered sources and required choices are still reacquired from the engine.

The authored regression using an engine-shaped tap-cost state failed against
the baseline cadence. It establishes that controlled hold, not the cause or
duration of the player's reported slow Auto decisions. Human review of the
candidate at a mixed table remains pending.

## Preserve development options before committing mana: source candidate

**AI timing candidate; exact-candidate mixed human/AI review pending.** An
observed Rhys bot cast March of the Multitudes in its own upkeep with an empty
stack, a land in hand and its first land opportunity unused. The player intent
is to watch an opponent develop a coherent turn. The source remains its actual
hand card; the target and payment remain the engine's current choices. No new
human gesture is introduced. Quiet passing can reach draw/main, where the bot
must reacquire actual land and spell offers before committing anything.

Wizards' [The Instances for Instants](https://magic.wizards.com/en/news/feature/instances-instants-2017-06-08)
grounds the adaptation in Magic play: retain information and options while
recognizing combat, response and countermagic exceptions. It does not document
Arena's bot strategy. The candidate narrowly defers actor-only development from
hand, or an ordinary owned activation with explicit provider timing facts, with
a known remaining land opportunity. Responses, expiring resources and
insufficiently described effects retain their existing decisions. The existing
card-to-stack-to-battlefield presentation and response windows remain the
visible journey. Replays and controlled engine comparisons measure separate
parts of this behavior; neither establishes enjoyable or humanlike opponents.

## Start an encounter without losing the party: 2 November 2026

**Source candidate; human review pending for recording, failure/retry and
cancellation followed by actual match entry.** The intent is to start the ready
party's reviewed encounter. Its source is the existing party/commander grouping;
the target is one immutable attempt. The host chooses Start encounter at the
existing start position. That gesture captures the displayed setup and tempo,
then leaves everyone in the same lobby while the provider prepares and records
the encounter. Ordinary polling reveals the real battlefield only after launch.

The observed precedent remains [Arena Challenge Lobbies](https://magic.wizards.com/en/news/mtg-arena/announcements-february-16-2026):
host rules, valid deck selection and each player's Ready precede game entry in
one shared lobby. Retaining that arrangement while a durable admission is pending
is our adaptation; the source does not document Arena's persistence or retries.
This slice changes no card, mat or camera geometry.

Pending admission replaces Start with Cancel start at the same location. Not
ready also revokes a pending start. A failed write keeps the lobby and offers the
host Retry start for the same attempt; guests observe that failure. A successful
write alone is not a match, outcome or saved result. Before launch, a changed
deck, party, rules or tempo invalidates the captured start. A late callback cannot
reopen a cancelled encounter. After launch, normal match/concession rules apply.
Automated pointer journeys cover both window sizes, cancellation, failed retry
and entry through the ordinary lobby poll. They do not establish human acceptance.

## Play a cooperative encounter and return together: 1 November 2026

**M1 source candidate; exact-candidate human journey review pending.** Start on
Home's Co-op mode, choose one to four allied places, then Host co-op encounter.
One place means solo; additional places can hold friends or AI allies. The lobby
groups commander portraits into Your party and Opposition. Invite is available
when a friend can occupy an actual open party place. Each bot retains its own
deck choice. Table rules shows separate turns, life, cards and mana before Ready.
Changing the rules or enrollment requires everyone to acknowledge that setup
again. Resizing preserves enrolled sides instead of silently recruiting an enemy.

Wizards' [Arena Challenge Lobbies announcement](https://magic.wizards.com/en/news/mtg-arena/announcements-february-16-2026)
provides the observed interaction precedent: a host controls the rules, players
enter vacant places, choose valid decks and Ready, and return to the same lobby
after a game. Our cooperative teams and six-seat arrangement are an adaptation;
that source does not establish Arena support for this format. The supplied Arena
screenshots and the player's seated-table feedback remain the spatial reference.

Starting reveals the existing physical table. Five- and six-player games extend
the rectangular surface and place three seats along each long edge. The same
mat-local card, attachment, pile and motion geometry serves every viewer; an
observer does not acquire ownership by looking at the near seat. Cards retain
their shape as the camera moves. The arrangement depends on enrolled seats, with
no switch to tiny text tiles when permanent counts grow. The local portrait and
phase wheel remain centered above the hand. Ally/opponent text uses actual
relationships beside the existing seat identity, without adding another panel.

Agent inspection of the first actual six-seat GPU captures found an undersized
surface, remote identities separated from their mats, and the local land summary
stranded at the left edge. The revised default framing gives the physical table
nearly the full usable width at the same seated pitch. Remote portraits and full
land summaries follow their own home-projected mat edges; local mana and land
facts stay beside the centered phase wheel. Each full player name has its own
primary row; relationship and land facts share the existing quieter resource
row. This preserves the name without wrapping numbers into it or substituting a
seat number. Final readouts remain inside their owner's region. Prepared
pile/shadow bounds supply clearance, and the action
area avoids completed owner readouts rather than displacing them. Two-to-four-seat
arrangements retain their existing geometry.

[Tabletop Simulator's movement controls](https://kb.tabletopsimulator.com/player-guides/basic-controls/)
use pan, zoom and a camera reset to navigate actual objects. Its
[camera-state guide](https://kb.tabletopsimulator.com/player-guides/camera-states/)
also distinguishes a default seat view from other saved views. That is the spatial
precedent for extending this table while keeping its existing continuous camera
and focus gestures. It does not prove full-text readability of six battlefields
in one overview. Agent inspection covered 1000 x 740 and 1540 x 980 captures with
full hands and active priority buttons; complete card text still uses inspection
or battlefield focus. Human review of this candidate remains pending.

The crowded access-fan capture also checks a complete 32-character player name,
seven hidden backs, multi-digit mana and four permission-source packets. Exact
painted hand geometry replaces padded rectangles when reserving five/six-seat
HUD space. Owner identities are prepared first, external playable cards and
their source controls follow those measured bounds, and priority is placed last.
Expansion returns cards to those same completed anchors without rebuilding the
world or camera. In this preview, priority stays right during ordinary play and
uses the clear left footer when the external fan fills the right footer. Review
that movement with people during the complete journey; collision-free placement
does not establish that the change of side is comfortable.

Finishing keeps the table inspectable. The result distinguishes a real rules
conclusion from persistence: Saving encounter waits, a failed save offers the
host Retry save, and the saved result offers return to the same lobby. The
played/victory counts come from the committed receipt. Earlier eliminated humans
can watch their AI allies continue; an unfinished or interrupted table awards no
completion. Unverifiable progress offers the existing Leave table confirmation;
a rejected leave retains the table, and this route never claims the result was
saved. Cross-application party selection and live-match recovery are not
part of this slice.

Automation separately checks actual teams and privacy, consent races, saved
outcomes and duplicate recovery, native lobby gestures, all six players' spatial
coverage and a real native-adapter encounter. Human review must still follow the
complete candidate journey, including four friends, an eliminated teammate,
reading foreign cards/piles, a failed save and return/rematch. Roadmap approval,
render counts and passing tests do not substitute for that review.

## Distinguish team and individual results: 1 November 2026

**First M1 source candidate; human result-screen review pending.** The player
approved the [cooperative encounter roadmap](Mana-Table-Encounters-Roadmap.md).
That approval establishes direction and scope, not acceptance of a six-seat
cooperative journey or this candidate's result presentation.

Keep the existing finish -> inspect table -> read a card / return to lobby
journey. The source of its result is now the rules engine's exact global outcome,
not one winning player's name or a viewer-local display label. An actual winner
sees Victory; an earlier eliminated teammate can see Team victory while its row
still says it was eliminated. Draw and engine interruption remain distinct.
All six participant rows fit above the existing history/return actions.

The supplied Arena references establish retaining inspectable physical cards
and source-owned state through a transition, as recorded in the shared design
rules below. They do not establish multiplayer team-result semantics. Those
labels are our adaptation of explicit rules facts; review their comprehension
with an eliminated teammate and surviving winners on the exact candidate.
Automation checks labels, ownership and action safety separately from that
human review. The subsequent source slice adds cooperative setup and checkpoints
as described above; complete human cooperative review remains pending.

## Keep public piles with their player's mat: 1 November 2026

**Source prototype; right-caption revision human review pending.** The player found
the rectangular seated table much better, then asked for library, graveyard, exile and command
ownership to be clearer. In the preceding candidate, battlefield cards followed
the seated mat plane but the public piles and commanders remained upright fixed
screen objects. The left player's pile row sat immediately above the viewer's
row, and the far player's library was separated from their other zones by the
held hand and portrait. These are observations of the actual native capture;
another label or color alone would leave that spatial ambiguity.

The single-identity layout in `75c96dc4` received positive visual feedback, with
an issue on the right player's low Command caption. Its fixed mat-local offset
became a large vertical gap after the seat's quarter turn. That upright caption
now follows the actual commander paint envelope, including frame and shadow,
with the existing hit, reservation and camera plan consuming its new bounds.
The placement correction remains pending human review.

The supplied MTG Arena screenshots place each player's piles near that player's
side of the battlefield. Wizards' [Arena mobile gameplay
guide](https://magic.wizards.com/en/news/mtg-arena/mtg-arena-state-game-january-2021-01-21)
describes opening each graveyard, library or exile object to inspect its known
cards and count. [MTGO's multiplayer
guide](https://www.mtgo.com/getting-started/getting-started-multiplayer) retains
zone access within each player's section. Neither game's two-player or split
screen layout establishes a four-seat seated-table solution. MTGO's automatic
shrinking and duplicated zone displays are not part of this adaptation.

The player liked the ownership arrangement in `133b8bdd`, but found the local
portrait and phase wheel off to the side awkward. Record that candidate's human
review as **issues** for the portrait placement; this feedback does not approve
every pile interaction. The same supplied Arena references keep the player's
life portrait centered above the hand. Restoring that seat anchor is the next
revision, with human review still pending.

The next centered capture duplicated the player name in a resource heading and
again below the portrait. The player reported that repetition in `77e9ea4e`;
record the candidate as having an identity-presentation issue. The follow-up
uses one measured name-and-land header beneath the portrait, followed by tapped
and untapped facts and public states. That same header owns the existing focus
gesture; a placed header replaces the old portrait name and standalone seat
number. A bounded seat header or the complete resource reader remains available
when a full arrangement cannot fit. The supplied Arena references show a single
seat identity; this portrait-associated resource arrangement is our adaptation.
The hand count remains useful because the displayed fan is capped at seven.
Final human review remains pending.

The revision keeps opponents' three distinct piles and up to two current
commanders in their mats' reserved personal areas. The local piles and commanders
form one upright row on the near-left wooden apron, immediately beside the local
mat. Their mat-relative placement, seat facing and shared projection supply the
ownership relationship while the centered portrait, phase wheel and hand retain
their space. Upright measured captions preserve reading direction. The physical
mat dimensions, battlefield lanes, counter band and card sizes are preserved;
the local command caption uses an inline name and quantity below the row.
This four-seat apron arrangement is our adaptation, not a demonstrated Arena
Commander layout. Quantities stay on the actual pile, and a commander's compact
tax stamp stays with its own face. Missing artwork shows a complete name when it fits;
otherwise the same source-attached hover and full reader supply the identity.
Tiny mana-cost or type fragments are suppressed, including at minimum zoom.
A library remains a face-down
stack unless its actual top is disclosed. Graveyard and exile retain their
separate current collections. These are presentation placements of already
authorized objects, not additional knowledge or permission to play them.

The journey is: identify a player's pile beside that player's permanents; hover
its disclosed top to read it; open that exact owner's current public collection;
read an occurrence; return to the same physical pile. Opening or closing a
collection issues no game command. A library choice or actual cast still follows
its current engine-owned route. Cards with retained play access remain beside
the permitted player's hand with their real owner and source zone; they are not
duplicated into the pile to suggest a second physical occurrence. Arena's
[Hideaway presentation](https://magic.wizards.com/en/news/mtg-arena/mtg-arena-state-game-streets-new-capenna-2022-04-21)
tucks its exiled card beneath the producing source, illustrating why source
relationship and an owner's general exile collection must remain separate facts.

Review two, three and four seats from every viewer, with both commanders, empty
zones, a disclosed library top, concealed exile and a crowded field. Check the
whole hover/open/read/return gesture at 1000x740 and a larger window, including
130% text. Pan, zoom and focus must carry the piles with the same player's setup,
including the local apron row, while
preserving the current owner/zone hit and card identity. A card leaving the
battlefield must travel to its actual current zone anchor. Automated geometry
and command checks establish those scoped invariants, not readability or human
acceptance of the new arrangement.

## Restore the seated table plane: 1 November 2026

**Isolated projection prototype; human motion review pending.** The player liked
the older test's card arrival because it felt like sitting at a table, then
identified the regression precisely: “the play mats turn everything to a top
down view.” Their supplied MTG Arena battlefield references show cards lying on
one foreshortened surface, with a cast rising for reading before landing among
the player's permanents. This is an observation of those references; the exact
camera model is our implementation choice.

The existing `card-play.v1` lab journey supplies the comparison: play Forest,
announce Grizzly Bears on the stack, then settle that same occurrence beside
Forest. Mat-relative packing already keeps Forest in place. The earlier oval
layout moved it when Bears arrived, so restoring its packing would lose a useful
property. Retained paired keyframes also show that both layouts use the same
upright reveal; their resting poses differ because the mat layout removed tilt,
shear and perspective. These sampled frames establish poses, not uninterrupted
motion or human acceptance.

The prototype projects cloth, permanent faces, attachment strips and family
envelopes through the existing `TableWorld` seated plane after owner-relative
packing, then applies the existing pan/zoom camera once. The same card pose
drives its artwork, hit target, landing motion and state-label area. Upright
card captions fit inside their actual projected surfaces instead of their
enclosing screen rectangles. Public land totals, counter types and incoming
combat belong to a separate measured, fixed seat HUD beside the existing player
resources. One readout plan owns their full text, painted pieces, scoped targets
and camera reservations. They remain readable while the table moves; camera
occlusion no longer hides the player's state. Counted state overflow opens the
existing complete detail reader. Placement tries full-font arrangements before
using a separately reserved counted-state target; land and incoming-combat facts
remain visible in that fallback. Full current owner names stay in ordinary
arrangements. The bounded terminal slot uses the same public seating ordinal
shown beside the portrait, rather than truncating a long deck/player name or
renumbering with the viewing seat. If no complete measured placement exists,
the existing nameplate explicitly offers **Read resources**, opening the current
owner's full read-only workspace. It does not publish overlapping HUD content
or change portrait targeting. Fixed seat controls and zone rails retain
their authority. Engine state, action permissions, card identity and hand/stack
readers are unchanged.

The player's first projection preview still felt less like a table, and the
mats felt too close. That review is **issues/direction**, not acceptance. The
first follow-up restored the existing continuous oval rim and increased the constant
world-space gaps while keeping every mat's dimensions and card packing. Side
mat gaps increase from 16 to 32 units, and the near/far gap becomes 68. A wider
50-unit side candidate collided with the fixed exile rail in the tapped-land
journey and was rejected. The table material continues beneath the fixed hand;
cards and mats retain their existing board clip. These are prototype choices
for a further human motion and spacing review.

After reviewing candidate `15d5758`, the player said it felt closer but rejected
the round table and the excessive clearance between its edge and the mats.
That is **issues/direction**, not acceptance. The next candidate uses an actual
rectangular tabletop on the same seated plane, rather than an inset pretending
to be a closer edge. Its constant physical footprint leaves 24 units behind the
far mat and 40 in front of the near mat; the latter also supports the existing
near commander's backing. Side aprons retain only the width required for the
unchanged command and pile rails. The far portrait, held hand and zone controls
remain fixed seat HUD. This preserves the physical card/mat plane, wider center
gaps, card dimensions and stable packing; it does not move the zone rails or
claim that their side clearance has been solved. Human review of this exact
rectangular candidate remains pending.

The same candidate fixes a real small-window paint failure at 130% text: a
tilted Llanowar Elves had current 3/3 but its fixed padding left one pixel too
little for that label, and its guessed badge height suppressed the counter.
State rows now measure the actual font and counter glyph against horizontal
slices of the projected card. Both complete labels fit without reducing their
minimum fonts, colliding with each other, or replacing the printed card face.
The production-composition regression runs in the existing pure and headless
presentation checks; the full GPU battlefield journey still tests the actual
paint and pointer behavior at 1000×740 and 1540×980.

Actual-image review of `22bead4` then found a separate fallback-face collision:
Serra Angel's flying/vigilance glyphs crossed its title, and Luminarch Aspirant's
counter occupied the end of its title. Missing artwork still needs a complete,
readable identity. The follow-up shares one measured identity/state allocation
between fallback face paint and state paint. Essential current P/T and counter
amounts retain their measured fonts. A whole fallback title is admitted only
when it fits beside those essential rows; optional keyword glyphs yield to the
actual title footprint. When that small overview cannot fit the whole title,
it omits that on-face title and retains the existing complete source-attached
hover name and full-card reader. It never paints a shortened or overlapped name.
The production regression checks the actual text and glyph drawing commands,
the observed Serra Angel/Luminarch Aspirant/Tireless Tracker cases, and their
real hover → full reader → close gestures at both windows and text scales,
with no game commands. Human review of this follow-up remains pending.

Review the continuous hand → stack → battlefield journey, a tapped card at each
seat, attachments, four-player ownership and a focused mat at both small and
large windows. Confirm that tapping remains a quarter turn relative to its seat,
labels stay readable, inspection never chooses a target, and reduced motion
settles directly on the same plane. Automated `seated-plane` presentation checks
cover geometry and scoped input; they do not establish that the table feels
physical or that a dense battlefield is readable.

## Reconsider history and logs: 1 November 2026

**First payment/history implementation candidate; human review pending.** The player rejected
the text-only history as unreadable and unhelpful, after the short diagnostic
tail could not identify an earlier mana payment. The [history and evidence
proposal](Mana-Table-History.md) records the source audit, game references,
card-based reading journey, shared causal facts, missing payment receipts,
match-scoped retention, disclosure/export boundaries and acceptance cases.

History should explain one actual play through its costs and consequences, with
related repeated effects expandable as counted source groups. Reading must not
reuse a live target/action gesture. Improving typography or retaining additional
polls cannot repair missing event-time facts or chronology. Review the proposed
journey with mass draws, combat, long matches and the player's payment report;
the exact historical bill remains unrecovered. The first source slice now opens
one selected play with its source, actual cost/payment/result facts, Previous/Next
play navigation, noncommitting current-card reading and saved match/report access.
The compact live trail, direct turn lookup and counted trigger/combat workspace
remain planned. Review this exact selected-play journey separately from those
unimplemented surfaces; automated safety and rendered checks do not imply approval.

## Prefer the current mana yield: 1 November 2026

**Source candidate after 0.2.315; human gameplay review pending.** Exact-candidate
local validation and CI belong in the pull request record. The player's The
Eternity Elevator had 32 charge counters, but automatic mana used its three
colorless-mana mode. The retained real-input baseline also lost the upgraded
yield on a small generic bill and could not cover a larger generic bill.

The journey uses the existing payment controls: the player requests automatic
funding for the current unpaid bill; the engine chooses an offered legal mode,
taps its physical source once, pays that bill and leaves the actual remaining
mana visible in the pool. No new control or card-name exception is introduced.
The card keeps its charge counters because the upgraded mode has only a tap cost.

The rules basis is the player's printed card and the engine's current granted
ability. [Wizards' station release notes](https://magic.wizards.com/en/news/feature/edge-of-eternities-release-notes)
explain that reaching a station threshold grants its listed abilities according
to the current counter count. The Elevator's 20+ mode produces one chosen color
equal to its charge counters. At 32 counters, automatic funding should consider
that 32-mana mode alongside its base mode, including when both can cover the
present bill.

Larger output does not replace bill legality. A specific `{C}` requirement can
need the three-colorless mode: [colorless is not one of Magic's five colors](https://magic.wizards.com/en/keyword-glossary).
An any-one-color burst also cannot become a mixture of colors. Equivalent
supported tap-only modes on one source prefer the greater current output;
restricted, destructive, coupled or otherwise unknown modes keep their existing
handling. A manual selection still chooses that exact ability. Current amounts
are copied without resolving an ability or evaluating random expressions.

Review the existing Auto gesture through source tap, paid symbols and remaining
pool at ordinary and enlarged text sizes. Include the colorless exception, a
mixed-color bill and manual mode selection. Real-engine completion and quantity
checks establish rules and input safety; human approval of the payment feedback
remains pending for the exact released candidate.

Known separate issue: the generic Station detail reminder can claim creature
status for a Spacecraft without printed power/toughness. [The station mechanics](https://magic.wizards.com/en/news/feature/edge-of-eternities-mechanics)
describe that distinction. The Elevator's actual granted ability supplies this
payment's rules state; correcting the reminder remains a separate task.

## Read cards while choosing: 1 November 2026

**Card-choice reading revision after 0.2.313; human gameplay review pending.**
Automated validation and exact-candidate CI belong in the pull request record.
The reported **Choose cards** screen offers Mind Stone and
Skybreaker, Sword of Bashenga at a size that makes their rules unreadable. The
player needs to examine either card before deciding which to put on the bottom
of the library, without selecting it or losing the current selection.

[Magic Online's zoom redesign](https://www.mtgo.com/news/frame-refactor)
distinguishes ordinary card actions from a deliberate Large Zoom reading view
that is easy to open and dismiss. Its developers also explain why hiding basic
card information behind unfamiliar input combinations is insufficient. Their
hover-zoom work explicitly considers unwanted popups while moving across a
collection. [Arena's mobile developer article](https://magic.wizards.com/en/news/mtg-arena/mtg-arena-state-game-january-2021-01-21)
separates holding a card to read its detail from selecting and dragging cards
for a mulligan. These are game precedents for noncommitting inspection; neither
source documents our exact **Read card** action beneath a choice.

Our adaptation gives each offered card and already disclosed context card in a
choice or ordering gallery a quiet, visible **Read card** action beneath its
face and selection marker. Face-down cards have no reading action.
The face retains its existing selection click. **Read card** instead opens the
existing full inspector with the exact card's complete face and readable rules.
Rules pages use their measured display height, so **More rules** retains the
remaining text of a multiline card instead of clipping its final lines.
It resolves the original current choice scope and disclosure slot, rather than
using a filtered position or treating a visual ID as permission. An ineligible
but disclosed card can be read without becoming a selectable choice.

**Back to choices** or Escape returns to the current choice collection with its staged
cards intact. Reading and returning send no engine reply; the explicit
confirmation still submits the selection. A changed input, revoked disclosure
or concealed face must not leave a captured card readable. Right-click remains
a supplemental reading gesture, rather than the only way to discover details.
Read-only reveals retain their existing click-to-read card reader.

This candidate retains deliberate reading instead of adding hover enlargement
or moving the choice row whenever the pointer crosses it. The intended benefit
is keeping rapid bulk selection usable while making reading discoverable.
MTGO's Large Zoom does not establish that this extra action is comfortable for
a large Commander collection. Review the complete choose/read/return/confirm
journey at 1000 x 740 and a larger window, including enlarged text, selected and
unselected cards, duplicate printings, full-art cards, disclosure withdrawal and
an input changing during inspection. Record human review for the exact candidate;
automated command and geometry checks cannot supply that approval.

## Keyword explanations: 3 November 2026

**Source candidate after 0.2.356; human gameplay review pending.**
The player wants to hover a keyword and read its meaning. Arena's
[desktop inspection gesture](https://magic.wizards.com/en/news/mtg-arena/mtg-arena-state-game-january-2021-01-21)
and Magic Online's [hover-inspection design account](https://www.mtgo.com/news/frame-refactor)
support reading at the source without committing an action. Hearthstone's
[documented keyword-tooltip alignment](https://news.blizzard.com/en-us/article/21098848/hearthstone-update-october-17-happy-hallow-s-end)
likewise keeps help attached to the object being read. These sources establish
the gesture and contextual association, not an exact current Arena geometry or
a measured universal dwell time. The timing and placement below are our adaptation.

The source is a visible effective keyword: its existing battlefield icon,
the exact keyword row beside an inspected permanent, or an underlined phrase
on that card's readable Rules face. Hover for 0.35 seconds to reveal the complete
engine title and reminder beside the source. Reduced motion displays it immediately.
Moving into the explanation keeps it readable; leaving it and its source dismisses
it after a brief transit allowance. Escape dismisses help first. Hover and clicks
on help never cast, activate, choose a target or answer a required decision.
Reading pauses local automatic continuation through the existing inspection
gate; the host's decision clock continues. Loss of disclosure, changed keyword
facts, dragging, an obscuring modal or focus loss revokes the old help.

The popup measures full text and mana symbols before placement, expanding its
width for a long reminder rather than shrinking its font or limiting it to four
lines. Current action controls, payments, portraits and the inspected card retain
their space. Different Ward costs keep separate descriptions; an icon can refer
to several qualified instances. Fully occupied layouts still have no universal
fit guarantee and require visual review at both supported window sizes.

Help uses existing public engine descriptors, including gained abilities and
parameterized reminders. It does not guess a definition from a card name, the
legacy combat-keyword hint, an unrelated prose mention or another printed face.
Catalog cards and alternate-face records currently lack these descriptors.
Printed artwork has no word hit geometry: use the existing Rules flip or R for
text hover. Review the whole hover, source-to-popup, dismiss and disclosure-loss
journey at 1000 x 740 and 1540 x 980, including 130% text, multiple Ward costs,
missing descriptions, required decisions and reduced motion. Automation and
agent inspection do not constitute human acceptance.

## Readable passing controls: 1 November 2026

**Source revision after 0.2.350; human gameplay review pending.**
Automated validation and exact-candidate CI belong in the pull request record.
The first named **ACTIVATION STOP** card made the ability
readable, but the player's Ghost Town screenshot shows that a persistent source
card obstructs the table. Its replacement hid Skip behind an understated entry,
a list row and a full reader. The player then reported that ignoring abilities
seemed unavailable and they were repeatedly passing. The intended journey is to
find the ability controls beside Auto, expand them, then explicitly skip one
exact activation or read it without changing a preference.

The player's retained logs also showed waiting ending without an intervening
public action. A real Omnath reproduction found a separate engine cause:
affordability checks borrowed and refunded floating mana while publishing both
steps as actual resource changes. The existing payment-preview scope now restores
the exact pool inventory and order without publishing hypothetical changes. Real
payments, new effects and required decisions retain their normal interruption
boundaries. This fixes a reproduced cause of repeated stops; the bounded historic
logs cannot attribute every reported stop to it.

[Magic Online's gameplay controls](https://www.mtgo.com/getting-started/getting-started-tips-tricks)
put effect-specific yield and optional-answer choices behind a right-click on
the actual stack ability. Its separate clear-yields shortcut preserves an
explicit way back to manual decisions.
[Arena's mobile FAQ](https://magic.wizards.com/en/news/mtg-arena/mtg-arena-mobile-faqs-2021-01-28)
places Full Control behind a tap-and-hold on the player's avatar. Its
[January 2021 developer article](https://magic.wizards.com/en/news/mtg-arena/mtg-arena-state-game-january-2021-01-21)
describes tapping a tucked hand to fan out its cards and tapping the battlefield
to tuck them again. These observations support a quiet seat-attached entry and
deliberate expansion. Neither game documents this exact saved-activation list;
the counted entry, drawer and desktop gestures below are our Commander adaptation.

The collapsed **Auto · Abilities · N** button sits beside the portrait's timing
controls, with a measured label, the existing visible control surface and a
minimum 40-pixel hit height. It replaces the persistent first-source card. Its count
includes current activation stops and retained skipped activations; it must not
imply that every entry is skipped. Current unskipped options keep the entry
available even while ordinary Auto uses no decision dock. Clicking opens the
`priority-stops` list,
which separately states how many activations Auto is skipping until the next
own turn. Reading the list sends no game command.

Each entry retains its complete measured source name, readable ability rules and
current stop/skip status. Separate abilities from the same source remain separate
entries with their own exact IDs and rules. A long rules preview ends with
**Read complete ability**; selecting the entry's name, rules or reading area opens the existing
**Auto · This activation** reader with that exact ability's complete rules.
Each row has a separate visible **Skip until next turn** or **Stop for this
ability** button. These buttons do not overlap the reading target, so changing a
preference does not require opening a full reader. Two abilities on the same
source retain independent buttons and exact engine IDs.
Changing a preference keeps the open list or reader in place, so the player can
change several activations without reopening it. Each next click uses the fresh
engine-issued controls after the preceding change; retaining the view does not
retain an old decision's action permission. This is a direct response to the
player's repeated-reopening report, within the existing adaptation above.
**Back to list** returns to the same list. **Back to table**, Escape or
clicking outside dismisses the expanded surface without changing Auto, Hold or
any saved rule. The small list expands into a wider measured, multi-column
workspace before using navigation when full-size entries still exceed the
available space. It does not reduce names to ellipses or turn the table into a
permanently occupied scrolling settings panel.

**Skip until next turn** (or **Skip this activation** in the full reader) changes
only the current engine-issued ability ID;
**Stop for this ability** restores that exact retained stop. A skipped ability
remains manually usable, and other available responses still stop Auto. Hold
or Full Control pauses the preference's automatic effect. The list labels that
paused state; changing one skip does not enable Auto or release Hold. Yielding priority,
answering an optional trigger and ignoring an available activation remain
different permissions with their existing lifetimes.

Artwork requires the exact currently disclosed card handle. A missing handle
retains the disclosed full name and rules without guessing a face. An expired
selected ID closes its reader rather than selecting another activation. Opening,
reading, returning to the list and collapsing never cast, activate, pay or answer
a required choice. Current action scopes and visibility permissions are unchanged.

Routine Auto also exposes a larger **Take control** action near the portrait
while polling or sending. It holds Auto for the current turn and reconciles a
pass already submitted; it cannot undo that pass. Reading pauses continuation
without passing, while the host's configured decision clock continues. **Wait
for action**, **Pass once** and the finite **Resolve these** queue retain their
existing consent and interruption boundaries.

Arena's tucked hand and MTGO's source menu do not establish readability for a
Commander list containing many distinct or identically named abilities. Long
same-source previews may need inspection to distinguish their complete rules.
Review
the full collapsed/list/reader/return journey at 1000 x 740 and 1540 x 980 with
130% text, multiple sources, same-source abilities, long names, retained rules
without artwork and expiry during inspection. Keep the stack queue, required
decision and Take control reachable. Earlier `PriorityAbilitySmoke`,
`PriorityContinuationChecks` and priority-flow results covered the previous
source card and reader; they do not validate this list candidate. Its automated
checks, rendered inspection and human gameplay review remain separate and pending.

## Large cleanup hands: 30 October 2026

**Source candidate after 0.2.297; local checks passed; exact-head CI and human review pending.** The
reported journey has 35 cards in hand and requires discarding down to seven.
Individual engine clicks turn this into 28 requests, and the existing prompt
does not publish its exact hand-reduction bounds.

Arena's [Strixhaven developer notes](https://magic.wizards.com/en/news/mtg-arena/strixhaven-mtg-arena-digital-release-notes-2021-04-07)
describe choosing an actual hand card for a discard. Magic Online's
[gameplay guide](https://www.mtgo.com/getting-started/getting-started-gameplay)
describes expanding zones and hovering cards to read them. Adapt those physical
card and expanded-play-space interactions using the existing Mana Table hand
spread, camera and full-face reader. These references do not establish a
choose-the-keepers mode in Arena, or prove that a large fan stays usable.

The candidate opens the hand spread when keeping the smaller set is useful.
Its task is **Choose 7 cards to keep**, using Forge's effective current limit.
Clicking a card reads it; its **Keep card** action stages that exact occurrence.
Kept cards receive a mark without rearranging the remaining cards. The player
can change those choices, pan or zoom, and read any offered card before one
**Discard 28 cards** confirmation. The original engine receives the 28-card
complement as one validated answer. An eight-card hand requiring one discard
retains the smaller discard selection. No seven-card rule is inferred locally.

Only an engine-owned whole-hand reduction grants this presentation. A changed
viewer, input, candidate set or limit retires the draft. Ordinary targets,
discard costs, ordering and mulligan choices retain their own semantics.
Review the whole 35-card journey at 1000 x 740 and 1540 x 980, including identical
printings with different occurrences, a deep card, revision while reading,
changing one's mind and the actual discard result. Automation establishes
command safety and geometry; human comfort remains pending.

## Reader rules control and phase markers: 30 October 2026

**Source candidate; local checks passed; exact-head CI and human review pending.** Actual window
review found the Rules footer below a large current card overlapping the local
phase arc. Its source placement and phase geometry were unchanged from the
earlier base; a test-only run separately reproduced the whole-footprint overlap.
Both centers still reached their own targets, so checking centers alone missed
the competing painted and clickable edges.

Wizards' [Arena gameplay image](https://media.wizards.com/2020/images/daily/m7g4ren4_gameplay.png)
shows a recognizable Mire's Grasp at the right with phase glyphs and Resolve in
a separate region below. Its [January 2021 article](https://magic.wizards.com/en/news/mtg-arena/mtg-arena-state-game-january-2021-01-21)
describes inspecting a card separately from dragging it to cast. That mobile
example does not establish current desktop placement, four-seat scaling or a
Rules/Artwork flip control. Keeping our existing flip gesture separate from
fixed turn controls is a Mana Table adaptation.

The player intends to read the exact current pinned card. Clicking its existing
Rules control turns that same occurrence to complete text; Artwork returns it.
The current source action and bill remain available, and reading sends no engine
reply. A deliberate phase click still changes its own saved stop independently.
Existing disclosure, decision and passive-overlay admission remain authoritative.

The reader owner places its current actions first, then the complete footer and
shadow against those actions, the current reader and fixed control geometry.
Early composition cannot borrow the preceding bill: an already composed bill
can reserve its space, while a later bill reserves the current footer. The
existing bounded workspace accepts this actual short footprint without changing
its default minimum height or search. It first considers physical background
faces too, then retains the reader/action/bill/fixed regions if that pass collides.
If even that bounded pass cannot clear its retained regions, the controls remain
visible at its least-overlap result. This is an explicit crowded-table limit,
not a universal guarantee of a clear region. Review both real gestures at small
and large windows, including 130% text, separately from human UX acceptance.

The local candidate passed 2623 full headless checks and both actual window
journeys at 1000 x 740 and 1600 x 900, with 84 canonical checks each. Agent review
of all eight new Rules/Artwork window captures found the footer separate from
the phase arc, with its labels and current card/bill/action continuation intact.
C4 reading covers both 100% and 130% text with reduced motion; ordinary C1 payment
captures remain 100% only. This review covers the footer. The unchanged large
card body still reaches the upper phase markers in these scenes; that separate
reader-body placement issue is queued for another audit.

## Reading floating mana at its seat: 30 October 2026

**Source candidate; local checks passed; exact-head CI and human review pending.** The earlier C4
inspection replaced its portrait, Island and current card/bill with a large
dimmed sheet containing one resource row and general mana prose. The new
candidate expands those same resource symbols beside the inspected seat,
keeping their full color names and actual amounts under the short label
"Unspent mana". Known colors include zero; an empty pool cannot retain an old
positive amount. Extra public keys keep their literal names without invented
source provenance, snow status, restrictions or affordability.

Wizards' [official snow mana-pool image](https://media.wizards.com/2020/images/daily/m7g4ren4_snow_mana_pool.jpg)
places counted resource symbols next to the avatar while recognizable lands
remain on the battlefield. Its [January 2021 developer article](https://magic.wizards.com/en/news/mtg-arena/mtg-arena-state-game-january-2021-01-21)
describes manual mana addition, holding a card to read it and dragging it to
cast. The mobile reference does not establish current desktop inspection or
four-seat placement. The expanded named-symbol arrangement and dismissal here
are Mana Table adaptations; no verified reference demonstrates Arena uses this
inspector transition. The source-hover reference below separately grounds the
connection between a hand-cost estimate and its physical mana sources.

The player intends to read this seat's already-floating resources while keeping
the object that prompted the question. The source is the existing portrait pip
and its current OpenManaPool intent; the target is that same seat's current
public Mana map. A pip click expands it; existing CloseView or Escape returns to
the table. A valid pinned hand occurrence, physical Island and current bill
remain visible through opening and dismissal without another card click.
An excluded C1 pip beside an unpaid blue bill follows the same reading route;
usable payment pips retain their existing spend gesture and engine permission.
Reading itself submits no game command and pauses automatic passing.
Opening this resource reading closes an existing chat drawer and its focus
through the normal chat close path, preserving unsent text. Closing the reading
returns the chat toggle; it never reopens the drawer automatically.

Passive pin retention belongs to the existing presentation policy; it does not
admit new reading or action gestures through an overlay. Only the passive
surface and its existing dismissal remain active after every late painter.
Higher guide/activity/update views keep their own input. The guide deliberately
clears the old reader; closing it cannot restore that card or action. Accepted
game/viewer/decision changes, recovery even without a new snapshot, terminal
state and seat loss retire this reading. Same-decision pool updates refresh
immediately. A private or removed source retires through current-occurrence
checks, with no remembered face or restore step.

The complete measured expansion reserves current physical cards, reader,
bill/source/output footprints, other pips, portraits and turn controls using
the existing finite workspace search. A fully clear bounded candidate takes
precedence over a colliding candidate; existing distance and source/overlap
costs choose within each class. The decision dock's own visibility policy also
owns its placement reservation: a suppressed dock cannot push the expanded
resources away from their portrait. Normal board-layout reservations keep their
existing defaults. The five preferred placements can project along their row
and column into a clear interval before the original bounded edge fallback.
This sparse authored journey must be
reviewed at 1000 x 740 and a larger window, at 100% and 130% text and with reduced
motion. A fully packed battlefield may still have no clear placement. Source,
edge-seat and crowded-table review remains separate from automated geometry;
automation and agent inspection do not establish human acceptance.

## Floating mana in a hand-cost preview: 30 October 2026

**Source candidate; human review pending.** In MTG Arena, mousing over a spell
or ability previews the mana sources Auto Tap would use, as documented in
[Wizards' 2025.53.0 patch notes](https://mtgarena-support.wizards.com/hc/en-us/articles/43247211334292-Patch-Notes-2025-53-0).
The player's supplied Arena screenshots place actual floating pips and their
quantities beside the portrait. Neither reference establishes Arena's precise
floating-pip accent. Connecting those existing pips to our nominal source
suggestion is a Mana Table adaptation; its bounded planner is not Arena Auto Tap.

The player's intent is to read which existing resources could cover the actual
hand card. The source is that visible hand occurrence and its current cost
offer; the targets are the actual source cards and the portrait pips named by
the same funded nominal plan. Hovering the card reads the cost and quietly
accents only those own pool colors, alongside the existing source illumination.
For {1}{U}, C4 floating plus an Island can suggest one colorless and one blue,
while the pip still displays the full actual 4. Clicking that pip keeps its
read-only pool inspection. Reading submits no engine command; dragging or the
current cast action still begins casting and retires this estimate. The actual
payment's remaining bill and Spend permissions then govern the pips.

The accent follows the exact current source-query binding and is recomposed
after this frame's pool geometry. Missing, unsupported, ambiguous, stale or
unfunded previews withhold it; a failed bounded search does not prove the spell
unpayable. Priority and decision ownership must explicitly name the local viewer.
A changed source, prompt, viewer, pool or priority owner retires the
old cue. Review the controlled C4/Island hover, preview withdrawal and existing
pool inspection in the normal mana-payment smoke at 1000 x 740 and a larger
window, including 130% text. Automation and agent captures do not supply human
acceptance of how clearly the estimate reads.

The bill also reserves current displayed battlefield faces when its funding
metadata disappears. A physical card keeps its space independently of whether
the planner knows how it could contribute. The existing bounded workspace
search uses the measured bill width and nearby source/obstacle positions; on a
fully packed table its existing fallback still cannot guarantee a clear region.
The sparse C4/Island withdrawal review must keep the printed-cost bill separate
from that Island, the actual pool and portrait controls at both text scales.

The broad generic inspector observed with this preview prompted the separate
contextual-reading source candidate above. Acceptance of that inspection
transition remains pending independently of this quiet preview cue.

## Floating mana during payment: 30 October 2026

The player's supplied MTG Arena mana references place floating mana symbols and
quantities beside the player portrait while the battlefield remains visible.
This is direct evidence for keeping resources with their seat; those stills do
not establish Arena's hover behavior. The contextual explanation below is our
adaptation to the reported confusion about colorless mana and payable costs.

The player points at an existing floating mana pip to read its full color name
and current amount. During an owned payment, an explicitly excluded color also
explains that it is not usable for the remaining cost. A currently usable pip
keeps its Spend guidance and exact spend action. Clicking an excluded pip opens
the existing read-only pool inspection, then closing it returns to the pending
card and its remaining bill. Reading never spends mana or advances the engine.

The explanation follows the current payment's explicit payer and usable-color
set. Missing metadata, foreign decisions and recovery do not establish an
exclusion. The remaining bill and current source offers stay authoritative;
the caption does not infer a particular restriction or calculate another mana
total. The existing scoped hit and foreground-input rules own every gesture.
Each frame recomputes the cue, so a changed bill or payer retires the old meaning.
The caption composes after the actual current funding symbols and bill. Their
measured paint bounds reserve space beside the pip; prior-frame geometry and
source-card bounds alone cannot protect a contribution symbol above that card.

The next source iteration also measures each complete contribution quantity
before placing its neighbor. A mana source with 100 or 1024 charge counters must
keep its full output readable at enlarged text; a fixed label width or fixed
advance can clip the amount or cover the next color. The measured strip stays
beside the same source card and inside the viewport, with its actual paint
reserved against the pending bill. Panning a source partly past an edge keeps
its complete output visible; moving the source fully offscreen takes its
annotation with it. This extends the source-attached resource
arrangement in the supplied Arena references; those stills do not demonstrate
these large values or this exact spacing. Reading changes no payment or source.

Review `mana-payment.v1` at its colorless-floating/blue-remaining checkpoint and
its exact colorless payment. Inspect actual windows at 1000 x 740 and a larger
size with 130% text: the caption, pending card, bill, pips and portrait controls
must remain readable together. Headless and physical-pointer checks establish
scoped behavior; agent captures do not establish human clarity acceptance.
Human review of this source candidate remains pending.

## Replacement and committed-result continuity: 28 October 2026

The player's supplied MTG Arena sequences show a played source, an inspectable
stack occurrence and live counters/P/T on the affected card while the battlefield
stays visible. Blizzard's [Hearthstone VFX developer account](https://news.blizzard.com/en-us/article/22552047/developer-insights-the-art-behind-the-science)
describes effects communicating results supplied by the server. Wizards'
[Arena engineering account](https://magic.wizards.com/en/news/mtg-arena/on-whiteboards-naps-and-living-breakthrough)
describes why an event's historical value cannot be recovered from an object's
later state. These are primary references for result continuity and historical
facts, not evidence about either game's complete private architecture.

Our adaptation is to keep the existing source/stack/recipient journey and feed
it committed outcomes from the same execution model used by AI history. The
player reads the existing stack source by hover; only a current legal answer can
commit. A replacement can prevent a change while the original spell still
resolves. Pir can change a one-counter instruction into an actual two-counter
result. A lethal damage receipt and a later creature's departure are separate
facts unless the engine supplies their relationship. Quiet no-op checks and
declined replacements must not become generic "Ability resolved" announcements.
There are no new player controls or explanatory panels in this slice.

The native recorded journey follows Loch Mare's payment/draw, the new Chasm
Skulker trigger and Pir's replacement through production presentation. Historical
observations cannot execute commands. Headless review checks identity, source
reading, exact counters, ordering and read-only authority; it does not assess
whether the timing or emphasis feels right. That native journey's capture
contains no original dwell or pointer/camera timing, so its fixed-tick playback
cannot establish actual pacing. The next source iteration supports an optional
timeline captured at production presentation acceptance, preserving reading gaps
and final dwell through the same session pump. It changes no player controls or
spatial arrangement. This is a diagnostic adaptation of the supplied Arena
source/stack reading journey, not a claim about Arena's implementation. Timed
recordings retain baseline motion/text/table/viewport settings; pointer/camera
input, pre-window animation progress and asset loading remain unrecorded.
Arena's two-player reference alone
also does not establish readability at four-player scale.

**Human review: pending for this source candidate.** Review the real draw and
replacement at both small and large table sizes, full prevention, and lethal
damage followed by departure. Check that the actual source remains inspectable,
the final recipient state is legible, and a fresh trigger requires its own
response without repeating already acknowledged work. No human acceptance is
inferred from passing checks.

## Finite repeated decisions: 28 October 2026

The player reported paying for a draw burst with 55 Panther Idol triggers and
having to alternate Resolve these and Cancel for every occurrence. The source
piles preserved the objects, but priority consent did not express the player's
actual decision to decline the repeated optional payment. That interaction is
rejected. It also does not scale to a token army's combat declaration.
The repository's Marvel Super Heroes Commander edition identifies Panther Idol
as Mind's Eye (MSC collectors 288 and 447). Its actual Drawn trigger offers the
optional {1} payment through a Draw ability with a cost, without an
`OptionalDecider` script parameter. Consent must follow that real input and its
producing trigger, rather than a displayed name or one optional-trigger spelling.

The reference is Magic Online's
[effect-specific yields and optional answers](https://www.mtgo.com/getting-started/getting-started-tips-tricks).
Its gesture begins on the actual stack ability; yielding and Always No are
separate permissions. Its [September 2025 group-yield update](https://www.mtgo.com/news/through-the-omenpaths)
captures the current stack, leaving later arrivals outside that consent.
The [August 2026 combo improvements](https://www.mtgo.com/news/combo-play-improvements)
show saved choices attached to their source and a visible automation marker.
That article also describes an automated optional loop which cannot immediately
be stopped manually. We retain an immediate Take control gesture instead.
These are observed game controls. A finite, explicitly captured set of our
execution identities and a completed/remaining presentation are our adaptation,
not claims about MTGO's internal model.

The journey starts at the actual optional payment beside its source card. The
player can decline that payment once or deliberately choose **Decline N +
resolve queue**. This explicitly combines two permissions: decline only the
current engine-described equivalent optional costs, and yield priority for the
whole currently captured queue, including interleaved triggers from other
sources. A different optional cost still stops. It never accepts or spends a
cost. Each answer still uses its own current engine permission; each trigger
still resolves separately, with the other seats' response windows. Source-effect
progress and whole-queue completed/remaining counts stay visible while that finite
work proceeds. Take control remains beside the local portrait during costs and
choices. Hovering or opening the source pauses local continuation for reading.
A new response or an unmatched required choice takes attention immediately.
That finite gesture does not set a future answer preference or match by display names.

Only explicitly captured repeated work uses the grouped presentation beat.
The initial source/effect remains readable and the live count reflects actual
terminal execution receipts. Ordinary spells and unrelated changes retain their
normal pacing. Historical execution events and source-linked public changes
remain separate retained facts; presentation grouping does not rewrite them as
one simultaneous effect or predict a final counter total. Providers that
advertise finite server yields may circulate this seat's priority on the same
captured queue without a network command for every pass. Each seat consents
independently; reading, Take control, a new response or another required choice
withdraws that exact grant. Captured progress pulses preserve the same grant.
Attempting a manual action first visibly takes control and asks for a fresh
action once priority returns; old action commands are never replayed.

For combat, the observed [MTGO red-zone journey](https://www.mtgo.com/getting-started/getting-started-gameplay)
stages attackers and blocker-to-attacker assignments before confirming the
declaration. Selecting physical token groups and previewing many assignments is
our extension; those official controls do not prove a usable 100-blocker
experience. Arena's [250-token limit and per-trigger engine work](https://magic.wizards.com/en/news/mtg-arena/mtg-arena-state-game-december-2020-12-07)
also do not establish four-player readability. Review both realistic scale and
mixed restrictions rather than replacing cards with tiny boxes.

The source combat journey is **Group blocks**, select the own physical token
group, select the incoming group, then **Assign N blocks**. The ordinary
**Confirm blocks** remains a separate final gesture after those actual
assignments are observed. All blockers and All incoming select the same current
occurrences when several physical groups are involved. Selection and proposed
pairings send no command; the review shows selected counts and unpaired
attackers. Take control stops later assignments while observing any toggle
already sent. This first arrangement pairs at most one selected blocker with
each selected uncovered attacker through current published eligibility. It does
not solve tactical blocking or joint restrictions such as menace; the engine's
declaration problem and final confirmation remain authoritative.

Actual GPU inspection rejected the first source candidate despite its passing
pointer checks: the negative batch action and assignment count were ellipsized,
and staging 100 blocks expanded the two armies into 200 tiny faces and crossing
individual arrows. A retained full label string in a draw command did not prove
that its glyphs were visible. Decision controls now reserve their actual measured
font width or a complete multiline block; the same check covers the single
negative payment answer.

The replacement keeps the explicitly selected combat formation through staging,
review, interruption and the same combat's retained result. A new declaration,
combat end, game, viewer or turn retires that presentation context. Intrinsic
public state, controller, actual defender and blocking capacity separate the
initial physical cohorts. A monotonic partition then separates differing counts
of assigned and eligible neighbors by cohort. This summarizes actual topology;
it does not claim graph isomorphism or identical exact legal options. Unknown
members or defender facts remain individual. One counted line represents each
actual cohort relationship, with the count taken from the real assignment edges.
Exact member identities, individual inspection/editing and separate engine
confirmation remain available. Canceling another preview cannot undo the
readability of a declaration already staged. This extends the observed game
gesture above; Arena's limited battlefield does not establish this 100-creature
formation as human-approved.

**Human review: pending for this source candidate.** Automated journeys must
exercise 55 actual scoped declines alongside 55 Toothy triggers, reading,
interruption, Take control, and unknown or foreign
prompts at 1000x740 and a larger window. The optional-payment Panther checkpoint
is authored presentation evidence, not a claim that it reproduces that card's
script. The real-engine Mind's Eye case separately covers Panther Idol's exact
rules family with its controller in another seat; Nadir Kraken remains an
additional optional-trigger control. Server-capable presentation checks exercise stable grant identity and
explicit withdrawal. Combat checks select actual physical groups of 100 at
both sizes and preserve identities/camera when entering and leaving the mode.
These establish control safety and composition, not engine rules proof or human
acceptance. Real-engine retention and circulation have separate integration gates.

## Optional payment preferences: 29 October 2026 (source candidate)

Panther Idol's actual Mind's Eye trigger must not ask whether to pay when there
is no available funding route. Empty floating mana alone does not establish
that: an untapped land can pay. The rules provider separately certifies a fixed
original bill and current funding availability. Unknown and unsupported routes
remain explicit questions; the UI never infers impossibility from its mana estimate.

The reference is the same observed [MTGO source-specific Yes/No controls and
automation marker](https://www.mtgo.com/news/combo-play-improvements) described
above, separate from yielding priority. The player's intent starts at this actual
source's optional bill. **Pay once** and **Decline once** answer one occurrence;
**Ask**, **Auto pay**, and **Auto decline** configure this ability for this game.
Auto pay is available only for a supported, currently funded literal mana cost.
Each ordinary funding gesture rechecks the current payment; sacrifice, life,
targets, variable bills, mana with spending effects and unsupported routes still
need manual play. This conservative funding scope is our adaptation, not a claim
that MTGO uses the same payment model.

A quiet marker stays on the actual source permanent. Reading that card reveals
the saved cost and **Ask instead**, including after its prompt has ended. Reading
pauses continuation; Take control clears source preferences while reconciling a
command already sent. No preference passes priority. A changed original bill,
lost source/control/visibility, new match, recovery or interrupted funding chain
withdraws or pauses the relevant permission. Source and ability identities, not
card names, bind future answers. These preferences are match-local, not saved
deck data. A proved unpayable cost is declined quietly, including inside the
existing captured-resolution queue; it does not grant permission to spend later.

**Human review: pending for this source candidate.** Authored production pointer
journeys at 1000x740 and 1540x980, enlarged text and reduced motion check the
whole source/answer/marker/reader/Ask journey and Take control. They are separate
from real-engine funding tests and from whether people find the controls clear.

## Full reader clearance: 30 October 2026 (source candidate)

Wizards' [January 2021 Arena article](https://magic.wizards.com/en/news/mtg-arena/mtg-arena-state-game-january-2021-01-21)
distinguishes holding a card to read its detail from dragging it to cast. Its
[official gameplay image](https://media.wizards.com/2020/images/daily/m7g4ren4_gameplay.png)
keeps a full Mire's Grasp above separate phase and Resolve controls. These mobile
references ground full-card inspection and separation of play controls. Our
precise clearance and four-seat placement are adaptations, not observations of
current Arena desktop behavior.

After dismissing floating-mana inspection, the player keeps the same current
pinned card and bill. Rules/Artwork flips that occurrence; a deliberate phase
click changes its own saved stop. Reading submits no engine reply. Current
snapshot visibility and decision scope continue to govern retention and actions.

The card keeps its full dimensions. Its owner moves a colliding target along the
nearest clear row or column using separate frame/shadow pieces and individual
visible phase reservations. Their empty bounding-box corners are usable space.
The study state column is reserved once beside the face. A clear target stays
fixed; if neither axis fits, the full-size target remains. Existing motion still
connects the displayed card to its target; settled clearance does not establish
clearance throughout animation or on every packed table.

The bill also reserves the current painted land summaries and player nameplates,
using measured land text at the current scale and painted nameplate bounds.
Those footprints belong to this frame
and are passed by the bill's painter into the existing workspace placement.
This keeps the enlarged-text bill from covering another player's resources.

**Human review: pending for executable candidate `0f5c3d63dddada13e8749df75944f197c5b84237`.**
Both actual window sizes and both text scales cover the full card, bill,
Rules/Artwork and phase-stop continuation with zero reading replies. Automated
checks and agent visual review are separate from player acceptance.

## Optional target selection: 30 October 2026 (source candidate)

A player reported selecting Crackle with Power targets with no apparent result;
the precise stalled step is unknown. A real-engine reproduction chose X=2,
selected one player, explicitly confirmed that subset, paid eight mana and dealt
ten damage. This matches the [official Strixhaven ruling](https://magic.wizards.com/en/news/feature/strixhaven-school-mages-and-commander-2021-edition-release-notes-2021-04-16),
but does not establish the cause of the reported failure.

The observed game reference is Forge's actual
[`InputSelectTargets` gesture and prompt](https://github.com/proflayton/Mana-Table/blob/a9dda0790a855f1edad456a69dfa8d200338c7ba/forge-gui/src/main/java/forge/gamemodes/match/input/InputSelectTargets.java):
selecting a player updates its named targeted list and remaining capacity, while
OK finishes a valid subset. Our damage-focused presentation hid that prose and
had no structured replacement for its selection summary. This adapts that game's
staged-choice information into our existing completion area; it does not claim
an observed Arena multi-target layout.

The player's intent is to choose recipients for the current spell's announced
damage, then finish the chosen subset. The current source, legal card/player
targets and confirmation remain engine-owned. A target click refreshes the same
choice's progress. The dock shows, for example, **1 of up to 2 targets**,
**Selected: Targeted opponent** and **Confirm 1 target**. A reported optional zero
uses **Choose no targets**. Names wrap fully. Reading, polling and the first target
click do not imply completion; a deliberate current confirmation advances the
engine to its next cost or stack step. Older engines retain their existing labels
when progress is unavailable. Staged choices stay private to their controller.

**Human review: pending for this source candidate and the optional-subset journey.**
Real-engine resolution, schema checks, authored pointer journeys and actual-window
review are separate forms of evidence. The original secondhand failure remains
unconfirmed; improved feedback is not proof that every reported cast now works.

## First numeric step: 30 October 2026 (source candidate)

Forge's [announcement call](https://github.com/proflayton/Mana-Table/blob/a9dda0790a855f1edad456a69dfa8d200338c7ba/forge-gui/src/main/java/forge/player/PlayerControllerHuman.java)
supplies the actual numeric range; its [integer chooser](https://github.com/proflayton/Mana-Table/blob/a9dda0790a855f1edad456a69dfa8d200338c7ba/forge-gui/src/main/java/forge/gui/util/SGuiChoose.java)
offers legal numbers before a separate response. Our existing plus/minus buttons
are an adaptation of choosing that value, not an observed Arena stepper.

For a fresh Crackle with Power X prompt, the player clicks plus to display 1,
then 2. Only Confirm sends the current scoped number. The retained baseline
showed the first plus leaving the empty draft unchanged with zero commands.
The existing `DecisionSession` now owns stepping for its current number draft:
an empty string starts from zero on a deliberate step, using the engine's bounds.
Nonempty invalid text, including whitespace, remains available for editing.
The existing widened arithmetic and explicit confirmation route remain intact.

**Human review: pending for the first-step journey.**
The authored pointer regression is separate from real-engine casting evidence;
this finding does not establish the cause of the secondhand target-selection report.

## Read current casting cost: 28 November 2026

**Source candidate; human review pending.** The player's supplied Mana Table
screenshot shows The Great Henge's printed {7}{G}{G} repeated under SPELL COST,
with no current reduction. The player cannot determine what casting will spend.
The existing [Arena hover reference](https://mtgarena-support.wizards.com/hc/en-us/articles/43247211334292-Patch-Notes-2025-53-0)
documents reading proposed mana sources before committing. Our adaptation keeps
the same hand occurrence, full card face, source-attached cast action and existing
cost caption. That reference does not establish our cost-adjustment calculation
or prove its behavior for every Magic mechanic.

The intent is to read the price of the current casting route. Hovering or clicking
the hand card requests its current authorized source catalog; the existing bill
shows CURRENT SPELL COST when Forge can evaluate deterministic adjustments.
With a six-power creature, The Great Henge reads {1}{G}{G} alongside its original
{7}{G}{G} face. Inspection spends nothing. The cast gesture still begins the
ordinary engine journey, whose actual unpaid bill replaces the preview.
BASE SPELL COST explicitly warns that unresolved choices or unsupported modifiers
can change the amount. X remains a casting choice. Adjusted commander tax appears
once; unknown base costs retain the existing public-tax addition.

Real-engine checks compare these previews with actual payment for no reduction,
greatest power, multiple generic discounts, a raise before reduction, Trinisphere,
and commander tax. Repeated reads preserve state and retained execution handles;
losing the strongest creature invalidates the old reduction. Presentation checks
exercise current/base captions, source replacement and tax once, separately from
the actual Forge rules checks. Review images at 1000x740 and 1540x980 show the
production reader with real artwork; the controlled fixture is not a live game.

## Springleaf Parade and 28 Tribute triggers: 28 November 2026

**Source candidate; human review pending.** The player reported casting Springleaf
Parade for X=28 with Tribute to the World Tree, then repeatedly resolving its
triggered abilities. Their public history confirms the cast and resulting Tribute
triggers on turn 33. The existing finite continuation was a secondary, uncounted
Resolve these action beneath the prominent single-resolution button.

Arena provides a related reduction in gestures: Wizards' [Sylvan Library developer
diary](https://magic.wizards.com/en/news/mtg-arena/dev-diary-sylvan-library)
describes a common-path card selection and one confirmation button, retaining a
detailed path where other effects require it. Its [December 2020 article](https://magic.wizards.com/en/news/mtg-arena/mtg-arena-state-game-december-2020-12-07)
also explains why the engine still evaluates each trigger. Neither reference
establishes Arena's current Resolve All placement, timing or multiplayer behavior.
The counted finite-queue gesture below is our adaptation.

The player's intent is to accept the current disclosed queue once. Its source is
the existing stack and its target is the exact pending occurrences. The prominent
response action now reads **Resolve all 28**, with **Resolve one** as the separate
single action. Clicking the batch registers the existing finite consent; each
priority handoff and each Tribute branch still executes through Forge. Progress
shows completed/remaining effects and Take control stays available. A new action,
required choice, explicit stop or recovery retires the captured consent. Completing
the queue does not pass the rest of the turn, choose targets or pay costs.

Tribute's named draw/counter branches also need structural repetition metadata.
The projection walks every named branch and list with labeled edges, public target
checks and bounded cycle rejection. The rule graph, source incarnation and actor
remain part of equivalence; the card's name never authorizes grouping or answers.
Different creature outcomes are still evaluated separately at resolution.

The real-engine regression casts X=28, pays its actual {28}{G}{G}, independently
grants each of four human seats' priority, and checks 28 separate terminal results
and two counters on each 1/1 token. Pointer checks at 1000x740 and 1540x980 exercise
the counted primary action at 1.3 text scale and complete all 28 scoped passes
from one click. Authored production-window screenshots are separate presentation
evidence, not substitutes for the Forge checks or human UX acceptance.
The follow-up [shared ability traversal proposal](Mana-Table-Architecture.md#proposed-shared-ability-traversal-refactor)
records the refactor boundary exposed by this gap.

The player's follow-up clarified that eliminating per-seat response waits matters
more than reducing clicks. The real native-adapter simulation now uses one finite
client driver and three actual AI drivers with production 2.4-second pacing and
server no-response support. Two local measurements completed 28 triggers in 9.55s
and 10.21s, including initial beats of 2.66s and 2.68s. Each used one client grant,
three bot grants, zero individual priority commands/policy evaluations, and 84
certified automatic bot passes; observation controls still cost 18 requests. There
were no renewed pacing waits. The test retains actual terminal results and request
counts. This is local simulation evidence, not a promise of networked-table timing
or instantaneous resolution; remaining execution/exchange overhead still warrants
profiling.

## Design rules learned from player feedback

The 28 November 2026 Auto pay report supplies a source-selection lesson from an
actual Mana Table game. In the Lathiel deck's turn 24 main phase, the player used
the existing Auto pay control for Loyal Unicorn after Radagast reduced its bill
to `{1}{W}`. The retained public payment history records one Plains and Sol Ring
activated, then `{C}` left floating; other Plains had untapped and Ash Barrens had
just been played. The intended journey is to pay that actual reduced bill with
two safe one-mana sources and keep Sol Ring available. The same Auto pay gesture
still answers the current rules-owned payment; its visible result should reflect
the selected lands tapping and no unnecessary floating remainder.

**Replacement source candidate: human review pending.** The real-engine
`AutoPayExcessManaTest` supplies the reproduction and controls. Review the live
Lathiel payment and ordinary one- and two-mana bills, including a scarce held
color, a damaging land and a consumable source. Source choice should account for
avoidable excess without introducing extra activations, life payment or
consumption. Automated payment assertions establish rules results; they do not
approve the player's source-selection expectations.

The 29 November Sungrass Prairie report adds paid producers to that lesson.
Reproductions found a Forest and two Prairies (or two Signets) could legally fund
`{G}{W}{W}` but Auto pay's preview rejected the chain. Keep the same Auto pay
gesture and its existing source preview; account for activation order and the
specific pool units each filter spends before paying the spell. Test existing
floating seed mana and scarce colored/colorless requirements. A collection of
gross producer outputs is not a payment sequence. Avoiding unnecessary excess
must also preserve the better output when both modes tap the same permanent.

1. **Design the journey before its controls.** Identify the player's intent,
   source, target, gesture and visible result. Moving the same generic Activate
   button from a dialog to a corner or over the artwork does not fix its purpose.
   Every proposal must start with observed game behavior: name the game and
   concrete arrangement, gesture and transition being adapted, with a gameplay
   or developer reference. Use the player's MTGA screenshots as direct evidence.
   Explain where Mana Table differs and where the reference fails at scale.
   General web/UI conventions and calling a widget "game-like" are not evidence.
   Larger states call for considering an expanded play space, physical grouping
   and camera framing before compressing cards into smaller tiles, pages or
   scrolling containers. Visual review must exercise the whole gesture at scale.
2. **Use the right detail for the task.** Battlefield faces prioritize identity,
   art and current characteristics; inspection preserves a recognizable full card
   with complete rules and authoritative live state.
   Keep the battlefield context. Reading is noncommitting; hand play uses the card itself.
   Targeting follows the player's requested two-step gesture: click a visible
   card to read it, then choose Target beside that card. Inspection must preserve
   the required prompt, current legality and any already selected targets.
   Concrete engine actions belong beside their source, with quieter alternatives
   for routine gestures. A live card face can integrate changed characteristics;
   replacing it with a cropped illustration, generic prose panel and rules pages
   loses its identity.
   Every permanent must remain a recognizable card, including mana rocks,
   creatures, enchantments and attached cards. An upright card keeps a
   portrait silhouette and its printing's frame; a wider illustration crop is
   not a substitute for the card. Landscape art boxes can imply tapping even
   before they rotate. Recover illustration context by showing the full face,
   then preserve that same face through a real quarter turn when tapped.
   Apply this grammar across the battlefield rather than making one card type
   an exception. Current P/T, counters and action cues supplement the printed
   face; a repeated name box must not replace or cover its printed identity.
   Card names are identity, not disposable summaries: never replace their endings
   with ellipses or shrink the font to squeeze them in. Reserve room for complete,
   wrapped names. A genuinely compact overview face needs a complete name on
   inspection or a source-attached hover cue; a partial word is not a useful label.
3. **Show state and causality where they happen.** Connect source, pending effect,
   affected objects and settled state. Current stats, counters, resources and
   gained abilities must remain inspectable after an animation, with their sources
   where the engine reports them. Repeated labels and a paragraph of
   changes cannot substitute for that relationship.
   Faster progression must preserve visible action feedback: recognizable card
   movement, source/recipient emphasis and accurate resource/result updates.
   Equivalent batch events share a bounded presentation beat with truthful
   counts, while distinct causes and required choices remain identifiable.
   Reduced motion must explain the same outcome. Review motion at actual game
   speed as well as settled screenshots; fewer waits alone do not establish UX.
   Persistent relationships belong in placement: keep Auras and Equipment
   beneath their host with individually reachable artwork edges.
   Public-zone inspection also needs the relevant casting route, its cost and
   conditions, and reliable recent zone history. A public capability is distinct
   from a current legal action, especially when inspecting an opponent's card.
   Cards granted play access belong beside the hand as recognizable cards, with
   a visible gap and source-zone identity. Keep them present while access lasts;
   change the playable cue when the engine permits starting that route. Reading,
   retained access and committing a current action remain separate gestures and
   states. A card's owner can differ from the player allowed to play it.
   Keep routine hand counts, cleanup limits and land-play totals out of persistent
   footer strips. The actual hand and contextual choices take that space.
4. **Keep asynchronous work from disrupting interaction.** Preload authorized
   likely artwork; prioritize visible and inspected cards. A background observation
   should not flicker, disable or move an unchanged control. Retain local intent
   and revalidate its exact engine permission before commitment.
   Routine passing is a mode, not a repeating announcement. Keep timing controls
   steady through requests and observations; reserve new attention surfaces for
   real responses, required choices and failures.
   Measure elapsed play time through complete turns and action sequences, not
   just command counts or individual RPC latency. Routine turn/phase bookkeeping
   must not restart a reading pause. Keep real responses readable and profile
   host pacing, engine work, transport and native presentation separately.
   A viewpoint change moves across the same table. Keep seating and occurrences
   continuous while a presentation camera pans and zooms; inspecting a player
   must not rebuild the battlefield or reset every card's motion.
   A played card also keeps its physical identity: show the authorized face as
   it leaves its source, then move that card through the stack into its current
   destination. Compact effect panels and closing a reader must not break that
   journey. Ability references do not move their source permanent.
   Shared screen regions need one layout owner: multiplayer chat, recent changes
   and table-state controls reserve separate header slots even when optional
   features appear. Review them together, including enlarged text.
5. **Let the engine describe the game.** Use authoritative current characteristics,
   action handles and decision constraints. A list intended for auto-pass is not
   a complete action catalog. Simplify presentation without inventing availability,
   skipping required choices or hardcoding a mechanic's maximum.
   Track one actual action through choices, costs, the stack and its committed
   result. Its execution identity describes causality; current decision handles
   authorize input. Costs and unrelated effects sharing a network poll must not
   become one invented resolution. Reconnection and lost history establish a
   baseline, with partial action history kept explicit.
   Automated players use this boundary for the whole seat: opening hands,
   sequencing, abilities, costs, combat and required effects. Build and validate
   the decision framework before replacing strategy. A casual Commander policy
   considers the public table and recent pressure; lowest life is not a complete
   model of threat. Keep each seat's knowledge independent. Judge engaging play
   through actual multiplayer sequences, separately from legal completion,
   win rate or an equal distribution of targets. The
   [AI framework and investigation](Mana-Table-AI.md) record this scope and its
   remaining prerequisites.
6. **Treat rejection as design evidence.** Revisit the interaction and information
   hierarchy before polishing its container. Review the actual entry, gesture,
   interruption and result with realistic art and the relevant crowded state.
   Use existing canonical cases and focused checks; record human feedback and its
   scope separately from automated safety results.
7. **Separate seating from attention.** At multiplayer tables, keep controller
   territories and reading direction stable. Turn ownership, priority and required
   decisions are different facts. Direct attention to the relevant source,
   recipients and responder without rearranging everyone's battlefield.
   Cards face their seat in the shared multiplayer space; viewer-upright art
   everywhere erases a useful ownership cue. Keep current stats and full readers
   upright. Seat facing and a card's tapped state are separate facts.
   Keep command, library, graveyard and exile cards and their labels off the
   battlefield cloth for every seat. They belong together on the surrounding
   wood, beside their owner's mat; the local seat must not be the sole exception.
   A tapped resource must change its visible silhouette. Do not exchange its
   width and height while rotating it: that cancels the physical turn. Reserve
   the turning footprint, and give compact state cues space before names.
   Reserve room for portrait resources before packing cards. Mana quantities
   must remain separate from both card faces and the life total.
   A considered public gesture and a staged engine assignment are different
   facts. Show the former at its current physical source and target with a
   tentative line treatment; keep the latter in the engine's existing combat
   projection. Sharing attention must not reveal a secret decision merely because
   one candidate is a public card. The [public-play journey](#seeing-a-player-consider-a-public-play-source-candidate)
   records the game precedents and current source-only scope.
8. **Reduce repeated interaction through explicit, bounded intent.** A burst of
   equivalent choices should support assigning them together, followed by an
   interruptible continuation. Keep every underlying trigger, target restriction,
   response window and effect in the engine. Grouping presentation does not make
   separate effects simultaneous or authorize choosing for another player.
   Reducing repeated clicks is separate from speeding presentation. A cast,
   activation or trigger needs a readable announcement and a connection to its
   real result, even when no human response is available. Do not let the AI host
   outrun a pause that only governs the local client's Auto mode.
   Large quantities also need direct entry at the quantity itself. The supplied
   Lathiel scene required assigning 379 counters; an amount edit must retain all
   recipients and the running total. Typing a field stages a local amount;
   confirming the complete legal distribution remains a separate gesture.
9. **Finish the everyday lifecycle.** Deck management includes creating, naming,
   editing, saving, importing, duplicating, exporting, deleting and recovering a
   deck. Review these ordinary journeys before describing the experience as complete.
10. **Make game intent the navigation.** Home and pregame are one place to choose
    a deck and play. A local prepared/confirmed flag is an implementation detail,
    not another role the player must complete in a form. Joining a table,
    selecting a list, becoming Ready and starting a game are distinct actions;
    keep real multiplayer consent explicit while removing redundant review gates.
    Build, tune and test the same deck in context. Do not make a player translate
    between administrative dashboards or find a role menu before taking the next
    natural action.
11. **Keep timing intent attached to the player's seat.** Show the current phase
    separately from a planned stop, and state whose turn that stop applies to.
    Stable local controls should remain beside the local portrait while another
    player's actual phase directs attention to their seat. Auto, Hold, a bounded
    yield and a required decision have different authority and lifetimes; visual
    consolidation must preserve those distinctions.
    Routine Auto should not demand a click merely because an instant is held.
    A new action must preserve an available response, and Take control must stop
    every continuation path. Never hide a turn-long engine yield behind an
    ordinary pass control that the client cannot revoke.

12. **Keep deck identity and persistence visible through editing.** Both chosen
    commanders belong beside the deck, including while browsing library cards.
    Pairing guidance comes from the engine. Saving, saved, failed persistence
    and deck legality are separate facts; returning to Play must not require a
    second confirmation of edits already acknowledged by storage.
    The local lobby portrait and deck name must preview that same acknowledged
    selection after switching or renaming a deck. The reported 27 October
    screenshot showed a new portrait with the previous submitted deck name.
    Acknowledged saved changes publish the new selection while keeping the player
    unready. Every seat renders its name and commander artwork from the same
    shared public preview; the local renderer cannot substitute a different deck.
    Ready remains separate consent to begin with the shared selection.
    Keep the supplied Arena examples' seat-centered circular portraits. Splitting
    that existing portrait between two Commander partners is our adaptation;
    the references do not establish Arena support for partner commanders.

13. **Present alternatives as game choices.** Declining an optional effect and
    taking a mulligan are meaningful alternatives, not tiny cancellation chrome.
    Keep both gestures readable in the relevant source or hand context. Distinguish
    a real player target from a forced effect recipient: the former stays explicit
    even with one legal candidate. Library actions belong at the library and name
    its owner. An optional search must not become an automatic decline because
    the client thinks the wanted card is elsewhere; searching and shuffling are
    still engine actions. Reading a card never chooses one of these alternatives.

14. **Model the action's execution before presenting it.** Preparation, costs,
    choices, triggers, response windows, resolution and resulting changes belong
    to one engine-reported causal model. The stack is part of it; actions that
    bypass the stack still have a lifecycle. Derive spatial feedback and current
    gestures from that model instead of inferring the journey from prose or
    publishing unrelated snapshots with extra explanatory labels. Keep answer
    capabilities, historical facts and local animation state distinct. The
    [architecture migration](Mana-Table-Architecture.md#action-execution-the-next-boundary-migration)
    records the current gaps and the first real-engine journey to migrate.

## Safe automatic priority: 27 October 2026

**Status: source candidate; human gameplay review pending.** Players described
repeated empty priority with an instant as frustrating, then chose Pass turn and
could not intervene when another player acted. The audit found two owners:
ordinary native continuation and Forge's engine-side end-turn yield. The latter
suppressed future native prompts and had no native cancellation/status contract.
Forge's desktop spell/attack interruption hooks live in its GUI event handler,
which the headless adapter does not install. A new label alone cannot fix that.

The observed reference is [MTGO's gameplay guide](https://www.mtgo.com/getting-started/getting-started-tips-tricks):
its key 2 continues until a response or combat choice, while key 6 yields through
the turn and prevents ordinary reactions. Its ability-specific yields are a
separate stack gesture. [Arena's Smart Priority guide](https://magic.wizards.com/en/news/mtg-arena/announcements-october-27-2025#a-quick-guide-to-smart-priority-for-powered-cube)
acknowledges confusing skips and documents card exceptions and full control.
Our adaptation uses explicit engine permissions rather than new card exceptions.

The source journey is now:

- Auto waits through unchanged empty opponent windows, even with an instant.
  A new cast, activation, trigger, public action or combat declaration preserves
  an available response and blocks silent quiet rearming. Explicitly passing or
  acting acknowledges only that displayed opportunity. No-response windows may
  still use normal engine-authorized Auto after their readable presentation beat.
- Your own playable main phase and required choices stay explicit. Pass once
  answers one window; own-turn phase buttons keep their concrete destinations.
  Wait for action deliberately continues empty windows on either player's
  current turn, stopping for new work, attacker/blocker selection or a turn change.
  The first-land warning still protects an own-turn wait before the first land.
- After the player clicks Pass once for an actual top stack item, ordinary
  resolution of that same execution resumes empty opponent-window waiting when
  the engine offers fresh permission. It does not request a second acknowledgment
  merely because the accepted effect resolved. The source is that exact pending
  item, the gesture answers its current priority decision, and the visible result
  is the existing Auto waiting state after its readable resolution beat. This
  adapts MTGO's stop-at-a-response continuation above; relating the accepted
  response to its ordinary completion is our inference, not a claim that MTGO
  publishes our execution model. A newer spell, child trigger or required choice
  returns control; an older item still on the stack has its own response.
- Take control remains at the same portrait position and holds Auto this turn,
  even during an in-flight pass. Deliberate waiting, releasing Hold or enabling
  Auto can resume it. Reading pauses without committing; replacement prompts
  and tokens do not silently acknowledge new events.
- Normal controls never enable Forge's end-turn latch. Resolve these retains
  separate consent for the already captured stack and stops when new work arrives.

The quiet token remains provider-owned, checked at acceptance and execution.
The local attention owner retains public interruption/version facts and a bounded
receipt for an accepted top-stack response. Historical execution/occurrence IDs
do not grant action authority or become another submitted-prompt cache. Missing
causal metadata, lost history or an unattributed change keeps attention stopped.
Local Auto/Hold changes cannot fabricate the submitted response. A new opponent turn starts a new quiet
opportunity; its routine history marker must not hide a cast in the same poll.
Older providers without a quiet token retain ordinary scoped passes.

Production pointer checks cover 1000x740 and 1540x980 at 130% text, including
an available instant, explicit own/opponent waiting, default Auto, new casts and
triggers, delayed completion, Take control and first-land confirmation. Java
regressions cover actual own main phases, new opponent spells, combat and required
choices with the same authority rechecks. These are correctness checks; actual
motion, control discoverability and human gameplay acceptance remain pending.
The added single-response checks exercise the physical nonempty-stack Pass once,
its correlated completion, delayed return of the local priority offer, fresh
quiet permission and a subsequent child trigger. The existing packaged-engine
Loch Mare journey independently supplies actual adapter observations through a
successfully submitted stack response, draw and terminal execution. Authored
attention/input fixtures establish their own control and causal boundaries;
neither they nor that provider journey establish enjoyable pacing. The separate
Resolve these batch's final handoff is unchanged and can still leave an
additional attention stop when an instant remains available. Human review of
this source candidate remains pending.

The player also reported Undo untapping an artifact while retaining its effect.
In-game action Undo is removed from the source candidate. The adapter rejects
both its named command and the generic priority Cancel alias before rules work
is queued. Legacy projected Undo offers produce no native rollback control or
command. The regression checks retain the actual Sol Ring tap and produced mana
across rejected requests. Deck editing/deletion recovery remains its own lifecycle.
## Proposed one-step Undo: 29 October 2026

**Implementation candidate; human review pending.** The player now requests
one immediate correction while nothing else has triggered. This supersedes
their earlier request to remove Undo; the partial artifact inverse above remains
a regression to prevent. [Magic Online's documented Ctrl+Z gesture](https://www.mtgo.com/getting-started/getting-started-tips-tricks)
reverses a mana activation, with explicit stack/hidden-zone limits. Our proposed
adaptation is one contextual `Undo tap <full source name>` beside the current
priority/payment interaction, plus Ctrl+Z, while the rules provider retains
the exact offer. Restore the entire activation, including produced mana and
costs; expire on downstream rules work or new information. No modal or peer
confirmation, and no extra timed wait imposed on every play. The current
voluntary manual correction keeps Auto from immediately consuming its priority;
an explicit pass or next action closes the offer. Reading stays separate.

The [architecture proposal](Mana-Table-Architecture.md#proposed-one-step-gameplay-undo)
records the bounded engine-owned footprint, remaining coverage limits and atomic
restoration boundary. Game precedent informs the gesture; it does not certify
Forge's legacy partial inverse or establish human approval of this journey.

## Master volume and mixer boundary: 27 October 2026

**Source candidate; human review pending.** The player wants to turn down game
audio now and eventually mix different types of sound independently. Arena puts
its in-game volume controls in Settings, as documented by
[Wizards' sound support](https://mtgarena-support.wizards.com/hc/en-us/articles/360059670812-Sound-issues-on-mobile).
That source establishes the location, not Arena's precise channel arrangement or
slider behavior. Our adaptation keeps volume in the existing in-match drawer,
with a horizontal master track and a retained percentage. It does not introduce
a scrollable settings page or claim Arena proves the correct scale for this app.

Journey: open Settings from the table, press or drag the master track, hear
currently playing and subsequent sounds at the new level, then release to save.
Minus/plus and focused arrow keys change it by five percentage points; Home/End
set 0%/100%. Mute silences sound while preserving the selected volume. Adjusting
the track while muted changes that retained level without unmuting. A new game
decision does not steal a drag; closing or losing foreground ownership ends it
at the last preview. These are local audio changes with no engine transition,
target selection or priority reply. Master, effects, notifications and music
have separate levels in the framework, with only master exposed today.

Review default, adjusted and muted states at 1000×740 and 1540×980, including 130%
text. Check pointer travel, keyboard access, foreground loss and a live sound
changing volume without restarting. Headless fake-device checks verify gain,
persistence and input safety; CI window captures verify composition. Neither
establishes actual loudness, sound quality or human acceptance. Human review of
this candidate remains pending; the prior priority cue review is separate.

## Quiet priority notification: 27 October 2026

**Source candidate; human review pending.** The player can miss a priority
handoff and asked for a quiet sound with an easy temporary mute. The concrete
game reference is [Magic Online's priority prompt highlight](https://www.mtgo.com/news/mtgo-blog-11142023):
its team observed players missing their opportunity to act and added attention
at the priority prompt. Our adaptation adds the requested audio to the existing
portrait priority cue; that reference does not prescribe our sound or timing.

After two seconds of actionable human-held local priority, play one quiet,
original two-note cue. The existing turn-change sound hook is replaced because
turn ownership and priority are different. Automatic passing, payment/choice
steps, recovery, eliminated seats and nonlocal decisions do not qualify. Revision
changes and new answer handles do not rearm it. A bounded game/viewer/turn/phase/
stack-interruption cohort suppresses repeated reminders while an existing stack
drains; legacy states without that version conservatively share the phase.
There are at least ten seconds between cues. Suppressed reminders are consumed,
so expiry or preference changes cannot produce a delayed notification burst.

A small bell on the portrait's upper right sits beside the existing turn controls
and outside their individual hit regions. Click it to mute only priority alerts
for five minutes; the crossed bell and hover countdown show that temporary state.
Click again to unmute sooner. Match/viewer changes clear this local mute; it is
not a saved sound preference or an engine command. The global Sounds preference
still silences it. Alerts can sound while inactive, while physical mute gestures
continue to require foreground ownership. The cue ships as PCM WAV with its
original deterministic synthesizer source. Review actual loudness/comfort and
bell discoverability at both window sizes separately from timing/callback checks.

## Background input isolation: 27 October 2026

**Source candidate; human review pending.** The player reported clicks acting on
Mana Table while it was minimized or underneath another application. The pinned
[MonoGame DesktopGL mouse implementation](https://github.com/MonoGame/MonoGame/blob/5e9fe9b100ffa67026dff97cc8adffae1414534e/MonoGame.Framework/Platform/Input/Mouse.SDL.cs#L21)
polls global mouse buttons and translates desktop coordinates into the game
window; it does not filter the sample by foreground ownership. The earlier
camera-only focus guard left ordinary card/button clicks, shortcuts and scrolling
active. This is an input-admission defect, not a new game gesture.

The window's deactivation event now cancels unfinished pointer/camera captures
and unsent released-card intents immediately. All physical input passes through
one foreground gate. Inactive samples rebase keys, mouse buttons and wheel
without dispatch. Returning consumes a neutral release sample, so clicking to
activate the window or retaining a key from another app cannot become a stale
card play, target selection, shortcut or zoom. Text and cursor/fullscreen changes
obey the same ownership. Chat/choice drafts and already-submitted commands remain
intact; authoritative state observation and the player's existing Auto mode keep
their separate behavior. Review actual Alt-Tab, minimize/restore, overlap and
held-button return journeys on Windows; synthetic input checks do not substitute
for that operating-system interaction.

## Keyboard camera navigation: 27 October 2026

**Source candidate; human review pending.** The player found middle-mouse dragging
rough and asked for WASD camera controls. The intent is to move through the same
battlefield or unfolded collection without manipulating cards or answering a
choice. Hold WASD or arrows to move the viewpoint in screen directions, hold
Shift for double speed, use the existing wheel zoom, and press Home to return.
The hand, portraits and decision controls stay anchored; no rules transition or
persisted camera setting is introduced.

The concrete reference is
[Tabletop Simulator's movement controls](https://kb.tabletopsimulator.com/player-guides/basic-controls/):
WASD pans, middle-drag pans, the wheel zooms, and Z focuses an object. Our adaptation
uses screen directions over the existing two-dimensional camera, not TTS's full
three-dimensional rotation. Home remains our reset key because Space already
confirms a current decision. The reference does not establish that our crowded
four-player table is readable.

Keyboard movement uses elapsed time, equal diagonal speed and a bounded step
after a stalled frame. Direct keyboard and middle-drag movement synchronize the
displayed camera with input; they do not restart the focus animation every frame
or coast after release. Discrete focus and return journeys retain their existing
transitions. Typing, an inactive window, inspection, dialogs and captured card
gestures block keyboard pan. Held movement pauses automatic passing and sends no
game command. The existing F1 guide includes the camera scheme.

Review the full held/released gesture at ordinary and enlarged scales in
`four-player-table.v1`, `crowded-counters.v1`, a large unfolded hand and a public
zone. Automated input/geometry checks are separate from human comfort and clarity.

## No density rendering mode: 26 October 2026

**Source candidate; human review pending.** The player rejected the crowded-field
test window: tiny text tiles, truncated names and count-triggered presentation
made the table impossible to understand. Its pixel-exposure assertions measured
clickability, not comprehension. Remove that renderer and those assertions.
Cards keep their ordinary battlefield face, seat orientation, grouping and live
characteristics as the field grows. The tester now uses the production renderer.
Routine arrivals keep their motion and card-frame cue; the repeated ENTERED
text tags are removed so a mass arrival cannot cover its cards with labels.
The player's supplied Arena examples establish card identity and stable table
placement; paper-game references below establish separate player spaces. Our
camera adaptation adds wheel zoom and middle-drag through that same space, with
Home returning to the overview. Camera movement never answers a rules prompt or
rearranges the canonical battlefield. A focused card still opens its full reader.
The four-player/480-permanent captures need human review; retained occurrences
and working hit tests cannot declare that view understandable. The larger
player-local placement migration remains separate work.

The player also requires land totals and tap states to be readable without
opening cards. Their supplied Arena mana screenshots show counted matching
land piles and physically turned tapped lands. Adapt that arrangement with
separate current-state piles, a count attached to each repeated land pile,
and persistent total/untapped/tapped land counts beside each seat's resources.
Count current public land types, including animated lands in the creature row;
exclude rocks and concealed identities. Untapped is a physical state, not an
estimate of payable mana. A second tap-state cohort no longer halves the
individual land face. The canonical review includes nine mixed lands and three
fully tapped lands at every seat, with real art at both supported review sizes.
Their screenshots, alongside the 480-permanent field, still require human review.

## Choice eligibility defaults: 26 October 2026

**Source candidate; human review pending.** The player requested that searches
and selections start with their condition applied. Arena's documented
[Learn choice](https://magic.wizards.com/en/news/mtg-arena/strixhaven-mtg-arena-digital-release-notes-2021-04-07)
presents the relevant Lesson/discard candidates; our adaptation focuses the
existing card-choice surface on the engine's offered indices. A basic-land
search therefore starts with its eligible cards, including Wastes, without
parsing names, rules prose or card types in the client. Show all cards retains
access to other already disclosed faces without granting selection handles.
Original reader slots, option indices and staged choices survive the view change.
New prompts restore the default; an empty match remains empty and keeps explicit
Choose none when permitted. Read-only reveals retain every face. Actual cards on
the battlefield and in hand stay in place; their authoritative target cues remain.

## First-land turn confirmation: 26 October 2026

**Source candidate; human review pending.** Players reported accidentally ending
their turn before playing a land. The supplied Arena screenshots put progression
beside the player's hand/portrait. Arena also documents
[confirming a consequential ward target](https://magic.wizards.com/en/news/mtg-arena/strixhaven-mtg-arena-digital-release-notes-2021-04-07).
That is an analogous safeguard, not evidence of Arena's exact land-warning UI.
Our adaptation replaces the existing portrait actions only after a manual
Pass turn, or leaving second main with an empty stack, when the engine reports
zero land plays this turn. Keep playing/Escape sends nothing; Pass anyway submits
the captured command. Space cannot accept the warning, Auto waits, and host time
continues. This does not inspect card names or infer that a land is playable.
Unknown land-play counts, ordinary stack responses, going to combat and Undo
retain their behavior. A changed prompt, game, viewer, turn, phase, active player
or first land play retires the confirmation. No rules or wire change is needed.

## Stack announcements and manual mana: 26 October 2026

**Source candidate; human review pending.** The player requested emphasis when
spells/abilities reach the stack, comparable to announcing a play at a paper
table, plus hover reading under the table's timer. The supplied Arena references
show source artwork and the particular ability being chosen/read. Our adaptation
uses the existing pending-effect position: briefly announce the engine-reported
action kind/controller and emphasize its real source. Hover the effect itself
to read its chosen spell/ability in an illustrated card face, including readable
spell text for full-art printings; source/target references
retain their full-card readers. This creates no extra confirmation or rules
command. Initial observations do not replay an announcement, repeated polls do
not renew it, and a batch of triggers shares one emphasis interval. Host time
continues during reading. This is a visual iteration on the current stack
surface, not completion of the larger causal execution or table-placement work.

The mana reproduction used Blasting Station with Sol Ring and Victory Chimes.
The AI payment planner omits the choose-player chain; the human can activate it,
choose their own recipient and pay. A failed automatic plan now preserves
relevant manual routes as uncertain rather than proving unavailability. Actual
payment still uses the engine; this does not make Auto handle every possible
mana-production chain. Plain floating colorless mana, generic costs, Ultima's
mixed cost and an explicit colorless requirement are separate real-engine cases.

## Mana · the card, its sources and the unpaid bill: 26 October 2026

**Source candidate; human review pending.** The player could not tell how much
they could pay. Floating mana, untapped source cards and a particular cost are
different facts. The supplied Arena images keep floating pips beside the avatar
and recognizable, counted land piles on the table. Wizards explicitly documents
[hovering a spell or ability to preview its mana sources](https://mtgarena-support.wizards.com/hc/en-us/articles/43247211334292-Patch-Notes-2025-53-0).
It also documents [pausing for meaningful mana-color choices](https://magic.wizards.com/en/news/mtg-arena/mtg-arena-state-game-the-brothers-war#auto-tap-flexibility).
These are concrete interaction references; Arena's two-player space and its
auto-tap coverage do not establish our four-seat layout or planner completeness.

The journey begins with the actual hand card. Hover reads its cost and a bounded
nominal source suggestion; clicking retains the full original card and its rules.
Contribution pips illuminate the actual source cards or counted piles. One dual
land remains one resource with alternatives. A rock producing two can show two;
that output does not appear in the portrait's actual pool until the rules say so.
Dragging or the current source action still commits the cast. During payment,
the same source carries the exact unpaid symbols and its nearby Auto pay/Cancel
controls. Manual source choices stay on their own cards. As accepted snapshots
arrive, sources turn, real floating pips change and unpaid symbols disappear;
the paid card then continues through the stack. A currently usable floating pip
can pay its one exact color. Other pips retain read-only inspection.

A mana ability which asks for a color keeps that same pending card and exact
bill visible. Its currently offered colored orbs sit beside the actual producer,
linked to that land or rock. Hover reads a symbol; clicking submits its current
offered index. The child choice has no parent Auto pay or Cancel controls. Once
accepted, the orbs retire and the same card shows the new remaining bill. The
authored Temple of Epiphany/Balmor continuation exercises a single flexible
ability, red payment and the remaining blue. Ordinary color choices without an
owned payment context retain their existing choice surface; no relationship is
inferred from prompt wording.

Convoke and improvise keep the same pending source and the engine's exact
remaining bill while the player selects contributors on the table. Existing
eligible-card and selected-card cues identify those actual objects. A present
empty bill reads **Cost covered**; the current enabled Done action remains a
clear final gesture. The selected contributors turn only when that continuation
commits. This adapts the retained source/cost relationship above to a selection
step, without inventing payment authority: a positive bill can still expose Done
when the engine enables it, and zero never enables a disabled action. The authored
Sprout Swarm checkpoints preserve optional Done before the full cost is covered,
either contributor first, and undo. Finishing early retains an explicit exact
payment checkpoint; current creature mana actions pay the remainder before the
spell reaches the stack. A separate negative fixture checks disabled completion. Its mono-color
contributors choose their color automatically, as the engine does. Actual nested
multicolor contribution choices are covered by the Kasla/Lightning Angel engine
journey and the shared source-attached color workspace. These are presentation
fixtures, not calculations of convoke legality or efficiency.

The neutral `Mana.Planning` core consumes scoped read-only funding facts, without
policy history, action handles or automatic replies. Unknown restrictions,
dependencies and effective costs remain uncertain; a legal manual offer stays
reachable. A nominal preview is not a payable-mana total or casting certificate.
Current payment is stronger: its bill, actual payer and usable pool colors come
from the owned engine input. Counted requirements stay exact without drawing one
object per mana unit. Bills exceeding four readable rows keep the engine's full
instruction and established manual controls. Old providers retain that fallback.
Support cards use a portrait face inside their reserved footprint; tapping turns
that same face rather than swapping dimensions and hiding the silhouette change.
The authored `mana-payment.v1` journey covers a dual source, Sol Ring, W/U/G/C,
generic versus colorless, a shrinking bill, a leftover floating pip and a genuine
owned mana-color child choice. Review
the whole pointer sequence with actual art at 1000×740 and a larger window;
automatic geometry/input checks do not approve its clarity.

## Paper table placement study: 25 October 2026

The player's cropped left-side battlefield could not communicate which seat
controlled its cards. The code investigation found separate coordinates for
role lanes (`SharedTableStudy`), portrait/command/piles (`SeatGeometry`) and
camera eligibility (`BoardView`, currently battlefield only). Merely rotating
faces does not join those disconnected groups into a player's physical space.

Primary reference: Tolarian Community College's
[Shuffle Up & Play 94](https://www.youtube.com/watch?v=qZZgj9je0BA), sampled from
its actual gameplay storyboard sheets around 9, 24 and 40 minutes. These were
sampled stills, not a review of the entire moving sequence. The tan/red playmat
views show resources near the player's hands, permanents ahead, deck/piles on a
flank, cards facing the controller, and physical mat edges separating adjacent
players. Resource groups can overlap by state while retaining their location on
that mat. The red-mat late-game view retains that front/back relationship as the
number of cards grows. Further inspected primary stills in
[Shuffle Up & Play 26 at 15:40](https://www.youtube.com/watch?v=WWUUN4Xxvm4&t=940s)
and [45:10](https://www.youtube.com/watch?v=WWUUN4Xxvm4&t=2710s) show distinct red
and teal mats facing their sitters, with lands nearer the player and permanents
forward. A [player's three-seat Commander photograph](https://virtualwolf.org/media/posts/2458)
shows bare wood between mats and a side player's mat and cards rotated together.
These observed spatial arrangements supply the ownership cues being adapted.

The broader layout direction is one player-local play area whose transform places
its battlefield rows, resources and public piles together. The controller owns
placement; printed ownership remains a separate rules fact. A view change should
frame that same space rather than repack its cards or leave its piles behind.
Hand interaction and current-decision controls can remain in screen space.

**Released 0.2.308; human review has issues.** The first cloth implementation
wrapped the pre-existing card lanes. Its local mat was 939 by 179 design units,
the top mat 608 by 228, and the side mats 320 by 473. The player's new screenshot
and feedback reject that variation. Equal area alone would leave the different
proportions; the material needs one physical width and depth before placement.

**Uniform-mat source candidate, 31 October 2026; human review pending.**
The candidate uses one 512-by-288 owner-local mat and card-row template, placed
with quarter turns and translation for each seat. Actual two-player games keep
the same material dimensions; their card art retains its established upright
reading direction. Empty fields and different permanent counts do not change
those dimensions. Ultra PRO's [official Mana 7 Plains playmat](https://ultrapro.com/products/mana-7-plains-standard-gaming-playmat-for-magic-the-gathering)
measures approximately 24 by 13.5 inches, supplying the 16:9 default being
adapted. That manufactured size is a reference for a consistent default, not a
claim that every human's playmat has identical dimensions.

Quiet cloth, backing, shallow shadows, stitched hems, bare-table gaps and
seat-facing woven crests retain the physical separation above. Material,
card rows and personal readout space share the same player-local frame rather
than being resized independently to fill old screen regions. Opponents'
public counters, land counts and combat status travel with their material, so
inspecting another seat does not leave those labels over that player's cards.
Their interaction regions and recorded text follow the same view and clip.
If a measured readout would overlap registered fixed physical HUD geometry, its complete
group and input regions are omitted together. Public state remains available
through existing inspection. Command cards, public piles, portraits, unspent
mana and the local resource HUD remain anchored. Moving those zones with a
complete player-local space remains a separate layout change. Fixed local
priority controls consume prepared seat geometry beside the mat; the command
rail clears the neighbouring player's material.

The player intent is to identify who controls a battlefield, then inspect that
player's cards. Existing player focus, pan, zoom and Home navigate the same
mat/card arrangement; mats add no gesture or engine transition. This adapts
[Tabletop Simulator's table and camera controls](https://kb.tabletopsimulator.com/player-guides/basic-controls/),
while engine authority and visibility remain unchanged. A foreign-controlled
attachment rests with its host but keeps its actual controller and current
individual permissions. Crests and edges supplement restrained colour;
transient turn/priority cues remain separate from this persistent seating cue.

The player's supplied Arena references place a temporary stack or effect
announcement above the persistent battlefield. This is the adaptation for
pending attention: inspect or announce an effect without stretching the mats
to preserve the old paragraph-sized empty centre. Current legal source/target
gestures must remain reachable while that attention is present. Arena's
two-player composition does not itself establish a safe four-player placement;
the actual multiplayer scene, camera and current targets need their own checks.
Temporary attention therefore protects the current required source/recipients
before unrelated background material when no completely clear placement fits.
Readers and action footers share that prepared placement instead of taking
independent guesses about the space left between mats.

The source candidate uses one family-block packing path across study roles and
player counts, trying alternate cohort shapes before shrinking. It retains
shrinking in dense fields. Source mana choices retain their producer's column
when the complete measured title and orbs fit, while stack travel no longer
pushes its own pending destination away. These corrections preserve existing
font sizes, padding and interaction checks; they do not establish readability.
Agent inspection of the larger mixed-combat capture also found the
existing fixed combat summary crossing the right pile rail; that separate HUD
layout remains unresolved. Mat geometry and automated occurrence checks do not
establish that a large board is readable. Small/large window captures and the three-player
reduced-motion camera journey are review inputs; mechanical checks and agent
inspection do not supply human acceptance. Broadcast
cuts, inserted card closeups and separate player cameras are presentation edits;
they do not establish a continuous physical table or validate our four-seat
camera. A small still also cannot establish tapping/dragging gestures or readable
presentation at the extreme 480-permanent case.

Focusing a seat keeps its complete mat clear of the local portrait, phase
controls, counter space and mana, so an exposed attached card remains reachable.
This adjusts camera framing while preserving the same cards, material and
current decision; it does not create another battlefield layout.
Hover reading keeps the complete printed portrait, fitted proportionally around
the current source, targets, counter recipient and response. A held preview
retains its reading region while the camera moves when a readable portrait
still fits there. Measured effect text keeps its full layout. This placement is
a Mana Table adaptation of the supplied Arena full-card hover references, not
evidence that Arena establishes a four-player arrangement.

### Five- and six-seat extension: 1 November 2026

**Source candidate; human review pending.** The larger encounter table retains
the preceding paper-study observations: controller-facing cards, resources near
their sitter, and piles sharing the same mat. It reuses those recorded gameplay
samples; this change does not claim a new review of a complete six-player video.
Ultra PRO's [24-by-13.5-inch mat](https://ultrapro.com/products/mana-7-plains-standard-gaming-playmat-for-magic-the-gathering)
continues to support the fixed 512-by-288 physical template.

The adaptation puts up to three places along each long edge of a larger
rectangular table. Five players use two far places; six use three. This is our
extension of the recorded physical arrangement, not a six-player Arena layout.
All registered seats remain represented after elimination. Every personal pile
stays on its own mat at these sizes; the smaller table's local zone apron would
otherwise cross the new near-left neighbor. The local life portrait and hand
retain their central screen position. Actual viewer identity determines what is
local; a public observer does not acquire a private hand by occupying a camera
anchor.

The player reads each sitter's full name, land total and tap breakdown, then
clicks that sitter's header to frame the same physical cards and piles. WASD,
drag-panning, zoom and Home move or return the camera without issuing rules
commands. Home framing depends on the configured furniture, never permanent
counts, active turns or elimination. Existing two-, three- and four-seat
placements retain their previous transforms and identity camera.
Cooperative headers add measured ALLY or OPPONENT wording from the actual
viewer/team relationship. Physical sides and cloth colors never determine that
role. Self and unknown relationships add no label; ordinary free-for-all
headers remain unchanged.

This follows the continuity lesson in [Arena's Battles design account](https://magic.wizards.com/en/news/mtg-arena/we-put-battles-on-mtg-arena-what-was-that-like):
the team rejected shifting a permanent's location during combat and changed
surrounding space to accommodate the new objects. That article describes a duel,
not six human players. Our all-seat overview necessarily shows smaller faces;
individual focus and original-card reading remain essential. Geometry checks
at 1000-by-740 and 1540-by-980 establish reachability, not comfortable reading or
approval of a crowded six-player encounter. Exact-candidate human review of
normal and crowded play, tapping, attachment reading and camera transitions
remains pending.

## Rules faces and the counter-lab entry: 25 October 2026

**Source candidate; human review pending.** The player rejected the tiny
three-backs/caret control and reported that neither Loch Mare copy was usable
at the lab's opening checkpoint. The opening priority snapshot retained source
context, and the renderer mistook that reference for another stack card. An
empty stack now stays empty; a battlefield cost source also stays at its actual
location. Center-click checks cover the real permanent, followed by its exact
offered activation, mana payment and explicit counter-type debit. The earlier
successful pixel-search test did not explain the player's failed gesture.
Replaying the old preview also found an open/close trap: both copies toggle one
reader, so clicking the other closes it and removes an ability row drawn
elsewhere on the table. The revised ability row follows the source's current
counter state in the same side column. The lab records press/release coordinates,
reached control and source-action status in its isolated profile's
`input-trace.jsonl` for further diagnosis. The player's opening journey still
needs human replay of this candidate.

The player's Arena screenshots show a recognizable full card with live P/T and
counter/ability explanations beside it. Their later full-art feedback shows the
limit of relying on that printed face for readable rules. Our adaptation is a
read-only Rules/Artwork turn attached beneath the enlarged occurrence (R also
turns it). It is distinct from Magic's transform/face-down actions and from
choosing an ability. The current engine text is laid out at a fixed reading
font, expanding the reader when needed; counters and authoritative stats stay
live. Closing, changing occurrence or losing disclosure retires that local
reading state. Reduced motion switches faces directly.

For collections, [Arena's hand postures and near-hand cards](https://magic.wizards.com/en/news/mtg-arena/mtg-arena-state-game-january-2021-01-21)
provide the source-object arrangement being adapted. Middle-clicking an actual
hand/access card opens its spread. H and the access-zone caption provide
alternatives. Persistent hand-count and land-play footer strips are removed,
including the old hand-count click target. The separate tiny fan drawing is
removed. The access layout reserves its caption before placing priority
controls, so the new cue cannot occupy the cards' faces. Arena's smaller hand
examples do not validate our hundreds-card camera journey; that remains a
separate human review.

## Optional decisions and library targets: 25 October 2026

**Source candidate; human review pending.** The reported Partner-with interaction
made a player target look like an unexplained portrait click, then hid No in a
small secondary control. Keep/Mulligan shared that generic confirmation layout.
The revised journey uses the engine's decision task and optional-search context:
source → eligible library owner → that player's Search/Don't search choice →
authorized library contents or a return to the game. Real targets remain explicit.
The search may still shuffle when no matching card is found. Neither library
availability nor the desired answer is inferred from Commander zones.

Search target gestures use the actual eligible players' libraries; the optional
offer retains its source and presents two peer actions. Opening-hand choices
stay beside the hand, with free/paid redraw consequences supplied by the active
engine policy. Inspecting a hand card remains separate from Keep or Mulligan.
Other confirmations use the same alternatives without acquiring search rules.

The `optional-decisions.v1` canonical case includes several legal player targets,
one legal target, the search offer with a public command-zone partner, a search
decided by another seat, free/paid mulligans and an ordinary confirmation. These
are authored presentation observations, not a rules simulator. Actual Partner
tests cover legal targets, opponent ownership, hidden information, refusal,
searching without a matching card and shuffle behavior. Pointer checks cover
current scopes and noncommitting inspection. Neither automated checks nor agent
captures establish human acceptance.

Agent review used the actual renderer at 1000×740 with 130% text/reduced motion
and 1540×980 with normal motion. It caught an unreachable target surface,
outdated source-copy reservations, narrow context, crossing connectors and a
turn banner competing with the required choice; these were corrected before
the captured candidate. The 480-permanent observation can be loaded directly
with `--experience-lab optional-decisions.v1 --stage 7`. The source context and
owner gestures remain readable there; this does not approve the overall crowded
battlefield. One authored Cat Beast token has an artwork fallback. Real search
and private contents still require the actual engine.

![Choose a legal library directly](images/native-library-targets-2026-10-25.png)
![Search or decline beside the source](images/native-optional-search-2026-10-25.png)
![Keep and Mulligan beside the hand](images/native-opening-hand-2026-10-25.png)

[View the authored crowded library choice](images/native-optional-crowded-2026-10-25.png).

## Lobby decision tempo: 24 October 2026

**Source candidate; human review pending.** Intent: keep a friends' table moving
without making rules choices for somebody. The host chooses a budget and expiry
policy in the lobby itself; every player sees it before Ready. The engine
retains that policy for the match. Changing it withdraws human Ready consent.

The visual source is the deciding player's portrait, including responses during
another player's turn. A quiet draining ring becomes a red countdown near
expiry; required-choice grace remains visibly urgent. Hover gives timing context
without opening a modal. No repeated text feed or automatic viewport jump is
added. Preparing/automatically passed windows do not flash a clock. A confirmed
timeout replaces the eliminated portrait's life value with Timed out and remains
explicit in result rows. This keeps the settled cause off nearby cards. Clock reads
do not repaint the board as a new game state. Reduced motion
retains the same clock state and countdown without a pulse or flash.

Off is the compatible default. Enabled presets use 120/60/30 seconds. Pass +
grace sends an actual priority pass, gives required choices 60 seconds extra,
then loses the seat; three consecutive unattended priority expiries also lose
the seat. The other policies lose at the base deadline or warn only. The host
allows up to 30 seconds for initial decision presentation before starting time,
pauses during accepted-action processing, and cannot be reset by reconnecting,
reading, selection updates or cancelling a nested ability menu. The original
engine input root owns the budget; the current input still determines whether
a pass is legal or required-choice grace applies.

Agent review used actual table art at 1000×740 with 130% text/reduced motion and
1540×980 with normal motion, plus the real three-client lobby/Ready/start
journey. The canonical `decision-tempo.v1` case covers quiet/urgent clocks,
off-turn response, required-choice grace, expired warning and engine resolution.
The current local portrait keeps the countdown below life and inside the timing
controls. Automated policy, authority and projection checks run in existing
suites; neither those checks nor these captures establish human acceptance.

![Host chooses the tempo before everyone readies](images/native-lobby-tempo-2026-10-24.png)

![Decision clock follows an off-turn responder](images/native-decision-clock-2026-10-24.png)

## Free multiplayer mulligan: 24 October 2026

**Source candidate; human review pending.** The reported first mulligan appeared
to require returning a card. Real three- and four-player reproductions found
that Forge drew seven but still opened a bottom-card input requiring zero cards.
The adapter also omitted the total selection range for paid London inputs.

The rules layer now skips that empty choice. The first multiplayer redraw goes
directly back to Keep with seven cards; subsequent redraws retain the engine's
actual bottom-card costs. The adapter publishes those exact totals through the
existing selection contract. No frontend free-mulligan counter or automatic
answer bypasses a required decision. Two-player Commander retains its normal
paid first mulligan; the multiplayer exemption is for games starting with more
than two players (Comprehensive Rules 103.5c).

`OpeningMulliganTest` uses production match inputs for two, three and four seats,
checks three redraws, selects the actual required cards and verifies the kept
hand and first-turn draw. It failed on both multiplayer cases before the fix.
The existing native real-engine journey checks the free redraw, then reads,
selects and confirms the second redraw's one required bottom card. These checks
verify behavior; human review of the complete opening flow remains pending.

## Tapped land silhouettes: 24 October 2026

**Source candidate; human review pending.** The reported Forest, Mountain and
Plains were all tapped, yet only one displayed a tap arrow. Two presentation
choices hid their state: exchanging width/height cancelled their outline's turn,
and the arrow disappeared when a name consumed the remaining art space.

Resource faces now reserve a square turning footprint and keep one portrait
size through tapping. The same occurrence turns sideways relative to its seat,
without moving neighboring resources. Your resource lane has more depth to keep
these faces usable. Tapped artwork is quieter, and compact noncreature faces
reserve a corner for the tap arrow before fitting names. Names that cannot fit
completely use the existing source hover cue and upright full reader.

`tapped-resources.v1` opens the exact three-tapped-land case at every seat, then
shows one untapped, all untapped and mixed matching lands. These are authored
checkpoints, not simulated mana activations. Agent review uses real artwork at
1000x740 and 1540x980, with enlarged text and reduced motion. Existing shared
layout checks verify all viewer mappings, the changed outline, stable centers
and actual footprint boundaries. At very dense scales, individual labels and
arrows can still be omitted; physical facing and inspection retain the state.
Human assessment of instant tap recognition remains pending for this candidate.

![Three tapped resources](images/native-tapped-resources-2026-10-24.png)

![The same resources untapped](images/native-untapped-resources-2026-10-24.png)

## Seat-facing multiplayer battlefields: 24 October 2026

**Source candidate; human review pending.** Player feedback found the shared
battlefield's ownership unclear. Left and right seats now turn their battlefield
faces inward by a quarter turn; the far seat faces its own player. The local
seat remains upright. Creature silhouettes retain a portrait proportion, while
names and authoritative current state remain viewer-readable. Full readers open
upright, then return to the same turned occurrence. No new controls or engine
transitions are involved: pointing identifies a source and clicking reads it.

Packing measures each role lane in its seat's coordinates before placing the
whole assembly into the shared world. Tapping adds a separate quarter turn;
attachment edges, foreign-controller cues and Equipment counters follow the host
assembly without transferring control. Camera navigation keeps those world
positions and directions. Two-player framing keeps its existing upright faces.

Agent inspection used real artwork at 1000x740 and 1540x980, including enlarged
text, reduced motion, attachment readers, re-equipping, a tapped host and the
480-permanent mixed case. The crowded overview still needs focused inspection;
these captures do not establish that the whole battlefield is understandable.
Existing interaction checks cover all viewer seat mappings and actual pointer
reading at the left, far and right seats. Damage/counter feedback tries the rest
of its recipient's perimeter when the turned source anchor faces a blocked lane.
Human assessment of ownership clarity, reading direction and tap distinction
remains pending for this exact candidate.

![Seat-facing shared table with real artwork](images/native-seat-facing-table-2026-10-24.png)

## Attachments beneath their host: 24 October 2026

**Source candidate; human review pending.** The player should recognize an
attachment relationship from the cards' physical arrangement. Auras and Equipment
now form a shallow artwork fan beneath their host in the shared table. Pointing
at an exposed edge identifies the full card and highlights its host; clicking
reads that exact occurrence, and clicking its edge again closes reading. Existing
engine actions and required-choice gestures retain their authority.

The fan reserves space before neighboring cards are packed. Re-equipping moves
the same occurrence; detached Equipment returns to its controller's support lane.
Foreign-controlled Auras stay beneath their host with a controller portrait cue
and controller identity on hover. Host P/T remains the engine's current value;
Equipment counters stay on the exposed source edge. An initial tall-stack review
made nearby creatures too small, so the current candidate uses a shallow fan.

`attachments.v1` replays multiple attachments, Jitte with two counters, a foreign
Aura, re-equipping, detachment, a tapped host and mixed crowded fields. Review the
real artwork at small and large windows, with enlarged text, camera movement and
normal/reduced motion. Automated occurrence/input checks are separate from human
judgment of recognition and target comfort. The classic comparison layout retains
the older line treatment.

![Attachment fan and full-card reading](images/native-attachment-fan-2026-10-24.png)

## Deck token artwork: 24 October 2026

**Source candidate; human review pending.** The player's intent is to choose how
their deck's tokens look. Tokens in the existing builder shows the deck's exact
token types, their creator cards and full printing faces. Clicking a face saves
that deck cosmetic immediately; the selected border and Deck saved acknowledge
the result. Use newest removes the pin and follows the newest released printing
in the bundled catalog. No Apply dialog, extra deck cards or rules permission is
introduced. Undo/Redo and duplication preserve the ordinary deck lifecycle.

Agent review uses real Forge catalogs and actual token images at 1000 x 740 and
1540 x 980, including enlarged text. Review newest versus pinned state, reset,
switching token types, long names, unavailable images and the saved result before
returning to Play. Automated freshness, persistence and actual token-factory
checks establish their own boundaries; human interaction approval is pending.

![Per-deck token printing gallery](images/native-token-artwork-2026-10-24.png)

## Connected match header: 23 October 2026

**Source candidate; human review pending.** Table chat covered Recent changes
because separate features placed controls in the same header space. Table-state
badges could also occupy that area. One shared header layout now reserves each
control's space, including turn and phase text. Optional content does not move
chat or cover another action. Agent review includes the connected four-player
header and open chat at 1000 x 740 and 1540 x 980, with normal and enlarged text.
The existing headless presentation suite exercises their combined presence and
actual physical pointer access; it does not supply human UX acceptance.

![Connected match header with chat, recent changes and table state visible together](images/native-connected-header-2026-10-23.png)

## Physical card play: 23 October 2026

**Source candidate; human review pending.** The compact pending-effect panel
stopped composing the physical spell, and closing its old hand reader could
snap a played card into place. Public casts and land plays now briefly show the
full card, then continue to its current stack or battlefield position. Resolution
keeps that same physical occurrence; a long response window does not replay the
cast reveal. Camera navigation uses the current destination. Reduced motion
settles directly. Abilities retain their existing source references, and losing
visibility removes a moving face immediately. Animation never answers a prompt.

Load `card-play.v1` and use Next to observe a land leaving an inspected hand,
your spell on the stack and its resolution, an opponent's public cast and
resolution, then an ability whose permanent stays in place. These are authored
projections, not a rules simulation. Agent review includes the rendered sequence
at 1000 x 740 with motion, 1540 x 980 with reduced motion, and a zoomed camera.
Existing presentation suites cover reader revocation, actual stack composition,
targeting/payment interruptions, visibility and noncommitting inspection. This
does not supply human approval of animation timing or clarity.

![A physical spell during its cast reveal; use the running case to review movement](images/native-card-play-2026-10-23.png)

## Spatial battlefield inspection: 23 October 2026

**Source candidate; human review pending.** Switching to a player field felt
like refreshing a page. The previous focus path reset card presentation,
repacked the chosen opponent above the viewer and removed the other fields.
Inspection now moves one pan/zoom camera over the existing battlefield geometry.
The table surface moves with the cards; other fields leave the viewport through
camera movement. Hand, player resources and actual decision controls stay anchored.

Click a non-target player portrait to inspect that field. Whole table or Escape
travels back; another portrait retargets from the displayed view. Card reading
and presses hold movement, current engine P/T and counter updates remain live,
and reduced motion settles directly. This is explicit navigation; turn and
priority handoffs do not automatically move the camera. The normal two-player
layout remains its own stable table. The pending-effect panel retains its
existing focus placement policy, separate from the camera and decision controls.

Use `four-player-table.v1` for ordinary fields, then the crowded checkpoint;
`crowded-counters.v1` supplies the 480-permanent Toph/Felidar case. Agent visual
review includes intermediate and settled windows, full-card inspection, return
and each seat, at 1000 x 740 with motion and 1540 x 980 with reduced motion.
These finite captures and scoped command/coordinate checks do not supply human
acceptance of the motion, readability or dense-field experience.

![A settled camera view; movement itself requires the running preview](images/native-table-camera-2026-10-23.png)

## Two-player battlefield continuity: 23 October 2026

**Source candidate; human review pending.** A live two-player match abruptly
changed both battlefields into small labelled tiles. The old renderer switches
the entire table when either controller exceeds seven card/state groups. The
newer card-based renderer was enabled only for three- and four-player tables,
so the same problem had not appeared in the player's preceding four-player game.

Two-player play now uses the shared card renderer with the opponent above the
local player. Separate creature, support and land rows retain recognizable art,
current stats, counters and tapped states. Adding a group changes its own role
row instead of changing the whole table's presentation. Multiplayer focus uses
the spatial camera described above; two-player battlefield and player inspection remain usable.

Load `two-player-table.v1` to compare seven groups, an eighth local group and
opposing counters. Agent inspection used actual GPU windows at 1000 x 740 with
normal motion and 1540 x 980 with reduced motion and named cached artwork.
These authored checkpoints and scoped interaction checks do not simulate rules
or supply human acceptance of the layout.

![Two-player card rows after the eighth group](images/native-two-player-table-2026-10-23.png)

## Hand choices and inspection: 23 October 2026

**Source candidate; human review pending.** Card clicks during required hand
selection bypassed the reader and immediately sent an engine selection. For
single-card discards that can finish the action before the player reads the card.
The keep/mulligan reader exception did not cover London bottom-card selection.

Own-hand selection now uses the same noncommitting full-card reader. Choose card
beside the face is the explicit selection gesture; Deselect reverses a current
choice where available. The engine retains its actual completion behavior and
remaining confirmation. Direct battlefield targeting and other compact choices
retain their existing gestures. The same real Forge opening journey now includes
two Commander mulligans, reading the bottom-card candidate, choosing it and
confirming before its departure. Authored pointer checks also cover staged lists,
reversible choices and prompt replacement during a press.

Actual Forge windows were agent-inspected at 1000 x 740 with normal motion and
1540 x 980 with reduced motion, using cached Forest art. These finite captures
do not establish human acceptance of the interaction.

![Read a mulligan candidate before explicitly choosing it](images/native-hand-selection-2026-10-23.png)

## Quiet priority handoffs: 23 October 2026

**Source candidate; human review pending.** Player feedback identified jarring
passing frames. Routine handoffs changed a headline and portrait animation,
added a Passing row, and could move feedback into the decision workspace.
Cancelling an automatic batch could briefly substitute Action submitted for
the real prompt while its reply was still being reconciled.

The candidate separates attention from transport. Auto remains a stable portrait
mode; routine priority and processing add no announcement. An explicit Pass for
now keeps its heading and Take control position through other-seat priority,
polls and temporary inspection pauses. Required choices and real responses still
surface immediately. A small steady priority token identifies the actual
responder; strong emphasis remains for stack interaction or local attention.
When an effect is pending, its response workspace still names the opponent
holding priority. Empty-stack handoffs need no separate waiting announcement.
Ignored-ability Undo remains reachable. No permission, command timing or game
state is inferred from this quieter presentation.

## Prepared spells and paired decks: 23 October 2026

**Source candidate; human review pending.** A player could not discover Emeritus
of Ideation's prepared spell or its prepared designation. Forge already created
the castable copy in exile. The missing relationship and inherited creature
artwork made that state difficult to recognize. The candidate adds a persistent
source marker, the actual prepared spell's name/cost in the reader and an offered
cast beside the complete source card. Hover reads the spell without covering the
source, cast control, state column or pending decision. The engine still owns
casting, targets, payment, unpreparing and copy lifetime.

Deckbuilding feedback identified competing actions and uncertain persistence,
especially with two commanders. The candidate keeps both complete names visible,
groups administration in Deck options and displays Saving / Deck saved / Not
saved beside Back to play. Finding an absent named partner uses engine-supplied
discovery metadata; selecting a pair still requires actual compatible IDs.
Generic partner discovery opens the normal Legendary library, not a
catalog-wide compatibility filter. No additional review/confirmation is required
to return to Play. Saved status remains distinct from deck legality.

These are agent-inspected actual 1000 x 740 windows, also reviewed at 1540 x 980.
The spell journey uses the authored `prepared-spell.v1` lab; a separate actual
Forge regression casts the spell and checks the result and revoked links. The
deck capture uses the real adapter and an isolated Toothy/Pir/98-Forest list.
Named cached art supplies the relevant faces; uncached library results retain
their readable fallback. The screenshots and automated lifecycle checks do not
establish human acceptance or complete the broader experience audit.

![Prepared source with its actual available spell](images/native-prepared-spell-2026-10-23.png)

![Both commanders and acknowledged persistence in the builder](images/native-paired-deck-2026-10-23.png)

## Whole-game audit and redesign: 22 October 2026

The player rejected both the landing screen and the following lobby as a website
rather than a game. Repainting their panels would retain the problem: the player
first chose a role, then entered another setup screen, then reviewed and confirmed
a deck before reaching Play. The redesign starts with the player's actual deck
and commander identity and continues into the actual people at their table.

This is the full journey audit, not a claim that the whole game has been
redesigned. The home, deck and opening-artwork slice was developed on
`feature/game-home-20261022`, based on published 0.2.78, and merged through
[PR #20](https://github.com/proflayton/Mana-Table/pull/20). The current portrait
turn-controls candidate is **`feature/portrait-turn-controls-20261022`**, based on
that merge, `e620af527c3eb5525334e230b352d602ac86a0d0`. Those timing controls
remain a source candidate; use an installer's build identity for shipped behavior.
Final commit/build identity, actual-window evidence and human acceptance must be
recorded in the PR. **Human review of the new portrait turn-controls iteration
is pending; earlier preview acceptance is scoped below.** Older dated
entries below record their own review scope and must not imply acceptance of
these new journeys.
The player's latest "looks a lot better" records positive feedback on the
experience they viewed; it does not establish acceptance of the whole game or
changes they have not reviewed.

### Preview acceptance and review captures

On 22 October 2026 the user accepted the linked native preview with "lgtm"
after the opening-artwork update. The reviewed product candidate is
`4f2a6a002c02e53b9f27970f94be879c3bc6ac8b`, with `Mana.Game.dll` SHA-256
`1C101B421FBBCFED426C5191D9CEE3AACCFF82A3B4562B700636D094AB3CE364`.
This accepts the presented preview; it does not establish review of every audit
scenario or remote CI. The user's individual window settings were not recorded.

These agent captures use the bundled Explorers of the Deep precon and a
controlled loading fixture, rather than a user's saved deck list. Home is shown
at 1540 x 1000; loading is an actual 1000 x 740 window; the opening hand is the
1000 x 625 rendered table within that window. They illustrate the implemented
journeys, rather than supplying human acceptance by themselves.

![Selected precon and direct Play](images/native-home-2026-10-22.png)

![Opening artwork preparation](images/native-artwork-loading-2026-10-22.png)

![Real four-seat opening hand after artwork preparation](images/native-opening-hand-2026-10-22.png)

### Portrait turn controls: release 0.2.83

The player's Arena reference places phase and timing intent beside the avatar
and hand, with an explicit hover action such as "Stop on my end step". The
lesson is the relationship and scope, rather than another row of distant buttons.
The former bottom-left abbreviated phase cells and bottom-right Auto/Hold/pass
controls split that relationship. "Always pause" also overstated a saved stop
that only applied on the local player's turn.

The new design anchors six compact own-turn markers beside the local portrait.
The actual current phase lights separately from the persistent saved-pause mark.
Hover describes adding or removing a recurring own-turn stop. The active
opponent gets a read-only actual-phase cue at their portrait; local controls
remain stable instead of creating four sets of controls. Auto/Hold icon controls
explain their state and F/Ctrl shortcuts on hover. The explicit priority pass,
bounded Pass for now and Take control share that portrait-side area. Required
targets, searches and payments keep their current source/decision context.

This is a presentation iteration over the same `DecisionDock` facts and shared
pause gate. Auto still requires authoritative `CanAutoPass`; Hold only suspends
local automation for the current turn. Pass for now still requires the engine's
current opponent-turn quiet-yield token, and Take control cancels future passes
while reconciling an already submitted command. Own-turn stops recur until
removed and prevent automatic passing at a legal priority opportunity; they do
not create a phase where the engine offers no input. Per-ability until-next-turn
preferences retain their distinct engine-owned scope and expiry.

The user accepted the presented native preview with "lgtm" on 22 October 2026,
at revision `adac239e1d2b11f86afe90a384415051411e274b`, recorded in
[PR #21](https://github.com/proflayton/Mana-Table/pull/21). The merged controls
shipped in 0.2.83. Individual manual gestures and window settings were not
recorded; this acceptance does not close the remaining dense-field audit.

The captures below are actual 1000 x 740 windows from the existing card-state
journey, using authored four-player state and cached card art. They show the
own-turn stop gesture and the explicitly armed quiet pass; they do not simulate
rules or by themselves establish human acceptance. The same journey also runs at 1540 x 980.

![Own end-step stop at the portrait](images/native-turn-stops-2026-10-22.png)

![Take control while a quiet pass is pending](images/native-turn-passing-2026-10-22.png)

### Findings, current slice and remaining scope

| Area | Audit finding | Candidate work or remaining design |
| --- | --- | --- |
| Home and deck selection | A large title, three explanatory routes and a decorative table concealed the player's saved deck and added another setup destination. | Current branch uses the selected commander's real card/art, complete deck identity and a compact saved-deck rail. Play modes change in place. Empty libraries lead to existing import/precon/build actions. |
| Solo pregame | Review/Confirm was a mandatory administrative stage before preparing AI seats and enabling Start. | One Play intent captures the valid saved deck, prepares compatible opponents if needed, then starts it. Reading the optional deck list is entirely noncommitting; its Back action does no engine preparation. An explicit opponent-customization gesture prepares compatible choices on demand. |
| Friends pregame | Deck confirmation, readiness, seat occupancy and the host's start permission were explained through multiple panels and repeated instructions. | Current branch presents actual seats, portrait/identity and readiness together. Host/Join brings a valid chosen list but never readies it. Explicit Ready assigns the current list if needed; only a ready host with authoritative CanStart can start. |
| Build, tune and test | Separate builder/analysis/workshop presentations make one deck feel like different tools; reading a sampled card can divert into another detail flow. | Build/Tune/Test/Results retain the same selected document and version. Tune keeps its selected relationship and evidence beside a separate full-card reading region; Test keeps the sampled hand intact while its card is read. One explicit Start test game prepares compatible opponents if needed, then starts the captured version. A draw sampler is not a rules-game or a measured land-drop result. |
| Card and ability interaction | Ordinary source reading, stack references and legacy action paths compete; generic Activate and role labels can obscure the concrete action. | This slice removes redundant reader/action surfaces and keeps offered costs/actions beside the current source. Remaining alternate-face and required auxiliary readers need the same read-only policy; do not delete their visibility safeguards to simplify the UI. |
| Small choices and ordering | A handful of cards can still appear inside a paged form with search, navigation and repeated prose. | Sparse-choice decluttering is part of this source slice. Prefer the actual choices and visible order marks, retaining complete names and the engine's constraints. Large searches still need discovery/navigation; small choices should not inherit their furniture. |
| Combat and damage assignment | Allocation still uses paged recipient rows and a nested amount editor, separating the assignment from effective P/T, marked damage and lethal constraints. | Remaining redesign: edit the amount at its actual recipient while keeping source, blockers and current characteristics visible. Preserve every minimum, maximum, lethal-order and optional-skip rule. |
| Priority and yielding | Players hesitate to advance a pending effect and repeatedly pass because one response exists. Per-ability yield controls still open a large paged settings surface. | Release 0.2.83 groups own-turn phase markers, Auto/Hold and bounded passing beside the local portrait, with the active opponent's phase read-only. The presented preview was accepted as recorded above. Remaining redesign: put an ability's until-next-turn policy at its source and show its armed/paused/expired state. Passing does not perform a later search or choose its answer. |
| Results and crowded fields | Detached summaries, repeated counter labels and hidden copies break the connection between a cause and its actual affected objects. | Preserve the existing stable four-seat field, family membership, mana halos, current P/T, exact per-recipient receipts and source/target connections. Review dense composition and settled state as well as animation. Representation counts do not establish readability. |
| Settings, history and system work | Large generic modal surfaces can make ordinary game navigation feel like an administration tool. | Play controls and Updates now share the same right-side system drawer. The table remains visible; scoped drawer input cannot activate it. History, player details and remaining required auxiliary surfaces still need a deliberate size/hierarchy review. Destructive concession and genuine system consent remain explicit. |
| Conversation and table identity | Names, invitations and chat are useful table context but can cover or steal input from the player's current game decision. | Preserve explicit drawers, current table scope, local mute preferences and text-input ownership. No game command, readiness change or other player's private state may be inferred from a message or drawer transition. |

### The journey before the controls

Each row defines what the player is doing, rather than a new screen to add.
Reading never grants an action; a visual transition never supplies a rules result.

| Player intent | Source and target | Gesture | Authoritative transition | Meaningful visible result |
| --- | --- | --- | --- | --- |
| Return to a deck | Saved list and its actual commander(s) | Choose its library entry | Open that exact saved document; selecting another list withdraws any old readiness | The chosen identity becomes the focus, with valid Play or the concrete issue to fix |
| Bring or build a list | File, copied list, precon or new saved document | Import/create deliberately; open the deck to edit | Catalog import/create/edit and persistence return their actual result | The saved list appears in the same library; errors retain the previous selection and the user's input |
| Manage a saved list | Exact saved deck/version or named deletion receipt | Rename, duplicate, export, Delete or Undo explicitly | Storage acknowledges that exact operation; removal is unavailable during a game or connected table | The intended row changes, Undo restores its saved history, and an unrelated selected deck stays selected |
| Tune and test that deck | Selected cards, recommendations, exact version and test question | Read a card, adjust a list, sample a hand or start a rules test | Deck/workshop services record the relevant revision and evidence | Changes, recommendations and outcomes remain attributable to that version; no invented win rate or automatic test conclusion |
| Play against AI | Current valid saved list and chosen/default compatible opponents | One Play | Prepare the captured list if needed, start it, observe the opening decision | Contextual loading leads to the actual opening hand; duplicate input cannot launch another game |
| Gather friends | Current deck, invite and actual table capacity | Host or submit an invite | Connect first; assign a valid chosen deck without Ready | Actual seats appear, including open/AI seats; a later deck-assignment failure does not erase a successful connection |
| Commit a multiplayer seat | Local seat and current saved list | Ready; Not ready reverses only readiness | Select the current list if needed, then set readiness | The local portrait/seat changes state; other players and their decks remain intact |
| Begin the shared game | Actual occupied/ready seats | Host presses Play | Provider permits Start only when its current table can start | Every human receives the real match; a guest cannot start it or answer for another seat |
| Talk to the table | Current conversation and actual participant identities | Open/type/send or mute deliberately | Table-scoped social service records the message; local mute affects presentation only | Readable sender/history and a quiet unread cue, with the underlying game decision and seat readiness preserved |
| Understand a card | Current disclosed occurrence, its complete face and current state | Read/hover/focus; click again to put it back | No game command | One readable card with complete identity, current characteristics and relevant source-linked detail; hidden/revoked objects disappear |
| Play or activate | Current source, exact offered cost/action and required recipients | Deliberate drag or source-attached action, then actual required choices | Submit the current scoped command; engine owns costs, targets and continuation | The source moves/taps/pays as reported; the next required decision remains a separate, understandable step |
| Choose or order | Actual allowed cards/options and source | Select directly; show selection order on the objects | Submit original prompt indices/handles and required order | The selected candidates and their order are clear before commitment, without treating inspection as a choice |
| Assign damage | Damage source, actual recipients and effective combat state | Adjust at each recipient, inspect without losing assignment, then commit | Engine validates distribution and lethal/order constraints | The player can read the intended amount and why that assignment is legal before it is sent |
| Let play continue | Current responder, stack and bounded passing policy | Pass once, Pass for now, or Take control | Engine advances only its own current priority windows; required input interrupts | Status explains who acts next and why automation paused; pending targets and values remain readable |
| Understand what happened | Reported source/event, each recipient and current totals | Watch; optionally read the object or Recent changes | Consume current state and actual event-time outcomes | Source-to-recipient attention, exact increments/actual damage and settled P/T/life remain coherent; pending base values never masquerade as actual results |
| Play again or recover | Actual result, current table or deck-test version | Return, reconnect or retry the failed operation | Keep the intended saved/table context, revoke stale commands, observe fresh authority | The user resumes the correct deck/table or sees the concrete unresolved failure without repeating successful writes |
| Update the app | Available version and current session/save state | Choose Download, then explicitly restart when safe | Updater verifies/prepares the package; installation observes actual game/save blockers | Progress stays in a compact system surface. Closing it does not cancel work or activate a card underneath; no automatic download or midgame restart |

### Implemented source slice and its limits

Home is normal navigation after startup, with no invisible welcome overlay,
WelcomeSeen/TableGuideSeen state, preference loader or completion writes.
The optional Deck list opens the saved document for reading; Back to play only
closes that reader. Neither gesture prepares opponents, selects a multiplayer
deck again nor marks a player Ready. The explicit F1 guide remains available
without becoming a first-run task.

Tune now keeps three distinct places in the workspace: the check/engine/swap
list, its selected relationship and evidence, and full-card reading. Selecting a
relationship keeps its actual required/payoff or current/option cards together;
reading one uses the adjacent region, preserving that relationship and the list.
Long names wrap, the evidence scrolls locally, and only lists with additional
entries expose paging. These layout changes do not establish curated coverage
for every deck or turn estimated recommendations into measured results.

Build/Tune/Test/Results use quiet, consistently placed navigation instead of
another row of boxed tasks. Test is one continuous workspace, with the sample
and optional rules-table setup separated by a quiet divider. Sample captions and
builder rows measure full wrapped names before placing their following content
and hit regions; card-library captions and saved-library names are larger.
Tune normalizes its selected entry, page and local reader scope before header
and navigation hit targets are composed, so a default-selection change cannot
leave those controls stale in the same frame. These changes still require review
with real art, long names and the actual small window at 130% text.

Test separates draw-only practice from a real rules game. Reading a sampled card
uses the setup region while adjacent sample cards remain available; closing the
card restores the current setup. Start test game is one explicit operation:
capture the saved revision, version, question, seat count and chosen opponents;
prepare compatible defaults if needed; revalidate that intent; then start and
observe the real game. Choosing AI opponents remains optional customization,
not a prerequisite button before starting. Draw samples and manual notes retain
their own evidence type and version association.

Settings (Play controls) and Updates use one right-side drawer composition rather
than separate full-screen layouts. Their input replaces underlying hit targets
while the game stays visible. Backdrop/close dismisses the drawer without also
playing a card; closing Updates keeps a chosen transfer running. Updates still
download only after explicit intent and recheck actual game/save blockers before
an explicit restart. These are implemented interaction boundaries, not a claim
that every system, history or auxiliary surface has been redesigned.

Opening artwork now belongs to the table-entry transition. Engine starting and
image preparation are separate: a missing opening seat view cannot appear ready
because it has zero images, and downloaded bytes do not count as ready GPU
textures. The central gate uses current seat-visible faces, lets failed images
settle to readable fallback and bounds the artwork wait to eight seconds after
the first playable snapshot. Other known local-deck art stays background work;
ordinary same-game polls do not interrupt play with another loading screen.
Cache publication uses completed temporary writes before replacing a trusted
entry, so interrupted writes cannot become the next launch's cached image.
Controlled loading checks protect that handoff; actual artwork, fallback and
first interaction still need human review in their relevant window.

### Ownership and removal plan

The provider boundary and rendering refactor support this experience, rather
than introducing another navigation framework:

- The catalog owns saved contents, validity and persistence. A deck summary's
  name/ID is not evidence of its commander art; do not open every list on hover
  or infer its contents to populate a gallery. Use the selected document's real
  commander(s) now; richer read-only summaries require an explicit catalog contract.
- Table setup owns compatible opponents, seats, readiness and CanStart. The
  internal `confirmedDeckId` is only a preparation/synchronized-selection cache;
  it is not consent, a new domain state or a player-facing task. Only an explicit
  Ready intent commits multiplayer readiness. One Play
  intent may encompass several asynchronous setup calls; capture its selected
  document and reject stale completion instead of reading later mutable UI fields.
- `ClientSession` owns serialized command/observation work, decision/source
  freshness and recovery. A failed or empty source-action query is different from
  an unavailable query capability, and none of these states prohibits inspection.
- `Mana.Game` owns local navigation, focus and interaction intent;
  `Mana.Magic` maps semantic tasks and `Mana.Renderer` composes their visuals.
  The emitted game assembly remains isolated from the installed provider.
  Current state, event-time facts and presentation state stay separate, including
  in tests, recordings, grouping, camera focus and cached card readers.
- The shipping host owns installation/provider lifetime. System and deck-tool
  errors must not consume a gameplay decision or silently change a seat.

Remove the obsolete route as its replacement becomes reviewable. The landing
path panels, decorative table and Continue to setup route are replaced by the
shared deck stage. Automatic Review/Confirm navigation is removed from ordinary
selection/import and play. Keep optional deck-list reading and real multiplayer
Ready. The obsolete welcome state, preference loader/writer, first-run flags,
and separate input gate are removed. Home uses ordinary navigation; the table
guide opens only when requested and has no persisted Seen state. Existing
`experience.json` files are ignored, without changing player preferences or
decks. Redundant ordinary reader/action paths, separate Tune detail navigation,
small-choice paging furniture and the former Settings/Updates layouts are also
removed in this slice. Remaining redesign includes the nested allocation editor,
full-screen per-ability policy menu, repeated-target bursts and oversized history,
player and required auxiliary detail surfaces. Do not mark this backlog done by
hiding a control or deleting its authority regression.

### Visual and interaction acceptance for the whole journey

Review actual windows at **1000x740 and a larger window**, with **130% text**,
real cached artwork, missing/slow-art fallback and reduced motion. Record the
candidate commit and reviewer separately from automated safety results. The
following are walkthroughs, not a numerical UX score:

| Case | What the person must be able to understand or do |
| --- | --- |
| Empty first launch; populated return; long and partner commander names | Identify the actual selected deck, choose/import/build one, reach Play directly and read complete identity without a second setup page |
| Solo default Play, custom opponents, invalid draft and failed save | See what will play; get one match from one intent; understand an actual issue instead of a disabled mystery or a forced review |
| Two friends, four friends, three friends plus AI, seat resize and guest | Recognize every actual participant/readiness state, reserve the intended capacity, change only the chosen AI seat and distinguish Ready from host Start |
| Build -> Tune -> Test -> actual game -> Results | Keep the same deck/version/question in mind, read a sampled card without committing, and distinguish a manual note, draw sample and real rules-game evidence |
| Opening hand, multiple abilities, flashback and disclosed library top | Read the intact card and current cost, perform its real gesture, follow payment/target steps, and recover from stale/revoked offers without a guessed action |
| Small private choice/order; large library search; 37 repeated targets | Understand what is required and the chosen order; inspect without selecting; review the remaining repetitive workload honestly. The bounded repeated-choice shortcut is still a separate design/engine task |
| Two-seat and four-seat combat; multiple blockers; changed P/T | Recognize source/recipients, counters, actual stats, assigned/lethal amounts and which player must act, including through inspection |
| `decision-flow.v1`, `counter-damage.v1` and `damage-results.v1` | Distinguish turn owner, responder, required input and Auto pause; see base versus actual damage and the final recipient state |
| `cluttered-changes.v1`, 480 public permanents, Toph/Felidar Retreat | Follow source -> trigger -> affected family/subset -> exact per-recipient counter increment -> settled characteristics, then focus another seat without losing ownership |
| Empty priority, one instant available, ignored ability, new public action | Trust the armed passing policy, know why it pauses or expires, and take control before a meaningful response is lost |
| Import/prepare/connect failure, reconnect and changed decision | Retain input/deck/table context, recognize what succeeded, retry only the failed operation and find the newly authorized interaction |
| Update available, chosen download, cancellation/fallback and restart blocked by game/save | See progress without losing the table, choose when bytes download, close/reopen safely and restart only after explicit safe intent |

Keep the existing headless composition/input, client authority and real-provider
journeys as regression coverage. Update obsolete route assertions to exercise
the new journey; do not restore rejected confirmation screens just to satisfy
them. Use captured pixels and manual interaction to assess comprehension and
game feel. No passing card count, geometry bound or test total supplies that
judgment.

## Partner commander casting: current source, not yet published

A player reported no Cast action for Toothy alongside Pir, during their main
phase with available mana; the installed version was unknown. The exact paired
engine reproduction can cast both and recast Toothy with its own tax. That does
not establish the cause of the player's missing action. The audit found two
concrete client issues: command-zone dragging only supported hand cards, and an
authorized spell action could display only the card name and creature stats.
Commanders now share the deliberate play gesture, and actual engine cast actions
say Cast. The opened source reader also retains the individual commander tax.
Paired pointer checks and a real paid commander journey cover these paths;
inspection alone and a zero-cost commander do not prove paid casting works.

### Accepted hand-play direction: 21 October 2026

The user accepted the linked Adagia preview after reviewing the intact card
reader and then the drag interaction: click to read, drag from the hand or enlarged
face, a compact held card, and a quiet Play land fallback. The hand-play source
was committed as `ab0affd0715`; the reviewed application SHA-256 is
`E261E4540CDC610D5A67057A2F0C207A9E021959E2D5BE4F5A540D64FDC7863D`.
The scripted preview defaults to a `1200x800` window with genuine cached artwork.
Its authored land result and separate real-Forge checks provide different evidence.

This acceptance covers that reader/hand-play direction. Crowded multiplayer
clarity, other ability decisions, artwork latency and quiet-priority behavior
retain their own review status. It does not establish release publication.

### Spell or land alternatives: 27 October 2026

Human review of `0.2.132+88633b4d11a630597300bc7fc5a1552f7bcba788`
found that Bala Ged Recovery appeared unable to play as Bala Ged Sanctuary.
The current land action was present and clickable, but inherited the quiet gray
shortcut accepted for an ordinary land. That acceptance did not cover choosing
between a spell and its land face.

The player's supplied Arena **Choose One** ability screenshot shows meaningful
alternatives presented together with consistent available-action emphasis;
unavailable choices have visibly different treatment. The adaptation here keeps
the full inspected card and its existing engine-offered actions beside it,
rather than opening another chooser or copying Arena's full-screen arrangement.
A sole action on an obvious land retains the accepted quiet drag fallback. A
spell face's land route remains prominent even when it is the only available
action. When other current actions exist, the land receives the same readable
action surface and type size.
An unselected printing's mana caption says Printed spell cost. Hovering an
offer uses only that offer's cost metadata; an uncosted land or unknown ability
must not inherit the source printing's casting cost.
The pinned reader survives pointer movement. Its preview must use the current
prepared reader, not disappear because the per-frame drawing list was cleared
before the mana presentation tried to resolve its source.

Journey: read the hand card without committing; compare the engine's spell and
land offers; explicitly choose Play land; submit only that current opaque offer;
follow the same card to its engine-reported destination. Neither gray styling
nor printed card type establishes legality. Reading, rules inspection and stale
gestures cannot play either face. Automated pointer and composition checks are
separate from human review of the revised candidate, which remains pending.

## Pass for now regression: 21 October 2026

Player intent is to stop acknowledging empty opponent priority windows despite
having an instant available. The existing one-click control arms that bounded
intent; the engine still owns each pass. Empty combat setup was replacing its
permission before anyone attacked, and normal draws independently cancelled it
through state and history checks. The user reported that it effectively did
nothing. Tests previously started after combat, missing this ordinary journey.

The revised journey keeps the original permission through the exact normal draw
and another seat choosing no attackers. The armed indicator and Take control
remain available; public actions, actual combat, other required choices and a
turn change return control. Reading pauses passing without committing a command.
Real-engine checks and actual application input cover these transitions and the
next spell's unanswered response. Human review of the corrected behavior remains
pending. This fix shipped in 0.2.69.

## Decision area iteration: current source, not yet published

The player could not tell why Auto stopped or what had just happened. The lower
right mixed policy settings, required input, repeated effect prose, waiting and
an additional result plaque. A saved stop looked like an ordinary priority
window; the display could even claim Auto was passing while reading paused it.

The current gesture belongs in one action row. Public actor ownership and the
actual local Auto gate supply its status; background polling supplies neither a
new action nor a new pause. A saved phase stop has a visible pause mark and an
explicit removal control. During empty opponent priority, Pass for now arms the
existing bounded policy in that row; Pass once stays a smaller alternative and
Take control occupies the same row while armed. Required choices remain separate
engine decisions. Pending effects retain source, target and amount together;
their heading identifies resolution order rather than repeating the responder.

Current results remain at the affected objects. The separate Why/Show cards
plaque is removed when the source is visible. A currently public offscreen cause
can use a compact source-to-increment-to-recipient bridge; it never adds changes
across recipients into one apparent creature's total. Retained details stay in
Recent changes. This is implemented presentation, not human UX acceptance.

`decision-flow.v1` is the authored four-player review journey: last land, saved
stop, public responder/choice ownership, damage targeting, a response, priority
and the actual-result payload. Land, target and pass gestures use current scoped
handles; external checkpoints still use Next. It does not simulate Magic rules.
Review the complete window at small and large sizes, with text at 130%, focused
fields and reduced motion. Human review of this iteration remains pending.

## Results stay with their recipients: 22 October 2026

The player's intent is to understand what an action actually changed. The journey
is source and base amount → chosen recipient → pending priority → reported impact
→ settled state. Target selection and priority still use their exact engine
permissions; result cues are noninteractive observations. A pending value is
never evidence of the amount dealt. For example, Urza's Armor can turn three
base damage into two actual damage and a separate two-life loss.

The next source iteration adds typed actual damage/life events, brief amounts
beside their recipient, and exact counter increments beside counter badges.
Current P/T, marked damage, counters and life stay visible after a cue expires.
Amounts use public event recipients; neighbouring resolution events are not
treated as proof of cause. A public departure can retain its impact briefly;
hidden-zone revocation immediately removes its card cue and retained face.
Routine success and draw prose stays in History instead of opening another
panel over the table. A reported failure to resolve still receives notice.

Review `damage-results.v1` through surviving, dying and prevented-damage
checkpoints, and `crowded-counters.v1` through earthbending and the landfall
burst. These are authored presentation cases. Separate real Forge checks
establish the prevention result across four seats. Inspect the actual window,
including a focused seat, 130% text, reduced motion and resize/fullscreen.
Collision and event tests protect data and input; they do not establish visual
clarity. This iteration is source-only until its next verified release. Human
review remains pending.

## Resolution follow-up: 21 October 2026

The user reports that the game does not feel crisp. The previous window path
rasterizes a fixed-size scene and logical-resolution glyph textures, then
bilinearly scales the completed frame. The next rendering revision instead
paints at the fitted backbuffer's pixel dimensions, with separately rasterized
glyphs at that density and a 1:1 final copy. This preserves logical layout and
shared pointer geometry. It is separate from the tested playable release.
Compare actual small/large-window text, fine edges, full-card inspection and
pointer gestures; density/alpha checks do not approve perceived sharpness.
Card-image source resolution and very small overview labels remain separate
constraints. Human review of this revision remains pending.

Agent review compared unscaled window captures at 1000x740, 1540x980 and
1920x1080, including the actual setup controls, a busy focused battlefield and
the full reader with its state column. Menu and reader text are visibly cleaner
at the larger sizes; small overview labels remain intrinsically small. Reviewed
pointer gestures remained aligned, and no new clipping appeared in these
captures. These findings apply to candidate `crisp-r2`, separate from the
published gameplay candidate; they do not establish human acceptance.

The ordinary cached card face is 488x680 pixels. At the current full-reader
size it is slightly enlarged at 1920x1080 and approximately doubled at 4K, so
the printed card text still has a source-image limit. A later higher-resolution
reader cache must preserve printing and face identity, show the existing image
while loading, and bound GPU memory independently of ordinary thumbnails.

## MTGA references reviewed: 21 October 2026

The user's seven Arena screenshots make the battlefield/inspection hierarchy concrete:

| Visible evidence | Mana Table design implication |
| --- | --- |
| Battlefield faces emphasize artwork, a narrow name strip and current P/T; full rules are absent at this scale | Give battlefield, inspection and pending effects distinct presentations of the same occurrence. Preserve full card identity and rules when reading. |
| The first local Pridemate is 3/3 beside a small counter badge showing 1; the second is 7/6 beside a badge showing 4 | Make authoritative effective stats primary. A counter quantity is supporting state, not a formula for current P/T. |
| Related cards sit behind the second Pridemate, with small icons on its frame | Keep attachments visibly associated with their host; retain inspectable identity, counter types and ability details. The still does not establish every icon/effect's meaning. |
| The third screenshot's inspected Pridemate displays 9/8 in its own stat box, six +1/+1 counters, and gained Lifelink/Ward {2}; the detail blocks identify Sheltered by Ghosts as their source | Inspection should explain effective state and provenance while remaining recognizably the card. Keep these details available on demand, rather than displaying every explanation on the battlefield. |
| Creature rows, rotated lands, the hand and the turn cue occupy distinct places | Establish a stable spatial hierarchy before adding labels. Test an equivalent hierarchy across four seats rather than copying two opposing halves. |
| The fourth screenshot keeps Exemplar of Light recognizable as a full card, with a Flying explanation adjacent to it and the battlefield continuing behind | Treat the card and its contextual explanation as one inspection area. Its placement must preserve the current source, eligible targets, hand and decision; four seats make this a layout concern, not just a tooltip concern. |
| The fifth screenshot inspects an opponent's Tidings of War with adjacent Cost Modified, entered-the-graveyard-this-turn, Flashback and Amass explanations; the card's rules include a different result when cast from a graveyard | Make public-zone capabilities and casting context discoverable. Keep printed cost, route-specific cost, conditional effect text, recent history and current legal permission distinct. The still does not establish that the opponent can cast it at that moment. |
| The sixth screenshot presents three Ajani Resolute abilities as distinct faces with shared source artwork, individual effects and prominent loyalty costs of 0, -4 and -10; two have bright outlines and one is muted | A real ability choice can use readable game objects and engine-reported availability. Preserve exact costs, source identity and the continuing battlefield; a chosen ability begins its actual payment/target sequence. Do not infer a disabled reason from styling alone. |
| The seventh screenshot places a small glowing mana symbol and quantity 4 beside the opponent's portrait | Keep actual unspent mana associated with its seat through recognizable symbols and exact quantities. Stable positions and brief change emphasis communicate the pool without rectangular letter labels. The still alone does not establish animation timing. |

Also reviewed sampled frames from [LegenVD's earthbending/landfall match](https://www.youtube.com/watch?v=38QyBm7unec)
(24 November 2025). Full video retrieval returned HTTP 403; public storyboard
samples cover roughly 6:20–13:15 at about ten-second intervals, at 320x180 per
sample. Times below are approximate. These establish visible layout and overlap,
not continuous motion, exact gesture timing or hard-to-read effect semantics.

| Sample | Observation | Apply or avoid |
| --- | --- | --- |
| [About 7:48](https://www.youtube.com/watch?v=38QyBm7unec&t=468s) | An enlarged original face sits beside the continuing hand and battlefield | Preserve identity and context during inspection. |
| [About 8:48](https://www.youtube.com/watch?v=38QyBm7unec&t=528s) | Trigger ordering presents the actual cards between explicit Last/First endpoints | Show order spatially, with its direction clear. A dedicated ordering workspace does not justify a dialog for every activation. |
| [About 10:57](https://www.youtube.com/watch?v=38QyBm7unec&t=657s) | Battlefield/portrait emphasis coexists with pending cards at the side | Direct attention to affected objects while retaining the pending source. |
| [About 11:27](https://www.youtube.com/watch?v=38QyBm7unec&t=687s) | Large links, outlined cards and an enlarged face compete across the board | Show relevant relationships selectively; multiplying every connector across four seats would amplify clutter. |

Wizards' [Sylvan Library design account](https://magic.wizards.com/en/news/mtg-arena/dev-diary-sylvan-library)
and its three UI images show eligibility on actual hand cards, a **Pay 8 Life**
commit action, and a separate ordering step when needed. Our inference: name the
actual command/consequence and preserve source context. Compress repetitive
decisions only through engine-authorized equivalence; their sequential fallback
handles interactions that change what the player can learn or choose.

The official [Smart Priority guide](https://magic.wizards.com/en/news/mtg-arena/announcements-october-27-2025#a-quick-guide-to-smart-priority-for-powered-cube)
documents automatic skips and card-specific exceptions. Our inference: learn
from the pacing goal, while making our yield intent visible and revocable.
Current responder, active turn and required decision ownership need independent
representation at a multiplayer table.

Next comparisons should reuse `crowded-counters.v1` for board hierarchy and
selective cause/recipient feedback, `stack-priority.v1` for response ownership,
`card-reading.v1` for authoritative stats/abilities across board and inspection,
and `ordered-choice.v1`/`trigger-search.v1` for meaningful choices. Compare actual
screens and complete journeys with people. These references propose design
directions; they neither implement nor accept new Mana Table behavior.

The currently accepted reader retains its original image and places effective
state alongside it. State-aware inspection is a follow-up design question, not
a reason to restore the rejected generic rules panel. Missing modifier provenance
requires an engine projection; the client must not guess it from printed text.

### Public-zone capabilities and contextual inspection

The opponent-graveyard reference extends the same design beyond battlefield
stats. The player's intent is to understand a public card that may matter again.
A quiet cue on its public zone leads to that exact card's inspection; reading
sends no game command. Preserve its full face and explain the relevant ability,
casting route, known cost/conditions and reliably reported recent zone transition
beside it. Keep that zone associated with the correct seat at a four-player table.

Use a generic engine projection for public abilities and casting context across
zones. A printed mana cost, an alternative cost, a conditional result and legal
availability now are different facts. A route-sensitive spell can have a different
result from its ordinary cast; retain that conditional rule without presenting
it as an already resolved outcome. Show effective costs or modifier sources only
when the engine can authoritatively report them; some costs remain dependent on
choices. The viewer's private action catalog cannot describe an opponent's options.

Keep the normal table quiet: expose concise public-zone cues, with explanations
on inspection rather than a permanent rules panel for every graveyard. Relevant
zone history must come from durable, scoped engine facts, not an assumption that
the retained activity tail is complete. Clear stale card details on visibility
revocation. A face-down or otherwise private occurrence never acquires a visible
identity, cost or ability merely because another card uses a familiar mechanic.
This is a design requirement; generic casting-route/cost and recent-zone
inspection have not been implemented by recording this reference.

### Cards playable beside the hand

**Previous candidate `e7cee2635ab`: human review found issues.** The later MTGA screenshot
keeps its ordinary hand central and offsets the glowing exile cards to the right.
The useful relationship is visible before opening a browser: these are additional
plays, with a different origin from the hand.

The `play-access.v1` lab applies that relationship to the four-seat table. Its
engine-projected permissions form adjacent fans with a gap, zone identity and
disclosed granting-source artwork. Click a card to read its full face; drag it
onto the table to begin its current offered play. Two routes for one physical
card remain one face with an explicit route choice. The initial fixed scrolling
strip was rejected as another web-style container. The ordinary hand also had
eleven-card pagination, so replacing only the strip's scrollbar would leave the
same structural problem. A permission can remain present while
timing, a land limit or another player's priority prevents starting it.

The journey retains the actual zone owner, including borrowed exiled cards, and
uses the existing current source-action catalog for commitment. Retained access
is neither an action handle nor proof that the player can pay. Expiry and played
cards leave the fan when the engine withdraws access. No expiry is guessed from
rules prose. Face-down cards remain excluded by the existing disclosure boundary;
this slice does not add private foretell faces. Prepared copies keep their
existing permanent-linked presentation.

Review the ordinary hand, source-distinct grants, off-priority reading, eleven
cards in hand with many grants, enlarged reading, route selection and the physical
source-to-stack-to-battlefield journey at both window sizes. Mechanical checks
and agent inspection do not establish that a player understands the arrangement.

Agent window review used real card artwork at 1000×740 with reduced motion and
1540×980 with normal motion, both at 130% text. It exposed priority controls
covering the reader and a moving card, repeated costs, and source text without
enough contrast over battlefield artwork. Those findings changed the shared
space reservation and reader composition. Header-only hover no longer opens a
second preview after casting. These checks did not settle the larger scale
interaction: the player's subsequent review rejected the scrolling approach.

The replacement starts from explicit game references:

| Observed game behavior | Adaptation for Mana Table |
| --- | --- |
| [Arena's documented hand postures and near-hand cards](https://magic.wizards.com/en/news/mtg-arena/mtg-arena-state-game-january-2021-01-21) keep recognizable cards and expand their arrangement for interaction. | Keep the ordinary hand and source-marked access packets anchored. Explicitly unfold the actual cards into the play space; clicking reads and dragging plays. |
| [Arena's Battles playtests](https://magic.wizards.com/en/news/mtg-arena/we-put-battles-on-mtg-arena-what-was-that-like) investigated placement, rejected disruptive relocation during combat, and changed surrounding space to prevent paging. | Preserve physical occurrence identity, source anchors and card travel. Do not rearrange other seats when examining a local collection. |
| [Tabletop Simulator's camera controls](https://kb.tabletopsimulator.com/player-guides/basic-controls/) support object-centered focus, middle-button pan and wheel zoom through a table. | Large collections open at play distance, with a deliberate overview and camera focus on the same arrangement. Recognizable card faces remain available without a scrollbar or page controls; click to read the full card. |

The new spread is a local presentation mode over the existing card owner, not
a dialog or another rules engine. An ordinary click reads a card. Expanding,
camera focus and returning send no game command. A deliberate drag must leave
the card's original expanded position before beginning its exact current offer.
The spread folds back to its anchor on Escape or a bare-table return gesture.
Current required decisions and disclosure changes retain their authority.

The canonical case now includes 37 cards in hand and 60/200 access cards. The
default opening preserves card size rather than fitting every card onto the
screen. Sources form separate physical packets with artwork, full names and
actual zone/owner context. At the explicit whole-collection overview,
individual text is not readable; review the actual journey
into a readable focused view and back. Neither Arena's smaller examples nor
counting represented occurrences establishes that this works comfortably.
Human review of the replacement remains pending.

![Source-marked card packets unfolded into the table](images/native-play-access-table-2026-10-25.png)

[View a full card read from the expanded collection](images/native-play-access-routes-2026-10-25.png).

### Cost payment must retain its engine intent and candidates

**Source candidate; human review pending.** After selecting Loch Mare's draw
ability and paying mana, the player saw "Make a choice" and a disabled OK.
Clicking Loch Mare opened details. The real engine reproduction showed that its
remove-counter cost input had not published selectable candidates, so the valid
physical source arrived as read-only. Convoke's shared assignment input had the
same omission. An engine-side activation callback alone was insufficient.

The shared selection base now requires each concrete input to supply its exact
legal candidates, and owns publication/cleanup itself. A new chooser cannot
compile while omitting that candidate contract. Native code still requires current physical permission and scoped
keys; a historical source face grants nothing. Paying a fixed source with one
legally removable counter type now needs no redundant source-selection step.
Mixed types and distributed payments retain their choices. This adapts the
bounded shortcut principle from [Arena's Sylvan Library diary](https://magic.wizards.com/en/news/mtg-arena/dev-diary-sylvan-library):
the rules owner establishes when a shortcut is equivalent and retains the
detailed path when it is not. It is not a card-name shortcut in the renderer.

The wider counter report also exposed a native routing fault in the older
focused-battlefield workspace: a legal required target tile always opened
details. Its tile now carries the current use intent when actually authorized;
ordinary read intents remain noncommitting. Real engine add-counter,
remove-counter and Proliferate cases already worked before this change. Those
results distinguish counter rules from candidate publication and interaction
routing; they do not establish every card interaction is covered.

Passing those gates did not complete the journey. Mixed counter types still
opened a generic full-screen options list, separating bare type names from the
affected permanent, its counts and the reason for removing them. Counter costs
now report typed payment progress and, for a type choice, the exact donor,
offered indices, available counts and the debit for that single choice. The
ability source can be a different permanent. No text parsing or frontend rules
calculation supplies this context.

The payment workspace stays beside the existing source or donor. Its legal
permanents remain on the battlefield; hovering a donor connects it to the
source and exposes its actual counter counts. Type choices show the available
quantity and debit, such as `3 → 2`, at that permanent and submit that exact
choice on release. There is no generic gallery or second confirmation. Pending
allocations are not settled mutations: the engine applies the full cost before
the actual counter/P/T changes appear. Inspecting a permanent now retains its
own counter-change receipt rather than suppressing every change animation.

This adapts the player's Arena Ajani reference: recognizable card, current P/T
and exact counter details stay together. The Sylvan Library diary above supplies
the bounded choice-to-consequence principle. Neither reference establishes a
solution for 480 permanents. The interactive `counter-payment.v1` canonical case
provides authored forced Loch Mare payment, two counter-type branches, a distinct
Soul Diviner source/donor, and the same donor choice on a crowded table. It shows
payment, pending draw and settled draw checkpoints; it does not simulate rules.
Real Forge cost tests remain separate. Human review of this candidate is pending.

The captures below use the actual native renderer, an authored interactive lab,
cached card art, a 1000×740 window and 130% text/reduced motion. The same journeys
were exercised at 1540×980 with normal motion, including both type branches,
separate source/donor, inspection during payment and the crowded case. Agent
review caught obscured sources, oversized hover space and covered portrait
controls before the captured candidate. The crowded table remains a broader
readability problem; completing this gesture is not approval of that layout.

![Read the current donor and choose its exact counter debit](images/native-counter-payment-2026-10-25.png)

![The paid counter and current stats change before the draw resolves](images/native-counter-paid-2026-10-25.png)

The Breeding Pool report also exposed a presentation problem: `{U}` correctly
means blue and `{B}` black, but action rows showed those codes as prose. Known
mana/tap tokens now use the existing game symbol atlas, with measurement and
wrapping shared by the drawn runs and their hit geometry. Actual source offers,
order, complete text and command IDs remain intact; unknown tokens remain text.
The player's card and Arena references supply the visual convention. This does
not add inferred affordability, disabled-ability explanations or predicted mana
production; those still require richer engine-owned descriptors.

### Public piles expand into the same table space

**Source candidate; human review pending.** Opening a graveyard or exile pile
previously replaced the table with seven small cards, repeated name/cost rows
and Previous/Next controls. The intent is to inspect an actual player's zone,
read an occurrence, and return to the same game. Opening the pile does not mean
choosing a target or casting a card.

The game references distinguish these journeys:

- A [player's original Arena graveyard capture](https://steamuserimages-a.akamaihd.net/ugc/2425840210370129478/12B05629F57967FB80B3196BFE0466638CD409BE/)
  shows a named opponent's graveyard, five overlapping full card forms and Done,
  without a selection instruction or Submit. This is firsthand gameplay evidence,
  not an official image or proof of large-zone navigation.
- [Arena's Hideaway example](https://magic.wizards.com/en/news/mtg-arena/mtg-arena-state-game-streets-new-capenna-2022-04-21)
  shows a different purpose: the actual source ability, an explicit choice and
  eligible card faces. Its subsequent source-linked exile placement preserves
  the relationship. A general zone reader must not imply that every shown card
  is an eligible play or choice.
- Mana Table adapts the existing table camera and collection expansion to larger
  public piles. This spatial treatment is our adaptation, using the Tabletop
  Simulator reference above; it is not a claim that Arena solves 200-card zones.

Graveyard/exile inspection uses the shared collection target, card owner and
full-card reader. The origin is the actual pile. Zone order and separate copies
remain intact; a large zone opens near its exposed top at play distance.
Owner and zone identify the inspection. Counts never manufacture undisclosed
faces, and concealed exile entries do not become readable or actionable.
Clicking reads; only an explicit current reader action can choose or play.
Camera gestures and returning send no command. A new required task interrupts
inspection; reopening during an existing task preserves its local draft and
provides a return to that task.

Folding re-resolves current occurrences and returns them toward their actual
pile or existing access fan. Its retained state is IDs and geometry, not an old
card face or action. Lost disclosure removes the occurrence immediately.
Command, library, private hands, stack entries and required-choice galleries
retain their own semantics in this slice.

This actual small-window capture uses the authored 37-card graveyard, enlarged
text and reduced motion. Navigating the spread and reading a card were also
exercised in a larger window; the observation does not approve readability at
arbitrary scale.

![The graveyard unfolds into actual cards in table space](images/native-public-pile-2026-10-25.png)

### Current ability results need engine-owned presentation

The Mox Amber report is a useful distinction between correct rules and unclear
feedback. With only colorless legendary creatures/planeswalkers, activating it
adds no mana: [the official ruling](https://magic.wizards.com/en/news/feature/dominaria-release-notes)
explicitly distinguishes colorless from a color. The checked-in Forge script
uses color reflection over controlled legendary creatures/planeswalkers.

The general presentation gap is that current source offers expose an opaque ID,
kind and engine prose, without separate cost/effect/current-result descriptors.
Do not add a Mox-specific renderer rule or infer mana production from card text.
Arena's threshold badges in the Hideaway article show the useful direction:
engine-owned current state stays attached to the interested card. A later typed
ability projection should distinguish displayed costs, current initiation
permission, payment and expected results. Unavailable abilities need separate
read-only descriptors; a missing current offer cannot establish why it is absent.

### Remaining scale patterns found in the broader audit

These are source findings and follow-up design work, not claims that the whole
game has been redesigned or visually accepted. Each replacement needs a complete
journey and an actual game reference before implementation.

| Current pattern | Game evidence to use for the next design |
| --- | --- |
| The older focused-battlefield fallback arranges artwork/details in a scrolling document, separate from the newer study camera. | Extend the spatial camera journey over the same table, using the Tabletop Simulator reference above and the existing four-seat anchors. |
| Required-choice galleries and the remaining special-zone readers page small groups of cards; hand choices can lose their physical context. Public graveyard/exile inspection now uses the shared spread candidate above. | [Arena's Sylvan Library diary](https://magic.wizards.com/en/news/mtg-arena/dev-diary-sylvan-library) keeps eligible cards in the hand and makes the committed outcome explicit. Its shortcut is engine-validated and retains the detailed path when other effects change the rules. |
| Ability choices and source actions can become text rows with their own overflow. | The player's Ajani ability screenshot and [Arena's official foretell choices](https://media.wizards.com/2020/images/daily/m7g4ren4_foretell_battle.jpg) present distinct card forms with their effects, costs and availability. Adapt those game objects while preserving exact offered actions. |
| Deeper stack inspection still falls back to sequential entries and text pages. | Use the player's stack references and the Sylvan Library screenshots: a legible ability object, source, recipients and the next meaningful decision remain together. Expansion must preserve the already-improved source/target gestures. |
| The deck editor confines deck rows to a small central region before paging. | [Arena's June 2020 update](https://magic.wizards.com/en/news/mtg-arena/mtg-arena-state-game-june-2020-06-23) and its [official deck-editor animation](https://media.wizards.com/2020/images/daily/deck_editor.gif) expand the deck into overlapping card columns. Give deck construction its own spatial surface before shrinking more records into the existing region. |

### Ability choices as readable game objects

The Ajani reference supports a deliberate choice between concrete abilities:
each face shares the source identity/artwork, states one effect, and makes its
own cost easy to compare. Selecting a face starts that exact engine ability;
subsequent payments and targets retain their normal rules. Keep cancellation
and access to the battlefield available. A source with one concrete action
retains its direct route instead of adding an unnecessary choice step.

This requires a richer engine projection than today's source-action Id/Kind/Text.
Forge has typed cost parts and availability, but the current catalog filters out
unavailable abilities and combines costs/effects in its display text. The next
projection needs separate engine-formatted cost and effect information, ordered
option identity and availability. Only legal current options receive action
handles. Preserve zero/variable/modified costs and unknown availability reasons;
the UI must not split a string at a colon or invent why an option is disabled.
This ability-choice presentation is a follow-up to the table study, not a feature
implemented by adding this reference.

### Four-player direction: stable table, selective attention

**Native lab prototype; human review pending.** The
[spatial study](images/four-player-attention-study.svg) separates controller
territories from the current interaction. Its shapes illustrate relationships,
not final card styling or proof that crowded boards are readable. The sketch
omits the hand, zone piles and full-card inspector; fitting those while retaining
the action context is part of the native comparison below.

The source now includes an explicit **Table study** mode in the Experience Lab:

```powershell
& 'C:\candidate\ManaTable.exe' --experience-lab four-player-table.v1 --table-study
```

The header toggles the study for that same snapshot. It uses the production card,
presentation and input pipeline over authored projections. The four checkpoints
include ordinary boards, only one crowded opponent, a cross-seat Ballista ability
and its damage result. The hand, public command/zone piles, attached equipment and
counter-bearing creatures are present together. The study is not the default
layout for normal games or a released feature.

The original comparison arranged upright scan faces independently within fixed role
lanes. A pending stack or another controller's density does not participate in
packing. Battlefield faces prioritize real artwork, complete wrapped names, current P/T,
small counters and state glyphs. Every occurrence remains represented; differing
public states remain separate. Full inspection retains the battlefield anchor,
keeps the original card readable, overlays authoritative P/T and attaches typed
counter/damage/state chips below it. The pending effect uses a reserved area and
can occupy its remaining space beside an opened reader. Hand play retains its
existing scoped drag behavior.

Names use measured space at a fixed font rather than ellipses or smaller type;
copy quantities occupy a separate corner. Support lanes have more caption room.
The local support cluster sits to the left of the creature row, with lands on
the right, leaving the portrait's mana area clear.
When an overview face cannot hold its complete name, it retains its art/state
and exposes one complete source-attached name on hover without moving the card.
That fallback does not settle dense-board readability.

Same-named public permanents now share a family in the study, including lands.
Matching copies use a bounded fan/count; tapped state, effective stats, counters,
damage, attachments and current selectable/highlighted state retain separate
subfaces within that family. The family grants no shared permission. Required
target, combat and ordered choices expose their actual candidate occurrences.
Face-down identities stay anonymous and separate.

Clicking a player's portrait when it is not a legal player target opens a native
two-field view: the chosen opponent above your battlefield, with the remaining
players on a portrait/resource rail. Your hand, priority controls and pending
effect remain available. Their nameplates allow read-only focus changes while
portraits continue to answer actual player-target decisions. Whole table or
Escape returns; a second portrait click also closes that focus. This changes
presentation geometry without changing viewer identity, game state or action
keys. The busy checkpoint includes matching Scute Swarms and tapped, counter
and nonlethal-damage variants for reviewing that journey. The user's feedback
supports this grouping/focus direction and asks for larger reader details beside
the card; that revision has its own review status below.

The focused layout gives the selected opponent more field space and packs state
families horizontally before filling the remaining rows. It does not simply
scale the four-seat layout. Tapped state remains visible in the full reader;
marked damage uses a separate red mark and quantity beside current P/T.

The next reader revision follows feedback on Hydroid Krasis: live counters and
abilities sit in a larger, vertically stacked column to the right of the full
card. The small duplicate counter badge below the reader is removed. The card
and details reserve space together, keeping pending effects and current actions
separate; the column absorbs clicks without activating a battlefield card.
Human review of this revision remains pending.

Opening-hand reading uses the same full-card reader during the engine's exact
`InputConfirmMulligan` prompt, retaining both Keep and Mulligan controls. This
exception applies only to the viewer's visible hand. Entering the distinct
`InputLondonMulligan` bottom-card selection closes reading and preserves required
card clicks; neither general intent nor prompt text grants browsing permission.
Tapped scan faces now use a prominent curved arrow within their illustration,
behind names, current stats and badges, replacing the tiny tapped glyph wherever
the larger cue fits. The full reader retains its separate Tapped detail.
Both changes need human review on their own exact candidate.

Live three/four-player launches now enable this layout by default, matching the
reviewed playable build. `--classic-table` retains the previous layout for
comparison. The normal engine and setup remain in use; this does not enable
automation or replace snapshots with authored scenarios. This launcher default
is awaiting publication in the next update.

The native source also reuses Forge's bundled mana-symbol atlas for compact
portrait pools: symbols and exact quantities with a quiet glow, using the
existing gain/loss cues. Spending a color removes its number immediately while
the symbol fades; reduced motion settles immediately. Pool inspection retains
full color names, colorless and unfamiliar resources. This visual change remains
available in the local study until included in a published build.

Focused geometry, privacy and pointer checks protect these mechanics. Actual
small/large-window review remains separate. The busy far seat and the extreme
480-permanent overview still become too small for comfortable card recognition.
They need a better density/focus design; retaining the occurrences does not settle
that issue. The prototype still uses the existing letterboxed game surface.

Start with a shared table: the viewer below, with other seats clockwise at the
left, top and right. Reconsider the current territory dimensions. Give every
seat identifiable battlefield faces with art and authoritative P/T (the later
seat-facing candidate supersedes this study's viewer-upright direction);
put creatures toward the shared action area and resources/support farther out.
These are spatial relationships, not permanent role headings or four framed
miniature screens. Place cards by current controller; retain original ownership
in inspection. The current attachment candidate adds a controller portrait and
hover identity for cross-controller Auras; human review of that cue is pending.

The alternative of three opponent bands above one wide local field deserves a
visual comparison, especially in a larger window. At a small window, its narrow
opponent strips compete with full-card inspection and the pending-effect area.
The shared-table study is the first prototype, not an accepted final layout.

Reserve action/inspection space before arranging fields. The default
`BattlefieldLayoutContext` switches the whole table to bounded packing when any
seat exceeds seven public-state groups, and its conditional stack/source
reservation intersects a battlefield territory. This can move unrelated cards
when a new effect appears. Layout stability requires changing that composition,
not merely repainting smaller card faces. The study bypasses that global packing.
Priority eligibility or an identical
snapshot should not repack the table. P/T, counters or attachments can correctly
split a copy group; preserve unrelated anchors while updating that membership.

Plan against the actual viewport and text scale. The current fixed 1600x900
game surface leaves unused height in a 1000x740 window while squeezing all four
fields into the remaining band. A new composition should use that available
space, with drawing, hit testing and inspection sharing the same geometry.

The first complete journeys to prototype are:

| Player intent | Source, target and gesture | Engine transition and visible result |
| --- | --- | --- |
| Read another player's modified creature | Click that exact public occurrence; inspect a counter or ability beside its full face | No game command. The source position stays identifiable; inspection shows current P/T, typed counters, gained abilities and any engine-projected modifier sources. The reading area stays fixed while used. |
| Follow an off-turn response | Inspect the actual source or target of the pending effect | Reading does not pass priority. Turn owner, pending-effect controller and current responder retain distinct cues. Relevant occurrences highlight individually; the entire effect container does not behave as one card. |
| Understand combat against two players | Select an attacker or defender and inspect its actual related blockers | Keep all seats present. Emphasize that combat relationship and its authoritative stats; do not permanently draw every possible connector across the table. |
| Understand Toph followed by Felidar Retreat | Follow the reported source, changed land, then affected creatures | Brief source-to-result emphasis settles into current card state. A mass effect emphasizes its recipients together; it does not produce 82 simultaneous arrows or persistent explanatory panels. |
| Read a very crowded seat | Deliberately inspect or focus the relevant region and exact occurrence | Focus/zoom preserves a way back to the same whole-table location and keeps other seats locatable. Distinct state and eligible occurrences remain reachable; no hidden overflow page. Native portrait focus is implemented in the optional Table study; adoption in ordinary gameplay awaits human review. |

Use a quiet persistent turn accent and a separate responder/decision cue, rather
than moving the camera each time priority changes. Keep the hand anchored.
Automatic turn-follow remains an optional experiment; never move the view during
reading, dragging, targeting or a required choice. Pending characteristics stay
pending: for example, a targeted 1/1 does not display Giant Growth's 4/4 result
before resolution. Inspection and all compact views resolve the same current
authorized occurrence without turning visual identity into an action handle.

Compare the same ordinary table, one heavily crowded opponent, two defenders,
an open full-card/ability explanation and the 480-permanent case at both small
and large windows. Existing ordinary/crowded/priority canonical cases provide a
starting point; `four-player-table.v1` adds the asymmetric checkpoint. Review the
actual gesture through its result with people; fitting every occurrence is not
evidence that they can identify it or follow the action.

### Repeated targeted triggers: 37 draws

The user reported 37 draws causing 37 one-creature targeting interactions and
repeated manual resolution. This is a generic interaction requirement; the card
name is not needed to define the design. This section specifies a required
canonical journey for the refactor, not an implemented shortcut or loadable lab
case.

Two independent intents are needed:

- **Assign targets together.** Present the equivalent trigger group beside its
  source. Choosing a creature can assign it to the group with an explicit
  same-target action; distributing assignments remains available on the actual
  eligible creatures. Show pending assignment quantities on those creatures.
  Those quantities count triggers, not promised counters, damage or final P/T.
- **Continue through this group.** After assignments, let the player yield their
  own priority for the captured group. Keep Take control available, show the
  remaining group and update actual card state as effects resolve. Do not require
  another click or a full animation pause for each equivalent resolution.

Normal targeted triggers choose their targets while entering the stack, before
resolution. Other players still receive their response opportunities between
resolutions; a local continuation cannot resolve on their behalf. These are
separate stages under [rules 115.1d, 603.3d and 117.4](https://media.wizards.com/2026/downloads/MagicCompRules%2020260925.pdf).

The engine must identify the finite group and supported choice equivalence,
including controller, source occurrence, ability/mode and targeting constraints.
Each target assignment uses current legal candidates and the current prompt.
Never reuse an old card key, infer equivalence from matching names/text, or
automatically choose a replacement when a target becomes unavailable. Required
payments, optional decisions, changed constraints, an intervening action, a new
trigger outside the group, cancellation or uncertain connection return control.
Expected effects from the group can continue; stopping on every counter change
would recreate the original problem. New triggers never silently extend the
player's authorization.

Current Pass for now only covers empty-stack windows. Ordinary Auto requires
the engine's no-response permission. Neither covers this intent. Forge's existing
stack yields and optional-trigger acceptance provide useful primitives but do
not batch target selections. Forge already skips some target prompts when a
mandatory trigger has only one legal card, so repeated Resolve clicks must be
distinguished from actual repeated target choices. The native boundary still needs group identity,
current assignment permissions and bounded continuation; exposing a broad
persistent yield preference is not the specified behavior.

The canonical journey must include all choices aimed at one creature, choices
split between creatures, target loss, an opponent response during resolution,
a new mandatory decision and new triggers created by a group member. Review how
people assign, inspect, interrupt and understand the resulting state on a crowded
four-player table. Separate the mechanical preservation of 37 triggers from
human review of the grouped presentation and pacing.

### Counter-triggered damage: 22 October 2026

The reported All Will Be One targeting prompt showed generic "that much damage"
rules and internal identifiers instead of the actual amount or the counters
added to Chandra. The revised journey keeps the source, captured increment and
full recipient name together while choosing a target, then carries that same
context onto the stack. A board receipt attaches to the recipient's counter
anchor outside its face when space permits; settled counters and P/T remain
authoritative. Source/origin hover reads the disclosed card without choosing it.

An increment is not a current total: adding one loyalty to reach four produces
a captured one-counter context. Pending damage is reported before replacement
or prevention, with single/per-recipient/divided-total meaning preserved; an
unknown amount remains unknown. Actual resolved results come from the engine.
The UI does not derive these values from rules strings, current counters or the
most recent unrelated event.

Open `counter-damage.v1` for the three-counter targeting/stack/result sequence,
then the separate `+1` sequence with four settled loyalty. Its six checkpoints
and acknowledged actions are authored presentation evidence, not rules proof.
Review the source, counter receipt, target gesture and pending/resolved distinction
at small and large physical windows. Agent GPU review of local `candidate-r4`
(`ManaTable.dll` SHA256 `E0D2913550F5B20CC3688E33B8F6C6A9EBED0F4EE6C32AA7656AA2E9CD406A50`)
covered shared-table targeting and focused-field targeting, source/origin hover,
target selection, pending stack and authored result at `1000x740` and `1540x980`
with 130% text. The first focused stack capture exposed a card preview covering
the numeric face; preview placement now protects the effect and decision controls.
Final captures remain under `.tools/pending-effect-review-20261022/gpu-r4`.
These include cached-art source inspection and unavailable-art readable fallback;
the separate recorded real-engine targeting view preserves its exact printings.
Real-engine tests cover Chandra's loyalty `3 → 4` and Triskelion's counters
`3 → 4`, each followed by actual one-damage resolution. The authored lab does
not establish those rules results. Human acceptance remains pending and this
candidate is not yet in a published installer.

## Open a canonical case

From the repository root on Windows:

```powershell
.\experience-lab.cmd
.\experience-lab.cmd -Scenario trigger-search.v1
```

The launcher builds the current native app and opens an interactive window. To
review a specific compiled candidate without rebuilding it:

```powershell
.\experience-lab.cmd -ApplicationPath 'C:\candidate\ManaTable.exe' -Scenario crowded-counters.v1
```

`-NoBuild` uses the existing Debug output. Record which candidate/source revision
you reviewed; a stale binary is evidence about that binary only.

The lab starts without Forge, a lobby, a network request or real deck writes.
Each launch creates a fresh profile under `%TEMP%\ManaTableExperienceLab`.
It reads already-cached public artwork from `%LOCALAPPDATA%\ManaTableNative\art`
and otherwise uses the normal text/surface fallbacks. An optional `--art-cache`
on the executable selects a different read-only cache. Missing art is useful
fallback coverage; also review realistic art before accepting a visual change.

The header labels every case **Scripted snapshot**. Next advances an authored
public continuation; Previous and Reset replay the baseline in a fresh scope.
Scenarios opens the case gallery. These controls do not send a game action for
another seat. Known selection/confirmation actions demonstrate the authored
interaction; unsupported commands explain their limitation. This is the actual
native renderer and input pipeline with controlled state, not a rules simulator.

| Scenario ID | Review focus |
| --- | --- |
| `four-player-table.v1` | Ordinary and asymmetric four-seat fields, a seven-card local hand, commanders, public zones, current stats/counters/attachments and a cross-seat ability/result; optional `--table-study` comparison |
| `attachments.v1` | Multiple Auras/Equipment beneath their host, Equipment counters, cross-controller Aura, re-equipping, detachment, tapped host and 480 mixed permanents |
| `two-player-table.v1` | Seven card/state groups, an eighth local group and an opposing counter change; inspect two-player continuity across the old global threshold |
| `crowded-counters.v1` | 480 permanents, Toph earthbend 2, then one Felidar Retreat effect with 82 recipients; source, changed land and complete affected set |
| `card-reading.v1` | Hand slots, reading/collapse and required selection; current P/T/counters in card and ability-source previews despite an older embedded source face |
| `card-play.v1` | Physical hand → land, hand → stack → battlefield, opponent public cast and resolution, then an ability whose source stays in place; review normal/reduced motion and camera navigation |
| `ability-choice.v1` | Select the Elf, read its concrete mana action without changing the prompt, then explicitly activate and see the authored tapped source and green mana; no extra one-option chooser |
| `ability-targeting.v1` | Walking Ballista's distinct costs/effects, card/player targets, cancellation, paid counter cost, pending stack, another player's response window, and authored result |
| `counter-damage.v1` | All Will Be One: captured three-counter damage, then one added loyalty with four settled counters; target, pending stack and authored result |
| `ordered-choice.v1` | Visible position numbers, same-name occurrences, selection order and confirmation |
| `mana-payment.v1` | Unspent colored mana, payment instructions and pool transitions |
| `combat-allocation.v1` | Attacker/blocker identity, current P/T, marked damage and assignment thresholds, including anonymous cards |
| `public-state.v1` | Qualified/repeated abilities, generic player resources, day/night and revocation of visible information |
| `stack-priority.v1` | Named stack order, controller/targets, whose response is pending, local response and resolution |
| `trigger-search.v1` | Passing priority hands off to another responder, then required recipient/library choices and the searched card in hand |
| `tapped-resources.v1` | Three tapped lands at every seat, one untapped, all untapped and mixed matching lands |
| `turn-orientation.v1` | Ordinary four-player turn sequence; Follow turn currently exposes insufficient travel space and remains stationary |
| `turn-orientation-crowded.v1` | The same authored turn sequence with the crowded battlefield; stationary fallback and table context |

Keep IDs versioned when changing an authored case's meaning. The factories live
in `Mana.Scenarios` and feed both the lab and checks. Reuse them instead of adding
a second 480-card builder or a different imitation of the same choice flow.

## Capture a still or a transition

The compiled executable accepts a zero-based stage index and actual window size:

```powershell
& 'C:\candidate\ManaTable.exe' --experience-lab stack-priority.v1 --stage 1 --size 1000x740 --capture 'C:\review\opponent-priority.png'
```

`--capture` saves a settled design-surface still and exits after the capture
frames. Starting directly at a later stage does not show how the user reached
it. For causal feedback and motion, use interactive Next or a replay capture:

```powershell
& 'C:\candidate\ManaTable.exe' --experience-lab crowded-counters.v1 --stage 2 --size 1000x740 --capture-replay 'C:\review\crowd-transition'
```

Replay capture starts at stage 0 and advances to the requested final stage.
It saves baseline and source/travel/landing/settled keyframes, their physical
`-window.png` counterparts and a `.frame.json` for each keyframe, copied from the
completed production `PresentationFrame`. The frame records public card values,
display/hit/text geometry and the effective view offset/enabled mode.
`replay-capture.json` records timing, `Turn`/`ActivePlayerId` separately from
`PriorityPlayerId`/`DecisionOwnerId`, plus view offset and limited-space status.
These records tie each screen to its actual state and composed frame; they make
no usability assertion. Keyframe labels are scheduled observation points, not
animation acceptance assertions. `--focus-player 0` opens the local battlefield
focus view; also review the ordinary whole table. Do not combine `--capture`
and `--capture-replay`.

Review both the design surface and actual window output at `1000x740` and
`1540x980`, then use the interactive window. Check normal and larger text,
ordinary and reduced motion, and realistic art alongside fallback surfaces.
Keyframes cannot establish readable motion timing or comfortable pointer use.

For counter and interaction-state review, `card-reading.v1` stage 2 shows a 3/3
creature with two +1/+1 counters, plus lands/support with multiple counter types.
Stage 3 shows the same creature at 6/6 with those same two counters and an ability
chooser whose embedded source face still says 1/1. The preview must use the exact
current public occurrence; the original choice handles remain unchanged. These
authored values demonstrate that current P/T must not be calculated from counters.

```powershell
& 'C:\candidate\ManaTable.exe' --experience-lab card-reading.v1 --stage 2 --size 1000x740 --capture 'C:\review\current-counters.png'
& 'C:\candidate\ManaTable.exe' --experience-lab card-reading.v1 --stage 3 --size 1000x740 --capture 'C:\review\ability-current-source.png'
```

Also advance between those stages interactively and inspect the creature. Review
the on-card stats strip, dice/count marker and its additional-types ellipsis, then
find the full counter names in the reader. In `crowded-counters.v1`, follow the
source spark to the actual counter-marker pulse without losing the current value.
Dense cards use connected thumbnail/name metadata and one combined stats row;
redundant role and hero counts have been removed. These changes are implemented,
but human clarity and comfort have **not been accepted**. The crowded whole-table
layout remains an open design problem.

## Gameplay interaction audit: 21 October 2026

This audit found repeated instructions and controls competing with the current
decision. The table records source changes; candidate verification is recorded
once below. Neither source inspection nor automated checks record human UX
acceptance.

| Finding | Scoped change or remaining work | Source status |
| --- | --- | --- |
| Constant card-reading instructions, activation badges and an empty mana caption repeated information already conveyed by the board | Removed the repeated board hints, per-card activation captions and zero-pool caption; meaningful resources, legal actions and decision consequences remain | Implemented |
| Opening a card creates a separate Play card / Close card control column; the replacement edge tab was easy to miss | Moving that same control over the illustration did not improve the interaction model | Both placement iterations rejected by human review |
| A primary button's permanent accent can look like hover; custom text choices have separate painting paths | The shared Controls helper separates resting importance or selection from hover and pressed feedback across buttons, policies, text choices and phase stops; card hover, selection and availability have distinct treatment | Implemented |
| The allocation recipient's visible Inspect caption lay mostly outside its clickable art | The existing inspect-only target now includes the exact art or painted caption; assignment amounts and commands are unchanged | Implemented |
| Every combat row repeated Back to table without locating that attacker | Removed the row copies; the panel exit and actual assign, remove and recall actions remain | Implemented |
| Text-choice source art looked like other inspectable card art but had no interaction | A currently visible source preview now has an inspect-only target and hover feedback; original option indexes and action handles remain unchanged | Implemented |
| Choice cards repeated SELECT / SELECTED / VIEW ONLY captions alongside their frames and task constraints | Replaced repeated captions with selection marks; the shortened ordered-choice task keeps counts and order, with each selected position still numbered | Implemented |
| Small drags inside an enlarged hand card could be mistaken for a play, while requiring an exit from its full face made deliberate drags awkward | Require deliberate movement, then shrink the held card above the pointer. Permit legal drops inside the former reader area after leaving the original hand slot; Escape or right-click cancels | Accepted for the Adagia hand-play preview, 21 October |
| A narrative panel and duplicate drop lane competed with the dragged card | Use subtle corner marks from the actual legal-drop geometry and light the held card on a legal drop; retain combat aim | Accepted for the Adagia hand-play preview, 21 October |
| A boxed Play land shortcut competed with reading and dragging | Keep the available secondary shortcut as quiet text with hover feedback; clicking the card still reads | Accepted for the Adagia hand-play preview, 21 October |
| The hand cursor also appeared over input-shield panel backgrounds | Shield-only battlefield, recipient and public-outcome panel backgrounds no longer advertise an action | Implemented |
| Error or notice banners could cover the reader's former top action tab | Keep the full original face visible, with authorized actions and effective state beside it | Reworked after the reconstructed reader was rejected; human review pending |
| A single text ability option opened a gallery; the smaller dialog still obscured the game's purpose | Attach engine-reported actions to the actual source occurrence on the table. Keep the board visible, choose the action directly, and show its resulting state transition | Reworked after negative human feedback; review pending |
| A pending ability repeated its source card, source-name row, Details button and stack count while its actual effect was not visible | Show its actual effect, controller, targets and order together; hover source/target references to read their cards, with exact-effect inspection only for overflow and secondary summaries | Reworked after screenshot rejection; human review pending |
| Reconstructed art/rules panels and continuation pages obscured the actual card | Restore the complete original face; show concrete actions together beside it, with wheel scrolling only for rare overflow | Intact reader accepted in the Adagia preview; other source-action contexts remain open |
| Card images appeared only after the player opened them | Preload exposed faces and warm the selected local deck; prioritize the card being read and discard obsolete speculative work | Implemented; human review pending |
| Pass for now flickered during background observations | Keep its input state stable while polling; arming records intent and revalidates the original token after observation | Implemented; human review pending |
| Card gestures vary between the board reader, zone inspection, choices and allocation details | Review these contexts together before changing the common gesture policy; a hand cursor alone does not explain whether a click reads, selects or acts | Open |

Candidate verification: the Release build completed with no warnings or errors;
presentation/headless checks and the card-reading, card-states, allocation and
priority GPU journeys passed. An agent inspected actual `1000x740` cached-art
captures of the bottom tab at rest, hovered and pressed, plus ordered choices,
mana, the allocation caption journey and the priority walkthrough. Local evidence
is under `.tools/render-refactor-integration-20261021`, including
`interaction-audit-source-preview.png`, `interaction-audit-candidate-allocation`
and `interaction-audit-candidate-priority`. Modal exits now measure their label
width, including View battlefield at 130% text. These are mechanical results and
agent visual inspection, **not human UX acceptance**. The subsequent compact
dialog also passed mechanical checks, but the human reviewer could not identify
its purpose or what it asked them to do. That design is **not accepted**; making
the window smaller did not establish a coherent game interaction.

Context belongs in the game UI. Keep the source card as the visual anchor,
present its concrete actions there, and show their consequences through the
reported tap, mana, target or other state changes. Debug fixture explanations
belong in lab chrome, not the decision itself. Internal checks should cover the
entry through the result; a developer snapshot starting halfway through a choice
is not a complete product experience or an implicit task for the reviewer.
Broader gesture consistency remains open.

The inline candidate builds without warnings or errors. Existing presentation,
headless presentation, card-state, hand-placement and action-feedback checks
pass. The input journey starts at priority, opens the source's abilities and
chooses its original scoped option without a separate confirmation. Its authored
continuation shows the tapped Elf and one green mana; this is not a Forge rules
simulation. GPU captures under `inline-actions-r3-*` retain the actual source and
remove the false stack copy. These checks establish input and rendering behavior,
not human acceptance of the experience.

The edge tab was subsequently found too easy to miss. That rejected candidate put
the entry over the selected card's illustration, then replaces it with the actual
engine-reported ability cost/effect when the complete options fit there. Longer
choices keep the adjacent layout. Missing-art faces reserve that same action
space above their rules; names and current stats remain outside it. This change
was rejected by human review: it put the same generic control over the artwork
without designing a better interaction.
The Release build and existing presentation, headless presentation, card-reading
and action-feedback checks pass. Cached-art captures under `on-card-actions-*`
show the entry at rest, hovered and pressed, and the ability over Llanowar Elves'
illustration. These are implementation checks and agent inspection.

## Card interaction decision after the rejected placement changes

The design question is what selecting a card lets a player understand and do.
Moving an Abilities button changes neither its meaning nor the unnecessary
navigation it adds. The proposed interaction is:

| Player intent | Visible behavior |
| --- | --- |
| Read or select a card | Promote the exact current occurrence into a stable, readable card. Keep the illustration clear; show current stats and counters with the card. Reading alone must not pay a cost or begin an activation. |
| Use a card | Show concrete engine-reported cost/effect actions beside its complete face. One ability gives one action; multiple abilities or casting alternatives use the same structure. Passive text remains text. No generic Abilities step. |
| Complete an action | Keep the chosen source identifiable while the engine requests modes, targets or payment in its actual order. Highlight legal battlefield targets and relevant resources in place. A short current task can accompany those objects. |
| Back out | Offer cancellation only where the engine permits it. Preserve already-committed costs; do not imply a universal undo. Before commitment, selection and inspection leave game state unchanged. |
| Understand the result | Return attention to the affected card, target or resource. Show the actual tap, movement, damage, counter or mana change; retain the source relationship through the transition. |

The printed face remains intact. A rectangle at a percentage of a card image is
not a mapping from its printed rules to a live action. The engine supplies action
identity and presentation data for explicit cost/effect controls beside the face;
unrelated printed text must not appear clickable.
Availability and unavailable reasons must be engine-reported, never inferred
from Oracle prose. Unknown availability must remain unknown.

The audit found a data boundary preventing an honest direct presentation. The
auto-pass `PriorityAbilities` list excludes mana abilities and is not a complete
catalog of card actions (`AvailableActions.scanAll`, `PriorityAbilityPass`).
Concrete play choices are projected later by `MatchSession.chooseAbility`.
Selecting a card needs a noncommitting, prompt-scoped projection of its real
actions before a separate explicit action can invoke one. Both priority and
mana-payment contexts need this contract, with stale-source validation and the
viewer's existing visibility limits. The new candidate implements that optional
source-action boundary and presents it beside the selected card's complete face. Its
engine-owned handles stay separate from Auto-pass policies.

This follows the useful separation described by Wizards' rules/client teams:
the engine supplies finalized actions and decision constraints, while the client
chooses how to present each interaction. See [On Whiteboards, Naps, and Living
Breakthrough](https://magic.wizards.com/en/news/mtg-arena/on-whiteboards-naps-and-living-breakthrough).

The rejected Elf fixture was misleading: it forced a one-option `playAbility`
choice even though the adapter normally returns that sole playable ability
immediately unless it explicitly requires a prompt (`MatchSession`'s
`getAbilityToPlay` dispatch). Its authored tap/green-mana continuation and the
on-card rectangle checks do not demonstrate a coherent real-game experience.
The corrected Elf case invokes its concrete source action directly; unsupported
hand cards in the reading case no longer advertise Cast/Play. Authored lab results
remain distinct from actual Forge outcomes.

The candidate review covers the same grammar across a simple mana source and a
real multi-ability source with distinct costs and effects, including a targeted
action: select, read the action, choose it, target, back out where permitted,
retry, and observe the authoritative result. Include an unavailable state,
graveyard casting and a crowded source location. Use actual engine continuations
for commitment and cancellation; keep visual review separate from command
assertions. The existing fake second-option labels and generic scripted result
are insufficient. No additional CI suite is introduced for this review.

The current candidate keeps the complete original card image at 410x574. Concrete
actions and effective P/T, damage and typed counters sit alongside it without
reconstructing its illustration or rules. Actions have no previous/next pages;
rare overflow uses wheel scrolling. The intact reader and hand-play direction were
accepted for the Adagia preview above; other action contexts remain open. Source reads are coalesced and
bound to the current source/decision/revision. Explicit selection, cost/target
continuations and cancellation keep their engine authority. Actual target-input
semantics prevent a mixed card/player prompt from being labeled Choose a player,
and keep the permitted Cancel available.

The earlier reconstructed reader's agent GPU review used genuine art at `1000x740`. Evidence under
`source-actions-review-harness/elf-1000-r2` and `ballista-1000-r2` records the full
authored physical-pointer journeys, state/frame JSON and candidate assembly
hash. The single source shows tap and green mana; the multi-ability source covers
cancel, retry, card/player aiming, paid cost, stack, another responder and the
authored result. These are observed rendering/input behaviors. Human acceptance
is still open.

The final native build completes with no warnings. Focused Java 17/21 checks and
the real Forge/native walkthrough pass: querying current actions does not change
the pending decision, and selecting the concrete action plays a land and casts a
commander. The existing hand-placement walkthrough also passes with a valid empty
source-action list, preserving Gaea's Touch's placement permission, and records a
graveyard reader with its concrete flashback cost and effect. These checks prove
the exercised protocol and interaction paths, not human clarity or every card's
rules. Evidence is in `source-actions-final-real-engine`,
`source-actions-final-hand-placement` and `source-actions-validation.json` under
the same local integration artifact directory.

Later screenshot feedback rejected the pending-stack presentation: the source
card, repeated source name, Details button and Stack count competed while the
actual pending effect was absent. The current iteration uses one combined
surface for each real stack item. Its main row shows the reported effect text,
a quiet source thumbnail, controller and targets with arrows; subsequent items
keep their exact queue order. Source and target references retain genuine
engine-permitted stack selection. Long effects remain available
in inspection. Payment and recipient source context retain their separate paths.
This records the implementation and rejection evidence; human acceptance of the
new stack presentation remains open.

The native build and the existing presentation and priority-flow checks pass.
The latter keeps exact order, read-only inspection and the scoped pass → required
recipient → library search journey, and now checks the effect text before
inspection rather than requiring the redundant Stack button. GPU review uses
`pending-effect-final-priority-gpu` at `1000x740` with 130% text and the same
Ballista input journey in `pending-effect-final-ballista-review`. The effect
surface fits its measured content, keeps the real source on the battlefield and
shows the reported target; a pending effect is not called resolved. These
artifacts remain agent review, not human acceptance.

Follow-up human feedback found the combined effect clearer, but called `You can
respond` awkward after initiating your own action and found both connection
directions hidden. The band now reports `Your priority` or the named holder.
A gold arrow connects the current public source to the effect; red arrows leave
the effect for its reported targets. Dedicated ports route around the full
panel/header footprint. Agent review includes the nearby Bears target above the
header (`priority-connections-near-card.png`) and the existing player-target
journey (`priority-connections-player-review`), alongside the existing priority
and presentation checks. Arrow counts are not evidence of legibility, and human
acceptance of these changes is still open.

Further feedback rejected hover fill on the whole effect box and crossing
connections. The box now has no hit or hover state. Its source art/name and each
target name are card references: hovering one highlights the actual battlefield
face when present and shows a full read-only card with current stats and counters beside the
panel. The preview stays in place, shields input beneath it and has no actions;
the canonical card and its input region do not move. Player references highlight
the actual portrait. Auto pauses during card-reference reading. Overflow and
secondary-effect summaries retain exact-item inspection only.

Same-side connection ports now follow the endpoints' vertical order. A nearby
card gets a feasible edge port while preserving that order, correcting the Bears
case without relaxing the panel clearance. Current agent capture evidence is
under `card-reference-final-bears-review` and `card-reference-final-player-review`.
Both physical-pointer GPU journeys complete, including source and target hovers,
the unchanged pending effect, priority handoff and the authored result. An agent
inspected the actual body/source/card-target/player-target captures. The native
build and existing presentation/priority checks pass; these mechanical results
do not establish visual clarity. Human acceptance remains open.

## Existing regression walkthrough

Use one `1000x740` interactive window for the short review: `card-reading.v1`
stages 0 and 3, `ordered-choice.v1`, `stack-priority.v1` stage 2, then
`combat-allocation.v1`. Hover, click, deselect and close each surface; also click
the allocation Inspect caption itself. `trigger-search.v1` stage 2 checks that
the actual consequence and named recipients survive the removal of repeated
instructions. Review graveyard/exile inspection in the existing hand-placement
journey or a real game; the lab's reading case does not demonstrate flashback.
Keep current stats, counters, nonempty mana, costs, choice constraints and pending
effect information throughout this cleanup.

## Human acceptance

Before marking an experience change ready, inspect actual screens and transitions
and perform the relevant gestures yourself. Ask a reviewer who did not implement
the change to explain what is happening without a developer narration:

Agent inspection of actual captures can identify visual problems and guide
iterations. It cannot stand in for a human playtest or record human acceptance.

- Who can act now, and which control will do what? Passing priority must not
  imply that a trigger has already resolved or that a required choice is skipped.
- Which source caused this change, what changed, and which occurrences were
  affected? In the crowded case, follow Toph to the animated land, then Felidar
  Retreat to its recipients. Find an unrelated card and inspect it too.
- Can the reviewer find the current stats, counters, abilities and unspent mana
  without opening unrelated panels? Are focus/hover, selection, legal action,
  ownership and causal highlighting distinguishable?
- Can they read the whole decision, switch adjacent hand cards, select duplicate
  names, order choices and assign damage without the reader blocking the next
  control? Try the small physical window and larger text.
- Does information disappear when its permission is revoked? An anonymous public
  permanent may show current characteristics; a later hidden hand must not retain
  its old face, label, artwork, interaction or source link.

The required trust case is `trigger-search.v1`: pass the first priority window,
observe the other responder, choose the recipient when that choice becomes local,
then choose an actual library card and verify it appears in hand. Review the
same handoff in a real Forge game; a scripted continuation proves neither trigger
rules nor actual library searching.

In a real game with an available instant/activation, review **Pass for now** on
an opponent's empty-stack priority. Quiet windows may pass, but a new action,
turn or required choice must return control. Activate a mana source, respond to
a spell, and try Hold/Take control and inspection. Hover and arm it during a
background poll: its appearance should remain steady and passing must wait for
fresh-state validation. The feature retains one
engine-issued token, never silently adopts a new one, never consumes search or
payment choices, and is not a persistent F6/end-turn setting. Existing Auto has
its separate conservative availability permission. A command already submitted
before cancellation must finish reconciliation before a new command can run.

Record the exact binary/source revision, scenario/stages, viewport, art source,
text/motion settings, captures and manual actions. Write what the reviewer could
or could not identify, concrete clipping/overlap or unexpected motion, and the
remaining live-game steps. Distinguish **not reviewed** from **reviewed with
issues** and **accepted by the human reviewer**. Passing automation alone cannot
fill the last category.

See [Testing](Mana-Table-Testing.md) for command/state regressions and CI ownership,
and [Architecture](Mana-Table-Architecture.md#native-client-boundaries) for the
shared composition/input boundary. This workflow documents the review required;
it makes no claim that current visual quality has completed that review.

## Experimental turn-orientation comparison

The current source has a lab-only **Follow turn** toggle and shared drawing/input
view boundary described in
[Architecture](Mana-Table-Architecture.md#experimental-multiplayer-turn-orientation).
The current ordinary layout cannot safely accommodate the requested shift around
fixed controls, and the crowded layout uses stationary fallback too. **Neither
case currently demonstrates meaningful camera movement.** The lab is a diagnostic
for this constraint. A stable layout with reserved travel space is needed before
the intended human comparison, which has **not been reviewed or accepted**.
Production has no follow setting or changed default. The implemented boundary
permits battlefield translation with fixed zoom, seat orientation and anchored
hand/player/zone/decision controls; response ownership alone cannot request it.

Capture the same candidate stationary and with follow requests enabled to review
the current limitation:

```powershell
& 'C:\candidate\ManaTable.exe' --experience-lab turn-orientation.v1 --size 1000x740 --capture-replay 'C:\review\turn-stationary'
& 'C:\candidate\ManaTable.exe' --experience-lab turn-orientation.v1 --follow-turn --size 1000x740 --capture-replay 'C:\review\turn-follow'
```

Repeat with `turn-orientation-crowded.v1` and separate output directories. Omit
`--capture-replay` for manual interaction. **Next** advances the authored state;
**Previous** and **Reset** replay through the selected stage in a fresh scope.
**Scenarios** opens the paged gallery. The header's **Whole table** restores the
stationary view and turns following off; **Follow turn** explicitly enables
requests again for a subsequent eligible boundary. **Follow: limited space**
explains the guarded ordinary view; **Follow: full table** identifies the crowded
fallback. An enabled toggle does not mean movement occurred. These controls send
no engine commands.

| Battlefield | Stationary emphasis | Follow requests enabled: current finding |
| --- | --- | --- |
| Ordinary Commander table | Play the complete journey | Stationary: requested path overlaps fixed controls |
| Very crowded table | Play the complete journey | Stationary: dense-table fallback |

Both authored journeys include a turn handoff, an off-turn response, combat with
two defenders, a required cross-seat choice, quiet priority and an extra turn for
the same owner. They do not simulate those Magic rules. During manual review,
open/close a card reader and the focused battlefield workspace, and hold or move
the pointer across a handoff. Interrupted or suppressed movement must not catch up
after the interaction. Review reduced motion and the crowded case's stationary
fallback. Reconnect and elimination need separate live-game review; these cases
do not cover them.

Once a layout admits useful movement, compare the same journeys and observe
whether people notice the relevant seat, distinguish whose turn it is
from who can respond, retain their sense of where everyone sits, and reach their
intended cards without chasing them. Record any disrupted reading, hidden
combat/target context or surprising movement. Use realistic art and the actual
small window as well as the larger view. A preference for stationary emphasis is
a useful outcome; keeping camera movement is not the goal of the comparison.

Mechanical checks can protect transform/hit alignment, fixed-control bounds,
scope, privacy and cancellation of movement. They cannot accept comfort, clarity
or orientation. Agent inspection can surface concerns; acceptance still requires
people playing through the comparison. The whole-table crowded layout remains
an open design problem regardless of the camera experiment's outcome.

## Draw-trigger workload and action announcements

The reported game had 71 pending entries from drawing, with Skulker and Toothy
receiving counters while Pir changed their actual increments. The player intent
is to let the currently known work proceed without repeatedly passing, while
still seeing what each source does and keeping the ability to intervene.

[Magic Online's gameplay guide](https://www.mtgo.com/getting-started/getting-started-tips-tricks)
documents yielding from an ability on the stack and removing yields with a
single control. We adapt the ability-attached context and explicit interruption,
with consent limited to the current exact queue. Its persistent yields and
automatic optional answers do not describe this feature. The supplied MTGA
gameplay establishes source-art ability faces, readable hover and on-card
results; it does not establish a four-player source-pile arrangement.
[Arena's December 2020 developer article](https://magic.wizards.com/en/news/mtg-arena/mtg-arena-state-game-december-2020-12-07)
also distinguishes tabletop shortcuts from the digital engine's execution of
every trigger. That historical account is not evidence of current Arena timing
or a reason to import its token limit.

Our adaptation groups pending work by exact physical source and effect/target
identity, including interleaved entries, while NEXT follows the real stack.
Hover reads the exact member; opening a pile exposes separate references with
their actual positions. Resolve these captures the current queue. Each real
settlement remains separately presented, and Take control, a new action or a
required choice ends the continuation. Pending counts never predict counters.

PR #35's separate pacing feedback exposed an ownership gap: local Auto waited
for visual beats while the bot host could keep advancing. Source announcements
must survive another observation, and a new response must take attention ahead
of older repeated-trigger notices. Announcement history has no command authority;
current choices and current card visibility always govern interaction.

Review the entire 71-entry journey at 1000×740 and 1540×980 with artwork, including
source inspection, a deep member, a settled Pir-modified counter change, Take
control, an opposing response and a required choice. Also review ordinary
casts/activations through the paced host. The authored lab checkpoints establish
presentation relationships; real Java tests supply independent rules evidence.
Automated safety and agent visual review do not supply human approval. Human
review of this new source iteration remains pending.

## Land identity after the artwork crop: 27 October 2026

**Candidate `0a0ec269955bf89a0dea26dc9906b4f79818bd15`: human review found
issues.** The previous narrow land strips discarded most of the illustration.
Changing those strips into 4:3 landscape illustration boxes did not solve the
player's intent: the player said the new faces already looked tapped and wanted
them to feel like cards. The wider crop is rejected. Its geometry checks and
passing release scenarios establish no human acceptance of that presentation.

The supplied MTGA screenshots show recognizable framed card objects, upright
untapped faces, physical quarter turns for tapped cards, matching lands in
offset piles, and a full original printing when inspected. Those observations
support identity, orientation and grouping. They do not establish that copying
Arena's cropped battlefield illustration shape alone will work at four-player
scale. Our adaptation restores the complete land printing in its portrait card
proportion, including its own frame, rather than substituting another art crop.
The existing square turning reservation accommodates the same face upright and
sideways without moving its neighbors. The original card face remains the
source for inspection and later movement.

The journey is to recognize and read a particular land, distinguish it from its
tapped neighbors, and use only its currently offered mana action. The source is
the exact land occurrence or matching-state pile on that player's field; the
reading target is that card, and a mana action's target is the current payment.
Hover reveals the full identity and clicking opens the existing full-card
reader without committing. A current source action uses the existing scoped
command; only the engine's accepted tap changes the card's orientation. Counts,
state badges, action lighting and mana-source outlines stay attached to that
same occurrence. No separate art tile, tap-shaped default face or extra control
is introduced.

**Replacement source candidate: human review pending.** Review actual artwork
at 1000x740 and 1540x980 in the whole table and focused battlefield: one untapped
land, the exact same card tapped, all three lands tapped, and matching mixed-state
piles. Check that the printing's frame remains visible, upright and tapped faces
are distinguishable relative to their seat, exact pile counts survive, and hover
reading and current mana actions still reach the intended occurrence. Also check
the source outlines and symbols during payment; they must not replace the card
or cover its visible frame. Agent captures and geometry checks do not settle
whether the result feels like a card to the player.

## One physical card grammar across the battlefield: 27 October 2026

**Candidate `3fcf853`: human review found issues.** The preceding land fix was
limited to resources. The player then supplied Sol Ring as a cropped art tile
with a separate black name box and another tiny sideways card, asking whether
only lands had changed. Restoring a land's printing did not resolve the same
identity problem across other permanents. That candidate is not an accepted
battlefield presentation.

The player's supplied MTGA sequences show card frames, printed name lines and
recognizable illustrations retained together, matching-state copies offset in
piles, tapped objects physically turned, and a complete original printing when
read. The inspection of Ajani's Pridemate also places live counters and gained
abilities beside that same card. We adapt that continuity across every
battlefield role. Arena's cropped combat faces are not evidence that an isolated
art crop with a replacement label will work on our shared four-player table.
This change does not establish that dense fields are readable merely because
all their objects retain the correct proportions.

The player intent is to recognize an actual permanent, distinguish its current
state, read it and then deliberately use a currently offered action. The source
is the exact disclosed battlefield occurrence or matching-state pile; reading
targets that card, while playing an ability targets only the engine's current
cost or recipient choices. The settled face, seat-facing turn, tap animation,
hover and full reader keep the same printed card. Hover exposes a complete name;
clicking reads without committing. An accepted engine transition supplies the
tap, counters, damage or current P/T. These live values remain visible without
another black name strip over the printing. Choice highlights, matching-copy
counts, mana outlines and exposed attachment edges remain attached to the same
occurrences, with existing scoped commands and hidden-information rules intact.

**Replacement source candidate: human review pending.** Review Sol Ring,
creatures, enchantments, lands and an attached Aura or Equipment with actual art
at 1000x740 and 1540x980, across the whole table and focused field. Compare an
untapped card and that exact occurrence tapped, a creature with changed P/T and
counters, an actionable source, repeated matching-state copies and an attached
card with its own tap state. Read and close each without committing; return
between views without replacing the object. Inspect frame, printed identity,
state overlays, exposed attachment access and the current action/result together.
Automation and agent captures supply geometry and interaction evidence; they do
not approve the player's ability to recognize or understand these cards.

## Available mana and maximum X (source candidate)

The player asked to understand the maximum mana they could spend, especially
when choosing X. Wizards' [Arena rules-engine developer account](https://magic.wizards.com/en/news/mtg-arena/on-whiteboards-naps-and-living-breakthrough)
describes the GRE supplying legal bounds before a player chooses X. It does not
establish an affordable maximum or a particular visual arrangement. Wizards'
[Brothers' War Arena update](https://magic.wizards.com/en/news/mtg-arena/mtg-arena-state-game-the-brothers-war)
also describes pausing the auto-tapper on colored-investment cards so the player
can review planned mana before committing. Those are observed decision timing
references. Our spatial adaptation is an inference: place read-only available
mana and estimated max X immediately above the existing X field, and the total
beside an existing cost/payment bill. No extra panel or activation control is
introduced.

The intent is to budget a cast or activation before committing. The source is
the currently disclosed card and its frozen funding context; the target is its
current numeric announcement or payment. Reading the summary sends no command.
The player keeps the existing click/type or +/- gesture, then confirms X. Forge
continues through its normal costs and payment; the later accepted observation
shows actual spending. Fixed colors, floating mana and repeated X symbols inform
the estimate. It can omit conditional sources or cost adjustments, so `+` marks
an incomplete total and nominal X is explicitly estimated. The value typed by
the player remains intact when a resource refresh lowers the estimate.

**Human review pending.** Review the exact PR candidate's Hydroid Krasis X prompt
at 1000x740 and 1540x980 with 130% text and reduced motion, then compare regular
cost-preview and payment totals. Check the distinction between total mana and
max X, the meaning of `+`, fixed colors and repeated X, and returning to the
battlefield without committing. Agent-inspected native captures and automated
input/refresh checks establish fit and behavior; they do not establish that
players understand the estimate or certify all possible mana combinations.

## Skipping a held spell in Auto (source candidate)

The player reported repeated stops while holding March of Swirling Mist in
0.2.516, with Auto enabled and no phase stops. The existing preference list
accepted activated abilities but classified spells as unskippable other actions.
The [MTGO gameplay guide](https://www.mtgo.com/getting-started/getting-started-tips-tricks)
distinguishes ordinary response-aware passing, yielding through a turn, and an
explicit source/effect preference with a way to remove it. Its documented
right-click stack-ability menu is not evidence of a held-card skip feature.
Our extension of that bounded, reversible intent to an individual held card is
an adaptation, using the existing portrait-adjacent collapsed Auto list and
full-card reader rather than adding persistent rows over the battlefield.

The intent is to stop repeated availability prompts for one held card while
retaining manual casting. The source is the current engine-owned stop for that
physical card and zone. Open Auto / Stops, read March, then choose Skip this card.
The preference change preserves priority and spends nothing; the acknowledged
row shows skipping until the next own turn. Stop for this play reverses it.
Casting alternatives share this copy's preference, while another copy, other
unskipped plays, Hold, Full control, phase stops and required choices retain their
existing behavior. Ordinary casting still enters the engine's X and cost choices.

**Human review pending.** Review the exact PR candidate's March list entry,
reader, Skip, acknowledgement, manual cast, restore and expiry. Real API games
and native pointer checks verify scope and command behavior; they do not approve
discoverability or establish that every Auto interruption is unwanted.

## Moving auxiliary zones off every play mat (source candidate)

The player's 0.2.516 Lathiel screenshot shows a Command 0 label competing with
cards in play, plus library, graveyard and exile occupying the same cloth.
**Human review: issues.** The previous station implementation moved only the
local row onto wood and explicitly tested opponent stations inside their mats.
The requested boundary applies to every seat.

The earlier [Shuffle Up & Play 94](https://www.youtube.com/watch?v=qZZgj9je0BA)
storyboard review in this guide records controller-facing mats and deck/piles
on a flank. That supplies the physical grouping reference. Moving our auxiliary
zones onto surrounding wood is the adaptation requested here; those sampled
views do not establish a six-seat pixel layout or validate our controls.

The intent is to read a battlefield without its other zones competing for the
same material, then inspect a distinct zone. The source is the exact player's
command card or library/graveyard/exile pile, and the target is its existing
inspection route. Clicking its face or upright caption opens the same reader
or collection; an offered cast action remains a separate engine-authorized
gesture. Reading sends no game command. Camera movement carries that player's
mat and zones together; counts, hidden faces and both partners retain their
actual ownership. There are no new navigation controls.

The replacement keeps auxiliary faces, captions and counts on wood in every
two- through six-player arrangement. Side stations use columns with captions
above the piles; far rows put their captions beside the field-facing edge.
Battlefield lanes retain room for the local portrait and phase controls.
The larger table frames its actual painted perimeter, with near identities
beside the local hand and tighter overlapping far held backs at unchanged size.
Full held-card counts, mana quantities and complete owner readouts remain
separate in the measured geometry. Dense-field readability still needs review.
Seat focus frames the complete setup when it can enlarge it clear of the fixed
HUD; a longer zone row falls back to enlarging the battlefield in the same
workspace. Overview and panning retain access to the adjacent zones. The combat
group workspace also reserves current zone captions and faces before placement.

**Replacement human review pending.** Review the exact PR candidate at 1000x740
and 1540x980, with a real held hand, both partners, nonempty public piles and a
commander already on the battlefield. Check every seat, enlarged text, player
focus, Home, pile captions, full readers, masked exile and the actual offered
cast route. Automated physical ownership and pointer checks, plus agent-inspected
native captures, establish placement and reachability rather than human acceptance.
