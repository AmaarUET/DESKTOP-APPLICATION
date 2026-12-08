namespace desktop.Forms.AdminDashboard;

partial class AdminDashboardForm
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
        lblDashboardTitle = new Label();
        btnManageStudents = new Button();
        btnFeeSubmission = new Button();
        btnReports = new Button();
        btnLogout = new Button();
        SuspendLayout();
        // 
        // lblDashboardTitle
        // 
        lblDashboardTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblDashboardTitle.Location = new Point(20, 24);
        lblDashboardTitle.Name = "lblDashboardTitle";
        lblDashboardTitle.Size = new Size(480, 48);
        lblDashboardTitle.TabIndex = 0;
        lblDashboardTitle.Text = "Finance Manager Menu";
        lblDashboardTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // btnManageStudents
        // 
        btnManageStudents.Location = new Point(110, 96);
        btnManageStudents.Name = "btnManageStudents";
        btnManageStudents.Size = new Size(300, 48);
        btnManageStudents.TabIndex = 1;
        btnManageStudents.Text = "Manage Students & Logins";
        btnManageStudents.UseVisualStyleBackColor = true;
        btnManageStudents.Click += btnManageStudents_Click;
        // 
        // btnFeeSubmission
        // 
        btnFeeSubmission.Location = new Point(110, 170);
        btnFeeSubmission.Name = "btnFeeSubmission";
        btnFeeSubmission.Size = new Size(300, 48);
        btnFeeSubmission.TabIndex = 2;
        btnFeeSubmission.Text = "Fee Submission & Details";
        btnFeeSubmission.UseVisualStyleBackColor = true;
        btnFeeSubmission.Click += btnFeeSubmission_Click;
        // 
        // btnReports
        // 
        btnReports.Location = new Point(110, 240);
        btnReports.Name = "btnReports";
        btnReports.Size = new Size(300, 48);
        btnReports.TabIndex = 3;
        btnReports.Text = "Reports, Alphabet & Fee Filters";
        btnReports.UseVisualStyleBackColor = true;
        btnReports.Click += btnReports_Click;
        // 
        // btnLogout
        // 
        btnLogout.Location = new Point(190, 330);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(140, 40);
        btnLogout.TabIndex = 4;
        btnLogout.Text = "Logout";
        btnLogout.UseVisualStyleBackColor = true;
        btnLogout.Click += btnLogout_Click;
        // 
        // AdminDashboardForm
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.WhiteSmoke;
        ClientSize = new Size(520, 415);
        Controls.Add(btnLogout);
        Controls.Add(btnReports);
        Controls.Add(btnFeeSubmission);
        Controls.Add(btnManageStudents);
        Controls.Add(lblDashboardTitle);
        Name = "AdminDashboardForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Finance Manager Menu";
        ResumeLayout(false);
    }

    #endregion

    private Label lblDashboardTitle = null!;
    private Button btnManageStudents = null!;
    private Button btnFeeSubmission = null!;
    private Button btnReports = null!;
    private Button btnLogout = null!;
}
