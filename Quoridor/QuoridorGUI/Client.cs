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
using System.Security.Policy;

namespace QuoridorClient
{
    class ClientConnectionException : Exception
    {
        public ClientConnectionException()
        {
        }

        public ClientConnectionException(string? message) : base(message)
        {
        }
    }
    public partial class Client : Form
    {

        private TcpClient client;
        private NetworkStream stream;
        private Guid clientId;
        // private Panel gamePanel;
        private string name;
        private bool gameStart = false;
        private bool admin = false;
        private Player? winner;
        private Button[] sittingButtons;
        private Dictionary<Player, TextBox> wallsLeft = new();
        private bool inProgress = false;
        public Client(string name)
        {
            //WindowState = FormWindowState.Maximized;
            this.name = name;

            // Set the client size to match the working area of the screen
            //Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
            //ClientSize = new Size(workingArea.Width, workingArea.Height);
            InitializeComponent();
            //gamePanel = createPanel(600);


            DisableButtons(lobbyGame);
            try
            {

                ConnectToServer();
            }
            catch (ArgumentNullException e)
            {
                throw new ClientConnectionException("Could not connect to server");


            }
            catch (ArgumentOutOfRangeException e)
            {
                throw new ClientConnectionException("Could not connect to server: selected port is out of range");


            }
            catch (SocketException e)
            {
                throw new ClientConnectionException("Could not connect to server: there is no server available on selected port");


            }
            catch (IOException ex)
            {
                throw new ClientConnectionException("Unexpected Client error: ");

            }
            catch (ObjectDisposedException e)
            {
                throw new ClientConnectionException("Unexpected Client error: client disconnected");

            }

            SwitchPanel(lobby);
            sittingButtons = new Button[] { sitNorth, sitSouth, sitWest, sitEast };
            clientId = Guid.NewGuid();
            gameSquares = new GameButton[9, 9];
            gameBorders = new Button[8, 8, 2];


            lobbySquares = new GameButton[9, 9];
            lobbyBorders = new Button[8, 8, 2];
            createGameBoard(9, lobbyGame, lobbySquares, lobbyBorders);


            // createGameBoard(9, lobbyGame);
            // Console.WriteLine("consz "+color.ToArgb()+color.ToString());
            //foreach (var button in sittingButtons)
            //{
            //    button.Tag = false;
            //}

        }





        private void SwitchPanel(Panel panelToShow)
        {

            foreach (Control control in Controls)
            {
                if (control is Panel panel)
                    panel.Visible = false;
            }

            // Show the desired panel
            if (panelToShow.Name == "gamePanelWrapper")
                gamePanel.Visible = true;
            panelToShow.Visible = true;
        }


        private void ConnectToServer()
        {


            client = new TcpClient("localhost", 1234);



            stream = client.GetStream();




            SendPlayerInfoToServer(new Player(clientId, name));

            Console.WriteLine("Connected to server.");


            Thread serverListenThread = new Thread(new ThreadStart(ListenForServerUpdates));
            serverListenThread.Start();

        }

        private void SendMoveToServer(Move move)
        {
            if (client != null)
            {
                if (client.Connected)
                {
                    var message = new ServerMessage
                    {
                        Type = MessageType.MOVE,
                        Data = JsonConvert.SerializeObject(move, settings)
                    };

                    string jsonMove = JsonConvert.SerializeObject(message);
                    byte[] buffer = Encoding.ASCII.GetBytes(jsonMove);
                    stream.Write(buffer, 0, buffer.Length);
                }
            }
        }

