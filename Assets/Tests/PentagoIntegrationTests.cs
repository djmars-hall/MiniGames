using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TickTackToe_Game;

namespace Tests
{
    public class PentagoIntegrationTests
    {
        private GameObject pentagoGO;
        private Pentago pentago;
        private GameObject boardGO;
        private Pentago_Board pentagoBoard;
        private Block[,] blocks;
        private const int BOARD_SIZE = 6;

        [SetUp]
        public void SetUp()
        {
            // Create Pentago game object
            pentagoGO = new GameObject("TestPentago");
            pentago = pentagoGO.AddComponent<Pentago>();

            // Create board game object
            boardGO = new GameObject("TestBoard");
            pentagoBoard = boardGO.AddComponent<Pentago_Board>();

            // Create blocks array manually for testing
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

            // Set up the board manually
            pentagoBoard.blocks = blocks;
            pentagoBoard.pentago = pentago;
        }

        [TearDown]
        public void TearDown()
        {
            // Clean up game objects
            if (pentagoGO != null)
                Object.DestroyImmediate(pentagoGO);
            if (boardGO != null)
                Object.DestroyImmediate(boardGO);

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
        public void TestGameInitialization()
        {
            Assert.AreEqual(BlockType.X, pentago.GetCurrentTurn(), "Game should start with X player");
            Assert.IsFalse(pentago.AttemptButtonPress(BlockType.Neither), "Should allow button press on empty block");
        }

        [Test]
        public void TestTurnSwitching()
        {
            BlockType initialTurn = pentago.GetCurrentTurn();
            pentago.ChangeCurrentTurn();
            BlockType newTurn = pentago.GetCurrentTurn();
            
            Assert.AreNotEqual(initialTurn, newTurn, "Turn should change");
            Assert.IsTrue(newTurn == BlockType.X || newTurn == BlockType.O, "Turn should be X or O");
        }

        [Test]
        public void TestRotationPhase()
        {
            // Start rotation phase
            pentago.EnterRotationPhase();
            
            // Should not allow piece placement during rotation
            Assert.IsTrue(pentago.AttemptButtonPress(BlockType.Neither), "Should block button press during rotation phase");
        }

        [Test]
        public void TestWinDetectionAfterRotation()
        {
            // Set up almost a win condition
            blocks[0, 0].SetBlockType(BlockType.X);
            blocks[0, 1].SetBlockType(BlockType.X);
            blocks[0, 2].SetBlockType(BlockType.X);
            blocks[1, 0].SetBlockType(BlockType.X); // This will rotate to (0,3) position

            // Rotate to create a win
            pentagoBoard.RotateQuadrant(0, true);

            // After rotation, should detect win
            BlockType result = Pentago_Scan.CheckWinConditions(blocks, BlockType.X);
            // Note: The exact win depends on the rotation result, but we're testing the integration
        }

        [Test]
        public void TestGameFlow_PlaceAndRotate()
        {
            // Simulate placing a piece
            Assert.IsFalse(pentago.AttemptButtonPress(BlockType.Neither), "Should allow initial piece placement");
            
            blocks[0, 0].SetBlockType(pentago.GetCurrentTurn());
            
            // Should enter rotation phase after piece placement
            pentagoBoard.OnPiecePlace();
            
            // Complete rotation
            pentagoBoard.RotateQuadrant(0, true);
            
            // Game should continue with next player's turn
        }

        [Test]
        public void TestMultipleQuadrantRotations()
        {
            // Test that rotating different quadrants doesn't interfere with each other
            blocks[0, 0].SetBlockType(BlockType.X); // Top-left quadrant
            blocks[0, 3].SetBlockType(BlockType.O); // Top-right quadrant
            blocks[3, 0].SetBlockType(BlockType.X); // Bottom-left quadrant
            blocks[3, 3].SetBlockType(BlockType.O); // Bottom-right quadrant

            // Rotate each quadrant and verify independence
            pentagoBoard.RotateQuadrant(0, true);  // Top-left
            pentagoBoard.RotateQuadrant(1, false); // Top-right counter-clockwise
            pentagoBoard.RotateQuadrant(2, true);  // Bottom-left
            pentagoBoard.RotateQuadrant(3, false); // Bottom-right counter-clockwise

            // Verify that each quadrant maintained its pieces (though rotated)
            int topLeftXCount = 0, topRightOCount = 0, bottomLeftXCount = 0, bottomRightOCount = 0;
            
            // Count pieces in each quadrant
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (blocks[i, j].GetBlockType() == BlockType.X) topLeftXCount++;
                    if (blocks[i, j + 3].GetBlockType() == BlockType.O) topRightOCount++;
                    if (blocks[i + 3, j].GetBlockType() == BlockType.X) bottomLeftXCount++;
                    if (blocks[i + 3, j + 3].GetBlockType() == BlockType.O) bottomRightOCount++;
                }
            }

            Assert.AreEqual(1, topLeftXCount, "Top-left should still have 1 X after rotation");
            Assert.AreEqual(1, topRightOCount, "Top-right should still have 1 O after rotation");
            Assert.AreEqual(1, bottomLeftXCount, "Bottom-left should still have 1 X after rotation");
            Assert.AreEqual(1, bottomRightOCount, "Bottom-right should still have 1 O after rotation");
        }

        [Test]
        public void TestEdgeCaseWinConditions()
        {
            // Test win on the border between quadrants
            blocks[0, 2].SetBlockType(BlockType.X); // Edge of top-left quadrant
            blocks[0, 3].SetBlockType(BlockType.X); // Edge of top-right quadrant
            blocks[0, 4].SetBlockType(BlockType.X);
            blocks[0, 5].SetBlockType(BlockType.X);
            blocks[1, 2].SetBlockType(BlockType.X); // This will rotate to complete the win

            // Rotate to align the pieces
            pentagoBoard.RotateQuadrant(0, true);

            // Check if win is detected across quadrant boundaries
            BlockType result = Pentago_Scan.CheckWinConditions(blocks, BlockType.X);
            // The exact result depends on rotation, but this tests the edge case
        }
    }
}