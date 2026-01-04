using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentWeb
{
    public partial class Alignment : Form
    {
        public Alignment()
        {
            InitializeComponent();
        }

        private void Btn_home_Click(object sender, EventArgs e)
        {
            Registration reg=new Registration();
            reg.Show();
            this.Hide();
        }

        private void Btn_logout_Click(object sender, EventArgs e)
        {
            LogIn lg=new LogIn();
            lg.Show();
            this.Hide();
        }

        private void Rb_Red_CheckedChanged(object sender, EventArgs e)
        {
            Txt_text.ForeColor= Color.Red;
        }

        private void Rb_Blue_CheckedChanged(object sender, EventArgs e)
        {
            Txt_text.ForeColor = Color.Blue;
        }

        private void Rb_green_CheckedChanged(object sender, EventArgs e)
        {
            Txt_text.ForeColor = Color.Green;
        }

        private void Rb_left_CheckedChanged(object sender, EventArgs e)
        {
            Txt_text.TextAlign= HorizontalAlignment.Left;
        }

        private void Rb_right_CheckedChanged(object sender, EventArgs e)
        {
            Txt_text.TextAlign = HorizontalAlignment.Right;
        }

        private void Rb_Center_CheckedChanged(object sender, EventArgs e)
        {
            Txt_text.TextAlign = HorizontalAlignment.Center;
        }
    }
}
