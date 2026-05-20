namespace PDMS_GR1;

public sealed partial class AppointmentsControl : UserControl
{
    private readonly DataAccess da = new DataAccess();
    private int _userId;
    private string _roleName = string.Empty;

    public AppointmentsControl()
    {
        InitializeComponent();
        StyleGrid(appointmentsGrid);
    }

    public AppointmentsControl(int userId, string roleName) : this()
    {
        _userId = userId;
        _roleName = roleName;
        ConfigureForRole();
        LoadAppointments();
    }

    private void ConfigureForRole()
    {
        if (_roleName == "Patient")
        {
            BindCombo(doctorBox, da.GetDoctors(), "DoctorName", "DoctorID");
            bookButton.Visible = true;
            doctorBox.Visible = true;
            datePicker.Visible = true;
            timePicker.Visible = true;
            notesBox.Visible = true;
            doctorLabel.Visible = true;
            dateLabel.Visible = true;
            timeLabel.Visible = true;
            notesLabel.Visible = true;
        }
        else
        {
            approveButton.Visible = true;
            completeButton.Visible = true;
            cancelButton.Visible = true;
            rejectButton.Visible = true;
        }
    }

    private void LoadAppointments()
    {
        Safe(() =>
        {
            appointmentsGrid.DataSource = da.GetAppointments(_userId, _roleName);
            FormatAppointmentsGrid();
        });
    }

    private void BookButton_Click(object sender, EventArgs e)
    {
        Safe(() =>
        {
            var patientId = da.GetPatientIdByUserId(_userId);
            if (patientId <= 0)
            {
                throw new InvalidOperationException("Patient profile was not found.");
            }

            da.BookAppointment(patientId, SelectedComboId(doctorBox), datePicker.Value.Date, timePicker.Value.TimeOfDay, notesBox.Text);
            LoadAppointments();
        });
    }

    private void StatusButton_Click(object sender, EventArgs e)
    {
        if (sender is not Button button)
        {
            return;
        }

        Safe(() =>
        {
            da.UpdateAppointmentStatus(SelectedId(appointmentsGrid, "AppointmentID"), button.Text);
            LoadAppointments();
        });
    }

    private void RefreshButton_Click(object sender, EventArgs e) => LoadAppointments();

    private void FormatAppointmentsGrid()
    {
        if (appointmentsGrid.DataSource is null || appointmentsGrid.Columns.Count == 0)
        {
            return;
        }

        HideColumn("PatientID");
        HideColumn("DoctorID");
        RenameColumn("AppointmentID", "Appt #");
        RenameColumn("PatientName", "Patient");
        RenameColumn("DoctorName", "Doctor");
        RenameColumn("AppointmentDate", "Date");
        RenameColumn("AppointmentTime", "Time");
        RenameColumn("DepartmentName", "Department");
    }

    private void HideColumn(string name)
    {
        var column = appointmentsGrid.Columns[name];
        if (column is not null)
        {
            column.Visible = false;
        }
    }

    private void RenameColumn(string name, string header)
    {
        var column = appointmentsGrid.Columns[name];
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


