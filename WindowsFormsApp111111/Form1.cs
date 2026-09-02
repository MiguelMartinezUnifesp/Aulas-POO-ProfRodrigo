using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp111111
{
    public partial class Form1 : Form
    {
        int speedX = 10;
        int speedY = 10;
        int posX = 50;
        int posY = 50;
        public Form1()
        {
            InitializeComponent();
            minhaEstrela.BackgroundImage = Image.FromFile("C:\\Users\\aluno\\Downloads\\pngtree-gold-star-symbol-png-image_13130484.png");
            minhaEstrela.BackgroundImageLayout = ImageLayout.Stretch;
            Point pos = new Point(posX, posY);
            minhaEstrela.Location = pos;

            meuTimer.Start();
        }

        private void meuTimer_Tick(object sender, EventArgs e)
        {

            

            if (minhaEstrela.Location.X <= 0 || minhaEstrela.Location.X >= this.ClientSize.Width - minhaEstrela.Size.Width)
            {
                speedX = -1 * speedX;
            }
            
            if (minhaEstrela.Location.Y <= 0 || minhaEstrela.Location.Y >= this.ClientSize.Height - minhaEstrela.Size.Height + 45)
            {
                speedY = -1 * speedY;
            }
            posX += speedX;
            posY += speedY;
            Point pos = new Point(posX, posY);
            minhaEstrela.Location = pos;
        }

        private void minhaEstrela_Click(object sender, EventArgs e)
        {

        }
    }
}
