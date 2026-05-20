using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace PDMS_GR1;

public sealed partial class DashboardControl : UserControl
{
    private readonly DataAccess da = new DataAccess();
    private int _userId;
    private string _roleName = string.Empty;

    public DashboardControl()
    {
        InitializeComponent();
        StyleGrid(appointmentsGrid);
    }

    public DashboardControl(int userId, string roleName) : this()
    {
        _userId = userId;
        _roleName = roleName;
        LoadDashboard();
    }

    private void RefreshButton_Click(object sender, EventArgs e) => LoadDashboard();

    private void LoadDashboard()
    {
        Safe(() =>
        {
            LoadProfile();
            RenderMetrics(LoadMetrics());
            appointmentsGrid.DataSource = LoadAppointments();
            FormatAppointmentGrid();
        });
    }

    private void LoadProfile()
    {
        string profileQuery = @"SELECT u.UserID, r.RoleName, u.Name, u.Email, u.Phone, u.CreatedAt,
       p.PatientID, p.Gender, p.DOB, p.Address, p.BloodGroup,
       d.DoctorID, d.Specialization, d.Qualification,
       dep.DepartmentName
FROM dbo.Users u
INNER JOIN dbo.Roles r ON r.RoleID = u.RoleID
LEFT JOIN dbo.Patients p ON p.UserID = u.UserID
LEFT JOIN dbo.Doctors d ON d.UserID = u.UserID
LEFT JOIN dbo.Departments dep ON dep.DepartmentID = d.DepartmentID
WHERE u.UserID = @UserID;";

        var profile = da.ExecuteQuery(
            profileQuery,
            new SqlParameter[]
            {
                new SqlParameter("@UserID", _userId)
            });

        if (profile.Rows.Count == 0)
        {
            return;
        }

        var row = profile.Rows[0];
        nameValueLabel.Text = SafeText(row["Name"]);
        roleValueLabel.Text = SafeText(row["RoleName"]);
        emailValueLabel.Text = SafeText(row["Email"]);
        phoneValueLabel.Text = SafeText(row["Phone"]);
        extraValuePanel.Controls.Clear();

        if (_roleName == "Doctor")
        {
            extraTitleLabel.Text = "Doctor details";
            AddDetailCard("Department", SafeText(row["DepartmentName"]));
            AddDetailCard("Specialization", SafeText(row["Specialization"]));
            AddDetailCard("Qualification", SafeText(row["Qualification"]));
        }
        else if (_roleName == "Patient")
        {
            extraTitleLabel.Text = "Patient details";
            AddDetailCard("Gender", SafeText(row["Gender"]));
            AddDetailCard("Blood group", SafeText(row["BloodGroup"]));
            AddDetailCard("Address", SafeText(row["Address"]));
        }
        else
        {
            extraTitleLabel.Text = "Admin details";
            AddDetailCard("Access", "Full access");
            AddDetailCard("Scope", "Users, tests and appointments");
        }
    }

    private static string SafeText(object value)
    {
        if (value == null || value == DBNull.Value)
        {
            return string.Empty;
        }

        return (string)value;
    }

