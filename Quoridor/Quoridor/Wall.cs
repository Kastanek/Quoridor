using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quoridor
{
    /// <summary>
    /// Wall is a GameEntity that represents a wall on the board that is Placed
    /// </summary>
    public sealed class Wall : GameEntity
    {
        /// <summary>
        /// Wall orientation
        /// Horizontal / Vertical
        /// </summary>
        public WallOrientation Orientation { get; init; }

        /// <summary>
        /// Middle Point of the wall
        /// </summary>
        public Point Middle { get; init; }

        public Wall(Point middle,WallOrientation orientation)
        {
            this.Middle = middle;
            this.Orientation = orientation;
        }
        public override string ToString()
        {
            return "WW";
        }
    }
    /// <summary>
    /// Wall orientation on the board
    /// </summary>
    public enum WallOrientation
    {
        HORIZONTAL,
        VERTICAL
    }
}
