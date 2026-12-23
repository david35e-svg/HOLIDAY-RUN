# Unity Setup — First Local Project

## Important
The repository currently contains the product documentation and a starter source-code scaffold. It is not yet a complete Unity-generated project: the Unity Editor must create the project metadata, package manifest, scenes, prefabs and platform settings.

## Create the Unity project
1. Install Unity Hub.
2. In Unity Hub, install a supported Unity LTS Editor.
3. Include Android Build Support, Android SDK & NDK Tools, and OpenJDK if Android is the first target.
4. Create a new 3D (Core) project named HOLIDAY-RUN in a local folder such as C:/HOLIDAY-RUN.
5. Close the Unity Editor after the initial project opens successfully.
6. Clone this repository into a separate temporary folder, or download the repository ZIP.
7. Copy the repository's Assets/_Project folder into the Unity project's Assets folder. Keep any Unity-generated files already in the project.
8. Reopen the project and wait for script compilation.
9. In Project Settings > Player > Active Input Handling, choose Both temporarily so the starter touch + keyboard input script works with the legacy Input API. Restart the Editor if prompted.
10. Open the Console and resolve all compile errors before building scenes.

## Generate a playable prototype scene automatically
After the project compiles, use the Unity menu **HOLIDAY RUN → Build Playable Prototype Scene**. The editor tool creates a basic test scene, a reusable 30m track prefab, player, follow camera, score and a few demo pickups/obstacles. Press Play to test keyboard controls; on a touch device, test swipe controls. This is greybox prototype content, not final art or release-ready gameplay.

## Initial scene wiring (manual alternative)
Create a Gameplay scene and add:
- An empty GameObject named GameManager with GameManager component.
- A Player capsule with CharacterController and PlayerRunnerController.
- A Camera with FollowCamera; assign the Player transform as Target.
- A TrackSpawner object; assign the Player and at least one TrackSegment prefab.
- A RunScore object; assign the Player.
- Add a floor/track collider and test obstacles/coins with trigger colliders.

For the first test, use simple Unity primitives. Configure the player CharacterController and colliders in the Editor; do not expect prefabs or scenes to exist in Git yet.

## Android test build
1. Open File > Build Profiles (or Build Settings, depending on Editor version).
2. Add the Gameplay scene to the build list.
3. Select Android and switch platform.
4. Set a unique application identifier, e.g. com.yourstudio.holidayrun (replace yourstudio with your own studio identifier).
5. Build an APK for local device testing.
6. Test touch gestures on a physical Android phone.

## Source control
Commit Assets, Packages/manifest.json, ProjectSettings and Documentation once generated. Do not commit Library, Temp, Obj, Build output, credentials, signing keys or private Firebase service-account files.

## Compatibility note
The scripts use UnityEngine APIs and the legacy Input API for the first prototype. Package versions and API compatibility must be confirmed against the exact Unity LTS Editor installed.
