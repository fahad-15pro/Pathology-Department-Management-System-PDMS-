#nullable enable

namespace PDMS_GR1;

public sealed partial class UsersControl : UserControl
{
    private readonly DataAccess da = new DataAccess();
    private readonly int _currentUserId;
    private int _selectedUserId;

    public UsersControl()
        : this(0)
    {
    }

    public UsersControl(int currentUserId)
    {
        _currentUserId = currentUserId;
        InitializeComponent();
        ConfigureSections();
        StyleGrid(usersGrid);
        LoadLookups();
        LoadUsers();
        ResetSelectedFields();
        ResetDoctorFields();
        ResetPatientFields();
        ResetAdminFields();
    }

    private void ConfigureSections()
    {
        ConfigureSelectedSection();
        ConfigureAddSections();
    }

    private void ConfigureSelectedSection()
    {
        selectedGroupBox.Text = "Selected user";
        mainLayout.RowStyles[2].Height = 88F;

        selectedLayout.SuspendLayout();
        selectedLayout.Controls.Clear();
        selectedLayout.ColumnStyles.Clear();
        selectedLayout.RowStyles.Clear();
        selectedLayout.ColumnCount = 2;
        selectedLayout.RowCount = 1;
        selectedLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        selectedLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        selectedLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        ConfigureActionButton(deleteButton, "Delete user", Color.FromArgb(194, 74, 74));
        ConfigureActionButton(refreshButton, "Refresh", Color.Gray);
        deleteButton.Anchor = AnchorStyles.None;
        refreshButton.Anchor = AnchorStyles.None;
        selectedLayout.Controls.Add(deleteButton, 0, 0);
        selectedLayout.Controls.Add(refreshButton, 1, 0);
        selectedLayout.ResumeLayout();
    }

