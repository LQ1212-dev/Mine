# 🧩 MineSweeper WPF (MVVM)

A modern implementation of the classic **Minesweeper** game built using **C# and WPF** following the **MVVM (Model-View-ViewModel)** pattern.

---

## 🚀 Features

### 🎮 Core Gameplay

* Classic Minesweeper mechanics
* Left click to reveal cells
* Right click to place/remove flags 🚩
* Auto-reveal (Flood Fill) for empty cells

### 🧠 Smart Logic

* **First Click Safe** (never hit a bomb on the first click)
* Safe zone (3x3 area) around the first click
* Dynamic difficulty levels:

  * Easy (8x8)
  * Medium (10x10)
  * Hard (16x16)

### 📊 Score System

* Score based on:

  * Opened cells
  * Correct flags
  * Time penalty
* Real-time score updates

### ⏱ Timer

* Tracks game duration
* Affects final score

### 🏆 High Score

* Persistent high score stored locally (`highscore.txt`)
* Automatically updated when beaten

### 🚩 Flag Management

* Limited number of flags
* Remaining flags counter

---

## 🖥️ UI Features

* Responsive grid using `UniformGrid`
* Dynamic window resizing based on grid size
* Clean and minimal design
* Color-coded numbers:

  * 1 → Blue
  * 2 → Green
  * 3 → Red
* Emoji-based visuals:

  * 💣 Bomb
  * 🚩 Flag

---

## 🧱 Architecture

The project follows **MVVM pattern**:

```
MineSweeper/
│
├── Models/
│   └── Cell, Board
│
├── ViewModels/
│   ├── MainViewModel
│   └── CellViewModel
│
├── Services/
│   └── GameService
│
├── Helpers/
│   ├── RelayCommand
│   └── Difficulty enum
│
└── Views/
    └── MainWindow.xaml
```

### 🔹 Responsibilities

* **Model**

  * Holds game data (Cell, Board)

* **ViewModel**

  * Handles UI logic and state
  * Commands (Click, RightClick, Restart)

* **Service**

  * Game logic (mine placement, reveal, flood fill)

* **View (XAML)**

  * UI rendering and bindings

---

## ⚙️ How It Works

### 🔥 First Click Safe

* The board is initialized **without mines**
* Mines are generated **after the first click**
* A safe zone is created around the clicked cell

### 🌊 Flood Fill

* When a cell with `0 adjacent mines` is revealed:

  * Neighbor cells are automatically revealed recursively

---

## 🛠️ Technologies Used

* C# (.NET)
* WPF (Windows Presentation Foundation)
* MVVM Pattern
* ICommand (RelayCommand)
* DispatcherTimer

---

## ▶️ Getting Started

1. Clone the repository
2. Open in Visual Studio
3. Build and run the project

---

## 🎯 Future Improvements

* 🧠 AI solver (auto-play)
* 🎮 Chording (open surrounding cells)
* 🌙 Dark mode
* 💥 Animations
* 🔊 Sound effects
* 🏆 Leaderboard system

---

## 📌 Notes

* Designed for learning and practicing:

  * MVVM architecture
  * WPF binding & UI
  * Game logic design

---

## 👨‍💻 Author

Built as a learning + portfolio project.

---

## ⭐ If you like this project

Give it a ⭐ and feel free to extend it!
