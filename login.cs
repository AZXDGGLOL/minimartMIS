using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace minimartMIS
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }
        public int EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public string Position { get; set; }

        SqlConnection? conn = null;
        private void btncancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text;
            string password = txtPassword.Text;
            conn = connectDB.ConnectMinimart();
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();

            }
            string sql = "SELECT EmployeeID, SaleName=title+firstname+space(2)+lastname, Position FROM Employees WHERE Username = @usr AND Password = @pwd";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@usr", username);
            cmd.Parameters.AddWithValue("@pwd", password);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                EmployeeID = reader.GetInt32(0);
                EmployeeName = reader.GetString(1);
                Position = (reader.GetString(2));
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
    }
}
