#nullable enable

namespace PDMS_GR1;

partial class LoginForm
{
    private System.ComponentModel.IContainer? components;
    private TableLayoutPanel mainLayout = null!;
    private Panel cardPanel = null!;
    private Label lblTitle = null!;
    private Label lblEmail = null!;
    private Label lblPassword = null!;
    private TextBox txtEmail = null!;
    private TextBox txtPassword = null!;
    private Button btnLogin = null!;
    private LinkLabel btnReg = null!;
    private Label statusLabel = null!;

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
        lblTitle = new Label();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        btnLogin = new Button();
        btnReg = new LinkLabel();
        statusLabel = new Label();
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
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 450F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        mainLayout.Size = new Size(900, 605);
        mainLayout.TabIndex = 0;
        mainLayout.Paint += mainLayout_Paint;
        // 
        // cardPanel
        // 
        cardPanel.BackColor = Color.White;
        cardPanel.Controls.Add(lblTitle);
        cardPanel.Controls.Add(lblEmail);
        cardPanel.Controls.Add(txtEmail);
        cardPanel.Controls.Add(lblPassword);
        cardPanel.Controls.Add(txtPassword);
        cardPanel.Controls.Add(btnLogin);
        cardPanel.Controls.Add(btnReg);
        cardPanel.Controls.Add(statusLabel);
        cardPanel.Dock = DockStyle.Fill;
        cardPanel.Location = new Point(263, 80);
        cardPanel.Name = "cardPanel";
        cardPanel.Padding = new Padding(30);
        cardPanel.Size = new Size(374, 444);
        cardPanel.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(40, 40, 40);
        lblTitle.Location = new Point(30, 5);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(320, 115);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Pathology Department Management System (PDMS)";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        lblTitle.Click += lblTitle_Click;
        // 
        // lblEmail
        // 
        lblEmail.Font = new Font("Segoe UI", 10F);
        lblEmail.Location = new Point(30, 120);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(150, 25);
        lblEmail.TabIndex = 1;
        lblEmail.Text = "Email";
        // 
        // txtEmail
        // 
        txtEmail.Font = new Font("Segoe UI", 11F);
        txtEmail.Location = new Point(30, 145);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(320, 27);
        txtEmail.TabIndex = 2;
        // 
        // lblPassword
        // 
        lblPassword.Font = new Font("Segoe UI", 10F);
        lblPassword.Location = new Point(30, 190);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(150, 25);
        lblPassword.TabIndex = 3;
        lblPassword.Text = "Password";
        // 
        // txtPassword
        // 
        txtPassword.Font = new Font("Segoe UI", 11F);
        txtPassword.Location = new Point(30, 215);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(320, 27);
        txtPassword.TabIndex = 4;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // btnLogin
        // 
        btnLogin.BackColor = Color.FromArgb(52, 120, 246);
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(30, 278);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(320, 45);
        btnLogin.TabIndex = 5;
        btnLogin.Text = "Login";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += btnLogin_Click;
        // 
        // btnReg
        // 
        btnReg.Font = new Font("Segoe UI", 10F);
        btnReg.LinkColor = Color.RoyalBlue;
        btnReg.Location = new Point(30, 350);
        btnReg.Name = "btnReg";
        btnReg.Size = new Size(320, 34);
        btnReg.TabIndex = 6;
        btnReg.TabStop = true;
        btnReg.Text = "Create New Account";
        btnReg.TextAlign = ContentAlignment.MiddleCenter;
        btnReg.LinkClicked += btnReg_LinkClicked;
        // 
        // statusLabel
        // 
        statusLabel.Font = new Font("Segoe UI", 9F);
        statusLabel.ForeColor = Color.DimGray;
        statusLabel.Location = new Point(30, 395);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(320, 30);
        statusLabel.TabIndex = 7;
        statusLabel.Text = "Ready";
        statusLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // LoginForm
        // 
        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(900, 605);
        Controls.Add(mainLayout);
        MinimumSize = new Size(450, 500);
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "PDMS - Login";
        mainLayout.ResumeLayout(false);
        cardPanel.ResumeLayout(false);
        cardPanel.PerformLayout();
        ResumeLayout(false);
    }
}

