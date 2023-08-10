using System.Net.Sockets;
using System.Text;
using System.Text.Json.Serialization;
using Common;
using Newtonsoft.Json;


namespace QuoridorClient
{

    /// <summary>
    /// Cllent class is the main class of the client application
    /// Handles the communication with the server and displays the game state to the user
    /// </summary>
    public partial class Client : Form
    {
        #region Fields
        /// <summary>
        /// TcpClient used foŕ communication with the server
        /// </summary>
        private TcpClient client;

        /// <summary>
        /// Client data stream to transfer the data through
        /// </summary>
        private NetworkStream stream;

        /// <summary>
        /// Client ID
        /// </summary>
        private Guid clientId;

        /// <summary>
        /// Client Id
        /// </summary>
        private string name;

        /// <summary>
        /// Whether the game has Started
        /// </summary>
        private bool gameStart;

        /// <summary>
        /// Whether the client is admin
        /// </summary>
        private bool admin;
        /// <summary>
        /// Whether the moves help is currently shown on board
        /// </summary>
        private bool isHelpShown;

        /// <summary>
        /// Buttons to sit players on their positions
        /// </summary>
        private Button[] sittingButtons;

        /// <summary>
        /// Dictionary of player to textBox that tells player's remaining number of walls for the gamme
        /// </summary>
        private Dictionary<Player, TextBox> wallsLeft = new();

        private MenuForm menuForm;

        #endregion

        #region Constructor
        public Client(string name, MenuForm menu, bool admin = false)
        {
            InitializeComponent();
            this.name = name;
            this.admin = admin;
            this.menuForm = menu;
            this.clientId = Guid.NewGuid();

            //making sure the panel is perfect squaare, do not really understand what happens in the bacground as setting the same size in the designer results in completely different values
            gamePanel.Height += 30;
            gamePanel.Width = gamePanel.Height;

            SwitchPanel(lobby);
            sittingButtons = new Button[] { sitNorth, sitSouth, sitWest, sitEast };
            gameSquares = new PawnButton[9, 9];
            gameWalls = new WallButton[8, 8, 2];


            lobbySquares = new PawnButton[9, 9];
            lobbyWalls = new WallButton[8, 8, 2];
            CreateGameBoard(9, gamePanel, gameSquares, gameWalls);
            CreateGameBoard(9, lobbyGame, lobbySquares, lobbyWalls);
            DisableButtons(lobbyGame);
            if (admin)
            {
                startGame.Visible = true;
            }

        }
        #endregion

        #region Communication with Server Methods
        /// <summary>
        /// Connects the client to server
        /// </summary>
        /// <param name="address">server Address</param>
        /// <param name="port">server Port<server/param>
        public void ConnectToServer(string address, int port = 1234)
        {
            try
            {


                client = new TcpClient(address, port);
                stream = client.GetStream();
                SendMessageToServer(TransferType.PLAYER_INFO, new Player(clientId, name));
                if (admin)
                {
                    SendMessageToServer(TransferType.ADMIN, clientId);
                }

                Console.WriteLine("Connected to server.");

                //Start listening for server updates

                Thread serverListenThread = new Thread(new ThreadStart(ListenForServerUpdates));
                serverListenThread.Start();
            }
            catch (ArgumentNullException)
            {
                throw new ClientConnectionException("Could not connect to server");
            }
            catch (ArgumentOutOfRangeException)
            {
                throw new ClientConnectionException("Could not connect to server: selected Port is out of range");
            }
            catch (SocketException)
            {
                throw new ClientConnectionException("Could not connect to server: there is no server available on selected Address and Port");
            }
            catch (IOException)
            {
                throw new ClientConnectionException("Unexpected Client error: ");

            }
            catch (ObjectDisposedException)
            {
                throw new ClientConnectionException("Unexpected Client error: client disconnected");
            }
            catch (Exception e)
            {
                throw new ClientConnectionException("Unexpected Client error" + e.Message);
            }
        }

        private byte[] CreateMessageBytes<T>(TransferType type, T? data = default)
        {
            var message = new TransferMessage
            {
                Type = type,
                Data = data != null ? JsonConvert.SerializeObject(data, JsonSerialization.Settings) : null
            };
            var json = JsonConvert.SerializeObject(message);
            return Encoding.ASCII.GetBytes(json);

        }

        /// <summary>
        /// Sends data to server
        /// Sends the length of the data first and then the data itself
        /// </summary>
        /// <param name="dataBytes">bytes to send</param>
        private void SendDataToServer(byte[] dataBytes)
        {
            if (client != null)
            {
                if (client.Connected)
                {
                    byte[] lengthBytes = BitConverter.GetBytes(dataBytes.Length);
                    stream.Write(lengthBytes, 0, lengthBytes.Length);
                    stream.Write(dataBytes, 0, dataBytes.Length);
                }
            }
        }

