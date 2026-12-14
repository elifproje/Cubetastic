# 3D Cube Runner – Multi-Level Expansion

A 3D endless-style obstacle-dodging runner game developed with **Unity** and **C#**. Built as an expanded version of Brackeys' foundational Unity beginner game tutorial, this project introduces a progressive 4-level structure, distinct visual themes per stage, dynamic physics-based and scripted obstacle behaviors, and layered hazard mechanics.

---

## 🎮 Gameplay & Level Progression

The game consists of **4 distinct levels**, where each stage builds upon the mechanics of the previous one by introducing new obstacle types, dynamic movement behaviors, and custom color palettes:

### Level 1 – Classic Rectangular Obstacles
* **Mechanics:** Features classic rectangular block obstacles positioned along the track.
* **Rules:** Colliding with any rectangular obstacle triggers a game over and restarts the level.

<img width="447" height="302" alt="level 1" src="https://github.com/user-attachments/assets/6756855b-0473-48a7-8cc7-76c177350b2f" />

---

### Level 2 – Incoming Sphere Hazards
* **Mechanics:** Introduces large spheres rolling toward the player alongside the existing rectangular blocks.
* **Rules:** The spheres act as dynamic physical distractors/pushers—touching them does **not** cause a game over; only colliding with the rectangular obstacles restarts the run.

<img width="454" height="294" alt="level 2" src="https://github.com/user-attachments/assets/d1659fa5-288a-455b-906d-fe331cc02d08" />

---

### Level 3 – Falling & Sliding Surface Obstacles
* **Mechanics:** Combines all previous hazards with obstacles dropping from above and **horizontally sliding obstacles moving across the platform surface** via sine-wave interpolation.
* **Rules:** Colliding with the rectangular blocks, falling overhead obstacles, or sliding surface hazards results in an immediate restart.


<img width="451" height="294" alt="level 3" src="https://github.com/user-attachments/assets/a04853b2-3dca-4e75-8c0e-46c99a73bb45" />

---

### Level 4 – Dynamic Rising & Expanding Ground Hazards
* **Mechanics:** Adds **animated ground-level hazards that periodically rise and expand across the track surface** before returning to their original size, requiring precise timing to navigate around narrowing gaps.
* **Rules:** Touching the rising ground hazards—along with all obstacles from earlier levels—triggers a game over and restarts the level.

<img width="450" height="295" alt="level 4" src="https://github.com/user-attachments/assets/a9bcd81c-5e39-4f14-a3bb-f4cc35760d8e" />
---

## 🛠️ Built With
* **Engine:** Unity (3D)
* **Language:** C#
* **Key Implementations:** Custom C# scripts for sinusoidal surface obstacle sliding (`ObstacleMovement`), procedural ground hazard scaling/elevation (`GroundObstacleExpand`), multi-stage material & skybox theming, and progressive level design expanded upon Brackeys' *How to make a Video Game* Unity tutorial series.

---

## 🎯 Controls
* **A / D**  – Steer the cube horizontally across the track
