namespace desktop.Forms.StudentManagement;

partial class StudentManagementForm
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
        lblTitle = new Label(); lblName = new Label(); lblRollNo = new Label(); lblTotalFee = new Label(); lblPaidFee = new Label(); lblUsername = new Label(); lblPassword = new Label();
        _nameBox = new TextBox(); _rollNoBox = new TextBox(); _totalFeeBox = new TextBox(); _paidFeeBox = new TextBox(); _usernameBox = new TextBox(); _passwordBox = new TextBox(); _searchBox = new TextBox(); _studentsGrid = new DataGridView();
        btnAdd = new Button(); btnUpdate = new Button(); btnDelete = new Button(); btnSaveLogin = new Button(); btnRemoveLogin = new Button(); btnClear = new Button(); btnRefresh = new Button(); btnSearchRoll = new Button(); btnSearchName = new Button(); btnShowAll = new Button(); btnSort = new Button();
        ((System.ComponentModel.ISupportInitialize)_studentsGrid).BeginInit(); SuspendLayout();
        lblTitle.AutoSize = true; lblTitle.Font = new Font("Segoe UI",18F,FontStyle.Bold); lblTitle.Location = new Point(24,18); lblTitle.Text = "Manage Students & Logins";
        lblName.AutoSize=true; lblName.Location=new Point(24,68); lblName.Text="Student Name"; _nameBox.SetBounds(24,90,320,28);
        lblRollNo.AutoSize=true; lblRollNo.Location=new Point(24,130); lblRollNo.Text="Roll No"; _rollNoBox.SetBounds(24,152,320,28);
        lblTotalFee.AutoSize=true; lblTotalFee.Location=new Point(24,192); lblTotalFee.Text="Total Fee"; _totalFeeBox.SetBounds(24,214,320,28);
        lblPaidFee.AutoSize=true; lblPaidFee.Location=new Point(24,254); lblPaidFee.Text="Initial Paid Fee"; _paidFeeBox.SetBounds(24,276,320,28); _paidFeeBox.Text="0";
        lblUsername.AutoSize=true; lblUsername.Location=new Point(24,322); lblUsername.Text="Login Username (optional)"; _usernameBox.SetBounds(24,344,320,28);
        lblPassword.AutoSize=true; lblPassword.Location=new Point(24,384); lblPassword.Text="Login Password (optional)"; _passwordBox.SetBounds(24,406,320,28); _passwordBox.UseSystemPasswordChar=true;
        btnAdd.SetBounds(24,456,100,36); btnAdd.Text="Add"; btnAdd.Click+=AddStudent; btnUpdate.SetBounds(134,456,100,36); btnUpdate.Text="Update"; btnUpdate.Click+=UpdateStudent; btnDelete.SetBounds(244,456,100,36); btnDelete.Text="Delete"; btnDelete.Click+=DeleteStudent;
        btnSaveLogin.SetBounds(24,504,100,36); btnSaveLogin.Text="Save Login"; btnSaveLogin.Click+=SaveLogin; btnRemoveLogin.SetBounds(134,504,110,36); btnRemoveLogin.Text="Remove Login"; btnRemoveLogin.Click+=RemoveLogin; btnClear.SetBounds(252,504,92,36); btnClear.Text="Clear"; btnClear.Click+=btnClear_Click;
        btnRefresh.SetBounds(24,552,150,36); btnRefresh.Text="Refresh All"; btnRefresh.Click+=btnRefresh_Click;
        _searchBox.SetBounds(380,55,250,30)
        btnSearchRoll.SetBounds(638,53,100,34); btnSearchRoll.Text="Search Roll"; btnSearchRoll.Click+=SearchByRollNo; btnSearchName.SetBounds(745,53,105,34); btnSearchName.Text="Search Name"; btnSearchName.Click+=SearchByName;
        btnShowAll.SetBounds(858,53,95,34); btnShowAll.Text="Show All"; btnShowAll.Click+=btnShowAll_Click; btnSort.SetBounds(960,53,150,34); btnSort.Text="Sort Fee ↓"; btnSort.Click+=SortByTotalFee;
        _studentsGrid.Name="dgvStudents"; _studentsGrid.SetBounds(380,100,730,545); _studentsGrid.CellClick+=SelectStudent;
        Controls.AddRange(new Control[]{lblTitle,lblName,_nameBox,lblRollNo,_rollNoBox,lblTotalFee,_totalFeeBox,lblPaidFee,_paidFeeBox,lblUsername,_usernameBox,lblPassword,_passwordBox,btnAdd,btnUpdate,btnDelete,btnSaveLogin,btnRemoveLogin,btnClear,btnRefresh,_searchBox,btnSearchRoll,btnSearchName,btnShowAll,btnSort,_studentsGrid});
        AutoScaleDimensions=new SizeF(10F,25F); AutoScaleMode=AutoScaleMode.Font; BackColor=Color.WhiteSmoke; ClientSize=new Size(1140,680); Name="StudentManagementForm"; StartPosition=FormStartPosition.CenterParent; Text="Manage Students & Logins";
        ((System.ComponentModel.ISupportInitialize)_studentsGrid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
    #endregion

    private Label lblTitle=null!, lblName=null!, lblRollNo=null!, lblTotalFee=null!, lblPaidFee=null!, lblUsername=null!, lblPassword=null!;
    private TextBox _nameBox=null!, _rollNoBox=null!, _totalFeeBox=null!, _paidFeeBox=null!, _usernameBox=null!, _passwordBox=null!, _searchBox=null!;
    private DataGridView _studentsGrid=null!;
    private Button btnAdd=null!, btnUpdate=null!, btnDelete=null!, btnSaveLogin=null!, btnRemoveLogin=null!, btnClear=null!, btnRefresh=null!, btnSearchRoll=null!, btnSearchName=null!, btnShowAll=null!, btnSort=null!;
}
