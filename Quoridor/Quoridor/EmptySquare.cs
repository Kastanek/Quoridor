using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quoridor
{
    public sealed class EmptySquare : GameEntity
    {
        public static readonly EmptySquare Instance = new EmptySquare();
        private EmptySquare() { }
        public override string ToString()
        {
            return "ES";
        }
    }
}
