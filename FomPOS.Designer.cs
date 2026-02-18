namespace minimartMIS
{
    partial class FomPOS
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
            label1 = new Label();
            label2 = new Label();
            txtEmployeeID = new TextBox();
            txtemployeeName = new TextBox();
            label3 = new Label();
            lblnetPrice = new Label();
            groupBox1 = new GroupBox();
            lsvProducts = new ListView();
            txttotal = new TextBox();
            txtquantity = new TextBox();
            txtUnitprice = new TextBox();
            txtProductname = new TextBox();
            txtproductID = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            btnadd = new Button();
            btnclear = new Button();
            btnsave = new Button();
            btncancel = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 35);
            label1.Name = "label1";
            label1.Size = new Size(82, 20);
            label1.TabIndex = 0;
            label1.Text = "รหัสพนักงาน";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(258, 38);
            label2.Name = "label2";
            label2.Size = new Size(57, 20);
            label2.TabIndex = 1;
            label2.Text = "ชื่อ-สกุล";
            // 
            // txtEmployeeID
            // 
            txtEmployeeID.Location = new Point(114, 35);
            txtEmployeeID.Name = "txtEmployeeID";
            txtEmployeeID.Size = new Size(115, 27);
            txtEmployeeID.TabIndex = 2;
            txtEmployeeID.KeyDown += txtEmployeeID_KeyDown;
            // 
            // txtemployeeName
            // 
            txtemployeeName.Location = new Point(338, 35);
            txtemployeeName.Name = "txtemployeeName";
            txtemployeeName.Size = new Size(361, 27);
            txtemployeeName.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(722, 38);
            label3.Name = "label3";
            label3.Size = new Size(71, 20);
            label3.TabIndex = 4;
            label3.Text = "รวมเป็นเงิน";
            // 
            // lblnetPrice
            // 
            lblnetPrice.BackColor = SystemColors.ActiveCaption;
            lblnetPrice.Location = new Point(799, 24);
            lblnetPrice.Name = "lblnetPrice";
            lblnetPrice.Size = new Size(309, 91);
            lblnetPrice.TabIndex = 5;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lsvProducts);
            groupBox1.Controls.Add(txttotal);
            groupBox1.Controls.Add(txtquantity);
            groupBox1.Controls.Add(txtUnitprice);
            groupBox1.Controls.Add(txtProductname);
            groupBox1.Controls.Add(txtproductID);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Location = new Point(12, 132);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(837, 517);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "รายการสั่งชื้อ";
            // 
            // lsvProducts
            // 
            lsvProducts.Location = new Point(14, 99);
            lsvProducts.Name = "lsvProducts";
            lsvProducts.Size = new Size(814, 378);
            lsvProducts.TabIndex = 10;
            lsvProducts.UseCompatibleStateImageBehavior = false;
            lsvProducts.DoubleClick += lsvProducts_DoubleClick;
            // 
            // txttotal
            // 
            txttotal.Location = new Point(656, 59);
            txttotal.Name = "txttotal";
            txttotal.ReadOnly = true;
            txttotal.Size = new Size(152, 27);
            txttotal.TabIndex = 9;
            // 
            // txtquantity
            // 
            txtquantity.Location = new Point(487, 59);
            txtquantity.Name = "txtquantity";
            txtquantity.Size = new Size(148, 27);
            txtquantity.TabIndex = 8;
            txtquantity.TextChanged += txtQuantity_TextChanged;
            txtquantity.KeyDown += txtQuantity_KeyDown;
            // 
            // txtUnitprice
            // 
            txtUnitprice.Location = new Point(326, 59);
            txtUnitprice.Name = "txtUnitprice";
            txtUnitprice.ReadOnly = true;
            txtUnitprice.Size = new Size(119, 27);
            txtUnitprice.TabIndex = 7;
            // 
            // txtProductname
            // 
            txtProductname.Location = new Point(148, 59);
            txtProductname.Name = "txtProductname";
            txtProductname.ReadOnly = true;
            txtProductname.Size = new Size(164, 27);
            txtProductname.TabIndex = 6;
            // 
            // txtproductID
            // 
            txtproductID.Location = new Point(8, 59);
            txtproductID.Name = "txtproductID";
            txtproductID.Size = new Size(125, 27);
            txtproductID.TabIndex = 5;
            txtproductID.KeyDown += txtProductID_KeyDown;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(672, 32);
            label9.Name = "label9";
            label9.Size = new Size(71, 20);
            label9.TabIndex = 4;
            label9.Text = "รวมเป็นเงิน";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(487, 32);
            label8.Name = "label8";
            label8.Size = new Size(49, 20);
            label8.TabIndex = 3;
            label8.Text = "จำนวน";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(326, 32);
            label7.Name = "label7";
            label7.Size = new Size(62, 20);
            label7.TabIndex = 2;
            label7.Text = "ราคาขาย";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(148, 32);
            label6.Name = "label6";
            label6.Size = new Size(59, 20);
            label6.TabIndex = 1;
            label6.Text = "ชื่อสินค้า";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(22, 32);
            label5.Name = "label5";
            label5.Size = new Size(65, 20);
            label5.TabIndex = 0;
            label5.Text = "รหัสสินค้า";
            // 
            // btnadd
            // 
            btnadd.Location = new Point(884, 223);
            btnadd.Name = "btnadd";
            btnadd.Size = new Size(140, 66);
            btnadd.TabIndex = 7;
            btnadd.Text = "เพิ่มรายการ";
            btnadd.UseVisualStyleBackColor = true;
            btnadd.Click += btnAdd_Click;
            // 
            // btnclear
            // 
            btnclear.Location = new Point(884, 324);
            btnclear.Name = "btnclear";
            btnclear.Size = new Size(140, 64);
            btnclear.TabIndex = 8;
            btnclear.Text = "ล้างรายการ";
            btnclear.UseVisualStyleBackColor = true;
            btnclear.Click += btnClear_Click;
            // 
            // btnsave
            // 
            btnsave.Location = new Point(884, 431);
            btnsave.Name = "btnsave";
            btnsave.Size = new Size(140, 66);
            btnsave.TabIndex = 9;
            btnsave.Text = "บันทึก";
            btnsave.UseVisualStyleBackColor = true;
            btnsave.Click += btnSave_Click;
            // 
            // btncancel
            // 
            btncancel.Location = new Point(884, 547);
            btncancel.Name = "btncancel";
            btncancel.Size = new Size(140, 75);
            btncancel.TabIndex = 10;
            btncancel.Text = "ยกเลิกรายการสั่งชื้อ";
            btncancel.UseVisualStyleBackColor = true;
            btncancel.ClientSizeChanged += btnCancel_Click;
            // 
            // FomPOS
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1120, 661);
            Controls.Add(btncancel);
            Controls.Add(btnsave);
            Controls.Add(btnclear);
            Controls.Add(btnadd);
            Controls.Add(groupBox1);
            Controls.Add(lblnetPrice);
            Controls.Add(label3);
            Controls.Add(txtemployeeName);
            Controls.Add(txtEmployeeID);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FomPOS";
            Text = "FomPOS";
            Load += frmReceipt_Details_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtEmployeeID;
        private TextBox txtemployeeName;
        private Label label3;
        private Label lblnetPrice;
        private GroupBox groupBox1;
        private TextBox txttotal;
        private TextBox txtquantity;
        private TextBox txtUnitprice;
        private TextBox txtProductname;
        private TextBox txtproductID;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private ListView lsvProducts;
        private Button btnadd;
        private Button btnclear;
        private Button btnsave;
        private Button btncancel;
    }
}