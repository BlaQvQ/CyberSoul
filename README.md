# Cybersoul

2D narrative adventure game with top-down (3/4 view) combat, made in Unity 6 (C#) as my engineering thesis project at Częstochowa University of Technology ("Design and implementation of a 2D computer game with narrative and adventure elements").

!\[Hub](Docs/screenshots/hub.png)
!\[Level](Docs/screenshots/level.png)
!\[Boss](Docs/screenshots/boss.png)
!\[Prosektorium](Docs/screenshots/prosektorium.png)

## Download

A ready-to-play Windows build is available in [Releases](../../releases).

## Gameplay

* Hub scene with the office of the Arbotica corporation and a morgue, and a combat level with a 15-minute mission timer
* Data packets collected on the level can be decoded in the inventory, but decoding may corrupt a packet permanently
* Enemies: viruses, bacteria, turrets, enemy spawners and electric floors, with a boss fight at the end of the level
* Checkpoints that restore the game state after the player's death
* Four endings depending on the player's choices and on the recovered data

## Controls

|Action|Input|
|-|-|
|Move|W, A, S, D|
|Interact|E, or walk into the object|
|Aim|Mouse|
|Shoot|Left mouse button|
|Inventory and decoding data|I|
|Pause menu (also shows the controls)|Esc|

## Technical highlights

* Boss AI: wall avoidance with `Rigidbody2D.Cast`, dash in the freest of five directions, stuck detection, searching for a firing position in eight directions when the player is out of sight, keeping distance from enemy spawners
* Boss attacks: a 360-degree burst of 12 projectiles or a 5-projectile shotgun every 3 seconds, and throwing enemy spawners (up to two) every 10 seconds after a linecast wall check
* Checkpoint system: a `CheckpointManager` singleton kept between scenes with `DontDestroyOnLoad`, holding the current and the saved state (key card, data packet statuses, destroyed objects), so destroyed spawners stay destroyed after a respawn
* Room transitions with Cinemachine 3 and `Confiner 2D`, with the camera state reset on teleport to avoid camera jumps
* Enemy spawners activated only when the player is within range

## Tools

Unity 6 (6000.3), C#, Cinemachine 3, Visual Studio Community, Enterprise Architect (UML diagrams).

## Credits

* All graphics were generated with AI tools (Gemini, Claude) and touched up in Photopea.
* Font: [GNU Unifont](https://www.unifoundry.com/unifont), dual-licensed under the SIL Open Font License 1.1 and the GNU GPL 2+ with the font embedding exception.
* The game has no sound.

