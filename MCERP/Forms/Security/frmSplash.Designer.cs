namespace MCERP.Forms.Security
{
    partial class frmSplash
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
            picLogo = new PictureBox();
            lblLoading = new Label();
            progressBar1 = new ProgressBar();
            lblPercent = new Label();
            grpConnection = new GroupBox();
            lblDatabaseTitle = new Label();
            lblServerTitle = new Label();
            lblStatusTitle = new Label();
            lblDatabase = new Label();
            lblServer = new Label();
            lblStatus = new Label();
            pnlFooter = new Panel();
            lblVersion = new Label();
            lblCopyright = new Label();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            grpConnection.SuspendLayout();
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
            pnlHeader.Size = new Size(1228, 70);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Arial Narrow", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.PaleVioletRed;
            lblTitle.Location = new Point(421, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(488, 35);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "MCERP Enterprise Management System";
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Arial", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubTitle.ForeColor = Color.DarkOrchid;
            lblSubTitle.Location = new Point(1023, 22);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(300, 27);
            lblSubTitle.TabIndex = 1;
            lblSubTitle.Text = "Military Camp ERP System";
            // 
            // picLogo
            // 
            picLogo.Location = new Point(499, 76);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(150, 150);
            picLogo.TabIndex = 1;
            picLogo.TabStop = false;
            // 
            // lblLoading
            // 
            lblLoading.AutoSize = true;
            lblLoading.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLoading.ForeColor = Color.LimeGreen;
            lblLoading.Location = new Point(513, 276);
            lblLoading.Name = "lblLoading";
            lblLoading.Size = new Size(150, 24);
            lblLoading.TabIndex = 2;
            lblLoading.Text = "جاري تحميل النظام...";
            // 
            // progressBar1
            // 
            progressBar1.ForeColor = Color.Lime;
            progressBar1.Location = new Point(269, 329);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(700, 25);
            progressBar1.Style = ProgressBarStyle.Continuous;
            progressBar1.TabIndex = 3;
            // 
            // lblPercent
            // 
            lblPercent.AutoSize = true;
            lblPercent.ForeColor = Color.ForestGreen;
            lblPercent.Location = new Point(991, 330);
            lblPercent.Name = "lblPercent";
            lblPercent.Size = new Size(29, 24);
            lblPercent.TabIndex = 4;
            lblPercent.Text = "0%";
            // 
            // grpConnection
            // 
            grpConnection.Controls.Add(lblStatus);
            grpConnection.Controls.Add(lblServer);
            grpConnection.Controls.Add(lblDatabase);
            grpConnection.Controls.Add(lblStatusTitle);
            grpConnection.Controls.Add(lblServerTitle);
            grpConnection.Controls.Add(lblDatabaseTitle);
            grpConnection.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpConnection.ForeColor = Color.Red;
            grpConnection.Location = new Point(3, 429);
            grpConnection.Name = "grpConnection";
            grpConnection.Size = new Size(343, 164);
            grpConnection.TabIndex = 5;
            grpConnection.TabStop = false;
            grpConnection.Text = "معلومات الاتصال";
            // 
            // lblDatabaseTitle
            // 
            lblDatabaseTitle.AutoSize = true;
            lblDatabaseTitle.ForeColor = SystemColors.Desktop;
            lblDatabaseTitle.Location = new Point(238, 38);
            lblDatabaseTitle.Name = "lblDatabaseTitle";
            lblDatabaseTitle.Size = new Size(99, 24);
            lblDatabaseTitle.TabIndex = 0;
            lblDatabaseTitle.Text = "قاعدة البيانات";
            lblDatabaseTitle.TextAlign = ContentAlignment.TopRight;
            // 
            // lblServerTitle
            // 
            lblServerTitle.AutoSize = true;
            lblServerTitle.ForeColor = SystemColors.Desktop;
            lblServerTitle.Location = new Point(289, 74);
            lblServerTitle.Name = "lblServerTitle";
            lblServerTitle.Size = new Size(48, 24);
            lblServerTitle.TabIndex = 1;
            lblServerTitle.Text = "الخادم";
            lblServerTitle.TextAlign = ContentAlignment.TopRight;
            // 
            // lblStatusTitle
            // 
            lblStatusTitle.AutoSize = true;
            lblStatusTitle.ForeColor = SystemColors.Desktop;
            lblStatusTitle.Location = new Point(289, 114);
            lblStatusTitle.Name = "lblStatusTitle";
            lblStatusTitle.Size = new Size(47, 24);
            lblStatusTitle.TabIndex = 2;
            lblStatusTitle.Text = "الحالة";
            // 
            // lblDatabase
            // 
            lblDatabase.AutoSize = true;
            lblDatabase.ForeColor = SystemColors.Desktop;
            lblDatabase.Location = new Point(84, 38);
            lblDatabase.Name = "lblDatabase";
            lblDatabase.Size = new Size(120, 24);
            lblDatabase.TabIndex = 3;
            lblDatabase.Text = "MCERP_DB";
            // 
            // lblServer
            // 
            lblServer.AutoSize = true;
            lblServer.ForeColor = SystemColors.Desktop;
            lblServer.Location = new Point(84, 74);
            lblServer.Name = "lblServer";
            lblServer.Size = new Size(40, 24);
            lblServer.TabIndex = 4;
            lblServer.Text = ".....";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.Crimson;
            lblStatus.Location = new Point(84, 114);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(78, 24);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "غير متصل";
            // 
            // pnlFooter
            // 
            pnlFooter.Controls.Add(lblCopyright);
            pnlFooter.Controls.Add(lblVersion);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 624);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(1228, 40);
            pnlFooter.TabIndex = 6;
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.ForeColor = Color.Black;
            lblVersion.Location = new Point(153, 7);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(97, 24);
            lblVersion.TabIndex = 0;
            lblVersion.Text = "Version 1.0";
            // 
            // lblCopyright
            // 
            lblCopyright.AutoSize = true;
            lblCopyright.ForeColor = Color.Black;
            lblCopyright.Location = new Point(1013, 7);
            lblCopyright.Name = "lblCopyright";
            lblCopyright.Size = new Size(212, 24);
            lblCopyright.TabIndex = 1;
            lblCopyright.Text = "© 2026 MCERP Enterprise";
            // 
            // frmSplash
            // 
            AutoScaleDimensions = new SizeF(10F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1228, 664);
            Controls.Add(pnlFooter);
            Controls.Add(grpConnection);
            Controls.Add(lblPercent);
            Controls.Add(progressBar1);
            Controls.Add(lblLoading);
            Controls.Add(picLogo);
            Controls.Add(pnlHeader);
            Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 4, 4, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmSplash";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MCERP Enterprise";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            grpConnection.ResumeLayout(false);
            grpConnection.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubTitle;
        private PictureBox picLogo;
        private Label lblLoading;
        private ProgressBar progressBar1;
        private Label lblPercent;
        private GroupBox grpConnection;
        private Label lblStatusTitle;
        private Label lblServerTitle;
        private Label lblDatabaseTitle;
        private Label lblStatus;
        private Label lblServer;
        private Label lblDatabase;
        private Panel pnlFooter;
        private Label lblVersion;
        private Label lblCopyright;
    }
}