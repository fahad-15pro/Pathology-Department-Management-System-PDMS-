#nullable enable

namespace PDMS_GR1;

partial class UsersControl
{
    private System.ComponentModel.IContainer? components;
    private TableLayoutPanel mainLayout = null!;
    private Panel searchPanel = null!;
    private Label searchLabel = null!;
    private TextBox searchBox = null!;
    private Button searchButton = null!;
    private Button clearSearchButton = null!;
    private DataGridView usersGrid = null!;
    private GroupBox selectedGroupBox = null!;
    private TableLayoutPanel selectedLayout = null!;
    private TextBox selectedRoleBox = null!;
    private TextBox selectedNameBox = null!;
    private TextBox selectedEmailBox = null!;
    private TextBox selectedPhoneBox = null!;
    private CheckBox selectedActiveBox = null!;
    private Button deleteButton = null!;
    private Button refreshButton = null!;
    private Label addTitleLabel = null!;
    private TableLayoutPanel addLayout = null!;
    private GroupBox doctorGroupBox = null!;
    private TableLayoutPanel doctorLayout = null!;
    private TextBox doctorNameBox = null!;
    private TextBox doctorEmailBox = null!;
    private TextBox doctorPasswordBox = null!;
    private TextBox doctorPhoneBox = null!;
    private ComboBox doctorDepartmentBox = null!;
    private TextBox doctorSpecializationBox = null!;
    private TextBox doctorQualificationBox = null!;
    private CheckBox doctorActiveBox = null!;
    private Button addDoctorButton = null!;
    private GroupBox patientGroupBox = null!;
    private TableLayoutPanel patientLayout = null!;
    private TextBox patientNameBox = null!;
    private TextBox patientEmailBox = null!;
    private TextBox patientPasswordBox = null!;
    private TextBox patientPhoneBox = null!;
    private ComboBox patientGenderBox = null!;
    private DateTimePicker patientDobPicker = null!;
    private ComboBox patientBloodBox = null!;
    private TextBox patientAddressBox = null!;
    private CheckBox patientActiveBox = null!;
    private Button addPatientButton = null!;
    private GroupBox adminGroupBox = null!;
    private TableLayoutPanel adminLayout = null!;
    private TextBox adminNameBox = null!;
    private TextBox adminEmailBox = null!;
    private TextBox adminPasswordBox = null!;
    private TextBox adminPhoneBox = null!;
    private CheckBox adminActiveBox = null!;
    private Button addAdminButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        mainLayout = new TableLayoutPanel();
        searchPanel = new Panel();
        searchLabel = new Label();
        searchBox = new TextBox();
        searchButton = new Button();
        clearSearchButton = new Button();
        usersGrid = new DataGridView();
        selectedGroupBox = new GroupBox();
        selectedLayout = new TableLayoutPanel();
        selectedActiveBox = new CheckBox();
        deleteButton = new Button();
        refreshButton = new Button();
        addTitleLabel = new Label();
        addLayout = new TableLayoutPanel();
        doctorGroupBox = new GroupBox();
        doctorLayout = new TableLayoutPanel();
        patientGroupBox = new GroupBox();
        patientLayout = new TableLayoutPanel();
        adminGroupBox = new GroupBox();
        adminLayout = new TableLayoutPanel();
        selectedRoleBox = new TextBox();
        selectedNameBox = new TextBox();
        selectedEmailBox = new TextBox();
        selectedPhoneBox = new TextBox();
        doctorNameBox = new TextBox();
        doctorEmailBox = new TextBox();
        doctorPasswordBox = new TextBox();
        doctorPhoneBox = new TextBox();
        doctorDepartmentBox = new ComboBox();
        doctorSpecializationBox = new TextBox();
        doctorQualificationBox = new TextBox();
        doctorActiveBox = new CheckBox();
        addDoctorButton = new Button();
        patientNameBox = new TextBox();
        patientEmailBox = new TextBox();
        patientPasswordBox = new TextBox();
        patientPhoneBox = new TextBox();
        patientGenderBox = new ComboBox();
        patientDobPicker = new DateTimePicker();
        patientBloodBox = new ComboBox();
        patientAddressBox = new TextBox();
        patientActiveBox = new CheckBox();
        addPatientButton = new Button();
        adminNameBox = new TextBox();
        adminEmailBox = new TextBox();
        adminPasswordBox = new TextBox();
        adminPhoneBox = new TextBox();
        adminActiveBox = new CheckBox();
        addAdminButton = new Button();
        mainLayout.SuspendLayout();
        searchPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)usersGrid).BeginInit();
        selectedGroupBox.SuspendLayout();
        selectedLayout.SuspendLayout();
        addLayout.SuspendLayout();
        doctorGroupBox.SuspendLayout();
        patientGroupBox.SuspendLayout();
        adminGroupBox.SuspendLayout();
        SuspendLayout();
        // 
        // mainLayout
        // 
        mainLayout.ColumnCount = 1;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.Controls.Add(searchPanel, 0, 0);
        mainLayout.Controls.Add(usersGrid, 0, 1);
        mainLayout.Controls.Add(selectedGroupBox, 0, 2);
        mainLayout.Controls.Add(addTitleLabel, 0, 3);
        mainLayout.Controls.Add(addLayout, 0, 4);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Location = new Point(16, 16);
        mainLayout.Name = "mainLayout";
        mainLayout.RowCount = 5;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 220F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.Size = new Size(1497, 841);
        mainLayout.TabIndex = 0;
        // 
        // searchPanel
        // 
        searchPanel.Controls.Add(searchLabel);
        searchPanel.Controls.Add(searchBox);
        searchPanel.Controls.Add(searchButton);
        searchPanel.Controls.Add(clearSearchButton);
        searchPanel.Dock = DockStyle.Fill;
        searchPanel.Location = new Point(0, 0);
        searchPanel.Margin = new Padding(0, 0, 0, 6);
        searchPanel.Name = "searchPanel";
        searchPanel.Size = new Size(1497, 34);
        searchPanel.TabIndex = 0;
        // 
        // searchLabel
        // 
        searchLabel.AutoSize = true;
        searchLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        searchLabel.ForeColor = Color.FromArgb(24, 38, 45);
        searchLabel.Location = new Point(4, 10);
        searchLabel.Name = "searchLabel";
        searchLabel.Size = new Size(45, 15);
        searchLabel.TabIndex = 0;
        searchLabel.Text = "Search";
        // 
        // searchBox
        // 
        searchBox.Location = new Point(80, 6);
        searchBox.Name = "searchBox";
        searchBox.Size = new Size(260, 23);
        searchBox.TabIndex = 1;
        // 
        // searchButton
        // 
        searchButton.BackColor = Color.FromArgb(18, 118, 140);
        searchButton.FlatStyle = FlatStyle.Flat;
        searchButton.ForeColor = Color.White;
        searchButton.Location = new Point(360, 4);
        searchButton.Name = "searchButton";
        searchButton.Size = new Size(90, 28);
        searchButton.TabIndex = 2;
        searchButton.Text = "Search";
        searchButton.UseVisualStyleBackColor = false;
        searchButton.Click += SearchButton_Click;
        // 
        // clearSearchButton
        // 
        clearSearchButton.BackColor = Color.Gray;
        clearSearchButton.FlatStyle = FlatStyle.Flat;
        clearSearchButton.ForeColor = Color.White;
        clearSearchButton.Location = new Point(460, 4);
        clearSearchButton.Name = "clearSearchButton";
        clearSearchButton.Size = new Size(90, 28);
        clearSearchButton.TabIndex = 3;
        clearSearchButton.Text = "Reset";
        clearSearchButton.UseVisualStyleBackColor = false;
        clearSearchButton.Click += ClearSearchButton_Click;
        // 
        // usersGrid
        // 
        usersGrid.Dock = DockStyle.Fill;
        usersGrid.Location = new Point(0, 40);
        usersGrid.Margin = new Padding(0, 0, 0, 8);
        usersGrid.Name = "usersGrid";
        usersGrid.Size = new Size(1497, 212);
        usersGrid.TabIndex = 1;
        usersGrid.SelectionChanged += UsersGrid_SelectionChanged;
        // 
        // selectedGroupBox
        // 
        selectedGroupBox.Controls.Add(selectedLayout);
        selectedGroupBox.Dock = DockStyle.Fill;
        selectedGroupBox.Location = new Point(0, 260);
        selectedGroupBox.Margin = new Padding(0, 0, 0, 8);
        selectedGroupBox.Name = "selectedGroupBox";
        selectedGroupBox.Size = new Size(1497, 108);
        selectedGroupBox.TabIndex = 2;
        selectedGroupBox.TabStop = false;
        selectedGroupBox.Text = "Selected user";
        // 
        // selectedLayout
        // 
        selectedLayout.ColumnCount = 2;
        selectedLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        selectedLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        selectedLayout.Controls.Add(deleteButton, 0, 0);
        selectedLayout.Controls.Add(refreshButton, 1, 0);
        selectedLayout.Dock = DockStyle.Fill;
        selectedLayout.Location = new Point(3, 19);
        selectedLayout.Margin = new Padding(8);
        selectedLayout.Name = "selectedLayout";
        selectedLayout.RowCount = 1;
        selectedLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        selectedLayout.Size = new Size(1491, 86);
        selectedLayout.TabIndex = 0;
        // 
        // deleteButton
        // 
        deleteButton.Anchor = AnchorStyles.None;
        deleteButton.Location = new Point(708, 31);
        deleteButton.Name = "deleteButton";
        deleteButton.Size = new Size(120, 32);
        deleteButton.TabIndex = 1;
        deleteButton.Click += DeleteButton_Click;
        // 
        // refreshButton
        // 
        refreshButton.Anchor = AnchorStyles.None;
        refreshButton.BackColor = Color.Gray;
        refreshButton.FlatStyle = FlatStyle.Flat;
        refreshButton.ForeColor = Color.White;
        refreshButton.Location = new Point(746, 31);
        refreshButton.Name = "refreshButton";
        refreshButton.Size = new Size(120, 32);
        refreshButton.TabIndex = 2;
        refreshButton.Text = "Refresh";
        refreshButton.UseVisualStyleBackColor = false;
        refreshButton.Click += RefreshButton_Click;
        // 
        // addTitleLabel
        // 
        addTitleLabel.AutoSize = true;
        addTitleLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        addTitleLabel.ForeColor = Color.FromArgb(24, 38, 45);
        addTitleLabel.Location = new Point(0, 378);
        addTitleLabel.Margin = new Padding(0, 2, 0, 4);
        addTitleLabel.Name = "addTitleLabel";
        addTitleLabel.Size = new Size(83, 21);
        addTitleLabel.TabIndex = 3;
        addTitleLabel.Text = "Add users";
        // 
        // addLayout
        // 
        addLayout.ColumnCount = 3;
        addLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33334F));
        addLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33334F));
        addLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33334F));
        addLayout.Controls.Add(adminGroupBox, 0, 0);
        addLayout.Controls.Add(doctorGroupBox, 1, 0);
        addLayout.Controls.Add(patientGroupBox, 2, 0);
        addLayout.Dock = DockStyle.Fill;
        addLayout.Location = new Point(0, 404);
        addLayout.Margin = new Padding(0);
        addLayout.Name = "addLayout";
        addLayout.RowCount = 1;
        addLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        addLayout.Size = new Size(1497, 437);
        addLayout.TabIndex = 4;
        // 
        // doctorGroupBox
        // 
        doctorGroupBox.Controls.Add(doctorLayout);
        doctorGroupBox.Location = new Point(3, 3);
        doctorGroupBox.Name = "doctorGroupBox";
        doctorGroupBox.Size = new Size(200, 100);
        doctorGroupBox.TabIndex = 0;
        doctorGroupBox.TabStop = false;
        // 
        // doctorLayout
        // 
        doctorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
        doctorLayout.Location = new Point(0, 0);
        doctorLayout.Name = "doctorLayout";
        doctorLayout.Size = new Size(200, 100);
        doctorLayout.TabIndex = 0;
        // 
        // patientGroupBox
        // 
        patientGroupBox.Controls.Add(patientLayout);
        patientGroupBox.Location = new Point(502, 3);
        patientGroupBox.Name = "patientGroupBox";
        patientGroupBox.Size = new Size(200, 100);
        patientGroupBox.TabIndex = 1;
        patientGroupBox.TabStop = false;
        // 
        // patientLayout
        // 
        patientLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
        patientLayout.Location = new Point(0, 0);
        patientLayout.Name = "patientLayout";
        patientLayout.Size = new Size(200, 100);
        patientLayout.TabIndex = 0;
        // 
        // adminGroupBox
        // 
        adminGroupBox.Controls.Add(adminLayout);
        adminGroupBox.Location = new Point(1001, 3);
        adminGroupBox.Name = "adminGroupBox";
        adminGroupBox.Size = new Size(200, 100);
        adminGroupBox.TabIndex = 2;
        adminGroupBox.TabStop = false;
        // 
        // adminLayout
        // 
        adminLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
        adminLayout.Location = new Point(0, 0);
        adminLayout.Name = "adminLayout";
        adminLayout.Size = new Size(200, 100);
        adminLayout.TabIndex = 0;
        // 
        // selectedRoleBox
        // 
        selectedRoleBox.Location = new Point(0, 0);
        selectedRoleBox.Name = "selectedRoleBox";
        selectedRoleBox.Size = new Size(100, 23);
        selectedRoleBox.TabIndex = 0;
        // 
        // selectedNameBox
        // 
        selectedNameBox.Location = new Point(0, 0);
        selectedNameBox.Name = "selectedNameBox";
        selectedNameBox.Size = new Size(100, 23);
        selectedNameBox.TabIndex = 0;
        // 
        // selectedEmailBox
        // 
        selectedEmailBox.Location = new Point(0, 0);
        selectedEmailBox.Name = "selectedEmailBox";
        selectedEmailBox.Size = new Size(100, 23);
        selectedEmailBox.TabIndex = 0;
        // 
        // selectedPhoneBox
        // 
        selectedPhoneBox.Location = new Point(0, 0);
        selectedPhoneBox.Name = "selectedPhoneBox";
        selectedPhoneBox.Size = new Size(100, 23);
        selectedPhoneBox.TabIndex = 0;
        // 
        // doctorNameBox
        // 
        doctorNameBox.Location = new Point(0, 0);
        doctorNameBox.Name = "doctorNameBox";
        doctorNameBox.Size = new Size(100, 23);
        doctorNameBox.TabIndex = 0;
        // 
        // doctorEmailBox
        // 
        doctorEmailBox.Location = new Point(0, 0);
        doctorEmailBox.Name = "doctorEmailBox";
        doctorEmailBox.Size = new Size(100, 23);
        doctorEmailBox.TabIndex = 0;
        // 
        // doctorPasswordBox
        // 
        doctorPasswordBox.Location = new Point(0, 0);
        doctorPasswordBox.Name = "doctorPasswordBox";
        doctorPasswordBox.Size = new Size(100, 23);
        doctorPasswordBox.TabIndex = 0;
        // 
        // doctorPhoneBox
        // 
        doctorPhoneBox.Location = new Point(0, 0);
        doctorPhoneBox.Name = "doctorPhoneBox";
        doctorPhoneBox.Size = new Size(100, 23);
        doctorPhoneBox.TabIndex = 0;
        // 
        // doctorDepartmentBox
        // 
        doctorDepartmentBox.Location = new Point(0, 0);
        doctorDepartmentBox.Name = "doctorDepartmentBox";
        doctorDepartmentBox.Size = new Size(121, 23);
        doctorDepartmentBox.TabIndex = 0;
        // 
        // doctorSpecializationBox
        // 
        doctorSpecializationBox.Location = new Point(0, 0);
        doctorSpecializationBox.Name = "doctorSpecializationBox";
        doctorSpecializationBox.Size = new Size(100, 23);
        doctorSpecializationBox.TabIndex = 0;
        // 
        // doctorQualificationBox
        // 
        doctorQualificationBox.Location = new Point(0, 0);
        doctorQualificationBox.Name = "doctorQualificationBox";
        doctorQualificationBox.Size = new Size(100, 23);
        doctorQualificationBox.TabIndex = 0;
        // 
        // doctorActiveBox
        // 
        doctorActiveBox.Anchor = AnchorStyles.Left;
        doctorActiveBox.AutoSize = true;
        doctorActiveBox.Checked = true;
        doctorActiveBox.CheckState = CheckState.Checked;
        doctorActiveBox.Location = new Point(0, 0);
        doctorActiveBox.Margin = new Padding(3, 7, 0, 0);
        doctorActiveBox.Name = "doctorActiveBox";
        doctorActiveBox.Size = new Size(104, 24);
        doctorActiveBox.TabIndex = 0;
        doctorActiveBox.Text = "Active";
        // 
        // addDoctorButton
        // 
        addDoctorButton.Location = new Point(0, 0);
        addDoctorButton.Name = "addDoctorButton";
        addDoctorButton.Size = new Size(75, 23);
        addDoctorButton.TabIndex = 0;
        addDoctorButton.Click += AddDoctorButton_Click;
        // 
        // patientNameBox
        // 
        patientNameBox.Location = new Point(0, 0);
        patientNameBox.Name = "patientNameBox";
        patientNameBox.Size = new Size(100, 23);
        patientNameBox.TabIndex = 0;
        // 
        // patientEmailBox
        // 
        patientEmailBox.Location = new Point(0, 0);
        patientEmailBox.Name = "patientEmailBox";
        patientEmailBox.Size = new Size(100, 23);
        patientEmailBox.TabIndex = 0;
        // 
        // patientPasswordBox
        // 
        patientPasswordBox.Location = new Point(0, 0);
        patientPasswordBox.Name = "patientPasswordBox";
        patientPasswordBox.Size = new Size(100, 23);
        patientPasswordBox.TabIndex = 0;
        // 
        // patientPhoneBox
        // 
        patientPhoneBox.Location = new Point(0, 0);
        patientPhoneBox.Name = "patientPhoneBox";
        patientPhoneBox.Size = new Size(100, 23);
        patientPhoneBox.TabIndex = 0;
        // 
        // patientGenderBox
        // 
        patientGenderBox.Items.AddRange(new object[] { "Female", "Male", "Other" });
        patientGenderBox.Location = new Point(0, 0);
        patientGenderBox.Name = "patientGenderBox";
        patientGenderBox.Size = new Size(121, 23);
        patientGenderBox.TabIndex = 0;
        // 
        // patientDobPicker
        // 
        patientDobPicker.Format = DateTimePickerFormat.Short;
        patientDobPicker.Location = new Point(0, 0);
        patientDobPicker.Name = "patientDobPicker";
        patientDobPicker.Size = new Size(200, 23);
        patientDobPicker.TabIndex = 0;
        patientDobPicker.Value = new DateTime(2006, 5, 17, 0, 0, 0, 0);
        // 
        // patientBloodBox
        // 
        patientBloodBox.Items.AddRange(new object[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
        patientBloodBox.Location = new Point(0, 0);
        patientBloodBox.Name = "patientBloodBox";
        patientBloodBox.Size = new Size(121, 23);
        patientBloodBox.TabIndex = 0;
        // 
        // patientAddressBox
        // 
        patientAddressBox.Location = new Point(0, 0);
        patientAddressBox.Name = "patientAddressBox";
        patientAddressBox.Size = new Size(100, 23);
        patientAddressBox.TabIndex = 0;
        // 
        // patientActiveBox
        // 
        patientActiveBox.Anchor = AnchorStyles.Left;
        patientActiveBox.AutoSize = true;
        patientActiveBox.Checked = true;
        patientActiveBox.CheckState = CheckState.Checked;
        patientActiveBox.Location = new Point(0, 0);
        patientActiveBox.Margin = new Padding(3, 7, 0, 0);
        patientActiveBox.Name = "patientActiveBox";
        patientActiveBox.Size = new Size(104, 24);
        patientActiveBox.TabIndex = 0;
        patientActiveBox.Text = "Active";
        // 
        // addPatientButton
        // 
        addPatientButton.Location = new Point(0, 0);
        addPatientButton.Name = "addPatientButton";
        addPatientButton.Size = new Size(75, 23);
        addPatientButton.TabIndex = 0;
        addPatientButton.Click += AddPatientButton_Click;
        // 
        // adminNameBox
        // 
        adminNameBox.Location = new Point(0, 0);
        adminNameBox.Name = "adminNameBox";
        adminNameBox.Size = new Size(100, 23);
        adminNameBox.TabIndex = 0;
        // 
        // adminEmailBox
        // 
        adminEmailBox.Location = new Point(0, 0);
        adminEmailBox.Name = "adminEmailBox";
        adminEmailBox.Size = new Size(100, 23);
        adminEmailBox.TabIndex = 0;
        // 
        // adminPasswordBox
        // 
        adminPasswordBox.Location = new Point(0, 0);
        adminPasswordBox.Name = "adminPasswordBox";
        adminPasswordBox.Size = new Size(100, 23);
        adminPasswordBox.TabIndex = 0;
        // 
        // adminPhoneBox
        // 
        adminPhoneBox.Location = new Point(0, 0);
        adminPhoneBox.Name = "adminPhoneBox";
        adminPhoneBox.Size = new Size(100, 23);
        adminPhoneBox.TabIndex = 0;
        // 
        // adminActiveBox
        // 
        adminActiveBox.Anchor = AnchorStyles.Left;
        adminActiveBox.AutoSize = true;
        adminActiveBox.Checked = true;
        adminActiveBox.CheckState = CheckState.Checked;
        adminActiveBox.Location = new Point(0, 0);
        adminActiveBox.Margin = new Padding(3, 7, 0, 0);
        adminActiveBox.Name = "adminActiveBox";
        adminActiveBox.Size = new Size(104, 24);
        adminActiveBox.TabIndex = 0;
        adminActiveBox.Text = "Active";
        // 
        // addAdminButton
        // 
        addAdminButton.Location = new Point(0, 0);
        addAdminButton.Name = "addAdminButton";
        addAdminButton.Size = new Size(75, 23);
        addAdminButton.TabIndex = 0;
        addAdminButton.Click += AddAdminButton_Click;
        // 
        // UsersControl
        // 
        BackColor = Color.FromArgb(244, 248, 250);
        Controls.Add(mainLayout);
        Name = "UsersControl";
        Padding = new Padding(16);
        Size = new Size(1529, 873);
        mainLayout.ResumeLayout(false);
        mainLayout.PerformLayout();
        searchPanel.ResumeLayout(false);
        searchPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)usersGrid).EndInit();
        selectedGroupBox.ResumeLayout(false);
        selectedLayout.ResumeLayout(false);
        selectedLayout.PerformLayout();
        addLayout.ResumeLayout(false);
        doctorGroupBox.ResumeLayout(false);
        patientGroupBox.ResumeLayout(false);
        adminGroupBox.ResumeLayout(false);
        ResumeLayout(false);
    }

    private static void ConfigureGroupBox(GroupBox groupBox, string title)
    {
        groupBox.Dock = DockStyle.Fill;
        groupBox.Margin = new Padding(0, 0, 12, 0);
        groupBox.Padding = new Padding(8);
        groupBox.Text = title;
    }

    private static TableLayoutPanel CreateRoleLayout(int rowCount, params float[] rowHeights)
    {
        var layout = new TableLayoutPanel
        {
            ColumnCount = 2,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };

        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowCount = rowCount;

        foreach (var height in rowHeights)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        }

        return layout;
    }

    private static void AddField(TableLayoutPanel layout, string labelText, Control control, int row)
    {
        var label = new Label
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(24, 38, 45),
            Margin = new Padding(0, 6, 0, 0),
            Text = labelText
        };

        control.Dock = DockStyle.Fill;
        control.Margin = new Padding(0, 2, 0, 0);

        layout.Controls.Add(label, 0, row);
        layout.Controls.Add(control, 1, row);
    }

    private static void AddButtonRow(TableLayoutPanel layout, Button button, int row)
    {
        button.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        button.Margin = new Padding(0, 4, 0, 0);
        layout.Controls.Add(button, 1, row);
    }

    private static void AddSelectedField(TableLayoutPanel layout, string labelText, Control control, int column)
    {
        var label = new Label
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(24, 38, 45),
            Margin = new Padding(0, 0, 0, 2),
            Text = labelText
        };

        control.Dock = DockStyle.Fill;
        control.Margin = new Padding(0, 0, 8, 0);

        layout.Controls.Add(label, column, 0);
        layout.Controls.Add(control, column, 1);
    }

    private static void ConfigureTextBox(TextBox box, bool readOnly = false, bool multiline = false, bool password = false)
    {
        box.BorderStyle = BorderStyle.FixedSingle;
        box.ReadOnly = readOnly;
        box.Multiline = multiline;
        box.UseSystemPasswordChar = password;
        if (readOnly)
        {
            box.BackColor = Color.WhiteSmoke;
        }
    }

    private static void ConfigureComboBox(ComboBox comboBox)
    {
        comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
    }

    private static void ConfigureActionButton(Button button, string text, Color color)
    {
        button.BackColor = color;
        button.FlatStyle = FlatStyle.Flat;
        button.ForeColor = Color.White;
        button.Size = new Size(104, 28);
        button.Text = text;
        button.UseVisualStyleBackColor = false;
    }
}

