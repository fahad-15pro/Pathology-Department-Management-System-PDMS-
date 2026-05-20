using PDMS_GR1;

namespace PDMS_GR1.UI.Admin;

public sealed partial class AdminDashboard : Form
{
    private readonly int _userId;
    private readonly string _fullName;

    public AdminDashboard(int userId, string fullName)
    {
        _userId = userId;
        _fullName = fullName;
        InitializeComponent();
        lblUser.Text = _fullName;
        LoadControl(new DashboardControl(_userId, "Admin"));
    }

    private void LoadControl(Control control)
    {
        contentPanel.Controls.Clear();
        control.Dock = DockStyle.Fill;
        contentPanel.Controls.Add(control);
    }

    private void btnDashboard_Click(object sender, EventArgs e) => LoadControl(new DashboardControl(_userId, "Admin"));

    private void btnUsers_Click(object sender, EventArgs e) => LoadControl(new UsersControl(_userId));

    private void btnTests_Click(object sender, EventArgs e) => LoadControl(new CatalogControl());

    private void btnAppointments_Click(object sender, EventArgs e) => LoadControl(new AppointmentsControl(_userId, "Admin"));

    private void btnReports_Click(object sender, EventArgs e) => LoadControl(new ReportsControl(_userId, "Admin"));

    private void btnPayments_Click(object sender, EventArgs e) => LoadControl(new PaymentsControl(_userId, "Admin"));

    private void btnProfile_Click(object sender, EventArgs e) => LoadControl(new ProfileControl(_userId));

    private void btnLogout_Click(object sender, EventArgs e) => Close();
}

