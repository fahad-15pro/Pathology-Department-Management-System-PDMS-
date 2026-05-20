#nullable enable

namespace PDMS_GR1;

partial class PatientRegistrationForm
{
    private System.ComponentModel.IContainer? components;
    private Panel formPanel = null!;
    private Label titleLabel = null!;
    private Label nameLabel = null!;
    private Label emailLabel = null!;
    private Label passwordLabel = null!;
    private Label phoneLabel = null!;
    private Label genderLabel = null!;
    private Label dobLabel = null!;
    private Label bloodLabel = null!;
    private Label addressLabel = null!;
    private TextBox nameBox = null!;
    private TextBox emailBox = null!;
    private TextBox passwordBox = null!;
    private TextBox phoneBox = null!;
    private ComboBox genderBox = null!;
    private DateTimePicker dobPicker = null!;
    private ComboBox bloodBox = null!;
    private TextBox addressBox = null!;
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
        genderLabel = new Label();
        dobLabel = new Label();
        bloodLabel = new Label();
        addressLabel = new Label();
        nameBox = new TextBox();
        emailBox = new TextBox();
        passwordBox = new TextBox();
        phoneBox = new TextBox();
        genderBox = new ComboBox();
        dobPicker = new DateTimePicker();
        bloodBox = new ComboBox();
        addressBox = new TextBox();
        buttonPanel = new FlowLayoutPanel();
        cancelButton = new Button();
        registerButton = new Button();
        SuspendLayout();
        formPanel.SuspendLayout();
        buttonPanel.SuspendLayout();
        // 
        // PatientRegistrationForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 248, 250);
        ClientSize = new Size(620, 612);
        MinimumSize = new Size(580, 580);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Patient Registration";
        // 
        // formPanel
        // 
        formPanel.BackColor = Color.FromArgb(244, 248, 250);
        formPanel.Dock = DockStyle.Fill;
        formPanel.Location = new Point(0, 0);
        formPanel.Margin = new Padding(0);
        formPanel.Name = "formPanel";
        formPanel.Padding = new Padding(28, 24, 28, 24);
        formPanel.Size = new Size(620, 612);
        formPanel.TabIndex = 0;
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = false;
        titleLabel.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(24, 38, 45);
        titleLabel.Location = new Point(28, 28);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(420, 40);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Patient Registration";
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
        // genderLabel
        // 
        genderLabel.AutoSize = false;
        genderLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        genderLabel.ForeColor = Color.FromArgb(24, 38, 45);
        genderLabel.Location = new Point(28, 280);
        genderLabel.Name = "genderLabel";
        genderLabel.Size = new Size(120, 23);
        genderLabel.TabIndex = 5;
        genderLabel.Text = "Gender";
        genderLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dobLabel
        // 
        dobLabel.AutoSize = false;
        dobLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dobLabel.ForeColor = Color.FromArgb(24, 38, 45);
        dobLabel.Location = new Point(28, 328);
        dobLabel.Name = "dobLabel";
        dobLabel.Size = new Size(120, 23);
        dobLabel.TabIndex = 6;
        dobLabel.Text = "Date of birth";
        dobLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // bloodLabel
        // 
        bloodLabel.AutoSize = false;
        bloodLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        bloodLabel.ForeColor = Color.FromArgb(24, 38, 45);
        bloodLabel.Location = new Point(28, 376);
        bloodLabel.Name = "bloodLabel";
        bloodLabel.Size = new Size(120, 23);
        bloodLabel.TabIndex = 7;
        bloodLabel.Text = "Blood group";
        bloodLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // addressLabel
        // 
        addressLabel.AutoSize = false;
        addressLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        addressLabel.ForeColor = Color.FromArgb(24, 38, 45);
        addressLabel.Location = new Point(28, 424);
        addressLabel.Name = "addressLabel";
        addressLabel.Size = new Size(120, 23);
        addressLabel.TabIndex = 8;
        addressLabel.Text = "Address";
        addressLabel.TextAlign = ContentAlignment.MiddleLeft;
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
        // genderBox
        // 
        genderBox.DropDownStyle = ComboBoxStyle.DropDownList;
        genderBox.FormattingEnabled = true;
        genderBox.Items.AddRange(new object[] { "Female", "Male", "Other" });
        genderBox.Location = new Point(160, 277);
        genderBox.Name = "genderBox";
        genderBox.Size = new Size(424, 23);
        genderBox.TabIndex = 5;
        genderBox.SelectedIndex = 0;
        // 
        // dobPicker
        // 
        dobPicker.Format = DateTimePickerFormat.Short;
        dobPicker.Location = new Point(160, 325);
        dobPicker.Name = "dobPicker";
        dobPicker.Size = new Size(424, 23);
        dobPicker.TabIndex = 6;
        dobPicker.Value = DateTime.Today.AddYears(-20);
        // 
        // bloodBox
        // 
        bloodBox.DropDownStyle = ComboBoxStyle.DropDownList;
        bloodBox.FormattingEnabled = true;
        bloodBox.Items.AddRange(new object[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
        bloodBox.Location = new Point(160, 373);
        bloodBox.Name = "bloodBox";
        bloodBox.Size = new Size(424, 23);
        bloodBox.TabIndex = 7;
        bloodBox.SelectedIndex = 0;
        // 
        // addressBox
        // 
        addressBox.Location = new Point(160, 421);
        addressBox.Multiline = true;
        addressBox.Name = "addressBox";
        addressBox.Size = new Size(424, 62);
        addressBox.TabIndex = 8;
        // 
        // buttonPanel
        // 
        buttonPanel.Controls.Add(cancelButton);
        buttonPanel.Controls.Add(registerButton);
        buttonPanel.FlowDirection = FlowDirection.RightToLeft;
        buttonPanel.Location = new Point(160, 496);
        buttonPanel.Name = "buttonPanel";
        buttonPanel.Size = new Size(424, 40);
        buttonPanel.TabIndex = 9;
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
        cancelButton.TabIndex = 11;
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
        registerButton.TabIndex = 10;
        registerButton.Text = "Register";
        registerButton.UseVisualStyleBackColor = false;
        registerButton.Click += RegisterButton_Click;
        // 
        // PatientRegistrationForm
        // 
        Controls.Add(formPanel);
        formPanel.Controls.Add(titleLabel);
        formPanel.Controls.Add(nameLabel);
        formPanel.Controls.Add(emailLabel);
        formPanel.Controls.Add(passwordLabel);
        formPanel.Controls.Add(phoneLabel);
        formPanel.Controls.Add(genderLabel);
        formPanel.Controls.Add(dobLabel);
        formPanel.Controls.Add(bloodLabel);
        formPanel.Controls.Add(addressLabel);
        formPanel.Controls.Add(nameBox);
        formPanel.Controls.Add(emailBox);
        formPanel.Controls.Add(passwordBox);
        formPanel.Controls.Add(phoneBox);
        formPanel.Controls.Add(genderBox);
        formPanel.Controls.Add(dobPicker);
        formPanel.Controls.Add(bloodBox);
        formPanel.Controls.Add(addressBox);
        formPanel.Controls.Add(buttonPanel);
        Name = "PatientRegistrationForm";
        formPanel.ResumeLayout(false);
        buttonPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
}

