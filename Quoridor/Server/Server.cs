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

        public Server(string ipAddress = "127.0.0.1", int port = 1234)
        {
            game.Print();
            Console.WriteLine($"Starting server {ipAddress} on port {port}");

            server = new TcpListener(IPAddress.Parse(ipAddress), port);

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
            var player = JsonConvert.DeserializeObject<Player>(serverMessage, JsonSerialization.Settings);
            var clientId = player.Id;
            connectedClients[clientId] = tcpClient;
            Console.WriteLine($"Client {player.Id} connected.");
            // BroadcastMessage(TransferType.CHAT, $"{player.Name} has joined the game.");
            players.Add(clientId, player);

            BroadcastLobby();
            while (true)
            {
                //if (connectedClients.Count == 1)
                //{
                //    BroadcastMessage(MessageType.ADMIN, clientId.ToString());
                //}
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
                var json = JsonConvert.DeserializeObject<TransferMessage>(receivedMessage);

                switch (json.Type)
                {
                    case TransferType.MOVE:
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
                                BroadcastMessage(TransferType.WINNER, player.Name);
                                game.Reset();
                            }
                        }
                        break;

                    case TransferType.START:
                        if (game.InProgress())
                        {
                            BroadcastEvent(TransferType.RESTART);
                        }
                        else
                        {
                            game.Start();
                            game.Print();
                            BroadcastGameState(game.board);
                        }
                        break;
                    case TransferType.START_NEW:
                        game.Reset();
                        game.Start();
                        game.Print();
                        BroadcastGameState(game.board);
                        break;
                    case TransferType.RESTART:


                        game.Restore();

                        BroadcastGameState(game.board);
                        break;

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
                    case TransferType.CHAT:
                        BroadcastMessage(TransferType.CHAT, json.Data);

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
            BroadcastMessage(TransferType.DISCONNECT, players[clientId].Name);
            players.Remove(clientId);

            Console.WriteLine($"Client {clientId} disconnected.");
            BroadcastLobby();

            // Handle the disconnection according to the rules of the game
            // For example, you might end the game, or replace the disconnected player with a bot
        }
        private void BroadcastGameState(Board board)
        {
            var message = new TransferMessage
            {
                Type = TransferType.GAMESTATE,
                Data = JsonConvert.SerializeObject(board.board, JsonSerialization.Settings)
            };
            var json = JsonConvert.SerializeObject(message);
            byte[] bytes = Encoding.ASCII.GetBytes(json);

            foreach (var client in connectedClients.Values)
            {
                NetworkStream clientStream = client.GetStream();
                clientStream.Write(bytes, 0, bytes.Length);
            }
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

            foreach (var client in connectedClients.Values)
            {
                NetworkStream clientStream = client.GetStream();
                clientStream.Write(bytes, 0, bytes.Length);
            }
        }
        private void BroadcastLobby()
        {
            var message = new TransferMessage
            {
                Type = TransferType.LOBBY,
                Data = JsonConvert.SerializeObject(game.players, JsonSerialization.Settings)
            };
            var json = JsonConvert.SerializeObject(message);
            byte[] bytes = Encoding.ASCII.GetBytes(json);

            foreach (var client in connectedClients.Values)
            {
                NetworkStream clientStream = client.GetStream();
                clientStream.Write(bytes, 0, bytes.Length);
            }
        }
        private void BroadcastEvent(TransferType type)
        {
            var message = new TransferMessage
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


    }
}





