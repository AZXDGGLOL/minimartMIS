using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace minimartMIS
{
    public partial class frmProducted_by_category : Form
    {
        public frmProducted_by_category()
        {
            InitializeComponent();
        }
        SqlConnection? conn;
        private void frmProducted_by_category_Load(object sender, EventArgs e)
        {
            conn = connectDB.ConnectMinimart();
            ShowCategory();
            showProdcts(0);
        }

        private void showProdcts(int cateID)
        {
            SqlCommand cmd;
            if (cateID == 0)
            {
                string sql = "select ProductID,ProductName,UnitPrice,UnitsInStock " +
                     " from Products ";
                cmd = new SqlCommand(sql, conn);

            }
            else
            {
                string sql = "select ProductID,ProductName,UnitPrice,UnitsInStock " +
                     " from Products " +
                     " where categoryID = @categoryID";
                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@categoryID", cateID);

            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvProducts.DataSource = ds.Tables[0];

        }

        private void ShowCategory()
        {
            string sql = "SELECT  categoryID,CategoryName from Categories";
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvCategory.DataSource = ds.Tables[0];
        }

        private void dgvCategory_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            // Get the selected category ID from the DataGridView
            if (e.RowIndex >= 0) // Ensure a valid row is selected
            {
                int CategoryID = Convert.ToInt32(dgvCategory.Rows[e.RowIndex].Cells["categoryID"].Value);
                showProdcts(CategoryID); // Show products for the selected category
            }
        }

        private void showall(object sender, EventArgs e)
        {
            showProdcts(0);
        }

    }
}
