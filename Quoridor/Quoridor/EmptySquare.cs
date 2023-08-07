using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quoridor
{
    /// <summary>
    /// Game Entity representing Empty square, meaning no player occupies the square
    /// Uses singleton Pattern
    /// </summary>
    public sealed class EmptySquare : GameEntity
    {
        /// <summary>
        /// Singleton instance of EmptySquare
        /// </summary>
        public static readonly EmptySquare Instance = new EmptySquare();
        private EmptySquare() { }
        public override string ToString()
        {
            return "ES";
        }
    }
}
