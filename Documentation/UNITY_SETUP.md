# Unity Setup

The repository is a complete Unity project. Open the folder itself from Unity Hub, using Unity 6000.7.1f1.

## Menu commands
- **HOLIDAY RUN > Rebuild Prototype Scene**: regenerates the scene and `Prefabs/Generated`. It overwrites manual changes made there.
- **HOLIDAY RUN > Build Windows Test Version**: creates `Builds/Windows/HolidayRun.exe`.

## Android
1. Unity Hub > Installs > 6000.7.1f1 > Add modules: Android Build Support, with SDK & NDK Tools and OpenJDK.
2. File > Build Profiles > Android > Switch Platform, then Build.
3. The application ID is `com.holidayrun.game`. It cannot be changed after the first store upload.

## Command line
Batch mode needs Unity Hub to be open and signed in, otherwise Unity exits with code 198 (no license).

## Packages
Analytics and purchasing packages are left out on purpose: this is a family game, see PRIVACY_AND_CHILD_SAFETY.md.
