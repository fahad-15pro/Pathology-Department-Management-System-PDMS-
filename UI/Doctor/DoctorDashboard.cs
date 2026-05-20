using PDMS_GR1;

namespace PDMS_GR1.UI.Doctor;

public sealed partial class DoctorDashboard : Form
{
    private readonly int _userId;
    private readonly string _fullName;

    public DoctorDashboard(int userId, string fullName)
    {
        _userId = userId;
        _fullName = fullName;
        InitializeComponent();
        lblUser.Text = _fullName;
        LoadControl(new DashboardControl(_userId, "Doctor"));
    }

    private void LoadControl(Control control)
    {
        contentPanel.Controls.Clear();
        control.Dock = DockStyle.Fill;
        contentPanel.Controls.Add(control);
    }

    private void btnDashboard_Click(object sender, EventArgs e) => LoadControl(new DashboardControl(_userId, "Doctor"));

    private void btnAppointments_Click(object sender, EventArgs e) => LoadControl(new AppointmentsControl(_userId, "Doctor"));

    private void btnReports_Click(object sender, EventArgs e) => LoadControl(new ReportsControl(_userId, "Doctor"));

    private void btnProfile_Click(object sender, EventArgs e) => LoadControl(new ProfileControl(_userId));

    private void btnLogout_Click(object sender, EventArgs e) => Close();
}

