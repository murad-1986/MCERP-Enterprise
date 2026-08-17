namespace MCERP.Forms.Security
{
    partial class frmLogin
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
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubTitle = new Label();
            pnlBody = new Panel();
            pnlLogin = new Panel();
            pnlLogo = new Panel();
            picLogo = new PictureBox();
            lblCompany = new Label();
            lblUser = new Label();
            txtUserName = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkRemember = new CheckBox();
            chkShowPassword = new CheckBox();
            btnLogin = new Button();
            btnCancel = new Button();
            btnSettings = new Button();
            btnAbout = new Button();
            lblMessage = new Label();
            pnlFooter = new Panel();
            lblDatabase = new Label();
            lblDate = new Label();
            lblVersion = new Label();
            lblServer = new Label();
            lblTime = new Label();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlLogin.SuspendLayout();
            pnlLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblSubTitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1143, 70);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(0, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(585, 35);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "MCERP Enterprise Management System";
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Arial", 12.8F, FontStyle.Bold);
            lblSubTitle.Location = new Point(709, 28);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(282, 26);
            lblSubTitle.TabIndex = 1;
            lblSubTitle.Text = "Military Camp ERP System";
            // 
            // pnlBody
            // 
            pnlBody.Controls.Add(pnlFooter);
            pnlBody.Controls.Add(pnlLogo);
            pnlBody.Controls.Add(pnlLogin);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 70);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(1143, 707);
            pnlBody.TabIndex = 1;
            // 
            // pnlLogin
            // 
            pnlLogin.Controls.Add(lblMessage);
            pnlLogin.Controls.Add(btnAbout);
            pnlLogin.Controls.Add(btnSettings);
            pnlLogin.Controls.Add(btnCancel);
            pnlLogin.Controls.Add(btnLogin);
            pnlLogin.Controls.Add(chkShowPassword);
            pnlLogin.Controls.Add(chkRemember);
            pnlLogin.Controls.Add(txtPassword);
            pnlLogin.Controls.Add(lblPassword);
            pnlLogin.Controls.Add(txtUserName);
            pnlLogin.Controls.Add(lblUser);
            pnlLogin.Dock = DockStyle.Left;
            pnlLogin.Location = new Point(0, 0);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(420, 707);
            pnlLogin.TabIndex = 0;
            // 
            // pnlLogo
            // 
            pnlLogo.Controls.Add(lblCompany);
            pnlLogo.Controls.Add(picLogo);
            pnlLogo.Dock = DockStyle.Right;
            pnlLogo.Location = new Point(823, 0);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(320, 707);
            pnlLogo.TabIndex = 1;
            // 
            // picLogo
            // 
            picLogo.Location = new Point(48, 3);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(220, 220);
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // lblCompany
            // 
            lblCompany.AutoSize = true;
            lblCompany.Location = new Point(74, 244);
            lblCompany.Name = "lblCompany";
            lblCompany.Size = new Size(209, 46);
            lblCompany.TabIndex = 1;
            lblCompany.Text = "MCERP Enterprise \r\nMilitary Camp ERP System";
            lblCompany.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Location = new Point(296, 55);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(112, 23);
            lblUser.TabIndex = 0;
            lblUser.Text = "اسم المستخدم";
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(30, 52);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(260, 30);
            txtUserName.TabIndex = 1;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(307, 124);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(91, 23);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "كلمة المرور";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(30, 121);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(260, 30);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // chkRemember
            // 
            chkRemember.AutoSize = true;
            chkRemember.Location = new Point(228, 196);
            chkRemember.Name = "chkRemember";
            chkRemember.Size = new Size(170, 27);
            chkRemember.TabIndex = 4;
            chkRemember.Text = "تذكر اسم المستخدم";
            chkRemember.UseVisualStyleBackColor = true;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new Point(54, 196);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(156, 27);
            chkShowPassword.TabIndex = 5;
            chkShowPassword.Text = "إظهار كلمة المرور";
            chkShowPassword.UseVisualStyleBackColor = true;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(304, 261);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(94, 29);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "دخول";
            btnLogin.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(186, 261);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "الغاء";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnSettings
            // 
            btnSettings.Location = new Point(263, 343);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(135, 29);
            btnSettings.TabIndex = 8;
            btnSettings.Text = "إعدادات الاتصال";
            btnSettings.UseVisualStyleBackColor = true;
            // 
            // btnAbout
            // 
            btnAbout.Location = new Point(91, 343);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(145, 29);
            btnAbout.TabIndex = 9;
            btnAbout.Text = "حول النظام";
            btnAbout.UseVisualStyleBackColor = true;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.BackColor = Color.Gainsboro;
            lblMessage.ForeColor = Color.DarkRed;
            lblMessage.Location = new Point(360, 495);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(38, 23);
            lblMessage.TabIndex = 10;
            lblMessage.Text = "خطأ";
            lblMessage.TextAlign = ContentAlignment.BottomCenter;
            // 
            // pnlFooter
            // 
            pnlFooter.Controls.Add(lblTime);
            pnlFooter.Controls.Add(lblServer);
            pnlFooter.Controls.Add(lblVersion);
            pnlFooter.Controls.Add(lblDate);
            pnlFooter.Controls.Add(lblDatabase);
            pnlFooter.Location = new Point(0, 659);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(1140, 45);
            pnlFooter.TabIndex = 2;
            // 
            // lblDatabase
            // 
            lblDatabase.AutoSize = true;
            lblDatabase.Location = new Point(1036, 11);
            lblDatabase.Name = "lblDatabase";
            lblDatabase.Size = new Size(55, 23);
            lblDatabase.TabIndex = 0;
            lblDatabase.Text = "label1";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(460, 11);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(55, 23);
            lblDate.TabIndex = 1;
            lblDate.Text = "label1";
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Location = new Point(668, 11);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(55, 23);
            lblVersion.TabIndex = 2;
            lblVersion.Text = "label1";
            // 
            // lblServer
            // 
            lblServer.AutoSize = true;
            lblServer.Location = new Point(845, 11);
            lblServer.Name = "lblServer";
            lblServer.Size = new Size(55, 23);
            lblServer.TabIndex = 3;
            lblServer.Text = "label1";
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Location = new Point(140, 11);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(55, 23);
            lblTime.TabIndex = 4;
            lblTime.Text = "label1";
            lblTime.Click += lblTime_Click;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1143, 777);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmLogin";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "تسجيل الدخول - MCERP";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            pnlLogo.ResumeLayout(false);
            pnlLogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblSubTitle;
        private Label lblTitle;
        private Panel pnlBody;
        private Panel pnlLogin;
        private Panel pnlLogo;
        private PictureBox picLogo;
        private Label lblCompany;
        private TextBox txtUserName;
        private Label lblUser;
        private CheckBox chkRemember;
        private TextBox txtPassword;
        private Label lblPassword;
        private Button btnAbout;
        private Button btnSettings;
        private Button btnCancel;
        private Button btnLogin;
        private CheckBox chkShowPassword;
        private Label lblMessage;
        private Panel pnlFooter;
        private Label lblServer;
        private Label lblVersion;
        private Label lblDate;
        private Label lblDatabase;
        private Label lblTime;
    }
}