        /// <summary>
        /// Sends Move to Server
        /// </summary>
        /// <param name="move">Move to send</param>
        private void SendMoveToServer(Move move)
        {

            var bytes = CreateMessageBytes(TransferType.MOVE, move);
            SendDataToServer(bytes);


        }
        /// <summary>
        /// Sends any message to server
        /// </summary>
        /// <param name="type">type of a transfer</param>
        /// <param name="data">data to send</param>
        private void SendMessageToServer<T>(TransferType type, T? data = default)
        {
            var bytes = CreateMessageBytes(type, data);
            SendDataToServer(bytes);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="buffer"></param>
        /// <param name="offset"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        /// <exception cref="IOException"></exception>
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

        #endregion

        #region Client Loop
        /// <summary>
        /// Listens from updates from the server
        /// ClientLoop
        /// </summary>
        private void ListenForServerUpdates()
        {
            while (true)
            {
                try
                {
                    var message = ReadMessageFromStream(stream);
                    ProcessMessage(message);
                }
                catch (Exception ex)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        menuForm.Show();
                        this.Hide();
                    });
                    MessageBox.Show("Disconnected From Server!\n" + ex.Message);
                    Console.WriteLine("Disconnected From Server!\n" + ex.Message);
                    return;
                }
            }
        }
        #region Client Loop helper functions

        /// <summary>
        /// Reads Message From Sream
        /// </summary>
        /// <param name="stream">stream to read from</param>
        /// <returns>message retrieved from stream</returns>
        private string ReadMessageFromStream(NetworkStream stream)
        {
            byte[] bytesLength = new byte[4]; //int is 4 bytes
            int bytesRead = ReadFully(stream, bytesLength, 0, 4);
            int messageLength = BitConverter.ToInt32(bytesLength, 0);
            byte[] messageBytes = new byte[messageLength];
            ReadFully(stream, messageBytes, 0, messageLength);
            return Encoding.ASCII.GetString(messageBytes);
        }
        /// <summary>
        /// Processes message
        /// </summary>
        /// <param name="message">Message to process</param>
        private void ProcessMessage(string message)
        {
            if (!string.IsNullOrEmpty(message))
            {
                var json = JsonConvert.DeserializeObject<TransferMessage>(message);
                if (json == null)
                    throw new JsonException("Data Transfer from server failed");
                switch (json.Type)
                {
                    case TransferType.GAMESTATE:
                        var boardData = json.Data ?? throw new JsonException("Data Transfer from server failed");
                        var board = JsonConvert.DeserializeObject<GameEntity[,]>(boardData, JsonSerialization.Settings) ?? throw new JsonException("Error retrieving GameState from server");
                        this.Invoke((MethodInvoker)delegate
                        {
                            if (!gameStart)
                            {

                                gamePanel.Controls.Clear();
                                CreateGameBoard(9, gamePanel, gameSquares, gameWalls);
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

                            chat.AppendText($"Player {json.Data} has disconnected!");
                            chat.AppendText(Environment.NewLine);
                        });
                        break;



                    case TransferType.LOBBY:
                        var lobbyData = json.Data ?? throw new JsonException("Data Transfer from server failed");
                        var players = JsonConvert.DeserializeObject<Player[]>(lobbyData, JsonSerialization.Settings) ?? throw new JsonException("Error retrieving Lobby state from server");
                        gameStart = false;
                        this.Invoke((MethodInvoker)delegate
                        {

                            SwitchPanel(lobby);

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
                        Console.WriteLine($"Winner {json.Data}");
                        gameStart = false;

                        this.Invoke((MethodInvoker)delegate
                        {

                            SwitchPanel(lobby);
                            chat.AppendText($"Player {json.Data} has won!");
                            chat.AppendText(Environment.NewLine);

                        });
                        break;

                    case TransferType.RESTORE:
                        if (admin)
                        {
                            gameStart = false;
                            DialogResult dialogResult = MessageBox.Show("There is a stored game state on a server. If you want to recover it, select Yes. If you want to start a new game, select No.",
                                                      "Recover Game", MessageBoxButtons.YesNo);

                            if (dialogResult == DialogResult.Yes)
                            {
                                SendMessageToServer<object>(TransferType.RESTORE);
                            }
                            else if (dialogResult == DialogResult.No)
                            {
                                SendMessageToServer<object>(TransferType.START_NEW);
                            }
                        }
                        break;
                    case TransferType.CHAT:
                        this.Invoke((MethodInvoker)delegate
                        {
                            var chatData = json.Data ?? throw new JsonException("Data Transfer from server failed");
                            var chatMessage = JsonConvert.DeserializeObject<ChatMessage>(chatData, JsonSerialization.Settings) ?? throw new JsonException("Error retrieving Chat message from server");
                            AppendColoredText(chat, $"{chatMessage.Player.Name}: {chatMessage.Message}{Environment.NewLine}", Color.FromArgb(chatMessage.Player.color));
                            chatText.Text = string.Empty;

                        });
                        break;
                    case TransferType.START_FAILED:
                        if (admin)
                        {
                            MessageBox.Show(json.Data);
                        }

                        break;
                    case TransferType.HELP:
                        var movesData = json.Data ?? throw new JsonException("Data Transfer from server failed");
                        var moves = JsonConvert.DeserializeObject<List<NullablePoint>>(movesData, JsonSerialization.Settings) ?? throw new JsonException("Error retrieving moves help from server");
                        foreach (var move in moves)
                            Console.WriteLine(move);
                        this.Invoke((MethodInvoker)delegate
                        {
                            ShowHelp(moves, gameSquares);
                        });

                        break;
                    case TransferType.ONMOVE:
                        var data = json.Data ?? throw new JsonException("Data Transfer from server failed");
                        var player = JsonConvert.DeserializeObject<Player>(data, JsonSerialization.Settings) ?? throw new JsonException("Error retrieving player on turn from server");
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
        #endregion
        #endregion

        #region UI interaction methods
        /// <summary>
        /// Resets Lobby game state
        /// </summary>
        private void ResetLobbyGameState()
        {
            foreach (var square in lobbySquares)
            {
                square.RemovePawn();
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
            if (panelToShow.Visible)
                return;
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
        /// Shows moves help
        /// </summary>
        /// <param name="points">Points to show</param>
        /// <param name="squares">PawnSquares to map the points to</param>
        private void ShowHelp(List<NullablePoint> points, PawnButton[,] squares)
        {
            if (!isHelpShown)
            {
                if (points.Count > 0)
                {
                    var destination = points[0];
                    points.RemoveAt(0);
                    if (destination.X == null && destination.Y != null)
                    {
                        for (var i = 0; i < squares.GetLength(1); i++)
                        {
                            //Map from Game to UI
                            MoveMapper.MapSquareFromGameToUI(i, (int)destination.Y, out int x, out int y);

                            squares[i, y].Highlight();
                        }
                    }
                    if (destination.Y == null && destination.X != null)
                    {
                        for (var i = 0; i < squares.GetLength(0); i++)
                        {
                            //Map from Game to UI
                            MoveMapper.MapSquareFromGameToUI((int)destination.X, i, out int x, out int y);

                            squares[x, i].Highlight();
                        }
                    }

                    foreach (var point in points)
                    {
                        if (point.X != null && point.Y != null)
                        {
                            //Map from Game to UI
                            MoveMapper.MapSquareFromGameToUI((int)point.X, (int)point.Y, out int x, out int y);

                            squares[x, y].PlacePawn(Color.PapayaWhip);
                        }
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
                    if (destination.X == null && destination.Y != null)
                    {
                        for (var i = 0; i < squares.GetLength(1); i++)
                        {
                            //Map from Game to UI
                            MoveMapper.MapSquareFromGameToUI(i, (int)destination.Y, out int x, out int y);

                            squares[i, y].RemoveHighlight();
                        }

                    }
                    if (destination.Y == null && destination.X != null)
                    {
                        for (var i = 0; i < squares.GetLength(0); i++)
                        {
                            //Map from Game to UI
                            MoveMapper.MapSquareFromGameToUI((int)destination.X, i, out int x, out int y);

                            squares[x, i].RemoveHighlight();
                        }
                    }
                    foreach (var point in points)
                    {
                        if (point.X != null && point.Y != null)
                        {
                            //Map from Game to UI
                            MoveMapper.MapSquareFromGameToUI((int)point.X, (int)point.Y, out int x, out int y);

                            squares[x, y].RemovePawn();
                        }
                    }
                }
                isHelpShown = false;
            }
        }

        /// <summary>
        /// Updates the walls left text box for a player
        /// </summary>
        /// <param name="player">Player whose tehxtBox should be updated</param>
        private void UpdateWallsLeft(Player player)
        {
            wallsLeft[player].Text = $"{player.Name} has {player.WallsLeft} walls left";
            wallsLeft[player].ForeColor = Color.FromArgb(player.color);

            // This is a hack to trigger an update of the ForeColor property
            // Microsoft Magic
            wallsLeft[player].BackColor = wallsLeft[player].BackColor;
        }

        /// <summary>
        /// Assigns the textBox to the player based on lobby position
        /// </summary>
        /// <param name="player">Player to assign the text box to</param>
        /// <param name="box">TextBox to assign</param>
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

        /// <summary>
        /// Updates the lobby
        /// </summary>
        /// <param name="tb">TextBox on the position</param>
        /// <param name="sitButton">Button on the position</param>
        /// <param name="startButton">Starting pawn button</param>
        /// <param name="player">Player on the position</param>
        private void UpdateLobby(TextBox tb, Button sitButton, PawnButton startButton, Player player)
        {
            if (player == null)
            {
                tb.Text = string.Empty;
                sitButton.Text = "Sit";
                sitButton.Enabled = true;
                sitButton.BackColor = Control.DefaultBackColor;
                startButton.RemovePawn();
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
                        var wall = (Wall)board[i, j];

                        //Map from Game to UI
                        MoveMapper.MapWallFromGameToUI(wall, out int x, out int y, out int orientation);

                        var btn = walls[x, y, orientation];

                        btn.PlaceWall();
                        DisableUnavailabvleWalls(btn);
                    }
                    else if (board[i, j] is Player)
                    {
                        var player = (Player)board[i, j];

                        //Map from Game to UI
                        MoveMapper.MapSquareFromGameToUI(i, j, out int x, out int y);

                        var button = squares[x, y];
                        button.RemoveHighlight();
                        button.PlacePawn(Color.FromArgb(player.color));
                        UpdateWallsLeft(player);
                    }
                    else if (board[i, j] is EmptySquare)
                    {
                        //Map from Game to UI
                        MoveMapper.MapSquareFromGameToUI(i, j, out int x, out int y);

                        var button = squares[x, y];
                        button.RemoveHighlight();
                        button.RemovePawn();
                    }
                }
            }

            isHelpShown = false;
        }
        /// <summary>
        /// Disables All buttonns in provided Control
        /// </summary>
        /// <param name="parent">Control to disable all buttons in</param>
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
        /// <summary>
        /// Appends colored text to chat
        /// </summary>
        /// <param name="rtb">The textBox</param>
        /// <param name="text">text to append</param>
        /// <param name="color">color of the text</param>
        private void AppendColoredText(RichTextBox rtb, string text, Color color)
        {
            rtb.SelectionStart = rtb.TextLength;
            rtb.SelectionLength = 0;

            rtb.SelectionColor = color;
            rtb.AppendText(text);
            rtb.SelectionColor = rtb.ForeColor;  // Reset to default color
        }

        /// <summary>
        /// Exits the App and closes all resources
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ExitButtonClick(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure to exit the game?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {

                if (admin)
                {
                    SendMessageToServer<object>(TransferType.LOBBY);

                }

                else
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        if (client != null && client.Connected)
                        {
                            stream.Close();
                            client.Close();
                        }
                        menuForm.Show();
                        this.Hide();

                    });
                }
            }
        }

        /// <summary>
        /// Send data about attemtping to sit on position
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SitEastClick(object sender, EventArgs e)
        {
            SendMessageToServer(TransferType.SITTING_EAST, clientId);
        }

        /// <summary>
        /// Send data about attemtping to sit on position
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SitNorthClick(object sender, EventArgs e)
        {
            SendMessageToServer(TransferType.SITTING_NORTH, clientId);
        }

        /// <summary>
        /// Send data about attemtping to sit on position
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SitWestClick(object sender, EventArgs e)
        {
            SendMessageToServer(TransferType.SITTING_WEST, clientId);
        }

        /// <summary>
        /// Send data about attemtping to sit on position
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SitSouthClick(object sender, EventArgs e)
        {
            SendMessageToServer(TransferType.SITTING_SOUTH, clientId);
        }

        /// <summary>
        /// Sends START event to server
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void StartGameClick(object sender, EventArgs e)
        {
            SendMessageToServer<object>(TransferType.START);
        }

        /// <summary>
        /// Sends CHAT event with message to server
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ChatButtonClick(object sender, EventArgs e)
        {
            SendMessageToServer(TransferType.CHAT, chatText.Text);
        }

        /// <summary>
        /// Handles link clicked event in chat
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RichTextBox1LinkClicked(object sender, LinkClickedEventArgs e)
        {
            string link = e.LinkText;

            if (!link.StartsWith("http://") && !link.StartsWith("https://"))
            {
                link = "http://" + link;
            }

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("cmd", $"/c start {link}") { CreateNoWindow = true });
        }

        /// <summary>
        /// Handlse form closing
        /// </summary>
        /// <param name="e"></param>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (client != null && client.Connected)
            {
                stream.Close();
                client.Close();
            }
            Environment.Exit(0);
        }
        #endregion
    }
}

