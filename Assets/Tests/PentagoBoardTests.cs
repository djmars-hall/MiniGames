using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TickTackToe_Game;

namespace Tests
{
    public class PentagoBoardTests
    {
        private GameObject boardPrefab;
        private GameObject blockPrefab;
        private Pentago_Board pentagoBoard;
        private Pentago pentago;
        private Block[,] blocks;
        private const int BOARD_SIZE = 6;

        [SetUp]
        public void SetUp()
        {
            // Create test game objects
            GameObject boardGO = new GameObject("TestBoard");
            pentagoBoard = boardGO.AddComponent<Pentago_Board>();
            
            GameObject pentagoGO = new GameObject("TestPentago");
            pentago = pentagoGO.AddComponent<Pentago>();

            // Create block prefab
            blockPrefab = new GameObject("BlockPrefab");
            Block blockComponent = blockPrefab.AddComponent<Block>();
            
            // Initialize blocks array and populate with mock blocks
            blocks = new Block[BOARD_SIZE, BOARD_SIZE];
            for (int i = 0; i < BOARD_SIZE; i++)
            {
                for (int j = 0; j < BOARD_SIZE; j++)
                {
                    GameObject blockGO = new GameObject($"TestBlock_{i}_{j}");
                    blocks[i, j] = blockGO.AddComponent<Block>();
                    blocks[i, j].SetBlockType(BlockType.Neither);
                }
            }

            // Manually set up the board (simulating the SetUp method)
            pentagoBoard.blocks = blocks;
            pentagoBoard.pentago = pentago;
        }

        [TearDown]
        public void TearDown()
        {
            // Clean up game objects
            if (pentagoBoard != null && pentagoBoard.gameObject != null)
                Object.DestroyImmediate(pentagoBoard.gameObject);
            if (pentago != null && pentago.gameObject != null)
                Object.DestroyImmediate(pentago.gameObject);
            if (blockPrefab != null)
                Object.DestroyImmediate(blockPrefab);

            for (int i = 0; i < BOARD_SIZE; i++)
            {
                for (int j = 0; j < BOARD_SIZE; j++)
                {
                    if (blocks[i, j] != null && blocks[i, j].gameObject != null)
                    {
                        Object.DestroyImmediate(blocks[i, j].gameObject);
                    }
                }
            }
        }

        [Test]
        public void TestRotateQuadrant_TopLeft_Clockwise()
        {
            // Set up a pattern in top-left quadrant (0,0 to 2,2)
            blocks[0, 0].SetBlockType(BlockType.X);
            blocks[0, 1].SetBlockType(BlockType.O);
            blocks[1, 0].SetBlockType(BlockType.X);
            
            // Store expected positions after clockwise rotation
            // (0,0) should go to (0,2), (0,1) should go to (1,2), (1,0) should go to (0,1)
            
            pentagoBoard.RotateQuadrant(0, true); // Quadrant 0, clockwise
            
            // Check rotated positions
            Assert.AreEqual(BlockType.X, blocks[0, 2].GetBlockType(), "X should be at (0,2) after rotation");
            Assert.AreEqual(BlockType.O, blocks[1, 2].GetBlockType(), "O should be at (1,2) after rotation");
            Assert.AreEqual(BlockType.X, blocks[0, 1].GetBlockType(), "X should be at (0,1) after rotation");
            Assert.AreEqual(BlockType.Neither, blocks[0, 0].GetBlockType(), "Original (0,0) should be empty");
        }

        [Test]
        public void TestRotateQuadrant_TopLeft_CounterClockwise()
        {
            // Set up a pattern in top-left quadrant
            blocks[0, 0].SetBlockType(BlockType.X);
            blocks[0, 2].SetBlockType(BlockType.O);
            blocks[2, 0].SetBlockType(BlockType.X);
            
            pentagoBoard.RotateQuadrant(0, false); // Quadrant 0, counter-clockwise
            
            // Check rotated positions - counter-clockwise rotation
            Assert.AreEqual(BlockType.X, blocks[2, 0].GetBlockType(), "X should remain at (2,0) - it was there");
            Assert.AreEqual(BlockType.O, blocks[0, 0].GetBlockType(), "O should be at (0,0) after counter-clockwise rotation");
            Assert.AreEqual(BlockType.X, blocks[0, 2].GetBlockType(), "X should be at (0,2) after counter-clockwise rotation");
        }

