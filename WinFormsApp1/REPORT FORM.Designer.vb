<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class REPORT_FORM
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(REPORT_FORM))
        lblTitle = New Label()
        lblReportType = New Label()
        cmbReportType = New ComboBox()
        btnGenerateReport = New Button()
        btnBack = New Button()
        txtReportID = New TextBox()
        lblReportID = New Label()
        dtpStartDate = New DateTimePicker()
        dtpEndDate = New DateTimePicker()
        lblStartDate = New Label()
        lblEndDate = New Label()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.BackColor = Color.Transparent
        lblTitle.Font = New Font("Showcard Gothic", 22.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.ForeColor = Color.Black
        lblTitle.Location = New Point(700, 223)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(369, 46)
        lblTitle.TabIndex = 0
        lblTitle.Text = "GENERATE REPORT"
        ' 
        ' lblReportType
        ' 
        lblReportType.AutoSize = True
        lblReportType.BackColor = Color.White
        lblReportType.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblReportType.Location = New Point(681, 420)
        lblReportType.Name = "lblReportType"
        lblReportType.Size = New Size(151, 31)
        lblReportType.TabIndex = 1
        lblReportType.Text = "REPORT TYPE"
        lblReportType.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' cmbReportType
        ' 
        cmbReportType.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbReportType.FormattingEnabled = True
        cmbReportType.Items.AddRange(New Object() {"MONTHLY"})
        cmbReportType.Location = New Point(918, 412)
        cmbReportType.Name = "cmbReportType"
        cmbReportType.Size = New Size(151, 39)
        cmbReportType.TabIndex = 3
        ' 
        ' btnGenerateReport
        ' 
        btnGenerateReport.BackColor = Color.Silver
        btnGenerateReport.Font = New Font("Stencil", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnGenerateReport.Location = New Point(790, 654)
        btnGenerateReport.Name = "btnGenerateReport"
        btnGenerateReport.Size = New Size(191, 53)
        btnGenerateReport.TabIndex = 4
        btnGenerateReport.Text = "GENERATE"
        btnGenerateReport.UseVisualStyleBackColor = False
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.Silver
        btnBack.Font = New Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnBack.Location = New Point(12, 12)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(94, 29)
        btnBack.TabIndex = 5
        btnBack.Text = "BACK"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' txtReportID
        ' 
        txtReportID.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtReportID.Location = New Point(918, 340)
        txtReportID.Name = "txtReportID"
        txtReportID.Size = New Size(151, 38)
        txtReportID.TabIndex = 6
        ' 
        ' lblReportID
        ' 
        lblReportID.BackColor = Color.White
        lblReportID.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblReportID.Location = New Point(669, 345)
        lblReportID.Name = "lblReportID"
        lblReportID.Size = New Size(163, 33)
        lblReportID.TabIndex = 7
        lblReportID.Text = "REPORT ID"
        lblReportID.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' dtpStartDate
        ' 
        dtpStartDate.Font = New Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpStartDate.Location = New Point(918, 485)
        dtpStartDate.Name = "dtpStartDate"
        dtpStartDate.Size = New Size(250, 34)
        dtpStartDate.TabIndex = 8
        ' 
        ' dtpEndDate
        ' 
        dtpEndDate.Font = New Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpEndDate.Location = New Point(918, 556)
        dtpEndDate.Name = "dtpEndDate"
        dtpEndDate.Size = New Size(250, 34)
        dtpEndDate.TabIndex = 9
        ' 
        ' lblStartDate
        ' 
        lblStartDate.AutoSize = True
        lblStartDate.BackColor = Color.White
        lblStartDate.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblStartDate.Location = New Point(681, 488)
        lblStartDate.Name = "lblStartDate"
        lblStartDate.Size = New Size(134, 31)
        lblStartDate.TabIndex = 10
        lblStartDate.Text = "START DATE"
        lblStartDate.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblEndDate
        ' 
        lblEndDate.AutoSize = True
        lblEndDate.BackColor = Color.White
        lblEndDate.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblEndDate.Location = New Point(698, 559)
        lblEndDate.Name = "lblEndDate"
        lblEndDate.Size = New Size(117, 31)
        lblEndDate.TabIndex = 11
        lblEndDate.Text = "END DATE"
        lblEndDate.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' REPORT_FORM
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1686, 844)
        Controls.Add(lblEndDate)
        Controls.Add(lblStartDate)
        Controls.Add(dtpEndDate)
        Controls.Add(dtpStartDate)
        Controls.Add(lblReportID)
        Controls.Add(txtReportID)
        Controls.Add(btnBack)
        Controls.Add(btnGenerateReport)
        Controls.Add(cmbReportType)
        Controls.Add(lblReportType)
        Controls.Add(lblTitle)
        Name = "REPORT_FORM"
        Text = "REPORT_FORM"
        WindowState = FormWindowState.Maximized
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblReportType As Label
    Friend WithEvents cmbReportType As ComboBox
    Friend WithEvents btnGenerateReport As Button
    Friend WithEvents btnBack As Button
    Friend WithEvents txtReportID As TextBox
    Friend WithEvents lblReportID As Label
    Friend WithEvents dtpStartDate As DateTimePicker
    Friend WithEvents dtpEndDate As DateTimePicker
    Friend WithEvents lblStartDate As Label
    Friend WithEvents lblEndDate As Label
End Class
