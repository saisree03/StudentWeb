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
    public partial class Registration : Form
    {
        static SqlConnection reg = new SqlConnection("data source=localhost\\MSSQLSERVER01; database=mini;integrated security=true");
        public Registration()
        {
            InitializeComponent();
        }

        internal void Btn_SignUp_Click(object sender, EventArgs e)
        {
            string FName, LName, UserName, Password, ConfirmPassword, Email, Address, Phoneno, AlternativeNumber, Languages=string.Empty, Country=string.Empty,Gender=string.Empty;
            int Age, UserId;
            FName=TxtFName.Text;
            LName=TxtLNane.Text;
            UserId=Convert.ToInt32(TxtId.Text);
            UserName = TxtName.Text;
            Password = TxtPsswd.Text;
            ConfirmPassword = TxtCpasswd.Text;
            Email = TxtEmail.Text;
            Address = TxtAddress.Text;
            Phoneno = TxtPhone.Text;
            AlternativeNumber = TxtANum.Text;
            Country = Convert.ToString(CoBCountry.SelectedItem);
            Age = Convert.ToInt32(TxtAge.Text);
            Address = TxtAddress.Text;
            if (RdMale.Checked == true)
            {
                Gender = RdMale.Text;
            }
            else if(RdFemale.Checked == true)
            {
                Gender=RdFemale.Text;
            }
            else
            {
                MessageBox.Show("Please select your gender");
            }
            if(CBTelugu.Checked == true)
            {
                Languages = Languages + CBTelugu.Text + " , ";
            }
            if(CBHindi.Checked == true)
            {
                Languages = Languages + CBHindi.Text + " , ";
            }
            if(CBEnglish.Checked == true)
            {
                Languages = Languages + CBEnglish.Text; 
            }
            if(CBEnglish.Checked==false && CBTelugu.Checked==false && CBHindi.Checked == false)
            {
                MessageBox.Show("Please select any one of the language");
            }
            if(Languages.EndsWith(" , "))
            {
                int length=Languages.Length;
               Languages= Languages.Substring(0, length-2);  
            }
            reg.Open();
            string query = "insert into registration values(@id,@name,@fname,@lname,@gender,@age,@password,@Cpassword,@email,@address,@phnno,@altphnno,@languages,@country)";
            SqlCommand cmd = new SqlCommand(query, reg);
            cmd.Parameters.AddWithValue("@id", UserId);
            cmd.Parameters.AddWithValue("@name", UserName);
            cmd.Parameters.AddWithValue("@fname", FName);
            cmd.Parameters.AddWithValue("@lname", LName);
            cmd.Parameters.AddWithValue("@gender", Gender);
            cmd.Parameters.AddWithValue("@age", Age);
            cmd.Parameters.AddWithValue("@password", Password);
            cmd.Parameters.AddWithValue("@Cpassword", ConfirmPassword);
            cmd.Parameters.AddWithValue("@email", Email);
            cmd.Parameters.AddWithValue("@address", Address);
            cmd.Parameters.AddWithValue("@phnno", Phoneno);
            cmd.Parameters.AddWithValue("@altphnno", AlternativeNumber);
            cmd.Parameters.AddWithValue("@languages", Languages);
            cmd.Parameters.AddWithValue("@country", Country);
            cmd.ExecuteNonQuery();
            reg.Close();
            Confirmation confrim= new Confirmation();
            confrim.Show();
            this.Hide();
            
        }
        internal void TxtCpasswd_Validating(object sender, CancelEventArgs e)
        {
            if (TxtPsswd.Text.Trim()!= TxtCpasswd.Text.Trim())
            {
                errorProvider1.SetError(TxtCpasswd, "Password does not match");
                TxtCpasswd.Clear();
                TxtPsswd.Clear();
                TxtPsswd.Focus();
               
            }
            else
            {
                errorProvider1.Clear();
                TxtPsswd.Enabled = false;
                TxtCpasswd.Enabled = false;
            }
        }

        internal void TxtANum_Validating(object sender, CancelEventArgs e)
        {
            if (TxtPhone.Text.Trim() == TxtANum.Text.Trim())
            {
                errorProvider1.SetError(TxtANum, "alternative number is same as phone no");
                TxtANum.Clear();
                TxtANum.Focus();
            }
            else
            {
                errorProvider1.Clear();
            }
        }

        private void Btn_SignIn_Click(object sender, EventArgs e)
        {
            LogIn lg=new LogIn();
            lg.Show();
            this.Hide();
        }
    }
}
