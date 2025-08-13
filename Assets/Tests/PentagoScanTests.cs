using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TickTackToe_Game;

namespace Tests
{
    public class PentagoScanTests
    {
        private Block[,] blocks;
        private const int BOARD_SIZE = 6;

        [SetUp]
        public void SetUp()
        {
            blocks = new Block[BOARD_SIZE, BOARD_SIZE];
            
            // Create mock blocks for testing
            for (int i = 0; i < BOARD_SIZE; i++)
            {
                for (int j = 0; j < BOARD_SIZE; j++)
                {
                    GameObject blockGO = new GameObject("TestBlock");
                    blocks[i, j] = blockGO.AddComponent<Block>();
                    blocks[i, j].SetBlockType(BlockType.Neither);
                }
            }
            
            Pentago_Scan.SetUp(BOARD_SIZE);
        }

        [TearDown]
        public void TearDown()
        {
            // Clean up game objects
            for (int i = 0; i < BOARD_SIZE; i++)
            {
                for (int j = 0; j < BOARD_SIZE; j++)
                {
                    if (blocks[i, j] != null)
                    {
                        Object.DestroyImmediate(blocks[i, j].gameObject);
                    }
                }
            }
        }

        [Test]
        public void TestHorizontalWin_FiveInARow()
        {
            // Test horizontal win in first row
            for (int j = 0; j < 5; j++)
            {
                blocks[0, j].SetBlockType(BlockType.X);
            }

            BlockType result = Pentago_Scan.Horizontal(blocks, BlockType.X);
            Assert.AreEqual(BlockType.X, result, "Should detect horizontal win with 5 X's in a row");
        }

        [Test]
        public void TestHorizontalWin_NoWin_FourInARow()
        {
            // Test no win with only 4 in a row
            for (int j = 0; j < 4; j++)
            {
                blocks[0, j].SetBlockType(BlockType.X);
            }

            BlockType result = Pentago_Scan.Horizontal(blocks, BlockType.X);
            Assert.AreEqual(BlockType.Neither, result, "Should not detect win with only 4 in a row");
        }

        [Test]
        public void TestVerticalWin_FiveInARow()
        {
            // Test vertical win in first column
            for (int i = 0; i < 5; i++)
            {
                blocks[i, 0].SetBlockType(BlockType.O);
            }

            BlockType result = Pentago_Scan.Vertical(blocks, BlockType.O);
            Assert.AreEqual(BlockType.O, result, "Should detect vertical win with 5 O's in a column");
        }

        [Test]
        public void TestVerticalWin_NoWin_FourInARow()
        {
            // Test no win with only 4 in a column
            for (int i = 0; i < 4; i++)
            {
                blocks[i, 0].SetBlockType(BlockType.O);
            }

            BlockType result = Pentago_Scan.Vertical(blocks, BlockType.O);
            Assert.AreEqual(BlockType.Neither, result, "Should not detect win with only 4 in a column");
        }

        [Test]
        public void TestForwardDiagonalWin_FiveInARow()
        {
            // Test forward diagonal win (top-left to bottom-right)
            for (int i = 0; i < 5; i++)
            {
                blocks[i, i].SetBlockType(BlockType.X);
            }

            BlockType result = Pentago_Scan.Diagonal(blocks, BlockType.X);
            Assert.AreEqual(BlockType.X, result, "Should detect forward diagonal win with 5 X's");
        }

        [Test]
        public void TestBackwardDiagonalWin_FiveInARow()
        {
            // Test backward diagonal win (top-right to bottom-left)
            for (int i = 0; i < 5; i++)
            {
                blocks[i, 4 - i].SetBlockType(BlockType.O);
            }

            BlockType result = Pentago_Scan.Diagonal(blocks, BlockType.O);
            Assert.AreEqual(BlockType.O, result, "Should detect backward diagonal win with 5 O's");
        }

        [Test]
        public void TestDiagonalWin_NoWin_FourInARow()
        {
            // Test no diagonal win with only 4 in a row
            for (int i = 0; i < 4; i++)
            {
                blocks[i, i].SetBlockType(BlockType.X);
            }

            BlockType result = Pentago_Scan.Diagonal(blocks, BlockType.X);
            Assert.AreEqual(BlockType.Neither, result, "Should not detect diagonal win with only 4 in a row");
        }

        [Test]
        public void TestCheckWinConditions_HorizontalWin()
        {
            // Set up horizontal win
            for (int j = 1; j < 6; j++)
            {
                blocks[2, j].SetBlockType(BlockType.X);
            }

            BlockType result = Pentago_Scan.CheckWinConditions(blocks, BlockType.X);
            Assert.AreEqual(BlockType.X, result, "CheckWinConditions should detect horizontal win");
        }

        [Test]
        public void TestCheckWinConditions_NoWin()
        {
            // Set up scattered pieces with no win
            blocks[0, 0].SetBlockType(BlockType.X);
            blocks[1, 1].SetBlockType(BlockType.X);
            blocks[2, 2].SetBlockType(BlockType.X);
            blocks[3, 3].SetBlockType(BlockType.X);

            BlockType result = Pentago_Scan.CheckWinConditions(blocks, BlockType.X);
            Assert.AreEqual(BlockType.Neither, result, "CheckWinConditions should not detect win");
        }

        [Test]
        public void TestMixedPieces_NoFalsePositive()
        {
            // Set up mixed X and O pieces
            blocks[0, 0].SetBlockType(BlockType.X);
            blocks[0, 1].SetBlockType(BlockType.O);
            blocks[0, 2].SetBlockType(BlockType.X);
            blocks[0, 3].SetBlockType(BlockType.O);
            blocks[0, 4].SetBlockType(BlockType.X);

            BlockType resultX = Pentago_Scan.Horizontal(blocks, BlockType.X);
            BlockType resultO = Pentago_Scan.Horizontal(blocks, BlockType.O);
            
            Assert.AreEqual(BlockType.Neither, resultX, "Should not detect X win with mixed pieces");
            Assert.AreEqual(BlockType.Neither, resultO, "Should not detect O win with mixed pieces");
        }

        [Test]
        public void TestWinAcrossQuadrants()
        {
            // Test win that spans across multiple quadrants - horizontal across middle
            for (int j = 1; j < 6; j++)
            {
                blocks[2, j].SetBlockType(BlockType.X);
            }

            BlockType result = Pentago_Scan.CheckWinConditions(blocks, BlockType.X);
            Assert.AreEqual(BlockType.X, result, "Should detect win across quadrants");
        }

        [Test]
        public void TestLongDiagonalWin()
        {
            // Test 5-in-a-row diagonal starting from (1,1)
            for (int i = 0; i < 5; i++)
            {
                blocks[1 + i, 1 + i].SetBlockType(BlockType.O);
            }

            BlockType result = Pentago_Scan.CheckWinConditions(blocks, BlockType.O);
            Assert.AreEqual(BlockType.O, result, "Should detect long diagonal win");
        }
    }
}