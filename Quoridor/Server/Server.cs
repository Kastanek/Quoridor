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
    public class Server
    {

        private readonly TcpListener server;
        private readonly Thread listenThread;
        private Dictionary<Guid, TcpClient> connectedClients = new Dictionary<Guid, TcpClient>();
        private int playersCount;
        private Game game = new Game(9);
        private Dictionary<Guid, Player> players = new Dictionary<Guid, Player>();
        private readonly object moveLocker = new object();
        private readonly object sitNorthLocker = new object();
        private readonly object sitSouthLocker = new object();
        private readonly object sitEastLocker = new object();
        private readonly object sitWestLocker = new object();




        public bool accepting { get; private set; }

        public Server(int players = 2, int port = 1234)
        {
            game.Print();
            Console.WriteLine($"Starting server on port {port} for {players} playersCount...");
            this.playersCount = players;

            server = new TcpListener(IPAddress.Parse("127.0.0.1"), port);

            try
            {
                listenThread = new Thread(new ThreadStart(ListenForClients));
                listenThread.Start();
                accepting = true;
                Console.WriteLine("QuoridorServer started.");
            }
            catch (Exception)
            {
                throw new Exception("Couldn't start server");
            }
        }

        private void ListenForClients()
        {
            server.Start();


            while (true)

            {
                //if (connectedClients.Count < playersCount)
                //{
                TcpClient client = server.AcceptTcpClient();
                Console.WriteLine("Accepted new client.");

                Thread clientThread = new Thread(new ParameterizedThreadStart(HandleClientComm));
                clientThread.Start(client);
                Console.WriteLine($"{playersCount},  {connectedClients.Count}");

                // }
                //else
                //{
                //    Console.WriteLine("Maximum number of clients reached. Cannot accept more connections.");
                //    Thread.Sleep(1000); // sleep for a while to reduce CPU usage
                //}


            }
        }

        private void HandleClientComm(object client)
        {
            TcpClient tcpClient = (TcpClient)client;
            NetworkStream clientStream = tcpClient.GetStream();

            byte[] message = new byte[4096];
            int bytesRead;

            bytesRead = clientStream.Read(message, 0, 4096);
            ASCIIEncoding encoder = new ASCIIEncoding();
            string serverMessage = Encoding.ASCII.GetString(message, 0, bytesRead);
            var player = JsonConvert.DeserializeObject<Player>(serverMessage, settings);
            var clientId = player.Id;
            connectedClients[clientId] = tcpClient;
            Console.WriteLine($"Client {player.Id} connected.");
            players.Add(clientId, player);

            BroadcastLobby();
            while (true)
            {
                if (connectedClients.Count == 1)
                {
                    BroadcastMessage(MessageType.ADMIN, clientId.ToString());
                }
                bytesRead = 0;

                try
                {
                    bytesRead = clientStream.Read(message, 0, 4096);
                }
                catch (IOException)
                {
                    // The client has disconnected
                    HandleClientDisconnection(tcpClient);
                    return;
                }

                if (bytesRead == 0)
                {
                    break;
                }



                string receivedMessage = encoder.GetString(message, 0, bytesRead);
                var json = JsonConvert.DeserializeObject<ServerMessage>(receivedMessage);

                switch (json.Type)
                {
                    case MessageType.MOVE:
                        lock (moveLocker)
                        {
                            Move move = JsonConvert.DeserializeObject<Move>(json.Data);
                            if (move.isWall)
                            {
                                if (!game.PlaceWall(player, move.X * 2 + 1, move.Y * 2 + 1, move.horizontal ? WallOrientation.HORIZONTAL : WallOrientation.VERTICAL)) continue;
                            }
                            else
                            {
                                if (!game.MovePlayer(player, move.X * 2, move.Y * 2)) continue;
                            }

                            Console.WriteLine();
                            game.Print();
                            BroadcastGameState(game.board);
                            if (game.winner != null)
                            {
                                game.winner = null;
                                BroadcastMessage(MessageType.WINNER, player.Id.ToString());
                                game.Reset();
                            }
                        }
                        break;

                    case MessageType.START:
                        if (game.InProgress())
                        {
                            BroadcastEvent(MessageType.RESTART);
                        }
                        else
                        {
                            game.Start();
                            game.Print();
                            BroadcastGameState(game.board);
                        }
                        break;
                    case MessageType.START_NEW:
                        game.Reset();
                        game.Start();
                        game.Print();
                        BroadcastGameState(game.board);
                        break;
                    case MessageType.RESTART:
                        BroadcastGameState(game.board);
                        break;

                    case MessageType.SITTING_SOUTH:
                        lock(sitSouthLocker)
                        {
                        game.SitSouth(players[Guid.Parse(json.Data)]);
                        BroadcastLobby();

                        }
                        break;
                    case MessageType.SITTING_NORTH:
                        lock(sitNorthLocker)
                        {
                        game.SitNorth(players[Guid.Parse(json.Data)]);
                        BroadcastLobby();

                        }
                        break;
                    case MessageType.SITTING_EAST:
                        lock (sitEastLocker)
                        {
                        game.SitEast(players[Guid.Parse(json.Data)]);
                        BroadcastLobby();

                        }
                        break;
                    case MessageType.SITTING_WEST:
                        lock (sitWestLocker)
                        {
                        game.SitWest(players[Guid.Parse(json.Data)]);
                        BroadcastLobby();

                        }
                        break;

                    default:
                        throw new ArgumentException();

                }



            }

           HandleClientDisconnection(tcpClient);
        }

        private void HandleClientDisconnection(TcpClient client)
        {
            client.Close();

            // Remove the client from the list of connected clients
            Guid clientId = connectedClients.First(kvp => kvp.Value == client).Key;
            connectedClients.Remove(clientId);
            game.RemovePlayer(players[clientId]);
            players.Remove(clientId);

            Console.WriteLine($"Client {clientId} disconnected.");
            BroadcastMessage(MessageType.DISCONNECT, clientId.ToString());
            BroadcastLobby();

            // Handle the disconnection according to the rules of the game
            // For example, you might end the game, or replace the disconnected player with a bot
        }
        private void BroadcastGameState(Board board)
        {
            var message = new ServerMessage
            {
                Type = MessageType.GAMESTATE,
                Data = JsonConvert.SerializeObject(board.board, settings)
            };
            var json = JsonConvert.SerializeObject(message);
            byte[] bytes = Encoding.ASCII.GetBytes(json);

            foreach (var client in connectedClients.Values)
            {
                NetworkStream clientStream = client.GetStream();
                clientStream.Write(bytes, 0, bytes.Length);
            }
        }

        private void BroadcastMessage(MessageType type, string data)
        {
            var message = new ServerMessage
            {
                Type = type,
                Data = data
            };
            var json = JsonConvert.SerializeObject(message);
            byte[] bytes = Encoding.ASCII.GetBytes(json);

            foreach (var client in connectedClients.Values)
            {
                NetworkStream clientStream = client.GetStream();
                clientStream.Write(bytes, 0, bytes.Length);
            }
        }
        private void BroadcastLobby()
        {
            var message = new ServerMessage
            {
                Type = MessageType.LOBBY,
                Data = JsonConvert.SerializeObject(game.players, settings)
            };
            var json = JsonConvert.SerializeObject(message);
            byte[] bytes = Encoding.ASCII.GetBytes(json);

            foreach (var client in connectedClients.Values)
            {
                NetworkStream clientStream = client.GetStream();
                clientStream.Write(bytes, 0, bytes.Length);
            }
        }
        private void BroadcastEvent(MessageType type)
        {
            var message = new ServerMessage
            {
                Type = type,
            };
            var json = JsonConvert.SerializeObject(message);
            byte[] bytes = Encoding.ASCII.GetBytes(json);

            foreach (var client in connectedClients.Values)
            {
                NetworkStream clientStream = client.GetStream();
                clientStream.Write(bytes, 0, bytes.Length);
            }
        }
        private static readonly JsonSerializerSettings settings = new JsonSerializerSettings
        {
            TypeNameHandling = TypeNameHandling.Auto
        };

    }
}





