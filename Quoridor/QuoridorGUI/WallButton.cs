using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuoridorClient
{
    /// <summary>
    /// Custom Button to represent Walls in UI
    /// </summary>
    public class WallButton : Button
    {
        #region Fields
        /// <summary>
        /// X-Coordinate of the wall on the board
        /// </summary>
        public int X { get; init; }

        /// <summary>
        /// Y-Coordinate of the wall on the board
        /// </summary>
        public int Y { get; init; }

        /// <summary>
        /// Whether the wall is horizontal or vertical
        /// </summary>
        public bool Horizontal { get; init; }

        /// <summary>
        /// Whether the wall is placed on the board
        /// </summary>
        public bool IsPlaced { get; private set; }
        #endregion

        #region Constructor
        public WallButton(int width, int height, int x, int y,bool horizontal)
        {

            this.X = x;
            this.Y = y;
            this.Horizontal = horizontal;
            this.Width = width;
            this.Height = height;
            this.FlatAppearance.BorderSize = 0;
            this.FlatStyle = FlatStyle.Flat;


            this.BackColor = Color.Beige;
            this.TextAlign = ContentAlignment.MiddleLeft;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Highlights the wall
        /// Used when the user hover over the wall
        /// </summary>
        public void Highlight()
        {
            this.BackColor = Color.SaddleBrown;
            this.BringToFront();
        }

        /// <summary>
        /// Removes the highlighting
        /// </summary>
        public void RemoveHighLight()
        {
            this.BackColor = Color.Beige;
            this.SendToBack();
        }

        /// <summary>
        /// Effect of Placing the wall on the board after clicking it
        /// </summary>
        public void PlaceWall()
        {
            Highlight();
            this.IsPlaced = true;
            this.Enabled = false;
        }

        /// <summary>
        /// Removes the Placing effect
        /// </summary>
        public void RemoveWall()
        {
            this.BackColor = Color.Beige;

            this.SendToBack();
            IsPlaced = false;
            this.Enabled = true; 
        }
        #endregion
    }
}


