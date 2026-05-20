using PDMS_GR1;

namespace PDMS_GR1.UI.Patient;

public sealed partial class PatientDashboard : Form
{
    private readonly int _userId;
    private readonly string _fullName;

    public PatientDashboard(int userId, string fullName)
    {
        _userId = userId;
        _fullName = fullName;
        InitializeComponent();
        lblUser.Text = _fullName;
        LoadControl(new DashboardControl(_userId, "Patient"));
    }

    private void LoadControl(Control control)
    {
        contentPanel.Controls.Clear();
        control.Dock = DockStyle.Fill;
        contentPanel.Controls.Add(control);
    }

    private void btnDashboard_Click(object sender, EventArgs e) => LoadControl(new DashboardControl(_userId, "Patient"));

    private void btnAppointments_Click(object sender, EventArgs e) => LoadControl(new AppointmentsControl(_userId, "Patient"));

    private void btnReports_Click(object sender, EventArgs e) => LoadControl(new ReportsControl(_userId, "Patient"));

    private void btnPayments_Click(object sender, EventArgs e) => LoadControl(new PaymentsControl(_userId, "Patient"));

    private void btnProfile_Click(object sender, EventArgs e) => LoadControl(new ProfileControl(_userId));

    private void btnLogout_Click(object sender, EventArgs e) => Close();
}

