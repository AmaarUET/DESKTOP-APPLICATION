namespace desktop;

partial class MainForm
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
        lblTitle = new Label();
        btnAdminLogin = new Button();
        btnStudentLogin = new Button();
        btnExit = new Button();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = false;
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.Location = new Point(20, 40);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(760, 55);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "University Fee Management System";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // btnAdminLogin
        // 
        btnAdminLogin.Location = new Point(255, 160);
        btnAdminLogin.Name = "btnAdminLogin";
        btnAdminLogin.Size = new Size(290, 55);
        btnAdminLogin.TabIndex = 1;
        btnAdminLogin.Text = "Finance Manager Login";
        btnAdminLogin.UseVisualStyleBackColor = true;
        btnAdminLogin.Click += btnAdminLogin_Click;
        // 
        // btnStudentLogin
        // 
        btnStudentLogin.Location = new Point(255, 240);
        btnStudentLogin.Name = "btnStudentLogin";
        btnStudentLogin.Size = new Size(290, 55);
        btnStudentLogin.TabIndex = 2;
        btnStudentLogin.Text = "Student Login";
        btnStudentLogin.UseVisualStyleBackColor = true;
        btnStudentLogin.Click += btnStudentLogin_Click;
        // 
        // btnExit
        // 
        btnExit.Location = new Point(325, 335);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(150, 42);
        btnExit.TabIndex = 3;
        btnExit.Text = "Exit";
        btnExit.UseVisualStyleBackColor = true;
        btnExit.Click += btnExit_Click;
        // 
        // MainForm
        // 
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.WhiteSmoke;
        ClientSize = new Size(800, 460);
        Controls.Add(btnExit);
        Controls.Add(btnStudentLogin);
        Controls.Add(btnAdminLogin);
        Controls.Add(lblTitle);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "University Fee Management System";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle = null!;
    private Button btnAdminLogin = null!;
    private Button btnStudentLogin = null!;
    private Button btnExit = null!;
}
