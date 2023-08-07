using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuoridorClient
{
    public class PawnButton : Button
    {
        #region Fields

        /// <summary>
        /// X-Coordinate of the square on the board
        /// </summary>
        public int X { get; init; }

        /// <summary>
        /// Y-Coordinate of the square on the board
        /// </summary>
        public int y { get; init; }

        /// <summary>
        /// Whether the effect of player occupying the square is on
        /// </summary>
        private bool isOccupied = false;

        /// <summary>
        /// Color of the pawn to display
        /// </summary>
        private Color CircleColor;

        #endregion

        #region Constructor
        public PawnButton(int width,int height,int x, int y)
        {
            this.Width = width;
            this.Height = height;
            this.X = x;
            this.y = y;
            this.BackColor = Color.DarkGray;
        }
        #endregion

        #region UI methods

        /// <summary>
        /// Redraws the button to either display the pawn or not
        /// </summary>
        /// <param name="pevent"></param>
        protected override void OnPaint(PaintEventArgs pevent)
        {
            base.OnPaint(pevent);

            if (isOccupied)
            {
                using (Brush brush = new SolidBrush(CircleColor))
                {
                    int radius = Math.Min(this.Width, this.Height) / 2;
                    pevent.Graphics.FillEllipse(brush, this.Width / 2 - radius / 2, this.Height / 2 - radius / 2, radius, radius);
                }
            }
        }
        /// <summary>
        /// Places the pawn on the button
        /// </summary>
        /// <param name="color"></param>
        public void PlacePawn(Color color)
        {
            CircleColor = color;
            isOccupied = true;
            this.Invalidate(); // This will cause the button to be redrawn, which will call OnPaint again
        }

        /// <summary>
        /// Removes the pawn from the button
        /// </summary>
        public void RemovePawn()
        {
            isOccupied = false;
            this.Invalidate(); // This will cause the button to be redrawn, which will call OnPaint again
        }

        /// <summary>
        /// Highlights the square
        /// Used for highlighting winning destination of the player
        /// </summary>
        public void Highlight()
        {
            this.BackColor = Color.Pink;
        }

        /// <summary>
        /// Removes the highlighting
        /// </summary>
        public void RemoveHighlight()
        {
            this.BackColor = Color.DarkGray;
        }
        #endregion
    }
}
