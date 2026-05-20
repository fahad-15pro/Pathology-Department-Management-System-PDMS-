#nullable enable

namespace PDMS_GR1;

partial class ReportsControl
{
    private System.ComponentModel.IContainer? components;
    private TableLayoutPanel mainLayout = null!;
    private TableLayoutPanel headerLayout = null!;
    private FlowLayoutPanel headerButtons = null!;
    private Label titleLabel = null!;
    private Label reportsTitleLabel = null!;
    private Label editorTitleLabel = null!;
    private Label detailsTitleLabel = null!;
    private DataGridView reportsGrid = null!;
    private DataGridView detailsGrid = null!;
    private Panel editorPanel = null!;
    private Label appointmentLabel = null!;
    private Label diagnosisLabel = null!;
    private Label commentsLabel = null!;
    private Label statusLabel = null!;
    private Label testLabel = null!;
    private Label resultLabel = null!;
    private Label normalLabel = null!;
    private Label unitLabel = null!;
    private ComboBox appointmentBox = null!;
    private TextBox diagnosisBox = null!;
    private TextBox commentsBox = null!;
    private ComboBox statusBox = null!;
    private ComboBox testBox = null!;
    private TextBox resultBox = null!;
    private TextBox normalBox = null!;
    private TextBox unitBox = null!;
    private Button saveReportButton = null!;
    private Button addResultButton = null!;
    private Button approveButton = null!;
    private Button rejectButton = null!;
    private Button refreshButton = null!;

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
        headerLayout = new TableLayoutPanel();
        titleLabel = new Label();
        headerButtons = new FlowLayoutPanel();
        approveButton = new Button();
        rejectButton = new Button();
        refreshButton = new Button();
        reportsTitleLabel = new Label();
        reportsGrid = new DataGridView();
        editorTitleLabel = new Label();
        editorPanel = new Panel();
        appointmentLabel = new Label();
        diagnosisLabel = new Label();
        commentsLabel = new Label();
        statusLabel = new Label();
        testLabel = new Label();
        resultLabel = new Label();
        normalLabel = new Label();
        unitLabel = new Label();
        appointmentBox = new ComboBox();
        diagnosisBox = new TextBox();
        commentsBox = new TextBox();
        statusBox = new ComboBox();
        saveReportButton = new Button();
        testBox = new ComboBox();
        resultBox = new TextBox();
        normalBox = new TextBox();
        unitBox = new TextBox();
        addResultButton = new Button();
        detailsTitleLabel = new Label();
        detailsGrid = new DataGridView();
        mainLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        headerButtons.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)reportsGrid).BeginInit();
        editorPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)detailsGrid).BeginInit();
        SuspendLayout();
        // 
        // mainLayout
        // 
        mainLayout.ColumnCount = 1;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.Controls.Add(headerLayout, 0, 0);
        mainLayout.Controls.Add(reportsTitleLabel, 0, 1);
        mainLayout.Controls.Add(reportsGrid, 0, 2);
        mainLayout.Controls.Add(editorTitleLabel, 0, 3);
        mainLayout.Controls.Add(editorPanel, 0, 4);
        mainLayout.Controls.Add(detailsTitleLabel, 0, 5);
        mainLayout.Controls.Add(detailsGrid, 0, 6);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Location = new Point(18, 16);
        mainLayout.Name = "mainLayout";
        mainLayout.RowCount = 7;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        mainLayout.RowStyles.Add(new RowStyle());
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
        mainLayout.RowStyles.Add(new RowStyle());
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 132F));
        mainLayout.RowStyles.Add(new RowStyle());
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
        mainLayout.Size = new Size(1493, 841);
        mainLayout.TabIndex = 0;
        // 
        // headerLayout
        // 
        headerLayout.ColumnCount = 2;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle());
        headerLayout.Controls.Add(titleLabel, 0, 0);
        headerLayout.Controls.Add(headerButtons, 1, 0);
        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Location = new Point(0, 0);
        headerLayout.Margin = new Padding(0, 0, 0, 6);
        headerLayout.Name = "headerLayout";
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        headerLayout.Size = new Size(1493, 52);
        headerLayout.TabIndex = 0;
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Dock = DockStyle.Left;
        titleLabel.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(24, 38, 45);
        titleLabel.Location = new Point(3, 0);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(98, 52);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Reports";
        // 
        // headerButtons
        // 
        headerButtons.AutoSize = true;
        headerButtons.Controls.Add(approveButton);
        headerButtons.Controls.Add(rejectButton);
        headerButtons.Controls.Add(refreshButton);
        headerButtons.Dock = DockStyle.Right;
        headerButtons.Location = new Point(1247, 3);
        headerButtons.Name = "headerButtons";
        headerButtons.Size = new Size(360, 46);
        headerButtons.TabIndex = 1;
        headerButtons.WrapContents = false;
        // 
        // approveButton
        // 
        approveButton.BackColor = Color.FromArgb(18, 118, 140);
        approveButton.FlatStyle = FlatStyle.Flat;
        approveButton.ForeColor = Color.White;
        approveButton.Location = new Point(3, 3);
        approveButton.Name = "approveButton";
        approveButton.Size = new Size(110, 34);
        approveButton.TabIndex = 0;
        approveButton.Text = "Approved";
        approveButton.UseVisualStyleBackColor = false;
        approveButton.Visible = false;
        approveButton.Click += AdminStatusButton_Click;
        // 
        // rejectButton
        // 
        rejectButton.BackColor = Color.FromArgb(194, 74, 74);
        rejectButton.FlatStyle = FlatStyle.Flat;
        rejectButton.ForeColor = Color.White;
        rejectButton.Location = new Point(119, 3);
        rejectButton.Name = "rejectButton";
        rejectButton.Size = new Size(110, 34);
        rejectButton.TabIndex = 1;
        rejectButton.Text = "Rejected";
        rejectButton.UseVisualStyleBackColor = false;
        rejectButton.Visible = false;
        rejectButton.Click += AdminStatusButton_Click;
        // 
        // refreshButton
        // 
        refreshButton.BackColor = Color.Gray;
        refreshButton.FlatStyle = FlatStyle.Flat;
        refreshButton.ForeColor = Color.White;
        refreshButton.Location = new Point(235, 3);
        refreshButton.Name = "refreshButton";
        refreshButton.Size = new Size(110, 34);
        refreshButton.TabIndex = 2;
        refreshButton.Text = "Refresh";
        refreshButton.UseVisualStyleBackColor = false;
        refreshButton.Click += RefreshButton_Click;
        // 
        // reportsTitleLabel
        // 
        reportsTitleLabel.AutoSize = true;
        reportsTitleLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        reportsTitleLabel.ForeColor = Color.FromArgb(24, 38, 45);
        reportsTitleLabel.Location = new Point(0, 114);
        reportsTitleLabel.Margin = new Padding(0, 8, 0, 4);
        reportsTitleLabel.Name = "reportsTitleLabel";
        reportsTitleLabel.Size = new Size(121, 21);
        reportsTitleLabel.TabIndex = 1;
        reportsTitleLabel.Text = "Report records";
        // 
        // reportsGrid
        // 
        reportsGrid.Dock = DockStyle.Fill;
        reportsGrid.Location = new Point(0, 139);
        reportsGrid.Margin = new Padding(0, 0, 0, 6);
        reportsGrid.Name = "reportsGrid";
        reportsGrid.Size = new Size(1493, 260);
        reportsGrid.TabIndex = 2;
        reportsGrid.SelectionChanged += ReportsGrid_SelectionChanged;
        // 
        // editorTitleLabel
        // 
        editorTitleLabel.AutoSize = true;
        editorTitleLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        editorTitleLabel.ForeColor = Color.FromArgb(24, 38, 45);
        editorTitleLabel.Location = new Point(0, 413);
        editorTitleLabel.Margin = new Padding(0, 8, 0, 4);
        editorTitleLabel.Name = "editorTitleLabel";
        editorTitleLabel.Size = new Size(110, 21);
        editorTitleLabel.TabIndex = 3;
        editorTitleLabel.Text = "Report editor";
        editorTitleLabel.Visible = false;
        // 
        // editorPanel
        // 
        editorPanel.BackColor = Color.Transparent;
        editorPanel.Controls.Add(appointmentLabel);
        editorPanel.Controls.Add(diagnosisLabel);
        editorPanel.Controls.Add(commentsLabel);
        editorPanel.Controls.Add(statusLabel);
        editorPanel.Controls.Add(testLabel);
        editorPanel.Controls.Add(resultLabel);
        editorPanel.Controls.Add(normalLabel);
        editorPanel.Controls.Add(unitLabel);
        editorPanel.Controls.Add(appointmentBox);
        editorPanel.Controls.Add(diagnosisBox);
        editorPanel.Controls.Add(commentsBox);
        editorPanel.Controls.Add(statusBox);
        editorPanel.Controls.Add(saveReportButton);
        editorPanel.Controls.Add(testBox);
        editorPanel.Controls.Add(resultBox);
        editorPanel.Controls.Add(normalBox);
        editorPanel.Controls.Add(unitBox);
        editorPanel.Controls.Add(addResultButton);
        editorPanel.Dock = DockStyle.Fill;
        editorPanel.Location = new Point(0, 438);
        editorPanel.Margin = new Padding(0, 0, 0, 6);
        editorPanel.Name = "editorPanel";
        editorPanel.Size = new Size(1493, 126);
        editorPanel.TabIndex = 4;
        editorPanel.Visible = false;
        // 
        // appointmentLabel
        // 
        appointmentLabel.AutoSize = true;
        appointmentLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        appointmentLabel.ForeColor = Color.FromArgb(24, 38, 45);
        appointmentLabel.Location = new Point(0, 8);
        appointmentLabel.Name = "appointmentLabel";
        appointmentLabel.Size = new Size(80, 15);
        appointmentLabel.TabIndex = 10;
        appointmentLabel.Text = "Appointment";
        // 
        // diagnosisLabel
        // 
        diagnosisLabel.AutoSize = true;
        diagnosisLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        diagnosisLabel.ForeColor = Color.FromArgb(24, 38, 45);
        diagnosisLabel.Location = new Point(380, 8);
        diagnosisLabel.Name = "diagnosisLabel";
        diagnosisLabel.Size = new Size(61, 15);
        diagnosisLabel.TabIndex = 11;
        diagnosisLabel.Text = "Diagnosis";
        // 
        // commentsLabel
        // 
        commentsLabel.AutoSize = true;
        commentsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        commentsLabel.ForeColor = Color.FromArgb(24, 38, 45);
        commentsLabel.Location = new Point(690, 8);
        commentsLabel.Name = "commentsLabel";
        commentsLabel.Size = new Size(68, 15);
        commentsLabel.TabIndex = 12;
        commentsLabel.Text = "Comments";
        // 
        // statusLabel
        // 
        statusLabel.AutoSize = true;
        statusLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        statusLabel.ForeColor = Color.FromArgb(24, 38, 45);
        statusLabel.Location = new Point(0, 50);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(43, 15);
        statusLabel.TabIndex = 13;
        statusLabel.Text = "Status";
        // 
        // testLabel
        // 
        testLabel.AutoSize = true;
        testLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        testLabel.ForeColor = Color.FromArgb(24, 38, 45);
        testLabel.Location = new Point(380, 50);
        testLabel.Name = "testLabel";
        testLabel.Size = new Size(27, 15);
        testLabel.TabIndex = 14;
        testLabel.Text = "Test";
        // 
        // resultLabel
        // 
        resultLabel.AutoSize = true;
        resultLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        resultLabel.ForeColor = Color.FromArgb(24, 38, 45);
        resultLabel.Location = new Point(650, 50);
        resultLabel.Name = "resultLabel";
        resultLabel.Size = new Size(41, 15);
        resultLabel.TabIndex = 15;
        resultLabel.Text = "Result";
        // 
        // normalLabel
        // 
        normalLabel.AutoSize = true;
        normalLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        normalLabel.ForeColor = Color.FromArgb(24, 38, 45);
        normalLabel.Location = new Point(815, 50);
        normalLabel.Name = "normalLabel";
        normalLabel.Size = new Size(49, 15);
        normalLabel.TabIndex = 16;
        normalLabel.Text = "Normal";
        // 
        // unitLabel
        // 
        unitLabel.AutoSize = true;
        unitLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        unitLabel.ForeColor = Color.FromArgb(24, 38, 45);
        unitLabel.Location = new Point(1000, 50);
        unitLabel.Name = "unitLabel";
        unitLabel.Size = new Size(29, 15);
        unitLabel.TabIndex = 17;
        unitLabel.Text = "Unit";
        // 
        // appointmentBox
        // 
        appointmentBox.DropDownStyle = ComboBoxStyle.DropDownList;
        appointmentBox.Location = new Point(105, 4);
        appointmentBox.Name = "appointmentBox";
        appointmentBox.Size = new Size(250, 23);
        appointmentBox.TabIndex = 0;
        // 
        // diagnosisBox
        // 
        diagnosisBox.Location = new Point(470, 4);
        diagnosisBox.Name = "diagnosisBox";
        diagnosisBox.Size = new Size(200, 23);
        diagnosisBox.TabIndex = 1;
        // 
        // commentsBox
        // 
        commentsBox.Location = new Point(770, 4);
        commentsBox.Name = "commentsBox";
        commentsBox.Size = new Size(260, 23);
        commentsBox.TabIndex = 2;
        // 
        // statusBox
        // 
        statusBox.DropDownStyle = ComboBoxStyle.DropDownList;
        statusBox.Items.AddRange(new object[] { "Draft", "Submitted" });
        statusBox.Location = new Point(105, 46);
        statusBox.Name = "statusBox";
        statusBox.Size = new Size(120, 23);
        statusBox.TabIndex = 3;
        // 
        // saveReportButton
        // 
        saveReportButton.BackColor = Color.FromArgb(18, 118, 140);
        saveReportButton.FlatStyle = FlatStyle.Flat;
        saveReportButton.ForeColor = Color.White;
        saveReportButton.Location = new Point(245, 42);
        saveReportButton.Name = "saveReportButton";
        saveReportButton.Size = new Size(110, 32);
        saveReportButton.TabIndex = 4;
        saveReportButton.Text = "Save report";
        saveReportButton.UseVisualStyleBackColor = false;
        saveReportButton.Click += SaveReportButton_Click;
        // 
        // testBox
        // 
        testBox.DropDownStyle = ComboBoxStyle.DropDownList;
        testBox.Location = new Point(470, 46);
        testBox.Name = "testBox";
        testBox.Size = new Size(160, 23);
        testBox.TabIndex = 5;
        // 
        // resultBox
        // 
        resultBox.Location = new Point(710, 46);
        resultBox.Name = "resultBox";
        resultBox.Size = new Size(90, 23);
        resultBox.TabIndex = 6;
        // 
        // normalBox
        // 
        normalBox.Location = new Point(875, 46);
        normalBox.Name = "normalBox";
        normalBox.Size = new Size(110, 23);
        normalBox.TabIndex = 7;
        // 
        // unitBox
        // 
        unitBox.Location = new Point(1045, 46);
        unitBox.Name = "unitBox";
        unitBox.Size = new Size(80, 23);
        unitBox.TabIndex = 8;
        // 
        // addResultButton
        // 
        addResultButton.BackColor = Color.FromArgb(18, 118, 140);
        addResultButton.FlatStyle = FlatStyle.Flat;
        addResultButton.ForeColor = Color.White;
        addResultButton.Location = new Point(105, 84);
        addResultButton.Name = "addResultButton";
        addResultButton.Size = new Size(110, 32);
        addResultButton.TabIndex = 9;
        addResultButton.Text = "Add result";
        addResultButton.UseVisualStyleBackColor = false;
        addResultButton.Click += AddResultButton_Click;
        // 
        // detailsTitleLabel
        // 
        detailsTitleLabel.AutoSize = true;
        detailsTitleLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        detailsTitleLabel.ForeColor = Color.FromArgb(24, 38, 45);
        detailsTitleLabel.Location = new Point(0, 570);
        detailsTitleLabel.Margin = new Padding(0, 8, 0, 4);
        detailsTitleLabel.Name = "detailsTitleLabel";
        detailsTitleLabel.Size = new Size(91, 21);
        detailsTitleLabel.TabIndex = 5;
        detailsTitleLabel.Text = "Test results";
        // 
        // detailsGrid
        // 
        detailsGrid.Dock = DockStyle.Fill;
        detailsGrid.Location = new Point(0, 595);
        detailsGrid.Margin = new Padding(0);
        detailsGrid.Name = "detailsGrid";
        detailsGrid.Size = new Size(1493, 246);
        detailsGrid.TabIndex = 6;
        // 
        // ReportsControl
        // 
        BackColor = Color.FromArgb(244, 248, 250);
        Controls.Add(mainLayout);
        Name = "ReportsControl";
        Padding = new Padding(18, 16, 18, 16);
        Size = new Size(1529, 873);
        mainLayout.ResumeLayout(false);
        mainLayout.PerformLayout();
        headerLayout.ResumeLayout(false);
        headerLayout.PerformLayout();
        headerButtons.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)reportsGrid).EndInit();
        editorPanel.ResumeLayout(false);
        editorPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)detailsGrid).EndInit();
        ResumeLayout(false);
    }

    private static void MakeLabel(Control parent, string text, int x, int y) => parent.Controls.Add(new Label
    {
        AutoSize = true,
        Font = new Font("Segoe UI", 9F, FontStyle.Bold),
        Location = new Point(x, y),
        Text = text
    });

    private static void ConfigureButton(Button button, string text, Color backColor)
    {
        button.BackColor = backColor;
        button.FlatStyle = FlatStyle.Flat;
        button.ForeColor = Color.White;
        button.Size = new Size(110, 34);
        button.Text = text;
        button.UseVisualStyleBackColor = false;
    }
}

