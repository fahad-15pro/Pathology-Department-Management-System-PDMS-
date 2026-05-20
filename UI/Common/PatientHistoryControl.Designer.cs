#nullable enable

namespace PDMS_GR1;

partial class PatientHistoryControl
{
    private System.ComponentModel.IContainer? components;
    private ComboBox patientBox = null!;
    private Button loadButton = null!;
    private DataGridView historyGrid = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        patientBox = new ComboBox();
        loadButton = new Button();
        historyGrid = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)historyGrid).BeginInit();
        SuspendLayout();

        BackColor = Color.FromArgb(244, 248, 250);
        Size = new Size(1120, 560);

        Controls.Add(new Label { AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(20, 24), Text = "Patient" });
        patientBox.DropDownStyle = ComboBoxStyle.DropDownList;
        patientBox.Location = new Point(90, 20);
        patientBox.Size = new Size(250, 23);
        loadButton.BackColor = Color.FromArgb(18, 118, 140);
        loadButton.FlatStyle = FlatStyle.Flat;
        loadButton.ForeColor = Color.White;
        loadButton.Location = new Point(360, 16);
        loadButton.Size = new Size(120, 34);
        loadButton.Text = "Load history";
        loadButton.UseVisualStyleBackColor = false;
        loadButton.Click += LoadButton_Click;

        historyGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        historyGrid.Location = new Point(20, 70);
        historyGrid.Size = new Size(1080, 465);

        Controls.Add(patientBox);
        Controls.Add(loadButton);
        Controls.Add(historyGrid);
        ((System.ComponentModel.ISupportInitialize)historyGrid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}

