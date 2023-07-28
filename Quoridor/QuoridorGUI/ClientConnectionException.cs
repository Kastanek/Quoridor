using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuoridorClient
{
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
