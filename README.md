# CLI 8-puzzle (CS20200-term-project)

A command-line sliding 8-puzzle game written in F# (.NET 10). You are given a
3×3 grid with tiles numbered 1–8 and one blank space. Slide tiles into the blank
space to arrange them in order, with the blank ending in the bottom-right corner.

## Requirements (.NET 10)

You need the **.NET 10 SDK** installed. Check with:

```bash
dotnet --version    # should print 10.x.x
```

If it is not installed, get it from https://dotnet.microsoft.com/download/dotnet/10.0
(or, on Ubuntu, `sudo apt-get install dotnet-sdk-10.0`).

## How to run

From the repository root:

```bash
dotnet run --project Puzzle8
```
Alternatively, change into the project folder and run it directly:

```bash
cd Puzzle8
dotnet run
```

The first run will restore packages and compile, which may take a few seconds.

## How to play

- The board is shown at the start and after every move. The blank space is shown
  as an underscore (`_`). The current move count is shown above the board.
- Enter one of four directions to slide the **adjacent tile into the blank space**:
  - `w` — the tile **below** the blank **slides up** into the blank
  - `s` — the tile **above** the blank **slides down** into the blank
  - `a` — the tile to the **right** of the blank **slides left** into the blank
  - `d` — the tile to the **left** of the blank **slides right** into the blank
- If a move would push a tile outside the board, the board does not change and
  the game prints `Invalid move. Try again.`
- Any input other than `w`, `a`, `s`, `d`, or `q` prints
  `Invalid input. Please enter w, a, s, d, or q.` and waits for another input.
- Enter `q` at any time to quit. The game prints `Game over. You made N moves.`
- When the board reaches the goal state (1–8 in order, blank in the bottom-right),
  the game prints `Congratulations! You solved the puzzle in N moves.` and exits.

The starting board is always randomly shuffled and is guaranteed to be solvable
(it is produced by applying random legal moves to the solved board).


## Notes on the requirement document

- In the proposal PDF, the section describing the example play-through was mistakenly given the heading Requirements: a second time. That section is the Example Interaction, not a set of requirements. This is only a typo in the heading and the wording and the actual nine requirements are unchanged. This note is provided purely for the reviewer's reference.

No functional requirements were added, removed, or modified.

## Use of Large Language Models

- **Used LLM:** claude Opus 4.8
- **What the LLM was used for:** designing the program structure, brainstorming an approach for generating a random board that is always solvable, assisting with the F# implementation, and helping with debugging.
- **What had to be reprompted or manually checked:** the meaning of the w/a/s/d directions. I intended each key to slide the adjacent tile in that direction, but the LLM initially misunderstood it as the blank space moving in that direction, so I had to correct it to match my intended behavior.
- **The main point that the LLM was not able to do correctly:**
  there was no single feature the LLM ultimately failed at. The game is small and the requirements were already clearly defined, so apart from the direction semantics described above there was no major point of failure.