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
        Image safeImage;
        Image lostImage;
        public Form1()
        {
            InitializeComponent();

            img1 = SystemIcons.Information.ToBitmap();
            img2 = SystemIcons.Question.ToBitmap();
            safeImage = SystemIcons.Exclamation.ToBitmap();
            lostImage = SystemIcons.Error.ToBitmap();

            pictureBox1.BackgroundImage = img1;
            timer1.Interval = 10;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Start();
            pictureBox1.BackgroundImage = img1;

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
                    pictureBox1.BackgroundImage = safeImage;

                    MessageBox.Show("Que Pena, dessa vez você não perdeu sua alma, tente novamente!");
                }
                else
                {
                    pictureBox1.BackgroundImage = lostImage;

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
