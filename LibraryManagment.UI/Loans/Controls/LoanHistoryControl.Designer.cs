namespace LibraryManagment.UI.Customers.Controls
{
    partial class LoanHistoryControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gbLoanHistory = new System.Windows.Forms.GroupBox();
            this.lblRecords = new System.Windows.Forms.Label();
            this.dgvLoansHistory = new System.Windows.Forms.DataGridView();
            this.gbLoanHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoansHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // gbLoanHistory
            // 
            this.gbLoanHistory.Controls.Add(this.lblRecords);
            this.gbLoanHistory.Controls.Add(this.dgvLoansHistory);
            this.gbLoanHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.8F);
            this.gbLoanHistory.Location = new System.Drawing.Point(3, 3);
            this.gbLoanHistory.Name = "gbLoanHistory";
            this.gbLoanHistory.Size = new System.Drawing.Size(1061, 264);
            this.gbLoanHistory.TabIndex = 0;
            this.gbLoanHistory.TabStop = false;
            this.gbLoanHistory.Text = "Loans History";
            // 
            // lblRecords
            // 
            this.lblRecords.AutoSize = true;
            this.lblRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecords.Location = new System.Drawing.Point(28, 233);
            this.lblRecords.Name = "lblRecords";
            this.lblRecords.Size = new System.Drawing.Size(39, 20);
            this.lblRecords.TabIndex = 38;
            this.lblRecords.Text = "???";
            // 
            // dgvLoansHistory
            // 
            this.dgvLoansHistory.AllowUserToAddRows = false;
            this.dgvLoansHistory.AllowUserToDeleteRows = false;
            this.dgvLoansHistory.BackgroundColor = System.Drawing.Color.White;
            this.dgvLoansHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLoansHistory.Location = new System.Drawing.Point(17, 34);
            this.dgvLoansHistory.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvLoansHistory.MultiSelect = false;
            this.dgvLoansHistory.Name = "dgvLoansHistory";
            this.dgvLoansHistory.ReadOnly = true;
            this.dgvLoansHistory.RowHeadersWidth = 51;
            this.dgvLoansHistory.RowTemplate.Height = 24;
            this.dgvLoansHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoansHistory.Size = new System.Drawing.Size(1038, 188);
            this.dgvLoansHistory.TabIndex = 36;
            // 
            // usLoanHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.gbLoanHistory);
            this.Name = "usLoanHistory";
            this.Size = new System.Drawing.Size(1067, 278);
            this.gbLoanHistory.ResumeLayout(false);
            this.gbLoanHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoansHistory)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbLoanHistory;
        private System.Windows.Forms.Label lblRecords;
        private System.Windows.Forms.DataGridView dgvLoansHistory;
    }
}
