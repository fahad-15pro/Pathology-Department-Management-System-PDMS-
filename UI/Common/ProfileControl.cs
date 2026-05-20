namespace PDMS_GR1;

public sealed partial class ProfileControl : UserControl
{
    private readonly DataAccess da = new DataAccess();
    private int _userId;

    public ProfileControl()
    {
        InitializeComponent();
    }

    public ProfileControl(int userId) : this()
    {
        _userId = userId;
        LoadProfile();
    }

    private void LoadProfile()
    {
        Safe(() =>
        {
            var table = da.GetProfile(_userId);
            if (table.Rows.Count == 0)
            {
                return;
            }

            var row = table.Rows[0];
            nameBox.Text = row["Name"].ToString();
            emailBox.Text = row["Email"].ToString();
            phoneBox.Text = row["Phone"].ToString();
            roleBox.Text = row["RoleName"].ToString();

            if (row["RoleName"].ToString() == "Patient")
            {
                detailOneLabel.Visible = true;
                detailOneBox.Visible = true;
                detailTwoLabel.Visible = true;
                detailTwoBox.Visible = true;
                detailOneLabel.Text = "Blood group";
                detailOneBox.Text = row["BloodGroup"].ToString();
                detailTwoLabel.Text = "Address";
                detailTwoBox.Text = row["Address"].ToString();
            }
            else if (row["RoleName"].ToString() == "Doctor")
            {
                detailOneLabel.Visible = true;
                detailOneBox.Visible = true;
                detailTwoLabel.Visible = true;
                detailTwoBox.Visible = true;
                detailOneLabel.Text = "Department";
                detailOneBox.Text = row["DepartmentName"].ToString();
                detailTwoLabel.Text = "Specialization";
                detailTwoBox.Text = row["Specialization"].ToString();
            }
            else
            {
                detailOneLabel.Visible = false;
                detailOneBox.Visible = false;
                detailTwoLabel.Visible = false;
                detailTwoBox.Visible = false;
            }
        });
    }

    private void SaveButton_Click(object sender, EventArgs e)
    {
        Safe(() =>
        {
            da.UpdateUserBasic(_userId, nameBox.Text, emailBox.Text, phoneBox.Text, true);
        });
    }

    private void Safe(Action action)
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            action();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "PDMS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }
}


