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
    public partial class frmemployee_sell : Form
    {
        public frmemployee_sell()
        {
            InitializeComponent();
        }
        SqlConnection? conn;

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmemployee_sell_Load(object sender, EventArgs e)
        {
            conn = connectDB.ConnectMinimart();
            ShowEmployee();
            showsell(0);
        }

        private void showsell(int sellID)
        {
            SqlCommand cmd;
            if (sellID == 0)
            {
                string sql = "select ReceiptID, " +
                    "FORMAT(ReceiptDate,'dd/mm/yyyy') AS ReceiptDate, " +
                    "FORMAT(TotalCash,'N2') AS TotalCash " +
                     " from Receipts r left outer join Employees e on r.EmployeeID = e.employeeID ";
                cmd = new SqlCommand(sql, conn);

            }
            else
            {
                string sql = "select ReceiptID, " +
                    "FORMAT(ReceiptDate,'dd/mm/yyyy') AS ReceiptDate, " +
                    "FORMAT(TotalCash,'N2') AS TotalCash " +
                     " from Receipts r  left outer join Employees e on r.EmployeeID = e.employeeID " +
                     " where e.EmployeeID = @employeeID";
                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@employeeID", sellID);

            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvsell.DataSource = ds.Tables[0];
        }

        private void ShowEmployee()
        {
            string sql = "SELECT e.EmployeeID,SaleName=title+firstname+space(2)+lastname,SalesRevenue=sum(TotalCash) " +
                         " From Receipts r join Employees e on r.EmployeeID = e.employeeID " +
                         " group by e.employeeID,title+firstname+space(2)+lastname ";
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvEmployee.DataSource = ds.Tables[0];
        }

        private void dgvEmployee_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            // Get the selected category ID from the DataGridView
            if (e.RowIndex >= 0) // Ensure a valid row is selected
            {
                int sellID = Convert.ToInt32(dgvEmployee.Rows[e.RowIndex].Cells["EmployeeID"].Value);
                showsell(sellID); // Show products for the selected category
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            showsell(0);
        }
    }
}
