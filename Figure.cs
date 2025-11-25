using System.Drawing;
using System.Threading;

namespace OOP_Lab4 
{
    public abstract class Figure
    {
        protected int x;
        protected int y;

        public Figure(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public abstract void DrawBlack(Graphics g);
        public abstract void HideDrawingBackGround(Graphics g);

        public void MoveRight(Graphics g, int steps)
        {
            for (int i = 0; i < steps; i++)
            {
                DrawBlack(g);
                Thread.Sleep(100);
                HideDrawingBackGround(g);
                x += 5;
            }


            for (int i = 0; i < steps; i++)
            {
                DrawBlack(g);
                Thread.Sleep(50);
                HideDrawingBackGround(g);
                x -= 5;                   
            }
            DrawBlack(g); 
        }
    }
}