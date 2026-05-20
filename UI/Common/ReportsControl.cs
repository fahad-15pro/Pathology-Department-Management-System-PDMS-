namespace PDMS_GR1;

public sealed partial class ReportsControl : UserControl
{
    private readonly DataAccess da = new DataAccess();
    private int _userId;
    private string _roleName = string.Empty;
    private int _selectedReportId;

    public ReportsControl()
    {
        InitializeComponent();
        ConfigureButtons();
        ResetEditorFields(clearAppointment: false);
        StyleGrid(reportsGrid);
        StyleGrid(detailsGrid);
    }

    public ReportsControl(int userId, string roleName) : this()
    {
        _userId = userId;
        _roleName = roleName;
        ConfigureForRole();
        LoadReports();
    }

    private void ConfigureForRole()
    {
        if (_roleName == "Doctor")
        {
            editorTitleLabel.Visible = true;
            editorPanel.Visible = true;
            mainLayout.RowStyles[4].Height = 132F;

            LoadDoctorLookups(selectFirstAppointment: true);
        }
        else if (_roleName == "Admin")
        {
            mainLayout.RowStyles[4].Height = 0F;
            approveButton.Visible = true;
            rejectButton.Visible = true;
        }
        else
        {
            mainLayout.RowStyles[4].Height = 0F;
        }
    }

    private void LoadReports()
    {
        Safe(() =>
        {
            reportsGrid.DataSource = da.GetReports(_userId, _roleName);
            FormatReportsGrid();

            if (reportsGrid.Rows.Count == 0)
            {
                _selectedReportId = 0;
                detailsGrid.DataSource = null;
                ResetEditorFields(clearAppointment: false);
            }
        });
    }

    private void ReportsGrid_SelectionChanged(object sender, EventArgs e)
    {
        if (reportsGrid.CurrentRow is null || reportsGrid.CurrentRow.IsNewRow)
        {
            return;
        }

        _selectedReportId = Convert.ToInt32(reportsGrid.CurrentRow.Cells["ReportID"].Value);
        detailsGrid.DataSource = da.GetReportDetails(_selectedReportId);
        FormatDetailsGrid();

        if (_roleName == "Doctor")
        {
            object appointmentIdValue = reportsGrid.CurrentRow.Cells["AppointmentID"].Value;
            if (appointmentIdValue != null && appointmentIdValue != DBNull.Value)
            {
                appointmentBox.SelectedValue = appointmentIdValue;
            }
            else
            {
                appointmentBox.SelectedIndex = -1;
            }

            diagnosisBox.Text = reportsGrid.CurrentRow.Cells["Diagnosis"].Value?.ToString();
            commentsBox.Text = reportsGrid.CurrentRow.Cells["Comments"].Value?.ToString();
            statusBox.Text = reportsGrid.CurrentRow.Cells["ReportStatus"].Value?.ToString();
        }
    }

    private void SaveReportButton_Click(object sender, EventArgs e)
    {
        Safe(() =>
        {
            _selectedReportId = da.CreateOrUpdateReport(
                SelectedComboId(appointmentBox),
                diagnosisBox.Text,
                commentsBox.Text,
                statusBox.Text);
            LoadReports();
            detailsGrid.DataSource = da.GetReportDetails(_selectedReportId);
            FormatDetailsGrid();
            ResetResultFields();
        });
    }

    private void AddResultButton_Click(object sender, EventArgs e)
    {
        Safe(() =>
        {
            if (_selectedReportId == 0)
            {
                _selectedReportId = da.CreateOrUpdateReport(
                    SelectedComboId(appointmentBox),
                    diagnosisBox.Text,
                    commentsBox.Text,
                    statusBox.Text);
            }

            da.AddReportDetail(
                _selectedReportId,
                SelectedComboId(testBox),
                resultBox.Text,
                normalBox.Text,
                unitBox.Text);

            detailsGrid.DataSource = da.GetReportDetails(_selectedReportId);
            FormatDetailsGrid();
            ResetResultFields();
            LoadReports();
        });
    }

