# Sparrow's Peak

A 2.5D physics-based platformer and aerial action game where you guide an agile mountain sparrow across sunlit peaks and quiet waterways. Master flight, manage your stamina, drop explosive eggs, and unleash resonant sound waves to clear your path.

---

## Gameplay & Character

> *Small in size yet built for the heights, this little sparrow traverses sunlit slopes and misty waters with effortless grace. Whenever it chirps, its voice echoes outward in visible sound waves capable of knocking down any rival in its path, allowing it to clear the way.*

### Core Mechanics
* **Flight & Aerial Control:** Thrust upward against gravity while managing a shared stamina pool that regenerates faster on the ground than in mid-air.
* **Directional Dash:** Trigger a burst of horizontal momentum that temporarily suspends gravity for precise air-dodging and gap-crossing.
* **Resonant Chirp (Sound Waves):** Emit visible sound waves to knock back and defeat enemies along your route.
* **Explosive Eggs:** Drop timed/explosive eggs mid-flight with inherited horizontal inertia and collision-safe spawning.

---

## Controls

| Action | Input |
| :--- | :--- |
| **Move** | `A` / `D` |
| **Fly** | `Space` |
| **Dash** | `Shift` |
| **Drop Egg** | `E` |
| **Shoot a Sound Wave** | `Left Click` |

---

## Technical Highlights

* **Engine & Rendering:** Built in Unity using the Universal Render Pipeline (URP) with unified quality profiles (`PC_RPAsset`) across desktop and WebGL builds, utilizing Depth Textures and calibrated HDR Bloom.
* **Input System:** Powered by Unity's New Input System (`InputAction` callbacks and polling) for responsive ground-to-air transitions.
* **Physics & Stamina Architecture (`PlayerMovement.cs`):**
  * Custom gravity suspension during dashes (`TryStartDash`, `ProcessDash`, `EndDash`) with velocity damping upon exit.
  * Dynamic stamina drain and context-aware regeneration (`groundRegenRate` vs. `airRegenRate`) integrated with `MicroBar` UI feedback.
* **Projectile & Egg Spawning (`DropEgg`):**
  * Uses `Physics.IgnoreCollision` upon instantiation to prevent self-collisions and zeros out vertical velocity inheritance (`inheritedVel.y = 0f`) for predictable drop arcs.

---

## Project Structure

```text
Assets/
├── Audio/           # Sound effects and background audio clips
├── Prefabs/         # Player, explosive eggs, sound waves, enemies, and environment prefabs
├── Scenes/          # Main playable levels and menus
├── Scripts/         # Core gameplay logic (PlayerMovement, PlayerShooting, AudioManager, etc.)
└── Settings/        # URP pipeline assets and quality configurations
```

---

## Building & Running (WebGL / Desktop)

1. Clone the repository and open the project in **Unity** (URP template).
2. Open **File > Build Profiles** (or **Build Settings**) and select **WebGL** or **PC, Mac & Linux Standalone**.
3. Ensure **Project Settings > Quality** maps the active build target to the **PC** quality level (`PC_RPAsset`) so depth-based water shaders and post-processing render consistently.
4. Click **Build** (or **Build and Run**). For **itch.io**, zip the contents of the WebGL output folder directly so `index.html` sits at the root of the archive.
