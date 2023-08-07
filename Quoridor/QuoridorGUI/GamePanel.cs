using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quoridor;

namespace QuoridorClient
{
    //This part of class defines the gamePlan and interactions with it
  
    public partial class Client : Form
    {
        #region Fields
        /// <summary>
        /// Walls of the game
        /// </summary>
        private WallButton[,,] gameWalls;

        /// <summary>
        /// Pawn squares of the game
        /// </summary>
        private PawnButton[,] gameSquares;

        /// <summary>
        /// Walls of the lobby
        /// </summary>
        private WallButton[,,] lobbyWalls;

        /// <summary>
        /// Pawn squares of the lobby
        /// </summary>
        private PawnButton[,] lobbySquares;

        #endregion

        #region UI interaction methods
        /// <summary>
        /// Handles hovering over a wall button
        /// </summary>
        /// <param name="sender">Wall that is hovered over</param>
        /// <param name="e"></param>
        private void HoverOverWallActivate(object sender, EventArgs e)
        {
            var btn = (WallButton)sender;
            if (!btn.IsPlaced)
                btn.Highlight();
        }

        /// <summary>
        /// Handles hovering off a wall button
        /// </summary>
        /// <param name="sender">Wall that was hovered over</param>
        /// <param name="e"></param>
        private void HoverOverWallDisable(object sender, EventArgs e)
        {
            var btn = (WallButton)sender;
            if (!btn.IsPlaced)
                btn.RemoveHighLight();
        }

        /// <summary>
        /// Handles any click on both Wall and PawnSquare button
        /// </summary>
        /// <param name="sender">any GameButton</param>
        /// <param name="e"></param>
        private void MoveClick(object sender, EventArgs e)
        {
            switch (sender)
            {
                case WallButton:
                    var wallButton = (WallButton)sender;
                    SendMoveToServer(new Move(wallButton.X, wallButton.Y, true, wallButton.Horizontal));
                    break;
                case PawnButton:
                    var pawnButton = (PawnButton)sender;
                    SendMoveToServer(new Move(pawnButton.X, pawnButton.y));
                    break;
            }

        }
        #endregion

        #region Creation and Management gamePanel Methods
        /// <summary>
        /// Creates and fills the game panel with PawnSquares and Wall buttons to control the game UI
        /// </summary>
        /// <param name="size">Size of the gamePanel</param>
        /// <param name="panel">The panel itself</param>
        /// <param name="squares">Array to save the buttons to to keep reference</param>
        /// <param name="walls">Array to save the buttons to to keep reference</param>
        private void CreateGameBoard(int size, Panel panel, PawnButton[,] squares, Button[,,] walls)
        {
            int width = panel.Width / (size + size / 2);
            int height = panel.Height / (size + size / 2);

            //create squares
            for (int i = 0; i < size; i++)
            {

                for (int j = 0; j < size; j++)
                {
                    var button = new PawnButton(width, height, i, j);
                    button.Click += MoveClick;
                    button.Left = j * width + j * width / 2;
                    button.Top = i * height + i * height / 2;
                    panel.Controls.Add(button);
                    squares[i, j] = button;
                }
            }

            //create horizontal walls
            int borderWidth = 2 * width + width / 2;
            int borderHeight = height / 2;
            for (int i = 0; i < size - 1; i++)
            {
                for (int j = size - 2; j >= 0; j--)
                {
                    var button = new WallButton(borderWidth, borderHeight, i, j, true);
                    button.Left = j * width + j * width / 2;
                    button.Top = i * height + i * height / 2 + height;
                    button.MouseEnter += HoverOverWallActivate;
                    button.MouseLeave += HoverOverWallDisable;
                    button.Click += MoveClick;
                    panel.Controls.Add(button);
                    walls[i, j, 0] = button;
                }
            }

            //create vertical walls
            for (int i = 0; i < size - 1; i++)
            {

                for (int j = size - 2; j >= 0; j--)
                {
                    var button = new WallButton(borderHeight, borderWidth, i, j, false);
                    button.Left = j * width + j * width / 2 + width;
                    button.Top = i * height + i * height / 2;
                    button.MouseEnter += HoverOverWallActivate;
                    button.MouseLeave += HoverOverWallDisable;
                    button.Click += MoveClick;
                    panel.Controls.Add(button);
                    walls[i, j, 1] = button;
                }
            }
        }

        /// <summary>
        /// Disables unavailable walls in the UI
        /// </summary>
        /// <param name="button">Wall that was placed, walls near it need to be disabled</param>
        private void DisableUnavailabvleWalls(WallButton button)
        {
            if (button.Horizontal)
            {
                if (button.Y + 1 < gameWalls.GetLength(1))
                {
                    gameWalls[button.X, button.Y + 1, 0].Hide();
                }

                if (button.Y - 1 >= 0)
                {
                    gameWalls[button.X, button.Y - 1, 0].Hide();
                }

                if (button.X < gameWalls.GetLength(0) && button.Y < gameWalls.GetLength(1))
                {
                    gameWalls[button.X, button.Y, 1].Hide();
                }
            }
            else
            {
                if (button.X + 1 < gameWalls.GetLength(0))
                {
                    gameWalls[button.X + 1, button.Y, 1].Hide();
                }

                if (button.X - 1 >= 0)
                {
                    gameWalls[button.Y - 1, button.Y, 1].Hide();
                }

                if (button.Y < gameWalls.GetLength(1))
                {
                    gameWalls[button.X, button.Y, 0].Hide();
                }

            }

        }
        #endregion
    }
}

