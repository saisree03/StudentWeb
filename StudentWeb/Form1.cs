using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentWeb
{
    [DebuggerDisplay("{" + nameof(GetDebuggerDisplay) + "(),nq}")]
    public partial class Form1 : Form
    {
       static SqlConnection con = new SqlConnection("data source=localhost\\MSSQLSERVER01;database=StudentDB;integrated security=true");
        public Form1()
        {
            InitializeComponent();
        }

        private void Crtbtn_Click(object sender, EventArgs e)
        {
            string name, email;
            long phoneno;
            name = TxtName.Text;
            email = TxtEmail.Text;
            phoneno = Convert.ToInt64(TxtPhn.Text);
            con.Open();
            string query = "insert into Student(name,email,mobileno)values(@name,@email,@phoneno)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@phoneno", phoneno);
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Student created!!!");
            TxtName.Clear();
            TxtEmail.Clear();
            TxtPhn.Clear();
            TxtName.Focus();
        }
        private void Update_btn_Click(object sender, EventArgs e)
        {
            NId.Focus();
            int id = Convert.ToInt32(NId.Text);
            string name, email;
            string phonenoo;
            name= TxtName.Text;
            email = TxtEmail.Text;
            phonenoo = TxtPhn.Text;
            con.Open();
            string query = "select count(*) from student where studentid=@id";
            SqlCommand cmd=new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", id);
            int count =Convert.ToInt32( cmd.ExecuteScalar());
            con.Close();
            if (count > 0)
            {
                if (name == null)
                {
                    con.Open();
                    string query1 = "select name from Student where studentid=@id";
                    SqlCommand cmd1 = new SqlCommand(query1, con);
                    cmd1.Parameters.AddWithValue("@id", id);
                    string StdName = Convert.ToString(cmd1.ExecuteScalar());
                    string query4 = "Update Student set name=@stdName,email=@email,mobileno=@phoneno where studentid=@id";
                    SqlCommand cmd4 = new SqlCommand(query4, con);
                    cmd4.Parameters.AddWithValue("@id", id);
                    cmd4.Parameters.AddWithValue("@name", StdName);
                    cmd4.Parameters.AddWithValue("@email", email);
                    cmd4.Parameters.AddWithValue("@phoneno", phonenoo);
                    cmd4.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Data updated successfully!!");
                    TxtName.Clear();
                    TxtEmail.Clear();
                    TxtPhn.Clear();
                }
                if (email == null)
                {
                    con.Open();
                    string query2 = "select email from Student where studentid=@id";
                    SqlCommand cmd2 = new SqlCommand(query2, con);
                    cmd2.Parameters.AddWithValue("@id", id);
                    string StdEmail = Convert.ToString(cmd2.ExecuteScalar());
                    string query5 = "Update Student set name=@stdName,email=@email,mobileno=@phoneno where studentid=@id";
                    SqlCommand cmd5 = new SqlCommand(query5, con);
                    cmd5.Parameters.AddWithValue("@id", id);
                    cmd5.Parameters.AddWithValue("@name", name);
                    cmd5.Parameters.AddWithValue("@email", StdEmail);
                    cmd5.Parameters.AddWithValue("@phoneno", phonenoo);
                    cmd5.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Data updated successfully!!");
                    TxtName.Clear();
                    TxtEmail.Clear();
                    TxtPhn.Clear();
                }
                if (phonenoo == null)
                {
                    con.Open();
                    string query3 = "select mobileno from Student where studentid=@id";
                    SqlCommand cmd3 = new SqlCommand(query3, con);
                    long StdPhn = Convert.ToInt64(cmd3.ExecuteScalar());
                    string query6 = "Update Student set name=@stdName,email=@email,mobileno=@phoneno where studentid=@id";
                    SqlCommand cmd5 = new SqlCommand(query6, con);
                    cmd5.Parameters.AddWithValue("@id", id);
                    cmd5.Parameters.AddWithValue("@name", name);
                    cmd5.Parameters.AddWithValue("@email", email);
                    cmd5.Parameters.AddWithValue("@phoneno", StdPhn);
                    cmd5.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Data updated successfully!!");
                    TxtName.Clear();
                    TxtEmail.Clear();
                    TxtPhn.Clear();
                }
                con.Open();
                string query7 = "update Student set name=@name,email=@email,mobileno=@phoneno where studentid=@id";
                SqlCommand cmd7 = new SqlCommand(query7, con);
                cmd7.Parameters.AddWithValue("@id", id);
                cmd7.Parameters.AddWithValue("@name", name);
                cmd7.Parameters.AddWithValue("@email", email);
                cmd7.Parameters.AddWithValue("@phoneno", phonenoo);
                cmd7.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Data updated successfully!!");
                TxtName.Clear();
                TxtEmail.Clear();
                TxtPhn.Clear();
            }
            else
            {
                MessageBox.Show("Student id is not found!!!");
                TxtName.Clear();
                TxtEmail.Clear();
                TxtPhn.Clear();
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private string GetDebuggerDisplay()
        {
            return ToString();
        }
    }
}
