# HOLIDAY RUN — מרוץ החגים

Original family-friendly 3D endless-runner for Android and iOS, planned in Unity and C#.

## Approved product decisions
- Camera behind the runner (third-person follow).
- Offline single-player at launch; online features later.
- Audience: children and adults, with family-friendly design.
- Free-to-play with optional ads and in-app purchases.
- Hebrew default language with right-to-left support.
- First release focuses on one complete Hanukkah world.

## Technology
- Unity 6000.7.1f1 (URP) + C#
- Unity Input System
- Cinemachine, subject to version compatibility checks
- ScriptableObjects for data-driven content
- Local save for the offline MVP
- Firebase only for online services introduced later

## Development principles
1. Prove the core runner gameplay before building all holiday worlds.
2. Keep systems modular and holiday content data-driven.
3. The game must remain playable without internet.
4. Never commit service-account keys, signing keys, passwords or private configuration.
5. Verify licenses for all third-party code, models, audio and textures.
6. Test on real target devices.

See Documentation/README.md for the technical plan.


## Getting started
1. Install Unity **6000.7.1f1** with Unity Hub (add Android Build Support for phone builds).
2. In Unity Hub choose **Add project from disk** and select this folder.
3. Open `Assets/_Project/Scenes/Prototype.unity` and press Play.

Controls: swipe, or arrow keys / WASD. Escape pauses, Enter starts.

Test builds, from the **HOLIDAY RUN** menu in Unity:
- Android: `Builds/Android/HolidayRun.apk`.
- Browser, also for iPhone: `Builds/Web`, published with `firebase deploy --only hosting`.

See [current status](Documentation/STARTER_CODE_STATUS.md) and [Unity setup](Documentation/UNITY_SETUP.md).

## Additional foundations
- Firebase rules and configuration templates are in the repository root.
- Family-audience safeguards: `Documentation/PRIVACY_AND_CHILD_SAFETY.md`.
- ZULA/ComfyUI asset workflow: `Documentation/CONTENT_PIPELINE.md`.
- Release checklist: `Documentation/RELEASE_CHECKLIST.md`.
- Prototype scene generator: `Assets/_Project/Editor/HolidayRunPrototypeBuilder.cs`.
