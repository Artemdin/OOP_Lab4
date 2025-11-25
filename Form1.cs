using System;
using System.Drawing; 
using System.Windows.Forms;

namespace OOP_Lab4
{
    public partial class Form1 : Form
    {

        Figure currentFigure;

        public Form1()
        {
            InitializeComponent();

            this.BackColor = Color.White;
        }


        private void button1_Click(object sender, EventArgs e)
        {

            currentFigure = new Circle(50, 100, 40);


            Refresh();

            using (Graphics g = this.CreateGraphics())
            {
                currentFigure.DrawBlack(g);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            currentFigure = new Square(50, 100, 60);
            Refresh();
            using (Graphics g = this.CreateGraphics())
            {
                currentFigure.DrawBlack(g);
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            currentFigure = new Rhomb(50, 100, 80, 60);
            Refresh();
            using (Graphics g = this.CreateGraphics())
            {
                currentFigure.DrawBlack(g);
            }
        }


        private void button4_Click(object sender, EventArgs e)
        {

            if (currentFigure != null)
            {
                using (Graphics g = this.CreateGraphics())
                {

                    currentFigure.MoveRight(g, 50);
                }
            }
            else
            {
                MessageBox.Show("Спочатку натисніть кнопку фігури (Коло, Квадрат або Ромб)!");
            }
        }
    }
}