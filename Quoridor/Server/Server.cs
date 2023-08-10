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
    using System.Data;
    using System.Net.WebSockets;

    /// <summary>
    /// QuoridorServer that hosts the game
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

        /// <summary>
        /// Admin Id
        /// </summary>
        private Guid admin;

        /// <summary>
        /// Available commands in chat
        /// </summary>
        private IReadOnlyDictionary<string, ChatCommand> commands;
        #endregion

        #region Constructor
        /// <summary>
        /// Constructor for the server
        /// Initializes the server, Game state, commands and the listenThread
        /// </summary>
        /// <param name="ipAddress">server IP Address, default localhost</param>
        /// <param name="port">server port, default 1234</param>
        /// <exception cref="Exception"></exception>
        public Server(string ipAddress, int port)
        {
            commands = new Dictionary<string, ChatCommand>()
            {
                {"help",new Help() },
                {"rules",new Rules() },
                {"wiki" ,new Rules() },
                {"players",new PlayersInfo(this) },
                {"kick",new Kick(this)},
                {"rickroll",new RickRoll() }
            };
            game = new Game(9);
            tcpServer = new TcpListener(IPAddress.Parse(ipAddress), port);
            listenThread = new Thread(new ThreadStart(ListenForClients));
            Console.WriteLine($"Starting server on {ipAddress} port {port}");
        }
        #endregion

        #region ServerLoops
        /// <summary>
        /// Starts the server and starts listening for incoming connections
        /// </summary>
        /// <exception cref="Exception"></exception>
        public void Start()
        {
            try
            {
                tcpServer.Start();
                listenThread.Start();
                Accepting = true;
                Console.WriteLine("QuoridorServer started.");
            }
            catch (SocketException)
            {
                throw new Exception("Couldn't start server");
            }
        }
        /// <summary>
        /// Listens for incoming connections and starts a new thread for each client
        /// </summary>
        private void ListenForClients()
        {
            Console.WriteLine("Server is accepting incoming client connections...");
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
        /// Main QuoridorServer Loop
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
                // after connection, process init client info

                var serverMessage = ReadMessageFromStream(clientStream);

                var message = JsonConvert.DeserializeObject<TransferMessage>(serverMessage);
                if ((message == null) || (message.Data == null) || message.Type != TransferType.PLAYER_INFO) throw new JsonException("Error deserializing JSON Data");
                var player = JsonConvert.DeserializeObject<Player>(message.Data, JsonSerialization.Settings) ?? throw new JsonException("Error deserializing JSON Data");

                var clientId = player.Id;
                connectedClients[clientId] = tcpClient;
                Console.WriteLine($"Client {player.Id} connected.");
                players[clientId] = player;

                BroadcastLobby();
                if (game.InProgressForThisPlayers())
                    BroadcastGameState();
                BroadcastChatMessage(player, $"has joined the game.");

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
            byte[] bytesLength = new byte[4]; //int is 4 bytes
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
            var json = JsonConvert.DeserializeObject<TransferMessage>(serverMessage) ?? throw new JsonException("Error deserializing JSON Data");

            Console.WriteLine($"Processing a message from \"{player.Name}\"");
            ///Action determined by TransferType is performed
            switch (json.Type)
            {
                //Handle incoming move from client
                case TransferType.MOVE:
                    //Move critical section
                    lock (moveLocker)
                    {
                        var moveData = json.Data ?? throw new JsonException("Error deserializing JSON Data");

                        Move move = JsonConvert.DeserializeObject<Move>(moveData) ?? throw new JsonException("Error deserializing JSON Data");
                        HandleMove(move, player);
                        BroadcastPlayerOnTurn();
                    }
                    break;

                //Handle start of the game
                case TransferType.START:
                    if (game.InProgressForThisPlayers())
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
                        game.Reset();
                        game.Start();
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
                        var south = json.Data ?? throw new JsonException("Error deserializing JSON Data");

                        Guid id = JsonConvert.DeserializeObject<Guid>(south);
                        game.SitSouth(players[id]);
                        BroadcastLobby();
                    }
                    break;
                case TransferType.SITTING_NORTH:
                    lock (sitNorthLocker)
                    {
                        var north = json.Data ?? throw new JsonException("Error deserializing JSON Data");

                        Guid id = JsonConvert.DeserializeObject<Guid>(north);
                        game.SitNorth(players[id]);
                        BroadcastLobby();
                    }
                    break;
                case TransferType.SITTING_EAST:
                    lock (sitEastLocker)
                    {
                        var east = json.Data ?? throw new JsonException("Error deserializing JSON Data");

                        Guid id = JsonConvert.DeserializeObject<Guid>(east);
                        game.SitEast(players[id]);
                        BroadcastLobby();
                    }
                    break;
                case TransferType.SITTING_WEST:
                    lock (sitWestLocker)
                    {
                        var west = json.Data ?? throw new JsonException("Error deserializing JSON Data");

                        Guid id = JsonConvert.DeserializeObject<Guid>(west);
                        game.SitWest(players[id]);
                        BroadcastLobby();

                    }
                    break;
                //Handle new chat messge
                case TransferType.CHAT:
                    var chatData = json.Data ?? throw new JsonException("Error deserializing JSON Data");

                    var chat = JsonConvert.DeserializeObject<string>(chatData) ?? throw new JsonException("Error deserializing JSON Data");

                    if (chat.StartsWith('!'))
                        chat = HandleCommand(player.Id, chat.Substring(1).Split(" ", StringSplitOptions.RemoveEmptyEntries));
                    BroadcastChatMessage(player, chat);
                    break;
                case TransferType.ADMIN:
                    var adminData = json.Data ?? throw new JsonException("Error deserializing JSON Data");

                    admin = JsonConvert.DeserializeObject<Guid>(adminData);
                    BroadcastChatMessage(player, $"Player {players[admin].Name} is Admin");
                    break;

                case TransferType.LOBBY:
                    if (player.Id != admin)
                        break;
                    BroadcastLobby();
                    BroadcastChatMessage(player, "Admin stopped the game!");
                    break;


            }
        }

        /// <summary>
        /// Handle chat Command
        /// </summary>
        /// <param name="author">Command author</param>
        /// <param name="command">Command itself</param>
        /// <returns>string that should update the chat</returns>
        private string HandleCommand(Guid author, params string[] command)
        {
            return commands.GetValueOrDefault(command[0], commands["help"]).Execute(author, command);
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
        /// Broadcasts chat message
        /// </summary>
        /// <param name="player">Player that chats</param>
        /// <param name="message">Chat mnessage</param>
        private void BroadcastChatMessage(Player player, string message)
        {
            var chatMessage = new ChatMessage(player, message);
            var bytes = CreateMessageBytes(TransferType.CHAT, chatMessage);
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

            if (client == null) return;
            // Remove the client from the list of connected clients
            client.Close();
            Guid? clientId = connectedClients.FirstOrDefault(kvp => kvp.Value == client).Key;

            if (clientId == null) return;

            connectedClients.TryRemove((Guid)clientId, out _);
            players.TryRemove((Guid)clientId, out Player? player);

            if (player == null) return;
            game.RemovePlayer(player);
            Console.WriteLine($"Client {clientId} disconnected.");
            BroadcastMessage(TransferType.DISCONNECT, player.Name);
            BroadcastLobby();
        }

        #endregion

        #region  Chat Commands

        /// <summary>
        /// Command Design Pattern -> interface
        /// </summary>
        public interface ChatCommand
        {
            string Execute(Guid author, params string[] args);
        }

        /// <summary>
        /// Command that returns link to game rueles
        /// </summary>
        public class Rules : ChatCommand
        {
            /// <summary>
            /// Executes the command
            /// </summary>
            /// <param name="author">Command author</param>
            /// <param name="args">command args</param>
            /// <returns></returns>
            public string Execute(Guid author, params string[] args)
            {
                return "https://www.ultraboardgames.com/quoridor/game-rules.php";
            }
        }

        /// <summary>
        /// Command that returns help for available commands
        /// </summary>
        public class Help : ChatCommand
        {
            public string Execute(Guid author, params string[] args)
            {
                return "help";
            }
        }

        /// <summary>
        /// Commands that returns info about all players
        /// </summary>
        public class PlayersInfo : ChatCommand
        {
            private Server server;
            public PlayersInfo(Server server)
            {
                this.server = server;
            }
            public string Execute(Guid author, params string[] args)
            {
                if (author != server.admin) return "Unauthorized command";
                return string.Join("\n ", server.players.Select(kvp => $"{kvp.Key} - {kvp.Value.Name}"));
            }
        }
        /// <summary>
        /// Command taht kicks out specified player
        /// </summary>
        public class Kick : ChatCommand
        {
            private Server server;
            public Kick(Server server)
            {
                this.server = server;
            }

            public string Execute(Guid author, params string[] args)
            {
                if (author != server.admin) return "Unauthorized command";
                if (args.Length != 2) return "Command Failed";
                if (!Guid.TryParse(args[1], out var guid)) return "Command Failed";
                if (!server.players.TryGetValue(guid, out var player)) return "Command failed";
                if (guid == server.admin) return "Admin his kicking himself!";
                server.HandleClientDisconnection(server.connectedClients[guid]);
                return $"Ouch!{player.Name} got kicked out by admin!";
            }
        }
        /// <summary>
        /// Self explanatory
        /// </summary>
        public class RickRoll : ChatCommand
        {
            public string Execute(Guid author, params string[] args)
            {
                return $"Watch this https://www.youtube.com/watch?v=dQw4w9WgXcQ!";
            }
        }
        #endregion


    }
}