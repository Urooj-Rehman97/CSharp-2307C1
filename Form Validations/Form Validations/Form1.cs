using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace Form_Validations
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public string pattern = "\\w+@[a-z]+\\.[a-z]{2,4}[\\.[a-z]+]?";

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == "Enter Your Name")
            {
                textBox1.Text = "";
                textBox1.Focus();
            }
        }

        private void textBox2_Enter(object sender, EventArgs e)
        {
            if (textBox2.Text == "Enter Your Email")
            {
                textBox2.Text = "";
                textBox2.Focus();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(textBox1.Text == "")
            {
                errorProvider1.SetError(this.textBox1, "Must enter your name..");
            }else
            {
                errorProvider1.Clear();
            }
            if (textBox2.Text == "")
            {
                errorProvider2.SetError(this.textBox2, "Must enter Your email..");
            }else if(Regex.IsMatch(textBox2.Text,pattern) == false)
            {
                errorProvider2.SetError(this.textBox2, "Invalid email");
            }
            else
            {
                errorProvider2.Clear();
                textBox1.Clear();
                textBox2.Clear();
                MessageBox.Show("You are signin successfully!!");

            }
        }
    }
}
