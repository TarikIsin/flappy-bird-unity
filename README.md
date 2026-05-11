# 🐦 Flappy Bird — Unity 2D

A simple Flappy Bird clone built with Unity 2D. Press **Space** to flap, dodge the pipes, and survive as long as possible!

---

## 🎮 Gameplay

- Press **Space** to flap the bird upward
- Avoid hitting the pipes, the top edge, and the bottom edge
- Each pipe you pass through earns you **1 point**
- Hit anything → Game Over

---

## 🛠️ Built With

- **Unity** (2D)
- **C#**
- **Unity Input System** (New)
- **TextMeshPro** (UI text)

---

## 📁 Project Structure

```
Assets/
├── Scripts/
│   ├── BirdScript.cs         # Player controls and collision detection
│   ├── LogicScript.cs        # Score, game over, and scene management
│   ├── PipeMiddleScript.cs   # Detects when bird passes through pipes
│   ├── PipeMoveScript.cs     # Moves pipes to the left and destroys them off-screen
│   └── PipeSpawnScript.cs    # Spawns pipes at random heights on a timer
├── Prefabs/
│   └── Pipe                  # Pipe prefab (top + bottom + middle trigger)
├── Scenes/
│   └── GameScene
└── ...
```

---

## ⚙️ Script Overview

### `BirdScript.cs`
Controls the bird. Listens for Space input using the New Input System and applies an upward velocity to the Rigidbody2D. Triggers game over on any collision.

### `LogicScript.cs`
Handles score tracking, updates the score UI via TextMeshPro, shows the game over screen, and pauses/resumes time (`Time.timeScale`).

### `PipeMiddleScript.cs`
A trigger zone placed between the top and bottom pipes. Awards 1 point when the bird (Layer 3) passes through it.

### `PipeMoveScript.cs`
Moves each pipe GameObject to the left every frame. Destroys the pipe once it passes the dead zone (off-screen).

### `PipeSpawnScript.cs`
Spawns pipe prefabs at a fixed interval (`spawnRate`) at a random Y position within configurable `minY` / `maxY` bounds.

---

## 🚀 Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/your-username/flappy-bird-unity.git
   ```
2. Open the project in **Unity 2022.3+** (or your version)
3. Open `Assets/Scenes/GameScene`
4. Press **Play**

---

## 🎛️ Configurable Values (Inspector)

| Script | Field | Default | Description |
|---|---|---|---|
| `BirdScript` | `flapStrength` | `5` | How high the bird jumps per flap |
| `PipeMoveScript` | `moveSpeed` | `5` | How fast pipes move left |
| `PipeMoveScript` | `deadZone` | `-45` | X position where pipes get destroyed |
| `PipeSpawnScript` | `spawnRate` | `2` | Seconds between pipe spawns |
| `PipeSpawnScript` | `minY` | `-3` | Lowest possible pipe spawn height |
| `PipeSpawnScript` | `maxY` | `3` | Highest possible pipe spawn height |

---

## 📋 Requirements

- Unity **2022.3** or newer
- **Input System** package installed (`Window → Package Manager`)
- **TextMeshPro** package installed

---

## 📄 License

This project is open source and available under the [MIT License](LICENSE).
