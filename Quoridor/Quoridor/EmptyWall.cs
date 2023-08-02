using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quoridor
{
    /// <summary>
    /// EmptyWall is a GameEntity that represents a wall on the board that is not placed
    /// </summary>
    public class EmptyWall : GameEntity
    {
        public override string ToString()
        {
            return "EW";
        }
    }
}
