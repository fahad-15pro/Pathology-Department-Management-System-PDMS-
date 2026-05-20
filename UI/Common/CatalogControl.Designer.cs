#nullable enable

namespace PDMS_GR1;

partial class CatalogControl
{
    private System.ComponentModel.IContainer? components;
    private DataGridView departmentsGrid = null!;
    private DataGridView testsGrid = null!;
    private TextBox departmentNameBox = null!;
    private Button saveDepartmentButton = null!;
    private Button deleteDepartmentButton = null!;
    private Button clearDepartmentButton = null!;
    private ComboBox categoryBox = null!;
    private TextBox testNameBox = null!;
    private TextBox priceBox = null!;
    private Button saveTestButton = null!;
    private Button deleteTestButton = null!;
    private Button clearTestButton = null!;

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
        components = new System.ComponentModel.Container();
        departmentsGrid = new DataGridView();
        testsGrid = new DataGridView();
        departmentNameBox = new TextBox();
        saveDepartmentButton = new Button();
        deleteDepartmentButton = new Button();
        clearDepartmentButton = new Button();
        categoryBox = new ComboBox();
        testNameBox = new TextBox();
        priceBox = new TextBox();
        saveTestButton = new Button();
        deleteTestButton = new Button();
        clearTestButton = new Button();
        ((System.ComponentModel.ISupportInitialize)departmentsGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)testsGrid).BeginInit();
        SuspendLayout();

        BackColor = Color.FromArgb(244, 248, 250);
        Size = new Size(1120, 560);

        MakeTitle("Departments", 24, 22);
        departmentsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        departmentsGrid.Location = new Point(24, 62);
        departmentsGrid.Name = "departmentsGrid";
        departmentsGrid.Size = new Size(430, 230);
        departmentsGrid.SelectionChanged += DepartmentsGrid_SelectionChanged;

        MakeLabel("Name", 24, 318);
        departmentNameBox.Location = new Point(130, 314);
        departmentNameBox.Size = new Size(300, 23);

        ConfigureButton(saveDepartmentButton, "Save department", 130, 404, Color.FromArgb(18, 118, 140), 140);
        saveDepartmentButton.Click += SaveDepartmentButton_Click;

        ConfigureButton(deleteDepartmentButton, "Delete", 282, 404, Color.FromArgb(191, 68, 68), 110);
        deleteDepartmentButton.Click += DeleteDepartmentButton_Click;

        ConfigureButton(clearDepartmentButton, "Clear", 404, 404, Color.Gray, 70);
        clearDepartmentButton.Click += ClearDepartmentButton_Click;

        MakeTitle("Test Categories and Tests", 500, 22);
        testsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        testsGrid.Location = new Point(500, 62);
        testsGrid.Name = "testsGrid";
        testsGrid.Size = new Size(590, 230);
        testsGrid.SelectionChanged += TestsGrid_SelectionChanged;

        MakeLabel("Category", 500, 318);
        categoryBox.DropDownStyle = ComboBoxStyle.DropDownList;
        categoryBox.Location = new Point(575, 314);
        categoryBox.Name = "categoryBox";
        categoryBox.Size = new Size(250, 23);

        MakeLabel("Test name", 500, 358);
        testNameBox.Location = new Point(575, 354);
        testNameBox.Size = new Size(250, 23);

        MakeLabel("Price", 500, 398);
        priceBox.Location = new Point(575, 394);
        priceBox.Size = new Size(120, 23);
        priceBox.Text = "0";

        ConfigureButton(saveTestButton, "Save test", 500, 448, Color.FromArgb(18, 118, 140), 110);
        saveTestButton.Click += SaveTestButton_Click;

        ConfigureButton(deleteTestButton, "Delete test", 622, 448, Color.FromArgb(191, 68, 68), 110);
        deleteTestButton.Click += DeleteTestButton_Click;

        ConfigureButton(clearTestButton, "Reset", 744, 448, Color.Gray, 100);
        clearTestButton.Click += ClearTestButton_Click;

        Controls.Add(departmentsGrid);
        Controls.Add(testsGrid);
        Controls.Add(departmentNameBox);
        Controls.Add(saveDepartmentButton);
        Controls.Add(deleteDepartmentButton);
        Controls.Add(clearDepartmentButton);
        Controls.Add(categoryBox);
        Controls.Add(testNameBox);
        Controls.Add(priceBox);
        Controls.Add(saveTestButton);
        Controls.Add(deleteTestButton);
        Controls.Add(clearTestButton);
        ((System.ComponentModel.ISupportInitialize)departmentsGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)testsGrid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private void MakeTitle(string text, int x, int y) => Controls.Add(new Label
    {
        AutoSize = true,
        Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold),
        ForeColor = Color.FromArgb(24, 38, 45),
        Location = new Point(x, y),
        Text = text
    });

    private void MakeLabel(string text, int x, int y) => Controls.Add(new Label
    {
        AutoSize = true,
        Font = new Font("Segoe UI", 9F, FontStyle.Bold),
        ForeColor = Color.FromArgb(24, 38, 45),
        Location = new Point(x, y),
        Text = text
    });

    private static void ConfigureButton(Button button, string text, int x, int y, Color color, int width)
    {
        button.BackColor = color;
        button.FlatStyle = FlatStyle.Flat;
        button.ForeColor = Color.White;
        button.Location = new Point(x, y);
        button.Size = new Size(width, 34);
        button.Text = text;
        button.UseVisualStyleBackColor = false;
    }
}

