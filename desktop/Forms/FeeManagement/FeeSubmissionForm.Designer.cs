namespace desktop.Forms.FeeManagement;

partial class FeeSubmissionForm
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
        components = new System.ComponentModel.Container();
        lblTitle = new Label(); lblRollNo = new Label(); lblName = new Label(); lblDetail = new Label(); lblAmount = new Label();
        _rollNoBox = new TextBox(); _nameBox = new TextBox(); _amountBox = new TextBox(); _studentsGrid = new DataGridView();
        btnCheck = new Button(); btnClear = new Button(); btnSubmit = new Button(); btnFillPending = new Button();
        btnAll = new Button(); btnPaid = new Button(); btnPending = new Button();
        ((System.ComponentModel.ISupportInitialize)_studentsGrid).BeginInit();
        SuspendLayout();
        lblTitle.AutoSize = true; lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold); lblTitle.Location = new Point(24, 18); lblTitle.Text = "Fee Submission & Details";
        lblRollNo.AutoSize = true; lblRollNo.Location = new Point(24, 75); lblRollNo.Text = "Roll No";
        _rollNoBox.Location = new Point(24, 100); _rollNoBox.Size = new Size(320, 31);
        lblName.AutoSize = true; lblName.Location = new Point(24, 145); lblName.Text = "Student Name (optional check)";
        _nameBox.Location = new Point(24, 170); _nameBox.Size = new Size(320, 31);
        btnCheck.Location = new Point(24, 215); btnCheck.Size = new Size(150, 36); btnCheck.Text = "Check Fee Detail"; btnCheck.Click += CheckFeeDetail;
        btnClear.Location = new Point(184, 215); btnClear.Size = new Size(100, 36); btnClear.Text = "Clear"; btnClear.Click += btnClear_Click;
        lblDetail.Location = new Point(24, 265); lblDetail.Size = new Size(320, 80); lblDetail.Font = new Font("Segoe UI", 10F); lblDetail.Text = "Select a student or enter Roll No to view fee details.";
        lblAmount.AutoSize = true; lblAmount.Location = new Point(24, 355); lblAmount.Text = "Amount to Submit";
        _amountBox.Location = new Point(24, 380); _amountBox.Size = new Size(320, 31);
        btnSubmit.Location = new Point(24, 425); btnSubmit.Size = new Size(150, 38); btnSubmit.Text = "Submit Fee"; btnSubmit.Click += SubmitFee;
        btnFillPending.Location = new Point(184, 425); btnFillPending.Size = new Size(120, 38); btnFillPending.Text = "Fill Pending"; btnFillPending.Click += FillPendingAmount;
        btnAll.Location = new Point(370, 53); btnAll.Size = new Size(120, 34); btnAll.Text = "All Students"; btnAll.Click += btnAll_Click;
        btnPaid.Location = new Point(500, 53); btnPaid.Size = new Size(130, 34); btnPaid.Text = "Paid Fee (> 0)"; btnPaid.Click += btnPaid_Click;
        btnPending.Location = new Point(640, 53); btnPending.Size = new Size(140, 34); btnPending.Text = "Pending Fee (> 0)"; btnPending.Click += btnPending_Click;
        _studentsGrid.Name = "dgvFeeStudents"; _studentsGrid.Location = new Point(370, 100); _studentsGrid.Size = new Size(620, 470); _studentsGrid.CellClick += SelectStudentFromGrid;
        Controls.AddRange(new Control[] { lblTitle,lblRollNo,_rollNoBox,lblName,_nameBox,btnCheck,btnClear,lblDetail,lblAmount,_amountBox,btnSubmit,btnFillPending,btnAll,btnPaid,btnPending,_studentsGrid });
        AutoScaleDimensions = new SizeF(10F, 25F); AutoScaleMode = AutoScaleMode.Font; BackColor = Color.WhiteSmoke; ClientSize = new Size(1020, 600); Name = "FeeSubmissionForm"; StartPosition = FormStartPosition.CenterParent; Text = "Fee Submission & Details";
        ((System.ComponentModel.ISupportInitialize)_studentsGrid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
    #endregion

    private Label lblTitle = null!, lblRollNo = null!, lblName = null!, lblDetail = null!, lblAmount = null!;
    private TextBox _rollNoBox = null!, _nameBox = null!, _amountBox = null!;
    private DataGridView _studentsGrid = null!;
    private Button btnCheck = null!, btnClear = null!, btnSubmit = null!, btnFillPending = null!, btnAll = null!, btnPaid = null!, btnPending = null!;
}
