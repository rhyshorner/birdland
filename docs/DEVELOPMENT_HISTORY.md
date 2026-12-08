# Birdland development history

Birdland started with an invitation to make a game. Rhys Horner’s daughter was drawing characters and places and imagining how they might play together. Rhys was studying at university and learning Unity. They turned her ideas and drawings into a small game they could play together. [Birdland development journal](https://www.rhyshorner.com/projects/birdland)

## Bringing the drawings into Unity

Rhys traced and digitised the drawings in Photopea so they could be imported as sprites. His daughter helped create the characters, backdrop and track. He applied what he was learning through Unity coursework to movements, collisions and animations. Their play sessions helped shape a version with a main menu and three experiences they could share with friends and family. [Development journal](https://www.rhyshorner.com/projects/birdland)

| Experience | How the idea developed |
| --- | --- |
| **Birdland** | The main scene became a platformer with birds to catch, fruit to collect and spikes and slimes to avoid. Hand-drawn characters appear alongside tiled terrain and sprite-based animation. |
| **Witchland** | The witch-house drawing suggested a game where witches would appear in windows. The playable experiment focused on spawning balls and trying different mass and bounce settings. The witch targets stayed on the drawing board. |
| **Car Race** | His daughter designed the track, including jumps and obstacles. Rhys tuned the 2D wheel joints and rigidbodies to bring the car to life. The journal records how hard it was to judge movement on stretches of solid colour and identifies a parallax background as a possible improvement. |

The journal shows how a drawing could suggest a mechanic and how quickly the simplest version could be tried. Witchland is a record of that process. Car Race also exposed a practical lesson about visual feedback. Track details can help players judge motion when a camera follows the car. [Original gameplay notes and screenshots](https://www.rhyshorner.com/projects/birdland)

## A playable browser release

The three scenes were assembled behind a shared menu and made available as a Unity WebGL game. The journal still pairs the playable release with descriptions, development drawings and screenshots. The preserved archive also contains a local WebGL export, which was used for later browser smoke checks. [Play Birdland](https://www.rhyshorner.com/projects/birdland)

## Preservation in December 2026

The recovery work identified Unity 2022.3.12f1 and the project’s saved packages, scenes and build settings. A full private copy was verified with SHA-256 before generated caches, local tooling data and build output were removed from the working checkout. The Phase 1.1 checkpoint recorded about **136.86 MB** of source and documentation, down from **2.676 GB**, a reduction of **94.89%**. Unity scenes, assets, metadata and package versions were preserved.

The recovery also exercised the archived menu and three playable experiences, including reset and return controls. During showcase preparation, clean source copies before and after pruning compiled and produced working local WebGL builds. The original artwork and main interactions appeared in both, and the browser checks reproduced known defects from the archived release. Archiving historical scenes and unused assets reduced the private checkout to about **51.62 MB** while keeping the four release scenes. The private gallery drafts use frames from the fresh build. [Build and verification status](TECHNICAL_OVERVIEW.md#build-and-verification-status)
