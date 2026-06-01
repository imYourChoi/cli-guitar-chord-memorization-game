module Domain

type PressedFret = { StringNumber: int; Fret: int }
type Chord = { Name: string; PressedFrets: PressedFret list }
type Difficulty = Easy | Medium | Hard

let displayedMinFret = 1
let displayedMaxFret = 6
let questionCount = 10
let lowerDifficultyQuestionCount = questionCount * 30 / 100
let selectedDifficultyQuestionCount = questionCount - lowerDifficultyQuestionCount
let questionDivider = String.replicate 44 "="
let diagramDivider = String.replicate 44 "-"

let pressed stringNumber fret = { StringNumber = stringNumber; Fret = fret }
let chord name frets = { Name = name; PressedFrets = frets }
