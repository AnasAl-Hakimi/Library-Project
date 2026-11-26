namespace LibraryManagment.UI.Customers.Forms
{
    partial class CustomerInfoForm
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
            this.components = new System.ComponentModel.Container();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvCustomerBorrow = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showBookDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.customerInfoControl1 = new LibraryManagment.UI.Customers.Controls.CustomerInfoControl();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomerBorrow)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnCancel.Location = new System.Drawing.Point(654, 564);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(215, 46);
            this.btnCancel.TabIndex = 30;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Lime;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(881, 108);
            this.panel1.TabIndex = 31;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 23.8F);
            this.label1.Location = new System.Drawing.Point(233, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(403, 46);
            this.label1.TabIndex = 32;
            this.label1.Text = "Customer Information";
            // 
            // dgvCustomerBorrow
            // 
            this.dgvCustomerBorrow.AllowUserToAddRows = false;
            this.dgvCustomerBorrow.AllowUserToDeleteRows = false;
            this.dgvCustomerBorrow.BackgroundColor = System.Drawing.Color.White;
            this.dgvCustomerBorrow.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCustomerBorrow.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvCustomerBorrow.Location = new System.Drawing.Point(13, 385);
            this.dgvCustomerBorrow.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvCustomerBorrow.MultiSelect = false;
            this.dgvCustomerBorrow.Name = "dgvCustomerBorrow";
            this.dgvCustomerBorrow.ReadOnly = true;
            this.dgvCustomerBorrow.RowHeadersWidth = 51;
            this.dgvCustomerBorrow.RowTemplate.Height = 24;
            this.dgvCustomerBorrow.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomerBorrow.Size = new System.Drawing.Size(861, 162);
            this.dgvCustomerBorrow.TabIndex = 32;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showBookDetailsToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(203, 28);
            // 
            // showBookDetailsToolStripMenuItem
            // 
            this.showBookDetailsToolStripMenuItem.Name = "showBookDetailsToolStripMenuItem";
            this.showBookDetailsToolStripMenuItem.Size = new System.Drawing.Size(202, 24);
            this.showBookDetailsToolStripMenuItem.Text = "Show Book Details";
            // 
            // customerInfoControl1
            // 
            this.customerInfoControl1.BackColor = System.Drawing.Color.White;
            this.customerInfoControl1.Location = new System.Drawing.Point(13, 114);
            this.customerInfoControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.customerInfoControl1.Name = "customerInfoControl1";
            this.customerInfoControl1.Size = new System.Drawing.Size(857, 265);
            this.customerInfoControl1.TabIndex = 34;
            // 
            // CustomerInfoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(881, 621);
            this.Controls.Add(this.customerInfoControl1);
            this.Controls.Add(this.dgvCustomerBorrow);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "CustomerInfoForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customer Info";
            this.Load += new System.EventHandler(this.CustomerInfoForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomerBorrow)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvCustomerBorrow;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem showBookDetailsToolStripMenuItem;
        private Controls.CustomerInfoControl customerInfoControl1;
    }
}