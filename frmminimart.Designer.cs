namespace minimartMIS
{
    partial class frmminimart
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            mnuCRUD = new ToolStripMenuItem();
            mnuProducts = new ToolStripMenuItem();
            mnuEmployee = new ToolStripMenuItem();
            mnucategory = new ToolStripMenuItem();
            mnuReport = new ToolStripMenuItem();
            mnureportcategory = new ToolStripMenuItem();
            mnuemployeereport = new ToolStripMenuItem();
            mnuPOS = new ToolStripMenuItem();
            mnuLogout = new ToolStripMenuItem();
            mnuLogin = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuCRUD, mnuReport, mnuPOS, mnuLogout, mnuLogin });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1091, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuCRUD
            // 
            mnuCRUD.DropDownItems.AddRange(new ToolStripItem[] { mnuProducts, mnuEmployee, mnucategory });
            mnuCRUD.Name = "mnuCRUD";
            mnuCRUD.Size = new Size(95, 24);
            mnuCRUD.Text = "จัดการข้อมูล";
            // 
            // mnuProducts
            // 
            mnuProducts.Name = "mnuProducts";
            mnuProducts.Size = new Size(235, 26);
            mnuProducts.Text = "จัดการข้อมูลสินค้า ";
            mnuProducts.Click += mnuProducts_Click;
            // 
            // mnuEmployee
            // 
            mnuEmployee.Name = "mnuEmployee";
            mnuEmployee.Size = new Size(235, 26);
            mnuEmployee.Text = "จัดการข้อมูลพนักงาน";
            mnuEmployee.Click += mnuEmployee_Click;
            // 
            // mnucategory
            // 
            mnucategory.Name = "mnucategory";
            mnucategory.Size = new Size(235, 26);
            mnucategory.Text = "จัดการข้อมููลประภทสินค้า";
            mnucategory.Click += mnucategory_Click;
            // 
            // mnuReport
            // 
            mnuReport.DropDownItems.AddRange(new ToolStripItem[] { mnureportcategory, mnuemployeereport });
            mnuReport.Name = "mnuReport";
            mnuReport.Size = new Size(86, 24);
            mnuReport.Text = "แสดงข้อมูล";
            // 
            // mnureportcategory
            // 
            mnureportcategory.Name = "mnureportcategory";
            mnureportcategory.Size = new Size(248, 26);
            mnureportcategory.Text = "ข้อมูลสินค้าตามประเภท ";
            mnureportcategory.Click += mnureportcategory_Click;
            // 
            // mnuemployeereport
            // 
            mnuemployeereport.Name = "mnuemployeereport";
            mnuemployeereport.Size = new Size(248, 26);
            mnuemployeereport.Text = "ข้อมูลยอดขายตามพนักงาน";
            mnuemployeereport.Click += mnuemployeereport_Click;
            // 
            // mnuPOS
            // 
            mnuPOS.Name = "mnuPOS";
            mnuPOS.Size = new Size(104, 24);
            mnuPOS.Text = "จำหน่่ายสินค้า";
            mnuPOS.Click += mnuPOS_Click;
            // 
            // mnuLogout
            // 
            mnuLogout.Name = "mnuLogout";
            mnuLogout.Size = new Size(101, 24);
            mnuLogout.Text = "ออกจากระบบ";
            mnuLogout.Click += mnuLogout_Click;
            // 
            // mnuLogin
            // 
            mnuLogin.Name = "mnuLogin";
            mnuLogin.Size = new Size(80, 24);
            mnuLogin.Text = "เข้าสูระบบ";
            mnuLogin.Click += mnuLogin_Click;
            // 
            // frmminimart
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1091, 690);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmminimart";
            Text = "frmminimart";
            Load += frmminimart_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuCRUD;
        private ToolStripMenuItem mnuProducts;
        private ToolStripMenuItem mnuEmployee;
        private ToolStripMenuItem mnucategory;
        private ToolStripMenuItem mnuReport;
        private ToolStripMenuItem mnureportcategory;
        private ToolStripMenuItem mnuemployeereport;
        private ToolStripMenuItem mnuPOS;
        private ToolStripMenuItem mnuLogout;
        private ToolStripMenuItem mnuLogin;
    }
}