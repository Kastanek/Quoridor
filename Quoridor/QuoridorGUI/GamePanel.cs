using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quoridor;

namespace QuoridorGUI
{
    public partial class Client : Form
    {
        private ImageList imageList;
        private Button[,,] borders;
        private GameButton[,] squares;

        private void button3_MouseEnter(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            var info = (ButtonInfo)btn.Tag;
            if (info.used)
                return;
            btn.BackColor = Color.SaddleBrown;
            btn.BringToFront();
        }

        private void button3_MouseLeave(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            var info = (ButtonInfo)btn.Tag;
            if (!info.used)
            {
                btn.BackColor = Color.Beige;
                btn.SendToBack();
            }
        }
      
        private void move_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            // btn.BackColor = Color.SaddleBrown;
            var info = (ButtonInfo)btn.Tag;
            //info.used = true;
            //btn.Tag = info;
            //DisableUnavailabvleButtons(btn);
            //btn.BringToFront();
            //btn.Enabled = false;
            int x = info.x;
            int y = info.y;
            bool isWall = info.isWall;
            bool orientation = info.orientation;

            SendMoveToServer(new Move(isWall, x, y, orientation));
        }
        private void createGameBoard(int size, Panel gamePanel)
        {
            squares = new GameButton[size, size];

            this.Text = $"{gamePanel.Width},{gamePanel.Height}";
            int width = gamePanel.Width / (size + size / 2);
            int height = gamePanel.Height / (size + size / 2);
            //create squares
            for (int i = 0; i < size; i++)
            {

                for (int j = 0; j < size; j++)
                {
                  
                   
                   var button = new GameButton();
                    
                    button.Click += move_Click;
                    button.Width = width;
                    button.Height = height;
                    button.Left = i * width + i * width / 2;
                    button.Top = j * height + j * height / 2;
                    button.BackColor = Color.DarkGray;
                    button.Tag = new ButtonInfo
                    {
                      
                        x = j,
                        y = i,
                       
                    };

                    // button.Text = $"button {width}, {height}";
                    gamePanel.Controls.Add(button);
                    squares[j, i] = button;

                }


            }
           
           

            int count = 0;
            //create horizontal borders
            borders = new Button[size-1, size-1, 2];
            int borderWidth = 2 * width + width / 2;
            int borderHeight = height / 2;
            for (int i = 0; i < size - 1; i++)
            {

                for (int j = size - 2; j >= 0; j--)
                {
                    var button = new Button();
                    button.Width = borderWidth;
                    button.Height = borderHeight;
                    button.FlatAppearance.BorderSize = 0;
                    button.FlatStyle = FlatStyle.Flat;
                    button.Left = j * width + j * width / 2;
                    button.Top = i * height + i * height / 2 + height;
                    button.BackColor = Color.Beige;
                    button.MouseEnter += button3_MouseEnter;
                    button.MouseLeave += button3_MouseLeave;
                    button.Click += move_Click;
                    button.TextAlign = ContentAlignment.MiddleLeft;
                    // button.Text = $"{j}, {i}";
                    gamePanel.Controls.Add(button);
                    borders[j, i, 0] = button;
                    button.Tag = new ButtonInfo
                    {
                        x = i,
                        y = j,
                        isWall = true,
                        orientation = true,
                        used = false,
                    };
                    count++;
                    Console.WriteLine(button.Tag.ToString());

                }


            }

            //create vertical borders

            for (int i = 0; i < size - 1; i++)
            {

                for (int j = size - 2; j >= 0; j--)
                {
                    var button = new Button();
                    button.Width = borderHeight;
                    button.Height = borderWidth;
                    button.FlatAppearance.BorderSize = 0;
                    button.FlatStyle = FlatStyle.Flat;



                    button.Left = j * width + j * width / 2 + width;
                    button.Top = i * height + i * height / 2;
                    button.BackColor = Color.Beige;
                    button.MouseEnter += button3_MouseEnter;
                    button.MouseLeave += button3_MouseLeave;
                    button.Click += move_Click;
                    button.TextAlign = ContentAlignment.TopCenter;
                    // button.Text = $"{j}, {i}";
                    gamePanel.Controls.Add(button);
                    borders[j, i, 1] = button;
                    button.Tag = new ButtonInfo
                    {
                        x = i,
                        y = j,
                        isWall = true,
                        orientation = false,
                        used = false,
                    };
                    count++;
                    Console.WriteLine(button.Tag.ToString());

                }


            }
           
            Console.WriteLine(count);
        }

        private Panel createPanel(int size)
        {
            var panel = new Panel();
            panel.Width = size;
            panel.Height = size;
            panel.Left = (ClientRectangle.Width - size) / 2;
            panel.Top = (ClientRectangle.Height - size) / 2;
            panel.BackColor = Color.Beige;
            Controls.Add(panel);
            return panel;
        }
        private void DisableUnavailabvleButtons(Button button)
        {
            var info = (ButtonInfo)button.Tag;
            if (info.orientation)
            {


                //borders[info.x + 1, info.y, 0].BackColor=Color.Black;
                //borders[info.x - 1, info.y, 0].BackColor=Color.Black;
                //borders[info.x, info.y, 1].BackColor=Color.Black;

                if (info.x + 1 < borders.GetLength(0) - 1)
                {
                    borders[info.x + 1, info.y, 0].Hide();
                }

                if (info.x - 1 >= 0)
                {
                    borders[info.x - 1, info.y, 0].Hide();
                }

                if (info.y < borders.GetLength(1))
                {
                    borders[info.x, info.y, 1].Hide();
                }

            }
            else
            {
                //borders[info.x, info.y + 1, 1].BackColor=Color.Black;
                //borders[info.x, info.y - 1, 1].BackColor=Color.Black;
                //borders[info.x, info.y, 0].BackColor=Color.Black;

                if (info.y + 1 < borders.GetLength(1) - 1)
                {
                    borders[info.x, info.y + 1, 1].Hide();
                }

                if (info.y - 1 >= 0)
                {
                    borders[info.x, info.y - 1, 1].Hide();
                }

                if (info.x < borders.GetLength(0) && info.y < borders.GetLength(1))
                {
                    borders[info.x, info.y, 0].Hide();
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

