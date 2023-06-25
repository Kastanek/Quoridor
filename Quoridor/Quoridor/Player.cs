using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quoridor
{
    public class Player : GameEntity
    {
        public Guid Id { get; init; }
        public string Name { get; init; }
        public int WallsLeft { get; set; }
        public int color { get; set; }
        public Player(Guid id, string name, int color)
        {
            Id = id;
            Name = name;
            WallsLeft = 10;
            this.color = color;
        }
        public override string ToString()
        {
            return $"P{Id.ToString()[0]}";
        }

    }
}
