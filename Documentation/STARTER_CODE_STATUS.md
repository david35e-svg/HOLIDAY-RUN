# Starter Code Status

## Added to the repository
- Game state enum and central GameManager.
- CharacterController-based three-lane runner with keyboard and touch swipe input.
- Third-person follow camera.
- Basic modular track segment spawner.
- Distance/coin score service.
- Coin trigger and obstacle trigger.
- Local JSON save data using PlayerPrefs.
- ScriptableObject definitions for worlds and characters.
- Power-up definitions and timed power-up state controller.
- Basic audio service.
- Scene, prefab and test setup notes.

## Not yet implemented or verified
- Unity-generated project metadata, scenes, prefabs and build profiles.
- Actual character models, animations, environments, VFX, music and SFX.
- Full UI, Hebrew RTL layout, menus and HUD.
- Obstacle pattern generator with solvability validation.
- Object pooling (the current track spawner is a simple prototype and destroys old segments).
- Full power-up effects (magnet collection, shield collision handling, speed integration and score multiplier integration).
- Missions, economy, character unlocks and shop.
- Firebase SDK integration, authentication, cloud save and leaderboards.
- Ads and in-app purchases.
- Automated EditMode/PlayMode tests and physical-device profiling.

This is an initial engineering scaffold, not a release-ready game. Validate and extend it in the selected Unity LTS Editor.


## Editor automation added
- Unity Editor menu command: HOLIDAY RUN → Build Playable Prototype Scene.
- Generates a greybox scene and track prefab inside the Unity Editor after the repository assets are imported.
- The generated scene must still be tested in the selected Unity Editor version and on a physical device.
