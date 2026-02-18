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
    public partial class frmCategory : Form
    {
        public frmCategory()
        {
            InitializeComponent();
        }
        int categoryID = 0;
        string categoryName = string.Empty;
        string description = string.Empty;
        private void frmCategory_Load(object sender, EventArgs e)
        {
            SqlConnection? conn;
            Showdata();
        }

        private void Showdata()
        {
            SqlConnection? conn;
            conn = connectDB.ConnectMinimart();
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM tblCategory", conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvCategory.DataSource = dt;
            conn.Close();
        }

        private void btnSearch_TextChanged(object sender, EventArgs e)
        {
            Showdata(txtSearch.Text.Trim());
        }

        private void Showdata(string search)
        {
            SqlConnection? conn;
            conn = connectDB.ConnectMinimart();
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM tblCategory WHERE CategoryName LIKE @search OR Description LIKE @search", conn);
            cmd.Parameters.AddWithValue("@search", "%" + search + "%");
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvCategory.DataSource = dt;
            conn.Close();
        }

        private void dgvCategory_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            categoryID = Convert.ToInt32(dgvCategory.Rows[e.RowIndex].Cells[0].Value);
            categoryName = dgvCategory.Rows[e.RowIndex].Cells[1].Value.ToString() ?? string.Empty;
            description = dgvCategory.Rows[e.RowIndex].Cells[2].Value.ToString() ?? string.Empty;

            string s = categoryID.ToString() + "\n" + categoryName + "\n" + description;
            MessageBox.Show(s);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmEditCategory frm = new frmEditCategory();
            frm.CategoryID = 0;
            frm.CategoryName = "";
            frm.Description = string.Empty;
            frm.Status = "Insert";
            frm.ShowDialog();
            Showdata("");
        }

        private void dgvCategory_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            frmEditCategory frm = new frmEditCategory();
            frm.CategoryID = categoryID;
            frm.CategoryName = categoryName;
            frm.Description = description;
            frm.Status = "Update";
            frm.ShowDialog();
            Showdata("");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

        }
    }
}
