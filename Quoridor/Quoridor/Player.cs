using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quoridor
{
    /// <summary>
    /// Player class represents a player in the game.
    /// </summary>
    public class Player : GameEntity
    {
        /// <summary>
        /// Player Unique Id
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// Player's name
        /// </summary>
        public string Name { get; init; }

        /// <summary>
        /// Player's current position on the board
        /// </summary>
        public Point CurrentPosition { get; set; }

        /// <summary>
        /// Number of walls the player has left in the game
        /// </summary>
        public int WallsLeft { get; set; }

        /// <summary>
        /// Player's destination to reach in order to win the game
        /// </summary>
        public NullablePoint destination { get; set; }

        /// <summary>
        /// Player's color for the UI representation
        /// </summary>
        public int color { get; set; }
        public Player(Guid id, string name, int wallsLeft = 10)
        {
            Id = id;
            Name = name;
            WallsLeft = wallsLeft;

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
