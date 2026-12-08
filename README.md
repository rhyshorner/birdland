# Birdland

Birdland is a historical Unity 2D game made by Rhys Horner and his daughter. Her hand-drawn characters, places and track designs became three playable experiences as they explored what their ideas could do in a game.

**[Play Birdland and read the development journal](https://www.rhyshorner.com/projects/birdland)**

## Three ways to play

| Experience | What you do | How it works |
| --- | --- | --- |
| **Birdland** | Jump between platforms, catch birds and gather fruit while avoiding slimes and spikes. | A raycast-based character controller, tilemap terrain, sprite animation and separate fruit and bird counters. |
| **Witchland** | Click to spawn a ball and watch it bounce in front of a hand-drawn witch house. | A small 2D physics prototype built around prefab instantiation, colliders and a bouncy physics material. The planned witch targets stayed at the concept stage. |
| **Car Race** | Drive a hand-drawn car along a track with slopes and jumps. | A Rigidbody2D chassis, a pair of WheelJoint2D components, SpriteShape terrain and a Cinemachine follow camera. |

## Engineering highlights

- **Character movement and collision.** The player controller uses ground and wall raycasts to choose between jumping, double jumping and wall jumping. Movement and knockback update the 2D rigidbody, and velocity and hit state drive the player’s Animator.
- **Collectibles and hazards.** Trigger volumes handle fruit pickups and spikes. Birds use a distance-based catch check, and enemy collisions can knock the player back, deduct fruit and trigger a Cinemachine camera impulse.
- **Scene management and physics experiments.** The main menu instantiates its scene buttons at runtime. A shared in-game UI handles reset and return. Witchland reuses the player controller to place a ball prefab at the mouse position, and the driving script writes speed and torque settings to the two wheel joints.
- **Browser release.** The game has an existing Unity WebGL release. The preserved project specifies the original editor and package versions, enabled scene order and WebGL publishing settings.

**Stack** · Unity 2022.3.12f1 · C# · Built-in Render Pipeline · Unity 2D Physics · Cinemachine · SpriteShape · Tilemap · Animator · Unity UI · WebGL

## Gameplay gallery

| View | Screenshot |
| --- | --- |
| **Main menu** | ![The original title drawing and three experience buttons](docs/images/main-menu.png) |
| **Birdland** | ![The hand-drawn player jumping between platforms beside fruit and bird counters](docs/images/birdland.png) |
| **Witchland** | ![A bouncing ball in front of the hand-drawn witch house](docs/images/witchland.png) |
| **Car Race** | ![The pink car on the blue SpriteShape track](docs/images/car-race.png) |

These captures preserve the original game's appearance, including its clipped in-game menu label. [Social preview](docs/images/birdland-social-preview.png).

## Running locally

1. Install **Unity 2022.3.12f1** and activate an Editor licence through Unity Hub. Add the matching **WebGL Build Support** module for browser builds. [Unity release archive](https://unity.com/releases/editor/whats-new/2022.3.12f1)
2. In Unity Hub, add and open the folder containing `Assets/`, `Packages/` and `ProjectSettings/`. Allow Unity to import the assets and restore packages from the Unity Registry using the checked-in manifest and lock file.
3. Open `Assets/Scenes/MainMenu.unity` and enter Play Mode. Choose **birdland**, **witchland** or **Car Race**. Use the arrow keys or **A/D** for horizontal movement, **Space** to jump in Birdland, and the left mouse button to spawn a ball in Witchland.
4. For a local WebGL build, open **File → Build Settings**, select **WebGL**, switch platform and keep the enabled scene order starting with **MainMenu**. Build to a separate folder. Use **Build And Run** for a local preview or serve the output with the headers required by the project’s Brotli settings. [Unity WebGL deployment guide](https://docs.unity3d.com/2022.3/Documentation/Manual/webgl-deploying.html)

## Project status and further reading

Birdland is a historical personal project with a playable browser release. A clean Unity 2022.3.12f1 copy of the pruned private checkout restored its packages, compiled and produced a local WebGL build. Browser and Editor checks exercised all three experiences, including reset and menu return, and reproduced the known baseline defects. The release candidate preserves that verified Unity source and all original retained assets. See the [release conditions](docs/ASSET_ACQUISITION.md) for the remaining redistribution exceptions; the [exact-candidate verification](docs/VERIFICATION.md) passed clean import, compilation, Play Mode and WebGL checks.

- [Technical overview](docs/TECHNICAL_OVERVIEW.md)
- [Exact-candidate verification](docs/VERIFICATION.md)
- [Development history](docs/DEVELOPMENT_HISTORY.md)
- [Engineering case study](docs/CASE_STUDY.md)
- [Third-party notices](docs/THIRD_PARTY_NOTICES.md)

## Credits and licensing

Unity implementation by Rhys Horner. Artwork and creative design by Rhys Horner’s daughter, created collaboratively with Rhys Horner.

Family artwork retains its creators’ copyright and may be distributed within Birdland and its forks and builds, with this credit; standalone reuse is reserved. See [artwork permissions](ARTWORK_PERMISSIONS.md).

Pixel Frog’s verified artwork retains its [CC0 and CC BY 4.0 terms](docs/THIRD_PARTY_NOTICES.md). The MIT code and documentation licence is [scoped separately](LICENSE) to independently authored contributions; third-party content and family artwork are excluded. Seven original images have unresolved redistribution terms, documented in the [asset exceptions](docs/ASSET_ACQUISITION.md). Owner instructions to retain these images do not establish a third-party licence.
