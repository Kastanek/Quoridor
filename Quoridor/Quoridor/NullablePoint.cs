using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quoridor
{
    /// <summary>
    /// Point whose X and Y values can be null
    /// This is needed for determining players final destination and DFS that checks if player can reach his winning destination from his current position
    /// </summary>
    public struct NullablePoint
    {
        /// <summary>
        /// X-Coordinate that is nullable
        /// </summary>
        public int? X { get; init; }

        /// <summary>
        /// Y-Coordinate that is nullable
        /// </summary>
        public int? Y { get; init; }

        public NullablePoint(int? row, int? col)
        {
            this.X = row;
            this.Y = col;
        }
    }
}
