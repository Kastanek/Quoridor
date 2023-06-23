using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Quoridor
{
    public class Moves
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
    public class Move
    {
        public bool isWall { get; set; }
        public int X { get; init; }
        public int Y { get; init; }
        public bool horizontal { get; set; }
        public int color { get; set; }

        public Move(bool isWall, int x, int y, bool horizontal,int color)
        {
            this.isWall = isWall;
            X = x;
            Y = y;
            this.horizontal = horizontal;
            this.color=color;
        }

        public override string ToString()
        {
            return $"{isWall}, {X}, {Y},{horizontal}";
        }
    }
}
