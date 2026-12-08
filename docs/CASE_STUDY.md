# Birdland engineering case study

Birdland was a small personal project with a specific aim. Rhys Horner and his daughter wanted her drawings to become something they could play together. The result was a Unity 2D platformer alongside two experiments in the same project, all accessible through a browser. [Play the game and read the journal](https://www.rhyshorner.com/projects/birdland)

## From drawing to interaction

The drawings gave each scene a starting point. Rhys digitised the artwork for Unity and used C# scripts, prefabs and physics components to turn it into something interactive. His daughter shaped the characters and places and designed the car track. Building three small experiences let them try different mechanics with the same tools and share them through a common menu.

| Challenge | What the project implements |
| --- | --- |
| Make platforming respond to the terrain | A 2D rigidbody controller uses ground and wall raycasts to decide when to jump, double jump or wall jump. Velocity and knockback state feed the Animator. Tiled terrain supplies collision, and a Cinemachine virtual camera follows the player. |
| Turn world events into visible feedback | Fruit triggers and bird proximity checks update separate counters. Enemy contacts and spike triggers can knock the player back, deduct fruit and shake the camera. |
| Try a physics idea with a small setup | Witchland converts a click to world coordinates and spawns a reusable ball prefab. Rigidbody2D, colliders and a bouncy material let the objects fall and rebound in front of the witch-house drawing. Pop-up witch targets remained a concept. |
| Build a car around hand-drawn art and a track | The car uses a chassis and two WheelJoint2D connections. The driving script sets joint speed and torque from horizontal input. SpriteShape supplies the track profile and Cinemachine follows the car. The journal describes tuning the suspension and the difficulty of reading speed on plain stretches of track. |

The shared menu and in-game UI kept the three scenes accessible. The menu creates one button per experience, and in-game controls reload the current scene or return to the menu. Unity WebGL made the result playable from the project page. [Implementation and build settings](TECHNICAL_OVERVIEW.md)

## Recovering the project

The original working folder was 2.676 GB, largely because it contained imported data, caches and build output. The December 2026 recovery confirmed the original Unity version, verified a full rollback by SHA-256 and reduced the Phase 1.1 candidate to about 136.86 MB by removing generated files. A second pass used Unity’s dependency graph and clean-copy tests to archive historical scenes, an unused VR splash scan and imported samples. The resulting private checkout is about 51.62 MB.

The dependency review showed how a release can depend on project settings as well as scenes. Player Settings references a texture from the cursor pack as the default cursor. The rights review matched the Pixel Adventure 1 artwork to the publisher’s CC0 download and the Pixel Adventure 2 artwork to the publisher’s CC BY 4.0 release. Other dependencies still need clearance. [Third-party notices](THIRD_PARTY_NOTICES.md)

The original and pruned copies compiled and produced working local WebGL builds in the original Editor. Browser and Play Mode checks exercised the three scenes, reset and return. Car Race demonstrated why the saved scene and live behaviour both matter. The archive and source stored disabled motor flags. A controlled Play Mode check showed that assigning motor settings enables the motors during the driving update. [Build and verification status](TECHNICAL_OVERVIEW.md#build-and-verification-status)

## Lessons and future work

- **Prototype the interaction early.** Witchland made it easy to see what mass and bounce contributed before building the planned target mechanic.
- **Make motion readable.** The journal’s observation about the car track points to a concrete improvement. A layered background could give players a better sense of speed.
- **Preserve a known baseline.** Keeping the playable artefact beside the source archive made it possible to record existing behaviour and defects before attempting any further cleanup.

Release preparation reproduces the four enabled scenes in a fresh build using the original editor. If the game is revisited after preservation, the clipped in-game menu and SpriteShape warnings offer bounded issues to investigate. Any gameplay or art changes would belong in a separate effort.


## Original artwork in play

![The hand-drawn pink car on its original track](images/car-race.png)

Artwork and creative design by Rhys Horner’s daughter, created collaboratively with Rhys Horner. [Artwork permissions](../ARTWORK_PERMISSIONS.md).
