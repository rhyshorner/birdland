# Birdland technical overview

Birdland uses Unity **2022.3.12f1** with the Built-in Render Pipeline. Game behaviour is written in C# components attached to scene objects and prefabs. Cinemachine 2.9.7, the 2D feature set, SpriteShape and Unity UI are recorded in the package manifest and lock file.

## Project organisation

| Location | Contents |
| --- | --- |
| `Assets/Scenes/` | Main menu and the three release experiences. Earlier experiments are preserved in the private archive. |
| `Assets/Scripts/` and scripts at the root of `Assets/` | Player controls, scoring, birds, enemy patrols, hazards, camera shake, ball logging and vehicle control. |
| `Assets/PreFabs/`, `Assets/Animations/`, `Assets/Sprites/` and `Assets/Graphics/` | Reusable scene objects, animation clips and controllers, drawings, sprites and tiles. |
| `Packages/` and `ProjectSettings/` | Editor and package versions, input axes, build scenes, physics and WebGL settings. |

## Scenes and navigation

The enabled build order is `MainMenu`, `birdland`, `witchland`, then `Car Race`. In `MainMenu`, `LevelManager` instantiates a button from a prefab for each of the three hard-coded scene names. The in-game UI invokes `LogicScript` to reload the active scene on reset or open `MainMenu`. Reset recreates the scene’s objects and counters from their starting values.

```mermaid
flowchart LR
    Menu["MainMenu"]
    Birdland["birdland"]
    Witchland["witchland"]
    CarRace["Car Race"]
    Menu -->|Select| Birdland
    Menu -->|Select| Witchland
    Menu -->|Select| CarRace
    Birdland -->|Main menu| Menu
    Witchland -->|Main menu| Menu
    CarRace -->|Main menu| Menu
    Birdland -->|Reset| Birdland
    Witchland -->|Reset| Witchland
    CarRace -->|Reset| CarRace
```

Relevant files include [LevelManager.cs](../Assets/Scripts/LevelManager.cs), [LogicScript.cs](../Assets/Scripts/LogicScript.cs), [enabled scene list](../ProjectSettings/EditorBuildSettings.asset).

## Birdland

**Player and animation.** `PlayerScript` uses the legacy Input Manager’s `Horizontal` axis for movement and Space for jumps. Ground and wall raycasts inform grounded, airborne and wall-slide behaviour. Landing restores the double jump. Jumping while wall sliding sets velocity away from the wall and temporarily suspends horizontal steering until the next grounded state. The Animator’s `isMoving` and `isKnocked` parameters select the player’s idle, run and knockback clips.

**Scoring and collisions.** Fruit prefabs inherit their pickup trigger from `Fruit_Base`. A pickup increments the fruit counter and destroys the collectible. `ChaseControlScript` toggles bird movement when the player enters or exits a trigger volume. A fleeing bird within its catch distance increments the bird counter and is removed. `Enemy_Slime` patrols and turns at walls or ledges. Enemy collisions and spike triggers invoke player knockback. The knockback path deducts one fruit, clamps the total at zero and generates a Cinemachine impulse. `LogicScript` stores the two counters and updates their Unity UI text. Its `GameOver()` method remains a stub.

```mermaid
flowchart LR
    Fruit["Fruit trigger"] -->|Add one| FruitTotal["Fruit total"]
    Hit["Enemy collision or spike trigger"] --> Knockback["Player knockback"]
    Knockback -->|Deduct one down to zero| FruitTotal
    Knockback --> Shake["Cinemachine impulse"]
    Bird["Fleeing bird within catch distance"] -->|Add one| BirdTotal["Bird total"]
    FruitTotal --> HUD["Unity UI counters"]
    BirdTotal --> HUD
```

**Terrain and camera.** The platformer uses Tilemap terrain and a TilemapCollider2D. A Cinemachine virtual camera follows the player. `CameraShakeFX` feeds directional impulses into the camera when the knockback path runs.

