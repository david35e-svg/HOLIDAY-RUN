# Status

## Working
- Full loop: menu, run, pause, results, restart. Hebrew interface.
- Three lanes, jump, slide, fast fall. Swipe and keyboard (new Input System).
- Obstacles from 20 hand-written patterns, spaced by reaction time (`CourseGenerator`).
- Pooled street, obstacles, coins and power-ups.
- Shield, magnet, speed boost and score multiplier.
- Coins and best score saved to a JSON file with a backup copy.
- EditMode tests, including an automatic player that must survive 4-minute runs.

## Temporary
- Everything visual is simple shapes made by `HolidayRunPrototypeBuilder`.
- Sound effects are generated tones. There is no music.
- `GameUI` is built from code.

## Data types that nothing uses yet
Characters, missions, worlds, world unlocking, power-up definitions, ads / purchases / leaderboard interfaces.

## Not started
- Android and iOS builds, testing on a real phone.
- Real models and animation, moving obstacles, missions, shop, more holidays.
- Firebase SDK. `.firebaserc` names the project; nothing is deployed or connected.

## Automatic check of a build
`Builds/Windows/HolidayRun.exe -demo FOLDER` (development builds) plays by itself and saves screenshots to FOLDER.
