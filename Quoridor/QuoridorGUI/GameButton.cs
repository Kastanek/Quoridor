using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuoridorClient
{
    public  class GameButton : Button
    {
        private bool _drawCircle = false;
        private Color CircleColor;

        protected override void OnPaint(PaintEventArgs pevent)
        {
            base.OnPaint(pevent);

            if (_drawCircle)
            {
                using (Brush brush = new SolidBrush(CircleColor))
                {
                    int radius = Math.Min(this.Width, this.Height) / 2;
                    pevent.Graphics.FillEllipse(brush, this.Width / 2 - radius / 2, this.Height / 2 - radius / 2, radius, radius);
                }
            }
        }

        public void DrawCircle(Color color)
        {
            CircleColor = color;
            _drawCircle = true;
            this.Invalidate(); // This will cause the button to be redrawn, which will call OnPaint again
        }

        public void ClearCircle()
        {
            _drawCircle = false;
            this.Invalidate(); // This will cause the button to be redrawn, which will call OnPaint again
        }
    }

  
}
