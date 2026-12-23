# Technical Architecture

## Principles
- Modular systems with clear responsibilities.
- Data-driven holiday worlds and content definitions.
- Offline-first gameplay.
- Separate gameplay, presentation, persistence and platform integrations.
- Avoid premature backend dependencies.
- Use object pooling for frequently spawned objects.

## Proposed Unity systems
| System | Responsibility |
|---|---|
| GameStateController | Menu, countdown, playing, paused and results states |
| PlayerController | Coordinates player movement and actions |
| SwipeInputReader | Converts touch gestures to commands |
| LaneMovement | Moves player between three lane positions |
| JumpSlideController | Jump and slide states |
| FollowCamera | Third-person camera follow |
| TrackSegmentSpawner | Spawns and recycles track segments |
| ObstacleSpawner | Selects valid obstacle patterns |
| CollectibleService | Coins and holiday collectibles |
| PowerUpController | Timed power-up activation and expiration |
| ScoreService | Distance, score and personal best |
| MissionService | Mission progress and completion |
| LocalSaveService | Versioned local save and migration |
| AudioService | Music and sound effects |

## Suggested Assets layout
Assets/_Project/
- Art/Characters, Environments, Props, Materials, Textures, VFX
- Audio/Music, SFX, Voice
- Animations
- Prefabs/Characters, Track, Obstacles, Collectibles, PowerUps, UI
- Scenes/Bootstrap, MainMenu, Gameplay
- Scripts/Core, Player, Input, Camera, Track, World, Obstacles, Collectibles, PowerUps, Characters, Missions, Economy, Save, Audio, UI, Platform, Utilities
- ScriptableObjects/Worlds, Characters, Obstacles, Missions, PowerUps
- UI/Menus, HUD, Icons, Fonts
- Tests/EditMode, PlayMode
Assets/ThirdParty/
Documentation/

## Game state flow
MainMenu -> CharacterSelection -> WorldSelection -> Countdown -> Playing -> Paused/Playing -> Results -> MainMenu

One state owner coordinates transitions. UI screens must not independently mutate global gameplay state.

## Track generation
- Compose the course from reusable segments.
- Keep a limited active window ahead of and behind the player.
- Recycle segments, obstacles and collectibles.
- Select obstacle patterns from authored, tested patterns.
- Validate that every pattern has at least one survivable route.
- Increase difficulty gradually with bounded parameters.

## Data-driven content
Use ScriptableObjects for world, character, obstacle, collectible, mission and power-up definitions. World-specific content should be data, not duplicated gameplay code.

## Persistence
Local save is authoritative for the offline MVP. Include a schema version, migration, safe save checkpoints and recovery from corrupt data. Never store secrets or payment credentials in save data.

## Firebase boundary
Gameplay must not require Firebase initialization or connectivity. Future Firebase adapters can provide authentication, cloud profile sync and leaderboard access. Local play must continue when cloud services are unavailable.

## Performance
Profile on real devices; use object pooling; size and compress textures appropriately; limit transparent overdraw and expensive real-time lights. Target 60 FPS on capable devices with a configurable lower frame-rate option.
