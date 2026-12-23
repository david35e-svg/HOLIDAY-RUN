# Firebase Integration Plan

## Existing Firebase project
- Project name: HOLIDAY-RUN
- Project ID: holiday-run-eb143
- Environment label currently shown in Firebase Console: Unspecified

## Current decision
Firebase project exists, but Firebase is not required for the first offline gameplay prototype. Do not block local development on Firebase setup.

## Planned services
- Authentication: optional player identity when online accounts are introduced.
- Cloud Firestore: profile and cloud progression after conflict/merge rules are designed.
- Cloud Functions: trusted validation for competitive scores, rewards or economy operations if needed.
- App Check: consider when supported clients and backend endpoints are ready.
- Analytics and crash reporting: only after reviewing privacy, consent, age audience and platform requirements.

## Security
- Never put Firebase Admin SDK credentials or service-account JSON in the Unity client or Git.
- Client configuration is not the same as server credentials; keep environment configuration controlled.
- Firestore rules must deny access by default and grant users access only to permitted documents.
- Do not trust client-submitted leaderboard scores or currency changes.
- Use server-side validation for competitive integrity and purchase-related rewards.

## Future data model
users/{uid}
- displayName
- createdAt
- schemaVersion

users/{uid}/progress/main
- unlockedWorlds
- selectedCharacter
- bestScoresByWorld
- missionProgress
- updatedAt

## Environments
Create separate Firebase projects for development and production before public launch. Never use production player data for development tests.

## Before enabling Firebase
1. Confirm Firebase Unity SDK compatibility with the selected Unity Editor version and target platforms.
2. Add only the SDK products actually needed.
3. Configure authentication providers.
4. Write and test Firestore security rules.
5. Test offline, expired-session and network-failure behaviour.
6. Review privacy policy, consent and child-directed service requirements.