        private void SendDataToServer(MessageType type, Guid id)
        {
            if (client != null)
            {
                if (client.Connected)
                {
                    var message = new ServerMessage
                    {
                        Type = type,
                        Data = id.ToString()
                    };

                    string jsonMove = JsonConvert.SerializeObject(message);
                    byte[] buffer = Encoding.ASCII.GetBytes(jsonMove);
                    stream.Write(buffer, 0, buffer.Length);
                }
            }
        }
        private void SendEventToServer(MessageType type)
        {
            if (client != null)
            {
                if (client.Connected)
                {
                    var message = new ServerMessage
                    {
                        Type = type,

                    };

                    string jsonMove = JsonConvert.SerializeObject(message);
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


        private void SendEventToServer(Player player)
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


        private void ListenForServerUpdates()
        {
            byte[] message = new byte[16384];
            int bytesRead;

            while (true)
            {
                bytesRead = stream.Read(message, 0, 16384);
                string json = Encoding.ASCII.GetString(message, 0, bytesRead);

                if (!string.IsNullOrEmpty(json))
                {
                    var serverMessage = JsonConvert.DeserializeObject<ServerMessage>(json);

                    switch (serverMessage.Type)
                    {
                        case MessageType.GAMESTATE:
                            var board = JsonConvert.DeserializeObject<GameEntity[,]>(serverMessage.Data, settings);
                            this.Invoke((MethodInvoker)delegate
                            {
                                if (!gameStart)
                                {
                                    gamePanel.Controls.Clear();
                                    lobbyGame.Controls.Clear();

                                    createGameBoard(9, gamePanel, gameSquares, gameBorders);
                                    gamePanelWrapper.Controls.Add(gamePanel);

                                    // createGameBoard(9, lobbyGame, lobbySquares, lobbyBorders);
                                    SwitchPanel(gamePanelWrapper);


                                    gameStart = true;

                                }
                                //Thread.Sleep(2000);
                                UpdateGameState(board, gameSquares, gameBorders);
                                UpdateGameState(board, lobbySquares, lobbyBorders);

                            });

                            break;

                        case MessageType.DISCONNECT:
                            var client = Guid.Parse(serverMessage.Data);
                            gameStart = false;
                            this.Invoke((MethodInvoker)delegate
                            {
                                SwitchPanel(lobby);

                            });
                            break;

                        case MessageType.ADMIN:
                            var adminId = Guid.Parse(serverMessage.Data);
                            if (adminId == clientId)
                            {
                                admin = true;
                                this.Invoke((MethodInvoker)delegate
                                {
                                    startGame.Visible = true;
                                });
                            }
                            break;

                        case MessageType.LOBBY:
                            var players = JsonConvert.DeserializeObject<Player[]>(serverMessage.Data, settings);
                            this.Invoke((MethodInvoker)delegate
                            {
                                UpdateLobby(playerNorth, sitNorth, players[0]);
                                UpdateLobby(playerSouth, sitSouth, players[2]);
                                UpdateLobby(playerWest, sitWest, players[3]);
                                UpdateLobby(playerEast, sitEast, players[1]);

                                AssignPotentialWallsLeftTextBox(players[1], player1);
                                AssignPotentialWallsLeftTextBox(players[3], player2);
                                AssignPotentialWallsLeftTextBox(players[0], player3);
                                AssignPotentialWallsLeftTextBox(players[2], player4);

                                createGameBoard(9, lobbyGame, lobbySquares, lobbyBorders);
                            });

                            break;
                        case MessageType.WINNER:
                            Console.WriteLine($"Winner {serverMessage.Data}");
                            gameStart = false;
                            player1.Visible = false;
                            player2.Visible = false;
                            player3.Visible = false;
                            player4.Visible = false;
                            this.Invoke((MethodInvoker)delegate
                            {

                                SwitchPanel(lobby);

                            });
                            break;

                        case MessageType.RESTART:
                            if (admin)
                            {
                                DialogResult dialogResult = MessageBox.Show("There is a stored game state on a server. If you want to recover it, select Yes. If you want to start a new game, select No.",
                                                          "Recover Game", MessageBoxButtons.YesNo);

                                if (dialogResult == DialogResult.Yes)
                                {
                                    SendEventToServer(MessageType.RESTART);
                                }
                                else if (dialogResult == DialogResult.No)
                                {
                                    SendEventToServer(MessageType.START_NEW);
                                }
                            }
                            break;

                    }
                }
            }
        }
        private void UpdateWallsLeft(Player player)
        {
            //wallsLeft[player].BackColor = Color.Yellow;
            wallsLeft[player].ForeColor = Color.FromArgb(player.color);
            wallsLeft[player].Text = $"{player.Name} has {player.WallsLeft} walls left";
        }
        private void AssignPotentialWallsLeftTextBox(Player player, TextBox box)
        {
            if (player == null)
                return;
            box.Visible = true;
            wallsLeft[player] = box;
        }
        private void UpdateLobby(TextBox tb, Button sitButton, Player player)
        {
            if (player == null)
            {
                tb.Text = string.Empty;
                sitButton.Text = "Sit";
                sitButton.Enabled = true;
                sitButton.BackColor = Control.DefaultBackColor;
                return;
            }
            tb.Text = player.Name;
            if (player.Id == clientId)
            {
                sitButton.Text = "Leave";
                sitButton.BackColor = Color.Gray;
            }
            else
            {
                sitButton.Enabled = false;
                sitButton.Cursor = Cursors.No;
                sitButton.BackColor = Color.Gray;
            }
        }
        private void UpdateGameState(GameEntity[,] board, GameButton[,] squares, Button[,,] borders)
        {
            for (int i = 0; i < board.GetLength(0); i++)
            {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    if (board[i, j] is Wall)
                    {
                        var wall = board[i, j] as Wall;
                        //TODO MAPPER
                        var btn = borders[(wall.Middle.X - 1) / 2, (wall.Middle.Y - 1) / 2, wall.Orientation == WallOrientation.HORIZONTAL ? 0 : 1];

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
                        squares[i / 2, j / 2].DrawCircle(Color.FromArgb(player.color));
                        UpdateWallsLeft(player);



                        if (player.isWinner)
                            winner = player;
                    }
                    else if (board[i, j] is EmptySquare)
                    {
                        squares[i / 2, j / 2].ClearCircle();
                    }

                }
            }

            if (winner != null)
            {
                Console.WriteLine($"Player \"{winner.Name}\" won!");

            }


        }

        private void DisableButtons(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Button)
                {
                    ((Button)control).Enabled = false;
                }
                else
                {
                    DisableButtons(control);
                }
            }
        }

        private void exitButton_Click_1(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure to exit the game?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                // Close the connection
                if (client != null && client.Connected)
                {
                    stream.Close();
                    client.Close();
                }

                Application.Exit();
            }
        }
        private static readonly JsonSerializerSettings settings = new JsonSerializerSettings
        {
            TypeNameHandling = TypeNameHandling.Auto
        };

        private void sitEast_Click(object sender, EventArgs e)
        {
            SendDataToServer(MessageType.SITTING_EAST, clientId);
        }

        private void sitNorth_Click(object sender, EventArgs e)
        {
            SendDataToServer(MessageType.SITTING_NORTH, clientId);
        }

        private void sitWest_Click(object sender, EventArgs e)
        {
            SendDataToServer(MessageType.SITTING_WEST, clientId);
        }

        private void sitSouth_Click(object sender, EventArgs e)
        {
            SendDataToServer(MessageType.SITTING_SOUTH, clientId);
        }

        private void startGame_Click(object sender, EventArgs e)
        {
            SendEventToServer(MessageType.START);
        }


    }
}
