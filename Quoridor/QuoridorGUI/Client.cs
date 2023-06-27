using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using System.Diagnostics;
using System.IO;
using Quoridor;
using Newtonsoft.Json;
using System.Numerics;

namespace QuoridorGUI
{
    public partial class Client : Form
    {

        private TcpClient client;
        private NetworkStream stream;
        private Guid clientId;
        private Panel gamePanel;
        private Color playerColor;
        private string name;
        private bool gameStart = false;
        private Point prev = new Point(2, 6);
        public Client(string name, Color color)
        {
            //WindowState = FormWindowState.Maximized;
            this.name = name;

            // Set the client size to match the working area of the screen
            //Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
            //ClientSize = new Size(workingArea.Width, workingArea.Height);
            InitializeComponent();
            gamePanel = createPanel(600);
            createGameBoard(9, gamePanel);

            clientId = Guid.NewGuid();
            this.playerColor = color;
            ConnectToServer();
            SwitchPanel(waiting);
           // Console.WriteLine("consz "+color.ToArgb()+color.ToString());

        }





        private void SwitchPanel(Panel panelToShow)
        {

            foreach (Control control in Controls)
            {
                if (control is Panel panel)
                    panel.Visible = false;
            }

            // Show the desired panel
            panelToShow.Visible = true;
        }


        private void ConnectToServer()
        {
            try
            {
                client = new TcpClient("localhost", 1234);
                stream = client.GetStream();
                SendPlayerInfoToServer(new Player(clientId, name, playerColor.ToArgb()));

                Console.WriteLine("color "+playerColor.ToArgb());
                Console.WriteLine("Connected to server.");

                Thread serverListenThread = new Thread(new ThreadStart(ListenForServerUpdates));
                serverListenThread.Start();
            }
            catch (IOException e)
            {
                MessageBox.Show("Could not connect to server: " + e.Message);
            }
        }

        private void SendMoveToServer(string move)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(move);
            stream.Write(bytes, 0, bytes.Length);
            Console.WriteLine("Sent move to server: " + move);
        }
        private void SendMoveToServer(Move move)
        {
            if (client != null)
            {
                if (client.Connected)
                {
                    string jsonMove = JsonConvert.SerializeObject(move);
                    byte[] buffer = Encoding.ASCII.GetBytes(jsonMove);
                    stream.Write(buffer, 0, buffer.Length);
                }
            }
        }
        private void SendPlayerInfoToServer(Player player)
        {
            if (client != null)
            {
                if (client.Connected)
                {
                    string playerJson = JsonConvert.SerializeObject(player);
                    byte[] buffer = Encoding.ASCII.GetBytes(playerJson);
                    stream.Write(buffer, 0, buffer.Length);
                    Console.WriteLine("Sent player Detail to server: " + player);
                }
            }
        }

        //private void SendClientIdToServer()
        //{
        //    byte[] bytes = Encoding.ASCII.GetBytes(clientId);
        //    stream.Write(bytes, 0, bytes.Length);
        //    Console.WriteLine("Sent client ID to server: " + clientId);
        //}

        private void ListenForServerUpdates()
        {
            byte[] message = new byte[16384];
            int bytesRead;

            while (true)
            {
                bytesRead = stream.Read(message, 0, 16384);
                string serverMessage = Encoding.ASCII.GetString(message, 0, bytesRead);

                if (!string.IsNullOrEmpty(serverMessage))
                {
                    // Console.WriteLine("Received update from server: " + serverMessage);
                    if (!gameStart)
                    {
                        this.Invoke((MethodInvoker)delegate
                        {
                            SwitchPanel(gamePanel);
                        });
                        gameStart = true;
                    }

                    this.Invoke((MethodInvoker)delegate
                    {
                        var board = JsonConvert.DeserializeObject<GameEntity[,]>(serverMessage, settings);
                        board.GetLength(0);

                        //if (move.isWall)
                        //{
                        //    var btn = borders[move.X, move.Y, move.horizontal ? 0 : 1];
                        //    btn.BackColor = Color.SaddleBrown;
                        //    var info = (ButtonInfo)btn.Tag;
                        //    info.used = true;
                        //    btn.Tag = info;
                        //    DisableUnavailabvleButtons(btn);
                        //    btn.BringToFront();
                        //    btn.Enabled = false;
                        //}
                        //else
                        //{
                        //    squares[move.X, move.Y].DrawCircle(Color.FromArgb(move.color));

                        //}
                        for (int i = 0; i < board.GetLength(0); i++)
                        {
                            for (int j = 0; j < board.GetLength(1); j++)
                            {
                                if (board[i, j] is Wall)
                                {
                                    var wall = board[i, j] as Wall;
                                    //TODO MAPPER
                                    var btn = borders[(wall.Start.X-1)/2, (wall.Start.Y-1)/2, wall.Orientation == WallOrientation.HORIZONTAL ? 0 : 1];
                                    btn.BackColor = Color.SaddleBrown;
                                    var info = (ButtonInfo)btn.Tag;
                                    info.used = true;
                                    btn.Tag = info;
                                    DisableUnavailabvleButtons(btn);
                                    btn.BringToFront();
                                    btn.Enabled = false;
                                }
                                else if (board[i, j] is Player)
                                {
                                    var player = board[i, j] as Player;
                                    squares[i/2, j/2].DrawCircle(Color.FromArgb(player.color));
                                }
                                else if (board[i,j] is EmptySquare)
                                {
                                    squares[i / 2, j / 2].ClearCircle();
                                }
                            }
                        }

                    });
                }



            }

        }

        private void exitButton_Click_1(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure to exit the game?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                //client.Dispose();
                Application.Exit();
            }
        }
        private static readonly JsonSerializerSettings settings = new JsonSerializerSettings
        {
            TypeNameHandling = TypeNameHandling.Auto
        };




    }
}
