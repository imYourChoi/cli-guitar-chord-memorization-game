# CLI Guitar Chord Memorization Game

A command-line guitar chord memorization game built with **F# / .NET 10**.

You choose a difficulty level and answer 10 chord questions. Each question shows a chord name and a six-string fretboard diagram with exactly one pressed fret hidden. Enter the missing string number and fret number to score points.

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)  
  Verify with: `dotnet --version` (should show `10.x.x`)

### Run

```bash
# Windows
run.bat

# Unix / macOS
chmod +x run.sh
./run.sh

# Or directly
dotnet run
```

### Build

```bash
dotnet build
```

### Publish Self-Contained Binary

```bash
# Windows x64
dotnet publish -c Release -r win-x64 --self-contained

# Linux x64
dotnet publish -c Release -r linux-x64 --self-contained
```

---

## How to Play

### Fretboard Layout

Each question prints a six-string diagram. Strings are numbered 1-6, and frets are numbered 1-6 left-to-right:

```text
--------------------------------------------
           1   2   3   4   5   6
String 1: |-| |-| |-| |-| |-| |-|
String 2: |-| |-| |-| |-| |-| |-|
String 3: |-| |-| |-| |-| |-| |-|
String 4: |-| |o| |-| |-| |-| |-|
String 5: |-| |-| |-| |-| |-| |-|
String 6: |-| |-| |-| |-| |-| |-|
--------------------------------------------
```

`|o|` means a fret is pressed. `|-|` means a fret is not pressed, except that one hidden pressed fret is also displayed as `|-|`.

### Taking a Turn

1. The chord name and fretboard diagram are printed.
2. You are prompted for a string number: `Missing string number (1-6):`
3. You are prompted for a fret number: `Missing fret number (1-6):`
4. If either input is invalid, you are asked to try again.
5. If both numbers match the hidden pressed fret, your score increases by 1.
6. If the guess is wrong, the correct string and fret are printed.

### Difficulty Levels

| Difficulty | Question Mix                     | Chord Families                  |
| ---------- | -------------------------------- | ------------------------------- |
| **Easy**   | 10 easy questions                | A-G major, A-G minor            |
| **Medium** | 3 easy + 7 medium questions      | A7-G7, Amaj7-Gmaj7, Asus4-Gsus4 |
| **Hard**   | 3 easy/medium + 7 hard questions | Adim-Gdim, Am4-Gm4, Am7-Gm7     |

The same chord name does not appear twice in one 10-question game.

### Scoring & Ending

| Result          | Condition                                                 |
| --------------- | --------------------------------------------------------- |
| **Correct**     | The guessed string and fret match the hidden pressed fret |
| **Incorrect**   | Either the guessed string or guessed fret is wrong        |
| **Final score** | Printed after 10 questions as `Final score: N / 10`       |

---

## Example Session

```text
=== CLI Guitar Chord Memorization Game ===
Guess the missing pressed fret in each chord diagram.

Choose difficulty (easy, medium, hard): easy

============================================

Question 1 / 10
Chord: E minor
--------------------------------------------
           1   2   3   4   5   6
String 1: |-| |-| |-| |-| |-| |-|
String 2: |-| |-| |-| |-| |-| |-|
String 3: |-| |-| |-| |-| |-| |-|
String 4: |-| |o| |-| |-| |-| |-|
String 5: |-| |-| |-| |-| |-| |-|
String 6: |-| |-| |-| |-| |-| |-|
--------------------------------------------
One pressed fret is hidden as |-|.
Missing string number (1-6): 5
Missing fret number (1-6): 2
Correct! Score +1.
...
Final score: 7 / 10
```

---

## Project Structure

```text
cli-guitar-chord-memorization-game/
|-- GuitarChordGame.fsproj    # .NET 10 F# project file
|-- run.bat                   # Windows run script
|-- run.sh                    # Unix / macOS run script
|-- README.md
|-- requirements.md
|-- Domain.fs                 # Shared types, constants, and small constructors
|-- ChordLibrary.fs           # Easy, medium, and hard chord data
`-- Program.fs                # Input, rendering, question selection, scoring, entry point
```

### Key Types

```fsharp
// One fret that should be pressed for a chord
type PressedFret = { StringNumber: int; Fret: int }

// A chord name and all pressed frets in its shape
type Chord = { Name: string; PressedFrets: PressedFret list }

// Difficulty selected by the player
type Difficulty = Easy | Medium | Hard
```

### Module Overview

| Module         | Responsibility                                                                                        |
| -------------- | ----------------------------------------------------------------------------------------------------- |
| `Domain`       | Shared domain types, constants, divider strings, and chord constructors                               |
| `ChordLibrary` | Fixed chord tiers for easy, medium, and hard difficulties                                             |
| `Program`      | CLI prompts, input validation, diagram rendering, random question selection, scoring, and entry point |

---

## LLM Usage

I used an LLM while developing this project. The LLM was used to:

- create the initial F#/.NET 10 command-line game,
- add and revise chord difficulty lists,
- adjust question selection so repeated chord names do not appear in one game,
- tune medium and hard games so lower-difficulty chords appear in 30% of questions,
- improve terminal formatting for question and fretboard separators,
- split the implementation into `Domain`, `ChordLibrary`, and `Program` modules.

Several parts required manual clarification or correction through follow-up prompts. The first implementation used overlapping chord lists, so the difficulty tiers had to be changed to be exclusive internally while still allowing harder modes to include easier chords during play. The chord library also had to be revised to remove sharp and flat chord names and add chord families such as `maj7`, `sus4`, `dim`, `m4`, and `m7`. The README had to be rewritten again after comparing it with the example project's README structure.

The main point the LLM did not get right without guidance was the exact intended difficulty behavior. It first treated higher difficulties as simple larger chord pools; the final version instead uses a controlled mix where medium and hard include lower-difficulty chords for 30% of the 10 questions.

---

## Rules Summary

- Choose one difficulty: `easy`, `medium`, or `hard`.
- Answer exactly 10 chord questions.
- Each question shows one chord and a six-string fretboard diagram.
- Fret columns are numbered from 1 to 6.
- `|o|` means the fret is pressed.
- `|-|` means the fret is not pressed or is the hidden pressed fret.
- Exactly one pressed fret is hidden in each question.
- Enter a string number from 1 to 6 and a fret number from 1 to 6.
- Invalid input is rejected and asked again.
- Correct answers add 1 point.
- Wrong answers show the correct hidden string and fret.
- The same chord does not appear twice in one game.
- Medium and hard games include lower-difficulty chords for 30% of the questions.
- After 10 questions, the final score is printed out of 10.
