#nullable enable

namespace PDMS_GR1;

partial class RegisterForm
{
    private System.ComponentModel.IContainer? components;
    private TableLayoutPanel mainLayout = null!;
    private Panel cardPanel = null!;
    private Button btnBack = null!;
    private Label lblTitle = null!;
    private Label lblRole = null!;
    private ComboBox roleBox = null!;
    private Label lblNote = null!;
    private Button btnRegister = null!;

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
        cardPanel = new Panel();
        btnBack = new Button();
        lblTitle = new Label();
        lblRole = new Label();
        roleBox = new ComboBox();
        lblNote = new Label();
        btnRegister = new Button();
        mainLayout.SuspendLayout();
        cardPanel.SuspendLayout();
        SuspendLayout();
        // 
        // mainLayout
        // 
        mainLayout.ColumnCount = 3;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 380F));
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        mainLayout.Controls.Add(cardPanel, 1, 1);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Location = new Point(0, 0);
        mainLayout.Name = "mainLayout";
        mainLayout.RowCount = 3;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 430F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        mainLayout.Size = new Size(900, 594);
        mainLayout.TabIndex = 0;
        // 
        // cardPanel
        // 
        cardPanel.BackColor = Color.White;
        cardPanel.Controls.Add(btnBack);
        cardPanel.Controls.Add(lblTitle);
        cardPanel.Controls.Add(lblRole);
        cardPanel.Controls.Add(roleBox);
        cardPanel.Controls.Add(lblNote);
        cardPanel.Controls.Add(btnRegister);
        cardPanel.Dock = DockStyle.Fill;
        cardPanel.Location = new Point(263, 82);
        cardPanel.Name = "cardPanel";
        cardPanel.Padding = new Padding(30);
        cardPanel.Size = new Size(374, 424);
        cardPanel.TabIndex = 0;
        // 
        // btnBack
        // 
        btnBack.BackColor = Color.White;
        btnBack.FlatAppearance.BorderSize = 0;
        btnBack.FlatStyle = FlatStyle.Flat;
        btnBack.Location = new Point(20, 20);
        btnBack.Name = "btnBack";
        btnBack.Size = new Size(100, 35);
        btnBack.TabIndex = 0;
        btnBack.Text = "Back";
        btnBack.UseVisualStyleBackColor = false;
        btnBack.Click += btnBack_Click;
        // 
        // lblTitle
        // 
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.Location = new Point(30, 70);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(320, 50);
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Create Account";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblRole
        // 
        lblRole.Font = new Font("Segoe UI", 10F);
        lblRole.Location = new Point(30, 145);
        lblRole.Name = "lblRole";
        lblRole.Size = new Size(320, 25);
        lblRole.TabIndex = 2;
        lblRole.Text = "Account type";
        // 
        // roleBox
        // 
        roleBox.DropDownStyle = ComboBoxStyle.DropDownList;
        roleBox.Font = new Font("Segoe UI", 11F);
        roleBox.FormattingEnabled = true;
        roleBox.Items.AddRange(new object[] { "Patient", "Doctor" });
        roleBox.Location = new Point(30, 175);
        roleBox.Name = "roleBox";
        roleBox.Size = new Size(320, 28);
        roleBox.TabIndex = 3;
        // 
        // lblNote
        // 
        lblNote.ForeColor = Color.DimGray;
        lblNote.Location = new Point(30, 225);
        lblNote.Name = "lblNote";
        lblNote.Size = new Size(320, 50);
        lblNote.TabIndex = 4;
        lblNote.Text = "Choose Patient or Doctor, then fill the registration form.";
        lblNote.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // btnRegister
        // 
        btnRegister.BackColor = Color.FromArgb(52, 120, 246);
        btnRegister.FlatAppearance.BorderSize = 0;
        btnRegister.FlatStyle = FlatStyle.Flat;
        btnRegister.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnRegister.ForeColor = Color.White;
        btnRegister.Location = new Point(30, 300);
        btnRegister.Name = "btnRegister";
        btnRegister.Size = new Size(320, 45);
        btnRegister.TabIndex = 5;
        btnRegister.Text = "Continue";
        btnRegister.UseVisualStyleBackColor = false;
        btnRegister.Click += btnRegister_Click;
        // 
        // RegisterForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(900, 594);
        Controls.Add(mainLayout);
        MinimumSize = new Size(500, 520);
        Name = "RegisterForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Create New Account";
        mainLayout.ResumeLayout(false);
        cardPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
}

