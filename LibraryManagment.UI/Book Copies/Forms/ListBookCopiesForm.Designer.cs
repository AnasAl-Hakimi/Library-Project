namespace LibraryManagment.UI.Book_Copies.Forms
{
    partial class ListBookCopiesForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.pbManageBookCopies = new System.Windows.Forms.PictureBox();
            this.lblTital = new System.Windows.Forms.Label();
            this.dgvListBookCopies = new System.Windows.Forms.DataGridView();
            this.cmsBookCopies = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.AddTSMI = new System.Windows.Forms.ToolStripMenuItem();
            this.EditTSMI = new System.Windows.Forms.ToolStripMenuItem();
            this.DeleteTSMI = new System.Windows.Forms.ToolStripMenuItem();
            this.ShowTSMI = new System.Windows.Forms.ToolStripMenuItem();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.lblRecords = new System.Windows.Forms.Label();
            this.pbAddBookCopy = new System.Windows.Forms.PictureBox();
            this.txtFilter = new System.Windows.Forms.TextBox();
            this.cbFilter = new System.Windows.Forms.ComboBox();
            this.lbFilterby = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbManageBookCopies)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListBookCopies)).BeginInit();
            this.cmsBookCopies.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbAddBookCopy)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(130)))));
            this.panel1.Controls.Add(this.pbManageBookCopies);
            this.panel1.Controls.Add(this.lblTital);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(743, 167);
            this.panel1.TabIndex = 32;
            // 
            // pbManageBookCopies
            // 
            this.pbManageBookCopies.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.pbManageBookCopies.Location = new System.Drawing.Point(268, 5);
            this.pbManageBookCopies.Margin = new System.Windows.Forms.Padding(4);
            this.pbManageBookCopies.Name = "pbManageBookCopies";
            this.pbManageBookCopies.Size = new System.Drawing.Size(216, 96);
            this.pbManageBookCopies.TabIndex = 2;
            this.pbManageBookCopies.TabStop = false;
            // 
            // lblTital
            // 
            this.lblTital.AutoSize = true;
            this.lblTital.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTital.ForeColor = System.Drawing.Color.Red;
            this.lblTital.Location = new System.Drawing.Point(188, 107);
            this.lblTital.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTital.Name = "lblTital";
            this.lblTital.Size = new System.Drawing.Size(377, 42);
            this.lblTital.TabIndex = 1;
            this.lblTital.Text = "Manage Book Copies";
            // 
            // dgvListBookCopies
            // 
            this.dgvListBookCopies.AllowUserToAddRows = false;
            this.dgvListBookCopies.BackgroundColor = System.Drawing.Color.White;
            this.dgvListBookCopies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListBookCopies.ContextMenuStrip = this.cmsBookCopies;
            this.dgvListBookCopies.Location = new System.Drawing.Point(16, 248);
            this.dgvListBookCopies.Margin = new System.Windows.Forms.Padding(4);
            this.dgvListBookCopies.Name = "dgvListBookCopies";
            this.dgvListBookCopies.ReadOnly = true;
            this.dgvListBookCopies.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvListBookCopies.Size = new System.Drawing.Size(714, 267);
            this.dgvListBookCopies.TabIndex = 33;
            this.dgvListBookCopies.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvListBookCopies_CellDoubleClick);
            // 
            // cmsBookCopies
            // 
            this.cmsBookCopies.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AddTSMI,
            this.EditTSMI,
            this.DeleteTSMI,
            this.ShowTSMI});
            this.cmsBookCopies.Name = "cmsBooks";
            this.cmsBookCopies.Size = new System.Drawing.Size(181, 130);
            // 
            // AddTSMI
            // 
            this.AddTSMI.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.AddTSMI.Name = "AddTSMI";
            this.AddTSMI.Size = new System.Drawing.Size(180, 26);
            this.AddTSMI.Text = "Add";
            this.AddTSMI.Click += new System.EventHandler(this.AddTSMI_Click);
            // 
            // EditTSMI
            // 
            this.EditTSMI.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.EditTSMI.Name = "EditTSMI";
            this.EditTSMI.Size = new System.Drawing.Size(180, 26);
            this.EditTSMI.Text = "Edit";
            this.EditTSMI.Click += new System.EventHandler(this.EditTSMI_Click);
            // 
            // DeleteTSMI
            // 
            this.DeleteTSMI.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.DeleteTSMI.Name = "DeleteTSMI";
            this.DeleteTSMI.Size = new System.Drawing.Size(180, 26);
            this.DeleteTSMI.Text = "Delete";
            this.DeleteTSMI.Click += new System.EventHandler(this.DeleteTSMI_Click);
            // 
            // ShowTSMI
            // 
            this.ShowTSMI.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.ShowTSMI.Name = "ShowTSMI";
            this.ShowTSMI.Size = new System.Drawing.Size(180, 26);
            this.ShowTSMI.Text = "Show";
            this.ShowTSMI.Click += new System.EventHandler(this.ShowTSMI_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Brown;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnCancel.Location = new System.Drawing.Point(569, 541);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(161, 37);
            this.btnCancel.TabIndex = 37;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.lblRecordsCount.Location = new System.Drawing.Point(111, 544);
            this.lblRecordsCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(34, 25);
            this.lblRecordsCount.TabIndex = 35;
            this.lblRecordsCount.Text = "??";
            // 
            // lblRecords
            // 
            this.lblRecords.AutoSize = true;
            this.lblRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this.lblRecords.Location = new System.Drawing.Point(18, 543);
            this.lblRecords.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRecords.Name = "lblRecords";
            this.lblRecords.Size = new System.Drawing.Size(99, 26);
            this.lblRecords.TabIndex = 34;
            this.lblRecords.Text = "Records:";
            // 
            // pbAddBookCopy
            // 
            this.pbAddBookCopy.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.pbAddBookCopy.Location = new System.Drawing.Point(650, 184);
            this.pbAddBookCopy.Margin = new System.Windows.Forms.Padding(4);
            this.pbAddBookCopy.Name = "pbAddBookCopy";
            this.pbAddBookCopy.Size = new System.Drawing.Size(80, 54);
            this.pbAddBookCopy.TabIndex = 36;
            this.pbAddBookCopy.TabStop = false;
            this.pbAddBookCopy.Click += new System.EventHandler(this.pbAddBookCopy_Click);
            // 
            // txtFilter
            // 
            this.txtFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilter.Location = new System.Drawing.Point(252, 210);
            this.txtFilter.Margin = new System.Windows.Forms.Padding(2);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.Size = new System.Drawing.Size(166, 24);
            this.txtFilter.TabIndex = 48;
            this.txtFilter.Visible = false;
            this.txtFilter.TextChanged += new System.EventHandler(this.txtFilter_TextChanged);
            this.txtFilter.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilter_KeyPress);
            // 
            // cbFilter
            // 
            this.cbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbFilter.FormattingEnabled = true;
            this.cbFilter.Items.AddRange(new object[] {
            "None",
            "Copy ID",
            "Book ID",
            "Barcode",
            "Title",
            "ISBN"});
            this.cbFilter.Location = new System.Drawing.Point(108, 209);
            this.cbFilter.Margin = new System.Windows.Forms.Padding(2);
            this.cbFilter.Name = "cbFilter";
            this.cbFilter.Size = new System.Drawing.Size(139, 26);
            this.cbFilter.TabIndex = 47;
            this.cbFilter.SelectedIndexChanged += new System.EventHandler(this.cbFilter_SelectedIndexChanged);
            // 
            // lbFilterby
            // 
            this.lbFilterby.AutoSize = true;
            this.lbFilterby.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this.lbFilterby.ForeColor = System.Drawing.Color.Black;
            this.lbFilterby.Location = new System.Drawing.Point(17, 207);
            this.lbFilterby.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbFilterby.Name = "lbFilterby";
            this.lbFilterby.Size = new System.Drawing.Size(95, 26);
            this.lbFilterby.TabIndex = 46;
            this.lbFilterby.Text = "Filter by:";
            // 
            // ListBookCopiesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(743, 602);
            this.Controls.Add(this.txtFilter);
            this.Controls.Add(this.cbFilter);
            this.Controls.Add(this.lbFilterby);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dgvListBookCopies);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.pbAddBookCopy);
            this.Controls.Add(this.lblRecordsCount);
            this.Controls.Add(this.lblRecords);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ListBookCopiesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "List Book Copies";
            this.Load += new System.EventHandler(this.frmListBookCopies_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbManageBookCopies)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListBookCopies)).EndInit();
            this.cmsBookCopies.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbAddBookCopy)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pbManageBookCopies;
        private System.Windows.Forms.Label lblTital;
        private System.Windows.Forms.DataGridView dgvListBookCopies;
        private System.Windows.Forms.ContextMenuStrip cmsBookCopies;
        private System.Windows.Forms.ToolStripMenuItem AddTSMI;
        private System.Windows.Forms.ToolStripMenuItem EditTSMI;
        private System.Windows.Forms.ToolStripMenuItem DeleteTSMI;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.PictureBox pbAddBookCopy;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Label lblRecords;
        private System.Windows.Forms.ToolStripMenuItem ShowTSMI;
        private System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.ComboBox cbFilter;
        private System.Windows.Forms.Label lbFilterby;
    }
}