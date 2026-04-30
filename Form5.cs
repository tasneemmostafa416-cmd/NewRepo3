using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp4
{
    public partial class Form5 : Form
    {
        public static string language= "Arabic";
        public Form5()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Program.SelectedLanguage = "Arabic";
            new Form1().Show(); this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Program.SelectedLanguage = "English";
            new Form1().Show(); this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Program.SelectedLanguage = "Turkish";
            new Form1().Show(); this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Program.SelectedLanguage = "French";
            new Form1().Show(); this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Program.SelectedLanguage = "Spanish";
            new Form1().Show(); this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Program.SelectedLanguage = "Italian";
            new Form1().Show(); this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

       
    }
}