    private void ConfigureAddSections()
    {
        addLayout.SuspendLayout();
        addLayout.Controls.Clear();
        addLayout.ColumnStyles.Clear();
        addLayout.ColumnCount = 3;
        addLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33334F));
        addLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33334F));
        addLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33334F));

        addLayout.Controls.Add(adminGroupBox, 0, 0);
        addLayout.Controls.Add(doctorGroupBox, 1, 0);
        addLayout.Controls.Add(patientGroupBox, 2, 0);

        ConfigureGroupBox(adminGroupBox, "Admin");
        ConfigureGroupBox(doctorGroupBox, "Doctor");
        ConfigureGroupBox(patientGroupBox, "Patient");

        ConfigureAdminSection();
        ConfigureDoctorSection();
        ConfigurePatientSection();

        addLayout.ResumeLayout();
    }

    private void ConfigureAdminSection()
    {
        adminGroupBox.Controls.Clear();
        adminLayout = CreateRoleLayout(6, 34F, 34F, 34F, 34F, 30F, 40F);
        adminGroupBox.Controls.Add(adminLayout);

        ConfigureTextBox(adminNameBox);
        ConfigureTextBox(adminEmailBox);
        ConfigureTextBox(adminPasswordBox, password: true);
        ConfigureTextBox(adminPhoneBox);
        adminActiveBox.AutoSize = true;
        adminActiveBox.Anchor = AnchorStyles.Left;
        adminActiveBox.Text = "Active";
        adminActiveBox.Checked = true;

        AddField(adminLayout, "Name", adminNameBox, 0);
        AddField(adminLayout, "Email", adminEmailBox, 1);
        AddField(adminLayout, "Password", adminPasswordBox, 2);
        AddField(adminLayout, "Phone", adminPhoneBox, 3);
        AddField(adminLayout, "Active", adminActiveBox, 4);
        AddButtonRow(adminLayout, addAdminButton, 5);
        ConfigureActionButton(addAdminButton, "Add admin", Color.FromArgb(18, 118, 140));
    }

    private void ConfigureDoctorSection()
    {
        doctorGroupBox.Controls.Clear();
        doctorLayout = CreateRoleLayout(9, 34F, 34F, 34F, 34F, 34F, 34F, 34F, 30F, 40F);
        doctorGroupBox.Controls.Add(doctorLayout);

        ConfigureTextBox(doctorNameBox);
        ConfigureTextBox(doctorEmailBox);
        ConfigureTextBox(doctorPasswordBox, password: true);
        ConfigureTextBox(doctorPhoneBox);
        ConfigureComboBox(doctorDepartmentBox);
        ConfigureTextBox(doctorSpecializationBox);
        ConfigureTextBox(doctorQualificationBox);
        doctorActiveBox.AutoSize = true;
        doctorActiveBox.Anchor = AnchorStyles.Left;
        doctorActiveBox.Text = "Active";
        doctorActiveBox.Checked = true;

        AddField(doctorLayout, "Name", doctorNameBox, 0);
        AddField(doctorLayout, "Email", doctorEmailBox, 1);
        AddField(doctorLayout, "Password", doctorPasswordBox, 2);
        AddField(doctorLayout, "Phone", doctorPhoneBox, 3);
        AddField(doctorLayout, "Department", doctorDepartmentBox, 4);
        AddField(doctorLayout, "Specialization", doctorSpecializationBox, 5);
        AddField(doctorLayout, "Qualification", doctorQualificationBox, 6);
        AddField(doctorLayout, "Active", doctorActiveBox, 7);
        AddButtonRow(doctorLayout, addDoctorButton, 8);
        ConfigureActionButton(addDoctorButton, "Add doctor", Color.FromArgb(18, 118, 140));
    }

    private void ConfigurePatientSection()
    {
        patientGroupBox.Controls.Clear();
        patientLayout = CreateRoleLayout(10, 34F, 34F, 34F, 34F, 34F, 34F, 34F, 34F, 30F, 40F);
        patientGroupBox.Controls.Add(patientLayout);

        ConfigureTextBox(patientNameBox);
        ConfigureTextBox(patientEmailBox);
        ConfigureTextBox(patientPasswordBox, password: true);
        ConfigureTextBox(patientPhoneBox);
        ConfigureComboBox(patientGenderBox);
        ConfigureComboBox(patientBloodBox);
        ConfigureTextBox(patientAddressBox);
        patientActiveBox.AutoSize = true;
        patientActiveBox.Anchor = AnchorStyles.Left;
        patientActiveBox.Text = "Active";
        patientActiveBox.Checked = true;

        AddField(patientLayout, "Name", patientNameBox, 0);
        AddField(patientLayout, "Email", patientEmailBox, 1);
        AddField(patientLayout, "Password", patientPasswordBox, 2);
        AddField(patientLayout, "Phone", patientPhoneBox, 3);
        AddField(patientLayout, "Gender", patientGenderBox, 4);
        AddField(patientLayout, "DOB", patientDobPicker, 5);
        AddField(patientLayout, "Blood group", patientBloodBox, 6);
        AddField(patientLayout, "Address", patientAddressBox, 7);
        AddField(patientLayout, "Active", patientActiveBox, 8);
        AddButtonRow(patientLayout, addPatientButton, 9);
        ConfigureActionButton(addPatientButton, "Add patient", Color.FromArgb(18, 118, 140));
    }

    private void LoadLookups()
    {
        Safe(() =>
        {
            BindCombo(doctorDepartmentBox, da.GetDepartments(), "DepartmentName", "DepartmentID");
            if (doctorDepartmentBox.Items.Count > 0)
            {
                doctorDepartmentBox.SelectedIndex = -1;
            }
        });
    }

    private void LoadUsers(string searchText = "")
    {
        Safe(() =>
        {
            usersGrid.DataSource = da.GetUsers(searchText);
            FormatUsersGrid();
            usersGrid.ClearSelection();
            _selectedUserId = 0;
            ResetSelectedFields();
        });
    }

    private void UsersGrid_SelectionChanged(object sender, EventArgs e)
    {
        if (usersGrid.CurrentRow is null || usersGrid.CurrentRow.IsNewRow)
        {
            _selectedUserId = 0;
            return;
        }

        _selectedUserId = Convert.ToInt32(usersGrid.CurrentRow.Cells["UserID"].Value);
        selectedRoleBox.Text = usersGrid.CurrentRow.Cells["RoleName"].Value?.ToString();
        selectedNameBox.Text = usersGrid.CurrentRow.Cells["Name"].Value?.ToString();
        selectedEmailBox.Text = usersGrid.CurrentRow.Cells["Email"].Value?.ToString();
        selectedPhoneBox.Text = usersGrid.CurrentRow.Cells["Phone"].Value?.ToString();
        selectedActiveBox.Checked = Convert.ToBoolean(usersGrid.CurrentRow.Cells["IsActive"].Value);
    }

    private void AddDoctorButton_Click(object sender, EventArgs e)
    {
        Safe(() =>
        {
            ValidateDoctorInputs();

            int departmentId = 0;
            if (doctorDepartmentBox.SelectedValue != null)
            {
                departmentId = SelectedComboId(doctorDepartmentBox);
            }

            var userId = da.AddUser(
                "Doctor",
                doctorNameBox.Text,
                doctorEmailBox.Text,
                doctorPasswordBox.Text,
                doctorPhoneBox.Text,
                departmentId,
                doctorSpecializationBox.Text,
                doctorQualificationBox.Text,
                string.Empty,
                default,
                string.Empty,
                string.Empty);

            da.UpdateUserActive(userId, doctorActiveBox.Checked);
            MessageBox.Show("Doctor account created.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ResetDoctorFields();
            LoadUsers(searchBox.Text);
        });
    }

    private void AddPatientButton_Click(object sender, EventArgs e)
    {
        Safe(() =>
        {
            ValidatePatientInputs();

            var userId = da.AddUser(
                "Patient",
                patientNameBox.Text,
                patientEmailBox.Text,
                patientPasswordBox.Text,
                patientPhoneBox.Text,
                0,
                string.Empty,
                string.Empty,
                patientGenderBox.Text,
                patientDobPicker.Value.Date,
                patientAddressBox.Text,
                patientBloodBox.Text);

            da.UpdateUserActive(userId, patientActiveBox.Checked);
            MessageBox.Show("Patient account created.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ResetPatientFields();
            LoadUsers(searchBox.Text);
        });
    }

    private void AddAdminButton_Click(object sender, EventArgs e)
    {
        Safe(() =>
        {
            ValidateAdminInputs();

            var userId = da.AddUser(
                "Admin",
                adminNameBox.Text,
                adminEmailBox.Text,
                adminPasswordBox.Text,
                adminPhoneBox.Text,
                0,
                string.Empty,
                string.Empty,
                string.Empty,
                default,
                string.Empty,
                string.Empty);

            da.UpdateUserActive(userId, adminActiveBox.Checked);
            MessageBox.Show("Admin account created.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ResetAdminFields();
            LoadUsers(searchBox.Text);
        });
    }

    private void DeleteButton_Click(object sender, EventArgs e)
    {
        Safe(() =>
        {
            if (_selectedUserId <= 0)
            {
                throw new InvalidOperationException("Please select a user first.");
            }

            if (_selectedUserId == _currentUserId)
            {
                throw new InvalidOperationException("You cannot delete your own login.");
            }

            var roleName = usersGrid.CurrentRow?.Cells["RoleName"].Value?.ToString();
            var name = usersGrid.CurrentRow?.Cells["Name"].Value?.ToString();
            var answer = MessageBox.Show(
                $"Delete {roleName} account '{name}' and all linked records?",
                "Confirm delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            da.DeleteUser(_selectedUserId);
            LoadUsers(searchBox.Text);
        });
    }

    private void RefreshButton_Click(object sender, EventArgs e)
    {
        LoadLookups();
        LoadUsers(searchBox.Text);
        ResetDoctorFields();
        ResetPatientFields();
        ResetAdminFields();
    }

    private void SearchButton_Click(object sender, EventArgs e) => LoadUsers(searchBox.Text);

    private void ClearSearchButton_Click(object sender, EventArgs e)
    {
        searchBox.Clear();
        LoadUsers();
    }

    private void FormatUsersGrid()
    {
        if (usersGrid.DataSource is null || usersGrid.Columns.Count == 0)
        {
            return;
        }

        HideColumn("UserID");
        RenameColumn("RoleName", "Role");
        RenameColumn("IsActive", "Active");
        RenameColumn("CreatedAt", "Created");
    }

    private void ResetSelectedFields()
    {
        _selectedUserId = 0;
        selectedRoleBox.Clear();
        selectedNameBox.Clear();
        selectedEmailBox.Clear();
        selectedPhoneBox.Clear();
        selectedActiveBox.Checked = false;
    }

    private void ResetDoctorFields()
    {
        doctorNameBox.Clear();
        doctorEmailBox.Clear();
        doctorPasswordBox.Clear();
        doctorPhoneBox.Clear();
        doctorSpecializationBox.Clear();
        doctorQualificationBox.Clear();
        doctorActiveBox.Checked = true;

        if (doctorDepartmentBox.Items.Count > 0)
        {
            doctorDepartmentBox.SelectedIndex = -1;
        }
    }

    private void ResetPatientFields()
    {
        patientNameBox.Clear();
        patientEmailBox.Clear();
        patientPasswordBox.Clear();
        patientPhoneBox.Clear();
        patientGenderBox.SelectedIndex = 0;
        patientDobPicker.Value = DateTime.Today.AddYears(-20);
        patientBloodBox.SelectedIndex = 0;
        patientAddressBox.Clear();
        patientActiveBox.Checked = true;
    }

    private void ResetAdminFields()
    {
        adminNameBox.Clear();
        adminEmailBox.Clear();
        adminPasswordBox.Clear();
        adminPhoneBox.Clear();
        adminActiveBox.Checked = true;
    }

    private void ValidateDoctorInputs()
    {
        RequireText(doctorNameBox.Text, "Doctor name");
        RequireText(doctorEmailBox.Text, "Doctor email");
        RequireText(doctorPasswordBox.Text, "Doctor password");
        RequireText(doctorPhoneBox.Text, "Doctor phone");
        RequireText(doctorSpecializationBox.Text, "Specialization");
        RequireText(doctorQualificationBox.Text, "Qualification");

        if (doctorDepartmentBox.SelectedValue is null)
        {
            throw new InvalidOperationException("Please select a department.");
        }
    }

    private void ValidatePatientInputs()
    {
        RequireText(patientNameBox.Text, "Patient name");
        RequireText(patientEmailBox.Text, "Patient email");
        RequireText(patientPasswordBox.Text, "Patient password");
        RequireText(patientPhoneBox.Text, "Patient phone");
        RequireText(patientGenderBox.Text, "Gender");
        RequireText(patientBloodBox.Text, "Blood group");
        RequireText(patientAddressBox.Text, "Address");
    }

    private void ValidateAdminInputs()
    {
        RequireText(adminNameBox.Text, "Admin name");
        RequireText(adminEmailBox.Text, "Admin email");
        RequireText(adminPasswordBox.Text, "Admin password");
        RequireText(adminPhoneBox.Text, "Admin phone");
    }

    private static void RequireText(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(fieldName + " is required.");
        }
    }

    private void HideColumn(string name)
    {
        var column = usersGrid.Columns[name];
        if (column is not null)
        {
            column.Visible = false;
        }
    }

    private void RenameColumn(string name, string header)
    {
        var column = usersGrid.Columns[name];
        if (column is not null)
        {
            column.HeaderText = header;
        }
    }

    private void Safe(Action action)
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            action();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "PDMS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void BindCombo(ComboBox combo, System.Data.DataTable table, string displayMember, string valueMember)
    {
        combo.DataSource = table;
        combo.DisplayMember = displayMember;
        combo.ValueMember = valueMember;
        if (combo.Items.Count > 0)
        {
            combo.SelectedIndex = 0;
        }
    }

    private int SelectedComboId(ComboBox combo)
    {
        if (combo.SelectedValue is null)
        {
            throw new InvalidOperationException("Please select an item.");
        }

        return Convert.ToInt32(combo.SelectedValue);
    }

    private void StyleGrid(DataGridView grid)
    {
        grid.AutoGenerateColumns = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersHeight = 32;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.RowTemplate.Height = 28;
        grid.RowHeadersWidth = 28;
        grid.GridColor = Color.FromArgb(215, 223, 228);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 251, 252);
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(226, 238, 243);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(24, 38, 45);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(18, 118, 140);
        grid.DefaultCellStyle.SelectionForeColor = Color.White;
    }
}


