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
    public partial class frmEditProducts : Form
    {
        public frmEditProducts()
        {
            InitializeComponent();
        }
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public double UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public int Discontinued { get; set; }
        public string Status { get; set; }
        SqlConnection conn;

        private void frmEditProducts_Load(object sender, EventArgs e)
        {
            //conn = new connectDB().SqlStrConn(); //เชอื่ มต่อฐานขอ้ มลู 
            conn = connectDB.ConnectMinimart();
            setCbo();
            //น าขอ้มูลทถี่ ูกสง่ มาไปแสดงผลในฟอรม์ 
            txtProductID.Text = ProductID;
            txtProductName.Text = ProductName;
            txtUnitPrice.Text = UnitPrice.ToString();
            txtUnitsInStock.Text = UnitsInStock.ToString();
            cboCategory.SelectedValue = CategoryID;
            if (Discontinued == 1)
            {
                radDiscontinued.Checked = true;
            }
            else
            {
                radContinued.Checked = true;
            }
        }


        private void setCbo()
        {
            string sql = "Select CategoryID,CategoryName from Categories";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataSet ds = new DataSet();
            da.Fill(ds);
            cboCategory.DataSource = ds.Tables[0];
            cboCategory.ValueMember = "CategoryID";
            cboCategory.DisplayMember = "CategoryName"; 
        } 


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (Status == "insert")
            {
                insertData();
            }
            else if (Status == "update")
            {
                updateData();
            }
            this.Close(); //เมื่อเพิ่มหรือแก ้ไขแล้วควรปิดหน้าต่างฟอร์มออกไป 
        }
        private void updateData()
        {
            //เขียนตรวจสอบข ้อมูล  
            if (!checkInputData())
            {
                return;
            }
                
                string sql = "update products set productName = @productName, UnitPrice= @unitPrice," + " UnitsInStock =@UnitsInStock,CategoryID=@CategoryID,Discontinued =  @Discontinued"
                + " where productID = @productID";
                SqlCommand comm = new SqlCommand(sql, conn);
                comm.Parameters.AddWithValue("@productID", txtProductID.Text.Trim()); comm.Parameters.AddWithValue("@productName", txtProductName.Text.Trim()); comm.Parameters.AddWithValue("@unitPrice", txtUnitPrice.Text);
                comm.Parameters.AddWithValue("@UnitsInStock", txtUnitsInStock.Text);
                comm.Parameters.AddWithValue("@CategoryID", cboCategory.SelectedValue); 
                if (radContinued.Checked)
                {
                    comm.Parameters.AddWithValue("@Discontinued", 0);
                }
                else if (radDiscontinued.Checked)
                {
                    comm.Parameters.AddWithValue("@Discontinued", 1);
                }
                conn.Open(); 
                try
                {
                    comm.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    string msg = ex.Message;
                    MessageBox.Show(msg, "เกิดข ้อผิดพลาด");
                }
                conn.Close();
            }
        

             private void insertData()
            {
            if (!checkInputData())
            {
                return; } 
                string sql = "insert into Products "
                + "= values(@ProductID, @ProductName, @UnitPrice, @UnitsInStock, @CategoryID, @Discontinued)";  SqlCommand comm = new SqlCommand(sql, conn); 
                comm.Parameters.AddWithValue("@productID", txtProductID.Text.Trim()); comm.Parameters.AddWithValue("@productName", txtProductName.Text.Trim()); comm.Parameters.AddWithValue("@unitPrice", txtUnitPrice.Text);
                comm.Parameters.AddWithValue("@UnitsInStock", txtUnitsInStock.Text); comm.Parameters.AddWithValue("@CategoryID", cboCategory.SelectedValue); //เอาค่ารหัสที่ได้ จากการเลือกใน comboBox 
                if (radContinued.Checked)
                {
                    comm.Parameters.AddWithValue("@Discontinued", 0);
                }
                else if (radDiscontinued.Checked)
                {
                    comm.Parameters.AddWithValue("@Discontinued", 1);
                }
                conn.Open(); //เปิดการเชอื่ มต่อเพอื่ จะเพมิ่ ขอ้มูล 
                try
                {
                    comm.ExecuteNonQuery(); //สงั่ ใหก้ ารเพมิ่ ขอมลู ท างาน 
                }
                catch (Exception ex)
                {
                    string msg = ex.Message;
                    MessageBox.Show(msg, "เกิดข ้อผิดพลาด");
                }
                conn.Close(); //ปิดการเชอื่ มตอ่ 
            }

        private bool checkInputData() { 
    if (txtProductID.Text.Trim()=="") 
    { 
    MessageBox.Show("รหัสสนิ คา้ตอ้ งไมเ่ ป็นทวี่ า่ ง", "เกิดข ้อผิดพลาด");  return false; 
    } 
    if (txtProductName.Text.Trim() == "") 
     { 
    MessageBox.Show("ชอื่ สนิ คา้ตอ้ งไมเ่ ป็นทวี่ ่าง", "เกิดข ้อผิดพลาด");  return false; 
    }
    //ตรวจสอบราคากรอกเป็นตัวเลขหรือไม่ 
    double x = 0.00;
    if (!double.TryParse(txtUnitPrice.Text, out x))
    {
    MessageBox.Show("ราคาสนิ คา้ผดิ พลาด", "เกิดข ้อผิดพลาด"); return false;
    }
    //ตรวจสอบจ านวนว่าเป็นจ านวนเต็มหรือไม่ 
    int y = 0;
    if (!int.TryParse(txtUnitsInStock.Text, out y))
    {
        MessageBox.Show("จ านวนสนิ คา้ผดิ พลาด", "เกิดข ้อผิดพลาด"); return false;
    }
    return true; 
   }  } 
}
