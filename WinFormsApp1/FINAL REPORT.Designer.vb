<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FINAL_REPORT
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FINAL_REPORT))
        lblFinalReport = New Label()
        btnBack = New Button()
        dgvFinalReport = New DataGridView()
        colName = New DataGridViewTextBoxColumn()
        colStartDate = New DataGridViewTextBoxColumn()
        colEndDate = New DataGridViewTextBoxColumn()
        colTotalIncome = New DataGridViewTextBoxColumn()
        colTotalExpense = New DataGridViewTextBoxColumn()
        colBalance = New DataGridViewTextBoxColumn()
        CType(dgvFinalReport, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblFinalReport
        ' 
        lblFinalReport.Font = New Font("Showcard Gothic", 24F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblFinalReport.Location = New Point(710, 307)
        lblFinalReport.Name = "lblFinalReport"
        lblFinalReport.Size = New Size(337, 54)
        lblFinalReport.TabIndex = 0
        lblFinalReport.Text = "FINAL REPORT"
        lblFinalReport.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.Silver
        btnBack.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBack.Location = New Point(22, 18)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(94, 36)
        btnBack.TabIndex = 2
        btnBack.Text = "BACK"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' dgvFinalReport
        ' 
        dgvFinalReport.BackgroundColor = Color.WhiteSmoke
        dgvFinalReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvFinalReport.Columns.AddRange(New DataGridViewColumn() {colName, colStartDate, colEndDate, colTotalIncome, colTotalExpense, colBalance})
        dgvFinalReport.Location = New Point(394, 405)
        dgvFinalReport.Name = "dgvFinalReport"
        dgvFinalReport.RowHeadersWidth = 51
        dgvFinalReport.Size = New Size(872, 102)
        dgvFinalReport.TabIndex = 3
        ' 
        ' colName
        ' 
        colName.HeaderText = "NAME"
        colName.MinimumWidth = 6
        colName.Name = "colName"
        colName.Width = 125
        ' 
        ' colStartDate
        ' 
        colStartDate.HeaderText = "START DATE"
        colStartDate.MinimumWidth = 6
        colStartDate.Name = "colStartDate"
        colStartDate.Width = 125
        ' 
        ' colEndDate
        ' 
        colEndDate.HeaderText = "END DATE"
        colEndDate.MinimumWidth = 6
        colEndDate.Name = "colEndDate"
        colEndDate.Width = 125
        ' 
        ' colTotalIncome
        ' 
        colTotalIncome.HeaderText = "TOTAL_INCOME"
        colTotalIncome.MinimumWidth = 6
        colTotalIncome.Name = "colTotalIncome"
        colTotalIncome.Width = 125
        ' 
        ' colTotalExpense
        ' 
        colTotalExpense.HeaderText = "TOTAL_EXPENSE"
        colTotalExpense.MinimumWidth = 6
        colTotalExpense.Name = "colTotalExpense"
        colTotalExpense.Width = 125
        ' 
        ' colBalance
        ' 
        colBalance.HeaderText = "BALANCE"
        colBalance.MinimumWidth = 6
        colBalance.Name = "colBalance"
        colBalance.Width = 125
        ' 
        ' FINAL_REPORT
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1647, 849)
        Controls.Add(dgvFinalReport)
        Controls.Add(btnBack)
        Controls.Add(lblFinalReport)
        Name = "FINAL_REPORT"
        Text = "FINAL_REPORT"
        WindowState = FormWindowState.Maximized
        CType(dgvFinalReport, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblFinalReport As Label
    Friend WithEvents btnBack As Button
    Friend WithEvents dgvFinalReport As DataGridView
    Friend WithEvents colName As DataGridViewTextBoxColumn
    Friend WithEvents colStartDate As DataGridViewTextBoxColumn
    Friend WithEvents colEndDate As DataGridViewTextBoxColumn
    Friend WithEvents colTotalIncome As DataGridViewTextBoxColumn
    Friend WithEvents colTotalExpense As DataGridViewTextBoxColumn
    Friend WithEvents colBalance As DataGridViewTextBoxColumn
End Class
