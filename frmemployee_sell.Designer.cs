namespace minimartMIS
{
    partial class frmemployee_sell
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
            dgvsell = new DataGridView();
            dgvEmployee = new DataGridView();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvsell).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvEmployee).BeginInit();
            SuspendLayout();
            // 
            // dgvsell
            // 
            dgvsell.AllowUserToAddRows = false;
            dgvsell.AllowUserToDeleteRows = false;
            dgvsell.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            dgvsell.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvsell.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvsell.Location = new Point(329, 12);
            dgvsell.Name = "dgvsell";
            dgvsell.ReadOnly = true;
            dgvsell.RowHeadersWidth = 51;
            dgvsell.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvsell.Size = new Size(657, 678);
            dgvsell.TabIndex = 0;
            // 
            // dgvEmployee
            // 
            dgvEmployee.AllowUserToAddRows = false;
            dgvEmployee.AllowUserToDeleteRows = false;
            dgvEmployee.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmployee.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmployee.Location = new Point(12, 12);
            dgvEmployee.Name = "dgvEmployee";
            dgvEmployee.ReadOnly = true;
            dgvEmployee.RowHeadersWidth = 51;
            dgvEmployee.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmployee.Size = new Size(311, 622);
            dgvEmployee.TabIndex = 1;
            dgvEmployee.CellContentClick += dataGridView2_CellContentClick;
            dgvEmployee.CellMouseUp += dgvEmployee_CellMouseUp;
            // 
            // button1
            // 
            button1.Location = new Point(162, 656);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 2;
            button1.Text = "showall";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // frmemployee_sell
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(998, 702);
            Controls.Add(button1);
            Controls.Add(dgvEmployee);
            Controls.Add(dgvsell);
            Name = "frmemployee_sell";
            Text = "frmemployee_sell";
            Load += frmemployee_sell_Load;
            ((System.ComponentModel.ISupportInitialize)dgvsell).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvEmployee).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvsell;
        private DataGridView dgvEmployee;
        private Button button1;
    }
}