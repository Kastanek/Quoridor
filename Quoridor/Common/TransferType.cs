using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    /// <summary>
    /// Transfer type for the server-client communication.
    /// </summary>
    public enum TransferType
    {
        GAMESTATE,
        DISCONNECT,
        MOVE,
        LOBBY,
        START,
        START_NEW,
        WINNER,
        RESTART,
        CHAT,
        SITTING_NORTH,
        SITTING_SOUTH,
        SITTING_EAST,
        SITTING_WEST,
        START_FAILED
    }
}
