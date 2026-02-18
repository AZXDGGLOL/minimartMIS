namespace minimartMIS
{
    partial class frmEditProducts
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
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtProductID = new TextBox();
            txtProductName = new TextBox();
            txtUnitPrice = new TextBox();
            txtUnitsInStock = new TextBox();
            btnSave = new Button();
            btnClear = new Button();
            label7 = new Label();
            radContinued = new RadioButton();
            radDiscontinued = new RadioButton();
            cboCategory = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 37);
            label1.Name = "label1";
            label1.Size = new Size(114, 20);
            label1.TabIndex = 0;
            label1.Text = "จัดการข้อมูลสินค้า";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(45, 100);
            label2.Name = "label2";
            label2.Size = new Size(65, 20);
            label2.TabIndex = 1;
            label2.Text = "รหัสสินค้า";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(51, 162);
            label3.Name = "label3";
            label3.Size = new Size(59, 20);
            label3.TabIndex = 2;
            label3.Text = "ชื่อสินค้า";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(72, 217);
            label4.Name = "label4";
            label4.Size = new Size(38, 20);
            label4.TabIndex = 3;
            label4.Text = "ราคา";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(60, 272);
            label5.Name = "label5";
            label5.Size = new Size(49, 20);
            label5.TabIndex = 4;
            label5.Text = "จำนวน";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(26, 334);
            label6.Name = "label6";
            label6.Size = new Size(84, 20);
            label6.TabIndex = 5;
            label6.Text = "ประเภทสินค้า";
            // 
            // txtProductID
            // 
            txtProductID.Location = new Point(141, 97);
            txtProductID.Name = "txtProductID";
            txtProductID.Size = new Size(317, 27);
            txtProductID.TabIndex = 6;
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(141, 162);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(347, 27);
            txtProductName.TabIndex = 7;
            // 
            // txtUnitPrice
            // 
            txtUnitPrice.Location = new Point(141, 210);
            txtUnitPrice.Name = "txtUnitPrice";
            txtUnitPrice.Size = new Size(125, 27);
            txtUnitPrice.TabIndex = 8;
            // 
            // txtUnitsInStock
            // 
            txtUnitsInStock.Location = new Point(141, 269);
            txtUnitsInStock.Name = "txtUnitsInStock";
            txtUnitsInStock.Size = new Size(125, 27);
            txtUnitsInStock.TabIndex = 9;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(194, 501);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 14;
            btnSave.Text = "Save ";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(380, 501);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 15;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(439, 374);
            label7.Name = "label7";
            label7.Size = new Size(103, 20);
            label7.TabIndex = 16;
            label7.Text = "สถานะของสินค้า";
            // 
            // radContinued
            // 
            radContinued.AutoSize = true;
            radContinued.Location = new Point(439, 409);
            radContinued.Name = "radContinued";
            radContinued.Size = new Size(105, 24);
            radContinued.TabIndex = 17;
            radContinued.TabStop = true;
            radContinued.Text = "จำหน่ายปกติ";
            radContinued.UseVisualStyleBackColor = true;
            // 
            // radDiscontinued
            // 
            radDiscontinued.AutoSize = true;
            radDiscontinued.Location = new Point(439, 439);
            radDiscontinued.Name = "radDiscontinued";
            radDiscontinued.Size = new Size(99, 24);
            radDiscontinued.TabIndex = 18;
            radDiscontinued.TabStop = true;
            radDiscontinued.Text = "เลิกจำหน่าย";
            radDiscontinued.UseVisualStyleBackColor = true;
            // 
            // cboCategory
            // 
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(137, 334);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(265, 28);
            cboCategory.TabIndex = 19;
            // 
            // frmEditProducts
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGoldenrodYellow;
            ClientSize = new Size(657, 558);
            Controls.Add(cboCategory);
            Controls.Add(radDiscontinued);
            Controls.Add(radContinued);
            Controls.Add(label7);
            Controls.Add(btnClear);
            Controls.Add(btnSave);
            Controls.Add(txtUnitsInStock);
            Controls.Add(txtUnitPrice);
            Controls.Add(txtProductName);
            Controls.Add(txtProductID);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmEditProducts";
            Text = "frmEditProducts";
            Load += frmEditProducts_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtProductID;
        private TextBox txtProductName;
        private TextBox txtUnitPrice;
        private TextBox txtUnitsInStock;
        private TextBox textBox5;
        private Button btnSave;
        private Button btnClear;
        private Label label7;
        private RadioButton radContinued;
        private RadioButton radDiscontinued;
        private ComboBox cboCategory;
    }
}