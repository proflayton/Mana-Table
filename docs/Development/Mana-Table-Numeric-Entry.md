# Typed gameplay amounts

Reference: the player's 29 November 2026 Mana Table screenshot shows Lathiel
assigning 379 counters among Celestial Unicorn, Envoy of the Ancestors and
Splendor Mare, with 363 assigned and 16 remaining. The old amount click opened a
separate recipient inspector, hiding the other recipients and total. Mana
Table's existing [number/X choice](../../mana-native/Mana.Game/TableApplication.DecisionGallery.cs)
already exposes a click-to-type value. We adapt that existing game gesture to
each recipient's amount. This is our adaptation of the supplied gameplay and
current number prompt; it is not a claim about Arena's numeric-entry behavior.

The player intent is to assign a large exact quantity without repeated clicks.
The source is the current engine-owned allocation; the target is an original
recipient slot in that same scoped prompt. Clicking its amount selects the
current digits in place. Typing updates that row's draft and the running total.
The other recipients, source and assignment total stay visible.

Enter finishes that field; Tab and Shift+Tab move to the next or previous
recipient, opening its page when necessary. Escape restores the amount from
before that edit and leaves the required prompt open. Clicking another control
keeps a valid edit; an invalid abandoned field restores its previous amount.
The full distribution is submitted only through Confirm assignment. Recipient
limits, total assignment and combat blocker thresholds retain engine authority.

Counter, damage and other allocations share this editor. Number/X prompts use
the same selection, paste and cursor behavior, with Enter confirming that one
number. A current engine range can allow signed values. Invalid or overflowing
text cannot submit; it is never silently clamped, truncated or interpreted by
discarding characters from a malformed paste. No game command is sent per digit.

Current prompt identity and numeric constraints own the draft. A coherent
unchanged observation retains editing; a replacement scope or changed range
revokes it. Inspection, page changes and checking the battlefield remain local.

The review fixture reproduces the three-recipient 379-counter scene at 1000×740
and 1540×980, normal and 130% text, with actual card art. Pointer/text checks also
exercise seven-recipient paging, invalid values, stale prompts, combat thresholds
and NumberPayload choices. These authored projections do not simulate rules.
Human acceptance remains pending for the exact candidate.
