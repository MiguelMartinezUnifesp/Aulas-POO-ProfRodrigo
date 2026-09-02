using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp222222222
{
    public partial class Form1 : Form
    {
        int current = 0;
        int final = 0;
        int slow = 10;

        bool isFirstImage = true;

        Image img1;
        Image img2;
        public Form1()
        {
            InitializeComponent();

            pictureBox1.BackgroundImage = Image.FromFile("C:\\Users\\aluno\\Downloads\\2c0f91d9.png");
            timer1.Interval = 10;

            img1 = Image.FromFile("C:\\Users\\aluno\\Downloads\\2c0f91d9.png");
            img2 = Image.FromFile("C:\\Users\\aluno\\Downloads\\20a58ddb5d2d0bf9f10c39d968425fc1.png");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Start();
            pictureBox1.BackgroundImage = Image.FromFile("C:\\Users\\aluno\\Downloads\\2c0f91d9.png");

            current = 0;

            timer1.Interval = 30;

            Random aleatorio = new Random();
            final = aleatorio.Next(25, 65);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (current >= final)
            {
                timer1.Stop();

                if (isFirstImage == true && radioButton1.Checked || isFirstImage == false && radioButton2.Checked)
                {
                    pictureBox1.BackgroundImage = Image.FromFile("C:\\Users\\aluno\\Downloads\\Sad-Face-PNG-Images-HD.png");

                    MessageBox.Show("Que Pena, dessa vez você não perdeu sua alma, tente novamente!");
                }
                else
                {
                    pictureBox1.BackgroundImage = Image.FromFile("C:\\Users\\aluno\\Downloads\\demon_PNG36.png");

                    MessageBox.Show("Hahahahaha você perdeu sua alma, não consegue mais jogar");
                }
            }

            current += 1;

            timer1.Interval += slow;

            if (isFirstImage)
            {
                pictureBox1.BackgroundImage = img2;
            }
            else
            {
                pictureBox1.BackgroundImage = img1;
            }

            isFirstImage = !isFirstImage;
        }
    }
}
