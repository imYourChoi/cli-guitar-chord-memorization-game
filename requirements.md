**Project Title**: CLI Guitar Chord Memorization Game

**Overview**:
This project is a command-line game that helps the user memorize guitar chord shapes. The game shows the name of a guitar chord and displays its fretboard pattern, but one pressed fret is hidden. The user must guess the missing string number and fret number. The game has three difficulty levels: easy, medium, and hard. The user will answer 10 chord questions, and the game will show the final score at the end.

**Requirements**:

1. When the game starts, the user will choose one difficulty level: easy, medium, or hard.

2. Each difficulty level will have a fixed list of guitar chords.
   - Easy will include simple open chords such as C, D, E, G, A, Am, Em.
   - Medium will include slightly harder chords such as Dm, F, B7, C7, G7.
   - Hard will include harder chord shapes such as Bm, F#m, Cm, Gm, and barre-style chords.

3. After the difficulty is selected, the game will show 10 chord questions one at a time. The game will show the next question only after the user answers the current question.

4. For each question, the game will display the chord name and a six-line fretboard diagram. Each line represents one guitar string, numbered from 1 to 6.

5. In the fretboard diagram, `|o|` represents a fret that should be pressed, and `|-|` represents a fret that is not pressed.

6. For each chord question, exactly one pressed fret from the correct chord shape will be omitted from the diagram. The omitted position will be displayed as `|-|`, just like an unpressed fret, so the user must guess which string and fret are missing.

7. The user must guess the omitted pressed fret by entering two numbers:
   - First, the user enters the string number.
   - Second, the user enters the fret number.

8. If the user enters the correct string number and fret number, the game will print a success message and increase the score by 1.

9. If the user enters the wrong string number or fret number, the game will print the correct answer and the score will not increase.

10. If the user enters an invalid input, such as a non-number, a string number outside 1 to 6, or a fret number outside the displayed fret range, the game will ask the user to enter the input again.

11. After each question, the game will move to the next chord question.

12. After 10 chord questions, the game will end and print the user’s final score out of 10.

13. The game will not require graphics, sound, or external files. It will run entirely in the terminal.

**Example Interaction**:
The game asks the user to choose a difficulty level. The user enters `easy`. The game shows the chord name `C major` and displays a six-line fretboard diagram. One pressed fret is omitted and is displayed as `|-|` just like an unpressed fret. The user first enters `2` as the string number, then enters `1` as the fret number. If the hidden note was string 2, fret 1, the game prints that the answer is correct and increases the score. Then the game shows the next chord. After 10 questions, the game prints the final score, such as `Final score: 7 / 10`.
