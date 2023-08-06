using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuoridorClient
{
    public class PawnButton : Button
    {
        public int X { get; init; }
        public int y { get; init; }

        public PawnButton(int width,int height,int x, int y)
        {
            this.Width = width;
            this.Height = height;
            this.X = x;
            this.y = y;
            this.BackColor = Color.DarkGray;
        }


        private bool isPlaced = false;
        private Color CircleColor;

        protected override void OnPaint(PaintEventArgs pevent)
        {
            base.OnPaint(pevent);

            if (isPlaced)
            {
                using (Brush brush = new SolidBrush(CircleColor))
                {
                    int radius = Math.Min(this.Width, this.Height) / 2;
                    pevent.Graphics.FillEllipse(brush, this.Width / 2 - radius / 2, this.Height / 2 - radius / 2, radius, radius);
                }
            }
        }

        public void PlacePawn(Color color)
        {
            CircleColor = color;
            isPlaced = true;
            this.Invalidate(); // This will cause the button to be redrawn, which will call OnPaint again
        }

        public void ClearPawn()
        {
            isPlaced = false;
            this.Invalidate(); // This will cause the button to be redrawn, which will call OnPaint again
        }
        public void Highlight()
        {
            this.BackColor = Color.Pink;
        }
        public void RemoveHighlight()
        {
            this.BackColor = Color.DarkGray;
        }
    }


}
