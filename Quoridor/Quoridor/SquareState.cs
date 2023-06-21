using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quoridor
{
    interface GameEntity { }
    enum WallOrientation
    {
        HORIZONTAL,
        VERTICAL
    }
    public class Wall : GameEntity
    {
        public override string ToString()
        {
            return "WW";
        }
    }
    public class EmptySquare : GameEntity
    {
        public override string ToString()
        {
            return "ES";
        }
    }
    public class EmptyWall : GameEntity
    {
        public override string ToString()
        {
            return "EW";
        }
    }
}
