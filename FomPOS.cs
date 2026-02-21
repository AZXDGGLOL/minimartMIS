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
    public partial class FomPOS : Form
    {
        public FomPOS()
        {
            InitializeComponent();
        }
        //ประกาศ Property ส าหรับเก็บขอ้ มลู ถา้หากมกี าร Login ผ่าน
        public int empID { get; set; }
        public string empName { get; set; }
        public string position { get; set; }
        public string userName { get; set; }

        SqlConnection conn;
        SqlTransaction tr;
        private void frmReceipt_Details_Load(object sender, EventArgs e)
        {

            conn = connectDB.ConnectMinimart();
            ListViewFormat();
            ClearProductData();
            txtEmployeeID.Text = this.empID.ToString();
            txtemployeeName.Text = this.empName;
            
        }
        private void ClearProductData()
        {
            txtproductID.Text = "";
            txtProductname.Text = "";
            txtUnitprice.Text = "0";
            txtquantity.Text = "1";
            txttotal.Text = "0";
        }
        private void ListViewFormat()
        {
            lsvProducts.Columns.Add("รหัสสินค้า", 120, HorizontalAlignment.Left);
            lsvProducts.Columns.Add("สินค้า", 170, HorizontalAlignment.Left);
            lsvProducts.Columns.Add("ราคา", 120, HorizontalAlignment.Right);
            lsvProducts.Columns.Add("จำนวน", 75, HorizontalAlignment.Right);
            lsvProducts.Columns.Add("รวมเป็นเงิน", 100, HorizontalAlignment.Right);
            lsvProducts.View = View.Details;
            lsvProducts.GridLines = true;
            lsvProducts.FullRowSelect = true;
        }
        private void ClearEmployeeData()
        {
            txtEmployeeID.Text = "";
            txtemployeeName.Text = "";
        }
        private void CalculateTotal() 
        {
            double total = Convert.ToDouble(txtUnitprice.Text) * Convert.ToDouble(txtquantity.Text);
            txttotal.Text = total.ToString("#,##0.00");
            txtproductID.Focus();
            txtproductID.SelectAll();
        }
        private void CalculateNetPrice()
        {
            double tmpNetPeice = 0.0;
            for (int i = 0; i <= lsvProducts.Items.Count - 1; i++)
            {
                tmpNetPeice += Convert.ToDouble(lsvProducts.Items[i].SubItems[4].Text);
            }
            lblnetPrice.Text = tmpNetPeice.ToString("#,##0.00");
        }
        private void txtEmployeeID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)

            {
                string sql = "Select EmployeeID, Title+FirstName+space(2)+LastName EmpName, Position"
                + " from Employees"
                + " Where EmployeeID = @EmployeeID";
                SqlCommand comm = new SqlCommand(sql, conn);
                comm.Parameters.AddWithValue("@EmployeeID", txtEmployeeID.Text);
                if (conn.State == ConnectionState.Closed)
                    conn.Open();
                SqlDataReader dr = comm.ExecuteReader();
                if (dr.HasRows)
                {
                    DataTable dt = new DataTable();
                    dt.Load(dr);
                    txtEmployeeID.Text = dt.Rows[0][0].ToString();
                    txtemployeeName.Text = dt.Rows[0][1].ToString();
                    txtproductID.Focus();
                }
                else
                {
                    ClearEmployeeData();
                    txtEmployeeID.Focus();
                }
                dr.Close();
                conn.Close();
            }
        }
        
        private void txtProductID_KeyDown (object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string sql = "Select ProductID, ProductName,UnitPrice,UnitsInStock"
                + " from Products where productID = @ProductID";
                SqlCommand comm = new SqlCommand(sql, conn);
                comm.Parameters.AddWithValue("@ProductID", txtproductID.Text);
                conn.Open();
                SqlDataReader dr = comm.ExecuteReader();
                if (dr.HasRows)
                {
                    DataTable dt = new DataTable();
                    dt.Load(dr);
                    txtproductID.Text = dt.Rows[0][0].ToString();
                    txtProductname.Text = dt.Rows[0][1].ToString();
                    txtUnitprice.Text = dt.Rows[0][2].ToString();
                    CalculateTotal();
                    txtquantity.Focus();
                    txtquantity.SelectAll();
                }
                else
                {
                    MessageBox.Show("ไม่พบสินค้ารหัสนี้", "ผิดพลาด");
                    ClearProductData();
                    txtproductID.Focus();

                    txtproductID.SelectAll();
                }
                dr.Close();
                conn.Close();
            }
        }
        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            if (txtquantity.Text.Trim() == "") txtquantity.Text = "1";
            if (Convert.ToInt16(txtquantity.Text) == 0) txtquantity.Text = "1";
            CalculateTotal();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtproductID.Text.Trim() == "" || txtProductname.Text.Trim() == "")
            {
                txtproductID.Focus();
                txtproductID.SelectAll();
                return;
            }
            if (Convert.ToInt16(txtquantity.Text) == 0)
            {
                txtproductID.Focus();
                txtproductID.SelectAll();
                return;
            }
            ListViewItem lvi;
            string tmpProductID = "";
            for (int i = 0; i <= lsvProducts.Items.Count - 1; i++)
            {
                tmpProductID = lsvProducts.Items[i].SubItems[0].Text;
                if (txtproductID.Text == tmpProductID)
                {
                    int qty = Convert.ToInt16(lsvProducts.Items[i].SubItems[3].Text)
                    + Convert.ToInt16(txtquantity.Text);
                    double newTotal = Convert.ToDouble(lsvProducts.Items[i].SubItems[4].Text)
                    + Convert.ToDouble(txttotal.Text);
                    lsvProducts.Items[i].SubItems[3].Text = qty.ToString();
                    lsvProducts.Items[i].SubItems[4].Text = newTotal.ToString("#,##0.00");
                    ClearProductData();
                    CalculateTotal();
                    CalculateNetPrice();
                    return;
                }
            }
            string[] anyData;
            anyData = new string[] { txtproductID.Text , txtProductname.Text,txtUnitprice.Text,
                    txtquantity.Text , txttotal.Text};
            lvi = new ListViewItem(anyData);
            lsvProducts.Items.Add(lvi);
            CalculateNetPrice(); ClearProductData(); btnsave.Enabled = true;
            txtproductID.Focus(); txtproductID.SelectAll();

        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearProductData();
        }
        private void lsvProducts_DoubleClick(object sender, EventArgs e)
        { //เมื่อ Double click บนขอ้มลู สนิ คา้จะลบสนิ คา้ออกจากรายการ
            for (int i = 0; i <= lsvProducts.SelectedItems.Count - 1; i++)
            {
                ListViewItem lvi = lsvProducts.SelectedItems[i];
                lsvProducts.Items.Remove(lvi);
            }
            CalculateNetPrice();
            txtproductID.Focus();
            txtproductID.SelectAll();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            lsvProducts.Clear();
            ClearProductData();
            ListViewFormat();
            lblnetPrice.Text = "0.00";
            txtproductID.Focus();
            txtproductID.SelectAll();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("ต้องการบันทึก รายการขายสินค้า? ", "โปรดยืนยัน", MessageBoxButtons.YesNo) == DialogResult.No)
            {
                return;
            }
            int LastOrderID = 0; //เอาไว้เก็บรหัสที่เพิ่มล่าสุด
            if (lsvProducts.Items.Count > 0)
            {
                //ประกาศเริ่ม Transaction
                conn.Open();
                tr = conn.BeginTransaction();
                //เพิ่มข ้อมูล Receipt
                SqlCommand comm = new SqlCommand("InsertReceipts", conn, tr);
                comm.CommandType = CommandType.StoredProcedure;
                comm.Parameters.AddWithValue("@ReceiptDate", DateTime.Today);
                comm.Parameters.AddWithValue("@EmployeeID", txtEmployeeID.Text);
                comm.Parameters.AddWithValue("@TotalCash", lblnetPrice.Text);
                comm.ExecuteNonQuery();
                //อ่านข ้อมูล รหัสของ Receipt รายการล่าสุดไว้ในตัวแปร LastOrderID
                string sql = "Select top 1 ReceiptID from Receipts Order by ReceiptID desc";
                SqlCommand comm1 = new SqlCommand(sql, conn, tr);
                SqlDataReader dr = comm1.ExecuteReader();
                if (dr.HasRows)

                {
                    dr.Read();
                    LastOrderID = dr.GetInt32(dr.GetOrdinal("ReceiptID"));
                }
                dr.Close();
                //เพิม่ รายการสนิ คา้ใน Details โดยใชร้หัส LastOrderID
                string ls = "";
                for (int i = 0; i <= lsvProducts.Items.Count - 1; i++)
                {
                    SqlCommand comm3 = new SqlCommand("InsertDetails", conn, tr);
                    comm3.CommandType = CommandType.StoredProcedure;
                    comm3.Parameters.AddWithValue("@ReceiptID", LastOrderID);
                    comm3.Parameters.AddWithValue("@productID", lsvProducts.Items[i].SubItems[0].Text);
                    comm3.Parameters.AddWithValue("@UnitPrice", lsvProducts.Items[i].SubItems[2].Text);
                    comm3.Parameters.AddWithValue("@Quantity", lsvProducts.Items[i].SubItems[3].Text);
                    comm3.ExecuteNonQuery();
                    ls += lsvProducts.Items[i].SubItems[0].Text + "--";
                    ls += lsvProducts.Items[i].SubItems[1].Text + "--";
                    ls += lsvProducts.Items[i].SubItems[2].Text + "--";
                    ls += lsvProducts.Items[i].SubItems[3].Text + "--";
                    ls += lsvProducts.Items[i].SubItems[4].Text + Environment.NewLine;
                }
                tr.Commit();
                conn.Close();
                string msg = "รหัสการขาย" + LastOrderID.ToString() + Environment.NewLine
                + ls
                + "ยอดรวม " + lblnetPrice.Text;
                MessageBox.Show("บันทึกรายการขายสินค้าเรียบร้อยแล้ว" + msg, "ผลการทำงาน");
            }
            btncancel.PerformClick();
        }
            private void txtQuantity_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnadd.PerformClick(); 
            }
        }
    }
    }
