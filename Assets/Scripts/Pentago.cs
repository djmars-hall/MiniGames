using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace TickTackToe_Game
{
    public class Pentago : MonoBehaviour
    {
        [SerializeField] private GameObject block_Prefab;
        [SerializeField] private GameObject board_Prefab;
        [SerializeField] private int board_Size = 6;

        private Pentago_Board myBoard;

        private bool buttonPressed;
        private bool inRotationPhase;
        private BlockType currentTurn;
        [SerializeField] private TextMeshProUGUI currentTurnDisplay;
        [SerializeField] private TextMeshProUGUI currentTurnText;
        [SerializeField] private TextMeshProUGUI gamePhaseText;

        // Rotation UI buttons
        [SerializeField] private Button[] rotateButtons; // 8 buttons: 4 quadrants x 2 directions
        [SerializeField] private GameObject rotationPanel;

        void Start()
        {
            SetUpGame();
        }

        private void SetUpGame()
        {
            currentTurn = BlockType.X;
            inRotationPhase = false;
            UpdateCurrentTurnDisplay();
            UpdateGamePhaseDisplay();
            buttonPressed = false;

            var tempBoard = Instantiate(board_Prefab);
            myBoard = tempBoard.GetComponent<Pentago_Board>();
            myBoard.SetUp(block_Prefab, board_Size, this);

            SetupRotationButtons();
            ShowRotationPanel(false);
        }

        private void SetupRotationButtons()
        {
            // Setup rotation button listeners if they exist
            if (rotateButtons != null && rotateButtons.Length >= 8)
            {
                for (int i = 0; i < 4; i++)
                {
                    int quadrant = i;
                    // Clockwise buttons (even indices)
                    rotateButtons[i * 2].onClick.AddListener(() => RotateQuadrant(quadrant, true));
                    // Counter-clockwise buttons (odd indices)  
                    rotateButtons[i * 2 + 1].onClick.AddListener(() => RotateQuadrant(quadrant, false));
                }
            }
        }

        public void ChangeCurrentTurn()
        {
            switch (currentTurn)
            {
                case BlockType.X:
                    currentTurn = BlockType.O;
                    break;
                case BlockType.O:
                    currentTurn = BlockType.X;
                    break;
                default:
                    Debug.LogWarning("The current turn is " + currentTurn + " and should not be.");
                    break;
            }
            UpdateCurrentTurnDisplay();
            UpdateGamePhaseDisplay();
            buttonPressed = false;
        }

        public bool AttemptButtonPress(BlockType attemptedBlock)
        {
            if (inRotationPhase || buttonPressed || attemptedBlock != BlockType.Neither) 
            { 
                return true; 
            }

            buttonPressed = true;
            return false;
        }

        public BlockType GetCurrentTurn()
        {
            return currentTurn;
        }

        public void EnterRotationPhase()
        {
            inRotationPhase = true;
            UpdateGamePhaseDisplay();
            ShowRotationPanel(true);
        }

        public void RotateQuadrant(int quadrantIndex, bool clockwise)
        {
            if (!inRotationPhase) return;

            myBoard.RotateQuadrant(quadrantIndex, clockwise);
            inRotationPhase = false;
            UpdateGamePhaseDisplay();
            ShowRotationPanel(false);
        }

        private void ShowRotationPanel(bool show)
        {
            if (rotationPanel != null)
            {
                rotationPanel.SetActive(show);
            }
        }

        public void FinishGame()
        {
            Debug.Log(currentTurn + " WON!");
            
            if (currentTurnText != null)
            {
                currentTurnText.text = "Winner is:";
            }
            
            if (gamePhaseText != null)
            {
                gamePhaseText.text = "Game Over!";
            }

            ShowRotationPanel(false);
        }

        private void UpdateCurrentTurnDisplay()
        {
            if (currentTurnDisplay == null) return;

            switch (currentTurn)
            {
                case BlockType.Neither:
                    currentTurnDisplay.text = "-";
                    break;
                case BlockType.X:
                    currentTurnDisplay.text = "X";
                    break;
                case BlockType.O:
                    currentTurnDisplay.text = "O";
                    break;
                default:
                    currentTurnDisplay.text = "&";
                    break;
            }
        }

        private void UpdateGamePhaseDisplay()
        {
            if (gamePhaseText == null) return;

            if (inRotationPhase)
            {
                gamePhaseText.text = "Rotate a quadrant";
            }
            else
            {
                gamePhaseText.text = "Place a piece";
            }
        }

        // Method to handle piece placement from Block script
        public void OnPiecePlaced()
        {
            myBoard.OnPiecePlace();
        }
    }
}