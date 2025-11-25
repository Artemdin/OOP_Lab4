using System.Drawing;

namespace OOP_Lab4
{
    public class Circle : Figure
    {
        private int radius;

        public Circle(int x, int y, int r) : base(x, y)
        {
            radius = r;
        }

        public override void DrawBlack(Graphics g)
        {
            g.DrawEllipse(Pens.Black, x - radius, y - radius, radius * 2, radius * 2);
        }

        public override void HideDrawingBackGround(Graphics g)
        {
            
            g.DrawEllipse(new Pen(Color.White), x - radius, y - radius, radius * 2, radius * 2);
        }
    }
}