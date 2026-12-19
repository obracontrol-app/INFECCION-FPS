# INFECCIÓN FPS — Unity Android production branch

This is an early Unity 6.3 LTS project foundation. The original browser prototype remains on `main`.

## Current repository contents
- Unity project metadata and URP / AI Navigation / uGUI package dependencies.
- First-person movement, camera look, sprint, crouch and jump.
- Rifle firing, hold-to-fire, ammo, reload and damage hooks.
- Infected NavMesh chase, melee damage, health and death handling.
- Wave progression, player health and HUD event system.
- Mobile virtual joystick, touch-look surface and hold-fire control scripts.
- Editor scene generator at `Assets/Scripts/Editor/OperationZeroBuilder.cs`.
- Asset integration list at `Assets/ART-ASSET-MANIFEST.md`.

## Generate the test scene
1. Install Unity 6.3 LTS using Unity Hub, including Android Build Support, Android SDK/NDK and OpenJDK.
2. Clone this repository and checkout `unity-mobile-production`.
3. Open the repository folder in Unity Hub.
4. Wait for package resolution and script compilation.
5. In the Unity Editor choose **INFECCION FPS → Generate Operation Zero Test Scene**.
6. Open `Assets/Scenes/OperationZero.unity` and press Play.
7. Test keyboard/mouse in Editor. For Android, build an ARM64 APK and test touch input on a device.

## Important art status
The generated Operation Zero scene is a graybox made from Unity primitive geometry. The rifle and infected capsule are placeholders. No professional soldier/infected meshes, humanoid skeletons, production animation clips, final weapon mesh, PBR texture sets, environment art, sound bank, or tested APK are included yet. See `Assets/ART-ASSET-MANIFEST.md` for candidate licensed asset packs and the integration checklist.

## Required before release
- Import licensed rigged soldier and infected models plus their animation clips.
- Retarget and configure Animator controllers; attach the weapon model and effects.
- Replace primitive map geometry with modular environment art, textures, LODs and optimized colliders.
- Finish and validate HUD/game-over/restart screens and all touch-button press/release behavior.
- Validate NavMesh, hit detection, damage, all waves and game restart in Unity.
- Build an Android ARM64 APK, install it on a Motorola G72, and profile actual frame rate, thermals and memory.
- Run Unity Editor compile and device playtests. No release or device test is claimed by this repository yet.

## Performance target
Use URP, baked lighting where possible, limited real-time shadows, compressed ASTC textures where supported, LODs, pooled effects and scalable quality settings. Treat 30 FPS as the initial target on mid-range Android hardware; verify rather than assume performance.

## License
Do not use ripped Call of Duty or PUBG models, sounds, maps, logos or other protected assets. Keep third-party licenses and attributions with the project.
