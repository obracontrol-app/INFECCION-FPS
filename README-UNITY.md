# INFECCIÓN FPS — Unity Mobile Foundation

This branch starts the Unity production track while preserving the browser prototype on main.

## Target
- Unity 6 LTS with Universal Render Pipeline (URP)
- Android first; mid-range target such as Motorola G72
- Landscape, scalable quality and a 30 FPS baseline
- Single-player infected survival first; real online multiplayer is a later milestone

## Source included
- First-person CharacterController movement and touch-input bridge
- Assault rifle firing, magazine, reserve ammo, reload and animation hooks
- Infected NavMesh pursuit/attack and enemy health
- Wave manager, spawner and player health

## Honest project status
This is gameplay source, not a finished Unity project or APK. The repository has no authored Unity scenes, imported rigged soldier/infected models, weapon meshes, animation clips, sound banks, baked NavMesh or Android build. These scripts must be integrated into a Unity Editor project and connected to correctly configured prefabs and scenes.

## First playable scene setup
1. Install Unity 6 LTS with Android Build Support (SDK/NDK and OpenJDK).
2. Create a Universal 3D (URP) project.
3. Copy Assets and Packages from this branch into the project root.
4. Create OperationZero scene. Add a Player tagged Player with CharacterController, FPSPlayerController, PlayerHealth, camera pivot and camera. Add AssaultRifle to a weapon viewmodel.
5. Add GameManager and EnemySpawner. Assign an infected prefab and spawn-point transforms.
6. Infected prefab needs a humanoid rig, Animator, NavMeshAgent, InfectedAI and EnemyHealth.
7. Bake NavMesh. Animator parameters/triggers required: Speed (float), Fire, Reload, Hit, Die, Attack.
8. Create Canvas touch joystick/look area and buttons wired to MobileHudBridge.
9. Add the scene to Build Settings, configure URP for mobile, then build APK.

## Art requirements
Import properly licensed rigged soldier and infected characters, PBR materials, detailed weapon meshes and animation clips. Preserve licenses/attribution. Do not use ripped Call of Duty or PUBG assets/trademarks. Primitive placeholders are not a final art pass.

## Release gates
- Unity compile succeeds with zero errors
- Animations, NavMesh and prefabs validated
- Android build installs and launches
- Touch movement, aim, fire, reload and HUD tested on device
- Stable performance profiled on Motorola G72
- Full wave/game-over/restart loop tested
