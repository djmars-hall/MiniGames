using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace TickTackToe_Game
{
    public class Block : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI text;
        private BlockType type;
        private Block_Board board;
        private Pentago_Board pentagoBoard;

        public void SetUp(Block_Board board, Vector2 location)
        {
            this.type = BlockType.Neither;
            this.board = board;
            this.pentagoBoard = null;
            UpdateBlockText();
            this.transform.position = new Vector3(location.x, this.transform.position.y, location.y);
        }

        public void SetUp(Pentago_Board board, Vector2 location)
        {
            this.type = BlockType.Neither;
            this.board = null;
            this.pentagoBoard = board;
            UpdateBlockText();
            this.transform.position = new Vector3(location.x, this.transform.position.y, location.y);
        }

        private void SetBlockType(BlockType type)
        {
            this.type = type;
            UpdateBlockText();
        }

        public void SetBlockType(BlockType type)
        {
            this.type = type;
            UpdateBlockText();
        }

        public BlockType GetBlockType()
        {
            return type;
        }

        private void UpdateBlockText()
        {
            switch (type)
            {
                case BlockType.Neither:
                    text.text = "-";
                    break;
                case BlockType.X:
                    text.text = "X";
                    break;
                case BlockType.O:
                    text.text = "O";
                    break;
                default:
                    text.text = "&";
                    break;
            }
        }

        public void ButtonPress()
        {
            // Handle TicTacToe board
            if (board != null && board.tickTackToe != null)
            {
                if (board.tickTackToe.AttemptButtonPress(type)) { return; }
                SetBlockType(board.tickTackToe.GetCurrentTurn());
                board.CheckBoardState();
            }
            // Handle Pentago board
            else if (pentagoBoard != null && pentagoBoard.pentago != null)
            {
                if (pentagoBoard.pentago.AttemptButtonPress(type)) { return; }
                SetBlockType(pentagoBoard.pentago.GetCurrentTurn());
                pentagoBoard.OnPiecePlace();
            }
        }

    }

}