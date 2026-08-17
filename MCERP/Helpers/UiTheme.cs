using System.Drawing;
using System.Windows.Forms;

namespace MCERP.Helpers;

internal static class UiTheme
{
    private static readonly Color Canvas = Color.FromArgb(245, 248, 252);
    private static readonly Color Surface = Color.White;
    private static readonly Color Primary = Color.FromArgb(17, 70, 137);
    private static readonly Color PrimaryLight = Color.FromArgb(232, 241, 253);
    private static readonly Color Border = Color.FromArgb(142, 178, 220);
    private static readonly Color Text = Color.FromArgb(36, 52, 71);

    public static void Apply(Form form)
    {
        form.SuspendLayout();
        form.BackColor = Canvas;
        form.Font = new Font("Segoe UI", 9F);
        form.RightToLeft = RightToLeft.Yes;
        form.RightToLeftLayout = true;

        StyleControls(form.Controls);

        switch (form.Name)
        {
            case "frmMain":
                LayoutMain(form);
                break;
            case "frmLogin":
                LayoutLogin(form);
                break;
            case "frmSplash":
                LayoutSplash(form);
                break;
            case "frmPersonnelDashboard":
                LayoutPersonnelDashboard(form);
                break;
            case "frmSoldiers":
                LayoutSoldiers(form);
                break;
        }

        form.ResumeLayout(true);
    }

    private static void StyleControls(Control.ControlCollection controls)
    {
        foreach (Control control in controls)
        {
            control.Font = new Font("Segoe UI", control.Font.Size, control.Font.Style);

            switch (control)
            {
                case Panel panel:
                    panel.BackColor = Surface;
                    panel.BorderStyle = BorderStyle.FixedSingle;
                    break;
                case GroupBox groupBox:
                    groupBox.BackColor = Surface;
                    groupBox.ForeColor = Primary;
                    groupBox.FlatStyle = FlatStyle.Flat;
                    break;
                case Label label:
                    label.ForeColor = Text;
                    break;
                case TextBox textBox:
                    textBox.BackColor = Color.White;
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                    textBox.ForeColor = Text;
                    textBox.TextAlign = HorizontalAlignment.Right;
                    break;
                case ComboBox comboBox:
                    comboBox.BackColor = Color.White;
                    comboBox.ForeColor = Text;
                    comboBox.FlatStyle = FlatStyle.Flat;
                    break;
                case DateTimePicker dateTimePicker:
                    dateTimePicker.CalendarForeColor = Text;
                    dateTimePicker.CalendarMonthBackground = Color.White;
                    break;
                case Button button:
                    StyleButton(button);
                    break;
                case ListView listView:
                    listView.BackColor = Color.White;
                    listView.ForeColor = Text;
                    listView.Font = new Font("Segoe UI", 9F);
                    listView.GridLines = true;
                    listView.FullRowSelect = true;
                    break;
                case StatusStrip statusStrip:
                    statusStrip.BackColor = Surface;
                    statusStrip.ForeColor = Text;
                    statusStrip.SizingGrip = false;
                    break;
            }

            if (control.HasChildren)
            {
                StyleControls(control.Controls);
            }
        }
    }

