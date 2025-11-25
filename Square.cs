using System.Drawing;

namespace OOP_Lab4
{
    public class Square : Figure
    {
        private int sideLength;

        public Square(int x, int y, int side) : base(x, y)
        {
            sideLength = side;
        }

        public override void DrawBlack(Graphics g)
        {
            g.DrawRectangle(Pens.Black, x - sideLength / 2, y - sideLength / 2, sideLength, sideLength);
        }

        public override void HideDrawingBackGround(Graphics g)
        {
            g.DrawRectangle(new Pen(Color.White), x - sideLength / 2, y - sideLength / 2, sideLength, sideLength);
        }
    }
}