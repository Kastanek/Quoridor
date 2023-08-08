namespace QuoridorServer
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Sockets;
    using System.Net;
    using System.Text;
    using Common;
    using System.IO;
    using Newtonsoft.Json;

    /// <summary>
    /// Server that hosts the game
    /// Uses TCP protocol via .NET.Sockets's TcpListener and TcpClient
    /// </summary>
    public class Server
    {
        #region Fields
        /// <summary>
        /// Maximum number of connections the server can accept
        /// </summary>
        private const int MAX_CLIENTS = 8;

        /// <summary>
        /// TCPListener that listens for incoming connections
        /// </summary>
        private readonly TcpListener tcpServer;

        /// <summary>
        /// Dictionary of connected clients to the server
        /// </summary>
        private ConcurrentDictionary<Guid, TcpClient> connectedClients = new ConcurrentDictionary<Guid, TcpClient>();

        /// <summary>
        /// Game object that holds the game state
        /// </summary>
        private Game game;

        /// <summary>
        /// Players
        /// </summary>
        private ConcurrentDictionary<Guid, Player> players = new ConcurrentDictionary<Guid, Player>();

        /// <summary>
        /// Thread for listening for incoming connections
        /// </summary>
        private readonly Thread listenThread;

        /// <summary>
        /// For locking the move critical section
        /// </summary>
        /// 
        private readonly object moveLocker = new object();

        /// <summary>
        /// For locking sititng on North critical section
        /// </summary>
        private readonly object sitNorthLocker = new object();

        /// <summary>
        /// For locking sititng on South critical section
        /// </summary>
        private readonly object sitSouthLocker = new object();

        /// <summary>
        /// For locking sititng on East critical section
        /// </summary>
        private readonly object sitEastLocker = new object();

        /// <summary>
        /// For locking sititng on West critical section
        /// </summary>
        private readonly object sitWestLocker = new object();

        /// <summary>
        /// Whether the server is Accepting incoming connections
        /// </summary>
        public bool Accepting { get; private set; }

        #endregion

        #region Constructor
        /// <summary>
        /// Constructor for the server
        /// Initializes the server and Game state and starts listening for incoming connections
        /// </summary>
        /// <param name="ipAddress">server IP Address, default localhost</param>
        /// <param name="port">server port, default 1234</param>
        /// <exception cref="Exception"></exception>
        public Server(string ipAddress, int port = 1234)
        {
            game = new Game(9);
            tcpServer = new TcpListener(IPAddress.Parse(ipAddress), port);
            Console.WriteLine($"Starting server {ipAddress} on port {port}");
            try
            {
                listenThread = new Thread(new ThreadStart(ListenForClients));
                listenThread.Start();
                Accepting = true;
                Console.WriteLine("QuoridorServer started.");
            }
            catch (SocketException)
            {
                throw new Exception("Couldn't start server");
            }
        }
        #endregion

        #region ServerLoops
        /// <summary>
        /// Listens for incoming connections and starts a new thread for each client
        /// </summary>
        private void ListenForClients()
        {
            tcpServer.Start();
            while (Accepting)

            {
                if (connectedClients.Count <= MAX_CLIENTS)
                {
                    TcpClient client = tcpServer.AcceptTcpClient();
                    Console.WriteLine("Accepted new client.");

                    Thread clientThread = new Thread(new ParameterizedThreadStart(HandleClientCommunication));
                    clientThread.Start(client);

                }
                else
                {
                    Console.WriteLine("Maximum number of clients reached. Cannot accept more connections.");
                    Thread.Sleep(1000); // sleep for a while to reduce CPU usage
                }
            }
        }
        /// <summary>
        /// Handles clients communivation
        /// Main Server Loop
        /// </summary>
        /// <param name="client"></param>
        private void HandleClientCommunication(object? client)
        {
            if (client == null)
                return;
            TcpClient tcpClient = (TcpClient)client;
            NetworkStream clientStream = tcpClient.GetStream();

            try
            {
                // after connection, process client info

                var serverMessage = ReadMessageFromStream(clientStream);
                var message = JsonConvert.DeserializeObject<TransferMessage>(serverMessage);
                if ((message == null) || message.Type != TransferType.PLAYER_INFO) return;
                var player = JsonConvert.DeserializeObject<Player>(message.Data, JsonSerialization.Settings);
                var clientId = player.Id;
                connectedClients[clientId] = tcpClient;
                Console.WriteLine($"Client {player.Id} connected.");
                players[clientId]= player;

                //Broadacst current lobby state to the new client
                BroadcastLobby();
                BroadcastMessage(TransferType.CHAT, $"{player.Name} has joined the game.");

                // Handle any incoming messages
                while (true)
                {
                    var clientUpdate = ReadMessageFromStream(clientStream);
                    ProcessMessage(clientUpdate, player);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error handling client communication: {ex.Message}");
                HandleClientDisconnection(tcpClient);
            }
        }
        #endregion
        #region Server Loop helper methods

        /// <summary>
        /// Reads Message From Sream
        /// </summary>
        /// <param name="stream">stream to read from</param>
        /// <returns>message retrieved from stream</returns>
        private string ReadMessageFromStream(NetworkStream stream)
        {
            byte[] bytesLength = new byte[4];
            int bytesRead = ReadFully(stream, bytesLength, 0, 4);
            int messageLength = BitConverter.ToInt32(bytesLength, 0);
            byte[] messageBytes = new byte[messageLength];
            ReadFully(stream, messageBytes, 0, messageLength);
            return Encoding.ASCII.GetString(messageBytes);
        }

        /// <summary>
        /// Processes incoming messages
        /// </summary>
        /// <param name="serverMessage">Incoming message</param>
        /// <param name="player">Player that has sent the message</param>
        private void ProcessMessage(string serverMessage, Player player)
        {
            var json = JsonConvert.DeserializeObject<TransferMessage>(serverMessage);
            if (json == null) return;

            ///Action determined by TransferType is performed
            switch (json.Type)
            {
                //Handle incoming move from client
                case TransferType.MOVE:

                    //Move critical section
                    lock (moveLocker)
                    {
                        Move move = JsonConvert.DeserializeObject<Move>(json.Data);
                        HandleMove(move, player);
                        BroadcastPlayerOnTurn();
                    }
                    break;

                //Handle start of the game
                case TransferType.START:
                    if (game.InProgress())
                    {
                        BroadcastEvent(TransferType.RESTORE);
                    }
                    else
                    {
                        if (!game.Start())
                        {
                            BroadcastMessage(TransferType.START_FAILED, "Not enough players to start the game.");
                            break;
                        }
                        BroadcastGameState();
                        BroadcastPlayerOnTurn();
                    }
                    break;

                //Handle start of the game
                case TransferType.START_NEW:
                    game.Reset();
                    game.Start();
                    game.Print();
                    BroadcastGameState();
                    BroadcastPlayerOnTurn();
                    break;

                //Handle restart of the game
                case TransferType.RESTORE:
                    game.Restore();
                    BroadcastGameState();
                    break;

                //Handle client sittings for all positions, critical sections
                case TransferType.SITTING_SOUTH:
                    lock (sitSouthLocker)
                    {
                        Guid id = JsonConvert.DeserializeObject<Guid>(json.Data);
                        game.SitSouth(players[id]);
                        BroadcastLobby();
                    }
                    break;
                case TransferType.SITTING_NORTH:
                    lock (sitNorthLocker)
                    {
                        Guid id = JsonConvert.DeserializeObject<Guid>(json.Data);
                        game.SitNorth(players[id]);
                        BroadcastLobby();
                    }
                    break;
                case TransferType.SITTING_EAST:
                    lock (sitEastLocker)
                    {
                        Guid id = JsonConvert.DeserializeObject<Guid>(json.Data);
                        game.SitEast(players[id]);
                        BroadcastLobby();
                    }
                    break;
                case TransferType.SITTING_WEST:
                    lock (sitWestLocker)
                    {
                        Guid id = JsonConvert.DeserializeObject<Guid>(json.Data);
                        game.SitWest(players[id]);
                        BroadcastLobby();

                    }
                    break;
                //Handle new chat messge
                case TransferType.CHAT:
                    var chat = JsonConvert.DeserializeObject<string>(json.Data);
                    BroadcastMessage(TransferType.CHAT, chat);
                    break;
            }
        }

        #endregion
        #region Communication Methods

        #region Helper Communication Methods




        /// <summary>
        /// Reads the stream until the buffer is full
        /// </summary>
        /// <param name="stream">Stream to read from</param>
        /// <param name="buffer">Buffer to full</param>
        /// <param name="offset">Offset to start readin ´f from</param>
        /// <param name="size">Total size to read</param>
        /// <returns>total number of read bytes</returns>
        /// <exception cref="IOException">If stream is unavailable to read from</exception>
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

        /// <summary>
        /// Creates byte array to send via the network stream
        /// </summary>
        /// <typeparam name="T">any object to send</typeparam>
        /// <param name="type">TransferType of the message</param>
        /// <param name="data">Data itself</param>
        /// <returns></returns>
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
        #endregion



        /// <summary>
        /// Broadcasts data to all clients
        /// Sends the messgae Lenght first and then the data itself
        /// </summary>
        /// <param name="messageBytes">data to send</param>
        private void BroadcastToAllClients(byte[] messageBytes)
        {
            byte[] lengthBytes = BitConverter.GetBytes(messageBytes.Length);


            foreach (var client in connectedClients.Values)
            {
                NetworkStream clientStream = client.GetStream();
                clientStream.Write(lengthBytes, 0, lengthBytes.Length);
                clientStream.Write(messageBytes, 0, messageBytes.Length);
            }
        }
        /// <summary>
        /// Broadcasts data to specified client
        /// </summary>
        /// <param name="client">Client to send data to</param>
        /// <param name="messageBytes">Data tos end</param>
        private void BroadcastToClient(TcpClient client, byte[] messageBytes)
        {
            byte[] lengthBytes = BitConverter.GetBytes(messageBytes.Length);
            NetworkStream clientStream = client.GetStream();
            clientStream.Write(lengthBytes, 0, lengthBytes.Length);
            clientStream.Write(messageBytes, 0, messageBytes.Length);
        }

        /// <summary>
        /// Broadcasts the board to all clients to update their UI
        /// </summary>
        private void BroadcastGameState()
        {
            var bytes = CreateMessageBytes(TransferType.GAMESTATE, game.board.board);
            BroadcastToAllClients(bytes);
        }
        /// <summary>
        /// Broadcasts current player on turn in the game
        /// </summary>
        private void BroadcastPlayerOnTurn()
        {
            var bytes = CreateMessageBytes(TransferType.ONMOVE, game.playerOnTurn);
            BroadcastToAllClients(bytes);
        }


        /// <summary>
        /// Broadcats the lobby to all clients to update their UI
        /// </summary>
        private void BroadcastLobby()
        {
            var bytes = CreateMessageBytes(TransferType.LOBBY, game.players);
            BroadcastToAllClients(bytes);
        }

        /// <summary>
        /// Broadcasts moves Help to specified client
        /// </summary>
        /// <param name="player">Player that requested help</param>
        /// <param name="moves">Moves help</param>
        private void BroadcastHelp(Player player, List<NullablePoint> moves)
        {
            var bytes = CreateMessageBytes(TransferType.HELP, moves);
            var client = connectedClients[player.Id];
            BroadcastToClient(client, bytes);

        }
        /// <summary>
        /// Broadcasts an event to all clients
        /// </summary>
        /// <param name="type"></param>
        private void BroadcastEvent(TransferType type)
        {
            var bytes = CreateMessageBytes<object>(type);
            BroadcastToAllClients(bytes);
        }

        /// <summary>
        /// General function that can be used to Broadcast any data to all clients
        /// </summary>
        /// <typeparam name="T">any type</typeparam>
        /// <param name="type">TransferType of the message</param>
        /// <param name="data">Data itself</param>
        private void BroadcastMessage<T>(TransferType type, T data)
        {
            var bytes = CreateMessageBytes(type, data);
            BroadcastToAllClients(bytes);
        }
        #endregion

        #region Helper Methods
        /// <summary>
        /// Hnadles the move made by player
        /// </summary>
        /// <param name="move">Move done</param>
        /// <param name="player">Player that moved</param>
        private void HandleMove(Move move, Player player)
        {
            //Mapping from UI to game indeces
            int x, y;
            WallOrientation orientation;
            MoveMapper.MapFromUIToGame(move, out x, out y, out orientation);

            //process the move

            if (move.IsWall)
            {
                if (!game.PlaceWall(player, x, y, orientation))
                {
                    Console.WriteLine("Wall cannot be placed");
                    return;
                }
                Console.WriteLine("Wall succesfully placed");
                BroadcastGameState();
                game.Print();
            }
            else
            {
                var type = game.MovePlayer(player, x, y);
                switch (type)
                {
                    case Game.MoveType.VALID:
                        BroadcastGameState();
                        game.Print();

                        //If the game is over, broadcast the winner
                        if (game.winner != null)
                        {
                            BroadcastMessage(TransferType.WINNER, player.Name);
                            game.Reset();
                        }

                        break;
                    case Game.MoveType.INVALID:
                        break;

                    case Game.MoveType.SHOW:
                        var moves = game.GetHelp(player);
                        BroadcastHelp(player, moves);
                        break;

                }

            }
        }
        /// <summary>
        /// Hnaldes client disconnection
        /// </summary>
        /// <param name="client"></param>
        private void HandleClientDisconnection(TcpClient client)
        {
            client.Close();

            // Remove the client from the list of connected clients
            Guid clientId = connectedClients.First(kvp => kvp.Value == client).Key;
            connectedClients.TryRemove(clientId, out TcpClient removed);
            game.RemovePlayer(players[clientId]);
            BroadcastMessage(TransferType.DISCONNECT, players[clientId].Name);
            players.Remove(clientId,out Player player);

            Console.WriteLine($"Client {clientId} disconnected.");
            BroadcastLobby();
        }
        #endregion
    }
}