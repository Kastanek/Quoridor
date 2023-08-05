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
            var info = (ButtonInfo)btn.Tag;
            if (info.used)
                return;
            btn.PlaceWall();
        }

        private void button3_MouseLeave(object sender, EventArgs e)
        {
            var btn = (WallButton)sender;
            var info = (ButtonInfo)btn.Tag;
            if (!info.used)
            {
                //btn.BackColor = Color.Beige;
                //btn.SendToBack();

                btn.RemoveWall();
            }
        }

        private void move_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            // btn.BackColor = Color.SaddleBrown;
            var info = (ButtonInfo)btn.Tag;
            int x = info.x;
            int y = info.y;
            bool isWall = info.isWall;
            bool orientation = info.orientation;

            SendMoveToServer(new Move(isWall, x, y, orientation));
        }
        private void createGameBoard(int size, Panel panel, PawnButton[,] squares, Button[,,] walls)
        {

            this.Text = $"{panel.Width},{panel.Height}";
            int width = panel.Width / (size + size / 2);
            int height = panel.Height / (size + size / 2);
            Console.WriteLine(panel.Width);
            Console.WriteLine(panel.Height);
            //create squares
            for (int i = 0; i < size; i++)
            {

                for (int j = 0; j < size; j++)
                {


                    var button = new PawnButton();

                    button.Click += move_Click;
                    button.Width = width;
                    button.Height = height;
                    button.Left = j * width + j * width / 2;
                    button.Top = i * height + i * height / 2;
                    button.BackColor = Color.DarkGray;
                    button.Tag = new ButtonInfo
                    {

                        x = i,
                        y = j,

                    };

                    // button.Text = $"button {width}, {height}";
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
                    var button = new WallButton(borderWidth, borderHeight);
                    button.Left = j * width + j * width / 2;
                    button.Top = i * height + i * height / 2 + height;
                    button.MouseEnter += button3_MouseEnter;
                    button.MouseLeave += button3_MouseLeave;
                    button.Click += move_Click;
                    panel.Controls.Add(button);
                    walls[i, j, 0] = button;
                    button.Tag = new ButtonInfo
                    {
                        x = i,
                        y = j,
                        isWall = true,
                        orientation = true,
                        used = false,
                    };

                }


            }

            //create vertical walls

            for (int i = 0; i < size - 1; i++)
            {

                for (int j = size - 2; j >= 0; j--)
                {
                    var button = new WallButton(borderHeight, borderWidth);
                    button.Left = j * width + j * width / 2 + width;
                    button.Top = i * height + i * height / 2;
                    button.MouseEnter += button3_MouseEnter;
                    button.MouseLeave += button3_MouseLeave;
                    button.Click += move_Click;
                    panel.Controls.Add(button);
                    walls[i, j, 1] = button;
                    button.Tag = new ButtonInfo
                    {
                        x = i,
                        y = j,
                        isWall = true,
                        orientation = false,
                        used = false,
                    };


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
            var info = (ButtonInfo)button.Tag;
            if (info.orientation)
            {


                //walls[info.x + 1, info.y, 0].BackColor=Color.Black;
                //walls[info.x - 1, info.y, 0].BackColor=Color.Black;
                //walls[info.x, info.y, 1].BackColor=Color.Black;



                if (info.y + 1 < gameWalls.GetLength(1))
                {
                    gameWalls[info.x, info.y + 1, 0].Hide();
                }

                if (info.y - 1 >= 0)
                {
                    gameWalls[info.x, info.y - 1, 0].Hide();
                }

                if (info.x < gameWalls.GetLength(0) && info.y < gameWalls.GetLength(1))
                {
                    gameWalls[info.x, info.y, 1].Hide();
                }
            }
            else
            {
                //walls[info.x, info.y + 1, 1].BackColor=Color.Black;
                //walls[info.x, info.y - 1, 1].BackColor=Color.Black;
                //walls[info.x, info.y, 0].BackColor=Color.Black;


                if (info.x + 1 < gameWalls.GetLength(0))
                {
                    gameWalls[info.x + 1, info.y, 1].Hide();
                }

                if (info.x - 1 >= 0)
                {
                    gameWalls[info.x - 1, info.y, 1].Hide();
                }

                if (info.y < gameWalls.GetLength(1))
                {
                    gameWalls[info.x, info.y, 0].Hide();
                }

            }

        }


    }
    struct ButtonInfo
    {
        public int x { get; init; }
        public int y { get; init; }
        public bool isWall { get; init; }
        public bool orientation { get; init; }

        public bool used { get; set; }

        public override string ToString()
        {
            return $"{x}, {y}, {orientation}";
        }

    }

}

