# Echo Escape

Five short 2D stealth mazes. The player moves through the dark, uses sonar to see nearby geometry, and reaches the exit. Later mazes add a hazard and a patrol enemy that investigates a nearby pulse.

Built with Unity 6000.6.0f1 (f7f8ed4d1e24).

## Play the Mac app

1. Unzip `EchoEscape_macOS.zip`.
2. Open `EchoEscape.app`.
3. If macOS blocks the app, right-click it and choose Open.

The app is a universal binary (Apple silicon and Intel). macOS 12 or later is required. Quit closes the app. It does not close the Unity Editor.

## Open the Unity project

1. Install Unity 6000.6.0f1 with the Mac standalone build module.
2. Open this folder in Unity Hub.
3. Open `Assets/EchoEscape/Scenes/Main.unity`.
4. Press Play.

To rebuild the scene from code, use the menu **Echo Escape > Generate Prototype**. To make a Mac app, use **Echo Escape > Build macOS**. Output goes to `Builds/macOS/EchoEscape.app`.

## Controls

- WASD or the arrow keys move.
- Space sends a sonar pulse. Holding Space does not skip the cooldown.
- Start begins a run. Retry starts another run immediately. Menu returns to the title. Quit stops the app.

## Goal

Reach the purple exit of each maze. The next maze starts as soon as you exit. Collectibles are not required. The fifth exit wins the game.

## Optional collectibles

Gold circles are optional and not on every maze. The HUD shows how many the current maze has. Each circle counts once. Retry sets that maze's counter back to zero.

## How a run ends

- Touching the red patrol enemy loses the run.
- Touching the red hazard loses the run. The hazard is on a side path and can be avoided.
- Reaching the purple exit wins, including with zero collectibles.

A pulse from the starting room is outside the enemy's hearing range. A closer pulse sends the enemy to the place the pulse was fired, not to the player's later position. The enemy then waits briefly and returns to its patrol.

## Known limitations

- Five handcrafted mazes and placeholder colored shapes. The first maze has no enemy or hazard.
- Sonar is a radius check. It can reveal objects through walls. It is not an acoustic simulation.
- One patrol enemy, one sonar ping, and no other sound effects.
- Menu, instructions, HUD, victory, and defeat are panels in one scene.
- No pause menu, save system, combat, inventory, or extra levels.
- No walk or alert animation.

## Credits

Gameplay visuals and the sonar ping are generated in the project. No third-party art pack is included.

This prototype was implemented with AI assistance in Cursor, from the Echo Escape course plan and handoff notes. Adjust this sentence if the course requires a specific disclosure.
