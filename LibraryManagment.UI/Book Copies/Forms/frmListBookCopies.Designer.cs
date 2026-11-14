namespace LibraryManagment.UI.Book_Copies.Forms
{
    partial class frmListBookCopies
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
            this.dgvBookCopies = new System.Windows.Forms.DataGridView();
            this.cmsBookCopies = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.addToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.lblRecords = new System.Windows.Forms.Label();
            this.pbAddBook = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbManageBookCopies)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookCopies)).BeginInit();
            this.cmsBookCopies.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbAddBook)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.pbManageBookCopies);
            this.panel1.Controls.Add(this.lblTital);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(753, 167);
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
            // dgvBookCopies
            // 
            this.dgvBookCopies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBookCopies.ContextMenuStrip = this.cmsBookCopies;
            this.dgvBookCopies.Location = new System.Drawing.Point(16, 248);
            this.dgvBookCopies.Margin = new System.Windows.Forms.Padding(4);
            this.dgvBookCopies.Name = "dgvBookCopies";
            this.dgvBookCopies.Size = new System.Drawing.Size(714, 267);
            this.dgvBookCopies.TabIndex = 33;
            // 
            // cmsBookCopies
            // 
            this.cmsBookCopies.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addToolStripMenuItem,
            this.editToolStripMenuItem,
            this.deleteToolStripMenuItem});
            this.cmsBookCopies.Name = "cmsBooks";
            this.cmsBookCopies.Size = new System.Drawing.Size(108, 70);
            // 
            // addToolStripMenuItem
            // 
            this.addToolStripMenuItem.Name = "addToolStripMenuItem";
            this.addToolStripMenuItem.Size = new System.Drawing.Size(107, 22);
            this.addToolStripMenuItem.Text = "Show";
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(107, 22);
            this.editToolStripMenuItem.Text = "Edit";
            // 
            // deleteToolStripMenuItem
            // 
            this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            this.deleteToolStripMenuItem.Size = new System.Drawing.Size(107, 22);
            this.deleteToolStripMenuItem.Text = "Delete";
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Gray;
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
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsCount.Location = new System.Drawing.Point(126, 543);
            this.lblRecordsCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(37, 29);
            this.lblRecordsCount.TabIndex = 35;
            this.lblRecordsCount.Text = "??";
            // 
            // lblRecords
            // 
            this.lblRecords.AutoSize = true;
            this.lblRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecords.Location = new System.Drawing.Point(18, 543);
            this.lblRecords.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRecords.Name = "lblRecords";
            this.lblRecords.Size = new System.Drawing.Size(110, 29);
            this.lblRecords.TabIndex = 34;
            this.lblRecords.Text = "Records:";
            // 
            // pbAddBook
            // 
            this.pbAddBook.Location = new System.Drawing.Point(650, 184);
            this.pbAddBook.Margin = new System.Windows.Forms.Padding(4);
            this.pbAddBook.Name = "pbAddBook";
            this.pbAddBook.Size = new System.Drawing.Size(80, 54);
            this.pbAddBook.TabIndex = 36;
            this.pbAddBook.TabStop = false;
            // 
            // frmListBookCopies
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(753, 602);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dgvBookCopies);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.pbAddBook);
            this.Controls.Add(this.lblRecordsCount);
            this.Controls.Add(this.lblRecords);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmListBookCopies";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "List Book Copies";
            this.Load += new System.EventHandler(this.frmListBookCopies_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbManageBookCopies)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookCopies)).EndInit();
            this.cmsBookCopies.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbAddBook)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pbManageBookCopies;
        private System.Windows.Forms.Label lblTital;
        private System.Windows.Forms.DataGridView dgvBookCopies;
        private System.Windows.Forms.ContextMenuStrip cmsBookCopies;
        private System.Windows.Forms.ToolStripMenuItem addToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.PictureBox pbAddBook;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Label lblRecords;
    }
}