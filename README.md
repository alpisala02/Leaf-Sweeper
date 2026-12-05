# LeafSweeper

A cozy 3D first-person leaf-sweeping game built with Unity and the Universal Render Pipeline (URP). Sweep scattered leaves around the yard, gather them into your leaf bag or push them straight into the trash bin, and clear all three levels.

## Features

- **First-Person Leaf Sweeping**: Physics-driven leaf scattering using an animated rake (`SwipeHit`) and directional impulse hitbox (`Swiper`).
- **Carryable Leaf Bag**: Gather leaves into a bag with a world-space capacity gauge (`Bag`), carry it around the yard, drop it on the ground, or empty it into the trash bin (`Trash`).
- **Three Progressive Levels**:
  - **Level 1**: 15 leaves
  - **Level 2**: 50 leaves
  - **Level 3**: 150 leaves
- **Audio & Settings**: Background music, ambient nature audio, randomized leaf rustle and footstep SFX (`GameManager`), and configurable mouse sensitivity, sensitivity multiplier, music volume, and SFX volume in both the Main Menu and Pause Menu (`MenuManager`).

## Controls

| Input | Action |
| :--- | :--- |
| `W` `A` `S` `D` / Arrow Keys | Move |
| Mouse | Look around |
| `Left Mouse Button` | Sweep leaves with rake |
| Hold `E` | Pick up bag / Drop bag on ground / Empty bag into trash bin |
| `Escape` | Open or close Pause Menu |
| `Enter` / `Return` | Advance to the next level after clearing all leaves |

## Requirements

- **Unity Editor**: `6000.3.26f1` (Unity 6)
- **Render Pipeline**: Universal Render Pipeline (`com.unity.render-pipelines.universal` `17.3.0`)

## Installation & Running

1. Clone the repository:
   ```bash
   git clone https://github.com/alpisala02/LeafSweeper.git
   cd LeafSweeper
   ```
2. Open **Unity Hub**, click **Add** → **Add project from disk**, and select the cloned `LeafSweeper` folder.
3. Open the project using Unity **`6000.3.26f1`**.
4. Open `Assets/Scenes/mainMenu.unity` and press **Play** (or build via **File → Build Profiles / Build Settings**, which includes `mainMenu`, `Level1`, `Level2`, `Level3`, and `Credits`).

> **Note**: No `.env` file or external API credentials are required; this is a standalone offline Unity project.

## Project Structure

```text
LeafSweeper/
├── Assets/
│   ├── Animations/        # Animator controller and swipe/walk/idle clips
│   ├── Prefabs/           # Player, Leaf, Bag, and ThrashBin prefabs
│   ├── Scenes/            # mainMenu, Level1, Level2, Level3, Credits + lighting data
│   ├── Scripts/           # Gameplay, audio, UI, and level management C# scripts
│   ├── Sounds/            # Music, ambient audio, footsteps, and leaf rustle SFX
│   ├── ThirdParty/        # Third-party models, UI components, and TextMesh Pro
│   └── misc/              # URP pipeline settings, materials, and physics material
├── Packages/              # Unity package manifest and lockfile
└── ProjectSettings/       # Unity project, input, graphics, tags, and build settings
```

### Core Scripts (`Assets/Scripts/`)

- `GameManager.cs` — Persistent singleton managing mouse sensitivity settings, music, ambient audio, and SFX playback.
- `MenuManager.cs` — Main menu, pause menu, scene loading, and UI slider bindings.
- `PlayManager.cs` — Spawns level leaves, tracks collected leaf progress, displays the win panel, and advances levels.
- `PlayerMovement.cs` — Rigidbody-based first-person movement and walk animation parameter updates.
- `PlayerHand.cs` — Camera look, rake swipe triggering, and hold-to-interact raycasting for picking up, dropping, and emptying bags.
- `Swiper.cs` — Applies directional physics impulses to leaves inside the active swipe hitbox.
- `AnimationEvents.cs` — Bridges animation clip events (`SwipeStart`, `SwipeEnd`, `PlayStepSound`, `PlaySwipeSound`) to gameplay/audio.
- `Bag.cs` — Collects leaves within range up to capacity and updates its world-space UI slider.
- `Trash.cs` — Counts leaves swept directly into the bin or dumped from a carried bag.
- `Credits.cs` — Unlocks cursor and stops gameplay ambient audio on the Credits screen.

## Third-Party Assets

This repository uses third-party asset packs under `Assets/ThirdParty/`:

- Acorn Bringer Assets (Simplistic Low Poly Nature)
- Cartoon low poly tree
- Gardening Tools Pack (26 PBR objects)
- LowPoly Fantasy Bags
- Palmov Island (Low Poly Houses Free Pack)
- Quantum Tek (Simple Menu)
- SpaceZeta Plastic Trash Bins
- TextMesh Pro

Refer to each package's original Asset Store / vendor terms before redistributing third-party assets.
