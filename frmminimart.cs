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
    public partial class frmminimart : Form
    {
        public frmminimart()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
        }
        string position = string.Empty;
        string employeeName = string.Empty;
        int employeeID = 0;
       
        private void frmminimart_Load(object sender, EventArgs e)
        {
            showMenuStart();
        }

        // Helper: open a single instance of a child form (activate if already open)
        private T OpenOrActivateChild<T>() where T : Form, new()
        {
            var existing = this.MdiChildren.OfType<T>().FirstOrDefault();
            if (existing != null)
            {
                if (existing.WindowState == FormWindowState.Minimized)
                    existing.WindowState = FormWindowState.Normal;
                existing.BringToFront();
                existing.Activate();
                return existing;
            }

            var child = new T();
            child.MdiParent = this;
            child.Show();
            return child;
        }

        private void showMenuManager()
        {
            mnuCRUD.Visible = true;
            mnuReport.Visible = true;
            mnureportcategory.Visible = false;
            mnuemployeereport.Visible = true;
            mnuPOS.Visible = false;
            mnuLogout.Visible = true;
            mnuLogin.Visible = false;
        }

        private void showMenuSale()
        {
            mnuCRUD.Visible = false;
            mnuReport.Visible = true;
            mnureportcategory.Visible = true;
            mnuemployeereport.Visible = false;
            mnuPOS.Visible = true;
            mnuLogout.Visible = true;
            mnuLogin.Visible = false;
        }

        private void showMenuStart()
        {
            mnuCRUD.Visible = false;
            mnuReport.Visible = false;
            mnuPOS.Visible = false;
            mnuLogout.Visible = false;
            mnuLogin.Visible = true;
        }

        private void mnuProducts_Click(object sender, EventArgs e)
        {
            OpenOrActivateChild<frmEditProducts>();
        }

        private void mnuEmployee_Click(object sender, EventArgs e)
        {
            OpenOrActivateChild<frmemployee>();
        }

        private void mnucategory_Click(object sender, EventArgs e)
        {
            OpenOrActivateChild<frmCategory>();
        }

        private void mnuemployeereport_Click(object sender, EventArgs e)
        {
            OpenOrActivateChild<frmemployee_sell>();
        }

        private void mnuPOS_Click(object sender, EventArgs e)
        {
            OpenOrActivateChild<FomPOS>();
        }

        private void mnuLogin_Click(object sender, EventArgs e)
        {
            login f = new login();
            if (f.ShowDialog() == DialogResult.OK)
            {
                employeeID = f.EmployeeID;
                employeeName = f.EmployeeName;
                position = f.Position;
            }

            if (position == "Sale Manager")
            {
                showMenuManager();
                this.Text += $" -ผู้ปฏิบัติงาน: {employeeName} (ต่ำแหน่ง: {position})";
            }
            else if (position == "Sale Representative")
            {
                showMenuSale();
                this.Text += $" -ผู้ปฏิบัติงาน: {employeeName} (ต่ำแหน่ง: {position})";
            }
            else
            {
                MessageBox.Show("ตำแหน่งไม่ถูกต้อง");
            }
        }
        private void mnuLogout_Click(object sender, EventArgs e)
        {
            employeeID = 0;
            employeeName = string.Empty;
            position = string.Empty;
            showMenuStart();
            this.Text = "minimart";

        }

        private void mnureportcategory_Click(object sender, EventArgs e)
        {
            OpenOrActivateChild<frmProducted_by_category>();
        }
    }
}
