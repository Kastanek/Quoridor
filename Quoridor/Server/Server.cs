namespace QuoridorServer
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Sockets;
    using System.Net;
    using System.Text;
    using System.Threading.Tasks;
    using Quoridor;
    using System.Drawing;
    using System.Drawing.Printing;
    using System.IO;
    using Newtonsoft.Json;
    using Common;
    using System.Collections.Concurrent;
    using System.Numerics;
    using System.Threading.Tasks.Dataflow;

    /// <summary>
    /// Server that hosts the game
    /// Uses TCP protocol via .NET.Sockets's TcpListener and TcpClient
    /// </summary>
    public class Server
    {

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
        private Dictionary<Guid, TcpClient> connectedClients = new Dictionary<Guid, TcpClient>();

        /// <summary>
        /// Game object that holds the game state
        /// </summary>
        private Game game;

        /// <summary>
        /// Players
        /// </summary>
        private Dictionary<Guid, Player> players = new Dictionary<Guid, Player>();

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

        public bool accepting { get; private set; }

        /// <summary>
        /// Constructor for the server
        /// Initializes the server and Game state and starts listening for incoming connections
        /// </summary>
        /// <param name="ipAddress">server IP Address, default localhost</param>
        /// <param name="port">server port, default 1234</param>
        /// <exception cref="Exception"></exception>
        public Server(string ipAddress = "127.0.0.1", int port = 1234)
        {
            game = new Game(9);
            tcpServer = new TcpListener(IPAddress.Parse(ipAddress), port);
            Console.WriteLine($"Starting server {ipAddress} on port {port}");
            try
            {
                listenThread = new Thread(new ThreadStart(ListenForClients));
                listenThread.Start();
                accepting = true;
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
            tcpServer.Start();
            while (true)

            {
                if (connectedClients.Count <= MAX_CLIENTS)
                {
                    TcpClient client = tcpServer.AcceptTcpClient();
                    Console.WriteLine("Accepted new client.");

                    Thread clientThread = new Thread(new ParameterizedThreadStart(HandleClientComm));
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
        /// Handles clients communivation
        /// </summary>
        /// <param name="client"></param>
        /// <exception cref="ArgumentException"></exception>
        private void HandleClientComm(object client)
        {
            TcpClient tcpClient = (TcpClient)client;
            NetworkStream clientStream = tcpClient.GetStream();

            byte[] bytesLength = new byte[4];
            int bytesRead;
            string serverMessage = "";
            try
            {


                bytesRead = ReadFully(clientStream, bytesLength, 0, 4);
                int messageLength = BitConverter.ToInt32(bytesLength, 0);
                byte[] messageBytes = new byte[messageLength];
                ReadFully(clientStream, messageBytes, 0, messageLength);
                serverMessage = Encoding.ASCII.GetString(messageBytes);
            }
            catch (Exception ex)
            {
                return;
            }

            var player = JsonConvert.DeserializeObject<Player>(serverMessage, JsonSerialization.Settings);
            var clientId = player.Id;
            connectedClients[clientId] = tcpClient;
            Console.WriteLine($"Client {player.Id} connected.");
            players.Add(clientId, player);

            BroadcastLobby();

            BroadcastMessage(TransferType.CHAT, $"{player.Name} has joined the game.");
            while (true)
            {

                try
                {
                    bytesRead = ReadFully(clientStream, bytesLength, 0, 4);
                    int messageLength = BitConverter.ToInt32(bytesLength, 0);
                    byte[] messageBytes = new byte[messageLength];
                    ReadFully(clientStream, messageBytes, 0, messageLength);
                    serverMessage = Encoding.ASCII.GetString(messageBytes);
                }
                catch (Exception ex)
                {
                    break;
                }
                var json = JsonConvert.DeserializeObject<TransferMessage>(serverMessage);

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
                            BroadcastOnTurn(game.playerOnTurn);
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
                            BroadcastGameState(game.board);
                            BroadcastOnTurn(game.playerOnTurn);
                        }
                        break;

                    //Handle start of the game
                    case TransferType.START_NEW:
                        game.Reset();
                        game.Start();
                        game.Print();
                        BroadcastGameState(game.board);
                        BroadcastOnTurn(game.playerOnTurn);
                        break;

                    //Handle restart of the game
                    case TransferType.RESTORE:
                        game.Restore();
                        BroadcastGameState(game.board);
                        break;

                    //Handle client sittings for all positions, critical sections
                    case TransferType.SITTING_SOUTH:
                        lock (sitSouthLocker)
                        {
                            game.SitSouth(players[Guid.Parse(json.Data)]);
                            BroadcastLobby();

                        }
                        break;
                    case TransferType.SITTING_NORTH:
                        lock (sitNorthLocker)
                        {
                            game.SitNorth(players[Guid.Parse(json.Data)]);
                            BroadcastLobby();

                        }
                        break;
                    case TransferType.SITTING_EAST:
                        lock (sitEastLocker)
                        {
                            game.SitEast(players[Guid.Parse(json.Data)]);
                            BroadcastLobby();

                        }
                        break;
                    case TransferType.SITTING_WEST:
                        lock (sitWestLocker)
                        {
                            game.SitWest(players[Guid.Parse(json.Data)]);
                            BroadcastLobby();

                        }
                        break;
                    //Handle new chat messge
                    case TransferType.CHAT:
                        BroadcastMessage(TransferType.CHAT, json.Data);

                        break;

                    default:
                        throw new ArgumentException();
                }
            }

            HandleClientDisconnection(tcpClient);
        }

        private void HandleMove(Move move, Player player)
        {

            if (move.IsWall)
            {
                if (!game.PlaceWall(player, move.X * 2 + 1, move.Y * 2 + 1, move.Horizontal ? WallOrientation.HORIZONTAL : WallOrientation.VERTICAL))
                {
                    Console.WriteLine("Wall cannot be placed");
                    return;
                }
                Console.WriteLine("Wall succesfully placed");
                BroadcastGameState(game.board);
                game.Print();
            }
            else
            {
                var type = game.MovePlayer(player, move.X * 2, move.Y * 2);
                switch (type)
                {
                    case Game.MoveType.VALID:
                        BroadcastGameState(game.board);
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
            connectedClients.Remove(clientId);
            game.RemovePlayer(players[clientId]);
            BroadcastMessage(TransferType.DISCONNECT, players[clientId].Name);
            players.Remove(clientId);

            Console.WriteLine($"Client {clientId} disconnected.");
            BroadcastLobby();
        }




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
        /// <param name="board"></param>
        private void BroadcastGameState(Board board)
        {
            var message = new TransferMessage
            {
                Type = TransferType.GAMESTATE,
                Data = JsonConvert.SerializeObject(board.board, JsonSerialization.Settings)
            };
            var json = JsonConvert.SerializeObject(message);
            byte[] bytes = Encoding.ASCII.GetBytes(json);

            BroadcastToAllClients(bytes);
        }
        private void BroadcastOnTurn(Player player)
        {
            var message = new TransferMessage
            {
                Type = TransferType.ONMOVE,
                Data = JsonConvert.SerializeObject(player, JsonSerialization.Settings)
            };
            var json = JsonConvert.SerializeObject(message);
            byte[] bytes = Encoding.ASCII.GetBytes(json);

            BroadcastToAllClients(bytes);
        }

        private void BroadcastMessage(TransferType type, string data)
        {
            var message = new TransferMessage
            {
                Type = type,
                Data = data
            };
            var json = JsonConvert.SerializeObject(message);
            byte[] bytes = Encoding.ASCII.GetBytes(json);

            BroadcastToAllClients(bytes);
        }

        /// <summary>
        /// Broadcats the lobby to all clients to update their UI
        /// </summary>
        private void BroadcastLobby()
        {
            var message = new TransferMessage
            {
                Type = TransferType.LOBBY,
                Data = JsonConvert.SerializeObject(game.players, JsonSerialization.Settings)
            };
            var json = JsonConvert.SerializeObject(message);
            byte[] bytes = Encoding.ASCII.GetBytes(json);

            BroadcastToAllClients(bytes);
        }


        private void BroadcastHelp(Player player, List<NullablePoint> moves)
        {
            var message = new TransferMessage
            {
                Type = TransferType.HELP,
                Data = JsonConvert.SerializeObject(moves, JsonSerialization.Settings)
            };
            var json = JsonConvert.SerializeObject(message);
            byte[] bytes = Encoding.ASCII.GetBytes(json);

            var client = connectedClients[player.Id];

            BroadcastToClient(client, bytes);

        }
        /// <summary>
        /// Broadcasts an event to all clients
        /// </summary>
        /// <param name="type"></param>
        private void BroadcastEvent(TransferType type)
        {
            var message = new TransferMessage
            {
                Type = type,
            };
            var json = JsonConvert.SerializeObject(message);
            byte[] bytes = Encoding.ASCII.GetBytes(json);

            BroadcastToAllClients(bytes);
        }

    }
}





