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

        public Point CurrentPosition { get; set; }
        public string Name { get; init; }
        public int WallsLeft { get; set; }
        public int color { get; init; }
        public bool isWinner { get; set; }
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

        public override bool Equals(object? obj)
        {
            if (obj == null) return false;
            if (obj is Player)
            {
                var player = obj as Player;
                if (player.Id == this.Id) return true;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return this.Id.GetHashCode();
        }
    }
}
