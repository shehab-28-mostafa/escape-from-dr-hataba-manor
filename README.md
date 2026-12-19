# 🕯️ Escape from Dr. Hataba Manor — Part 1: Core Game Systems

First-person horror escape game built in Unity 6. This repository contains **Part 1** of a three-member team project: the **core game loop, UI/HUD, main menu, player controller, and audio systems**.

> **Team division**
> - **Part 1 — Core game loop, UI & HUD** (this repo)
> - Part 2 — House construction (geometry builders, imported model)
> - Part 3 — Textures & interactive props (texture generators, puzzles)

## What's in this part

| File | What it does |
|---|---|
| `EscapeGame.cs` | Game singleton: inventory, door unlocking, on-screen HUD (crosshair, messages, item list), win state |
| `RoomTimer.cs` | Countdown timer for every room; on time-out: blackout, jumpscare, puzzle reset, player kicked back to the hall |
| `Jumpscare.cs` | Random jumpscare playback |
| `HorrorMainMenu.cs` | Full main menu (title, options, controls) built entirely from code |
| `MenuButtonHover.cs` | Menu button hover effects |
| `HorrorAmbience.cs` | Runtime-generated horror ambience |
| `LightFlicker.cs` | Flickering lights |
| `DoorCreak.cs` | Door creak audio |
| `Scenes/EscapePlayer.cs` | First-person player controller |
| `Scenes/SampleScene.unity` | Main scene |
| `InputSystem_Actions.inputactions` | Input System setup |
| `Resources/` | `door_creak.wav`, jumpscare face |

## How it fits together

- All core systems are **self-initializing singletons** — `EscapeGame`, `RoomTimer`, and `Jumpscare` create themselves when Play starts, so no manual scene setup is needed.
- `EscapeGame` owns the shared state every other part builds on: `Has(item)` / `Add(item)` / `Remove(item)` for the inventory, `MarkUnlocked(doorNumber)` for doors, and `Say(text)` for HUD messages.
- The HUD is drawn with **OnGUI** (crosshair, inventory bar, messages, note panel) and scales to any resolution.
- The main menu supports both the **new Input System** and the legacy **Input Manager**, and works in a one-scene setup out of the box.

## Technical details

- **Engine:** Unity 6 (6000.6.12f1 or newer)
- **Rendering:** Universal Render Pipeline
- **Input:** New Input System (legacy fallback)
- **UI:** UGUI main menu + OnGUI HUD
