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
using Common;
using System.Text.Json.Nodes;


namespace QuoridorClient
{

    /// <summary>
    /// Cllent class is the main class of the client application
    /// </summary>
    public partial class Client : Form
    {

        private TcpClient client;
        private NetworkStream stream;
        private Guid clientId;
        private string name;
        private bool gameStart;
        private bool admin;
        private bool isHelpShown;

        private Button[] sittingButtons;
        private Dictionary<Player, TextBox> wallsLeft = new();
        private bool inProgress = false;
        private Panel gp;



        public Client(string name, int port, bool admin = false)
        {
            InitializeComponent();

            //WindowState = FormWindowState.Maximized;
            this.name = name;
            this.admin = admin;
            clientId = Guid.NewGuid();

            // Set the client size to match the working area of the screen
            //Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
            //ClientSize = new Size(workingArea.Width, workingArea.Height);
            //making sure the panel is perfect squaare, do not really understand what happens in the bacground as setting the same size in the designer results in completely different values
            gamePanel.Height += 30;
            gamePanel.Width = gamePanel.Height;

            try
            {

                ConnectToServer(port);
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
                MessageBox.Show("Fatal error");
                Application.Exit();
                // throw new ClientConnectionException("Unexpected Client error: ");

            }
            catch (ObjectDisposedException e)
            {
                throw new ClientConnectionException("Unexpected Client error: client disconnected");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Fatal error");
                Application.Exit();
            }

            SwitchPanel(lobby);
            sittingButtons = new Button[] { sitNorth, sitSouth, sitWest, sitEast };
            gameSquares = new PawnButton[9, 9];
            gameWalls = new WallButton[8, 8, 2];


            lobbySquares = new PawnButton[9, 9];
            lobbyWalls = new WallButton[8, 8, 2];
            createGameBoard(9, gamePanel, gameSquares, gameWalls);
            createGameBoard(9, lobbyGame, lobbySquares, lobbyWalls);
            DisableButtons(lobbyGame);
            if (admin)
            {

                startGame.Visible = true;

            }

        }



        private void ResetLobbyGameState()
        {
            foreach (var square in lobbySquares)
            {
                square.ClearPawn();
            }
            foreach (var wall in lobbyWalls)
            {
                wall.RemoveWall();
            }
        }
        /// <summary>
        /// Switches the panel to the desired one
        /// </summary>
        /// <param name="panelToShow">panel to be switched to and showe</param>
        private void SwitchPanel(Panel panelToShow)
        {

            foreach (Control control in Controls)
            {
                if (control is Panel panel)
                    panel.Visible = false;
            }
            if (panelToShow.Name == "gamePanelWrapper")
                gamePanel.Visible = true;
            panelToShow.Visible = true;
        }

        /// <summary>
        /// Connects to the server
        /// </summary>
        /// <param name="port">the port to connect </param>
        private void ConnectToServer(int port)
        {

            client = new TcpClient("localhost", port);
            stream = client.GetStream();

            SendPlayerInfoToServer(new Player(clientId, name));

            Console.WriteLine("Connected to server.");



            Thread serverListenThread = new Thread(new ThreadStart(ListenForServerUpdates));
            serverListenThread.Start();

        }

        /// <summary>
        /// Sends the move to the server
        /// </summary>
        /// <param name="move"></param>
        /// 
        private void SendDataToServer(byte[] dataBytes)
        {
            byte[] lengthBytes = BitConverter.GetBytes(dataBytes.Length);
            stream.Write(lengthBytes, 0, lengthBytes.Length);
            stream.Write(dataBytes, 0, dataBytes.Length);
        }
        private void SendMoveToServer(Move move)
        {
            if (client != null)
            {
                if (client.Connected)
                {
                    var message = new TransferMessage
                    {
                        Type = TransferType.MOVE,
                        Data = JsonConvert.SerializeObject(move, JsonSerialization.Settings)
                    };

                    string jsonMove = JsonConvert.SerializeObject(message);
                    byte[] buffer = Encoding.ASCII.GetBytes(jsonMove);
                    SendDataToServer(buffer);
                }
            }
        }

