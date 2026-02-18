using Microsoft.Data.SqlClient;
using minimartMIS;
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
   
        public partial class frmProducts : Form
        {
            public frmProducts()
            {
                InitializeComponent();
            }
            SqlConnection? conn;
            string productID = string.Empty;
            string productName = string.Empty;
            double unitPrice = 0;
            int unitsInStock = 0;
            int categoryID = 0;
            string categoryName = string.Empty;
            int discontinued = 0;
            private void frmProducts_Load(object sender, EventArgs e)
            {
                //conn = new CRUD.connectDB().SqlStrConn(); 
                conn = connectDB.ConnectMinimart();
                string sql = "Select productID, productName, UnitPrice, UnitsInStock, " + " p.CategoryID, CategoryName, Discontinued"
                + " from products p inner join Categories c on p.CategoryID = c.CategoryID"; ShowData(sql, dgvProducts);
            }

        void ShowData(string sql, DataGridView dgv)
        {
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgv.DataSource = ds.Tables[0];
        }


        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            SearchProduct(txtSearch.Text);
        }

        void SearchProduct(string searchKeyWord)
        {
            string sql = "Select productID,productName,UnitPrice,UnitsInStock, " + " p.CategoryID, CategoryName,Discontinued"
            + " from products p inner join Categories c on p.CategoryID = c.CategoryID" + " where productID like '%'+@str+'%' "
            + " or ProductName like '%'+@str+'%'"
            + " or CategoryName like '%'+@str+'%'";
            SqlCommand comm = new SqlCommand(sql, conn);
            comm.Parameters.AddWithValue("@str", searchKeyWord);
            SqlDataAdapter da = new SqlDataAdapter(comm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvProducts.DataSource = ds.Tables[0];
        }

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            productID = dgvProducts.CurrentRow.Cells[0].Value.ToString(); productName = dgvProducts.CurrentRow.Cells[1].Value.ToString(); unitPrice = Convert.ToDouble(dgvProducts.CurrentRow.Cells[2].Value); unitsInStock = Convert.ToInt16(dgvProducts.CurrentRow.Cells[3].Value); categoryID = Convert.ToInt16(dgvProducts.CurrentRow.Cells[4].Value); categoryName = dgvProducts.CurrentRow.Cells[5].Value.ToString(); discontinued = Convert.ToInt16(dgvProducts.CurrentRow.Cells[6].Value);
            frmEditProducts f = new frmEditProducts();
            f.ProductID = productID;
            f.ProductName = productName;
            f.UnitPrice = unitPrice;
            f.UnitsInStock = unitsInStock;
            f.CategoryID = categoryID;
            f.CategoryName = categoryName;
            f.Discontinued = discontinued;
            f.Status = "update";
            f.ShowDialog();
            string sql = "Select productID, productName, UnitPrice, UnitsInStock, " + " p.CategoryID, CategoryName, Discontinued"
            + " from products p inner join Categories c on p.CategoryID = c.CategoryID"; ShowData(sql, dgvProducts);
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmEditProducts f = new frmEditProducts();
            f.Status = "insert";
            f.ShowDialog();
            string sql = "Select productID, productName, UnitPrice, UnitsInStock, " + " p.CategoryID, CategoryName, Discontinued"
            + " from products p inner join Categories c on p.CategoryID = c.CategoryID"; ShowData(sql, dgvProducts);
        }


        private void btnDel_Click(object sender, EventArgs e)
        { //ปุ่มลบ 
            if (productID == string.Empty)
            {
                MessageBox.Show("โปรดคลิกเลือกข ้อมูลที่ต้องการลบก่อน", "เกิดข ้อผิดพลาด"); return;
            }
            string msg = "รหัสสนิ คา้ :" + productID + Environment.NewLine
            + "ชอื่ สนิ คา้ :" + productName;
            DialogResult ans = MessageBox.Show(msg, "โปรดยืนยันการลบ", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ans == DialogResult.Yes)
            {
                string sql = "Delete From Products Where ProductID = @ProductID"; SqlCommand comm = new SqlCommand(sql, conn);
                comm.Parameters.AddWithValue("@ProductID", productID);
                conn.Open();
                try
                {
                    comm.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "เกิดข ้อผิดพลาด");
                }
                conn.Close();
            }
            string sql2 = "Select productID, productName, UnitPrice, UnitsInStock, " + " p.CategoryID, CategoryName, Discontinued"
            + " from products p inner join Categories c on p.CategoryID = c.CategoryID"; ShowData(sql2, dgvProducts);
        }


        private void dgvProducts_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            productID = dgvProducts.CurrentRow.Cells[0].Value.ToString();
            productName = dgvProducts.CurrentRow.Cells[1].Value.ToString(); unitPrice = Convert.ToDouble(dgvProducts.CurrentRow.Cells[2].Value); unitsInStock = Convert.ToInt16(dgvProducts.CurrentRow.Cells[3].Value); categoryID = Convert.ToInt16(dgvProducts.CurrentRow.Cells[4].Value); categoryName = dgvProducts.CurrentRow.Cells[5].Value.ToString(); discontinued = Convert.ToInt16(dgvProducts.CurrentRow.Cells[6].Value);
        }
    }
}


        
    

