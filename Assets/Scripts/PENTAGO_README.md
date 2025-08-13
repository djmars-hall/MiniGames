# Pentago Implementation

This implementation adds a Pentago game to the existing MiniGames project, following the same patterns as the existing TicTacToe game.

## Game Rules

Pentago is a strategy game played on a 6x6 board divided into four 3x3 quadrants. Players alternate placing their pieces (X and O) and then rotating one of the four quadrants 90 degrees clockwise or counter-clockwise.

### Winning Condition

A player wins by getting **5 pieces in a row** horizontally, vertically, or diagonally anywhere on the 6x6 board.

## Implementation Structure

### Core Classes

1. **Pentago.cs** - Main game controller
   - Manages game state and turn switching
   - Handles piece placement and rotation phases
   - UI integration for rotation controls

2. **Pentago_Board.cs** - Board management
   - Creates and manages the 6x6 board
   - Implements quadrant rotation logic
   - Checks win conditions after moves

3. **Pentago_Scan.cs** - Win detection
   - Checks for 5-in-a-row horizontally, vertically, and diagonally
   - More sophisticated than TicTacToe's 3-in-a-row checking

4. **Block.cs** (modified) - Individual game pieces
   - Enhanced to support both TicTacToe and Pentago boards
   - Handles piece placement for both game types

### Game Flow

1. **Place Phase**: Player places a piece on an empty spot
2. **Rotation Phase**: Player must rotate one of the four quadrants
3. **Win Check**: Game checks for 5-in-a-row after rotation
4. **Turn Switch**: Game switches to the other player

### Quadrant System

The 6x6 board is divided into four 3x3 quadrants:
- Quadrant 0: Top-left (rows 0-2, cols 0-2)
- Quadrant 1: Top-right (rows 0-2, cols 3-5)
- Quadrant 2: Bottom-left (rows 3-5, cols 0-2)
- Quadrant 3: Bottom-right (rows 3-5, cols 3-5)

## Testing

Comprehensive unit tests are provided:

- **PentagoScanTests.cs**: Tests win condition detection
- **PentagoBoardTests.cs**: Tests rotation mechanics
- **PentagoIntegrationTests.cs**: Tests complete game flow

### Running Tests

The tests use Unity's Test Framework. In Unity Editor:
1. Window → General → Test Runner
2. Run tests to verify functionality

## Usage

To add Pentago to a Unity scene:

1. Create a GameObject and attach the `Pentago` script
2. Assign the required prefabs:
   - `block_Prefab`: Prefab for individual pieces
   - `board_Prefab`: Prefab for the board (should have Pentago_Board component)
3. Set up UI elements for turn display and rotation controls
4. Configure rotation buttons if using UI-based rotation

## Differences from TicTacToe

- **Board Size**: 6x6 instead of 3x3
- **Win Condition**: 5-in-a-row instead of 3-in-a-row
- **Rotation Mechanic**: Quadrant rotation after each piece placement
- **Game Phases**: Two-phase turns (place + rotate) instead of single-phase
- **Complexity**: More sophisticated win detection across larger board

## Future Enhancements

Potential improvements:
- AI opponent with strategic rotation
- Visual rotation animations
- Highlight winning sequences
- Tournament mode with multiple rounds
- Network multiplayer support