    private DataTable LoadMetrics()
    {
        DataTable table = new DataTable();
        table.Columns.Add("Metric");
        table.Columns.Add("Value");
        table.Columns.Add("Details");

        int doctorId = GetDoctorId();
        int patientId = GetPatientId();

        if (_roleName == "Admin")
        {
            AddMetric(table, "Total users", CountInt("SELECT COUNT(*) FROM dbo.Users;"), "Admin, doctors and patients");
            AddMetric(table, "Appointments", CountInt("SELECT COUNT(*) FROM dbo.Appointments;"), "All bookings in the system");
            AddMetric(table, "Pending reports", CountInt("SELECT COUNT(*) FROM dbo.Reports WHERE ReportStatus = N'Submitted';"), "Reports waiting for admin approval");
            AddMetric(table, "Paid revenue", MoneyScalar("SELECT COALESCE(SUM(Amount), 0) FROM dbo.Payments WHERE PaymentStatus = N'Paid';"), "Successful pathology payments");
            AddMetric(table, "Average payment", MoneyScalar("SELECT COALESCE(AVG(Amount), 0) FROM dbo.Payments;"), "Mean amount");
        }
        else if (_roleName == "Doctor")
        {
            AddMetric(table, "My appointments", CountInt("SELECT COUNT(*) FROM dbo.Appointments WHERE DoctorID = @DoctorID;", new SqlParameter("@DoctorID", doctorId)), "Assigned patients");
            AddMetric(table, "Patients checked", CountInt("SELECT COUNT(DISTINCT a.PatientID)\nFROM dbo.Reports r\nINNER JOIN dbo.Appointments a ON a.AppointmentID = r.AppointmentID\nWHERE a.DoctorID = @DoctorID AND r.ReportStatus IN (N'Submitted', N'Approved');", new SqlParameter("@DoctorID", doctorId)), "Patients with completed reports");
            AddMetric(table, "Reports written", CountInt("SELECT COUNT(*)\nFROM dbo.Reports r\nINNER JOIN dbo.Appointments a ON a.AppointmentID = r.AppointmentID\nWHERE a.DoctorID = @DoctorID;", new SqlParameter("@DoctorID", doctorId)), "Reports created by this doctor");
            AddMetric(table, "My earning", MoneyScalar("SELECT COALESCE(SUM(pay.Amount), 0)\nFROM dbo.Payments pay\nINNER JOIN dbo.Appointments a ON a.AppointmentID = pay.AppointmentID\nWHERE a.DoctorID = @DoctorID AND pay.PaymentStatus = N'Paid';", new SqlParameter("@DoctorID", doctorId)), "Income from paid patient appointments");
            AddMetric(table, "Average report tests", DecimalScalar("SELECT COALESCE(AVG(CAST(TestCount AS decimal(10,2))), 0)\nFROM (\n    SELECT COUNT(rd.ReportDetailID) AS TestCount\n    FROM dbo.Reports r\n    INNER JOIN dbo.Appointments a ON a.AppointmentID = r.AppointmentID\n    LEFT JOIN dbo.ReportDetails rd ON rd.ReportID = r.ReportID\n    WHERE a.DoctorID = @DoctorID\n    GROUP BY r.ReportID\n) x;", new SqlParameter("@DoctorID", doctorId)), "Mean number of tests per report");
        }
        else
        {
            AddMetric(table, "My appointments", CountInt("SELECT COUNT(*) FROM dbo.Appointments WHERE PatientID = @PatientID;", new SqlParameter("@PatientID", patientId)), "Booked visits");
            AddMetric(table, "Approved", CountInt("SELECT COUNT(*) FROM dbo.Appointments WHERE PatientID = @PatientID AND Status = N'Approved';", new SqlParameter("@PatientID", patientId)), "Accepted appointments");
            AddMetric(table, "Rejected", CountInt("SELECT COUNT(*) FROM dbo.Appointments WHERE PatientID = @PatientID AND Status = N'Rejected';", new SqlParameter("@PatientID", patientId)), "Rejected appointments");
            AddMetric(table, "Available reports", CountInt("SELECT COUNT(*)\nFROM dbo.Reports r\nINNER JOIN dbo.Appointments a ON a.AppointmentID = r.AppointmentID\nWHERE a.PatientID = @PatientID;", new SqlParameter("@PatientID", patientId)), "Reports connected to your appointments");
            AddMetric(table, "Paid amount", MoneyScalar("SELECT COALESCE(SUM(Amount), 0) FROM dbo.Payments WHERE PatientID = @PatientID AND PaymentStatus = N'Paid';", new SqlParameter("@PatientID", patientId)), "Successful payments");
            AddMetric(table, "Average payment", MoneyScalar("SELECT COALESCE(AVG(Amount), 0) FROM dbo.Payments WHERE PatientID = @PatientID;", new SqlParameter("@PatientID", patientId)), "Mean of your payments");
        }

        return table;
    }

    private DataTable LoadAppointments()
    {
        int doctorId = GetDoctorId();
        int patientId = GetPatientId();

        string query = @"SELECT TOP 8 a.AppointmentID,
       pu.Name AS PatientName,
       du.Name AS DoctorName,
       a.AppointmentDate,
       a.AppointmentTime,
       a.Status,
       a.Notes
FROM dbo.Appointments a
INNER JOIN dbo.Patients p ON p.PatientID = a.PatientID
INNER JOIN dbo.Users pu ON pu.UserID = p.UserID
INNER JOIN dbo.Doctors d ON d.DoctorID = a.DoctorID
INNER JOIN dbo.Users du ON du.UserID = d.UserID
WHERE @RoleName = N'Admin'
   OR (@RoleName = N'Doctor' AND d.DoctorID = @DoctorID)
   OR (@RoleName = N'Patient' AND p.PatientID = @PatientID)
ORDER BY a.AppointmentDate DESC, a.AppointmentTime DESC;";

        return da.ExecuteQuery(
            query,
            new SqlParameter[]
            {
                new SqlParameter("@RoleName", _roleName),
                new SqlParameter("@DoctorID", doctorId),
                new SqlParameter("@PatientID", patientId)
            });
    }

    private int GetDoctorId()
    {
        object value = da.ExecuteScalar("SELECT DoctorID FROM dbo.Doctors WHERE UserID = @UserID;", new SqlParameter[] { new SqlParameter("@UserID", _userId) });
        if (value == null || value == DBNull.Value)
        {
            return 0;
        }

        return Convert.ToInt32(value);
    }

    private int GetPatientId()
    {
        object value = da.ExecuteScalar("SELECT PatientID FROM dbo.Patients WHERE UserID = @UserID;", new SqlParameter[] { new SqlParameter("@UserID", _userId) });
        if (value == null || value == DBNull.Value)
        {
            return 0;
        }

        return Convert.ToInt32(value);
    }

