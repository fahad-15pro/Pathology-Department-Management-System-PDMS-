using Microsoft.Data.SqlClient;

namespace PDMS_GR1;

public sealed partial class CatalogControl : UserControl
{
    private readonly DataAccess da = new DataAccess();
    private int _departmentId;
    private int _testId;

    public CatalogControl()
    {
        InitializeComponent();
        StyleGrid(departmentsGrid);
        StyleGrid(testsGrid);
        LoadCatalogs();
    }

    private void LoadCatalogs()
    {
        Safe(() =>
        {
            departmentsGrid.DataSource = da.ExecuteQuery(
                "SELECT DepartmentID, DepartmentName, Description FROM dbo.Departments ORDER BY DepartmentName;");

            testsGrid.DataSource = da.ExecuteQuery(@"
SELECT t.TestID, t.CategoryID, c.CategoryName, t.TestName, t.Description, t.Price
FROM dbo.Tests t
INNER JOIN dbo.TestCategories c ON c.CategoryID = t.CategoryID
ORDER BY c.CategoryName, t.TestName;");

            BindCombo(
                categoryBox,
                da.ExecuteQuery("SELECT CategoryID, CategoryName, Description FROM dbo.TestCategories ORDER BY CategoryName;"),
                "CategoryName",
                "CategoryID");
            FormatGrids();
        });
    }

    private void FormatGrids()
    {
        HideColumn(departmentsGrid, "DepartmentID");
        HideColumn(departmentsGrid, "Description");
        RenameColumn(departmentsGrid, "DepartmentName", "Department");

        HideColumn(testsGrid, "TestID");
        HideColumn(testsGrid, "CategoryID");
        HideColumn(testsGrid, "Description");
        RenameColumn(testsGrid, "CategoryName", "Category");
        RenameColumn(testsGrid, "TestName", "Test");
        RenameColumn(testsGrid, "Price", "Price");
    }

    private void DepartmentsGrid_SelectionChanged(object sender, EventArgs e)
    {
        if (departmentsGrid.CurrentRow is null || departmentsGrid.CurrentRow.IsNewRow)
        {
            _departmentId = 0;
            return;
        }

        _departmentId = Convert.ToInt32(departmentsGrid.CurrentRow.Cells["DepartmentID"].Value);
        departmentNameBox.Text = departmentsGrid.CurrentRow.Cells["DepartmentName"].Value?.ToString();
    }

    private void TestsGrid_SelectionChanged(object sender, EventArgs e)
    {
        if (testsGrid.CurrentRow is null || testsGrid.CurrentRow.IsNewRow)
        {
            _testId = 0;
            return;
        }

        _testId = Convert.ToInt32(testsGrid.CurrentRow.Cells["TestID"].Value);
        testNameBox.Text = testsGrid.CurrentRow.Cells["TestName"].Value?.ToString();
        priceBox.Text = testsGrid.CurrentRow.Cells["Price"].Value?.ToString();

        var categoryIdValue = testsGrid.CurrentRow.Cells["CategoryID"].Value;
        if (categoryIdValue is not null && categoryIdValue != DBNull.Value)
        {
            categoryBox.SelectedValue = Convert.ToInt32(categoryIdValue);
        }
    }

    private void SaveDepartmentButton_Click(object sender, EventArgs e)
    {
        Safe(() =>
        {
            RequireText(departmentNameBox.Text, "Department name");

            if (_departmentId <= 0)
            {
                da.ExecuteNonQuery(
                    "INSERT INTO dbo.Departments(DepartmentName, Description) VALUES (@Name, @Description);",
                    new SqlParameter[]
                    {
                        new SqlParameter("@Name", departmentNameBox.Text.Trim()),
                        new SqlParameter("@Description", string.Empty)
                    });
            }
            else
            {
                da.ExecuteNonQuery(
                    @"UPDATE dbo.Departments
SET DepartmentName = @Name,
    Description = @Description
WHERE DepartmentID = @DepartmentID;",
                    new SqlParameter[]
                    {
                        new SqlParameter("@DepartmentID", _departmentId),
                        new SqlParameter("@Name", departmentNameBox.Text.Trim()),
                        new SqlParameter("@Description", string.Empty)
                    });
            }

            LoadCatalogs();
        });
    }

    private void DeleteDepartmentButton_Click(object sender, EventArgs e)
    {
        Safe(() =>
        {
            if (_departmentId <= 0)
            {
                throw new InvalidOperationException("Please select a department first.");
            }

            var answer = MessageBox.Show(
                "Delete this department?",
                "Confirm delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            object linkedDoctors = da.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Doctors WHERE DepartmentID = @DepartmentID;",
                new SqlParameter[]
                {
                    new SqlParameter("@DepartmentID", _departmentId)
                });

            if (Convert.ToInt32(linkedDoctors) > 0)
            {
                throw new InvalidOperationException("This department is linked to doctor records. Reassign those doctors first.");
            }

            da.ExecuteNonQuery(
                "DELETE FROM dbo.Departments WHERE DepartmentID = @DepartmentID;",
                new SqlParameter[]
                {
                    new SqlParameter("@DepartmentID", _departmentId)
                });
            ClearDepartmentButton_Click(sender, e);
            LoadCatalogs();
        });
    }

    private void ClearDepartmentButton_Click(object sender, EventArgs e)
    {
        _departmentId = 0;
        departmentNameBox.Clear();
        departmentsGrid.ClearSelection();
    }

    private void SaveTestButton_Click(object sender, EventArgs e)
    {
        Safe(() =>
        {
            if (!decimal.TryParse(priceBox.Text, out var price))
            {
                throw new InvalidOperationException("Price must be numeric.");
            }

            int categoryId = SelectedComboId(categoryBox);
            RequireText(testNameBox.Text, "Test name");

            if (_testId <= 0)
            {
                da.ExecuteNonQuery(
                    @"INSERT INTO dbo.Tests(CategoryID, TestName, Description, Price)
VALUES (@CategoryID, @Name, @Description, @Price);",
                    new SqlParameter[]
                    {
                        new SqlParameter("@CategoryID", categoryId),
                        new SqlParameter("@Name", testNameBox.Text.Trim()),
                        new SqlParameter("@Description", string.Empty),
                        new SqlParameter("@Price", price)
                    });
            }
            else
            {
                da.ExecuteNonQuery(
                    @"UPDATE dbo.Tests
SET CategoryID = @CategoryID,
    TestName = @Name,
    Description = @Description,
    Price = @Price
WHERE TestID = @TestID;",
                    new SqlParameter[]
                    {
                        new SqlParameter("@TestID", _testId),
                        new SqlParameter("@CategoryID", categoryId),
                        new SqlParameter("@Name", testNameBox.Text.Trim()),
                        new SqlParameter("@Description", string.Empty),
                        new SqlParameter("@Price", price)
                    });
            }

            LoadCatalogs();
        });
    }

    private void DeleteTestButton_Click(object sender, EventArgs e)
    {
        Safe(() =>
        {
            if (_testId <= 0)
            {
                throw new InvalidOperationException("Please select a test first.");
            }

            var answer = MessageBox.Show(
                "Delete this test?",
                "Confirm delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            object usedCount = da.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.ReportDetails WHERE TestID = @TestID;",
                new SqlParameter[]
                {
                    new SqlParameter("@TestID", _testId)
                });

            if (Convert.ToInt32(usedCount) > 0)
            {
                throw new InvalidOperationException("This test is already used in reports. Remove the report result first.");
            }

            da.ExecuteNonQuery(
                "DELETE FROM dbo.Tests WHERE TestID = @TestID;",
                new SqlParameter[]
                {
                    new SqlParameter("@TestID", _testId)
                });
            ClearTestButton_Click(sender, e);
            LoadCatalogs();
        });
    }

    private void ClearTestButton_Click(object sender, EventArgs e)
    {
        _testId = 0;
        testNameBox.Clear();
        priceBox.Text = "0";
        categoryBox.SelectedIndex = -1;
        testsGrid.ClearSelection();
    }

    private static void HideColumn(DataGridView grid, string columnName)
    {
        var column = grid.Columns[columnName];
        if (column is not null)
        {
            column.Visible = false;
        }
    }

    private static void RenameColumn(DataGridView grid, string columnName, string headerText)
    {
        var column = grid.Columns[columnName];
        if (column is not null)
        {
            column.HeaderText = headerText;
        }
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

    private static void RequireText(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(fieldName + " is required.");
        }
    }

    private void BindCombo(ComboBox combo, System.Data.DataTable table, string displayMember, string valueMember)
    {
        combo.DataSource = table;
        combo.DisplayMember = displayMember;
        combo.ValueMember = valueMember;
        if (combo.Items.Count > 0)
        {
            combo.SelectedIndex = 0;
        }
    }

    private int SelectedComboId(ComboBox combo)
    {
        if (combo.SelectedValue is null)
        {
            throw new InvalidOperationException("Please select an item.");
        }

        return Convert.ToInt32(combo.SelectedValue);
    }

    private void StyleGrid(DataGridView grid)
    {
        grid.AutoGenerateColumns = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersHeight = 32;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.RowTemplate.Height = 28;
        grid.RowHeadersWidth = 28;
        grid.GridColor = Color.FromArgb(215, 223, 228);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 251, 252);
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(226, 238, 243);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(24, 38, 45);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(18, 118, 140);
        grid.DefaultCellStyle.SelectionForeColor = Color.White;
    }
}


