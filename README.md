# 🕵️‍♂️ The Logic Graph: Procedural Detective Prototype

A 3D investigation game prototype created in Unity, showcasing advanced programming concepts: procedural generation based on Graph Theory, Event-Driven architecture, and procedural text manipulation (basic NLP).

The game generates a completely new case every time the "New Game" button is pressed, creating a complex network of suspects, cross-referenced alibis, incriminating evidence (including false clues - *Red Herrings*), and a single possible logical solution.

---

## ✨ Technical Highlights

This project was developed with a strong focus on **Clean Architecture** and **Design Patterns**, making it perfect for demonstrating Mid-Level skills in C# and Unity:

* **Graph Theory (Directed Graphs):** The entire mystery is generated and stored as a directed graph (`LogicGraph`). Nodes represent Suspects, Locations, Items, and Time, while the edges (`LogicEdge`) represent the relationships between them (Statements, Evidence, Motives).
* **Procedural Text Generation (Context-Free Grammar):** Using a RegEx-based system (`TextResolver`), the game takes templates from the `GrammarDictionary` and dynamically populates them with data from the graph to generate forensic reports, CCTV footage, and unique statements for every playthrough.
* **Event-Driven Architecture (Observer Pattern):** The UI, input system, and game logic are completely decoupled. Visual interactions (e.g., drawing a string between two documents) emit events via the `GameEventManager`, which are listened to by the logic engine to verify the action's validity.
* **State Machine Pattern:** Game state management (`InvestigationState` vs `MindPalaceState`) is handled by a clean state machine (`GameStateManager`), allowing smooth transitions between the detective board and the mental reconstruction mode.
* **Custom Shaders (URP HLSL):** The logic error effect in the "Mind Palace" is achieved through a procedural shader (`HologramGlitch`) written specifically for the Universal Render Pipeline, which manipulates vertices and adds time-based chromatic aberrations.
* **Editor Scripting (Tooling):** The project includes custom tools for the Unity Editor (`DetectiveSetupTool`, `DetectivePrefabGenerator`) to automate the creation of visual assets (prefabs) and scene setup, optimizing the workflow.

---

## 📂 Project Structure (Clean Architecture)

The code is logically organized, respecting SOLID principles:

* `/Core` - Main managers and the State Machine (`MasterBootstrapper`, `CaseManager`).
* `/Model` - Fundamental data structures (`BaseNode`, `LogicEdge`, `LogicGraph`).
* `/Logic` - Rule validation engine and victory conditions (`VictoryValidator`, `LocationAlibiRule`).
* `/Events` - The global Event Bus (`GameEventManager`).
* `/ProceduralGeneration` - Algorithms that generate the mystery, false alibis, and the truth (`CaseGenerator`).
* `/ProceduralText` - The CFG system for generating text documents (`TextResolver`, `DocumentGenerator`).
* `/Visuals` - Any script that directly interacts with Unity, the UI, and 3D elements (`BoardInteractionManager`, `ProceduralAssetFactory`, `MindPalaceController`).
* `/Editor` - Extensions for the Unity Editor window (prefab generation).

---

## 🎮 How to Play

1. **Investigate the Board:** On your table are suspect photos, locations, weapons, and procedural documents. Left-click on a specific item to learn more about it.
2. **Connect the Clues:** Click and hold on an item to draw strings (Bezier Splines) between documents, locations, and suspects.
3. **Find the Contradictions:** If you try to create a connection that violates a law of physics or an alibi (e.g., a suspect cannot be in two places at the same time), the game will enter the **Mind Palace** mode. The board will levitate, the holograms will suffer a *Glitch* effect, and the wrong string will snap.
4. **Beware of Red Herrings:** The game intentionally generates circumstantial evidence for innocent characters. You must corroborate the **Time** of the crime with the **Weapon** and the **Location** to find the true culprit.
5. **Solve the Case:** Press the "Solve Case" button when you have correctly linked the Killer to the Victim, Location, and Murder Weapon. If you are right, you win!

---

## 🛠️ Setup and Installation

1. Clone this repository locally. *(Make sure you are using Unity 6 or a recent version compatible with URP).*
2. Open the project in **Unity Hub**.
3. (Optional, if anything visual is missing) Navigate in the top Unity menu to `Detective -> Auto-Setup Scene` and then to `Detective -> 2. Generate Aesthetic Prefabs`. This will regenerate the materials and procedural prefabs.
4. Open the main scene located at `Assets/Scenes/SceneMaster.unity`.
5. Press **Play** in the Editor! A completely new case will be generated instantly.

---
*Project developed with passion to demonstrate advanced programming techniques in Unity C#.*