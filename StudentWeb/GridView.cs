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
    public partial class GridView : Form
    {
        public GridView()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            SqlConnection grd = new SqlConnection("data source=localhost\\MSSQLSERVER01;database=mini;integrated security=true");
            string query = "Select *from Registration";
            SqlCommand cmd = new SqlCommand(query, grd);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];

        }

        private void Btn_Logout_Click(object sender, EventArgs e)
        {
            LogIn lg=new LogIn();
            lg.Show();
            this.Hide();
        }

        private void Btn_Home_Click(object sender, EventArgs e)
        {
            Registration reg=new Registration();
            reg.Show();
            this.Hide();
        }

        private void Btn_align_Click(object sender, EventArgs e)
        {
            Alignment al=new Alignment();
            al.Show();
            this.Hide();
        }
    }
}
