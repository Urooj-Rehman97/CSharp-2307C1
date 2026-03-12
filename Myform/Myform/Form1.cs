using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Myform
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(textBox1.Text != "")
            {
                string name = textBox1.Text;
                //MessageBox.Show("Submit Successfully!!");
                label3.Text = "Your name is: "+name;
                textBox1.Clear();
                textBox1.Focus();
                label3.Visible = true;
            }
            else
            {
                MessageBox.Show("Please fill out the given fields..");
            }
           
        }
    }
}
