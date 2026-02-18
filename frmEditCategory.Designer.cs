namespace minimartMIS
{
    partial class frmEditCategory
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
            รหัสประเภทสินค้า = new Label();
            ชื่อประเภทส้นค้า = new Label();
            label3 = new Label();
            txtCategoryID = new TextBox();
            txtCategoryName = new TextBox();
            txtDescription = new TextBox();
            btnSave = new Button();
            btnclear = new Button();
            SuspendLayout();
            // 
            // รหัสประเภทสินค้า
            // 
            รหัสประเภทสินค้า.AutoSize = true;
            รหัสประเภทสินค้า.Location = new Point(85, 82);
            รหัสประเภทสินค้า.Name = "รหัสประเภทสินค้า";
            รหัสประเภทสินค้า.Size = new Size(107, 20);
            รหัสประเภทสินค้า.TabIndex = 0;
            รหัสประเภทสินค้า.Text = "รหัสประเภทสินค้า";
            // 
            // ชื่อประเภทส้นค้า
            // 
            ชื่อประเภทส้นค้า.AutoSize = true;
            ชื่อประเภทส้นค้า.Location = new Point(85, 137);
            ชื่อประเภทส้นค้า.Name = "ชื่อประเภทส้นค้า";
            ชื่อประเภทส้นค้า.Size = new Size(101, 20);
            ชื่อประเภทส้นค้า.TabIndex = 1;
            ชื่อประเภทส้นค้า.Text = "ชื่อประเภทสินค้า";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(112, 183);
            label3.Name = "label3";
            label3.Size = new Size(72, 20);
            label3.TabIndex = 2;
            label3.Text = "รายละเอืยด";
            // 
            // txtCategoryID
            // 
            txtCategoryID.Location = new Point(198, 82);
            txtCategoryID.Name = "txtCategoryID";
            txtCategoryID.Size = new Size(289, 27);
            txtCategoryID.TabIndex = 3;
            // 
            // txtCategoryName
            // 
            txtCategoryName.Location = new Point(199, 134);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(288, 27);
            txtCategoryName.TabIndex = 4;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(198, 180);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(289, 153);
            txtDescription.TabIndex = 5;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(230, 340);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 6;
            btnSave.Text = "บันทึก";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnclear
            // 
            btnclear.Location = new Point(366, 339);
            btnclear.Name = "btnclear";
            btnclear.Size = new Size(94, 29);
            btnclear.TabIndex = 7;
            btnclear.Text = "ล้างฟอร์ม";
            btnclear.UseVisualStyleBackColor = true;
            btnclear.Click += btnclear_Click;
            // 
            // frmEditCategory
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(800, 450);
            Controls.Add(btnclear);
            Controls.Add(btnSave);
            Controls.Add(txtDescription);
            Controls.Add(txtCategoryName);
            Controls.Add(txtCategoryID);
            Controls.Add(label3);
            Controls.Add(ชื่อประเภทส้นค้า);
            Controls.Add(รหัสประเภทสินค้า);
            Name = "frmEditCategory";
            Text = "frmEditCategory";
            Load += frmEditCategory_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label รหัสประเภทสินค้า;
        private Label ชื่อประเภทส้นค้า;
        private Label label3;
        private TextBox txtCategoryID;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private Button btnSave;
        private Button btnclear;
    }
}