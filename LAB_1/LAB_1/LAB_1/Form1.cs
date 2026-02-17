using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAB_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label1.Text = "Лабораторная работа №1. Изучение среды разработки Visual Studio";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.Red;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.Green;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.Blue;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.Yellow;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            label2.Text = button6.Text;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            label2.Text = button7.Text;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            label3.Visible = false;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            label3.Visible = true;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            textBox1.Visible = false;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            textBox1.Visible = true;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
        }

        private void button13_Click(object sender, EventArgs e)
        {
            label4.Text = textBox2.Text;
        }
    }
}
