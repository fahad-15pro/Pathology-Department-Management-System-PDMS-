#nullable enable

namespace PDMS_GR1;

partial class AppointmentsControl
{
    private System.ComponentModel.IContainer? components;
    private DataGridView appointmentsGrid = null!;
    private Label doctorLabel = null!;
    private Label dateLabel = null!;
    private Label timeLabel = null!;
    private Label notesLabel = null!;
    private ComboBox doctorBox = null!;
    private DateTimePicker datePicker = null!;
    private DateTimePicker timePicker = null!;
    private TextBox notesBox = null!;
    private Button bookButton = null!;
    private Button approveButton = null!;
    private Button completeButton = null!;
    private Button cancelButton = null!;
    private Button rejectButton = null!;
    private Button refreshButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        appointmentsGrid = new DataGridView();
        doctorLabel = new Label();
        dateLabel = new Label();
        timeLabel = new Label();
        notesLabel = new Label();
        doctorBox = new ComboBox();
        datePicker = new DateTimePicker();
        timePicker = new DateTimePicker();
        notesBox = new TextBox();
        bookButton = new Button();
        approveButton = new Button();
        completeButton = new Button();
        cancelButton = new Button();
        rejectButton = new Button();
        refreshButton = new Button();
        ((System.ComponentModel.ISupportInitialize)appointmentsGrid).BeginInit();
        SuspendLayout();

        BackColor = Color.FromArgb(244, 248, 250);
        Size = new Size(1120, 560);

        doctorLabel.Text = "Doctor";
        doctorLabel.Location = new Point(20, 24);
        doctorLabel.AutoSize = true;
        doctorLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        doctorLabel.Visible = false;
        doctorBox.DropDownStyle = ComboBoxStyle.DropDownList;
        doctorBox.Location = new Point(80, 20);
        doctorBox.Size = new Size(190, 23);
        doctorBox.Visible = false;

        dateLabel.Text = "Date";
        dateLabel.Location = new Point(290, 24);
        dateLabel.AutoSize = true;
        dateLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dateLabel.Visible = false;
        datePicker.Format = DateTimePickerFormat.Short;
        datePicker.Location = new Point(340, 20);
        datePicker.Size = new Size(120, 23);
        datePicker.Value = DateTime.Today.AddDays(1);
        datePicker.Visible = false;

        timeLabel.Text = "Time";
        timeLabel.Location = new Point(480, 24);
        timeLabel.AutoSize = true;
        timeLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        timeLabel.Visible = false;
        timePicker.Format = DateTimePickerFormat.Custom;
        timePicker.CustomFormat = "HH:mm";
        timePicker.ShowUpDown = true;
        timePicker.Location = new Point(530, 20);
        timePicker.Size = new Size(85, 23);
        timePicker.Visible = false;

        notesLabel.Text = "Notes";
        notesLabel.Location = new Point(635, 24);
        notesLabel.AutoSize = true;
        notesLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        notesLabel.Visible = false;
        notesBox.Location = new Point(690, 20);
        notesBox.Size = new Size(200, 23);
        notesBox.Visible = false;

        ConfigureButton(bookButton, "Book", 910, 16);
        bookButton.Visible = false;
        bookButton.Click += BookButton_Click;
        ConfigureButton(approveButton, "Approved", 20, 16);
        approveButton.Visible = false;
        approveButton.Click += StatusButton_Click;
        ConfigureButton(completeButton, "Completed", 150, 16);
        completeButton.Visible = false;
        completeButton.Click += StatusButton_Click;
        ConfigureButton(cancelButton, "Cancelled", 280, 16);
        cancelButton.BackColor = Color.FromArgb(191, 68, 68);
        cancelButton.Visible = false;
        cancelButton.Click += StatusButton_Click;
        ConfigureButton(rejectButton, "Rejected", 410, 16);
        rejectButton.BackColor = Color.FromArgb(191, 68, 68);
        rejectButton.Visible = false;
        rejectButton.Click += StatusButton_Click;
        ConfigureButton(refreshButton, "Refresh", 1000, 16);
        refreshButton.BackColor = Color.Gray;
        refreshButton.Click += RefreshButton_Click;

        appointmentsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        appointmentsGrid.Location = new Point(20, 70);
        appointmentsGrid.Size = new Size(1080, 465);

        Controls.Add(doctorLabel);
        Controls.Add(doctorBox);
        Controls.Add(dateLabel);
        Controls.Add(datePicker);
        Controls.Add(timeLabel);
        Controls.Add(timePicker);
        Controls.Add(notesLabel);
        Controls.Add(notesBox);
        Controls.Add(bookButton);
        Controls.Add(approveButton);
        Controls.Add(completeButton);
        Controls.Add(cancelButton);
        Controls.Add(rejectButton);
        Controls.Add(refreshButton);
        Controls.Add(appointmentsGrid);
        ((System.ComponentModel.ISupportInitialize)appointmentsGrid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private static void ConfigureButton(Button button, string text, int x, int y)
    {
        button.BackColor = Color.FromArgb(18, 118, 140);
        button.FlatStyle = FlatStyle.Flat;
        button.ForeColor = Color.White;
        button.Location = new Point(x, y);
        button.Size = new Size(110, 34);
        button.Text = text;
        button.UseVisualStyleBackColor = false;
    }
}

