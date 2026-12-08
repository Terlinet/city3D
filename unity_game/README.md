# TerlineT Cyber City

A cyberpunk city sandbox prototype built with Unity 2022.3.62f1. The scene uses
the user's Cartoon City Free buildings and futuristic car, a Humanoid character
from MoCapCentral, and retargeted idle, run, jump, and falling animations from
the imported Blink animation starter pack.

## Run

Open this folder as a Unity project and open `Assets/Scenes/CityPrototype.unity`.
Press Play to explore the generated city.
To regenerate the scene after changing imported assets, use
**TerlineT > Build City Prototype Scene**.

- Keyboard: WASD or arrow keys to move, hold Shift to run, press Space to jump,
  and press E to enter or exit the coupe.
- Touch: use the on-screen direction buttons, SPRINT, JUMP, and ENTER / EXIT controls.
- Walk up to the coupe; the prompt above it shows when it is close enough to enter.
  Use the same interaction again to leave.

The project uses the Universal Render Pipeline and is configured for landscape
Android builds. It is currently a separate Unity project and has not yet been
connected to the Flutter PLAY button.
