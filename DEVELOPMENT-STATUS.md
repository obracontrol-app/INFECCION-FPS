# INFECCIÓN FPS — current engineering status

Updated from the Unity branch after the latest mobile-control pass.

## Completed in source
- Unity 6.3 LTS project foundation with URP, AI Navigation and uGUI dependencies.
- First-person movement, camera look, sprint, crouch and jump.
- Mobile joystick, touch-look, hold-fire and hold-sprint controls.
- Rifle raycast damage, magazine/reserve ammo and reload logic.
- Player health, infected health/death, NavMesh chase and melee attack logic.
- Wave progression and basic HUD/game-over/restart hooks.
- Scene generator can load licensed production prefabs from Resources:
  - `Characters/Infected/Infected_Character`
  - `Weapons/FirstPersonRifle`
  - `Environments/OperationZero_Environment`
- Scene generator falls back to graybox placeholders if the production assets are absent.

## Not complete / not verified
- Production character, weapon and environment assets have not been imported into this repository.
- No Unity Editor compile has been performed in this environment.
- No scene has been generated and played in Unity Editor.
- No Android ARM64 APK has been built.
- No installation or test on Motorola G72 has been performed.
- No online multiplayer, matchmaking, backend or anti-cheat.

## Release criteria
Do not announce the game as finished and do not distribute an APK until:
1. Licensed production assets are imported and their Animator/URP settings verified.
2. Unity Editor compilation succeeds with no errors.
3. Operation Zero scene generates and NavMesh builds correctly.
4. Full gameplay loop, controls, damage, waves, death and restart pass tests.
5. Android ARM64 build succeeds.
6. APK installs and runs on a real Android device; performance and crashes are checked.

The web build on the main branch is a separate old prototype and is not the release APK.
