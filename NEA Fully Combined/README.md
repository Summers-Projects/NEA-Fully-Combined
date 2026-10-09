# NEA Fully Combined

A Windows Forms card-game project written in C# for an A-Level Computer Science NEA. It combines two games behind a single main menu:

- **Golf Solitaire**: a single-player game on a 35-card board.
- **Golf Multiplayer**: a four-player card game where you play against three AI opponents.

## Features

### Golf Solitaire
- Clear the board by playing cards onto the discard pile. A card can be played if its value is one above or one below the top discard card. Aces are high and low, so a King can be followed by an Ace and then a Two.
- The board is 7 columns of 5 cards. Only the bottom remaining card in each column can be played. You can also draw from the pile.
- **Scoring:** lower is better. The game ends when no moves are left (including the draw pile), and each card still on the board is added to your score.
- **Undo** takes back a move but adds 1 to your score.
- **Solvable deals:** a depth-first search solver (with a node limit) checks each shuffled deal. It reshuffles until it finds a deal that can be fully cleared.
- Cards slide into place with animation.

### Golf Multiplayer
- You play against three AI opponents.
- Each AI tracks the cards it has seen using probability matrices (`CardPredictDict`, `Matrix`) and uses them to decide its moves and whether it can match a card.
- The screen shows whose turn it is, the turns left and the goes to miss.

## Project structure

| File | Purpose |
| --- | --- |
| `Program.cs` | Entry point. Starts `Form1`. |
| `Form1.cs` | Main menu with the Solitaire and Multiplayer buttons. |
| `Solitaire.cs` | Golf Solitaire game logic, UI and the DFS solver. |
| `Multiplayer.cs` | Four-player game logic, UI and AI turns. |
| `Form2.cs`, `Form3.cs` | Earlier standalone versions of the Solitaire and Multiplayer forms. They are not opened from the main menu. |
| `Card.cs`, `Deck.cs`, `PictureCard.cs` | Card, deck and card-image classes. |
| `CardPredictDict.cs`, `Matrix.cs` | AI card-tracking and probability model. |
| `Vertex.cs`, `MadeStack.cs` | Graph vertex and custom stack data structures. |

## Requirements

- Windows
- .NET Framework 4.7.2
- Visual Studio 2019 or later with the **.NET desktop development** workload

## Build and run

1. Open `NEA Fully Combined.csproj` in Visual Studio.
2. Set the build configuration to Debug or Release.
3. Press **F5** to build and run, or **Ctrl+F5** to run without the debugger.

You can also build from a Developer Command Prompt:

```bash
msbuild "NEA Fully Combined.csproj" /p:Configuration=Release
```

The executable is written to `bin\Release\`.

## How to play

1. Start the app and pick **Golf Solitaire** or **Golf Multiplayer** from the main menu.
2. Follow the on-screen *How to play* text in each game.
3. Use **Back** to return to the menu.

## Author

Ethan Summers. Created for the Bedford School A-Level Computer Science NEA.
