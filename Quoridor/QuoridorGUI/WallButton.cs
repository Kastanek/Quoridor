using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuoridorClient
{
    public class WallButton : Button
    {
        public int X { get; init; }
        public int Y { get; init; }

        public bool Horizontal { get; init; }
        public bool IsPlaced { get; private set; }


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
        public void Highlight()
        {
            this.BackColor = Color.SaddleBrown;
            this.BringToFront();
        }
        public void RemoveHighLight()
        {
            this.BackColor = Color.Beige;

            this.SendToBack();
        }
        public void PlaceWall()
        {
            Highlight();
            this.IsPlaced = true;
            this.Enabled = false;
        }
        public void RemoveWall()
        {
            this.BackColor = Color.Beige;

            this.SendToBack();
            IsPlaced = false;
            this.Enabled = true; 
        }
    }
}


