# 🕯️ Escape from Dr. Hataba Manor

First-person horror escape game built in **Unity 6** for **CSC 317 – Computer Graphics**.
A team project by **Shehab Eldin Mostafa** (320240108), **Maria Medhat** (320240113) and **Mohamed Elrouie** (320240116), supervised by **Prof. Muhammad Hataba**.

The entire manor is **procedural**: geometry is generated from tinted primitives, every texture is synthesized in code with value noise and fractal Brownian motion, and the whole horror soundscape — drone, stingers and jumpscares — is generated at runtime. The game ships with **no imported model or audio assets it depends on**.

## Screenshots

| | |
|:--:|:--:|
| **Main Menu** | **Corridor** |
| <img src="Screenshots/Start_Menu.png" width="420"> | <img src="Screenshots/Corridor.png" width="420"> |

| | |
|:--:|:--:|
| **Room 1 – Living** | **Room 2 – Dining** |
| <img src="Screenshots/Room_1.png" width="420"> | <img src="Screenshots/Room_2.png" width="420"> |

| | |
|:--:|:--:|
| **Room 3 – Study** | **Room 4 – Kitchen** |
| <img src="Screenshots/Room_3.png" width="420"> | <img src="Screenshots/Room_4.png" width="420"> |

| | |
|:--:|:--:|
| **Room 5 – Storage** | **Room 6 – Bedroom** |
| <img src="Screenshots/Room_5.png" width="420"> | <img src="Screenshots/Room_6.png" width="420"> |

## Game Overview

Solve one puzzle per room, collect the key it hides, and unlock the next door. The final **Master Key** only opens the front exit gate after all six rooms have been cleared. A countdown timer runs in each room (180 s, 300 s for the last room): when it expires, the lights die, a synthesized jumpscare plays, and the puzzle resets.

### Rooms & Puzzles

| Room | Theme | Puzzle | Solution | Reward |
|------|-------|--------|----------|--------|
| Hall | Entrance | – | Key 1 lies on the hall table | Unlocks Door 1 |
| Room 1 | Living room | 4-digit padlock box | 3951 – counted from cushions, the clock, red books and doors | Key 2 |
| Room 2 | Dining room | Breaker levers + magnetic-lock key case | UP · UP · DOWN · UP, from a torn wiring diagram | Key 3 |
| Room 3 | Study | Invisible wall digits + safe | 6-8-1-3, visible only under the flashlight, in the order given by a note | Key 4 |
| Room 4 | Kitchen | Weight plates on a scale | One iron item, one stone item, one water-filled vessel | Key 5 |
| Room 5 | Storage (dark) | Key frozen in an ice block | Find the hairdryer, hold E – the ice melts over 5 s | Key 6 |
| Room 6 | Bedroom | Three-lock trunk | Buttons Blue-Red-Yellow-Green; Gold Coin, Silver Gear & Green Gem on the dresser; levers UP-DOWN-UP | Master Key |

### Controls

| Input | Action |
|-------|--------|
| W / A / S / D | Move |
| Mouse | Look around |
| Shift | Sprint |
| F | Toggle flashlight |
| E | Interact (raycast onto the nearest usable object) |
| On-screen keys | Type puzzle codes |

## Technical Highlights

- **Procedural geometry** – `Room*Builder`, `DoorBuilder` and `ExteriorBuilder` assemble every room, door and the exterior from tinted cubes, cylinders and spheres at editor time; `AddColliders` generates the colliders.
- **Procedural textures** – `ProcTex` provides value noise, FBM, a crack-line detector and a wood-grain painter; `CorridorTextures`, `DoorTextures` and the per-room texture scripts produce blood-stained plaster, cobwebbed wood, peeling paint and concrete. Editor-generated PNGs are stored under `Assets/Generated Textures`.
- **Procedural audio** – `HorrorAmbience` synthesizes a 16 s five-sine drone (with LFO amplitude wobble) and random stingers (thump, wind howl, metal scrape) every 12–35 s. All audio is built with `AudioClip.Create` at runtime.
- **Jumpscare system** – `Jumpscare` pairs a random visual (pixel face, red eyes, static, jaws, 3D ghost, or the `jumpscare_face` image from Resources) with a random synthesized sound (screech, growl, strings) – never the same visual twice in a row.
- **Timers & reset** – `RoomTimer` snapshots each room two frames after Play, counts down only while you stand inside it, and on expiry runs: 2 s blackout + mute → jumpscare → puzzle rebuild from snapshot, room items stripped from the inventory, teleport back to the hall.
- **Core loop & HUD** – `EscapeGame` owns the inventory, door state and win state, and draws the HUD (crosshair, timer, inventory bar, messages) with OnGUI.
- **Menu & input** – `HorrorMainMenu` builds the full title/options/controls menu in code; the controller supports both the new Input System and the legacy Input Manager.

## Project Structure

```
Assets/
├── *.cs                     core systems, builders, textures, props, puzzles
├── 3d models/               imported house model (obj/mtl + source zip)
├── Generated Textures/      PNGs exported from the procedural texture generators
├── Scenes/                  main scene + EscapePlayer controller
├── Resources/               door creak clip, jumpscare face image
└── Settings/                URP pipeline & renderer assets
Screenshots/                 in-game screenshots
docs/                        project report (PDF) and presentation (PPTX)
Packages/                    package manifest (ProBuilder, Input System)
ProjectSettings/             Unity project settings
```

## Documentation

- 📄 **Full project report** – [docs/CSC317 - Escape from Dr. Hataba Manor - Project Report.pdf](docs/CSC317%20-%20Escape%20from%20Dr.%20Hataba%20Manor%20-%20Project%20Report.pdf)
- 📊 **Presentation** – [docs/CSC317 - Escape from Dr. Hataba Manor - Presentation.pptx](docs/CSC317%20-%20Escape%20from%20Dr.%20Hataba%20Manor%20-%20Presentation.pptx)

## Team Division

| Part | Scope | Member |
|------|-------|--------|
| Part 1 | Core game loop, UI/HUD, main menu, player controller, audio systems (and shared project scaffolding) | Shehab Eldin Mostafa |
| Part 2 | House construction: geometry builder scripts and the house model | Maria Medhat |
| Part 3 | Texture generation and interactive props (puzzles, notes, pickups, safe, trunk, ice block) | Mohamed Elrouie |

All three parts are merged into this repository. Every asset carries its `.meta` file, so the combined project keeps a stable Unity GUID layout.

## How to Open

1. Install **Unity 6000.6.12f1** (or newer) with the **Universal Render Pipeline**.
2. Open this folder in the Unity Hub. Let Unity resolve the packages (`com.unity.probuilder`, `com.unity.inputsystem`).
3. Play `Assets/Scenes/SampleScene` — all systems self-initialize, no scene wiring needed.
