using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuoridorClient
{
 
    /// <summary>
    /// Custom excpetion thrown when there is a problem with the connection to the server
    /// </summary>
    public class ClientConnectionException : Exception
    {
        public ClientConnectionException()
        {
        }

        public ClientConnectionException(string? message) : base(message)
        {
        }
    }
}
