using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class ChatMessage
    {
        public ChatMessage(Player player, string message)
        {
            Player = player;
            Message = message;
        }

        public Player Player { get; init; }
        public string Message { get; init; }
    }
}
