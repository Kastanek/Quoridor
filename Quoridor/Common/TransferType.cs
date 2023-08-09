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
        HELP,
        LOBBY,
        START,
        START_NEW,
        WINNER,
        RESTORE,
        CHAT,
        PLAYER_INFO,
        SITTING_NORTH,
        SITTING_SOUTH,
        SITTING_EAST,
        SITTING_WEST,
        START_FAILED,
        ONMOVE,
        ADMIN
    }
}
