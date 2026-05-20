#nullable enable

namespace PDMS_GR1;

partial class ProfileControl
{
    private System.ComponentModel.IContainer? components;
    private Label titleLabel = null!;
    private Label nameLabel = null!;
    private Label emailLabel = null!;
    private Label phoneLabel = null!;
    private Label roleLabel = null!;
    private Label detailOneLabel = null!;
    private Label detailTwoLabel = null!;
    private TextBox nameBox = null!;
    private TextBox emailBox = null!;
    private TextBox phoneBox = null!;
    private TextBox roleBox = null!;
    private TextBox detailOneBox = null!;
    private TextBox detailTwoBox = null!;
    private Button saveButton = null!;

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
        titleLabel = new Label();
        nameLabel = new Label();
        emailLabel = new Label();
        phoneLabel = new Label();
        roleLabel = new Label();
        detailOneLabel = new Label();
        detailTwoLabel = new Label();
        nameBox = new TextBox();
        emailBox = new TextBox();
        phoneBox = new TextBox();
        roleBox = new TextBox();
        detailOneBox = new TextBox();
        detailTwoBox = new TextBox();
        saveButton = new Button();
        SuspendLayout();

        BackColor = Color.FromArgb(244, 248, 250);
        Size = new Size(1120, 560);

        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(24, 38, 45);
        titleLabel.Location = new Point(24, 24);
        titleLabel.Text = "Profile";

        ConfigureLabel(nameLabel, "Name", 40, 86);
        ConfigureInput(nameBox, 150, 82, 300, 23, false);

        ConfigureLabel(emailLabel, "Email", 490, 86);
        ConfigureInput(emailBox, 580, 82, 300, 23, false);

        ConfigureLabel(phoneLabel, "Phone", 40, 132);
        ConfigureInput(phoneBox, 150, 128, 300, 23, false);

        ConfigureLabel(roleLabel, "Role", 490, 132);
        ConfigureInput(roleBox, 580, 128, 300, 23, true);

        ConfigureLabel(detailOneLabel, "Blood group", 40, 178);
        ConfigureInput(detailOneBox, 150, 174, 300, 23, true);

        ConfigureLabel(detailTwoLabel, "Address", 490, 178);
        ConfigureInput(detailTwoBox, 580, 174, 300, 23, true);

        ConfigureButton(saveButton, "Update profile", 150, 230);
        saveButton.Click += SaveButton_Click;

        Controls.Add(titleLabel);
        Controls.Add(nameLabel);
        Controls.Add(nameBox);
        Controls.Add(emailLabel);
        Controls.Add(emailBox);
        Controls.Add(phoneLabel);
        Controls.Add(phoneBox);
        Controls.Add(roleLabel);
        Controls.Add(roleBox);
        Controls.Add(detailOneLabel);
        Controls.Add(detailOneBox);
        Controls.Add(detailTwoLabel);
        Controls.Add(detailTwoBox);
        Controls.Add(saveButton);
        ResumeLayout(false);
        PerformLayout();
    }

    private static void ConfigureLabel(Label label, string text, int x, int y)
    {
        label.AutoSize = true;
        label.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        label.ForeColor = Color.FromArgb(24, 38, 45);
        label.Location = new Point(x, y);
        label.Text = text;
    }

    private static void ConfigureInput(TextBox input, int x, int y, int width, int height, bool readOnly)
    {
        input.Location = new Point(x, y);
        input.Size = new Size(width, height);
        input.ReadOnly = readOnly;
    }

    private static void ConfigureButton(Button button, string text, int x, int y)
    {
        button.BackColor = Color.FromArgb(18, 118, 140);
        button.FlatStyle = FlatStyle.Flat;
        button.ForeColor = Color.White;
        button.Location = new Point(x, y);
        button.Size = new Size(140, 36);
        button.Text = text;
        button.UseVisualStyleBackColor = false;
    }
}