Relevant files include [PlayerScript.cs](../Assets/Scripts/PlayerScript.cs), [Fruit_Base.cs](../Assets/Scripts/Fruit_Base.cs), [FlyingEnemyScript.cs](../Assets/FlyingEnemyScript.cs), [Trap.cs](../Assets/Scripts/Trap.cs), [CameraShakeFX.cs](../Assets/Scripts/CameraShakeFX.cs).

## Witchland

Witchland reuses `PlayerScript` with a ball prefab assigned. On a left click, the controller converts the mouse’s screen coordinates through the main camera and instantiates the ball at the resulting world position. The ball uses a Rigidbody2D, a circle collider and a physics material with bounce. The scene contains a ball instance with colour and mass overrides. `BallScript` logs left- and right-click input. The witch house is a backdrop for the prototype, and the journal describes the pop-up targets as a planned mechanic.

Relevant files include [Ball prefab](../Assets/PreFabs/Ball.prefab), [Ball physics material](../Assets/Ball.physicsMaterial2D), [BallScript.cs](../Assets/BallScript.cs), [Witchland scene](../Assets/Scenes/witchland.unity).

## Car Race

The car consists of a 2D rigidbody chassis and front and rear wheel bodies attached through WheelJoint2D joints. Each joint has its own suspension frequency. The scene uses closed SpriteShape sections for the track and a virtual camera that follows the car. `DrivingScript` reads the `Horizontal` axis and writes speed and torque values to the joint motors. Both motor flags are disabled in the saved scene and archived WebGL scene data. In Unity 2022.3.12f1, assigning `WheelJoint2D.motor` enables the motor. The normal driving update enabled both motors in Play Mode.

Relevant files include [DrivingScript.cs](../Assets/DrivingScript.cs), [Car Race scene](../Assets/Scenes/Car%20Race.unity).

## Build and verification status

The current WebGL settings select Unity’s default template, a 960 × 600 canvas, Brotli compression and browser data caching. Threads and decompression fallback are disabled. Serve a fresh Brotli export with the appropriate response headers. The archived export used uncompressed files, and it was served locally for the smoke checks. [Unity WebGL deployment guide](https://docs.unity3d.com/2022.3/Documentation/Manual/webgl-deploying.html)

| Evidence | Status |
| --- | --- |
| Existing browser release | The public game is available from the [Birdland project page](https://www.rhyshorner.com/projects/birdland). |
| Archived WebGL build | Local browser smoke checks covered scene selection, movement and jumping, ball spawning and motion, car movement, reset and return to the menu. |
| Fresh source-only build | Unity 2022.3.12f1 restored 55 packages and compiled with the saved package lock unchanged in both private copies. Both Brotli WebGL builds succeeded with zero errors and four warnings each. Browser and Editor checks exercised scene selection, movement, jumping, ball spawning, car movement, reset and menu return. |
| Focused Play Mode checks | Fruit and bird scoring, spike knockback and score deduction, the wall-jump handler and runtime motor activation passed before and after pruning. The pruned copy had the same release dependency list and zero unresolved object references in the Editor scan. |
| Known baseline issues | The archived build showed a clipped **Main menu** label, SpriteShape tessellation warnings and a null-instantiation error when clicking in Birdland. |
| Source redistribution | Family artwork inclusion and the relationship-only credit are approved. All retained assets are included at the owner’s direction; seven images still have unresolved third-party or authorship terms. |

Pixel Adventure 1 and 2 PNGs were matched byte for byte to two publisher releases with documented redistribution terms. The remaining image exceptions and practical resolution options are listed in [asset acquisition and exceptions](ASSET_ACQUISITION.md). Course comparisons found no full-file code matches; tutorial influence is acknowledged without treating learned concepts as proof of copied source. Unity-generated GUIDs and importer settings remain unchanged. [Third-party notices](THIRD_PARTY_NOTICES.md)

The separate candidate passed clean import, compilation, Play Mode, focused mechanics and WebGL/browser checks with all original retained assets. [Exact-candidate verification](VERIFICATION.md) records the results, limits and rights exceptions.
