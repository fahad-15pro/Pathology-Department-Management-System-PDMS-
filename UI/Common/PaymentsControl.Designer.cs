#nullable enable

namespace PDMS_GR1;

partial class PaymentsControl
{
    private System.ComponentModel.IContainer? components;
    private TableLayoutPanel mainLayout = null!;
    private TableLayoutPanel headerLayout = null!;
    private Label titleLabel = null!;
    private Button refreshButton = null!;
    private Label summaryTitleLabel = null!;
    private FlowLayoutPanel summaryPanel = null!;
    private Label paymentTitleLabel = null!;
    private Panel paymentPanel = null!;
    private ComboBox appointmentBox = null!;
    private TextBox amountBox = null!;
    private ComboBox methodBox = null!;
    private Button payButton = null!;
    private Label paymentsTitleLabel = null!;
    private DataGridView paymentsGrid = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        mainLayout = new TableLayoutPanel();
        headerLayout = new TableLayoutPanel();
        titleLabel = new Label();
        refreshButton = new Button();
        summaryTitleLabel = new Label();
        summaryPanel = new FlowLayoutPanel();
        paymentTitleLabel = new Label();
        paymentPanel = new Panel();
        appointmentBox = new ComboBox();
        amountBox = new TextBox();
        methodBox = new ComboBox();
        payButton = new Button();
        paymentsTitleLabel = new Label();
        paymentsGrid = new DataGridView();
        mainLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        paymentPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)paymentsGrid).BeginInit();
        SuspendLayout();
        // 
        // mainLayout
        // 
        mainLayout.ColumnCount = 1;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.Controls.Add(headerLayout, 0, 0);
        mainLayout.Controls.Add(summaryTitleLabel, 0, 1);
        mainLayout.Controls.Add(summaryPanel, 0, 2);
        mainLayout.Controls.Add(paymentTitleLabel, 0, 3);
        mainLayout.Controls.Add(paymentPanel, 0, 4);
        mainLayout.Controls.Add(paymentsTitleLabel, 0, 5);
        mainLayout.Controls.Add(paymentsGrid, 0, 6);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Location = new Point(18, 16);
        mainLayout.Name = "mainLayout";
        mainLayout.RowCount = 7;
        mainLayout.RowStyles.Add(new RowStyle());
        mainLayout.RowStyles.Add(new RowStyle());
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
        mainLayout.RowStyles.Add(new RowStyle());
        mainLayout.RowStyles.Add(new RowStyle());
        mainLayout.RowStyles.Add(new RowStyle());
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.Size = new Size(1493, 841);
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
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        headerLayout.Size = new Size(1493, 100);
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
        titleLabel.Size = new Size(119, 100);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Payments";
        // 
        // refreshButton
        // 
        refreshButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        refreshButton.BackColor = Color.FromArgb(18, 118, 140);
        refreshButton.FlatStyle = FlatStyle.Flat;
        refreshButton.ForeColor = Color.White;
        refreshButton.Location = new Point(1373, 0);
        refreshButton.Margin = new Padding(0);
        refreshButton.Name = "refreshButton";
        refreshButton.Size = new Size(120, 34);
        refreshButton.TabIndex = 1;
        refreshButton.Text = "Refresh";
        refreshButton.UseVisualStyleBackColor = false;
        refreshButton.Click += RefreshButton_Click;
        // 
        // summaryTitleLabel
        // 
        summaryTitleLabel.AutoSize = true;
        summaryTitleLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        summaryTitleLabel.ForeColor = Color.FromArgb(24, 38, 45);
        summaryTitleLabel.Location = new Point(0, 114);
        summaryTitleLabel.Margin = new Padding(0, 8, 0, 4);
        summaryTitleLabel.Name = "summaryTitleLabel";
        summaryTitleLabel.Size = new Size(79, 21);
        summaryTitleLabel.TabIndex = 1;
        summaryTitleLabel.Text = "Overview";
        // 
        // summaryPanel
        // 
        summaryPanel.BackColor = Color.Transparent;
        summaryPanel.Dock = DockStyle.Fill;
        summaryPanel.Location = new Point(0, 139);
        summaryPanel.Margin = new Padding(0, 0, 0, 6);
        summaryPanel.Name = "summaryPanel";
        summaryPanel.Size = new Size(1493, 90);
        summaryPanel.TabIndex = 2;
        // 
        // paymentTitleLabel
        // 
        paymentTitleLabel.AutoSize = true;
        paymentTitleLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        paymentTitleLabel.ForeColor = Color.FromArgb(24, 38, 45);
        paymentTitleLabel.Location = new Point(0, 241);
        paymentTitleLabel.Margin = new Padding(0, 6, 0, 4);
        paymentTitleLabel.Name = "paymentTitleLabel";
        paymentTitleLabel.Size = new Size(111, 21);
        paymentTitleLabel.TabIndex = 3;
        paymentTitleLabel.Text = "New payment";
        paymentTitleLabel.Visible = false;
        // 
        // paymentPanel
        // 
        paymentPanel.BackColor = Color.Transparent;
        paymentPanel.Controls.Add(appointmentBox);
        paymentPanel.Controls.Add(amountBox);
        paymentPanel.Controls.Add(methodBox);
        paymentPanel.Controls.Add(payButton);
        paymentPanel.Dock = DockStyle.Fill;
        paymentPanel.Location = new Point(0, 266);
        paymentPanel.Margin = new Padding(0, 0, 0, 6);
        paymentPanel.Name = "paymentPanel";
        paymentPanel.Size = new Size(1493, 52);
        paymentPanel.TabIndex = 4;
        paymentPanel.Visible = false;
        // 
        // appointmentBox
        // 
        appointmentBox.DropDownStyle = ComboBoxStyle.DropDownList;
        appointmentBox.Location = new Point(95, 12);
        appointmentBox.Name = "appointmentBox";
        appointmentBox.Size = new Size(280, 23);
        appointmentBox.TabIndex = 0;
        appointmentBox.SelectedIndexChanged += AppointmentBox_SelectedIndexChanged;
        // 
        // amountBox
        // 
        amountBox.Location = new Point(455, 12);
        amountBox.Name = "amountBox";
        amountBox.Size = new Size(90, 23);
        amountBox.TabIndex = 1;
        // 
        // methodBox
        // 
        methodBox.DropDownStyle = ComboBoxStyle.DropDownList;
        methodBox.Items.AddRange(new object[] { "Cash", "Card", "bKash", "Nagad" });
        methodBox.Location = new Point(625, 12);
        methodBox.Name = "methodBox";
        methodBox.Size = new Size(110, 23);
        methodBox.TabIndex = 2;
        // 
        // payButton
        // 
        payButton.BackColor = Color.FromArgb(18, 118, 140);
        payButton.FlatStyle = FlatStyle.Flat;
        payButton.ForeColor = Color.White;
        payButton.Location = new Point(755, 8);
        payButton.Name = "payButton";
        payButton.Size = new Size(104, 28);
        payButton.TabIndex = 3;
        payButton.Text = "Pay";
        payButton.UseVisualStyleBackColor = false;
        payButton.Click += PayButton_Click;
        // 
        // paymentsTitleLabel
        // 
        paymentsTitleLabel.AutoSize = true;
        paymentsTitleLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        paymentsTitleLabel.ForeColor = Color.FromArgb(24, 38, 45);
        paymentsTitleLabel.Location = new Point(0, 332);
        paymentsTitleLabel.Margin = new Padding(0, 8, 0, 4);
        paymentsTitleLabel.Name = "paymentsTitleLabel";
        paymentsTitleLabel.Size = new Size(128, 21);
        paymentsTitleLabel.TabIndex = 5;
        paymentsTitleLabel.Text = "Payment history";
        // 
        // paymentsGrid
        // 
        paymentsGrid.Dock = DockStyle.Fill;
        paymentsGrid.Location = new Point(0, 357);
        paymentsGrid.Margin = new Padding(0);
        paymentsGrid.Name = "paymentsGrid";
        paymentsGrid.Size = new Size(1493, 484);
        paymentsGrid.TabIndex = 6;
        // 
        // PaymentsControl
        // 
        BackColor = Color.FromArgb(244, 248, 250);
        Controls.Add(mainLayout);
        Name = "PaymentsControl";
        Padding = new Padding(18, 16, 18, 16);
        Size = new Size(1529, 873);
        mainLayout.ResumeLayout(false);
        mainLayout.PerformLayout();
        headerLayout.ResumeLayout(false);
        headerLayout.PerformLayout();
        paymentPanel.ResumeLayout(false);
        paymentPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)paymentsGrid).EndInit();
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

