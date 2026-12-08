namespace desktop.Forms.StudentPortal;

partial class StudentPortalForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code
    private void InitializeComponent()
    {
        lblTitle = new Label();
        _welcomeLabel = new Label();
        _detailsLabel = new Label();
        lblAmount = new Label();
        _amountBox = new TextBox();
        btnSubmit = new Button();
        btnFillPending = new Button();
        btnRefresh = new Button();
        btnLogout = new Button();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblTitle.Location = new Point(24, 20);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(259, 48);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Student Menu";
        // 
        // _welcomeLabel
        // 
        _welcomeLabel.AutoSize = true;
        _welcomeLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _welcomeLabel.Location = new Point(24, 65);
        _welcomeLabel.Name = "_welcomeLabel";
        _welcomeLabel.Size = new Size(0, 30);
        _welcomeLabel.TabIndex = 1;
        // 
        // _detailsLabel
        // 
        _detailsLabel.BackColor = Color.White;
        _detailsLabel.BorderStyle = BorderStyle.FixedSingle;
        _detailsLabel.Font = new Font("Segoe UI", 11F);
        _detailsLabel.Location = new Point(24, 102);
        _detailsLabel.Name = "_detailsLabel";
        _detailsLabel.Padding = new Padding(12);
        _detailsLabel.Size = new Size(585, 145);
        _detailsLabel.TabIndex = 2;
        _detailsLabel.Click += _detailsLabel_Click;
        // 
        // lblAmount
        // 
        lblAmount.AutoSize = true;
        lblAmount.Location = new Point(24, 268);
        lblAmount.Name = "lblAmount";
        lblAmount.Size = new Size(268, 25);
        lblAmount.TabIndex = 3;
        lblAmount.Text = "Submit Fee by Challan (Amount)";
        // 
        // _amountBox
        // 
        _amountBox.Location = new Point(24, 294);
        _amountBox.Name = "_amountBox";
        _amountBox.Size = new Size(250, 31);
        _amountBox.TabIndex = 4;
        // 
        // btnSubmit
        // 
        btnSubmit.Location = new Point(290, 292);
        btnSubmit.Name = "btnSubmit";
        btnSubmit.Size = new Size(140, 34);
        btnSubmit.TabIndex = 5;
        btnSubmit.Text = "Submit Fee";
        btnSubmit.Click += SubmitFee;
        // 
        // btnFillPending
        // 
        btnFillPending.Location = new Point(445, 292);
        btnFillPending.Name = "btnFillPending";
        btnFillPending.Size = new Size(140, 34);
        btnFillPending.TabIndex = 6;
        btnFillPending.Text = "Fill Pending";
        btnFillPending.Click += btnFillPending_Click;
        // 
        // btnRefresh
        // 
        btnRefresh.Location = new Point(24, 378);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(160, 38);
        btnRefresh.TabIndex = 7;
        btnRefresh.Text = "View Fee Record";
        btnRefresh.Click += btnRefresh_Click;
        // 
        // btnLogout
        // 
        btnLogout.Location = new Point(475, 378);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(130, 38);
        btnLogout.TabIndex = 8;
        btnLogout.Text = "Logout";
        btnLogout.Click += btnLogout_Click;
        // 
        // StudentPortalForm
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.WhiteSmoke;
        ClientSize = new Size(640, 460);
        Controls.Add(lblTitle);
        Controls.Add(_welcomeLabel);
        Controls.Add(_detailsLabel);
        Controls.Add(lblAmount);
        Controls.Add(_amountBox);
        Controls.Add(btnSubmit);
        Controls.Add(btnFillPending);
        Controls.Add(btnRefresh);
        Controls.Add(btnLogout);
        Name = "StudentPortalForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Student Menu";
        ResumeLayout(false);
        PerformLayout();
    }
    #endregion

    private Label lblTitle=null!, _welcomeLabel=null!, _detailsLabel=null!, lblAmount=null!;
    private TextBox _amountBox=null!;
    private Button btnSubmit=null!, btnFillPending=null!, btnRefresh=null!, btnLogout=null!;
}
