namespace MCERP.Forms.Personnel
{
    partial class frmSoldiers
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
            pnlSoldierHeader = new Panel();
            pnlSoldierActions = new Panel();
            btnRefresh = new Button();
            btnSearch = new Button();
            btnSave = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnCancel = new Button();
            btnNew = new Button();
            lblSoldiersTitle = new Label();
            statusStrip1 = new StatusStrip();
            mpSoldier = new Panel();
            fraMilitaryStatus = new GroupBox();
            txtNotes = new TextBox();
            cboStatusReason = new ComboBox();
            dtpStatusDate = new DateTimePicker();
            cboServiceStatus = new ComboBox();
            cboMilitaryStatus = new ComboBox();
            lblServiceStatus = new Label();
            lblStatusDate = new Label();
            lblNotes = new Label();
            lblStatusReason = new Label();
            lblMilitaryStatus = new Label();
            fraMilitaryData = new GroupBox();
            txtEmployeeNumber = new TextBox();
            dtpServiceStartDate = new DateTimePicker();
            cboServiceType = new ComboBox();
            dtpRankDate = new DateTimePicker();
            cboRank = new ComboBox();
            txtMilitaryNumber = new TextBox();
            lblRank = new Label();
            lblServiceType = new Label();
            lblEmployeeNumber = new Label();
            lblRankDate = new Label();
            lblServiceStartDate = new Label();
            lblMilitaryNumber = new Label();
            fraJobData = new GroupBox();
            dtpAppointmentDate = new DateTimePicker();
            lblAppointmentDate = new Label();
            dtpJoiningDate = new DateTimePicker();
            lblJoiningDate = new Label();
            cboQualification = new ComboBox();
            lblQualification = new Label();
            cboSpecialization = new ComboBox();
            lblSpecialization = new Label();
            cboJobTitle = new ComboBox();
            lblJobTitle = new Label();
            fraOrganization = new Panel();
            cboPlatoon = new ComboBox();
            lblPlatoon = new Label();
            cboCompany = new ComboBox();
            lblCompany = new Label();
            cboBattalion = new ComboBox();
            lblBattalion = new Label();
            cboBrigade = new ComboBox();
            lblBrigade = new Label();
            cboSector = new ComboBox();
            lblSector = new Label();
            lalfraOrganizationtital = new Label();
            fraPersonalData = new Panel();
            lalfraPersonalDataltital = new Label();
            lalFullName = new Label();
            lalFamilyName = new Label();
            lalGrandFatherName = new Label();
            lalFatherName = new Label();
            txtGrandFatherName = new TextBox();
            txtFatherName = new TextBox();
            txtFullName = new TextBox();
            txtFamilyName = new TextBox();
            txtFirstName = new TextBox();
            lblFirstName = new Label();
            pnlSoldierSearch = new Panel();
            btnSearchExecute = new Button();
            cboSearchBy = new ComboBox();
            txtSearch = new TextBox();
            lblSearch = new Label();
            splitContainerSoldiers = new SplitContainer();
            pnlSoldierList = new Panel();
            lvSoldiers = new ListView();
            colMilitaryNumber = new ColumnHeader();
            colFullName = new ColumnHeader();
            colRank = new ColumnHeader();
            colSector = new ColumnHeader();
            colBrigade = new ColumnHeader();
            colBattalion = new ColumnHeader();
            colCompany = new ColumnHeader();
            colPlatoon = new ColumnHeader();
            colJobTitle = new ColumnHeader();
            colMilitaryStatus = new ColumnHeader();
            pnlSoldierHeader.SuspendLayout();
            pnlSoldierActions.SuspendLayout();
            mpSoldier.SuspendLayout();
            fraMilitaryStatus.SuspendLayout();
            fraMilitaryData.SuspendLayout();
            fraJobData.SuspendLayout();
            fraOrganization.SuspendLayout();
            fraPersonalData.SuspendLayout();
            pnlSoldierSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerSoldiers).BeginInit();
            splitContainerSoldiers.Panel1.SuspendLayout();
            splitContainerSoldiers.SuspendLayout();
            pnlSoldierList.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSoldierHeader
            // 
            pnlSoldierHeader.BackColor = Color.WhiteSmoke;
            pnlSoldierHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlSoldierHeader.Controls.Add(pnlSoldierActions);
            pnlSoldierHeader.Controls.Add(lblSoldiersTitle);
            pnlSoldierHeader.Dock = DockStyle.Top;
            pnlSoldierHeader.Location = new Point(0, 0);
            pnlSoldierHeader.Name = "pnlSoldierHeader";
            pnlSoldierHeader.Size = new Size(1801, 119);
            pnlSoldierHeader.TabIndex = 0;
            // 
            // pnlSoldierActions
            // 
            pnlSoldierActions.BackColor = SystemColors.ButtonFace;
            pnlSoldierActions.BorderStyle = BorderStyle.FixedSingle;
            pnlSoldierActions.Controls.Add(btnRefresh);
            pnlSoldierActions.Controls.Add(btnSearch);
            pnlSoldierActions.Controls.Add(btnSave);
            pnlSoldierActions.Controls.Add(btnEdit);
            pnlSoldierActions.Controls.Add(btnDelete);
            pnlSoldierActions.Controls.Add(btnCancel);
            pnlSoldierActions.Controls.Add(btnNew);
            pnlSoldierActions.Dock = DockStyle.Top;
            pnlSoldierActions.Location = new Point(0, 43);
            pnlSoldierActions.Name = "pnlSoldierActions";
            pnlSoldierActions.Size = new Size(1799, 70);
            pnlSoldierActions.TabIndex = 2;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.SeaShell;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Font = new Font("Arial", 12F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(192, 0, 0);
            btnRefresh.Location = new Point(789, 17);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(94, 35);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "تحديث";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.SeaShell;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.Font = new Font("Arial", 12F, FontStyle.Bold);
            btnSearch.ForeColor = Color.FromArgb(192, 0, 0);
            btnSearch.Location = new Point(920, 18);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 35);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "بحث";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.SeaShell;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Font = new Font("Arial", 12F, FontStyle.Bold);
            btnSave.ForeColor = Color.FromArgb(192, 0, 0);
            btnSave.Location = new Point(1456, 18);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 35);
            btnSave.TabIndex = 4;
            btnSave.Text = "حفظ";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.SeaShell;
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.Font = new Font("Arial", 12F, FontStyle.Bold);
            btnEdit.ForeColor = Color.FromArgb(192, 0, 0);
            btnEdit.Location = new Point(1326, 18);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 35);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "تعديل";
            btnEdit.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.SeaShell;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.Font = new Font("Arial", 12F, FontStyle.Bold);
            btnDelete.ForeColor = Color.FromArgb(192, 0, 0);
            btnDelete.Location = new Point(1191, 18);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 35);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "حذف";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.SeaShell;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Font = new Font("Arial", 12F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(192, 0, 0);
            btnCancel.Location = new Point(1057, 18);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 35);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "إلغاء";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnNew
            // 
            btnNew.BackColor = Color.SeaShell;
            btnNew.Cursor = Cursors.Hand;
            btnNew.Font = new Font("Arial", 12F, FontStyle.Bold);
            btnNew.ForeColor = Color.FromArgb(192, 0, 0);
            btnNew.Location = new Point(1576, 17);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(94, 35);
            btnNew.TabIndex = 0;
            btnNew.Text = "جديد";
            btnNew.UseVisualStyleBackColor = false;
            // 
            // lblSoldiersTitle
            // 
            lblSoldiersTitle.BackColor = SystemColors.ButtonHighlight;
            lblSoldiersTitle.Dock = DockStyle.Top;
            lblSoldiersTitle.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSoldiersTitle.ForeColor = Color.FromArgb(0, 0, 192);
            lblSoldiersTitle.Location = new Point(0, 0);
            lblSoldiersTitle.Name = "lblSoldiersTitle";
            lblSoldiersTitle.Size = new Size(1799, 43);
            lblSoldiersTitle.TabIndex = 1;
            lblSoldiersTitle.Text = "إدارة الجنود";
            lblSoldiersTitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Location = new Point(0, 833);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1801, 22);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // mpSoldier
            // 
            mpSoldier.AutoScroll = true;
            mpSoldier.Controls.Add(fraMilitaryStatus);
            mpSoldier.Controls.Add(fraMilitaryData);
            mpSoldier.Controls.Add(fraJobData);
            mpSoldier.Controls.Add(fraOrganization);
            mpSoldier.Controls.Add(fraPersonalData);
            mpSoldier.Location = new Point(12, 552);
            mpSoldier.Name = "mpSoldier";
            mpSoldier.Padding = new Padding(15);
            mpSoldier.Size = new Size(1777, 435);
            mpSoldier.TabIndex = 2;
            mpSoldier.Paint += mpSoldier_Paint;
            // 
            // fraMilitaryStatus
            // 
            fraMilitaryStatus.BackColor = SystemColors.ButtonHighlight;
            fraMilitaryStatus.Controls.Add(txtNotes);
            fraMilitaryStatus.Controls.Add(cboStatusReason);
            fraMilitaryStatus.Controls.Add(dtpStatusDate);
            fraMilitaryStatus.Controls.Add(cboServiceStatus);
            fraMilitaryStatus.Controls.Add(cboMilitaryStatus);
            fraMilitaryStatus.Controls.Add(lblServiceStatus);
            fraMilitaryStatus.Controls.Add(lblStatusDate);
            fraMilitaryStatus.Controls.Add(lblNotes);
            fraMilitaryStatus.Controls.Add(lblStatusReason);
            fraMilitaryStatus.Controls.Add(lblMilitaryStatus);
            fraMilitaryStatus.Font = new Font("Arial", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            fraMilitaryStatus.ForeColor = Color.DarkGreen;
            fraMilitaryStatus.Location = new Point(-7, 488);
            fraMilitaryStatus.Margin = new Padding(15);
            fraMilitaryStatus.Name = "fraMilitaryStatus";
            fraMilitaryStatus.Size = new Size(799, 261);
            fraMilitaryStatus.TabIndex = 4;
            fraMilitaryStatus.TabStop = false;
            fraMilitaryStatus.Text = "الحالة العسكرية";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(27, 144);
            txtNotes.Name = "txtNotes";
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Size = new Size(648, 34);
            txtNotes.TabIndex = 14;
            txtNotes.TextAlign = HorizontalAlignment.Right;
            // 
            // cboStatusReason
            // 
            cboStatusReason.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatusReason.FormattingEnabled = true;
            cboStatusReason.Location = new Point(27, 93);
            cboStatusReason.Name = "cboStatusReason";
            cboStatusReason.Size = new Size(244, 35);
            cboStatusReason.TabIndex = 13;
            // 
            // dtpStatusDate
            // 
            dtpStatusDate.CustomFormat = "dd/MM/yyyy";
            dtpStatusDate.Format = DateTimePickerFormat.Custom;
            dtpStatusDate.Location = new Point(435, 89);
            dtpStatusDate.Name = "dtpStatusDate";
            dtpStatusDate.RightToLeftLayout = true;
            dtpStatusDate.Size = new Size(240, 34);
            dtpStatusDate.TabIndex = 12;
            // 
            // cboServiceStatus
            // 
            cboServiceStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboServiceStatus.FormattingEnabled = true;
            cboServiceStatus.Location = new Point(27, 40);
            cboServiceStatus.Name = "cboServiceStatus";
            cboServiceStatus.Size = new Size(244, 35);
            cboServiceStatus.TabIndex = 11;
            // 
            // cboMilitaryStatus
            // 
            cboMilitaryStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMilitaryStatus.FormattingEnabled = true;
            cboMilitaryStatus.Location = new Point(435, 40);
            cboMilitaryStatus.Name = "cboMilitaryStatus";
            cboMilitaryStatus.Size = new Size(240, 35);
            cboMilitaryStatus.TabIndex = 10;
            // 
            // lblServiceStatus
            // 
            lblServiceStatus.AutoSize = true;
            lblServiceStatus.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblServiceStatus.ForeColor = Color.Black;
            lblServiceStatus.Location = new Point(295, 46);
            lblServiceStatus.Name = "lblServiceStatus";
            lblServiceStatus.Size = new Size(86, 24);
            lblServiceStatus.TabIndex = 9;
            lblServiceStatus.Text = "حالة الخدمة";
            // 
            // lblStatusDate
            // 
            lblStatusDate.AutoSize = true;
            lblStatusDate.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatusDate.ForeColor = Color.Black;
            lblStatusDate.Location = new Point(694, 98);
            lblStatusDate.Name = "lblStatusDate";
            lblStatusDate.Size = new Size(88, 24);
            lblStatusDate.TabIndex = 8;
            lblStatusDate.Text = "تاريخ الحالة";
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNotes.ForeColor = Color.Black;
            lblNotes.Location = new Point(704, 150);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(67, 24);
            lblNotes.TabIndex = 7;
            lblNotes.Text = "ملاحظات";
            // 
            // lblStatusReason
            // 
            lblStatusReason.AutoSize = true;
            lblStatusReason.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatusReason.ForeColor = Color.Black;
            lblStatusReason.Location = new Point(295, 98);
            lblStatusReason.Name = "lblStatusReason";
            lblStatusReason.Size = new Size(83, 24);
            lblStatusReason.TabIndex = 6;
            lblStatusReason.Text = "سبب الحالة";
            // 
            // lblMilitaryStatus
            // 
            lblMilitaryStatus.AutoSize = true;
            lblMilitaryStatus.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMilitaryStatus.ForeColor = Color.Black;
            lblMilitaryStatus.Location = new Point(690, 46);
            lblMilitaryStatus.Name = "lblMilitaryStatus";
            lblMilitaryStatus.Size = new Size(95, 24);
            lblMilitaryStatus.TabIndex = 5;
            lblMilitaryStatus.Text = "الحالة الحالية";
            // 
            // fraMilitaryData
            // 
            fraMilitaryData.BackColor = SystemColors.ButtonHighlight;
            fraMilitaryData.Controls.Add(txtEmployeeNumber);
            fraMilitaryData.Controls.Add(dtpServiceStartDate);
            fraMilitaryData.Controls.Add(cboServiceType);
            fraMilitaryData.Controls.Add(dtpRankDate);
            fraMilitaryData.Controls.Add(cboRank);
            fraMilitaryData.Controls.Add(txtMilitaryNumber);
            fraMilitaryData.Controls.Add(lblRank);
            fraMilitaryData.Controls.Add(lblServiceType);
            fraMilitaryData.Controls.Add(lblEmployeeNumber);
            fraMilitaryData.Controls.Add(lblRankDate);
            fraMilitaryData.Controls.Add(lblServiceStartDate);
            fraMilitaryData.Controls.Add(lblMilitaryNumber);
            fraMilitaryData.FlatStyle = FlatStyle.System;
            fraMilitaryData.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            fraMilitaryData.ForeColor = Color.Firebrick;
            fraMilitaryData.Location = new Point(-3, 238);
            fraMilitaryData.Margin = new Padding(10);
            fraMilitaryData.Name = "fraMilitaryData";
            fraMilitaryData.Size = new Size(795, 232);
            fraMilitaryData.TabIndex = 3;
            fraMilitaryData.TabStop = false;
            fraMilitaryData.Text = "البيانات العسكرية";
            // 
            // txtEmployeeNumber
            // 
            txtEmployeeNumber.Location = new Point(449, 46);
            txtEmployeeNumber.Name = "txtEmployeeNumber";
            txtEmployeeNumber.Size = new Size(238, 30);
            txtEmployeeNumber.TabIndex = 11;
            txtEmployeeNumber.TextAlign = HorizontalAlignment.Right;
            // 
            // dtpServiceStartDate
            // 
            dtpServiceStartDate.CustomFormat = "dd/MM/yyyy";
            dtpServiceStartDate.Format = DateTimePickerFormat.Custom;
            dtpServiceStartDate.Location = new Point(31, 141);
            dtpServiceStartDate.Name = "dtpServiceStartDate";
            dtpServiceStartDate.RightToLeftLayout = true;
            dtpServiceStartDate.Size = new Size(240, 30);
            dtpServiceStartDate.TabIndex = 10;
            // 
            // cboServiceType
            // 
            cboServiceType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboServiceType.FormattingEnabled = true;
            cboServiceType.Location = new Point(449, 138);
            cboServiceType.Name = "cboServiceType";
            cboServiceType.Size = new Size(238, 32);
            cboServiceType.TabIndex = 9;
            // 
            // dtpRankDate
            // 
            dtpRankDate.CustomFormat = "dd/MM/yyyy";
            dtpRankDate.Format = DateTimePickerFormat.Custom;
            dtpRankDate.Location = new Point(31, 84);
            dtpRankDate.Name = "dtpRankDate";
            dtpRankDate.RightToLeftLayout = true;
            dtpRankDate.Size = new Size(240, 30);
            dtpRankDate.TabIndex = 8;
            // 
            // cboRank
            // 
            cboRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRank.FormattingEnabled = true;
            cboRank.Location = new Point(449, 89);
            cboRank.Name = "cboRank";
            cboRank.Size = new Size(238, 32);
            cboRank.TabIndex = 7;
            // 
            // txtMilitaryNumber
            // 
            txtMilitaryNumber.Location = new Point(31, 36);
            txtMilitaryNumber.Name = "txtMilitaryNumber";
            txtMilitaryNumber.Size = new Size(240, 30);
            txtMilitaryNumber.TabIndex = 6;
            txtMilitaryNumber.TextAlign = HorizontalAlignment.Right;
            // 
            // lblRank
            // 
            lblRank.AutoSize = true;
            lblRank.Location = new Point(733, 92);
            lblRank.Name = "lblRank";
            lblRank.Size = new Size(54, 24);
            lblRank.TabIndex = 5;
            lblRank.Text = "الرتـبـة";
            // 
            // lblServiceType
            // 
            lblServiceType.AutoSize = true;
            lblServiceType.Location = new Point(704, 141);
            lblServiceType.Name = "lblServiceType";
            lblServiceType.Size = new Size(83, 24);
            lblServiceType.TabIndex = 4;
            lblServiceType.Text = "نوع الخدمة";
            // 
            // lblEmployeeNumber
            // 
            lblEmployeeNumber.AutoSize = true;
            lblEmployeeNumber.Location = new Point(693, 43);
            lblEmployeeNumber.Name = "lblEmployeeNumber";
            lblEmployeeNumber.Size = new Size(98, 24);
            lblEmployeeNumber.TabIndex = 3;
            lblEmployeeNumber.Text = "الرقم الوظيفي";
            // 
            // lblRankDate
            // 
            lblRankDate.AutoSize = true;
            lblRankDate.Location = new Point(286, 89);
            lblRankDate.Name = "lblRankDate";
            lblRankDate.Size = new Size(87, 24);
            lblRankDate.TabIndex = 2;
            lblRankDate.Text = "تاريخ الرتبة";
            // 
            // lblServiceStartDate
            // 
            lblServiceStartDate.AutoSize = true;
            lblServiceStartDate.Location = new Point(286, 143);
            lblServiceStartDate.Name = "lblServiceStartDate";
            lblServiceStartDate.Size = new Size(120, 24);
            lblServiceStartDate.TabIndex = 1;
            lblServiceStartDate.Text = "تاريخ بدء الخدمة";
            // 
            // lblMilitaryNumber
            // 
            lblMilitaryNumber.AutoSize = true;
            lblMilitaryNumber.Location = new Point(286, 39);
            lblMilitaryNumber.Name = "lblMilitaryNumber";
            lblMilitaryNumber.Size = new Size(104, 24);
            lblMilitaryNumber.TabIndex = 0;
            lblMilitaryNumber.Text = "الرقم العسكري";
            // 
            // fraJobData
            // 
            fraJobData.Anchor = AnchorStyles.Top;
            fraJobData.BackColor = SystemColors.ButtonHighlight;
            fraJobData.BackgroundImageLayout = ImageLayout.Center;
            fraJobData.Controls.Add(dtpAppointmentDate);
            fraJobData.Controls.Add(lblAppointmentDate);
            fraJobData.Controls.Add(dtpJoiningDate);
            fraJobData.Controls.Add(lblJoiningDate);
            fraJobData.Controls.Add(cboQualification);
            fraJobData.Controls.Add(lblQualification);
            fraJobData.Controls.Add(cboSpecialization);
            fraJobData.Controls.Add(lblSpecialization);
            fraJobData.Controls.Add(cboJobTitle);
            fraJobData.Controls.Add(lblJobTitle);
            fraJobData.FlatStyle = FlatStyle.System;
            fraJobData.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            fraJobData.ForeColor = Color.IndianRed;
            fraJobData.Location = new Point(917, 548);
            fraJobData.Margin = new Padding(10);
            fraJobData.Name = "fraJobData";
            fraJobData.Size = new Size(792, 190);
            fraJobData.TabIndex = 2;
            fraJobData.TabStop = false;
            fraJobData.Text = "البيانات الوظيفية";
            // 
            // dtpAppointmentDate
            // 
            dtpAppointmentDate.CustomFormat = "dd/MM/yyyy";
            dtpAppointmentDate.Format = DateTimePickerFormat.Custom;
            dtpAppointmentDate.Location = new Point(24, 144);
            dtpAppointmentDate.Name = "dtpAppointmentDate";
            dtpAppointmentDate.RightToLeftLayout = true;
            dtpAppointmentDate.Size = new Size(250, 30);
            dtpAppointmentDate.TabIndex = 9;
            // 
            // lblAppointmentDate
            // 
            lblAppointmentDate.AutoSize = true;
            lblAppointmentDate.Location = new Point(294, 150);
            lblAppointmentDate.Name = "lblAppointmentDate";
            lblAppointmentDate.Size = new Size(93, 24);
            lblAppointmentDate.TabIndex = 8;
            lblAppointmentDate.Text = "تاريخ التعيين";
            lblAppointmentDate.TextAlign = ContentAlignment.TopCenter;
            // 
            // dtpJoiningDate
            // 
            dtpJoiningDate.CustomFormat = "dd/MM/yyyy";
            dtpJoiningDate.Format = DateTimePickerFormat.Custom;
            dtpJoiningDate.Location = new Point(24, 89);
            dtpJoiningDate.Name = "dtpJoiningDate";
            dtpJoiningDate.RightToLeft = RightToLeft.Yes;
            dtpJoiningDate.RightToLeftLayout = true;
            dtpJoiningDate.Size = new Size(250, 30);
            dtpJoiningDate.TabIndex = 7;
            // 
            // lblJoiningDate
            // 
            lblJoiningDate.AutoSize = true;
            lblJoiningDate.Location = new Point(288, 93);
            lblJoiningDate.Name = "lblJoiningDate";
            lblJoiningDate.Size = new Size(102, 24);
            lblJoiningDate.TabIndex = 6;
            lblJoiningDate.Text = "تاريخ الالتحاق";
            // 
            // cboQualification
            // 
            cboQualification.DropDownStyle = ComboBoxStyle.DropDownList;
            cboQualification.FormattingEnabled = true;
            cboQualification.Location = new Point(433, 85);
            cboQualification.Name = "cboQualification";
            cboQualification.Size = new Size(250, 32);
            cboQualification.TabIndex = 5;
            // 
            // lblQualification
            // 
            lblQualification.AutoSize = true;
            lblQualification.Location = new Point(702, 77);
            lblQualification.Name = "lblQualification";
            lblQualification.Size = new Size(54, 24);
            lblQualification.TabIndex = 4;
            lblQualification.Text = "المؤهل";
            // 
            // cboSpecialization
            // 
            cboSpecialization.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSpecialization.FormattingEnabled = true;
            cboSpecialization.Location = new Point(24, 27);
            cboSpecialization.Name = "cboSpecialization";
            cboSpecialization.Size = new Size(250, 32);
            cboSpecialization.TabIndex = 3;
            // 
            // lblSpecialization
            // 
            lblSpecialization.AutoSize = true;
            lblSpecialization.Location = new Point(294, 35);
            lblSpecialization.Name = "lblSpecialization";
            lblSpecialization.Size = new Size(70, 24);
            lblSpecialization.TabIndex = 2;
            lblSpecialization.Text = "التخصص";
            lblSpecialization.Click += lblSpecialization_Click;
            // 
            // cboJobTitle
            // 
            cboJobTitle.DropDownStyle = ComboBoxStyle.DropDownList;
            cboJobTitle.FormattingEnabled = true;
            cboJobTitle.Location = new Point(433, 27);
            cboJobTitle.Name = "cboJobTitle";
            cboJobTitle.Size = new Size(250, 32);
            cboJobTitle.TabIndex = 1;
            // 
            // lblJobTitle
            // 
            lblJobTitle.AutoSize = true;
            lblJobTitle.Location = new Point(699, 27);
            lblJobTitle.Name = "lblJobTitle";
            lblJobTitle.Size = new Size(57, 24);
            lblJobTitle.TabIndex = 0;
            lblJobTitle.Text = "الوظيفة";
            // 
            // fraOrganization
            // 
            fraOrganization.Anchor = AnchorStyles.Top;
            fraOrganization.BackColor = SystemColors.ButtonHighlight;
            fraOrganization.BorderStyle = BorderStyle.FixedSingle;
            fraOrganization.Controls.Add(cboPlatoon);
            fraOrganization.Controls.Add(lblPlatoon);
            fraOrganization.Controls.Add(cboCompany);
            fraOrganization.Controls.Add(lblCompany);
            fraOrganization.Controls.Add(cboBattalion);
            fraOrganization.Controls.Add(lblBattalion);
            fraOrganization.Controls.Add(cboBrigade);
            fraOrganization.Controls.Add(lblBrigade);
            fraOrganization.Controls.Add(cboSector);
            fraOrganization.Controls.Add(lblSector);
            fraOrganization.Controls.Add(lalfraOrganizationtital);
            fraOrganization.Location = new Point(904, 488);
            fraOrganization.Margin = new Padding(10);
            fraOrganization.Name = "fraOrganization";
            fraOrganization.Size = new Size(792, 261);
            fraOrganization.TabIndex = 1;
            // 
            // cboPlatoon
            // 
            cboPlatoon.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPlatoon.FormattingEnabled = true;
            cboPlatoon.Location = new Point(457, 178);
            cboPlatoon.Name = "cboPlatoon";
            cboPlatoon.Size = new Size(250, 28);
            cboPlatoon.TabIndex = 10;
            // 
            // lblPlatoon
            // 
            lblPlatoon.AutoSize = true;
            lblPlatoon.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPlatoon.Location = new Point(728, 178);
            lblPlatoon.Name = "lblPlatoon";
            lblPlatoon.Size = new Size(54, 24);
            lblPlatoon.TabIndex = 9;
            lblPlatoon.Text = "الفصيل";
            lblPlatoon.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboCompany
            // 
            cboCompany.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCompany.FormattingEnabled = true;
            cboCompany.Location = new Point(457, 125);
            cboCompany.Name = "cboCompany";
            cboCompany.Size = new Size(250, 28);
            cboCompany.TabIndex = 8;
            // 
            // lblCompany
            // 
            lblCompany.AutoSize = true;
            lblCompany.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCompany.Location = new Point(721, 129);
            lblCompany.Name = "lblCompany";
            lblCompany.Size = new Size(53, 24);
            lblCompany.TabIndex = 7;
            lblCompany.Text = "السرية";
            lblCompany.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboBattalion
            // 
            cboBattalion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBattalion.FormattingEnabled = true;
            cboBattalion.Location = new Point(112, 125);
            cboBattalion.Name = "cboBattalion";
            cboBattalion.Size = new Size(250, 28);
            cboBattalion.TabIndex = 6;
            // 
            // lblBattalion
            // 
            lblBattalion.AutoSize = true;
            lblBattalion.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBattalion.Location = new Point(382, 129);
            lblBattalion.Name = "lblBattalion";
            lblBattalion.Size = new Size(49, 24);
            lblBattalion.TabIndex = 5;
            lblBattalion.Text = "الكتيبة";
            // 
            // cboBrigade
            // 
            cboBrigade.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBrigade.FormattingEnabled = true;
            cboBrigade.Location = new Point(112, 72);
            cboBrigade.Name = "cboBrigade";
            cboBrigade.Size = new Size(250, 28);
            cboBrigade.TabIndex = 4;
            // 
            // lblBrigade
            // 
            lblBrigade.AutoSize = true;
            lblBrigade.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBrigade.ForeColor = SystemColors.ActiveCaptionText;
            lblBrigade.Location = new Point(382, 76);
            lblBrigade.Name = "lblBrigade";
            lblBrigade.Size = new Size(46, 24);
            lblBrigade.TabIndex = 3;
            lblBrigade.Text = "اللواء";
            lblBrigade.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboSector
            // 
            cboSector.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSector.FormattingEnabled = true;
            cboSector.Location = new Point(457, 68);
            cboSector.Name = "cboSector";
            cboSector.Size = new Size(250, 28);
            cboSector.TabIndex = 2;
            // 
            // lblSector
            // 
            lblSector.AutoSize = true;
            lblSector.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSector.ForeColor = SystemColors.ActiveCaptionText;
            lblSector.Location = new Point(721, 72);
            lblSector.Name = "lblSector";
            lblSector.Size = new Size(51, 24);
            lblSector.TabIndex = 1;
            lblSector.Text = "القطاع";
            // 
            // lalfraOrganizationtital
            // 
            lalfraOrganizationtital.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            lalfraOrganizationtital.AutoSize = true;
            lalfraOrganizationtital.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lalfraOrganizationtital.ForeColor = Color.IndianRed;
            lalfraOrganizationtital.Location = new Point(385, 18);
            lalfraOrganizationtital.Name = "lalfraOrganizationtital";
            lalfraOrganizationtital.Size = new Size(118, 24);
            lalfraOrganizationtital.TabIndex = 0;
            lalfraOrganizationtital.Text = "البيانات التنظيمية";
            // 
            // fraPersonalData
            // 
            fraPersonalData.AccessibleDescription = "البيانات الشخصية";
            fraPersonalData.AccessibleName = "";
            fraPersonalData.Anchor = AnchorStyles.Top;
            fraPersonalData.BackColor = SystemColors.ButtonHighlight;
            fraPersonalData.BorderStyle = BorderStyle.FixedSingle;
            fraPersonalData.Controls.Add(lalfraPersonalDataltital);
            fraPersonalData.Controls.Add(lalFullName);
            fraPersonalData.Controls.Add(lalFamilyName);
            fraPersonalData.Controls.Add(lalGrandFatherName);
            fraPersonalData.Controls.Add(lalFatherName);
            fraPersonalData.Controls.Add(txtGrandFatherName);
            fraPersonalData.Controls.Add(txtFatherName);
            fraPersonalData.Controls.Add(txtFullName);
            fraPersonalData.Controls.Add(txtFamilyName);
            fraPersonalData.Controls.Add(txtFirstName);
            fraPersonalData.Controls.Add(lblFirstName);
            fraPersonalData.Font = new Font("Arial", 12F, FontStyle.Bold);
            fraPersonalData.Location = new Point(903, 234);
            fraPersonalData.Name = "fraPersonalData";
            fraPersonalData.Size = new Size(793, 236);
            fraPersonalData.TabIndex = 0;
            // 
            // lalfraPersonalDataltital
            // 
            lalfraPersonalDataltital.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            lalfraPersonalDataltital.AutoSize = true;
            lalfraPersonalDataltital.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lalfraPersonalDataltital.ForeColor = Color.IndianRed;
            lalfraPersonalDataltital.Location = new Point(342, 0);
            lalfraPersonalDataltital.Name = "lalfraPersonalDataltital";
            lalfraPersonalDataltital.Size = new Size(152, 28);
            lalfraPersonalDataltital.TabIndex = 13;
            lalfraPersonalDataltital.Text = "البينات الشخصية";
            // 
            // lalFullName
            // 
            lalFullName.Font = new Font("Arial", 12F, FontStyle.Bold);
            lalFullName.Location = new Point(681, 142);
            lalFullName.Name = "lalFullName";
            lalFullName.Size = new Size(100, 30);
            lalFullName.TabIndex = 12;
            lalFullName.Text = "الاسم الكامل";
            // 
            // lalFamilyName
            // 
            lalFamilyName.Font = new Font("Arial", 12F, FontStyle.Bold);
            lalFamilyName.Location = new Point(295, 92);
            lalFamilyName.Name = "lalFamilyName";
            lalFamilyName.Size = new Size(100, 30);
            lalFamilyName.TabIndex = 10;
            lalFamilyName.Text = "اسم العائلة";
            // 
            // lalGrandFatherName
            // 
            lalGrandFatherName.AutoSize = true;
            lalGrandFatherName.Font = new Font("Arial", 12F, FontStyle.Bold);
            lalGrandFatherName.Location = new Point(671, 92);
            lalGrandFatherName.Name = "lalGrandFatherName";
            lalGrandFatherName.Size = new Size(65, 24);
            lalGrandFatherName.TabIndex = 9;
            lalGrandFatherName.Text = "اسم الجد";
            // 
            // lalFatherName
            // 
            lalFatherName.Font = new Font("Arial", 12F, FontStyle.Bold);
            lalFatherName.Location = new Point(295, 47);
            lalFatherName.Name = "lalFatherName";
            lalFatherName.Size = new Size(100, 30);
            lalFatherName.TabIndex = 8;
            lalFatherName.Text = "اسم الاب";
            // 
            // txtGrandFatherName
            // 
            txtGrandFatherName.Location = new Point(415, 88);
            txtGrandFatherName.Name = "txtGrandFatherName";
            txtGrandFatherName.Size = new Size(250, 30);
            txtGrandFatherName.TabIndex = 7;
            txtGrandFatherName.TextAlign = HorizontalAlignment.Right;
            // 
            // txtFatherName
            // 
            txtFatherName.Location = new Point(39, 47);
            txtFatherName.Name = "txtFatherName";
            txtFatherName.Size = new Size(250, 30);
            txtFatherName.TabIndex = 6;
            txtFatherName.TextAlign = HorizontalAlignment.Right;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(39, 139);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(626, 30);
            txtFullName.TabIndex = 5;
            txtFullName.TextAlign = HorizontalAlignment.Right;
            // 
            // txtFamilyName
            // 
            txtFamilyName.Location = new Point(39, 88);
            txtFamilyName.Name = "txtFamilyName";
            txtFamilyName.Size = new Size(250, 30);
            txtFamilyName.TabIndex = 2;
            txtFamilyName.TextAlign = HorizontalAlignment.Right;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(415, 44);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(250, 30);
            txtFirstName.TabIndex = 1;
            txtFirstName.TextAlign = HorizontalAlignment.Right;
            // 
            // lblFirstName
            // 
            lblFirstName.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblFirstName.Location = new Point(671, 44);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(100, 30);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "الاسم الأول";
            // 
            // pnlSoldierSearch
            // 
            pnlSoldierSearch.BackColor = SystemColors.ButtonHighlight;
            pnlSoldierSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlSoldierSearch.Controls.Add(btnSearchExecute);
            pnlSoldierSearch.Controls.Add(cboSearchBy);
            pnlSoldierSearch.Controls.Add(txtSearch);
            pnlSoldierSearch.Controls.Add(lblSearch);
            pnlSoldierSearch.Dock = DockStyle.Top;
            pnlSoldierSearch.Location = new Point(0, 119);
            pnlSoldierSearch.Name = "pnlSoldierSearch";
            pnlSoldierSearch.Size = new Size(1801, 86);
            pnlSoldierSearch.TabIndex = 9;
            // 
            // btnSearchExecute
            // 
            btnSearchExecute.BackColor = Color.SeaShell;
            btnSearchExecute.Cursor = Cursors.Hand;
            btnSearchExecute.Font = new Font("Arial", 12F, FontStyle.Bold);
            btnSearchExecute.ForeColor = Color.FromArgb(192, 0, 0);
            btnSearchExecute.Location = new Point(841, 6);
            btnSearchExecute.Name = "btnSearchExecute";
            btnSearchExecute.Size = new Size(94, 35);
            btnSearchExecute.TabIndex = 9;
            btnSearchExecute.Text = "بحث";
            btnSearchExecute.UseVisualStyleBackColor = false;
            // 
            // cboSearchBy
            // 
            cboSearchBy.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cboSearchBy.FormattingEnabled = true;
            cboSearchBy.Location = new Point(966, 9);
            cboSearchBy.Name = "cboSearchBy";
            cboSearchBy.Size = new Size(238, 32);
            cboSearchBy.TabIndex = 8;
            cboSearchBy.Text = "بحث بواسطة";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(1238, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(347, 27);
            txtSearch.TabIndex = 2;
            txtSearch.TextAlign = HorizontalAlignment.Right;
            // 
            // lblSearch
            // 
            lblSearch.BackColor = SystemColors.ButtonFace;
            lblSearch.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblSearch.Location = new Point(1591, 9);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(79, 30);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "بحث";
            lblSearch.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // splitContainerSoldiers
            // 
            splitContainerSoldiers.BorderStyle = BorderStyle.FixedSingle;
            splitContainerSoldiers.Dock = DockStyle.Fill;
            splitContainerSoldiers.Location = new Point(0, 205);
            splitContainerSoldiers.Name = "splitContainerSoldiers";
            // 
            // splitContainerSoldiers.Panel1
            // 
            splitContainerSoldiers.Panel1.AccessibleName = "";
            splitContainerSoldiers.Panel1.Controls.Add(pnlSoldierList);
            splitContainerSoldiers.Panel1.RightToLeft = RightToLeft.Yes;
            splitContainerSoldiers.Panel1MinSize = 15;
            // 
            // splitContainerSoldiers.Panel2
            // 
            splitContainerSoldiers.Panel2.RightToLeft = RightToLeft.Yes;
            splitContainerSoldiers.Panel2MinSize = 15;
            splitContainerSoldiers.Size = new Size(1801, 628);
            splitContainerSoldiers.SplitterDistance = 1599;
            splitContainerSoldiers.TabIndex = 10;
            // 
            // pnlSoldierList
            // 
            pnlSoldierList.Controls.Add(lvSoldiers);
            pnlSoldierList.Dock = DockStyle.Fill;
            pnlSoldierList.Location = new Point(0, 0);
            pnlSoldierList.Name = "pnlSoldierList";
            pnlSoldierList.Size = new Size(1597, 626);
            pnlSoldierList.TabIndex = 0;
            // 
            // lvSoldiers
            // 
            lvSoldiers.Columns.AddRange(new ColumnHeader[] { colMilitaryNumber, colFullName, colRank, colSector, colBrigade, colBattalion, colCompany, colPlatoon, colJobTitle, colMilitaryStatus });
            lvSoldiers.Dock = DockStyle.Fill;
            lvSoldiers.FullRowSelect = true;
            lvSoldiers.GridLines = true;
            lvSoldiers.Location = new Point(0, 0);
            lvSoldiers.MultiSelect = false;
            lvSoldiers.Name = "lvSoldiers";
            lvSoldiers.RightToLeftLayout = true;
            lvSoldiers.Size = new Size(1597, 626);
            lvSoldiers.TabIndex = 0;
            lvSoldiers.UseCompatibleStateImageBehavior = false;
            lvSoldiers.View = View.Details;
            // 
            // colMilitaryNumber
            // 
            colMilitaryNumber.Text = "الرقم العسكري";
            colMilitaryNumber.Width = 120;
            // 
            // colFullName
            // 
            colFullName.Text = "الاسم الكامل";
            colFullName.Width = 250;
            // 
            // colRank
            // 
            colRank.Text = "الرتبة";
            colRank.Width = 120;
            // 
            // colSector
            // 
            colSector.Text = "القطاع";
            colSector.Width = 120;
            // 
            // colBrigade
            // 
            colBrigade.Text = "اللواء";
            colBrigade.Width = 120;
            // 
            // colBattalion
            // 
            colBattalion.Text = "الكتيبة";
            colBattalion.Width = 120;
            // 
            // colCompany
            // 
            colCompany.Text = "السرية";
            colCompany.Width = 120;
            // 
            // colPlatoon
            // 
            colPlatoon.Text = "الفصيل";
            colPlatoon.Width = 120;
            // 
            // colJobTitle
            // 
            colJobTitle.Text = "الوظيفة";
            colJobTitle.Width = 120;
            // 
            // colMilitaryStatus
            // 
            colMilitaryStatus.Text = "الحالة الحالية";
            colMilitaryStatus.Width = 120;
            // 
            // frmSoldiers
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1801, 855);
            Controls.Add(splitContainerSoldiers);
            Controls.Add(pnlSoldierSearch);
            Controls.Add(mpSoldier);
            Controls.Add(statusStrip1);
            Controls.Add(pnlSoldierHeader);
            Name = "frmSoldiers";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "إدارة الجنود";
            WindowState = FormWindowState.Maximized;
            Load += frmSoldiers_Load;
            pnlSoldierHeader.ResumeLayout(false);
            pnlSoldierActions.ResumeLayout(false);
            mpSoldier.ResumeLayout(false);
            fraMilitaryStatus.ResumeLayout(false);
            fraMilitaryStatus.PerformLayout();
            fraMilitaryData.ResumeLayout(false);
            fraMilitaryData.PerformLayout();
            fraJobData.ResumeLayout(false);
            fraJobData.PerformLayout();
            fraOrganization.ResumeLayout(false);
            fraOrganization.PerformLayout();
            fraPersonalData.ResumeLayout(false);
            fraPersonalData.PerformLayout();
            pnlSoldierSearch.ResumeLayout(false);
            pnlSoldierSearch.PerformLayout();
            splitContainerSoldiers.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerSoldiers).EndInit();
            splitContainerSoldiers.ResumeLayout(false);
            pnlSoldierList.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSoldierHeader;
        private StatusStrip statusStrip1;
        private Panel mpSoldier;
        private Panel fraPersonalData;
        private Label lalFullName;
        private Label lalFamilyName;
        private Label lalGrandFatherName;
        private Label lalFatherName;
        private TextBox txtGrandFatherName;
        private TextBox txtFatherName;
        private TextBox txtFullName;
        private TextBox txtFamilyName;
        private TextBox txtFirstName;
        private Label lblFirstName;
        private Label lalfraPersonalDataltital;
        private Panel fraOrganization;
        private Label lalfraOrganizationtital;
        private ComboBox cboSector;
        private Label lblSector;
        private ComboBox cboBattalion;
        private Label lblBattalion;
        private ComboBox cboBrigade;
        private Label lblBrigade;
        private Label lblPlatoon;
        private ComboBox cboCompany;
        private Label lblCompany;
        private ComboBox cboPlatoon;
        private GroupBox fraJobData;
        private Label lblJobTitle;
        private Label lblSpecialization;
        private ComboBox cboJobTitle;
        private Label lblJoiningDate;
        private ComboBox cboQualification;
        private Label lblQualification;
        private ComboBox cboSpecialization;
        private Label lblAppointmentDate;
        private DateTimePicker dtpJoiningDate;
        private DateTimePicker dtpAppointmentDate;
        private GroupBox fraMilitaryData;
        private Label lblRank;
        private Label lblServiceType;
        private Label lblEmployeeNumber;
        private Label lblRankDate;
        private Label lblServiceStartDate;
        private Label lblMilitaryNumber;
        private TextBox txtMilitaryNumber;
        private ComboBox cboRank;
        private DateTimePicker dtpRankDate;
        private ComboBox cboServiceType;
        private DateTimePicker dtpServiceStartDate;
        private TextBox txtEmployeeNumber;
        private GroupBox fraMilitaryStatus;
        private Label lblMilitaryStatus;
        private Label lblServiceStatus;
        private Label lblStatusDate;
        private Label lblNotes;
        private Label lblStatusReason;
        private ComboBox cboMilitaryStatus;
        private ComboBox cboServiceStatus;
        private DateTimePicker dtpStatusDate;
        private ComboBox cboStatusReason;
        private TextBox txtNotes;
        private Panel pnlSoldierActions;
        private Button btnDelete;
        private Button btnCancel;
        private Button btnNew;
        private Label lblSoldiersTitle;
        private Button btnRefresh;
        private Button btnSearch;
        private Button btnSave;
        private Button btnEdit;
        private Panel pnlSoldierSearch;
        private Button btnSearchExecute;
        private ComboBox cboSearchBy;
        private TextBox txtSearch;
        private Label lblSearch;
        private SplitContainer splitContainerSoldiers;
        private Panel pnlSoldierList;
        private ListView lvSoldiers;
        private ColumnHeader colMilitaryNumber;
        private ColumnHeader colFullName;
        private ColumnHeader colRank;
        private ColumnHeader colSector;
        private ColumnHeader colBrigade;
        private ColumnHeader colBattalion;
        private ColumnHeader colCompany;
        private ColumnHeader colPlatoon;
        private ColumnHeader colJobTitle;
        private ColumnHeader colMilitaryStatus;
    }
}