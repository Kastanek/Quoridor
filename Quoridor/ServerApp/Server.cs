using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp
{
    internal class Server
    {

        private readonly TcpListener server;
        private readonly Thread listenThread;
        private  Dictionary<string, TcpClient> connectedClients = new Dictionary<string, TcpClient>();
        private int i;
        private List<string> clientIds = new();
        private string? currentTurnClientId = null;

        public bool accepting { get; private set; }

        public Server(int port = 1234)
        {
            Console.WriteLine("Starting server...");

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

            while (true)
            {
                TcpClient client = server.AcceptTcpClient();
                Console.WriteLine("Accepted new client.");

                Thread clientThread = new Thread(new ParameterizedThreadStart(HandleClientComm));
                clientThread.Start(client);
            }
        }
        private  void HandleClientComm(object client)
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

                Console.WriteLine($"Received message from client {clientId}: " + encoder.GetString(message, 0, bytesRead));

                if (clientId == clientIds[i]) // Check if it's the client's turn
                {
                    //Handle the move here and broadcast the updated game state to all clients
                    BroadcastGameState(encoder.GetString(message, 0, bytesRead));
                    i++;
                    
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


    

