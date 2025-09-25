using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2Uygulama7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int sayi1, sayi2;
            sayi1 = Convert.ToInt32(textBox1.Text);
            sayi2 = Convert.ToInt32(textBox2.Text);
           
            if (radioButton1.Checked==true)
            {
                label4.Text = (sayi1+sayi2).ToString();
            }
            if (radioButton2.Checked == true)
            {
                label4.Text = (sayi1 - sayi2).ToString();
            }
            if (radioButton3.Checked == true)
            {
                label4.Text = (sayi1 * sayi2).ToString();
            }
            if (radioButton4.Checked == true)
            {
                label4.Text = (sayi1 / sayi2).ToString();
            }
        }
    }
}
