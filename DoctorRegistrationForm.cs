using System;
using Microsoft.Data.SqlClient;

namespace PDMS_GR1;

public sealed partial class DoctorRegistrationForm : Form
{
    private readonly DataAccess da = new DataAccess();
    public DoctorRegistrationForm()
    {
        InitializeComponent();
        BindDepartments();
    }

    private void BindDepartments()
    {
        try
        {
            string query = "SELECT DepartmentID, DepartmentName FROM dbo.Departments ORDER BY DepartmentName;";
            departmentBox.DataSource = da.ExecuteQuery(query);
            departmentBox.DisplayMember = "DepartmentName";
            departmentBox.ValueMember = "DepartmentID";
        }
        catch
        {
            departmentBox.DataSource = null;
        }
    }

    private void RegisterButton_Click(object sender, EventArgs e)
    {
        try
        {
            RequireText(nameBox.Text, "Name");
            RequireEmail(emailBox.Text);
            RequirePassword(passwordBox.Text);
            RequirePhone(phoneBox.Text);
            RequireText(specializationBox.Text, "Specialization");
            RequireText(qualificationBox.Text, "Qualification");

            if (departmentBox.SelectedValue is null)
            {
                throw new InvalidOperationException("Please select a department.");
            }

            using SqlConnection connection = da.CreateConnection();
            connection.Open();
            using SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                string emailExistsQuery = "SELECT COUNT(*) FROM dbo.Users WHERE Email = @Email;";
                int existingCount = ExecuteScalarInt(
                    connection,
                    transaction,
                    emailExistsQuery,
                    new SqlParameter("@Email", emailBox.Text.Trim()));

                if (existingCount > 0)
                {
                    throw new InvalidOperationException("This email is already registered.");
                }

                string roleIdQuery = "SELECT RoleID FROM dbo.Roles WHERE RoleName = @RoleName;";
                int roleId = ExecuteScalarInt(
                    connection,
                    transaction,
                    roleIdQuery,
                    new SqlParameter("@RoleName", "Doctor"));

                string userInsertQuery = @"INSERT INTO dbo.Users(RoleID, Name, Email, [Password], Phone)
OUTPUT INSERTED.UserID
VALUES (@RoleID, @Name, @Email, @Password, @Phone);";

                int userId = ExecuteScalarInt(
                    connection,
                    transaction,
                    userInsertQuery,
                    new SqlParameter("@RoleID", roleId),
                    new SqlParameter("@Name", nameBox.Text.Trim()),
                    new SqlParameter("@Email", emailBox.Text.Trim()),
                    new SqlParameter("@Password", passwordBox.Text.Trim()),
                    new SqlParameter("@Phone", phoneBox.Text.Trim()));

                string doctorInsertQuery = @"INSERT INTO dbo.Doctors(UserID, DepartmentID, Specialization, Qualification, Phone)
VALUES (@UserID, @DepartmentID, @Specialization, @Qualification, @Phone);";

                ExecuteNonQuery(
                    connection,
                    transaction,
                    doctorInsertQuery,
                    new SqlParameter("@UserID", userId),
                    new SqlParameter("@DepartmentID", Convert.ToInt32(departmentBox.SelectedValue)),
                    new SqlParameter("@Specialization", specializationBox.Text.Trim()),
                    new SqlParameter("@Qualification", qualificationBox.Text.Trim()),
                    new SqlParameter("@Phone", phoneBox.Text.Trim()));

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }

            MessageBox.Show("Doctor account created. You can login now.", "Registration complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Registration failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void CancelButton_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void DoctorRegistrationForm_Load(object sender, EventArgs e)
    {

    }

    private static void RequireText(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(fieldName + " is required.");
        }
    }

    private static void RequireEmail(string value)
    {
        RequireText(value, "Email");
        string text = value.Trim();
        int atIndex = text.IndexOf('@');
        if (text.Length < 5 || atIndex <= 0 || atIndex != text.LastIndexOf('@') || atIndex >= text.Length - 1 || !text.Contains(".") || text.Contains(" "))
        {
            throw new InvalidOperationException("Please enter a valid email address.");
        }
    }

    private static void RequirePassword(string value)
    {
        RequireText(value, "Password");
        if (value.Trim().Length < 5)
        {
            throw new InvalidOperationException("Password must be at least 5 characters.");
        }
    }

    private static void RequirePhone(string value)
    {
        RequireText(value, "Phone");
        string text = value.Trim();
        if (text.Length < 7 || text.Length > 20)
        {
            throw new InvalidOperationException("Phone should be between 7 and 20 characters.");
        }

        foreach (char ch in text)
        {
            if (!char.IsDigit(ch) && ch != '+' && ch != '-' && ch != ' ')
            {
                throw new InvalidOperationException("Phone should contain only digits, spaces, + or -.");
            }
        }
    }

    private static int ExecuteScalarInt(SqlConnection connection, SqlTransaction transaction, string sql, params SqlParameter[] parameters)
    {
        using SqlCommand command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddRange(parameters);
        object value = command.ExecuteScalar();
        if (value == null || value == DBNull.Value)
        {
            return 0;
        }

        return Convert.ToInt32(value);
    }

    private static void ExecuteNonQuery(SqlConnection connection, SqlTransaction transaction, string sql, params SqlParameter[] parameters)
    {
        using SqlCommand command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddRange(parameters);
        command.ExecuteNonQuery();
    }
}


