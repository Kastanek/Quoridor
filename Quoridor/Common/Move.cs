using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Quoridor
{
    /// <summary>
    /// Represents a move on the board.
    /// </summary>
    public class Move
    {
        /// <summary>
        /// Whether the move is wall placement
        /// </summary>
        public bool IsWall { get; set; }

        /// <summary>
        /// If the move is wall placement, determines the wall orientation
        /// </summary>
        public bool Horizontal { get; set; }

        /// <summary>
        /// X-Coordinate of the move
        /// If the move is wall placement, this is the middle coordinate of the wall
        /// If the move is pawn movement, this is the destination coordinate of the pawn
        /// </summary>
        public int X { get; init; }

        /// <summary>
        /// Y-Coordinate of the move
        /// If the move is wall placement, this is the middle coordinate of the wall
        /// If the move is pawn movement, this is the destination coordinate of the pawn
        /// </summary>
        public int Y { get; init; }

        public Move(int x, int y, bool isWall = false, bool horizontal = false)
        {
            IsWall = isWall;
            X = x;
            Y = y;
            Horizontal = horizontal;
        }

        public override string ToString()
        {
            return $"{IsWall}, {X}, {Y},{Horizontal}";
        }
    }
}
