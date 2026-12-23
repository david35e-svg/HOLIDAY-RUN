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
- Unity LTS + C#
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
See [Unity setup instructions](Documentation/UNITY_SETUP.md) before creating the local Unity project.

## Starter implementation status
See [starter code status](Documentation/STARTER_CODE_STATUS.md) for what exists and what still needs implementation and validation.


## Build a first playable greybox
After importing `Assets/_Project` into a Unity project, open the Editor menu **HOLIDAY RUN → Build Playable Prototype Scene**. See [Unity setup](Documentation/UNITY_SETUP.md).

## Additional foundations
- Firebase rules and configuration templates are in the repository root.
- Family-audience safeguards: `Documentation/PRIVACY_AND_CHILD_SAFETY.md`.
- ZULA/ComfyUI asset workflow: `Documentation/CONTENT_PIPELINE.md`.
- Release checklist: `Documentation/RELEASE_CHECKLIST.md`.
- Unity editor prototype generator: `Assets/_Project/Editor/HolidayRunPrototypeBuilder.cs`.
