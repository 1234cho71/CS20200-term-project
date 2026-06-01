module Puzzle8.Program

open System

let goal = [| 1; 2; 3; 4; 5; 6; 7; 8; 0 |]

let rng = Random()

/// Index of the blank space 
let blankIndex (board: int[]) = Array.findIndex (fun v -> v = 0) board

/// Print the move count followed by the 3x3 board. The blank is shown as "_".
let displayBoard (board: int[]) (moves: int) =
    printfn ""
    printfn "Moves: %d" moves
    for r in 0 .. 2 do
        let row =
            [ for c in 0 .. 2 ->
                let v = board.[r * 3 + c]
                if v = 0 then "_" else string v ]
        printfn "%s" (String.concat " " row)
    printfn ""

// ---------------------------------------------------------------------------
// Moves
// ---------------------------------------------------------------------------
// Eirection names which adjacent tile slides INTO the blank space:
//   w (up)    : the tile BELOW the blank slides up    -> valid unless blank is in the bottom row
//   s (down)  : the tile ABOVE the blank slides down  -> valid unless blank is in the top row
//   a (left)  : the tile to the RIGHT slides left     -> valid unless blank is in the rightmost column
//   d (right) : the tile to the LEFT slides right     -> valid unless blank is in the leftmost column
// Returns Some newBoard if the move is valid, or None if it would move a tile outside the board boundary.
let tryMove (board: int[]) (dir: char) : int[] option =
    let bi = blankIndex board
    let row, col = bi / 3, bi % 3
    let target =
        match dir with
        | 'w' -> if row < 2 then Some (bi + 3) else None  // tile below
        | 's' -> if row > 0 then Some (bi - 3) else None  // tile above
        | 'a' -> if col < 2 then Some (bi + 1) else None  // tile to the right
        | 'd' -> if col > 0 then Some (bi - 1) else None  // tile to the left
        | _   -> None
    match target with
    | Some ti ->
        let nb = Array.copy board
        nb.[bi] <- nb.[ti]
        nb.[ti] <- 0
        Some nb
    | None -> None

/// Produce a solvable starting board by (apply random valid moves to the goal state)
let generateBoard () =
    let dirs = [| 'w'; 'a'; 's'; 'd' |]
    let mutable board = Array.copy goal
    for _ in 1 .. 1000 do
        match tryMove board (dirs.[rng.Next dirs.Length]) with
        | Some nb -> board <- nb
        | None -> ()
    board

let isGoal (board: int[]) = board = goal

// ---------------------------------------------------------------------------
// Game loop
// ---------------------------------------------------------------------------
[<EntryPoint>]
let main _ =
    // Shuffle, re-shuffling on the (unlikely) chance we land on the goal.
    let mutable board = generateBoard ()
    while isGoal board do
        board <- generateBoard ()

    let mutable moves = 0
    let mutable running = true

    printfn "CLI 8-puzzle"
    printfn "Slide tiles with w/a/s/d. Press q to quit."
    displayBoard board moves

    while running do
        printf "Enter move (w/a/s/d) or q to quit: "
        match Console.ReadLine() with
        | null ->
            // End of input stream: behave as quit.
            printfn "Game over. You made %d moves." moves
            running <- false
        | line ->
            match line.Trim() with
            | "q" ->
                printfn "Game over. You made %d moves." moves
                running <- false
            | ("w" | "a" | "s" | "d") as cmd ->
                match tryMove board cmd.[0] with
                | Some nb ->
                    board <- nb
                    moves <- moves + 1
                    displayBoard board moves
                    if isGoal board then
                        printfn "Congratulations! You solved the puzzle in %d moves." moves
                        running <- false
                | None ->
                    printfn "Invalid move. Try again."
            | _ ->
                printfn "Invalid input. Please enter w, a, s, d, or q."
    0