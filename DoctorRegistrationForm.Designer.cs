#nullable enable

namespace PDMS_GR1;

partial class DoctorRegistrationForm
{
    private System.ComponentModel.IContainer? components;
    private Panel formPanel = null!;
    private Label titleLabel = null!;
    private Label nameLabel = null!;
    private Label emailLabel = null!;
    private Label passwordLabel = null!;
    private Label phoneLabel = null!;
    private Label departmentLabel = null!;
    private Label specializationLabel = null!;
    private Label qualificationLabel = null!;
    private TextBox nameBox = null!;
    private TextBox emailBox = null!;
    private TextBox passwordBox = null!;
    private TextBox phoneBox = null!;
    private ComboBox departmentBox = null!;
    private TextBox specializationBox = null!;
    private TextBox qualificationBox = null!;
    private FlowLayoutPanel buttonPanel = null!;
    private Button registerButton = null!;
    private Button cancelButton = null!;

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
        formPanel = new Panel();
        titleLabel = new Label();
        nameLabel = new Label();
        emailLabel = new Label();
        passwordLabel = new Label();
        phoneLabel = new Label();
        departmentLabel = new Label();
        specializationLabel = new Label();
        qualificationLabel = new Label();
        nameBox = new TextBox();
        emailBox = new TextBox();
        passwordBox = new TextBox();
        phoneBox = new TextBox();
        departmentBox = new ComboBox();
        specializationBox = new TextBox();
        qualificationBox = new TextBox();
        buttonPanel = new FlowLayoutPanel();
        cancelButton = new Button();
        registerButton = new Button();
        SuspendLayout();
        formPanel.SuspendLayout();
        buttonPanel.SuspendLayout();
        // 
        // DoctorRegistrationForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 248, 250);
        ClientSize = new Size(620, 520);
        MinimumSize = new Size(580, 500);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Doctor Registration";
        // 
        // formPanel
        // 
        formPanel.BackColor = Color.FromArgb(244, 248, 250);
        formPanel.Dock = DockStyle.Fill;
        formPanel.Location = new Point(0, 0);
        formPanel.Margin = new Padding(0);
        formPanel.Name = "formPanel";
        formPanel.Padding = new Padding(28, 24, 28, 24);
        formPanel.Size = new Size(620, 520);
        formPanel.TabIndex = 0;
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = false;
        titleLabel.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(24, 38, 45);
        titleLabel.Location = new Point(28, 28);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(400, 40);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Doctor Registration";
        // 
        // nameLabel
        // 
        nameLabel.AutoSize = false;
        nameLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        nameLabel.ForeColor = Color.FromArgb(24, 38, 45);
        nameLabel.Location = new Point(28, 88);
        nameLabel.Name = "nameLabel";
        nameLabel.Size = new Size(120, 23);
        nameLabel.TabIndex = 1;
        nameLabel.Text = "Name";
        nameLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // emailLabel
        // 
        emailLabel.AutoSize = false;
        emailLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        emailLabel.ForeColor = Color.FromArgb(24, 38, 45);
        emailLabel.Location = new Point(28, 136);
        emailLabel.Name = "emailLabel";
        emailLabel.Size = new Size(120, 23);
        emailLabel.TabIndex = 2;
        emailLabel.Text = "Email";
        emailLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // passwordLabel
        // 
        passwordLabel.AutoSize = false;
        passwordLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        passwordLabel.ForeColor = Color.FromArgb(24, 38, 45);
        passwordLabel.Location = new Point(28, 184);
        passwordLabel.Name = "passwordLabel";
        passwordLabel.Size = new Size(120, 23);
        passwordLabel.TabIndex = 3;
        passwordLabel.Text = "Password";
        passwordLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // phoneLabel
        // 
        phoneLabel.AutoSize = false;
        phoneLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        phoneLabel.ForeColor = Color.FromArgb(24, 38, 45);
        phoneLabel.Location = new Point(28, 232);
        phoneLabel.Name = "phoneLabel";
        phoneLabel.Size = new Size(120, 23);
        phoneLabel.TabIndex = 4;
        phoneLabel.Text = "Phone";
        phoneLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // departmentLabel
        // 
        departmentLabel.AutoSize = false;
        departmentLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        departmentLabel.ForeColor = Color.FromArgb(24, 38, 45);
        departmentLabel.Location = new Point(28, 280);
        departmentLabel.Name = "departmentLabel";
        departmentLabel.Size = new Size(120, 23);
        departmentLabel.TabIndex = 5;
        departmentLabel.Text = "Department";
        departmentLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // specializationLabel
        // 
        specializationLabel.AutoSize = false;
        specializationLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        specializationLabel.ForeColor = Color.FromArgb(24, 38, 45);
        specializationLabel.Location = new Point(28, 328);
        specializationLabel.Name = "specializationLabel";
        specializationLabel.Size = new Size(120, 23);
        specializationLabel.TabIndex = 6;
        specializationLabel.Text = "Specialization";
        specializationLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // qualificationLabel
        // 
        qualificationLabel.AutoSize = false;
        qualificationLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        qualificationLabel.ForeColor = Color.FromArgb(24, 38, 45);
        qualificationLabel.Location = new Point(28, 376);
        qualificationLabel.Name = "qualificationLabel";
        qualificationLabel.Size = new Size(120, 23);
        qualificationLabel.TabIndex = 7;
        qualificationLabel.Text = "Qualification";
        qualificationLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // nameBox
        // 
        nameBox.Location = new Point(160, 85);
        nameBox.Name = "nameBox";
        nameBox.Size = new Size(424, 23);
        nameBox.TabIndex = 1;
        // 
        // emailBox
        // 
        emailBox.Location = new Point(160, 133);
        emailBox.Name = "emailBox";
        emailBox.Size = new Size(424, 23);
        emailBox.TabIndex = 2;
        // 
        // passwordBox
        // 
        passwordBox.Location = new Point(160, 181);
        passwordBox.Name = "passwordBox";
        passwordBox.Size = new Size(424, 23);
        passwordBox.TabIndex = 3;
        passwordBox.UseSystemPasswordChar = true;
        // 
        // phoneBox
        // 
        phoneBox.Location = new Point(160, 229);
        phoneBox.Name = "phoneBox";
        phoneBox.Size = new Size(424, 23);
        phoneBox.TabIndex = 4;
        // 
        // departmentBox
        // 
        departmentBox.DropDownStyle = ComboBoxStyle.DropDownList;
        departmentBox.FormattingEnabled = true;
        departmentBox.Location = new Point(160, 277);
        departmentBox.Name = "departmentBox";
        departmentBox.Size = new Size(424, 23);
        departmentBox.TabIndex = 5;
        // 
        // specializationBox
        // 
        specializationBox.Location = new Point(160, 325);
        specializationBox.Name = "specializationBox";
        specializationBox.Size = new Size(424, 23);
        specializationBox.TabIndex = 6;
        // 
        // qualificationBox
        // 
        qualificationBox.Location = new Point(160, 373);
        qualificationBox.Name = "qualificationBox";
        qualificationBox.Size = new Size(424, 23);
        qualificationBox.TabIndex = 7;
        // 
        // buttonPanel
        // 
        buttonPanel.Controls.Add(cancelButton);
        buttonPanel.Controls.Add(registerButton);
        buttonPanel.FlowDirection = FlowDirection.RightToLeft;
        buttonPanel.Location = new Point(160, 426);
        buttonPanel.Name = "buttonPanel";
        buttonPanel.Size = new Size(424, 40);
        buttonPanel.TabIndex = 8;
        buttonPanel.WrapContents = false;
        // 
        // cancelButton
        // 
        cancelButton.BackColor = Color.Gray;
        cancelButton.FlatStyle = FlatStyle.Flat;
        cancelButton.ForeColor = Color.White;
        cancelButton.Location = new Point(292, 2);
        cancelButton.Margin = new Padding(0, 2, 12, 2);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(120, 36);
        cancelButton.TabIndex = 10;
        cancelButton.Text = "Cancel";
        cancelButton.UseVisualStyleBackColor = false;
        cancelButton.Click += CancelButton_Click;
        // 
        // registerButton
        // 
        registerButton.BackColor = Color.FromArgb(18, 118, 140);
        registerButton.FlatStyle = FlatStyle.Flat;
        registerButton.ForeColor = Color.White;
        registerButton.Location = new Point(160, 2);
        registerButton.Margin = new Padding(0, 2, 0, 2);
        registerButton.Name = "registerButton";
        registerButton.Size = new Size(120, 36);
        registerButton.TabIndex = 9;
        registerButton.Text = "Register";
        registerButton.UseVisualStyleBackColor = false;
        registerButton.Click += RegisterButton_Click;
        // 
        // DoctorRegistrationForm
        // 
        Controls.Add(formPanel);
        formPanel.Controls.Add(titleLabel);
        formPanel.Controls.Add(nameLabel);
        formPanel.Controls.Add(emailLabel);
        formPanel.Controls.Add(passwordLabel);
        formPanel.Controls.Add(phoneLabel);
        formPanel.Controls.Add(departmentLabel);
        formPanel.Controls.Add(specializationLabel);
        formPanel.Controls.Add(qualificationLabel);
        formPanel.Controls.Add(nameBox);
        formPanel.Controls.Add(emailBox);
        formPanel.Controls.Add(passwordBox);
        formPanel.Controls.Add(phoneBox);
        formPanel.Controls.Add(departmentBox);
        formPanel.Controls.Add(specializationBox);
        formPanel.Controls.Add(qualificationBox);
        formPanel.Controls.Add(buttonPanel);
        Name = "DoctorRegistrationForm";
        formPanel.ResumeLayout(false);
        buttonPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
}

