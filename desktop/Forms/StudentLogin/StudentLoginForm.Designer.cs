namespace desktop.Forms.StudentLogin;

partial class StudentLoginForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblLoginTitle = new Label();
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        btnLogin = new Button();
        btnCancel = new Button();
        SuspendLayout();
        // 
        // lblLoginTitle
        // 
        lblLoginTitle.AutoSize = false;
        lblLoginTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblLoginTitle.Location = new Point(20, 16);
        lblLoginTitle.Name = "lblLoginTitle";
        lblLoginTitle.Size = new Size(380, 40);
        lblLoginTitle.TabIndex = 0;
        lblLoginTitle.Text = "Student Login";
        lblLoginTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblUsername
        // 
        lblUsername.AutoSize = true;
        lblUsername.Location = new Point(35, 75);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(73, 20);
        lblUsername.TabIndex = 1;
        lblUsername.Text = "Username";
        // 
        // txtUsername
        // 
        txtUsername.Location = new Point(35, 102);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(350, 27);
        txtUsername.TabIndex = 2;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(35, 145);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(67, 20);
        lblPassword.TabIndex = 3;
        lblPassword.Text = "Password";
        // 
        // txtPassword
        // 
        txtPassword.Location = new Point(35, 172);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(350, 27);
        txtPassword.TabIndex = 4;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // btnLogin
        // 
        btnLogin.Location = new Point(75, 228);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(120, 38);
        btnLogin.TabIndex = 5;
        btnLogin.Text = "Login";
        btnLogin.UseVisualStyleBackColor = true;
        btnLogin.Click += btnLogin_Click;
        // 
        // btnCancel
        // 
        btnCancel.Location = new Point(220, 228);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(120, 38);
        btnCancel.TabIndex = 6;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = true;
        btnCancel.Click += btnCancel_Click;
        // 
        // StudentLoginForm
        // 
        AcceptButton = btnLogin;
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.WhiteSmoke;
        CancelButton = btnCancel;
        ClientSize = new Size(420, 300);
        Controls.Add(btnCancel);
        Controls.Add(btnLogin);
        Controls.Add(txtPassword);
        Controls.Add(lblPassword);
        Controls.Add(txtUsername);
        Controls.Add(lblUsername);
        Controls.Add(lblLoginTitle);
        Name = "StudentLoginForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Student Login";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblLoginTitle = null!;
    private Label lblUsername = null!;
    private TextBox txtUsername = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private Button btnLogin = null!;
    private Button btnCancel = null!;
}
