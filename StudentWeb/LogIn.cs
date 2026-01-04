using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentWeb
{
    public partial class LogIn : Form
    {
        static SqlConnection log=new SqlConnection("data source=localhost\\MSSQLSERVER01;database=mini;integrated security=true");
        public LogIn()
        {
            InitializeComponent();
        }

        private void Btn_Login_Click(object sender, EventArgs e)
        {
            string UserName, Password;
            int Count = 0;
            UserName = Txt_name.Text;
            Password=Txt_Password.Text;
            log.Open();
            string query = "select count(*) from Registration where username=@user AND password=@pass";
            SqlCommand cmd=new SqlCommand(query,log);
            cmd.Parameters.AddWithValue("@user", UserName);
            cmd.Parameters.AddWithValue("@pass", Password);
            Count=Convert.ToInt32(cmd.ExecuteScalar());
            log.Close();
            if (Count >= 0)
            {
                GridView gd=new GridView();
                gd.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Cerdentials");
                Txt_name.Clear();
                Txt_Password.Clear();
                Txt_name.Focus();
            }
        }

        private void Txt_name_Validating(object sender, CancelEventArgs e)
        {
            int count = 0;
            string username=Txt_name.Text;
            log.Open();
            string query = "select count(*) from Registration where username=@name";
            SqlCommand cmd=new SqlCommand(query,log);
            cmd.Parameters.AddWithValue("@name", username);
            count=Convert.ToInt32(cmd.ExecuteScalar());
            log.Close();
            if(count <= 0)
            {
                errorProvider1.SetError(Txt_name, "username is invalid");
                Txt_name.Clear();
                Txt_name.Focus();
            }
            else
            {
                errorProvider1.Clear();
            }
        }

        private void Btn_Home_Click(object sender, EventArgs e)
        {
            Registration reg=new Registration();
            reg.Show();
            this.Hide();
        }
    }
}
