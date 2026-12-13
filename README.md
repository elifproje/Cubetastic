
# 3D Cube Runner – Multi-Level Expansion

A 3D endless-style obstacle-dodging runner game developed with **Unity** and **C#**. Built as an expanded version of Brackeys' foundational Unity beginner game tutorial, this project introduces a progressive 4-level structure, distinct visual themes per stage, dynamic physics-based hazards, and layered obstacle mechanics.

---

## 🎮 Gameplay & Level Progression

The game consists of **4 distinct levels**, where each stage builds upon the mechanics of the previous one by introducing new obstacle types and visual color palettes:

### Level 1 – Classic Rectangular Obstacles
* **Mechanics:** Features classic rectangular block obstacles positioned along the track.
* **Rules:** Colliding with any rectangular obstacle triggers a game over and restarts the level.

![Level 1 Gameplay](level1.png)

---

### Level 2 – Incoming Sphere Hazards
* **Mechanics:** Introduces large spheres rolling toward the player alongside the existing rectangular blocks.
* **Rules:** The spheres act as dynamic physical distractors/pushers—touching them does **not** cause a game over; only colliding with the rectangular obstacles restarts the run.

![Level 2 Gameplay](level2.png)

---

### Level 3 – Falling Overhead Obstacles
* **Mechanics:** Combines all previous hazards with dynamic obstacles dropping from above onto the track.
* **Rules:** Both the rectangular blocks and the falling overhead obstacles are lethal upon contact.

![Level 3 Gameplay](level3.png)

---

### Level 4 – Ground-Level Hazards
* **Mechanics:** Adds low-profile ground obstacles directly onto the path in addition to all hazards from earlier levels.
* **Rules:** Touching the ground obstacles—along with the rectangular and falling obstacles—causes an immediate restart, requiring precise timing and spatial awareness.

![Level 4 Gameplay](level4.png)

---

## 🛠️ Built With
* **Engine:** Unity (3D)
* **Language:** C#
* **Base Foundation:** Expanded upon Brackeys' *How to make a Video Game* Unity tutorial series with custom level design, multi-stage material/skybox theming, and scripted obstacle behaviors.

---

## 🎯 Controls
* **A / D** or **Left / Right Arrow Keys** – Steer the cube horizontally across the track
