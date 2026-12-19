# INFECCIÓN FPS — production art integration

This guide defines the import contract for the Unity scene generator. It does not claim that the art assets are already included.

## Required Unity project structure

Import only assets whose license permits this project and its planned free-to-play distribution.

- `Assets/Resources/Characters/Infected/Infected_Character.prefab`
  - Rigged humanoid infected model.
  - Animator on the root or a child.
  - Animator parameters used by the current AI: float `Speed`, triggers `Attack`, `Hit`, and `Die`.
  - Root must face local +Z, have a sensible humanoid scale, and use a root NavMeshAgent.
  - Remove or disable ragdoll colliders that interfere with the NavMeshAgent; keep hit colliders configured for the weapon damage system.

- `Assets/Resources/Weapons/FirstPersonRifle.prefab`
  - First-person weapon mesh, correctly oriented to face local +Z.
  - Pivot at the grip/hand position; local scale should be authored at Unity scale.
  - Mesh renderers should use URP/Lit materials and licensed PBR maps.
  - The prefab is visual only; the AssaultRifle component remains on the generated weapon root.

- `Assets/Resources/Environments/OperationZero_Environment.prefab`
  - Modular ruined urban/industrial environment.
  - Walkable ground and cover colliders; static architecture marked Static.
  - Keep the playable area approximately 100 x 100 Unity units and the player spawn near (0, 1, -42).
  - Do not include a second EventSystem, camera, player, GameManager, or spawner.
  - The scene builder generates a NavMeshSurface after instantiation.

## Mobile quality targets

- URP, baked or mixed lighting for static geometry.
- One primary real-time directional light; avoid expensive additional shadow-casting lights.
- 1K–2K texture maps for hero assets; compress mobile textures (ASTC where supported).
- LOD groups for environment and character meshes; keep colliders simpler than render meshes.
- Avoid transparent overdraw and excessive particle counts.
- Start with 30 FPS target on mid-range Android; profile actual device thermals, memory, and frame time before raising it.

## Release gates

1. Import assets and retain their license files/attributions.
2. Generate Operation Zero scene and verify all prefabs and Animator references.
3. Bake and inspect NavMesh; verify infected pathing and melee range.
4. Test firing, reload, hit registration, death, waves, restart, and all touch controls.
5. Build ARM64 Android APK using Unity 6.3 LTS with Android Build Support.
6. Install and test on the target phone; fix crashes, missing shaders, orientation, safe areas, and performance.
7. Only then publish an APK download.

## Important

The current repository does not include the production character, weapon, or environment asset files. The generated primitive scene is a gameplay graybox. The APK has not been built or device-tested. Never present the graybox or an untested build as the requested finished game.
