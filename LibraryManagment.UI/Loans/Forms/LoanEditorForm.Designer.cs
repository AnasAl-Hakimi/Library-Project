namespace LibraryManagment.UI.Loans.Forms
{
    partial class LoanEditorForm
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
            this.btnClose = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitleSelectCustomer = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSelectCustomer = new System.Windows.Forms.Button();
            this.btnSelectBookCopy = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlInput = new System.Windows.Forms.Panel();
            this.lblBookInfo = new System.Windows.Forms.Label();
            this.txtLoanFee = new System.Windows.Forms.TextBox();
            this.lblCustomerInfo = new System.Windows.Forms.Label();
            this.dtpDueDate = new System.Windows.Forms.DateTimePicker();
            this.dtpBorrowDate = new System.Windows.Forms.DateTimePicker();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.loanSummeryControl = new LibraryManagment.UI.Loans.Controls.LoanSummeryControl();
            this.btnSave = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.panel1.SuspendLayout();
            this.pnlInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(1197, 11);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(119, 62);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 28.25F);
            this.lblTitle.Location = new System.Drawing.Point(40, 11);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(270, 55);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Loan Editor";
            // 
            // pnlHeader
            // 
            this.pnlHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHeader.Controls.Add(this.btnClose);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1333, 82);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblTitleSelectCustomer
            // 
            this.lblTitleSelectCustomer.AutoSize = true;
            this.lblTitleSelectCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleSelectCustomer.Location = new System.Drawing.Point(29, 18);
            this.lblTitleSelectCustomer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitleSelectCustomer.Name = "lblTitleSelectCustomer";
            this.lblTitleSelectCustomer.Size = new System.Drawing.Size(248, 36);
            this.lblTitleSelectCustomer.TabIndex = 2;
            this.lblTitleSelectCustomer.Text = "Select Customer :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(29, 165);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(268, 36);
            this.label1.TabIndex = 3;
            this.label1.Text = "Select Book Copy :";
            // 
            // btnSelectCustomer
            // 
            this.btnSelectCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelectCustomer.Location = new System.Drawing.Point(351, 12);
            this.btnSelectCustomer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSelectCustomer.Name = "btnSelectCustomer";
            this.btnSelectCustomer.Size = new System.Drawing.Size(263, 55);
            this.btnSelectCustomer.TabIndex = 4;
            this.btnSelectCustomer.Text = "Select";
            this.btnSelectCustomer.UseVisualStyleBackColor = true;
            this.btnSelectCustomer.Click += new System.EventHandler(this.btnSelectCustomer_Click);
            // 
            // btnSelectBookCopy
            // 
            this.btnSelectBookCopy.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelectBookCopy.Location = new System.Drawing.Point(351, 159);
            this.btnSelectBookCopy.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSelectBookCopy.Name = "btnSelectBookCopy";
            this.btnSelectBookCopy.Size = new System.Drawing.Size(263, 55);
            this.btnSelectBookCopy.TabIndex = 5;
            this.btnSelectBookCopy.Text = "Select";
            this.btnSelectBookCopy.UseVisualStyleBackColor = true;
            this.btnSelectBookCopy.Click += new System.EventHandler(this.btnSelectBookCopy_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(656, 114);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(154, 36);
            this.label2.TabIndex = 6;
            this.label2.Text = "Due Date :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(656, 18);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(196, 36);
            this.label3.TabIndex = 7;
            this.label3.Text = "Borrow Date :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(656, 207);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(156, 36);
            this.label4.TabIndex = 8;
            this.label4.Text = "Loan Fee :";
            // 
            // pnlContent
            // 
            this.pnlContent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlContent.Controls.Add(this.panel1);
            this.pnlContent.Controls.Add(this.btnSave);
            this.pnlContent.Controls.Add(this.pnlInput);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 0);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1333, 738);
            this.pnlContent.TabIndex = 10;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.loanSummeryControl);
            this.panel1.Location = new System.Drawing.Point(15, 383);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1301, 257);
            this.panel1.TabIndex = 15;
            // 
            // pnlInput
            // 
            this.pnlInput.Controls.Add(this.lblTitleSelectCustomer);
            this.pnlInput.Controls.Add(this.label1);
            this.pnlInput.Controls.Add(this.btnSelectBookCopy);
            this.pnlInput.Controls.Add(this.lblBookInfo);
            this.pnlInput.Controls.Add(this.txtLoanFee);
            this.pnlInput.Controls.Add(this.btnSelectCustomer);
            this.pnlInput.Controls.Add(this.lblCustomerInfo);
            this.pnlInput.Controls.Add(this.label3);
            this.pnlInput.Controls.Add(this.label2);
            this.pnlInput.Controls.Add(this.label4);
            this.pnlInput.Controls.Add(this.dtpDueDate);
            this.pnlInput.Controls.Add(this.dtpBorrowDate);
            this.pnlInput.Location = new System.Drawing.Point(15, 114);
            this.pnlInput.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlInput.Name = "pnlInput";
            this.pnlInput.Size = new System.Drawing.Size(1301, 261);
            this.pnlInput.TabIndex = 17;
            // 
            // lblBookInfo
            // 
            this.lblBookInfo.AutoSize = true;
            this.lblBookInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblBookInfo.Location = new System.Drawing.Point(347, 217);
            this.lblBookInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBookInfo.Name = "lblBookInfo";
            this.lblBookInfo.Size = new System.Drawing.Size(80, 20);
            this.lblBookInfo.TabIndex = 12;
            this.lblBookInfo.Text = "Book-Info";
            // 
            // txtLoanFee
            // 
            this.txtLoanFee.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLoanFee.Location = new System.Drawing.Point(897, 204);
            this.txtLoanFee.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtLoanFee.Name = "txtLoanFee";
            this.txtLoanFee.Size = new System.Drawing.Size(355, 37);
            this.txtLoanFee.TabIndex = 16;
            this.txtLoanFee.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtLoanFee_KeyPress);
            this.txtLoanFee.Validating += new System.ComponentModel.CancelEventHandler(this.txtLoanFee_Validating);
            // 
            // lblCustomerInfo
            // 
            this.lblCustomerInfo.AutoSize = true;
            this.lblCustomerInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblCustomerInfo.Location = new System.Drawing.Point(347, 71);
            this.lblCustomerInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCustomerInfo.Name = "lblCustomerInfo";
            this.lblCustomerInfo.Size = new System.Drawing.Size(115, 20);
            this.lblCustomerInfo.TabIndex = 11;
            this.lblCustomerInfo.Text = "Customer-Info";
            // 
            // dtpDueDate
            // 
            this.dtpDueDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDueDate.Cursor = System.Windows.Forms.Cursors.Default;
            this.dtpDueDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDueDate.Location = new System.Drawing.Point(897, 118);
            this.dtpDueDate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpDueDate.Name = "dtpDueDate";
            this.dtpDueDate.Size = new System.Drawing.Size(359, 30);
            this.dtpDueDate.TabIndex = 14;
            this.dtpDueDate.Validating += new System.ComponentModel.CancelEventHandler(this.dtpDueDate_Validating);
            // 
            // dtpBorrowDate
            // 
            this.dtpBorrowDate.AllowDrop = true;
            this.dtpBorrowDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpBorrowDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpBorrowDate.Location = new System.Drawing.Point(897, 22);
            this.dtpBorrowDate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpBorrowDate.Name = "dtpBorrowDate";
            this.dtpBorrowDate.Size = new System.Drawing.Size(359, 30);
            this.dtpBorrowDate.TabIndex = 13;
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // loanSummeryControl
            // 
            this.loanSummeryControl.LoanData = null;
            this.loanSummeryControl.Location = new System.Drawing.Point(-1, -1);
            this.loanSummeryControl.Margin = new System.Windows.Forms.Padding(5);
            this.loanSummeryControl.Name = "loanSummeryControl";
            this.loanSummeryControl.Size = new System.Drawing.Size(1301, 257);
            this.loanSummeryControl.TabIndex = 0;
            this.loanSummeryControl.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(1009, 647);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(307, 75);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "Confirm";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // LoanEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.ClientSize = new System.Drawing.Size(1333, 738);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlContent);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "LoanEditorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LoanEditor";
            this.Load += new System.EventHandler(this.LoanEditorForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.pnlInput.ResumeLayout(false);
            this.pnlInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitleSelectCustomer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSelectCustomer;
        private System.Windows.Forms.Button btnSelectBookCopy;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblCustomerInfo;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DateTimePicker dtpDueDate;
        private System.Windows.Forms.DateTimePicker dtpBorrowDate;
        private System.Windows.Forms.Label lblBookInfo;
        private System.Windows.Forms.TextBox txtLoanFee;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private Controls.LoanSummeryControl loanSummeryControl;
        private System.Windows.Forms.Panel pnlInput;
        private System.Windows.Forms.Button btnSave;
    }
}