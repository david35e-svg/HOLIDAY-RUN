# QA Plan

## Gameplay
- Lane changes work from each lane and at increasing speeds.
- Jump and slide are responsive and cannot enter invalid states.
- Collision outcomes respect obstacle type and active power-ups.
- Track generation never produces a pattern without a survivable route.
- Collectibles are counted once only.
- Power-ups start, expire and clean up correctly.

## Persistence
- Progress survives app restart.
- Save migration works from the previous supported version.
- Corrupt save falls back safely without crashing.
- Offline play does not depend on network initialization.

## UI and localization
- Hebrew strings render correctly with RTL.
- Mixed Hebrew, numerals and Latin strings are visually checked.
- UI scales across target aspect ratios and safe areas.
- Touch targets are usable on small screens.

## Platform and lifecycle
- Backgrounding and incoming calls pause safely.
- Resume does not duplicate input or audio.
- Low-memory and device sleep behaviour is checked.
- Android install, update and uninstall flows are tested.

## Monetization and privacy
- Rewarded ad grants a reward at most once per verified completion callback.
- Failed or cancelled ads do not grant rewards.
- Purchase flow requires platform confirmation.
- Restore purchases is tested where applicable.
- Child-directed audience, consent, privacy and ad SDK settings are reviewed.

## Release gate
No known blocker/critical defects; stable gameplay loop; valid local save; no impossible obstacle pattern; acceptable performance on the agreed device matrix; privacy and store compliance reviewed.