    private int CountInt(string sql, params SqlParameter[] parameters)
    {
        object value = da.ExecuteScalar(sql, parameters);
        if (value == null || value == DBNull.Value)
        {
            return 0;
        }

        return Convert.ToInt32(value);
    }

    private string MoneyScalar(string sql, params SqlParameter[] parameters)
    {
        object value = da.ExecuteScalar(sql, parameters);
        if (value == null || value == DBNull.Value)
        {
            return "0.00";
        }

        return Convert.ToDecimal(value).ToString("0.00");
    }

    private string DecimalScalar(string sql, params SqlParameter[] parameters)
    {
        object value = da.ExecuteScalar(sql, parameters);
        if (value == null || value == DBNull.Value)
        {
            return "0.00";
        }

        return Convert.ToDecimal(value).ToString("0.00");
    }

    private void AddMetric(DataTable table, string metric, object value, string details)
    {
        table.Rows.Add(metric, value.ToString(), details);
    }

    private void AddDetailCard(string title, string value)
    {
        var card = new Panel
        {
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(0, 0, 12, 0),
            Padding = new Padding(10),
            Size = new Size(260, 60)
        };

        var cardLayout = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Padding = new Padding(0),
            RowCount = 2
        };
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var titleLabel = new Label
        {
            Dock = DockStyle.Top,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(24, 38, 45),
            Height = 18,
            Text = title
        };

        var valueLabel = new Label
        {
            AutoEllipsis = true,
            BackColor = Color.White,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.FromArgb(18, 118, 140),
            Padding = new Padding(0, 4, 0, 0),
            Text = string.IsNullOrWhiteSpace(value) ? "-" : value,
            TextAlign = ContentAlignment.TopLeft
        };

        cardLayout.Controls.Add(titleLabel, 0, 0);
        cardLayout.Controls.Add(valueLabel, 0, 1);
        card.Controls.Add(cardLayout);
        extraValuePanel.Controls.Add(card);
    }

    private void RenderMetrics(System.Data.DataTable table)
    {
        metricsPanel.SuspendLayout();
        metricsPanel.Controls.Clear();
        metricsPanel.Controls.Add(metricsTitleLabel);

        foreach (System.Data.DataRow row in table.Rows)
        {
            metricsPanel.Controls.Add(CreateMetricCard(
                (string)row["Metric"],
                (string)row["Value"],
                (string)row["Details"]));
        }

        metricsPanel.ResumeLayout();
    }

    private static Panel CreateMetricCard(string metric, string value, string detail)
    {
        var card = new Panel
        {
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(0, 0, 12, 12),
            Size = new Size(205, 76)
        };

        var metricLabel = new Label
        {
            AutoSize = false,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(24, 38, 45),
            Location = new Point(10, 8),
            Size = new Size(180, 18),
            Text = metric
        };

        var valueLabel = new Label
        {
            AutoSize = false,
            Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold),
            ForeColor = Color.FromArgb(18, 118, 140),
            Location = new Point(10, 26),
            Size = new Size(180, 24),
            Text = value
        };

        var detailLabel = new Label
        {
            AutoSize = false,
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.DimGray,
            Location = new Point(10, 50),
            Size = new Size(180, 18),
            Text = detail
        };

        card.Controls.Add(metricLabel);
        card.Controls.Add(valueLabel);
        card.Controls.Add(detailLabel);
        return card;
    }

    private void FormatAppointmentGrid()
    {
        if (appointmentsGrid.DataSource is null || appointmentsGrid.Columns.Count == 0)
        {
            return;
        }

        HideColumn("AppointmentID");
        RenameColumn("AppointmentDate", "Date");
        RenameColumn("AppointmentTime", "Time");
        RenameColumn("PatientName", "Patient");
        RenameColumn("DoctorName", "Doctor");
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

    private static void ConfigureProfileLabel(Label label, string text)
    {
        label.AutoSize = true;
        label.Dock = DockStyle.Fill;
        label.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        label.ForeColor = Color.FromArgb(24, 38, 45);
        label.Margin = new Padding(0, 7, 0, 0);
        label.Text = text;
    }

    private static void MakeValue(Label label)
    {
        label.AutoSize = false;
        label.BackColor = Color.White;
        label.BorderStyle = BorderStyle.FixedSingle;
        label.Dock = DockStyle.Fill;
        label.Margin = new Padding(0, 4, 12, 0);
        label.Padding = new Padding(8, 0, 8, 0);
        label.TextAlign = ContentAlignment.MiddleLeft;
    }

    private static void ConfigureDetailPanel(FlowLayoutPanel panel)
    {
        panel.BackColor = Color.Transparent;
        panel.Dock = DockStyle.Fill;
        panel.FlowDirection = FlowDirection.LeftToRight;
        panel.WrapContents = true;
        panel.AutoScroll = true;
        panel.Margin = new Padding(0, 2, 12, 0);
    }
}


