namespace LibraryManagment.UI.Fines.Forms
{
    partial class FineEditorForm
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.pnlInput = new System.Windows.Forms.Panel();
            this.lblTitleSelectCustomer = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.btnSelectLoan = new System.Windows.Forms.Button();
            this.lblLoanInfo = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpFineDate = new System.Windows.Forms.DateTimePicker();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbIsPaid = new System.Windows.Forms.CheckBox();
            this.dtpPayDate = new System.Windows.Forms.DateTimePicker();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.lblPayDateTitle = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHeader.Controls.Add(this.btnClose);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1000, 67);
            this.pnlHeader.TabIndex = 11;
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(898, 9);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(89, 50);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 28.25F);
            this.lblTitle.Location = new System.Drawing.Point(30, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(203, 44);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Fine Editor";
            // 
            // pnlContent
            // 
            this.pnlContent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlContent.Controls.Add(this.btnSave);
            this.pnlContent.Controls.Add(this.pnlInput);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1000, 600);
            this.pnlContent.TabIndex = 12;
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(757, 526);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(230, 61);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "Confirm";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // pnlInput
            // 
            this.pnlInput.Controls.Add(this.lblPayDateTitle);
            this.pnlInput.Controls.Add(this.dtpPayDate);
            this.pnlInput.Controls.Add(this.cbIsPaid);
            this.pnlInput.Controls.Add(this.label2);
            this.pnlInput.Controls.Add(this.cmbStatus);
            this.pnlInput.Controls.Add(this.txtReason);
            this.pnlInput.Controls.Add(this.label1);
            this.pnlInput.Controls.Add(this.lblTitleSelectCustomer);
            this.pnlInput.Controls.Add(this.txtAmount);
            this.pnlInput.Controls.Add(this.btnSelectLoan);
            this.pnlInput.Controls.Add(this.lblLoanInfo);
            this.pnlInput.Controls.Add(this.label3);
            this.pnlInput.Controls.Add(this.label4);
            this.pnlInput.Controls.Add(this.dtpFineDate);
            this.pnlInput.Location = new System.Drawing.Point(11, 93);
            this.pnlInput.Name = "pnlInput";
            this.pnlInput.Size = new System.Drawing.Size(976, 427);
            this.pnlInput.TabIndex = 17;
            // 
            // lblTitleSelectCustomer
            // 
            this.lblTitleSelectCustomer.AutoSize = true;
            this.lblTitleSelectCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleSelectCustomer.Location = new System.Drawing.Point(22, 15);
            this.lblTitleSelectCustomer.Name = "lblTitleSelectCustomer";
            this.lblTitleSelectCustomer.Size = new System.Drawing.Size(152, 29);
            this.lblTitleSelectCustomer.TabIndex = 2;
            this.lblTitleSelectCustomer.Text = "Select Loan :";
            // 
            // txtAmount
            // 
            this.txtAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount.Location = new System.Drawing.Point(193, 221);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(197, 31);
            this.txtAmount.TabIndex = 16;
            this.txtAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmount_KeyPress);
            this.txtAmount.Validating += new System.ComponentModel.CancelEventHandler(this.txtAmount_Validating);
            // 
            // btnSelectLoan
            // 
            this.btnSelectLoan.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelectLoan.Location = new System.Drawing.Point(193, 10);
            this.btnSelectLoan.Name = "btnSelectLoan";
            this.btnSelectLoan.Size = new System.Drawing.Size(197, 45);
            this.btnSelectLoan.TabIndex = 4;
            this.btnSelectLoan.Text = "Select";
            this.btnSelectLoan.UseVisualStyleBackColor = true;
            this.btnSelectLoan.Click += new System.EventHandler(this.btnSelectLoan_Click);
            // 
            // lblLoanInfo
            // 
            this.lblLoanInfo.AutoSize = true;
            this.lblLoanInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblLoanInfo.Location = new System.Drawing.Point(190, 58);
            this.lblLoanInfo.Name = "lblLoanInfo";
            this.lblLoanInfo.Size = new System.Drawing.Size(68, 17);
            this.lblLoanInfo.TabIndex = 11;
            this.lblLoanInfo.Text = "Loan-Info";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(442, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(129, 29);
            this.label3.TabIndex = 7;
            this.label3.Text = "Fine Date :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(22, 219);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(106, 29);
            this.label4.TabIndex = 8;
            this.label4.Text = "Amount :";
            // 
            // dtpFineDate
            // 
            this.dtpFineDate.AllowDrop = true;
            this.dtpFineDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFineDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFineDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFineDate.Location = new System.Drawing.Point(577, 15);
            this.dtpFineDate.Name = "dtpFineDate";
            this.dtpFineDate.Size = new System.Drawing.Size(270, 26);
            this.dtpFineDate.TabIndex = 13;
            // 
            // txtReason
            // 
            this.txtReason.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReason.Location = new System.Drawing.Point(193, 311);
            this.txtReason.Multiline = true;
            this.txtReason.Name = "txtReason";
            this.txtReason.Size = new System.Drawing.Size(529, 103);
            this.txtReason.TabIndex = 18;
            this.txtReason.Validating += new System.ComponentModel.CancelEventHandler(this.txtReason_Validating);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(22, 311);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 29);
            this.label1.TabIndex = 17;
            this.label1.Text = "Reason :";
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(193, 121);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(197, 28);
            this.cmbStatus.TabIndex = 19;
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(22, 120);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(139, 29);
            this.label2.TabIndex = 20;
            this.label2.Text = "FineStatus :";
            // 
            // cbIsPaid
            // 
            this.cbIsPaid.AutoSize = true;
            this.cbIsPaid.Font = new System.Drawing.Font("Microsoft Sans Serif", 18.25F);
            this.cbIsPaid.Location = new System.Drawing.Point(447, 215);
            this.cbIsPaid.Name = "cbIsPaid";
            this.cbIsPaid.Size = new System.Drawing.Size(109, 33);
            this.cbIsPaid.TabIndex = 22;
            this.cbIsPaid.Text = "Is Paid";
            this.cbIsPaid.UseVisualStyleBackColor = true;
            this.cbIsPaid.CheckedChanged += new System.EventHandler(this.cbIsPaid_CheckedChanged);
            // 
            // dtpPayDate
            // 
            this.dtpPayDate.AllowDrop = true;
            this.dtpPayDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpPayDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpPayDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPayDate.Location = new System.Drawing.Point(577, 221);
            this.dtpPayDate.Name = "dtpPayDate";
            this.dtpPayDate.Size = new System.Drawing.Size(270, 26);
            this.dtpPayDate.TabIndex = 23;
            this.dtpPayDate.Visible = false;
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // lblPayDateTitle
            // 
            this.lblPayDateTitle.AutoSize = true;
            this.lblPayDateTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.lblPayDateTitle.Location = new System.Drawing.Point(573, 198);
            this.lblPayDateTitle.Name = "lblPayDateTitle";
            this.lblPayDateTitle.Size = new System.Drawing.Size(88, 20);
            this.lblPayDateTitle.TabIndex = 3;
            this.lblPayDateTitle.Text = "Pay Date :";
            this.lblPayDateTitle.Visible = false;
            // 
            // FineEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlContent);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FineEditorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FineEditorForm";
            this.Load += new System.EventHandler(this.FineEditorForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlInput.ResumeLayout(false);
            this.pnlInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel pnlInput;
        private System.Windows.Forms.Label lblTitleSelectCustomer;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Button btnSelectLoan;
        private System.Windows.Forms.Label lblLoanInfo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpFineDate;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox cbIsPaid;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.DateTimePicker dtpPayDate;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.Label lblPayDateTitle;
    }
}