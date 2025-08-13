using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TickTackToe_Game
{
    public class Pentago_Board : MonoBehaviour
    {
        private int board_Size = 6;
        private GameObject blockPrefab;
        internal Block[,] blocks;
        internal Pentago pentago;

        public void SetUp(GameObject blockPrefab, int board_size, Pentago pentago)
        {
            this.blockPrefab = blockPrefab;
            this.board_Size = board_size;
            this.pentago = pentago;
            this.blocks = new Block[board_size, board_size];

            int Vertical_Offset = 6;
            int Horizontal_Offset = -6;

            GameObject tempBlock;

            for (int i = 0; i < board_size; i++)
            {
                for (int j = 0; j < board_size; j++)
                {
                    tempBlock = Instantiate(blockPrefab, this.transform);
                    blocks[i, j] = tempBlock.GetComponent<Block>();
                    blocks[i, j].SetUp(this, new Vector2(Horizontal_Offset + (i * 2), Vertical_Offset - (j * 2)));
                }
            }
            Pentago_Scan.SetUp(board_Size);
        }

        public void CheckBoardState()
        {
            // Check for win condition after rotation
            if (Pentago_Scan.CheckWinConditions(blocks, pentago.GetCurrentTurn()) == pentago.GetCurrentTurn())
            {
                pentago.FinishGame();
            }
            else
            {
                pentago.ChangeCurrentTurn();
            }
        }

        public void OnPiecePlace()
        {
            // Check for immediate win after piece placement
            if (Pentago_Scan.CheckWinConditions(blocks, pentago.GetCurrentTurn()) == pentago.GetCurrentTurn())
            {
                pentago.FinishGame();
                return;
            }

            // If no immediate win, player must rotate a quadrant
            pentago.EnterRotationPhase();
        }

        public void RotateQuadrant(int quadrantIndex, bool clockwise)
        {
            int startRow = 0, startCol = 0;

            // Determine starting position for the quadrant
            switch (quadrantIndex)
            {
                case 0: // Top-left
                    startRow = 0; startCol = 0;
                    break;
                case 1: // Top-right
                    startRow = 0; startCol = 3;
                    break;
                case 2: // Bottom-left
                    startRow = 3; startCol = 0;
                    break;
                case 3: // Bottom-right
                    startRow = 3; startCol = 3;
                    break;
                default:
                    Debug.LogError("Invalid quadrant index: " + quadrantIndex);
                    return;
            }

            // Create temporary array for the 3x3 quadrant
            BlockType[,] tempQuadrant = new BlockType[3, 3];

            // Copy current quadrant state
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    tempQuadrant[i, j] = blocks[startRow + i, startCol + j].GetBlockType();
                }
            }

            // Apply rotation
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    BlockType newType;
                    if (clockwise)
                    {
                        // Clockwise rotation: (i,j) -> (j, 2-i)
                        newType = tempQuadrant[2 - j, i];
                    }
                    else
                    {
                        // Counter-clockwise rotation: (i,j) -> (2-j, i)
                        newType = tempQuadrant[j, 2 - i];
                    }
                    
                    // Set the new block type
                    blocks[startRow + i, startCol + j].SetBlockType(newType);
                }
            }

            // Check board state after rotation
            CheckBoardState();
        }

        public Block GetBlock(int row, int col)
        {
            if (row >= 0 && row < board_Size && col >= 0 && col < board_Size)
            {
                return blocks[row, col];
            }
            return null;
        }
    }
}