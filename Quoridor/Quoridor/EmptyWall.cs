using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quoridor
{
    /// <summary>
    /// EmptyWall is a GameEntity that represents a wall on the board that is not placed
    /// Uses Singleton pattern
    /// </summary>
    public sealed class EmptyWall : GameEntity
    {
        /// <summary>
        /// Singleton Instance
        /// </summary>
        public static readonly EmptyWall Instance = new EmptyWall();
        private EmptyWall() { }
        public override string ToString()
        {
            return "EW";
        }
    }
}
