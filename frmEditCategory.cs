using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace minimartMIS
{
    public partial class frmEditCategory : Form
    {
        public frmEditCategory()
        {
            InitializeComponent();
        }

        private void frmEditCategory_Load(object sender, EventArgs e)
        {
            conn = connectDB.ConnectMinimart();

            txtCategoryID.Text = CategoryID.ToString();
            txtCategoryName.Text = CategoryName;
            txtDescription.Text = Description;

            txtCategoryID.Enabled = false;
            txtCategoryName.Focus();
        }
        SqlConnection? conn;

        private void btnclear_Click(object sender, EventArgs e)
        {
            if (Status == "insert") { }
        }

        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }

        private void InsertData()
        {
            string sql = "Update Categories set CategoryName =@CategoryName,"
                        + " Description = @Description "
                        + " where CategoryID = @CategoryID ";
            SqlCommand cmd = new SqlCommand("INSERT INTO tblCategory (CategoryName, Description) VALUES (@CategoryName, @Description)", conn);
            cmd.Parameters.AddWithValue("@CategoryName", txtCategoryName.Text.Trim());
            cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
            cmd.ExecuteNonQuery();

            if (conn.State != ConnectionState.Open) {
                conn.Open();
            }
            int row = cmd.ExecuteNonQuery();
            if (row > 0)
            {
                MessageBox.Show("เพิ่มข้อมูลเรียบร้อยแล้ว");

            }
            else
            {
                MessageBox.Show("ไม่สามารถเพิ่มข้อมูลได้");
            }
            this.Close();
        }
    } }
