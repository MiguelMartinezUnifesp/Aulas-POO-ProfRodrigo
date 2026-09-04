using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp44444444
{
    public partial class Form1 : Form
    {
        double velX;
        double velY;

        double posX;
        double posY;
        double gravidade = -9.81;

        double t = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            posX = pictureBox1.Location.X+pictureBox1.Width;
            posY = pictureBox1.Location.Y;
            t = 0;
            pictureBox2.Location = new Point(Convert.ToInt16(posX), Convert.ToInt16(posY));


            timer1.Start();

            pictureBox2.BackgroundImage = Image.FromFile("C:\\Users\\aluno\\Pictures\\Screenshots\\Captura de tela 2026-09-04 194456.png");
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;

            velX = Convert.ToDouble(textBox1.Text);
            velY = Convert.ToDouble(textBox2.Text);

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            t+= 0.1;
            posY = pictureBox1.Location.Y + (velY * t + gravidade * t * t / 2) * -1;
            posX = pictureBox1.Location.X + pictureBox1.Width + t*velX;

            pictureBox2.Location = new Point(Convert.ToInt16(posX), Convert.ToInt16(posY));

            if (pictureBox2.Location.X > this.Width && pictureBox2.Location.Y > this.Height)
            {
                timer1.Stop();
            }
        }
    }
}
