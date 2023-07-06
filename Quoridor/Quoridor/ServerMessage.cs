using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quoridor
{
    public class ServerMessage
    {
        public MessageType Type { get; set; }
        public string Data { get; set; }
    }

    public enum MessageType
    {
        GAMESTATE,
        DISCONNECT,
        MOVE
    }
}
