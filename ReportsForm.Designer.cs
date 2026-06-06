namespace SmartPharma
{
    partial class ReportsForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTotalSales = new System.Windows.Forms.Label();
            this.lblInvoicesCount = new System.Windows.Forms.Label();
            this.lblTotalMedicines = new System.Windows.Forms.Label();
            this.btnRefreshReports = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.rbAscending = new System.Windows.Forms.RadioButton();
            this.rbDescending = new System.Windows.Forms.RadioButton();
            this.dgvReports = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReports)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1047, 64);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(316, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(403, 34);
            this.label1.TabIndex = 0;
            this.label1.Text = "التقارير المالية وإحصائيات الصيدلية";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblTotalSales
            // 
            this.lblTotalSales.AutoSize = true;
            this.lblTotalSales.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblTotalSales.Location = new System.Drawing.Point(10, 206);
            this.lblTotalSales.Name = "lblTotalSales";
            this.lblTotalSales.Size = new System.Drawing.Size(249, 24);
            this.lblTotalSales.TabIndex = 1;
            this.lblTotalSales.Text = "إجمالي المبيعات: 0.00 ل.س";
            // 
            // lblInvoicesCount
            // 
            this.lblInvoicesCount.AutoSize = true;
            this.lblInvoicesCount.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblInvoicesCount.Location = new System.Drawing.Point(68, 269);
            this.lblInvoicesCount.Name = "lblInvoicesCount";
            this.lblInvoicesCount.Size = new System.Drawing.Size(191, 24);
            this.lblInvoicesCount.TabIndex = 2;
            this.lblInvoicesCount.Text = "عدد الفواتير الصادرة: 0";
            // 
            // lblTotalMedicines
            // 
            this.lblTotalMedicines.AutoSize = true;
            this.lblTotalMedicines.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblTotalMedicines.Location = new System.Drawing.Point(51, 319);
            this.lblTotalMedicines.Name = "lblTotalMedicines";
            this.lblTotalMedicines.Size = new System.Drawing.Size(205, 24);
            this.lblTotalMedicines.TabIndex = 3;
            this.lblTotalMedicines.Text = "عدد الأصناف بالمخزن: 0";
            // 
            // btnRefreshReports
            // 
            this.btnRefreshReports.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshReports.Location = new System.Drawing.Point(72, 440);
            this.btnRefreshReports.Name = "btnRefreshReports";
            this.btnRefreshReports.Size = new System.Drawing.Size(161, 51);
            this.btnRefreshReports.TabIndex = 4;
            this.btnRefreshReports.Text = "تحديث البيانات";
            this.btnRefreshReports.UseVisualStyleBackColor = true;
            this.btnRefreshReports.Click += new System.EventHandler(this.btnRefreshReports_Click_1);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.rbDescending);
            this.panel2.Controls.Add(this.rbAscending);
            this.panel2.Controls.Add(this.dtpEnd);
            this.panel2.Controls.Add(this.lblTotalMedicines);
            this.panel2.Controls.Add(this.lblInvoicesCount);
            this.panel2.Controls.Add(this.dtpStart);
            this.panel2.Controls.Add(this.lblTotalSales);
            this.panel2.Controls.Add(this.btnRefreshReports);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(678, 64);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(369, 623);
            this.panel2.TabIndex = 1;
            // 
            // dtpStart
            // 
            this.dtpStart.Location = new System.Drawing.Point(15, 18);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(200, 26);
            this.dtpStart.TabIndex = 5;
            // 
            // dtpEnd
            // 
            this.dtpEnd.Location = new System.Drawing.Point(15, 51);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(200, 26);
            this.dtpEnd.TabIndex = 6;
            // 
            // rbAscending
            // 
            this.rbAscending.AutoSize = true;
            this.rbAscending.Location = new System.Drawing.Point(42, 109);
            this.rbAscending.Name = "rbAscending";
            this.rbAscending.Size = new System.Drawing.Size(114, 24);
            this.rbAscending.TabIndex = 7;
            this.rbAscending.TabStop = true;
            this.rbAscending.Text = "ترتيب تصاعدي";
            this.rbAscending.UseVisualStyleBackColor = true;
            // 
            // rbDescending
            // 
            this.rbDescending.AutoSize = true;
            this.rbDescending.Location = new System.Drawing.Point(42, 152);
            this.rbDescending.Name = "rbDescending";
            this.rbDescending.Size = new System.Drawing.Size(101, 24);
            this.rbDescending.TabIndex = 8;
            this.rbDescending.TabStop = true;
            this.rbDescending.Text = "ترتيب تنازلي";
            this.rbDescending.UseVisualStyleBackColor = true;
            // 
            // dgvReports
            // 
            this.dgvReports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReports.Location = new System.Drawing.Point(0, 64);
            this.dgvReports.Name = "dgvReports";
            this.dgvReports.RowHeadersWidth = 62;
            this.dgvReports.RowTemplate.Height = 28;
            this.dgvReports.Size = new System.Drawing.Size(678, 623);
            this.dgvReports.TabIndex = 2;
            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1047, 687);
            this.Controls.Add(this.dgvReports);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "ReportsForm";
            this.Text = "ReportsForm";
            this.Load += new System.EventHandler(this.ReportsForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReports)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTotalSales;
        private System.Windows.Forms.Label lblInvoicesCount;
        private System.Windows.Forms.Label lblTotalMedicines;
        private System.Windows.Forms.Button btnRefreshReports;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton rbDescending;
        private System.Windows.Forms.RadioButton rbAscending;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.DataGridView dgvReports;
    }
}