    private static void StyleButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor = Border;
        button.FlatAppearance.MouseOverBackColor = PrimaryLight;
        button.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 228, 248);
        button.BackColor = Surface;
        button.ForeColor = Text;
        button.Cursor = Cursors.Hand;

        if (button.Name.Contains("New", StringComparison.OrdinalIgnoreCase) ||
            button.Name.Contains("Save", StringComparison.OrdinalIgnoreCase) ||
            button.Name.Contains("Login", StringComparison.OrdinalIgnoreCase))
        {
            button.BackColor = Color.FromArgb(238, 249, 238);
            button.FlatAppearance.BorderColor = Color.FromArgb(123, 183, 123);
        }
        else if (button.Name.Contains("Delete", StringComparison.OrdinalIgnoreCase) ||
                 button.Name.Contains("Cancel", StringComparison.OrdinalIgnoreCase) ||
                 button.Name.Contains("Logout", StringComparison.OrdinalIgnoreCase))
        {
            button.BackColor = Color.FromArgb(255, 242, 242);
            button.FlatAppearance.BorderColor = Color.FromArgb(220, 138, 138);
        }
    }

    private static void LayoutMain(Form form)
    {
        Panel? header = Find<Panel>(form, "pnlHeader");
        Panel? contentHeader = Find<Panel>(form, "pnlContentHeader");
        FlowLayoutPanel? departments = Find<FlowLayoutPanel>(form, "flpDepartments");

        if (header is not null)
        {
            header.BackColor = PrimaryLight;
            header.Height = 96;
        }

        if (contentHeader is not null)
        {
            contentHeader.BackColor = Surface;
            contentHeader.Height = 58;
        }

        if (departments is not null)
        {
            departments.BackColor = Canvas;
            departments.Padding = new Padding(20);
            departments.FlowDirection = FlowDirection.RightToLeft;
            departments.WrapContents = true;

            foreach (Control item in departments.Controls)
            {
                item.BackColor = Surface;
                item.Margin = new Padding(10);
                item.Size = new Size(235, 155);
            }
        }
    }

    private static void LayoutLogin(Form form)
    {
        Panel? header = Find<Panel>(form, "pnlHeader");
        Panel? login = Find<Panel>(form, "pnlLogin");
        Panel? footer = Find<Panel>(form, "pnlFooter");

        if (header is not null)
        {
            header.BackColor = Primary;
            header.Height = 100;
        }

        if (login is not null)
        {
            login.BackColor = Surface;
            login.Padding = new Padding(24);
            login.BorderStyle = BorderStyle.FixedSingle;
        }

        if (footer is not null)
        {
            footer.BackColor = PrimaryLight;
        }
    }

    private static void LayoutSplash(Form form)
    {
        Panel? header = Find<Panel>(form, "pnlHeader");
        Panel? footer = Find<Panel>(form, "pnlFooter");

        if (header is not null)
        {
            header.BackColor = Primary;
        }

        if (footer is not null)
        {
            footer.BackColor = PrimaryLight;
        }
    }

    private static void LayoutPersonnelDashboard(Form form)
    {
        Panel? header = Find<Panel>(form, "pnlHeader");
        FlowLayoutPanel? modules = Find<FlowLayoutPanel>(form, "flpPersonnelModules");

        if (header is not null)
        {
            header.BackColor = PrimaryLight;
            header.Height = 96;
        }

        if (modules is not null)
        {
            modules.BackColor = Canvas;
            modules.Padding = new Padding(20);
            modules.FlowDirection = FlowDirection.RightToLeft;

            foreach (Control module in modules.Controls)
            {
                module.BackColor = Surface;
                module.Margin = new Padding(10);
                module.Size = new Size(235, 155);
            }
        }
    }

    private static void LayoutSoldiers(Form form)
    {
        Panel? header = Find<Panel>(form, "pnlSoldierHeader");
        Panel? actions = Find<Panel>(form, "pnlSoldierActions");
        Label? title = Find<Label>(form, "lblSoldiersTitle");
        Panel? search = Find<Panel>(form, "pnlSoldierSearch");
        Panel? details = Find<Panel>(form, "mpSoldier");
        Panel? listPanel = Find<Panel>(form, "pnlSoldierList");
        ListView? soldiers = Find<ListView>(form, "lvSoldiers");
        SplitContainer? split = Find<SplitContainer>(form, "splitContainerSoldiers");
        StatusStrip? status = Find<StatusStrip>(form, "statusStrip1");

        if (header is not null)
        {
            header.BackColor = PrimaryLight;
            header.BorderStyle = BorderStyle.FixedSingle;
            header.Dock = DockStyle.Top;
            header.Height = 142;
            BuildSoldierHeader(header, title);
        }

        if (title is not null)
        {
            title.Dock = DockStyle.Top;
            title.Height = 67;
            title.BackColor = PrimaryLight;
            title.ForeColor = Text;
            title.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            title.TextAlign = ContentAlignment.MiddleCenter;
            title.Text = "إدارة الجنود\r\nإدارة بيانات الجنود";
        }

        if (actions is not null)
        {
            actions.Dock = DockStyle.Bottom;
            actions.Height = 65;
            actions.Padding = new Padding(14, 10, 14, 10);
            actions.BackColor = Surface;
            actions.BorderStyle = BorderStyle.FixedSingle;
            actions.Resize += (_, _) => ArrangeActionButtons(actions);
            ArrangeActionButtons(actions);
        }

        if (search is not null)
        {
            search.Dock = DockStyle.Top;
            search.Height = 58;
            search.Padding = new Padding(14, 10, 14, 10);
            search.BackColor = Color.FromArgb(248, 252, 247);
            search.BorderStyle = BorderStyle.FixedSingle;
            search.Resize += (_, _) => ArrangeSearchControls(search);
            ArrangeSearchControls(search);

            TextBox? searchTextBox = Find<TextBox>(search, "txtSearch");
            if (searchTextBox is not null)
            {
                searchTextBox.PlaceholderText = "أدخل كلمة البحث هنا...";
            }
        }

        if (status is not null)
        {
            status.Dock = DockStyle.Bottom;
            status.BackColor = Surface;
            status.ForeColor = Text;
            status.SizingGrip = false;

            if (status.Items.Count == 0)
            {
                status.Items.Add("الحالة: جاهز");
                status.Items.Add("     المستخدم: admin");
                status.Items.Add("     الخادم: متصل");
                status.Items.Add("     قاعدة البيانات: MCERP_DB");
            }
        }

        if (split is not null)
        {
            split.Dock = DockStyle.Fill;
            split.Orientation = Orientation.Vertical;
            split.RightToLeft = RightToLeft.No;
            split.BorderStyle = BorderStyle.FixedSingle;
            split.SplitterWidth = 6;
            split.Panel1MinSize = 430;
            split.Panel2MinSize = 350;
            split.FixedPanel = FixedPanel.Panel2;
            split.IsSplitterFixed = false;
            split.SplitterDistance = Math.Max(430, form.ClientSize.Width - 520);

            if (listPanel is not null && listPanel.Parent != split.Panel1)
            {
                split.Panel1.Controls.Add(listPanel);
            }

            if (details is not null && details.Parent != split.Panel2)
            {
                split.Panel2.Controls.Add(details);
            }
        }

        if (listPanel is not null)
        {
            listPanel.Dock = DockStyle.Fill;
            listPanel.Padding = new Padding(8);
            listPanel.BackColor = Canvas;
            listPanel.BorderStyle = BorderStyle.None;
            BuildSoldierListHeader(listPanel);
        }

        if (soldiers is not null)
        {
            soldiers.Dock = DockStyle.Fill;
            soldiers.RightToLeft = RightToLeft.Yes;
            soldiers.RightToLeftLayout = true;
            soldiers.View = View.Details;
            soldiers.FullRowSelect = true;
            soldiers.GridLines = true;
        }

        if (details is not null)
        {
            details.Dock = DockStyle.Fill;
            details.AutoScroll = true;
            details.Padding = new Padding(12);
            details.BackColor = Surface;
            details.BorderStyle = BorderStyle.None;

            foreach (Control section in details.Controls)
            {
                section.Dock = DockStyle.Top;
                section.BackColor = Surface;
            }

            BuildSoldierAccordions(details);
        }

        form.MinimumSize = new Size(1050, 700);
    }

    private static void BuildSoldierHeader(Panel header, Label? title)
    {
        Button? backButton = Find<Button>(header, "btnSoldiersBack");
        if (backButton is null)
        {
            backButton = new Button
            {
                Name = "btnSoldiersBack",
                Text = "←  رجوع",
                Size = new Size(96, 36),
                Location = new Point(14, 15),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            backButton.Click += (_, _) => header.FindForm()?.Close();
            header.Controls.Add(backButton);
        }

        Label? userInfo = Find<Label>(header, "lblSoldiersUserInfo");
        if (userInfo is null)
        {
            userInfo = new Label
            {
                Name = "lblSoldiersUserInfo",
                Text = "المستخدم: admin\r\nالرتبة: مدير النظام",
                Location = new Point(header.ClientSize.Width - 290, 14),
                Size = new Size(220, 42),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Text,
                TextAlign = ContentAlignment.MiddleRight
            };
            header.Controls.Add(userInfo);
        }

        Label? userIcon = Find<Label>(header, "lblSoldiersUserIcon");
        if (userIcon is null)
        {
            userIcon = new Label
            {
                Name = "lblSoldiersUserIcon",
                Text = "♟",
                Location = new Point(header.ClientSize.Width - 62, 15),
                Size = new Size(40, 40),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Font = new Font("Segoe UI Symbol", 26F),
                ForeColor = Color.FromArgb(83, 114, 65),
                TextAlign = ContentAlignment.MiddleCenter
            };
            header.Controls.Add(userIcon);
        }

        if (title is not null)
        {
            title.BringToFront();
            backButton.BringToFront();
            userInfo.BringToFront();
            userIcon.BringToFront();
        }
    }

    private static void BuildSoldierListHeader(Panel listPanel)
    {
        Label? heading = Find<Label>(listPanel, "lblSoldierListTitle");
        if (heading is null)
        {
            heading = new Label
            {
                Name = "lblSoldierListTitle",
                Text = "قائمة الجنود",
                Dock = DockStyle.Top,
                Height = 30,
                BackColor = PrimaryLight,
                ForeColor = Text,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            listPanel.Controls.Add(heading);
            heading.BringToFront();
        }
    }

    private static void BuildSoldierAccordions(Panel details)
    {
        string[] names = { "fraPersonalData", "fraOrganization", "fraJobData", "fraMilitaryData", "fraMilitaryStatus" };
        string[] titles = { "البيانات الشخصية", "البيانات التنظيمية", "البيانات الوظيفية", "البيانات العسكرية", "الحالة العسكرية" };

        for (int index = names.Length - 1; index >= 0; index--)
        {
            Control? section = Find<Control>(details, names[index]);
            if (section is null)
            {
                continue;
            }

            section.Dock = DockStyle.Top;
            section.Margin = Padding.Empty;
            section.Padding = new Padding(12, 38, 12, 12);
            section.BackColor = Color.FromArgb(255, 253, 234);
            section.Height = 34;

            if (section is GroupBox groupBox)
            {
                groupBox.Text = string.Empty;
                groupBox.FlatStyle = FlatStyle.Flat;
            }

            Label? sectionHeader = Find<Label>(section, "hdr" + names[index]);
            if (sectionHeader is null)
            {
                sectionHeader = new Label
                {
                    Name = "hdr" + names[index],
                    Text = "⊕  " + titles[index],
                    Dock = DockStyle.Top,
                    Height = 33,
                    BackColor = Color.FromArgb(255, 253, 234),
                    ForeColor = Text,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleRight,
                    Cursor = Cursors.Hand,
                    Tag = new AccordionState(220)
                };
                sectionHeader.Click += (_, _) => ToggleAccordion(details, section, sectionHeader);
                section.Controls.Add(sectionHeader);
                sectionHeader.BringToFront();
            }

            details.Controls.SetChildIndex(section, 0);
        }
    }

    private static void ToggleAccordion(Panel details, Control selectedSection, Label selectedHeader)
    {
        bool expand = selectedSection.Height <= 34;

        foreach (Control section in details.Controls)
        {
            if (section is not Panel && section is not GroupBox)
            {
                continue;
            }

            Label? header = Find<Label>(section, "hdr" + section.Name);
            if (header is null)
            {
                continue;
            }

            section.Height = ReferenceEquals(section, selectedSection) && expand
                ? ((AccordionState)header.Tag!).ExpandedHeight
                : 34;
            header.Text = (ReferenceEquals(section, selectedSection) && expand ? "⊖  " : "⊕  ") + header.Text[3..];
        }

        selectedHeader.Parent?.PerformLayout();
    }

    private sealed record AccordionState(int ExpandedHeight);

    private static void ArrangeActionButtons(Panel actions)
    {
        int right = actions.ClientSize.Width - 14;
        foreach (string name in new[] { "btnNew", "btnSave", "btnEdit", "btnDelete", "btnCancel", "btnSearch", "btnRefresh" })
        {
            Button? button = Find<Button>(actions, name);
            if (button is null)
            {
                continue;
            }

            button.Size = new Size(104, 38);
            button.Text = name switch
            {
                "btnNew" => "＋  جديد",
                "btnSave" => "▣  حفظ",
                "btnEdit" => "✎  تعديل",
                "btnDelete" => "✖  حذف",
                "btnCancel" => "✕  إلغاء",
                "btnSearch" => "⌕  بحث",
                "btnRefresh" => "⟳  تحديث",
                _ => button.Text
            };
            right -= button.Width;
            button.Location = new Point(right, 13);
            right -= 12;
        }
    }

    private static void ArrangeSearchControls(Panel search)
    {
        Label? label = Find<Label>(search, "lblSearch");
        TextBox? textBox = Find<TextBox>(search, "txtSearch");
        ComboBox? comboBox = Find<ComboBox>(search, "cboSearchBy");
        Button? button = Find<Button>(search, "btnSearchExecute");
        int right = search.ClientSize.Width - 16;

        if (label is not null)
        {
            label.Size = new Size(70, 32);
            right -= label.Width;
            label.Location = new Point(right, 13);
            label.TextAlign = ContentAlignment.MiddleRight;
            right -= 10;
        }

        if (textBox is not null)
        {
            textBox.Size = new Size(310, 32);
            right -= textBox.Width;
            textBox.Location = new Point(right, 13);
            right -= 10;
        }

        if (comboBox is not null)
        {
            comboBox.Size = new Size(185, 32);
            right -= comboBox.Width;
            comboBox.Location = new Point(right, 13);
            right -= 10;
        }

        if (button is not null)
        {
            button.Size = new Size(95, 32);
            right -= button.Width;
            button.Location = new Point(right, 13);
        }
    }

    private static T? Find<T>(Control parent, string name) where T : Control
    {
        Control[] controls = parent.Controls.Find(name, true);
        return controls.Length == 0 ? null : controls[0] as T;
    }
}
