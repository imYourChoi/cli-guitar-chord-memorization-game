module Program

open System
open Domain
open ChordLibrary

let random = Random()

let rec chooseDifficulty () =
    printf "Choose difficulty (easy, medium, hard): "
    let input = Console.ReadLine()

    match if isNull input then "" else input.Trim().ToLowerInvariant() with
    | "easy" | "1" -> Easy
    | "medium" | "2" -> Medium
    | "hard" | "3" -> Hard
    | _ ->
        printfn "Please enter easy, medium, or hard."
        chooseDifficulty ()

let rec readNumber prompt minValue maxValue =
    printf "%s" prompt
    let input = Console.ReadLine()
    let mutable value = 0

    if not (isNull input) && Int32.TryParse(input.Trim(), &value) then
        if value >= minValue && value <= maxValue then
            value
        else
            printfn "Please enter a number from %d to %d." minValue maxValue
            readNumber prompt minValue maxValue
    else
        printfn "Please enter a valid number."
        readNumber prompt minValue maxValue

let isPressedAt chord stringNumber fret hidden =
    chord.PressedFrets
    |> List.exists (fun pos ->
        pos.StringNumber = stringNumber
        && pos.Fret = fret
        && not (pos.StringNumber = hidden.StringNumber && pos.Fret = hidden.Fret))

let renderDiagram chord hidden =
    let fretLabels =
        [ displayedMinFret .. displayedMaxFret ]
        |> List.map (fun fret -> sprintf " %d " fret)
        |> String.concat " "

    printfn "%s" diagramDivider
    printfn "          %s" fretLabels

    for stringNumber in 1 .. 6 do
        let cells =
            [ displayedMinFret .. displayedMaxFret ]
            |> List.map (fun fret -> if isPressedAt chord stringNumber fret hidden then "|o|" else "|-|")
            |> String.concat " "

        printfn "String %d: %s" stringNumber cells

    printfn "%s" diagramDivider

let chooseRandom items =
    let index = random.Next(List.length items)
    List.item index items

let shuffled items =
    items
    |> List.sortBy (fun _ -> random.Next())

let takeRandom count chords =
    chords
    |> shuffled
    |> List.truncate count

let questionChordsFor difficulty =
    match difficulty with
    | Easy ->
        takeRandom questionCount easyChords
    | Medium ->
        (takeRandom lowerDifficultyQuestionCount easyChords)
        @ (takeRandom selectedDifficultyQuestionCount mediumChords)
        |> shuffled
    | Hard ->
        (takeRandom lowerDifficultyQuestionCount (easyChords @ mediumChords))
        @ (takeRandom selectedDifficultyQuestionCount hardChords)
        |> shuffled

let makeQuestion chord =
    let hidden = chooseRandom chord.PressedFrets
    chord, hidden

let playQuestion number chord hidden =
    printfn ""
    printfn "%s" questionDivider
    printfn ""
    printfn "Question %d / %d" number questionCount
    printfn "Chord: %s" chord.Name
    renderDiagram chord hidden
    printfn "One pressed fret is hidden as |-|."

    let guessedString = readNumber "Missing string number (1-6): " 1 6
    let guessedFret =
        readNumber
            (sprintf "Missing fret number (%d-%d): " displayedMinFret displayedMaxFret)
            displayedMinFret
            displayedMaxFret

    if guessedString = hidden.StringNumber && guessedFret = hidden.Fret then
        printfn "Correct! Score +1."
        1
    else
        printfn "Incorrect. Correct answer: string %d, fret %d." hidden.StringNumber hidden.Fret
        0

let playGame difficulty =
    difficulty
    |> questionChordsFor
    |> List.mapi (fun index chord -> index + 1, makeQuestion chord)
    |> List.sumBy (fun (number, (chord, hidden)) ->
        playQuestion number chord hidden)

[<EntryPoint>]
let main _ =
    printfn "=== CLI Guitar Chord Memorization Game ==="
    printfn "Guess the missing pressed fret in each chord diagram."
    printfn ""

    let difficulty = chooseDifficulty ()
    let score = playGame difficulty

    printfn ""
    printfn "Final score: %d / %d" score questionCount
    0
