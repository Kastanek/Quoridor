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

namespace ServerApp
{
    internal class Server
    {

        private readonly TcpListener server;
        private readonly Thread listenThread;
        private Dictionary<Guid, TcpClient> connectedClients = new Dictionary<Guid, TcpClient>();
        private int i;
        private List<Guid> clientIds = new();
        private Guid? currentTurnClientId = null;
        private int playersCount;
        private bool gameStart = false;
        private Game game = new Game(9);
        private Dictionary<Guid, Player> players = new Dictionary<Guid, Player>();
        private Dictionary<Guid, Point> previous = new Dictionary<Guid, Point>();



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
                Console.WriteLine("Server started.");
            }
            catch (Exception)
            {
                throw new Exception("Couldn't start server");
            }
        }

        private void ListenForClients()
        {
            server.Start();
            Thread gameStartThread = new Thread(gameStartEvent);
            gameStartThread.Start();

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
        private void gameStartEvent()
        {
            while (!gameStart)
            {
                if (!gameStart && playersCount == connectedClients.Count)
                {
                    gameStart = true;
                    //game.board[0, 8] = players[clientIds[0]];
                    previous.Add(clientIds[0], new Point(0, 8));
                    previous.Add(clientIds[1], new Point(16, 8));
                    //game.board[16, 8] = players[clientIds[1]];
                    game.Start();
                    game.Print();
                    BroadcastGameState(game.board);
                }
                //Console.WriteLine($"{playersCount},   {connectedClients.Count}");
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
            clientIds.Add(clientId);
            players.Add(clientId, player);
            Console.WriteLine($"Client {player.Id} connected.");
            game.AddPlayer(player);

            if (currentTurnClientId == null) // If it's the first client to connect, give it the first move
            {
                currentTurnClientId = player.Id;
            }

            while (true)
            {
                bytesRead = 0;

                try
                {
                    bytesRead = clientStream.Read(message, 0, 4096);
                }
                catch
                {
                    break;
                }

                if (bytesRead == 0)
                {
                    break;
                }



                if (player.Id == clientIds[i]) // Check if it's the client's turn
                {
                    string receivedMessage = encoder.GetString(message, 0, bytesRead);
                    Move move = JsonConvert.DeserializeObject<Move>(receivedMessage);
                    Console.WriteLine(move);

                    // This is where your game logic would go to apply the move and update the game state.
                    // For example, you might have something like:
                    //game.ApplyMove(move);

                    // Serialize the updated game state and send it to all clients
                    //if (move.isWall)
                    //{
                    //    Wall wall = new Wall();
                    //    wall.Start = new Point(move.X, move.Y);
                    //    if (move.horizontal)
                    //    {
                    //        wall.Orientation = WallOrientation.HORIZONTAL;
                    //        game.board[move.Y * 2 + 1, move.X * 2] = wall;
                    //        game.board[move.Y * 2 + 1, move.X * 2 + 1] = wall;
                    //        game.board[move.Y * 2 + 1, move.X * 2 + 2] = wall;
                    //    }
                    //    else
                    //    {
                    //        wall.Orientation = WallOrientation.VERTICAL;
                    //        game.board[move.Y * 2 + 2, move.X * 2 + 1] = wall;
                    //        game.board[move.Y * 2 + 1, move.X * 2 + 1] = wall;
                    //        game.board[move.Y * 2, move.X * 2 + 1] = wall;
                    //    }
                    //}
                    //else
                    //{
                    //    var prev = previous[player.Id];

                    //    game.board[prev.X, prev.Y] = new EmptySquare();
                    //    game.board[move.X * 2, move.Y * 2] = players[player.Id];
                    //    previous[player.Id] = new Point(move.X * 2, move.Y * 2);
                    //}
                    game.Move(player, move);
                    Console.WriteLine();
                    game.Print();
                    BroadcastGameState(game.board);
                    //Handle the move here and broadcast the updated game state to all clients

                    i++;
                    i = i % playersCount;

                }

                else
                {
                    Console.WriteLine($"It's not client {clientId}'s turn.");
                }
            }

            tcpClient.Close();

            connectedClients.Remove(clientId);
            Console.WriteLine($"Client {clientId} disconnected.");
        }
        //private void BroadcastGameState(Move move)
        //{
        //    string gameState = JsonConvert.SerializeObject(move);
        //    byte[] message = ASCIIEncoding.ASCII.GetBytes(gameState);

        //    foreach (var client in connectedClients.Values)
        //    {
        //        NetworkStream clientStream = client.GetStream();
        //        clientStream.Write(message, 0, message.Length);
        //    }
        //}
        private void BroadcastGameState(Board board)
        {
            string gameState = JsonConvert.SerializeObject(board.board, settings);
            // Console.WriteLine(gameState);
            byte[] message = Encoding.ASCII.GetBytes(gameState);

            foreach (var client in connectedClients.Values)
            {
                NetworkStream clientStream = client.GetStream();
                clientStream.Write(message, 0, message.Length);
            }
        }
        private void BroadcastGameState(string gameState)
        {

            byte[] message = Encoding.ASCII.GetBytes(gameState);

            foreach (var client in connectedClients.Values)
            {
                NetworkStream clientStream = client.GetStream();
                clientStream.Write(message, 0, message.Length);
            }
        }
        private static readonly JsonSerializerSettings settings = new JsonSerializerSettings
        {
            TypeNameHandling = TypeNameHandling.Auto
        };

    }
}




