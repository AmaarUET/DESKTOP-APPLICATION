namespace desktop.Forms.AdminLogin;

partial class AdminLoginForm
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
        lblLoginTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblLoginTitle.Location = new Point(20, 16);
        lblLoginTitle.Name = "lblLoginTitle";
        lblLoginTitle.Size = new Size(380, 40);
        lblLoginTitle.TabIndex = 0;
        lblLoginTitle.Text = "Finance Manager Login";
        lblLoginTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblUsername
        // 
        lblUsername.AutoSize = true;
        lblUsername.Location = new Point(35, 70);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(91, 25);
        lblUsername.TabIndex = 1;
        lblUsername.Text = "Username";
        lblUsername.Click += lblUsername_Click;
        // 
        // txtUsername
        // 
        txtUsername.Location = new Point(35, 98);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(350, 31);
        txtUsername.TabIndex = 2;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(35, 140);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(87, 25);
        lblPassword.TabIndex = 3;
        lblPassword.Text = "Password";
        // 
        // txtPassword
        // 
        txtPassword.Location = new Point(35, 166);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(350, 31);
        txtPassword.TabIndex = 4;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // btnLogin
        // 
        btnLogin.Location = new Point(75, 224);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(120, 38);
        btnLogin.TabIndex = 5;
        btnLogin.Text = "Login";
        btnLogin.UseVisualStyleBackColor = true;
        btnLogin.Click += btnLogin_Click;
        // 
        // btnCancel
        // 
        btnCancel.Location = new Point(220, 224);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(120, 38);
        btnCancel.TabIndex = 6;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = true;
        btnCancel.Click += btnCancel_Click;
        // 
        // AdminLoginForm
        // 
        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.WhiteSmoke;
        CancelButton = btnCancel;
        ClientSize = new Size(420, 295);
        Controls.Add(btnCancel);
        Controls.Add(btnLogin);
        Controls.Add(txtPassword);
        Controls.Add(lblPassword);
        Controls.Add(txtUsername);
        Controls.Add(lblUsername);
        Controls.Add(lblLoginTitle);
        Name = "AdminLoginForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Finance Manager Login";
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
