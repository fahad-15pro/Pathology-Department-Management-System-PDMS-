#nullable enable

namespace PDMS_GR1;

partial class DashboardControl
{
    private System.ComponentModel.IContainer? components;
    private TableLayoutPanel mainLayout = null!;
    private TableLayoutPanel headerLayout = null!;
    private Label titleLabel = null!;
    private Button refreshButton = null!;
    private Label profileTitleLabel = null!;
    private TableLayoutPanel profileLayout = null!;
    private Label nameLabel = null!;
    private Label nameValueLabel = null!;
    private Label roleLabel = null!;
    private Label roleValueLabel = null!;
    private Label emailLabel = null!;
    private Label emailValueLabel = null!;
    private Label phoneLabel = null!;
    private Label phoneValueLabel = null!;
    private Label extraTitleLabel = null!;
    private FlowLayoutPanel extraValuePanel = null!;
    private Label metricsTitleLabel = null!;
    private FlowLayoutPanel metricsPanel = null!;
    private Label appointmentsTitleLabel = null!;
    private DataGridView appointmentsGrid = null!;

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
        refreshButton = new Button();
        profileTitleLabel = new Label();
        profileLayout = new TableLayoutPanel();
        nameLabel = new Label();
        nameValueLabel = new Label();
        roleLabel = new Label();
        roleValueLabel = new Label();
        emailLabel = new Label();
        emailValueLabel = new Label();
        phoneLabel = new Label();
        phoneValueLabel = new Label();
        extraTitleLabel = new Label();
        extraValuePanel = new FlowLayoutPanel();
        metricsTitleLabel = new Label();
        metricsPanel = new FlowLayoutPanel();
        appointmentsTitleLabel = new Label();
        appointmentsGrid = new DataGridView();
        SuspendLayout();
        mainLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        profileLayout.SuspendLayout();
        metricsPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)appointmentsGrid).BeginInit();
        // 
        // mainLayout
        // 
        mainLayout.ColumnCount = 1;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.Controls.Add(headerLayout, 0, 0);
        mainLayout.Controls.Add(profileTitleLabel, 0, 1);
        mainLayout.Controls.Add(profileLayout, 0, 2);
        mainLayout.Controls.Add(metricsPanel, 0, 4);
        mainLayout.Controls.Add(appointmentsTitleLabel, 0, 5);
        mainLayout.Controls.Add(appointmentsGrid, 0, 6);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Location = new Point(18, 16);
        mainLayout.Margin = new Padding(0);
        mainLayout.Name = "mainLayout";
        mainLayout.RowCount = 7;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
        mainLayout.RowStyles.Add(new RowStyle());
        mainLayout.RowStyles.Add(new RowStyle());
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 310F));
        mainLayout.RowStyles.Add(new RowStyle());
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.Size = new Size(1520, 841);
        mainLayout.TabIndex = 0;
        // 
        // headerLayout
        // 
        headerLayout.ColumnCount = 2;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle());
        headerLayout.Controls.Add(titleLabel, 0, 0);
        headerLayout.Controls.Add(refreshButton, 1, 0);
        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Location = new Point(0, 0);
        headerLayout.Margin = new Padding(0, 0, 0, 6);
        headerLayout.Name = "headerLayout";
        headerLayout.RowCount = 1;
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
        headerLayout.Size = new Size(1520, 100);
        headerLayout.TabIndex = 0;
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Dock = DockStyle.Left;
        titleLabel.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(24, 38, 45);
        titleLabel.Location = new Point(0, 0);
        titleLabel.Margin = new Padding(0);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(132, 100);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Dashboard";
        // 
        // refreshButton
        // 
        refreshButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        refreshButton.BackColor = Color.FromArgb(18, 118, 140);
        refreshButton.FlatStyle = FlatStyle.Flat;
        refreshButton.ForeColor = Color.White;
        refreshButton.Location = new Point(1400, 0);
        refreshButton.Margin = new Padding(0);
        refreshButton.Name = "refreshButton";
        refreshButton.Size = new Size(120, 34);
        refreshButton.TabIndex = 1;
        refreshButton.Text = "Refresh";
        refreshButton.UseVisualStyleBackColor = false;
        refreshButton.Click += RefreshButton_Click;
        // 
        // profileTitleLabel
        // 
        profileTitleLabel.AutoSize = true;
        profileTitleLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        profileTitleLabel.ForeColor = Color.FromArgb(24, 38, 45);
        profileTitleLabel.Location = new Point(0, 114);
        profileTitleLabel.Margin = new Padding(0, 8, 0, 4);
        profileTitleLabel.Name = "profileTitleLabel";
        profileTitleLabel.Size = new Size(129, 21);
        profileTitleLabel.TabIndex = 1;
        profileTitleLabel.Text = "Profile summary";
        // 
        // profileLayout
        // 
        profileLayout.ColumnCount = 4;
        profileLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
        profileLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        profileLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
        profileLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        profileLayout.Controls.Add(nameLabel, 0, 0);
        profileLayout.Controls.Add(nameValueLabel, 1, 0);
        profileLayout.Controls.Add(roleLabel, 2, 0);
        profileLayout.Controls.Add(roleValueLabel, 3, 0);
        profileLayout.Controls.Add(emailLabel, 0, 1);
        profileLayout.Controls.Add(emailValueLabel, 1, 1);
        profileLayout.Controls.Add(phoneLabel, 2, 1);
        profileLayout.Controls.Add(phoneValueLabel, 3, 1);
        profileLayout.Controls.Add(extraTitleLabel, 0, 2);
        profileLayout.Controls.Add(extraValuePanel, 0, 3);
        profileLayout.Dock = DockStyle.Fill;
        profileLayout.Location = new Point(0, 139);
        profileLayout.Margin = new Padding(0, 0, 0, 6);
        profileLayout.Name = "profileLayout";
        profileLayout.RowCount = 4;
        profileLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        profileLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        profileLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
        profileLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 138F));
        profileLayout.Size = new Size(1520, 216);
        profileLayout.TabIndex = 2;
        // 
        // nameLabel
        // 
        ConfigureProfileLabel(nameLabel, "Name");
        nameValueLabel.Location = new Point(93, 0);
        nameValueLabel.Name = "nameValueLabel";
        nameValueLabel.Size = new Size(100, 23);
        nameValueLabel.TabIndex = 0;
        MakeValue(nameValueLabel);
        // 
        // roleLabel
        // 
        ConfigureProfileLabel(roleLabel, "Role");
        roleValueLabel.Location = new Point(853, 0);
        roleValueLabel.Name = "roleValueLabel";
        roleValueLabel.Size = new Size(100, 23);
        roleValueLabel.TabIndex = 1;
        MakeValue(roleValueLabel);
        // 
        // emailLabel
        // 
        ConfigureProfileLabel(emailLabel, "Email");
        emailValueLabel.Location = new Point(93, 34);
        emailValueLabel.Name = "emailValueLabel";
        emailValueLabel.Size = new Size(100, 23);
        emailValueLabel.TabIndex = 2;
        MakeValue(emailValueLabel);
        // 
        // phoneLabel
        // 
        ConfigureProfileLabel(phoneLabel, "Phone");
        phoneValueLabel.Location = new Point(853, 34);
        phoneValueLabel.Name = "phoneValueLabel";
        phoneValueLabel.Size = new Size(100, 23);
        phoneValueLabel.TabIndex = 3;
        MakeValue(phoneValueLabel);
        // 
        // extraTitleLabel
        // 
        ConfigureProfileLabel(extraTitleLabel, "Details");
        profileLayout.SetColumnSpan(extraTitleLabel, 4);
        extraTitleLabel.Location = new Point(3, 68);
        extraTitleLabel.Name = "extraTitleLabel";
        extraTitleLabel.Size = new Size(100, 10);
        extraTitleLabel.TabIndex = 4;
        // 
        // extraValuePanel
        // 
        ConfigureDetailPanel(extraValuePanel);
        profileLayout.SetColumnSpan(extraValuePanel, 4);
        extraValuePanel.Location = new Point(3, 81);
        extraValuePanel.Name = "extraValuePanel";
        extraValuePanel.Size = new Size(200, 100);
        extraValuePanel.TabIndex = 5;
        // 
        // metricsPanel
        // 
        metricsPanel.BackColor = Color.Transparent;
        metricsPanel.Controls.Add(metricsTitleLabel);
        metricsPanel.Dock = DockStyle.Fill;
        metricsPanel.FlowDirection = FlowDirection.LeftToRight;
        metricsPanel.Location = new Point(0, 245);
        metricsPanel.Margin = new Padding(0, 0, 0, 6);
        metricsPanel.Name = "metricsPanel";
        metricsPanel.Size = new Size(200, 100);
        metricsPanel.TabIndex = 4;
        metricsPanel.WrapContents = true;
        // 
        // metricsTitleLabel
        // 
        metricsTitleLabel.AutoSize = true;
        metricsTitleLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        metricsTitleLabel.ForeColor = Color.FromArgb(24, 38, 45);
        metricsTitleLabel.Location = new Point(0, 6);
        metricsTitleLabel.Margin = new Padding(0, 6, 0, 4);
        metricsTitleLabel.Name = "metricsTitleLabel";
        metricsTitleLabel.Size = new Size(79, 21);
        metricsTitleLabel.TabIndex = 3;
        metricsTitleLabel.Text = "Overview";
        // 
        // appointmentsTitleLabel
        // 
        appointmentsTitleLabel.AutoSize = true;
        appointmentsTitleLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        appointmentsTitleLabel.ForeColor = Color.FromArgb(24, 38, 45);
        appointmentsTitleLabel.Location = new Point(0, 563);
        appointmentsTitleLabel.Margin = new Padding(0, 8, 0, 4);
        appointmentsTitleLabel.Name = "appointmentsTitleLabel";
        appointmentsTitleLabel.Size = new Size(167, 21);
        appointmentsTitleLabel.TabIndex = 5;
        appointmentsTitleLabel.Text = "Recent appointments";
        // 
        // appointmentsGrid
        // 
        appointmentsGrid.Dock = DockStyle.Fill;
        appointmentsGrid.Location = new Point(0, 588);
        appointmentsGrid.Margin = new Padding(0);
        appointmentsGrid.Name = "appointmentsGrid";
        appointmentsGrid.Size = new Size(1520, 253);
        appointmentsGrid.TabIndex = 0;
        // 
        // DashboardControl
        // 
        BackColor = Color.FromArgb(244, 248, 250);
        Controls.Add(mainLayout);
        Name = "DashboardControl";
        Padding = new Padding(18, 16, 18, 16);
        Size = new Size(1556, 873);
        mainLayout.ResumeLayout(false);
        mainLayout.PerformLayout();
        headerLayout.ResumeLayout(false);
        headerLayout.PerformLayout();
        profileLayout.ResumeLayout(false);
        metricsPanel.ResumeLayout(false);
        metricsPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)appointmentsGrid).EndInit();
        ResumeLayout(false);
    }
}

