using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuoridorClient
{
    public class WallButton : Button
    {
        public WallButton(int width, int height)
        {
            this.Width = width;
            this.Height = height;
            this.FlatAppearance.BorderSize = 0;
            this.FlatStyle = FlatStyle.Flat;
           

            this.BackColor = Color.Beige;
            this.TextAlign = ContentAlignment.MiddleLeft;
        }
        public void PlaceWall()
        {
            this.BackColor = Color.SaddleBrown;
            this.BringToFront();
        }
        public void RemoveWall()
        {
            this.BackColor = Color.Beige;
           
            this.SendToBack();
        }
    }
}


