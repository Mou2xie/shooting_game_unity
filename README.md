# Project: Tenzin's Army

## 1. Overview

Tenzin's Army is a fast-paced, 2D top-down survival shooter built with Unity. Survive endless waves of enemies, collect experience orbs, and upgrade your abilities to become an unstoppable force.

## 2. Project Introduction

### The Problem
In the popular genre of "survivor-like" games, player engagement hinges on a compelling and ever-escalating sense of power. The core challenge is to design a gameplay loop that is easy to learn, yet offers deep, strategic choices that make each playthrough feel unique and rewarding. The player must feel a tangible sense of growth, from being weak and vulnerable to becoming an overwhelming force against a growing horde.

### The Vision
Tenzin's Army was conceived as an answer to this challenge. It's a minimal-scope project designed to showcase core game development principles: robust player controls, scalable enemy AI, a modular upgrade system, and performance-conscious programming. The goal was to create a tight, polished, and infinitely replayable experience that serves as a strong foundation for a feature-rich game, demonstrating a strong understanding of both game design and technical execution.

## 3. Core Features

- **Dynamic Player Control**: Responsive top-down movement and aiming.
- **Wave-Based Enemy Spawning**: Face increasingly difficult waves of enemies that spawn at strategic locations.
- **Enemy AI**: Enemies intelligently track and chase the player.
- **Shooting & Projectiles**: A simple yet effective shooting mechanic forms the core of the combat.
- **Health and Damage System**: Both player and enemies have health, with clear visual feedback for damage taken (`HitFlash` effect).
- **RPG-Lite Progression**:
    - **Experience Orbs**: Defeated enemies drop experience orbs (`UpgradeOrb.cs`).
    - **Leveling Up**: Collecting orbs allows the player to level up their weapon's fire rate and damage (`PlayerUpgrade.cs`).
- **UI & Player Feedback**:
    - **Health Bars**: Clear, non-intrusive health bars for both the player and enemies.
    - **Wave Counter**: UI display for the current wave number (`WaveUI.cs`).
    - **Kill Counter**: Track your efficiency with a kill count display (`KillCounter.cs`).
- **Game State Management**: Smooth transitions between the main menu, gameplay, and game-over screens (`MenuController.cs`, `GameOverController.cs`).
- **Audio Feedback**: A singleton `SoundManager` provides sound effects for key game events like shooting, taking damage, and enemy deaths.

## 4. Tech Stack

- **Game Engine**: Unity 2022.3 (or newer)
- **Programming Language**: C#
- **IDE**: Visual Studio
- **Core Unity APIs**:
    - `Rigidbody2D` for physics-based movement.
    - `MonoBehaviour` lifecycle methods for game logic (`Update`, `FixedUpdate`, `Awake`).
    - `Coroutines` for handling time-based logic like hit flashes and wave transitions.
    - `ScriptableObjects` (potential use for defining enemy/upgrade stats in a scalable way).
    - Unity's UI Toolkit / UGUI for all in-game user interfaces.
- **Design Patterns**:
    - **Singleton**: Used for the `SoundManager` to ensure a single, globally accessible instance.
    - **Object Pooling (Conceptual)**: The design of the `Bullet` and `EnemySpawner` lends itself to object pooling to manage memory and performance, a key consideration for this genre.
    - **Observer Pattern**: The `Health` script implicitly uses events (like `OnDeath`) to notify other systems (like `KillCounter` or `UpgradeOrb` spawner) without being tightly coupled.

## 5. How to Run

1.  **Clone the repository**:
    ```sh
    git clone https://github.com/Mou2xie/shooting_game_unity.git
    ```
2.  **Open in Unity Hub**:
    - Open Unity Hub.
    - Click "Add" and select the cloned repository folder.
    - Open the project with a compatible Unity Editor version (e.g., Unity 2022.3.x).
3.  **Run the game**:
    - Once the project is open, locate the main game scene in the `Assets` folder (e.g., `MainScene` or `GameScene`).
    - Double-click the scene file to open it.
    - Press the **Play** button at the top of the editor.

## 6. Highlights & Reflections

This project served as an excellent exercise in disciplined game architecture and performance-oriented development.

### Technical Challenges & Solutions

-   **Performance at Scale**: A key challenge in this genre is maintaining performance as the number of on-screen entities (enemies, projectiles, VFX) grows exponentially.
    -   **Problem**: Instantiating and destroying hundreds of `Bullet` and `Enemy` GameObjects per second leads to CPU spikes and garbage collection hitches.
    -   **Solution**: The architecture is designed with **object pooling** in mind. While not fully implemented in this version, the `EnemySpawner` and `PlayerShoot` scripts can be easily extended to request and release objects from a pool instead of creating/destroying them. This is a critical optimization that I would prioritize in a production environment.

-   **Decoupled & Modular Architecture**: To avoid "spaghetti code," a focus was placed on making scripts self-contained and reusable.
    -   **Example**: The `Health.cs` script is a universal component. It can be attached to any GameObject (player, enemy, destructible environment) to give it health, without any modifications. It uses a C# `Action` (`OnDeath`) to broadcast its death event, allowing other systems like `KillCounter` or `PlayerUpgrade` to subscribe and react without a direct reference. This demonstrates a practical application of the **Observer pattern**.

-   **Game Feel ("Juice")**: A game's perceived quality is highly dependent on player feedback.
    -   **Implementation**: Small details were implemented to make the game feel responsive. The `HitFlash.cs` script provides immediate visual confirmation when a target is hit. The `SoundManager` provides crucial audio cues for actions and events. Player and enemy animations are handled separately (`PlayerAnimation`, `EnemyAnimation`) to provide clear state communication.

### Future Planning

This project has a solid foundation that can be expanded in several directions:

-   **Deeper Upgrade System**: Introduce a wider variety of upgrades, such as multi-shot, piercing bullets, player-orbiting shields, or passive stat boosts (movement speed, health regen). This could be managed via a `ScriptableObject`-based system for easy design and iteration.
-   **More Enemy Variety**: Add new enemy types with unique behaviors (e.g., ranged attackers, high-health tanks, fast-moving swarmers) to create more complex and strategic gameplay scenarios.
-   **Boss Fights**: Implement timed boss encounters at the end of specific waves to act as skill checks and break up the gameplay loop.
-   **Data Persistence**: Save high scores, player stats, and unlocked achievements using `PlayerPrefs` or a JSON-based serialization system.
