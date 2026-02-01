using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_3_Bukhteev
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

        private void buttonCalc_Click(object sender, EventArgs e)
        {

            double x, y, result;


            if (!double.TryParse(textBoxX.Text, out x))
            {
                MessageBox.Show("Ошибка! В поле X должно быть число.");
                return; 
            }


            if (!double.TryParse(textBoxY.Text, out y))
            {
                MessageBox.Show("Ошибка! В поле Y должно быть число.");
                return;
            }


            result = (10 * x + 15 * y) / 2.0;


            labelResult.Text = result.ToString();
        }
    }
}
