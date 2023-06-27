using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quoridor
{
    public abstract class GameEntity { }
    public enum WallOrientation
    {
        HORIZONTAL,
        VERTICAL
    }
    public class Wall : GameEntity
    {
        public WallOrientation Orientation { get; set; }
        public Point Middle { get; set; }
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
