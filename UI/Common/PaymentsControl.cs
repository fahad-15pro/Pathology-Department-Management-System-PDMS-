namespace PDMS_GR1;

public sealed partial class PaymentsControl : UserControl
{
    private readonly DataAccess da = new DataAccess();
    private int _userId;
    private string _roleName = string.Empty;

    public PaymentsControl()
    {
        InitializeComponent();
        StyleGrid(paymentsGrid);
    }

    public PaymentsControl(int userId, string roleName) : this()
    {
        _userId = userId;
        _roleName = roleName;
        ConfigureForRole();
        LoadPayments();
    }

    private void ConfigureForRole()
    {
        if (_roleName == "Patient" && da.GetPatientIdByUserId(_userId) > 0)
        {
            paymentTitleLabel.Visible = true;
            paymentPanel.Visible = true;
            ReloadAppointmentChoices(selectFirst: true);
        }
    }

    private void LoadPayments()
    {
        Safe(() =>
        {
            var table = da.GetPayments(_userId, _roleName);
            paymentsGrid.DataSource = table;
            FormatPaymentsGrid();
            RenderSummary(table);
        });
    }

    private void AppointmentBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (appointmentBox.SelectedItem is System.Data.DataRowView view)
        {
            amountBox.Text = Convert.ToDecimal(view["SuggestedAmount"]).ToString("0.00");
        }
    }

    private void PayButton_Click(object sender, EventArgs e)
    {
        Safe(() =>
        {
            var patientId = da.GetPatientIdByUserId(_userId);
            if (patientId <= 0)
            {
                throw new InvalidOperationException("Patient profile was not found.");
            }

            da.SavePayment(
                patientId,
                SelectedComboId(appointmentBox),
                PositiveMoney(amountBox.Text),
                methodBox.Text,
                "Paid");
            ReloadAppointmentChoices(selectFirst: false);
            ResetPaymentForm();
            LoadPayments();
        });
    }

    private void RefreshButton_Click(object sender, EventArgs e)
    {
        Safe(() =>
        {
            ReloadAppointmentChoices(selectFirst: false);
            ResetPaymentForm();
            LoadPayments();
        });
    }

    private void ReloadAppointmentChoices(bool selectFirst)
    {
        var patientId = da.GetPatientIdByUserId(_userId);
        if (_roleName != "Patient" || patientId <= 0)
        {
            return;
        }

        BindCombo(appointmentBox, da.GetPatientPaymentChoices(patientId), "AppointmentTitle", "AppointmentID");

        if (!selectFirst)
        {
            appointmentBox.SelectedIndex = -1;
            amountBox.Clear();
        }
        else if (appointmentBox.Items.Count == 0)
        {
            amountBox.Clear();
        }

        if (methodBox.Items.Count > 0 && methodBox.SelectedIndex < 0)
        {
            methodBox.SelectedIndex = 0;
        }
    }

    private void ResetPaymentForm()
    {
        if (appointmentBox.DataSource is not null)
        {
            appointmentBox.SelectedIndex = -1;
        }

        amountBox.Clear();

        if (methodBox.Items.Count > 0)
        {
            methodBox.SelectedIndex = 0;
        }
    }

    private void RenderSummary(System.Data.DataTable table)
    {
        summaryPanel.SuspendLayout();
        summaryPanel.Controls.Clear();

        var totalTransactions = table.Rows.Count;
        decimal totalAmount = 0;
        decimal paidAmount = 0;
        var paidCount = 0;

        foreach (System.Data.DataRow row in table.Rows)
        {
            var amount = Convert.ToDecimal(row["Amount"]);
            totalAmount += amount;

            var status = row["PaymentStatus"]?.ToString();
            if (status == "Paid")
            {
                paidAmount += amount;
                paidCount++;
            }
        }

        var average = totalTransactions == 0 ? 0 : totalAmount / totalTransactions;

        summaryPanel.Controls.Add(CreateCard("Transactions", totalTransactions.ToString(), "All payment records"));
        summaryPanel.Controls.Add(CreateCard("Paid count", paidCount.ToString(), "Completed payments"));
        summaryPanel.Controls.Add(CreateCard("Paid amount", paidAmount.ToString("0.00"), $"Average: {average:0.00}"));

        summaryPanel.ResumeLayout();
    }

    private static Panel CreateCard(string title, string value, string detail)
    {
        var card = new Panel
        {
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(0, 0, 12, 12),
            Size = new Size(205, 76)
        };

        card.Controls.Add(new Label
        {
            AutoSize = false,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(24, 38, 45),
            Location = new Point(10, 8),
            Size = new Size(180, 18),
            Text = title
        });

        card.Controls.Add(new Label
        {
            AutoSize = false,
            Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold),
            ForeColor = Color.FromArgb(18, 118, 140),
            Location = new Point(10, 26),
            Size = new Size(180, 24),
            Text = value
        });

        card.Controls.Add(new Label
        {
            AutoSize = false,
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.DimGray,
            Location = new Point(10, 50),
            Size = new Size(180, 18),
            Text = detail
        });

        return card;
    }

    private void FormatPaymentsGrid()
    {
        if (paymentsGrid.DataSource is null || paymentsGrid.Columns.Count == 0)
        {
            return;
        }

        HideColumn("PaymentID");
        RenameColumn("AppointmentID", "Appt #");
        RenameColumn("PatientName", "Patient");
        RenameColumn("PaymentMethod", "Method");
        RenameColumn("PaymentStatus", "Status");
        RenameColumn("PaymentDate", "Date");
    }

    private void HideColumn(string name)
    {
        var column = paymentsGrid.Columns[name];
        if (column is not null)
        {
            column.Visible = false;
        }
    }

    private void RenameColumn(string name, string header)
    {
        var column = paymentsGrid.Columns[name];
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

    private decimal PositiveMoney(string value, string fieldName = "Amount")
    {
        if (!decimal.TryParse(value.Trim(), out var amount) || amount <= 0)
        {
            throw new InvalidOperationException($"{fieldName} must be a positive number.");
        }

        return amount;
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


