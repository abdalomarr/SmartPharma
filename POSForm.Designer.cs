namespace SmartPharma
{
    partial class POSForm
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
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.btnAddToInvoice = new System.Windows.Forms.Button();
            this.btnSaveInvoice = new System.Windows.Forms.Button();
            this.txtPOSQuantity = new System.Windows.Forms.TextBox();
            this.txtPOSBarcode = new System.Windows.Forms.TextBox();
            this.dgvCurrentInvoice = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCurrentInvoice)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.lblTotalAmount);
            this.panel1.Controls.Add(this.btnAddToInvoice);
            this.panel1.Controls.Add(this.btnSaveInvoice);
            this.panel1.Controls.Add(this.txtPOSQuantity);
            this.panel1.Controls.Add(this.txtPOSBarcode);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(435, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(283, 691);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(78, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(163, 39);
            this.label1.TabIndex = 5;
            this.label1.Text = "واجهة البيع";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label3.Location = new System.Drawing.Point(122, 191);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(155, 29);
            this.label3.TabIndex = 4;
            this.label3.Text = "الكمية المباعة";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(159, 131);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 29);
            this.label2.TabIndex = 3;
            this.label2.Text = "رقم الدواء";
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalAmount.Location = new System.Drawing.Point(19, 369);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(185, 29);
            this.lblTotalAmount.TabIndex = 1;
            this.lblTotalAmount.Text = "إجمالي الفاتورة: 0.00";
            // 
            // btnAddToInvoice
            // 
            this.btnAddToInvoice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToInvoice.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddToInvoice.Location = new System.Drawing.Point(50, 258);
            this.btnAddToInvoice.Name = "btnAddToInvoice";
            this.btnAddToInvoice.Size = new System.Drawing.Size(144, 51);
            this.btnAddToInvoice.TabIndex = 2;
            this.btnAddToInvoice.Text = "إضافة للفاتورة";
            this.btnAddToInvoice.UseVisualStyleBackColor = true;
            this.btnAddToInvoice.Click += new System.EventHandler(this.btnAddToInvoice_Click_1);
            // 
            // btnSaveInvoice
            // 
            this.btnSaveInvoice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveInvoice.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveInvoice.Location = new System.Drawing.Point(44, 412);
            this.btnSaveInvoice.Name = "btnSaveInvoice";
            this.btnSaveInvoice.Size = new System.Drawing.Size(169, 56);
            this.btnSaveInvoice.TabIndex = 0;
            this.btnSaveInvoice.Text = "حفظ الفاتورة النهائي";
            this.btnSaveInvoice.UseVisualStyleBackColor = true;
            this.btnSaveInvoice.Click += new System.EventHandler(this.btnSaveInvoice_Click_1);
            // 
            // txtPOSQuantity
            // 
            this.txtPOSQuantity.Location = new System.Drawing.Point(3, 188);
            this.txtPOSQuantity.Multiline = true;
            this.txtPOSQuantity.Name = "txtPOSQuantity";
            this.txtPOSQuantity.Size = new System.Drawing.Size(114, 31);
            this.txtPOSQuantity.TabIndex = 1;
            // 
            // txtPOSBarcode
            // 
            this.txtPOSBarcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPOSBarcode.Location = new System.Drawing.Point(2, 131);
            this.txtPOSBarcode.Multiline = true;
            this.txtPOSBarcode.Name = "txtPOSBarcode";
            this.txtPOSBarcode.Size = new System.Drawing.Size(115, 31);
            this.txtPOSBarcode.TabIndex = 0;
            // 
            // dgvCurrentInvoice
            // 
            this.dgvCurrentInvoice.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCurrentInvoice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCurrentInvoice.Location = new System.Drawing.Point(0, 0);
            this.dgvCurrentInvoice.Name = "dgvCurrentInvoice";
            this.dgvCurrentInvoice.RowHeadersWidth = 62;
            this.dgvCurrentInvoice.RowTemplate.Height = 28;
            this.dgvCurrentInvoice.Size = new System.Drawing.Size(435, 691);
            this.dgvCurrentInvoice.TabIndex = 2;
            // 
            // POSForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(718, 691);
            this.Controls.Add(this.dgvCurrentInvoice);
            this.Controls.Add(this.panel1);
            this.Name = "POSForm";
            this.Text = "POSForm";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCurrentInvoice)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgvCurrentInvoice;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Button btnAddToInvoice;
        private System.Windows.Forms.Button btnSaveInvoice;
        private System.Windows.Forms.TextBox txtPOSQuantity;
        private System.Windows.Forms.TextBox txtPOSBarcode;
        private System.Windows.Forms.Label label1;
    }
}