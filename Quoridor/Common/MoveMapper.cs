using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class MoveMapper
    {
        public static void MapWallFromGameToUI(Wall wall, out int x, out int y, out int orientation)
        {
            x = (wall.Middle.X - 1) / 2;
            y = (wall.Middle.Y - 1) / 2;
            orientation = wall.Orientation == WallOrientation.HORIZONTAL ? 0 : 1;
        }
        public static void MapSquareFromGameToUI(int a, int b, out int x, out int y)
        {
            x = a / 2;
            y = b / 2;
        }
        public static void MapFromUIToGame(Move move, out int x, out int y, out WallOrientation orientation)
        {
            if (move.IsWall)
            {
                x = move.X * 2 + 1;
                y = move.Y * 2 + 1;
            }
            else
            {
                x = move.X * 2;
                y = move.Y * 2;
            }
            orientation = move.Horizontal ? WallOrientation.HORIZONTAL : WallOrientation.VERTICAL;
        }
    }
}
