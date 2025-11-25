using System.Drawing;

namespace OOP_Lab4
{
    public class Rhomb : Figure
    {
        private int horuzonDiag;
        private int vertDiag;

        public Rhomb(int x, int y, int h, int v) : base(x, y)
        {
            horuzonDiag = h;
            vertDiag = v;
        }

        private Point[] Points()
        {
            return new Point[]
            {
                new Point(x, y - vertDiag / 2),
                new Point(x + horuzonDiag / 2, y),
                new Point(x, y + vertDiag / 2),
                new Point(x - horuzonDiag / 2, y)
            };
        }

        public override void DrawBlack(Graphics g)
        {
            g.DrawPolygon(Pens.Black, Points());
        }

        public override void HideDrawingBackGround(Graphics g)
        {
            g.DrawPolygon(new Pen(Color.White), Points());
        }
    }
}