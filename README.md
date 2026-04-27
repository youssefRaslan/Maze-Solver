# 🧩 Maze Solver 

A Windows Forms application built with **C#** and **.NET 10** to visualize, execute, and compare popular pathfinding algorithms. The app provides a fully interactive UI where users can draw custom mazes, generate random solvable mazes, and watch AI algorithms find the shortest path in real-time.

![.NET Version](https://img.shields.io/badge/.NET-10.0-blue)
![Platform](https://img.shields.io/badge/Platform-Windows-lightgray)

## ✨ Features

- **Interactive Grid (15x15):** 
  - **Left-Click:** Toggle walls (obstacles).
  - **Right-Click:** Set the **Start** node (Green) and **Goal** node (Red).
- **Algorithm Visualizations:** 
  - Watch the algorithms search step-by-step.
  - Visited nodes are shown in **Blue**, and the final path is highlighted in **Yellow**.
  - Adjustable animation speed using the **Delay (ms)** control.
- **Pathfinding Algorithms:**
  - **Breadth-First Search (BFS):** Guarantees the shortest path.
  - **Depth-First Search (DFS):** Explores deeply before backtracking.
- **Algorithm Comparison:** 
  - Run the `Compare BFS & DFS` feature to run both algorithms without UI delay and instantly see a detailed comparison of **Time Taken**, **Nodes Visited**, and **Path Length**.
- **Solvable Maze Generator:** 
  - Instantly generates a random layout of obstacles, ensuring the path from Start to Goal is always solvable.
- **Clean Architecture:** 
  - Clear separation of concerns between UI handling and algorithmic logic (`MazeLogic.cs`).

## 🎮 How to Use

1. **Setup the Board:**
   - Use your mouse to draw walls or simply click **"Generate Maze"** to auto-generate a valid map.
   - Right-click cells to move the Start and Goal nodes if desired.
2. **Adjust Speed:**
   - Change the `Delay (ms)` value (0 - 1000ms) to make the animation faster or slower.
3. **Run an Algorithm:**
   - Click **Run BFS** or **Run DFS** to watch the algorithm explore the grid.
4. **Compare:**
   - Click **Compare BFS & DFS** for an instant computational stress test comparing the efficiency and results of both algorithms on your current maze.

## 🛠️ Tech Stack
- **Language:** C#
- **Framework:** .NET 10
- **UI:** Windows Forms (WinForms)

## 📂 Project Structure
- `Form1.cs` - Handles the UI tracking, rendering, input events, and visual updates asynchronously.
- `MazeLogic.cs` - A decoupled logic core handling node tracking, 2D arrays, graph verification, and the BFS/DFS loop operations.

## 🚀 Running Locally

1. Clone the repository:
