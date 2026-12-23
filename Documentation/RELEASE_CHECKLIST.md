# Release Checklist

## Product and content
- [ ] Original visual/audio assets and documented licenses.
- [ ] All holiday depictions reviewed for respectful family-friendly presentation.
- [ ] Hebrew copy reviewed by a fluent speaker; RTL and mixed-direction text tested.
- [ ] Accessibility: readable text, contrast, motion options and clear controls.

## Gameplay and reliability
- [ ] Tutorial and first-run experience.
- [ ] No impossible obstacle sequences.
- [ ] Save migration and recovery tested.
- [ ] Offline mode works after a cold launch without network.
- [ ] App lifecycle/background/resume tested.
- [ ] Crash-free beta target agreed and measured.

## Android
- [ ] Package identifier and signing configuration.
- [ ] Target SDK and store policy requirements checked at release time.
- [ ] APK/AAB install, update and restore tests.
- [ ] Store listing, screenshots, privacy disclosures and content rating.

## iOS
- [ ] Xcode/macOS build pipeline available.
- [ ] Bundle identifier, signing and provisioning.
- [ ] TestFlight and App Store review preparation.

## Monetization
- [ ] Ads SDK and mediation policy review.
- [ ] No ads during active gameplay.
- [ ] Reward callback cannot be replayed for duplicate rewards.
- [ ] IAP product metadata, purchase verification and restore.
- [ ] Child audience, consent and regional legal review completed.

## Online services (post-MVP)
- [ ] Separate development/production Firebase projects.
- [ ] Firestore rules emulator tests.
- [ ] Server-side validation for competitive scores/rewards.
- [ ] Account deletion and data export/deletion process designed.
- [ ] Offline/online conflict resolution tested.
