using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp333333
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {
                    }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("E viveram felizes para sempre, todo mundo morreu fim.");
;        }

        private void button2_MouseEnter(object sender, EventArgs e)
        {
            Random rdm = new Random();
            button2.Location = new Point(rdm.Next(50, this.Width - button2.Width), rdm.Next(50, this.Height - button2.Height)) ;
        }
    }
}