        [Test]
        public void TestRotateQuadrant_TopRight()
        {
            // Test top-right quadrant (0,3 to 2,5)
            blocks[0, 3].SetBlockType(BlockType.O);
            blocks[0, 4].SetBlockType(BlockType.X);
            
            pentagoBoard.RotateQuadrant(1, true); // Quadrant 1, clockwise
            
            // After clockwise rotation: (0,3) -> (0,5), (0,4) -> (1,5)
            Assert.AreEqual(BlockType.O, blocks[0, 5].GetBlockType(), "O should be at (0,5) after rotation");
            Assert.AreEqual(BlockType.X, blocks[1, 5].GetBlockType(), "X should be at (1,5) after rotation");
            Assert.AreEqual(BlockType.Neither, blocks[0, 3].GetBlockType(), "Original (0,3) should be empty");
        }

        [Test]
        public void TestRotateQuadrant_BottomLeft()
        {
            // Test bottom-left quadrant (3,0 to 5,2)
            blocks[3, 0].SetBlockType(BlockType.X);
            blocks[4, 1].SetBlockType(BlockType.O);
            
            pentagoBoard.RotateQuadrant(2, true); // Quadrant 2, clockwise
            
            // After clockwise rotation: (3,0) -> (3,2), (4,1) -> (4,2)
            Assert.AreEqual(BlockType.X, blocks[3, 2].GetBlockType(), "X should be at (3,2) after rotation");
            Assert.AreEqual(BlockType.O, blocks[4, 2].GetBlockType(), "O should be at (4,2) after rotation");
        }

        [Test]
        public void TestRotateQuadrant_BottomRight()
        {
            // Test bottom-right quadrant (3,3 to 5,5)
            blocks[3, 3].SetBlockType(BlockType.O);
            blocks[5, 5].SetBlockType(BlockType.X);
            
            pentagoBoard.RotateQuadrant(3, true); // Quadrant 3, clockwise
            
            // After clockwise rotation: (3,3) -> (3,5), (5,5) -> (5,3)
            Assert.AreEqual(BlockType.O, blocks[3, 5].GetBlockType(), "O should be at (3,5) after rotation");
            Assert.AreEqual(BlockType.X, blocks[5, 3].GetBlockType(), "X should be at (5,3) after rotation");
        }

        [Test]
        public void TestGetBlock_ValidIndices()
        {
            Block block = pentagoBoard.GetBlock(2, 3);
            Assert.IsNotNull(block, "Should return valid block for valid indices");
            Assert.AreEqual(blocks[2, 3], block, "Should return correct block");
        }

        [Test]
        public void TestGetBlock_InvalidIndices()
        {
            Block block1 = pentagoBoard.GetBlock(-1, 3);
            Block block2 = pentagoBoard.GetBlock(2, 6);
            Block block3 = pentagoBoard.GetBlock(6, 2);
            
            Assert.IsNull(block1, "Should return null for negative row index");
            Assert.IsNull(block2, "Should return null for column index out of bounds");
            Assert.IsNull(block3, "Should return null for row index out of bounds");
        }

        [Test]
        public void TestQuadrantRotation_DoesNotAffectOtherQuadrants()
        {
            // Place pieces in all quadrants
            blocks[0, 0].SetBlockType(BlockType.X); // Top-left
            blocks[0, 3].SetBlockType(BlockType.O); // Top-right
            blocks[3, 0].SetBlockType(BlockType.X); // Bottom-left
            blocks[3, 3].SetBlockType(BlockType.O); // Bottom-right
            
            // Rotate only top-left quadrant
            pentagoBoard.RotateQuadrant(0, true);
            
            // Check that other quadrants are unchanged
            Assert.AreEqual(BlockType.O, blocks[0, 3].GetBlockType(), "Top-right should be unchanged");
            Assert.AreEqual(BlockType.X, blocks[3, 0].GetBlockType(), "Bottom-left should be unchanged");
            Assert.AreEqual(BlockType.O, blocks[3, 3].GetBlockType(), "Bottom-right should be unchanged");
        }
    }
}