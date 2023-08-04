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
        public WallOrientation Orientation { get; set; }

        /// <summary>
        /// Middle Point of the wall
        /// </summary>
        public Point Middle { get; set; }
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
