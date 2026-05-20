#nullable enable

namespace PDMS_GR1.UI.Admin;

partial class AdminDashboard
{
    private System.ComponentModel.IContainer? components;
    private Panel sidebarPanel = null!;
    private Panel mainPanel = null!;
    private Panel contentPanel = null!;
    private Label lblLogo = null!;
    private Label lblUser = null!;
    private Button btnDashboard = null!;
    private Button btnUsers = null!;
    private Button btnTests = null!;
    private Button btnAppointments = null!;
    private Button btnReports = null!;
    private Button btnPayments = null!;
    private Button btnProfile = null!;
    private Button btnLogout = null!;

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
        sidebarPanel = new Panel();
        lblLogo = new Label();
        lblUser = new Label();
        btnDashboard = new Button();
        btnUsers = new Button();
        btnTests = new Button();
        btnAppointments = new Button();
        btnReports = new Button();
        btnPayments = new Button();
        btnProfile = new Button();
        btnLogout = new Button();
        mainPanel = new Panel();
        contentPanel = new Panel();
        sidebarPanel.SuspendLayout();
        mainPanel.SuspendLayout();
        SuspendLayout();
        // 
        // sidebarPanel
        // 
        sidebarPanel.BackColor = Color.FromArgb(35, 45, 63);
        sidebarPanel.Controls.Add(lblLogo);
        sidebarPanel.Controls.Add(lblUser);
        sidebarPanel.Controls.Add(btnDashboard);
        sidebarPanel.Controls.Add(btnUsers);
        sidebarPanel.Controls.Add(btnTests);
        sidebarPanel.Controls.Add(btnAppointments);
        sidebarPanel.Controls.Add(btnReports);
        sidebarPanel.Controls.Add(btnPayments);
        sidebarPanel.Controls.Add(btnProfile);
        sidebarPanel.Controls.Add(btnLogout);
        sidebarPanel.Dock = DockStyle.Left;
        sidebarPanel.Location = new Point(0, 0);
        sidebarPanel.Name = "sidebarPanel";
        sidebarPanel.Size = new Size(230, 650);
        sidebarPanel.TabIndex = 0;
        // 
        // lblLogo
        // 
        lblLogo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblLogo.ForeColor = Color.White;
        lblLogo.Location = new Point(0, 24);
        lblLogo.Name = "lblLogo";
        lblLogo.Size = new Size(230, 44);
        lblLogo.TabIndex = 0;
        lblLogo.Text = "PDMS";
        lblLogo.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblUser
        // 
        lblUser.ForeColor = Color.Gainsboro;
        lblUser.Location = new Point(12, 70);
        lblUser.Name = "lblUser";
        lblUser.Size = new Size(206, 28);
        lblUser.TabIndex = 1;
        lblUser.Text = "Admin";
        lblUser.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // btnDashboard
        // 
        btnDashboard.BackColor = Color.FromArgb(52, 120, 246);
        btnDashboard.Cursor = Cursors.Hand;
        btnDashboard.FlatAppearance.BorderSize = 0;
        btnDashboard.FlatStyle = FlatStyle.Flat;
        btnDashboard.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnDashboard.ForeColor = Color.White;
        btnDashboard.Location = new Point(20, 118);
        btnDashboard.Name = "btnDashboard";
        btnDashboard.Size = new Size(190, 42);
        btnDashboard.TabIndex = 2;
        btnDashboard.Text = "Dashboard";
        btnDashboard.UseVisualStyleBackColor = false;
        btnDashboard.Click += btnDashboard_Click;
        // 
        // btnUsers
        // 
        btnUsers.BackColor = Color.FromArgb(52, 120, 246);
        btnUsers.Cursor = Cursors.Hand;
        btnUsers.FlatAppearance.BorderSize = 0;
        btnUsers.FlatStyle = FlatStyle.Flat;
        btnUsers.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnUsers.ForeColor = Color.White;
        btnUsers.Location = new Point(20, 170);
        btnUsers.Name = "btnUsers";
        btnUsers.Size = new Size(190, 42);
        btnUsers.TabIndex = 3;
        btnUsers.Text = "Users";
        btnUsers.UseVisualStyleBackColor = false;
        btnUsers.Click += btnUsers_Click;
        // 
        // btnTests
        // 
        btnTests.BackColor = Color.FromArgb(52, 120, 246);
        btnTests.Cursor = Cursors.Hand;
        btnTests.FlatAppearance.BorderSize = 0;
        btnTests.FlatStyle = FlatStyle.Flat;
        btnTests.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnTests.ForeColor = Color.White;
        btnTests.Location = new Point(20, 222);
        btnTests.Name = "btnTests";
        btnTests.Size = new Size(190, 42);
        btnTests.TabIndex = 4;
        btnTests.Text = "Tests";
        btnTests.UseVisualStyleBackColor = false;
        btnTests.Click += btnTests_Click;
        // 
        // btnAppointments
        // 
        btnAppointments.BackColor = Color.FromArgb(52, 120, 246);
        btnAppointments.Cursor = Cursors.Hand;
        btnAppointments.FlatAppearance.BorderSize = 0;
        btnAppointments.FlatStyle = FlatStyle.Flat;
        btnAppointments.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAppointments.ForeColor = Color.White;
        btnAppointments.Location = new Point(20, 274);
        btnAppointments.Name = "btnAppointments";
        btnAppointments.Size = new Size(190, 42);
        btnAppointments.TabIndex = 5;
        btnAppointments.Text = "Appointments";
        btnAppointments.UseVisualStyleBackColor = false;
        btnAppointments.Click += btnAppointments_Click;
        // 
        // btnReports
        // 
        btnReports.BackColor = Color.FromArgb(52, 120, 246);
        btnReports.Cursor = Cursors.Hand;
        btnReports.FlatAppearance.BorderSize = 0;
        btnReports.FlatStyle = FlatStyle.Flat;
        btnReports.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnReports.ForeColor = Color.White;
        btnReports.Location = new Point(20, 326);
        btnReports.Name = "btnReports";
        btnReports.Size = new Size(190, 42);
        btnReports.TabIndex = 6;
        btnReports.Text = "Reports";
        btnReports.UseVisualStyleBackColor = false;
        btnReports.Click += btnReports_Click;
        // 
        // btnPayments
        // 
        btnPayments.BackColor = Color.FromArgb(52, 120, 246);
        btnPayments.Cursor = Cursors.Hand;
        btnPayments.FlatAppearance.BorderSize = 0;
        btnPayments.FlatStyle = FlatStyle.Flat;
        btnPayments.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnPayments.ForeColor = Color.White;
        btnPayments.Location = new Point(20, 378);
        btnPayments.Name = "btnPayments";
        btnPayments.Size = new Size(190, 42);
        btnPayments.TabIndex = 7;
        btnPayments.Text = "Payments";
        btnPayments.UseVisualStyleBackColor = false;
        btnPayments.Click += btnPayments_Click;
        // 
        // btnProfile
        // 
        btnProfile.BackColor = Color.FromArgb(52, 120, 246);
        btnProfile.Cursor = Cursors.Hand;
        btnProfile.FlatAppearance.BorderSize = 0;
        btnProfile.FlatStyle = FlatStyle.Flat;
        btnProfile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnProfile.ForeColor = Color.White;
        btnProfile.Location = new Point(20, 430);
        btnProfile.Name = "btnProfile";
        btnProfile.Size = new Size(190, 42);
        btnProfile.TabIndex = 8;
        btnProfile.Text = "Profile";
        btnProfile.UseVisualStyleBackColor = false;
        btnProfile.Click += btnProfile_Click;
        // 
        // btnLogout
        // 
        btnLogout.Anchor = AnchorStyles.Bottom;
        btnLogout.BackColor = Color.FromArgb(220, 53, 69);
        btnLogout.Cursor = Cursors.Hand;
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnLogout.ForeColor = Color.White;
        btnLogout.Location = new Point(20, 596);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(190, 42);
        btnLogout.TabIndex = 9;
        btnLogout.Text = "Logout";
        btnLogout.UseVisualStyleBackColor = false;
        btnLogout.Click += btnLogout_Click;
        // 
        // mainPanel
        // 
        mainPanel.BackColor = Color.FromArgb(245, 247, 250);
        mainPanel.Controls.Add(contentPanel);
        mainPanel.Dock = DockStyle.Fill;
        mainPanel.Location = new Point(230, 0);
        mainPanel.Name = "mainPanel";
        mainPanel.Size = new Size(970, 650);
        mainPanel.TabIndex = 1;
        // 
        // contentPanel
        // 
        contentPanel.BackColor = Color.White;
        contentPanel.Dock = DockStyle.Fill;
        contentPanel.Location = new Point(0, 0);
        contentPanel.Name = "contentPanel";
        contentPanel.Size = new Size(970, 650);
        contentPanel.TabIndex = 0;
        // 
        // AdminDashboard
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(1200, 650);
        Controls.Add(mainPanel);
        Controls.Add(sidebarPanel);
        MinimumSize = new Size(1000, 600);
        Name = "AdminDashboard";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Admin Dashboard";
        sidebarPanel.ResumeLayout(false);
        mainPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
}

