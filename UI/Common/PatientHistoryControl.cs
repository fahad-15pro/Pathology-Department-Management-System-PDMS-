namespace PDMS_GR1;

public sealed partial class PatientHistoryControl : UserControl
{
    private readonly DataAccess da = new DataAccess();
    public PatientHistoryControl()
    {
        InitializeComponent();
        StyleGrid(historyGrid);
        BindCombo(patientBox, da.GetPatients(), "PatientName", "PatientID");
        LoadHistory();
    }

    private void LoadButton_Click(object sender, EventArgs e) => LoadHistory();

    private void LoadHistory()
    {
        if (patientBox.SelectedValue is null)
        {
            return;
        }

        Safe(() => historyGrid.DataSource = da.GetPatientHistory(SelectedComboId(patientBox)));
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


