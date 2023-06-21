using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp
{
    public class Response<T>
    {
        public T? Data { get; init; }
    }
    //internal class TcpPlayer
    //{

    //    public int walls { get; init; }
    //    public string Name { get; init; }
    //    public Guid Id { get; init; }
    //    public TcpPlayer(string name, int walls)
    //    {
    //        this.Name = name;
    //        this.walls = walls;
    //        Id=Guid.NewGuid();
    //    }
    //    //public Response<T>GetResponse<T>()
    //    //{

    //    //}
    //    public void Notify<T>()
    //    {

    //    }
    //    //public async Task<T?> GetResponseAsync<T>()
    //}
    internal class TcpPlayer
    {
        private readonly TcpClient client;
        private NetworkStream stream;
        private byte[] buffer;

        public TcpPlayer(TcpClient client)
        {
            this.client = client;
        }

        public void HandleClient()
        {
            try
            {
                stream = client.GetStream();
                buffer = new byte[1024];

                while (true)
                {
                    // Read incoming data from the client
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    string receivedData = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    // Process the received data (e.g., handle player moves)

                    // Send a response back to the client if needed
                    string response = "Server response";
                    byte[] responseData = Encoding.UTF8.GetBytes(response);
                    stream.Write(responseData, 0, responseData.Length);
                    Console.WriteLine(response);
                }
            }
            catch (Exception ex)
            {
                // Handle any exceptions or disconnection errors
            }
            finally
            {
                // Clean up resources
                stream.Close();
                client.Close();
            }
        }
    }
}
