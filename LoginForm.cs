using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using PDMS_GR1.UI.Admin;
using PDMS_GR1.UI.Doctor;
using PDMS_GR1.UI.Patient;

namespace PDMS_GR1;

public sealed partial class LoginForm : Form
{
    private readonly DataAccess da = new DataAccess();
    public LoginForm()
    {
        InitializeComponent();
        ApplyModernStyle();
        AddShowPasswordToggle();
        PrepareDatabase();
    }

    private void ApplyModernStyle()
    {
        BackColor = Color.FromArgb(245, 247, 250);
        cardPanel.BackColor = Color.White;
        lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        txtEmail.Font = new Font("Segoe UI", 11);
        txtPassword.Font = new Font("Segoe UI", 11);

        btnLogin.ForeColor = Color.White;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.Font = new Font("Segoe UI", 11, FontStyle.Bold);

        btnReg.LinkColor = Color.FromArgb(52, 120, 246);
    }

    private void AddShowPasswordToggle()
    {
        var chkShowPassword = new CheckBox
        {
            Text = "Show password",
            Font = new Font("Segoe UI", 9),
            AutoSize = true,
            BackColor = Color.White,
            Location = new Point(txtPassword.Left, txtPassword.Bottom + 20)
        };

        chkShowPassword.CheckedChanged += (s, e) =>
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        };

        cardPanel.Controls.Add(chkShowPassword);
        btnLogin.Top = chkShowPassword.Bottom + 15;
        btnReg.Top = btnLogin.Bottom + 25;
        statusLabel.Top = btnReg.Bottom + 5;
    }

    private void PrepareDatabase()
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            da.TestConnection();
            statusLabel.ForeColor = Color.SeaGreen;
            statusLabel.Text = "Login or create a new account.";
        }
        catch
        {
            statusLabel.ForeColor = Color.Firebrick;
            statusLabel.Text = "Database connection failed.";
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        try
        {
            RequireText(txtEmail.Text, "Email");
            RequireText(txtPassword.Text, "Password");

            string query = @"SELECT u.UserID, u.RoleID, r.RoleName, u.Name, u.Email,
       a.AdminID, d.DoctorID, p.PatientID
FROM dbo.Users u
INNER JOIN dbo.Roles r ON r.RoleID = u.RoleID
LEFT JOIN dbo.Admins a ON a.UserID = u.UserID
LEFT JOIN dbo.Doctors d ON d.UserID = u.UserID
LEFT JOIN dbo.Patients p ON p.UserID = u.UserID
WHERE u.Email = @Email AND u.[Password] = @Password AND u.IsActive = 1;";

            var table = da.ExecuteQuery(
                query,
                new SqlParameter[]
                {
                    new SqlParameter("@Email", txtEmail.Text.Trim()),
                    new SqlParameter("@Password", txtPassword.Text.Trim())
                });

            if (table.Rows.Count == 0)
            {
                statusLabel.ForeColor = Color.Firebrick;
                statusLabel.Text = "Invalid email or password.";
                return;
            }

            var row = table.Rows[0];
            int userId = Convert.ToInt32(row["UserID"]);
            string fullName = row["Name"] == DBNull.Value ? string.Empty : (string)row["Name"];
            string roleName = row["RoleName"] == DBNull.Value ? string.Empty : (string)row["RoleName"];

            Hide();

            if (roleName == "Admin")
            {
                using var admin = new AdminDashboard(userId, fullName);
                admin.ShowDialog(this);
            }
            else if (roleName == "Doctor")
            {
                using var doctor = new DoctorDashboard(userId, fullName);
                doctor.ShowDialog(this);
            }
            else
            {
                using var patient = new PatientDashboard(userId, fullName);
                patient.ShowDialog(this);
            }

            Show();
            txtPassword.Clear();
            txtPassword.Focus();
        }
        catch (Exception ex)
        {
            statusLabel.ForeColor = Color.Firebrick;
            statusLabel.Text = ex.Message;
        }
    }

    private void btnReg_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        using var register = new RegisterForm();
        register.ShowDialog(this);
    }

    private void mainLayout_Paint(object sender, PaintEventArgs e)
    {
    }

    private static void RequireText(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"{fieldName} is required.");
        }
    }

    private void lblTitle_Click(object sender, EventArgs e)
    {

    }
}


