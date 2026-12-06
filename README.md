# Kuualus
<p align="center">
  <img src="ReadmeAssets/mainmenu.png" width="49%" alt="MainMenu">
  <img src="ReadmeAssets/level.png" width="49%" alt="Gameplay">
</p>
**Kuualus** is Finnish and means a spacecraft on a mission to the moon, including landing on its surface.
The project is created as the assignment of our group for the module **Introduction to Game Programming**. We are the first group that is not part of the **Game Academy* at the university to develop a game project in this course.
Each group chose of existing arcade games as reference. We decided on **Thrust**, a single player arcade game where you fly a spacecraft in a 2d physics environment and destroy enemy anti-aircraft guns and pick up cargo to collect point to your score.

In our version we use more modern graphic elements and add a landing platform to receive the cargo. Inspired by **SpaceX's Falcon 9** rockets we wanted to implement the satisfying feeling of a landing rocket and combine with nostalgia for the old school classic.

## How to Play
Fly the rocket through the moon caves, pick up the cargo and bring it back to the landing pad. Watch your fuel and health. Anti-aircraft guns shoot at you, and hitting walls damages the rocket.

### Controls
| Action | Key |
|---|---|
| Thrust | [W / Up] | 
| Rotate | [A / D, Left / Right] |
| Shoot | [Space] |
| Pick up cargo | [just wait on the cargo pad] |
| Pause | Esc |

## Features
- Physics-based rocket movement with thrust and rotation
- Fuel system and fuel pickups
- Health system with collision damage
- Anti-aircraft guns that shoot at the rocket and can be destroyed
- Cargo pickup and delivery to the landing pad
- Minimap that shows the rocket, fuel, landing pads and turrets 
- Explosion effects and sounds
- Main menu, pause, settings, game over and win screens

## Download
The game is available on [itch.io](https://irmakozfe.itch.io/kuualus).
Builds are available for Windows, macOS and Linux.

## Debugging
### Custom Start
To start the game in the state you like for debugging, go to GameManager.cs _Ready() and add the ChangeState line:
```C#
ChangeState(GameStateType.InGame, force: true);
```

## Development Team 
- Irmak Damla Özdemir
- Max Tremel
- First and old version of rocket implementation was originally implemented by Arsenii Parhom 