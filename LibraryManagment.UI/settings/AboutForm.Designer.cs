
namespace LibraryManagment.UI.settings
{
    partial class AboutForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.Panel pnlSeparator;
        private System.Windows.Forms.Panel pnlDevelopers;

        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblVersionTitle;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblReleaseTitle;
        private System.Windows.Forms.Label lblReleaseDate;
        private System.Windows.Forms.Label lblDescriptionTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblDevelopersTitle;
        private System.Windows.Forms.Label lblDeveloper1;
        private System.Windows.Forms.Label lblDeveloper2;
        private System.Windows.Forms.Label lblDeveloper3;
        private System.Windows.Forms.Label lblDeveloper4;
        private System.Windows.Forms.Label lblDeveloper5;
        private System.Windows.Forms.Label lblCopyright;

        private System.Windows.Forms.Button btnOK;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlSeparator = new System.Windows.Forms.Panel();
            this.pnlDevelopers = new System.Windows.Forms.Panel();
            this.lblDevelopersTitle = new System.Windows.Forms.Label();
            this.lblDeveloper1 = new System.Windows.Forms.Label();
            this.lblDeveloper2 = new System.Windows.Forms.Label();
            this.lblDeveloper3 = new System.Windows.Forms.Label();
            this.lblDeveloper4 = new System.Windows.Forms.Label();
            this.lblDeveloper5 = new System.Windows.Forms.Label();
            this.lblVersionTitle = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblReleaseTitle = new System.Windows.Forms.Label();
            this.lblReleaseDate = new System.Windows.Forms.Label();
            this.lblDescriptionTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblCopyright = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            this.pnlDevelopers.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(240)))), ((int)(((byte)(255)))));
            this.pnlHeader.Controls.Add(this.pnlLogo);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(850, 85);
            this.pnlHeader.TabIndex = 0;
            // 
            // pnlLogo
            // 
            this.pnlLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(90)))), ((int)(((byte)(160)))));
            this.pnlLogo.Controls.Add(this.lblLogo);
            this.pnlLogo.Location = new System.Drawing.Point(30, 15);
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Size = new System.Drawing.Size(55, 55);
            this.pnlLogo.TabIndex = 0;
            // 
            // lblLogo
            // 
            this.lblLogo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(0, 0);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(55, 55);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "LMS";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(55)))), ((int)(((byte)(100)))));
            this.lblTitle.Location = new System.Drawing.Point(105, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(700, 35);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "About Library Management System";
            // 
            // pnlSeparator
            // 
            this.pnlSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(240)))));
            this.pnlSeparator.Location = new System.Drawing.Point(40, 275);
            this.pnlSeparator.Name = "pnlSeparator";
            this.pnlSeparator.Size = new System.Drawing.Size(770, 2);
            this.pnlSeparator.TabIndex = 7;
            // 
            // pnlDevelopers
            // 
            this.pnlDevelopers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(247)))), ((int)(((byte)(253)))));
            this.pnlDevelopers.Controls.Add(this.lblDevelopersTitle);
            this.pnlDevelopers.Controls.Add(this.lblDeveloper1);
            this.pnlDevelopers.Controls.Add(this.lblDeveloper2);
            this.pnlDevelopers.Controls.Add(this.lblDeveloper3);
            this.pnlDevelopers.Controls.Add(this.lblDeveloper4);
            this.pnlDevelopers.Controls.Add(this.lblDeveloper5);
            this.pnlDevelopers.Location = new System.Drawing.Point(40, 300);
            this.pnlDevelopers.Name = "pnlDevelopers";
            this.pnlDevelopers.Size = new System.Drawing.Size(770, 215);
            this.pnlDevelopers.TabIndex = 8;
            // 
            // lblDevelopersTitle
            // 
            this.lblDevelopersTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblDevelopersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(90)))), ((int)(((byte)(160)))));
            this.lblDevelopersTitle.Location = new System.Drawing.Point(20, 12);
            this.lblDevelopersTitle.Name = "lblDevelopersTitle";
            this.lblDevelopersTitle.Size = new System.Drawing.Size(400, 35);
            this.lblDevelopersTitle.TabIndex = 0;
            this.lblDevelopersTitle.Text = "Developed By";
            // 
            // lblDeveloper1
            // 
            this.lblDeveloper1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDeveloper1.Location = new System.Drawing.Point(35, 60);
            this.lblDeveloper1.Name = "lblDeveloper1";
            this.lblDeveloper1.Size = new System.Drawing.Size(320, 25);
            this.lblDeveloper1.TabIndex = 1;
            this.lblDeveloper1.Text = "01.  Omar Sami";
            // 
            // lblDeveloper2
            // 
            this.lblDeveloper2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDeveloper2.Location = new System.Drawing.Point(35, 92);
            this.lblDeveloper2.Name = "lblDeveloper2";
            this.lblDeveloper2.Size = new System.Drawing.Size(320, 25);
            this.lblDeveloper2.TabIndex = 2;
            this.lblDeveloper2.Text = "02.  Miyad Ayad";
            // 
            // lblDeveloper3
            // 
            this.lblDeveloper3.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDeveloper3.Location = new System.Drawing.Point(400, 60);
            this.lblDeveloper3.Name = "lblDeveloper3";
            this.lblDeveloper3.Size = new System.Drawing.Size(320, 25);
            this.lblDeveloper3.TabIndex = 3;
            this.lblDeveloper3.Text = "03.  Amar Samir";
            // 
            // lblDeveloper4
            // 
            this.lblDeveloper4.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDeveloper4.Location = new System.Drawing.Point(400, 92);
            this.lblDeveloper4.Name = "lblDeveloper4";
            this.lblDeveloper4.Size = new System.Drawing.Size(301, 25);
            this.lblDeveloper4.TabIndex = 4;
            this.lblDeveloper4.Text = "04.  Anas Mofed";
            // 
            // lblDeveloper5
            // 
            this.lblDeveloper5.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDeveloper5.Location = new System.Drawing.Point(35, 135);
            this.lblDeveloper5.Name = "lblDeveloper5";
            this.lblDeveloper5.Size = new System.Drawing.Size(320, 25);
            this.lblDeveloper5.TabIndex = 5;
            this.lblDeveloper5.Text = "05.  Mostafa Jamal";
            // 
            // lblVersionTitle
            // 
            this.lblVersionTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblVersionTitle.Location = new System.Drawing.Point(65, 115);
            this.lblVersionTitle.Name = "lblVersionTitle";
            this.lblVersionTitle.Size = new System.Drawing.Size(140, 30);
            this.lblVersionTitle.TabIndex = 1;
            this.lblVersionTitle.Text = "Version:";
            // 
            // lblVersion
            // 
            this.lblVersion.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblVersion.Location = new System.Drawing.Point(210, 115);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(250, 30);
            this.lblVersion.TabIndex = 2;
            this.lblVersion.Text = "1.0.0";
            // 
            // lblReleaseTitle
            // 
            this.lblReleaseTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblReleaseTitle.Location = new System.Drawing.Point(65, 155);
            this.lblReleaseTitle.Name = "lblReleaseTitle";
            this.lblReleaseTitle.Size = new System.Drawing.Size(140, 30);
            this.lblReleaseTitle.TabIndex = 3;
            this.lblReleaseTitle.Text = "Release Date:";
            // 
            // lblReleaseDate
            // 
            this.lblReleaseDate.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblReleaseDate.Location = new System.Drawing.Point(210, 155);
            this.lblReleaseDate.Name = "lblReleaseDate";
            this.lblReleaseDate.Size = new System.Drawing.Size(300, 30);
            this.lblReleaseDate.TabIndex = 4;
            this.lblReleaseDate.Text = "November 2026";
            // 
            // lblDescriptionTitle
            // 
            this.lblDescriptionTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDescriptionTitle.Location = new System.Drawing.Point(65, 195);
            this.lblDescriptionTitle.Name = "lblDescriptionTitle";
            this.lblDescriptionTitle.Size = new System.Drawing.Size(140, 30);
            this.lblDescriptionTitle.TabIndex = 5;
            this.lblDescriptionTitle.Text = "Description:";
            // 
            // lblDescription
            // 
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblDescription.Location = new System.Drawing.Point(210, 195);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(570, 65);
            this.lblDescription.TabIndex = 6;
            this.lblDescription.Text = "Library Management System is designed to manage books,\r\nmembers and borrowing ope" +
    "rations easily and efficiently.";
            // 
            // lblCopyright
            // 
            this.lblCopyright.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblCopyright.ForeColor = System.Drawing.Color.Gray;
            this.lblCopyright.Location = new System.Drawing.Point(40, 550);
            this.lblCopyright.Name = "lblCopyright";
            this.lblCopyright.Size = new System.Drawing.Size(550, 30);
            this.lblCopyright.TabIndex = 9;
            this.lblCopyright.Text = "© 2026 Library Management System. All Rights Reserved.";
            // 
            // btnOK
            // 
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(90)))), ((int)(((byte)(160)))));
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOK.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Location = new System.Drawing.Point(690, 540);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(120, 40);
            this.btnOK.TabIndex = 10;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // AboutForm
            // 
            this.AcceptButton = this.btnOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(850, 620);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblVersionTitle);
            this.Controls.Add(this.lblVersion);
            this.Controls.Add(this.lblReleaseTitle);
            this.Controls.Add(this.lblReleaseDate);
            this.Controls.Add(this.lblDescriptionTitle);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.pnlSeparator);
            this.Controls.Add(this.pnlDevelopers);
            this.Controls.Add(this.lblCopyright);
            this.Controls.Add(this.btnOK);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AboutForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "About Library Management System";
            this.pnlHeader.ResumeLayout(false);
            this.pnlLogo.ResumeLayout(false);
            this.pnlDevelopers.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
    }
}
