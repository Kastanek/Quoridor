using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Quoridor;
using System.Text.Json;
using System.Drawing;

namespace ServerApp
{
    internal class Server
    {

        private readonly TcpListener server;
        private readonly Thread listenThread;
        private Dictionary<string, TcpClient> connectedClients = new Dictionary<string, TcpClient>();
        private int i;
        private List<string> clientIds = new();
        private string? currentTurnClientId = null;
        private int players;
        private bool gameStart = false;
        private Game game = new Game(9);
        private  Dictionary<string, Color> colors = new Dictionary<string, Color>();



        public bool accepting { get; private set; }

        public Server(int players = 2, int port = 1234)
        {
            Console.WriteLine($"Starting server on port {port} for {players} players...");
            this.players = players;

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
            Thread gameStartThread=new Thread(gameStartEvent); 
            gameStartThread.Start();

            while (true)

            {
                //if (connectedClients.Count < players)
                //{
                TcpClient client = server.AcceptTcpClient();
                Console.WriteLine("Accepted new client.");

                Thread clientThread = new Thread(new ParameterizedThreadStart(HandleClientComm));
                clientThread.Start(client);
                Console.WriteLine($"{players},  {connectedClients.Count}");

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
                if (!gameStart && players == connectedClients.Count)
                {
                    BroadcastGameState("start");
                    gameStart = true;
                }
                //Console.WriteLine($"{players},   {connectedClients.Count}");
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
            string clientId = encoder.GetString(message, 0, bytesRead);
            connectedClients[clientId] = tcpClient;
            clientIds.Add(clientId);
            Console.WriteLine($"Client {clientId} connected.");

            if (currentTurnClientId == null) // If it's the first client to connect, give it the first move
            {
                currentTurnClientId = clientId;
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

                string receivedMessage = encoder.GetString(message, 0, bytesRead);
                Move move = JsonSerializer.Deserialize<Move>(receivedMessage);
                Console.WriteLine($"Received message from client {clientId}: " + move);
               
                if (clientId == clientIds[i]) // Check if it's the client's turn
                {
                    //Handle the move here and broadcast the updated game state to all clients
                    BroadcastGameState(encoder.GetString(message, 0, bytesRead));
                    i++;
                    i = i % players;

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
        private void BroadcastGameState(Move move)
        {
            string gameState = JsonSerializer.Serialize(move);
            byte[] message = ASCIIEncoding.ASCII.GetBytes(gameState);

            foreach (var client in connectedClients.Values)
            {
                NetworkStream clientStream = client.GetStream();
                clientStream.Write(message, 0, message.Length);
            }
        }
        private void BroadcastGameState(string gameState)
        {
           
            byte[] message = ASCIIEncoding.ASCII.GetBytes(gameState);

            foreach (var client in connectedClients.Values)
            {
                NetworkStream clientStream = client.GetStream();
                clientStream.Write(message, 0, message.Length);
            }
        }

    }
}




