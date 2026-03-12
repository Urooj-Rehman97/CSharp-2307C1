using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace List_and_Combo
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
                string course = textBox1.Text;
                courses.Items.Add(course);
                textBox1.Clear();
                textBox1.Focus();
            }
            else
            {
                MessageBox.Show("Enter Course Name:");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            courses.Items.Remove(courses.SelectedItem);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            courses.Items.Clear();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
