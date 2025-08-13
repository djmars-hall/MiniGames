using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TickTackToe_Game
{
    public static class Pentago_Scan
    {
        private static int board_Size = 6; // Pentago uses 6x6 board
        private static int winLength = 5;  // Need 5 in a row to win

        public static void SetUp(int size)
        {
            board_Size = size;
        }

        public static BlockType CheckWinConditions(Block[,] blocks, BlockType currentType)
        {
            if (Horizontal(blocks, currentType) == currentType ||
                Vertical(blocks, currentType) == currentType ||
                Diagonal(blocks, currentType) == currentType)
            {
                return currentType;
            }
            return BlockType.Neither;
        }

        public static BlockType Horizontal(Block[,] blocks, BlockType currentType)
        {
            for (int i = 0; i < board_Size; i++)
            {
                int consecutiveCount = 0;
                for (int j = 0; j < board_Size; j++)
                {
                    if (blocks[i, j].GetBlockType() == currentType)
                    {
                        consecutiveCount++;
                        if (consecutiveCount >= winLength)
                        {
                            return currentType;
                        }
                    }
                    else
                    {
                        consecutiveCount = 0;
                    }
                }
            }
            return BlockType.Neither;
        }

        public static BlockType Vertical(Block[,] blocks, BlockType currentType)
        {
            for (int j = 0; j < board_Size; j++)
            {
                int consecutiveCount = 0;
                for (int i = 0; i < board_Size; i++)
                {
                    if (blocks[i, j].GetBlockType() == currentType)
                    {
                        consecutiveCount++;
                        if (consecutiveCount >= winLength)
                        {
                            return currentType;
                        }
                    }
                    else
                    {
                        consecutiveCount = 0;
                    }
                }
            }
            return BlockType.Neither;
        }

        public static BlockType Diagonal(Block[,] blocks, BlockType currentType)
        {
            if (ForwardDiagonal(blocks, currentType) == currentType || 
                BackwardDiagonal(blocks, currentType) == currentType)
            {
                return currentType;
            }
            return BlockType.Neither;
        }

        private static BlockType ForwardDiagonal(Block[,] blocks, BlockType currentType)
        {
            // Check all forward diagonals (top-left to bottom-right)
            for (int startRow = 0; startRow <= board_Size - winLength; startRow++)
            {
                for (int startCol = 0; startCol <= board_Size - winLength; startCol++)
                {
                    int consecutiveCount = 0;
                    for (int i = 0; i < winLength && (startRow + i) < board_Size && (startCol + i) < board_Size; i++)
                    {
                        if (blocks[startRow + i, startCol + i].GetBlockType() == currentType)
                        {
                            consecutiveCount++;
                        }
                        else
                        {
                            break;
                        }
                    }
                    if (consecutiveCount >= winLength)
                    {
                        return currentType;
                    }
                }
            }
            return BlockType.Neither;
        }

        private static BlockType BackwardDiagonal(Block[,] blocks, BlockType currentType)
        {
            // Check all backward diagonals (top-right to bottom-left)
            for (int startRow = 0; startRow <= board_Size - winLength; startRow++)
            {
                for (int startCol = winLength - 1; startCol < board_Size; startCol++)
                {
                    int consecutiveCount = 0;
                    for (int i = 0; i < winLength && (startRow + i) < board_Size && (startCol - i) >= 0; i++)
                    {
                        if (blocks[startRow + i, startCol - i].GetBlockType() == currentType)
                        {
                            consecutiveCount++;
                        }
                        else
                        {
                            break;
                        }
                    }
                    if (consecutiveCount >= winLength)
                    {
                        return currentType;
                    }
                }
            }
            return BlockType.Neither;
        }
    }
}