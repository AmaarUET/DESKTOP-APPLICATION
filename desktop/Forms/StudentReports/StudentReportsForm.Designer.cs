namespace desktop.Forms.StudentReports;

partial class StudentReportsForm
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
        lblTitle=new Label(); lblNameKeyword=new Label(); lblMinFee=new Label(); lblMaxFee=new Label(); _nameKeywordBox=new TextBox(); _minFeeBox=new NumericUpDown(); _maxFeeBox=new NumericUpDown(); _reportsGrid=new DataGridView(); _summaryLabel=new Label();
        btnFilter=new Button(); btnFeeRange=new Button(); btnCount=new Button(); btnAll=new Button(); btnPaid=new Button(); btnPending=new Button(); btnSort=new Button();
        ((System.ComponentModel.ISupportInitialize)_minFeeBox).BeginInit(); ((System.ComponentModel.ISupportInitialize)_maxFeeBox).BeginInit(); ((System.ComponentModel.ISupportInitialize)_reportsGrid).BeginInit(); SuspendLayout();
        lblTitle.AutoSize=true; lblTitle.Font=new Font("Segoe UI",18F,FontStyle.Bold); lblTitle.Location=new Point(24,18); lblTitle.Text="Student Fee Reports & Filters";
        lblName.AutoSize=true; lblName.Location=new Point(24,75); lblName.Text="Name contains"; _nameKeywordBox.SetBounds(24,98,190,30)
        lblMinFee.AutoSize=true; lblMinFee.Location=new Point(230,75); lblMinFee.Text="Min Fee"; _minFeeBox.SetBounds(230,98,110,30); _minFeeBox.Maximum=10000000;
        lblMaxFee.AutoSize=true; lblMaxFee.Location=new Point(355,75); lblMaxFee.Text="Max Fee"; _maxFeeBox.SetBounds(355,98,110,30); _maxFeeBox.Maximum=10000000; _maxFeeBox.Value=100000;
        btnFilter.SetBounds(480,95,140,34); btnFilter.Text="Filter Name + Fee"; btnFilter.Click+=FilterByNameAndFee; btnFeeRange.SetBounds(630,95,130,34); btnFeeRange.Text="Fee Range Only"; btnFeeRange.Click+=FilterByFeeRange; btnCount.SetBounds(770,95,120,34); btnCount.Text="Count Matches"; btnCount.Click+=ShowMatchCount;
        btnAll.SetBounds(24,145,115,34); btnAll.Text="Show All"; btnAll.Click+=btnAll_Click; btnPaid.SetBounds(150,145,130,34); btnPaid.Text="Paid Students"; btnPaid.Click+=btnPaid_Click; btnPending.SetBounds(290,145,145,34); btnPending.Text="Pending Students"; btnPending.Click+=btnPending_Click; btnSort.SetBounds(445,145,165,34); btnSort.Text="Sort by Total Fee ↓"; btnSort.Click+=btnSort_Click;
        _reportsGrid.Name="dgvReports"; _reportsGrid.SetBounds(24,195,970,365); _summaryLabel.SetBounds(24,575,970,28); _summaryLabel.Font=new Font("Segoe UI",10F,FontStyle.Bold);
        Controls.AddRange(new Control[]{lblTitle,lblName,_nameKeywordBox,lblMinFee,_minFeeBox,lblMaxFee,_maxFeeBox,btnFilter,btnFeeRange,btnCount,btnAll,btnPaid,btnPending,btnSort,_reportsGrid,_summaryLabel});
        AutoScaleDimensions=new SizeF(10F,25F); AutoScaleMode=AutoScaleMode.Font; BackColor=Color.WhiteSmoke; ClientSize=new Size(1020,620); Name="StudentReportsForm"; StartPosition=FormStartPosition.CenterParent; Text="Student Fee Reports & Filters";
        ((System.ComponentModel.ISupportInitialize)_minFeeBox).EndInit(); ((System.ComponentModel.ISupportInitialize)_maxFeeBox).EndInit(); ((System.ComponentModel.ISupportInitialize)_reportsGrid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
    #endregion

    private Label lblTitle=null!, lblName=null!, lblMinFee=null!, lblMaxFee=null!, _summaryLabel=null!;
    private TextBox _nameKeywordBox=null!;
    private NumericUpDown _minFeeBox=null!, _maxFeeBox=null!;
    private DataGridView _reportsGrid=null!;
    private Button btnFilter=null!, btnFeeRange=null!, btnCount=null!, btnAll=null!, btnPaid=null!, btnPending=null!, btnSort=null!;
}
