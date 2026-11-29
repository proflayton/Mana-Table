# PR 160: mill card travel

Source: d565f8a9422e429d34a6e0d9bbf011690cf83fc3.

Actual full-window GPU captures of an authored six-card result burst (three at
the local seat and three at the opposite seat), through the production window,
card-art cache and renderer. These are not mockups or real rules replays.

- `1000x740.png` and `1540x980.png`: normal motion, around 450 ms after the
  committed public library-to-graveyard results.
- `reduced-motion-1000x740.png`: same candidate with stationary destination
  emphasis instead of flight.

All five distinct card images loaded; text scale 130%; fresh isolated profiles;
hidden/disabled GPU window; synthetic devices. Agent inspected actual before,
travel and settled frames. Human review of appearance and timing remains pending.

The native test driver is `--capture-mill-animation`; local result JSON records
actual elapsed time, current public cards and both physical pile endpoints.
