I3E ASG 1

## About the Game
A 3D first-person puzzle game built in Unity where the player explores an environment, solves puzzles, collects items, and reaches the ending goal.

---

## How to Run the Application

### Platform & Requirements
- **Platform:** Windows / Mac / Linux
- **Engine:** Unity 6 (6000.4.3f1)
- **Input System:** Unity New Input System Package
- **Hardware:** Standard PC/Mac — no special hardware required

### How to Run
1. Open the project in **Unity 6**
2. Open the scene: `Assets/Scenes/SampleScene.unity`
3. Press the **Play** button in Unity to run the game
---

## Key Controls

| Action | Key |
|---|---|
| Move | W / A / S / D |
| Look Around | Mouse |
| Interact (pick up key, open door) | E |
| Jump | Space |

---

## Game Puzzles & Answer Key

### Puzzle 1 — Coloured Box Puzzle
Push the three moveable coloured boxes onto their matching coloured platforms.
- **Pink box** → Pink platform
- **Red box** → Red platform
- **Blue box** → Blue platform

✅ When all three boxes are on the correct platforms, the **collectibles will appear**.

---

### Puzzle 2 — Collectibles (Points)
Collect all the collectibles that appear after solving the box puzzle. Each collectible gives **1 point**.
- You need **9 points** to unlock the points door.
- Walk into each collectible to collect it.

✅ Once you have 9 points, press **E** near the points door to open it.

---

### Puzzle 3 — Key & Door
Find the **key** hidden in the scene. Press **E** near it to pick it up.
- Once you have the key it will show in your **inventory (top right)**.
- Press **E** near the key door to open it.

✅ The key door will only open if you are carrying the key.

---

### Puzzle 4 — Pressure Plate & Plank
Step on the **pressure plate** to make a plank bridge appear for **10 seconds**.
- Cross the plank quickly before it disappears.
- There are **two plates** — one on each side — so you can come back.

✅ If you fall into the lava, you will respawn at the respawn point.

---

### Final Goal
Touch the **winning door** at the end of the game to trigger the winning screen!

---

## Limitations & Known Bugs
- The plank bridge disappears after 10 seconds even if the player is still on it — fall into lava triggers respawn
- Audio may not play if the audio listener is missing from the scene
- The key door can be opened and closed repeatedly once the key is collected

---

## References & Credits

### Assets & Models
- **Starter Assets (First Person Controller):** Unity Technologies — Unity Asset Store
- **TextMesh Pro:** Unity Technologies (built-in package)
- **Key Model:**  Key and Lock by CG cell

### Audio
- From the audio pack in week 6 
