namespace PDMS_GR1;

public sealed partial class RegisterForm : Form
{
    public RegisterForm()
    {
        InitializeComponent();
        roleBox.SelectedIndex = 0;
    }

    private void btnRegister_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(roleBox.Text))
        {
            MessageBox.Show("Please select a role.", "Registration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Hide();

        if (roleBox.Text == "Doctor")
        {
            using var doctorForm = new DoctorRegistrationForm();
            doctorForm.ShowDialog(this);
        }
        else
        {
            using var patientForm = new PatientRegistrationForm();
            patientForm.ShowDialog(this);
        }

        Close();
    }

    private void btnBack_Click(object sender, EventArgs e)
    {
        Close();
    }
}

