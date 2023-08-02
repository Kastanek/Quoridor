using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quoridor
{
    /// <summary>
    /// Represents the final destination squares for the Player to reach
    /// </summary>
    public struct Destination
    {
        public int? row { get; init; }
        public int? col { get; init; }

        public Destination(int? row, int? col)
        {
            this.row = row;
            this.col = col;
        }
    }
}
