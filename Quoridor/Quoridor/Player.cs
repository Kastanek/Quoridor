using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quoridor
{
    public class Player:GameEntity
    {
        public int Id { get; init; }
        public string Name { get; init; }
        public int WallsLeft { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public Player(int id, string name)
        {
            Id = id;
            Name = name;
            WallsLeft = 10;
        }
        public override string ToString()
        {
            return $"P {Id} ({Name})";
        }

    }
}
