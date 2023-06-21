using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Quoridor
{
    public class Move
    {
        static bool IsValid(Player player, int x, int y, Board board)
        {

            return true;
        }
        static bool IsValid(Player player, int x, int y, bool horizontal, Board board)
        {
            return true;
        }
        private bool IsWithinOneSquare(Player player, int x, int y)
        {
            if (Math.Abs(player.X - x) > 1) return false;
            else if (Math.Abs(player.X - x) == 1)
            {
                if (Math.Abs(player.Y - y) > 0) return false;
            }
            if (Math.Abs(player.Y - y) > 1) return false;
            return true;
        }
    }
}