        private void SendDataToServer(TransferType type, string data)
        {
            if (client != null)
            {
                if (client.Connected)
                {
                    var message = new TransferMessage
                    {
                        Type = type,
                        Data = data
                    };

                    string jsonMove = JsonConvert.SerializeObject(message);
                    byte[] buffer = Encoding.ASCII.GetBytes(jsonMove);
                    SendDataToServer(buffer);
                }
            }
        }
        private void SendEventToServer(TransferType type)
        {
            if (client != null)
            {
                if (client.Connected)
                {
                    var message = new TransferMessage
                    {
                        Type = type,

                    };

                    string jsonMove = JsonConvert.SerializeObject(message);
                    byte[] buffer = Encoding.ASCII.GetBytes(jsonMove);
                    SendDataToServer(buffer);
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
                    SendDataToServer(buffer);
                    Console.WriteLine("Sent player Detail to server: " + player);
                }
            }
        }
        private int ReadFully(NetworkStream stream, byte[] buffer, int offset, int size)
        {
            int totalRead = 0;
            while (totalRead < size)
            {
                int read = stream.Read(buffer, offset + totalRead, size - totalRead);
                if (read == 0)
                {
                    throw new IOException("Connection closed by remote end.");
                }
                totalRead += read;
            }
            return totalRead;
        }
        private void ListenForServerUpdates()
        {
            byte[] bytesLength = new byte[4];  //int is 4 bytes
            int bytesRead;

            while (true)
            {
                string json = "";

                try
                {
                    //try for socket exception
                    bytesRead = ReadFully(stream, bytesLength, 0, 4);
                    int messageLength = BitConverter.ToInt32(bytesLength, 0);
                    byte[] messageBytes = new byte[messageLength];
                    ReadFully(stream, messageBytes, 0, messageLength);
                    json = Encoding.ASCII.GetString(messageBytes);

                }
                catch (Exception ex)
                {
                    Application.Exit();
                }

                if (!string.IsNullOrEmpty(json))
                {
                    var TransferMessage = JsonConvert.DeserializeObject<TransferMessage>(json);

                    switch (TransferMessage.Type)
                    {
                        case TransferType.GAMESTATE:
                            var board = JsonConvert.DeserializeObject<GameEntity[,]>(TransferMessage.Data, JsonSerialization.Settings);
                            this.Invoke((MethodInvoker)delegate
                            {
                                if (!gameStart)
                                {

                                    gamePanel.Controls.Clear();
                                    createGameBoard(9, gamePanel, gameSquares, gameWalls);
                                    gamePanelWrapper.Controls.Add(gamePanel);
                                    SwitchPanel(gamePanelWrapper);
                                    gameStart = true;

                                }


                                UpdateGameState(board, gameSquares, gameWalls);
                                UpdateGameState(board, lobbySquares, lobbyWalls);

                            });

                            break;

                        case TransferType.DISCONNECT:
                            gameStart = false;
                            this.Invoke((MethodInvoker)delegate
                            {
                                SwitchPanel(lobby);

                                chat.AppendText($"Player {TransferMessage.Data} has disconnected!");
                                chat.AppendText(Environment.NewLine);
                            });
                            break;



                        case TransferType.LOBBY:
                            var players = JsonConvert.DeserializeObject<Player[]>(TransferMessage.Data, JsonSerialization.Settings);
                            this.Invoke((MethodInvoker)delegate
                            {
                                ResetLobbyGameState();
                                UpdateLobby(playerNorth, sitNorth, lobbySquares[0, 4], players[0]);
                                UpdateLobby(playerSouth, sitSouth, lobbySquares[8, 4], players[2]);
                                UpdateLobby(playerWest, sitWest, lobbySquares[4, 0], players[3]);
                                UpdateLobby(playerEast, sitEast, lobbySquares[4, 8], players[1]);

                                AssignPotentialWallsLeftTextBox(players[1], player4);
                                AssignPotentialWallsLeftTextBox(players[3], player2);
                                AssignPotentialWallsLeftTextBox(players[0], player3);
                                AssignPotentialWallsLeftTextBox(players[2], player1);


                            });

                            break;
                        case TransferType.WINNER:
                            Console.WriteLine($"Winner {TransferMessage.Data}");
                            gameStart = false;

                            this.Invoke((MethodInvoker)delegate
                            {

                                SwitchPanel(lobby);
                                chat.AppendText($"Player {TransferMessage.Data} has won!");
                                chat.AppendText(Environment.NewLine);

                            });
                            break;

                        case TransferType.RESTORE:
                            if (admin)
                            {
                                DialogResult dialogResult = MessageBox.Show("There is a stored game state on a server. If you want to recover it, select Yes. If you want to start a new game, select No.",
                                                          "Recover Game", MessageBoxButtons.YesNo);

                                if (dialogResult == DialogResult.Yes)
                                {
                                    SendEventToServer(TransferType.RESTORE);
                                }
                                else if (dialogResult == DialogResult.No)
                                {
                                    SendEventToServer(TransferType.START_NEW);
                                }
                            }
                            break;
                        case TransferType.CHAT:
                            this.Invoke((MethodInvoker)delegate
                            {
                                chat.AppendText(TransferMessage.Data);
                                chat.AppendText(Environment.NewLine);
                                chatText.Text = string.Empty;

                            });
                            break;
                        case TransferType.START_FAILED:
                            if (admin)
                            {
                                MessageBox.Show(TransferMessage.Data);
                            }

                            break;
                        case TransferType.HELP:
                            var moves = JsonConvert.DeserializeObject<List<NullablePoint>>(TransferMessage.Data, JsonSerialization.Settings);
                            foreach (var move in moves)
                                Console.WriteLine(move);
                            this.Invoke((MethodInvoker)delegate
                            {
                                ShowHelp(moves, gameSquares);
                            });

                            break;
                        case TransferType.ONMOVE:
                            var player = JsonConvert.DeserializeObject<Player>(TransferMessage.Data, JsonSerialization.Settings);
                            this.Invoke((MethodInvoker)delegate
                            {
                                onTurnText.Text = player.Name;
                                onTurnText.ForeColor = Color.FromArgb(player.color);
                                onTurnText.BackColor = onTurnText.BackColor;
                            });
                            break;

                    }
                }

            }
        }
        private void ShowHelp(List<NullablePoint> points, PawnButton[,] squares)
        {
            if (!isHelpShown)
            {

                if (points.Count > 0)
                {
                    var destination = points[0];
                    points.RemoveAt(0);
                    if (destination.X == null)
                    {
                        for (var i = 0; i < squares.GetLength(1); i++)
                        {
                            squares[i, (int)(destination.Y / 2)].Highlight();
                        }

                    }
                    if (destination.Y == null)
                    {
                        for (var i = 0; i < squares.GetLength(0); i++)
                        {
                            squares[(int)(destination.X / 2), i].Highlight();
                        }
                    }


                    foreach (var point in points)
                    {
                        squares[(int)(point.X / 2), (int)(point.Y / 2)].PlacePawn(Color.PapayaWhip);
                    }

                }
                isHelpShown = true;
            }
            else
            {
                if (points.Count > 0)
                {
                    var destination = points[0];
                    points.RemoveAt(0);
                    if (destination.X == null)
                    {
                        for (var i = 0; i < squares.GetLength(1); i++)
                        {
                            squares[i, (int)(destination.Y / 2)].RemoveHighlight();
                        }

                    }
                    if (destination.Y == null)
                    {
                        for (var i = 0; i < squares.GetLength(0); i++)
                        {
                            squares[(int)(destination.X / 2), i].RemoveHighlight();
                        }
                    }


                    foreach (var point in points)
                    {
                        squares[(int)(point.X / 2), (int)(point.Y / 2)].ClearPawn();
                    }

                }
                isHelpShown = false;
            }

        }
        private void UpdateWallsLeft(Player player)
        {

            wallsLeft[player].Text = $"{player.Name} has {player.WallsLeft} walls left";
            wallsLeft[player].ForeColor = Color.FromArgb(player.color);


            // This is a hack to trigger an update of the ForeColor property
            // Microsoft Magic
            wallsLeft[player].BackColor = wallsLeft[player].BackColor;

        }
        private void AssignPotentialWallsLeftTextBox(Player player, TextBox box)
        {
            if (player == null)
            {
                box.Visible = false;
                return;
            }
            box.Visible = true;
            wallsLeft[player] = box;
        }
        private void UpdateLobby(TextBox tb, Button sitButton, PawnButton startButton, Player player)
        {
            if (player == null)
            {
                tb.Text = string.Empty;
                sitButton.Text = "Sit";
                sitButton.Enabled = true;
                sitButton.BackColor = Control.DefaultBackColor;
                startButton.ClearPawn();
                return;
            }
            tb.Text = player.Name;
            startButton.PlacePawn(Color.FromArgb(player.color));
            if (player.Id == clientId)
            {
                sitButton.Text = "Leave";
                sitButton.BackColor = Color.FromArgb(player.color);
            }
            else
            {
                sitButton.Enabled = false;
                sitButton.Cursor = Cursors.No;
                sitButton.BackColor = Color.Gray;
            }
        }
        /// <summary>
        /// Updates the game state on the client side
        /// </summary>
        /// <param name="board">board representation gotten from server</param>
        /// <param name="squares">UI representation of the game pawn squares</param>
        /// <param name="walls">UI representation of the Wall squares</param>
        private void UpdateGameState(GameEntity[,] board, PawnButton[,] squares, WallButton[,,] walls)
        {
            for (int i = 0; i < board.GetLength(0); i++)
            {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    if (board[i, j] is Wall)
                    {
                        var wall = board[i, j] as Wall;
                        //TODO MAPPER
                        var btn = walls[(wall.Middle.X - 1) / 2, (wall.Middle.Y - 1) / 2, wall.Orientation == WallOrientation.HORIZONTAL ? 0 : 1];

                        btn.PlaceWall();
                        DisableUnavailabvleWalls(btn);


                    }
                    else if (board[i, j] is Player)
                    {
                        var player = board[i, j] as Player;
                        var button = squares[i / 2, j / 2];
                        button.RemoveHighlight();
                        button.PlacePawn(Color.FromArgb(player.color));
                        UpdateWallsLeft(player);



                    }
                    else if (board[i, j] is EmptySquare)
                    {
                        var button = squares[i / 2, j / 2];
                        button.RemoveHighlight();
                        button.ClearPawn();
                    }

                }
            }

            isHelpShown = false;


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
                MenuForm.Shutdown = true;
                Application.Exit();
            }
        }


        private void sitEast_Click(object sender, EventArgs e)
        {
            SendDataToServer(TransferType.SITTING_EAST, clientId.ToString());
        }

        private void sitNorth_Click(object sender, EventArgs e)
        {
            SendDataToServer(TransferType.SITTING_NORTH, clientId.ToString());
        }

        private void sitWest_Click(object sender, EventArgs e)
        {
            SendDataToServer(TransferType.SITTING_WEST, clientId.ToString());
        }

        private void sitSouth_Click(object sender, EventArgs e)
        {
            SendDataToServer(TransferType.SITTING_SOUTH, clientId.ToString());
        }

        private void startGame_Click(object sender, EventArgs e)
        {
            SendEventToServer(TransferType.START);
        }

        private void chatButton_Click(object sender, EventArgs e)
        {
            SendDataToServer(TransferType.CHAT, $"{name}: {chatText.Text}");
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            Environment.Exit(0);
            // base.OnFormClosing(e);
        }




    }
}