    private void AdminStatusButton_Click(object sender, EventArgs e)
    {
        if (sender is not Button button)
        {
            return;
        }

        Safe(() =>
        {
            string status = button.Text;
            if (button.Tag != null)
            {
                status = button.Tag.ToString();
            }
            da.UpdateReportStatus(SelectedId(reportsGrid, "ReportID"), status);
            LoadReports();
        });
    }

    private void RefreshButton_Click(object sender, EventArgs e)
    {
        if (_roleName == "Doctor")
        {
            Safe(() =>
            {
                LoadDoctorLookups(selectFirstAppointment: false);
                ResetEditorFields(clearAppointment: true);
            });
        }

        LoadReports();
    }

    private void ConfigureButtons()
    {
        ConfigureButton(approveButton, "Approve", Color.FromArgb(18, 118, 140));
        approveButton.Tag = "Approved";
        ConfigureButton(rejectButton, "Reject", Color.FromArgb(194, 74, 74));
        rejectButton.Tag = "Rejected";
        ConfigureButton(refreshButton, "Refresh", Color.Gray);
        ConfigureButton(saveReportButton, "Save report", Color.FromArgb(18, 118, 140));
        ConfigureButton(addResultButton, "Add result", Color.FromArgb(18, 118, 140));
    }

    private void LoadDoctorLookups(bool selectFirstAppointment)
    {
        var doctorId = da.GetDoctorIdByUserId(_userId);
        if (doctorId <= 0)
        {
            return;
        }

        BindCombo(appointmentBox, da.GetAppointmentChoicesForReport(doctorId), "AppointmentTitle", "AppointmentID");
        BindCombo(testBox, da.GetTests(), "TestName", "TestID");

        if (!selectFirstAppointment && appointmentBox.Items.Count > 0)
        {
            appointmentBox.SelectedIndex = -1;
        }
    }

    private void ResetEditorFields(bool clearAppointment)
    {
        if (clearAppointment && appointmentBox.Items.Count > 0)
        {
            appointmentBox.SelectedIndex = -1;
        }

        diagnosisBox.Clear();
        commentsBox.Clear();
        statusBox.SelectedIndex = statusBox.Items.Count > 0 ? 0 : -1;
        ResetResultFields();
    }

    private void ResetResultFields()
    {
        resultBox.Clear();
        normalBox.Clear();
        unitBox.Clear();
    }

    private void FormatReportsGrid()
    {
        if (reportsGrid.Columns.Count == 0)
        {
            return;
        }

        HideColumn(reportsGrid, "ReportID");
        RenameColumn(reportsGrid, "AppointmentID", "Appt #");
        RenameColumn(reportsGrid, "PatientName", "Patient");
        RenameColumn(reportsGrid, "DoctorName", "Doctor");
        RenameColumn(reportsGrid, "ReportDate", "Date");
        RenameColumn(reportsGrid, "ReportStatus", "Status");
        RenameColumn(reportsGrid, "TestCount", "Tests");
    }

    private void FormatDetailsGrid()
    {
        if (detailsGrid.Columns.Count == 0)
        {
            return;
        }

        HideColumn(detailsGrid, "ReportDetailID");
        RenameColumn(detailsGrid, "TestName", "Test");
        RenameColumn(detailsGrid, "ResultValue", "Result");
        RenameColumn(detailsGrid, "NormalRange", "Normal");
        RenameColumn(detailsGrid, "Unit", "Unit");
        RenameColumn(detailsGrid, "Price", "Price");
    }

    private static void HideColumn(DataGridView grid, string name)
    {
        var column = grid.Columns[name];
        if (column is not null)
        {
            column.Visible = false;
        }
    }

    private static void RenameColumn(DataGridView grid, string name, string header)
    {
        var column = grid.Columns[name];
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

    private int SelectedId(DataGridView grid, string columnName)
    {
        if (grid.CurrentRow is null || grid.CurrentRow.IsNewRow)
        {
            throw new InvalidOperationException("Please select a row first.");
        }

        return Convert.ToInt32(grid.CurrentRow.Cells[columnName].Value);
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


