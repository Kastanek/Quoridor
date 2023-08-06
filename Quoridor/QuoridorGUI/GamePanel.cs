using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quoridor;

namespace QuoridorClient
{
    public partial class Client : Form
    {


        private WallButton[,,] gameWalls;
        private PawnButton[,] gameSquares;


        private WallButton[,,] lobbyWalls;
        private PawnButton[,] lobbySquares;

        private void button3_MouseEnter(object sender, EventArgs e)
        {
            var btn = (WallButton)sender;
            if (!btn.IsPlaced)
                btn.Highlight();
        }

        private void button3_MouseLeave(object sender, EventArgs e)
        {

            var btn = (WallButton)sender;
            if (!btn.IsPlaced)
                btn.RemoveHighLight();

        }

        private void move_Click(object sender, EventArgs e)
        {
            Console.WriteLine(sender.GetType());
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
        private void createGameBoard(int size, Panel panel, PawnButton[,] squares, Button[,,] walls)
        {

          
            int width = panel.Width / (size + size / 2);
            int height = panel.Height / (size + size / 2);
          
            //create squares
            for (int i = 0; i < size; i++)
            {

                for (int j = 0; j < size; j++)
                {


                    var button = new PawnButton(width,height,i,j);

                    button.Click += move_Click;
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
                    button.MouseEnter += button3_MouseEnter;
                    button.MouseLeave += button3_MouseLeave;
                    button.Click += move_Click;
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
                    button.MouseEnter += button3_MouseEnter;
                    button.MouseLeave += button3_MouseLeave;
                    button.Click += move_Click;
                    panel.Controls.Add(button);
                    walls[i, j, 1] = button;
                }


            }


        }

        private Panel createPanel(int size, Control parent)
        {
            var panel = new Panel();
            panel.Width = size;
            panel.Height = size;
            panel.Left = (parent.Width - size) / 2;
            panel.Top = (parent.Height - size) / 2;
            panel.BackColor = Color.Beige;
            parent.Controls.Add(panel);
            return panel;
        }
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


    }

}

