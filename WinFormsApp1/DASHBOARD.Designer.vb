<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DASHBOARD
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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DASHBOARD))
        btnRecordIncome = New Button()
        btnManageBudget = New Button()
        btnRecordExpense = New Button()
        btnGenerateReport = New Button()
        btnLogout = New Button()
        lblWelcome = New Label()
        lblError = New Label()
        ContextMenuStrip1 = New ContextMenuStrip(components)
        lbldisTotalIncome = New Label()
        SuspendLayout()
        ' 
        ' btnRecordIncome
        ' 
        btnRecordIncome.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        btnRecordIncome.Font = New Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnRecordIncome.Location = New Point(552, 307)
        btnRecordIncome.Margin = New Padding(5, 4, 5, 4)
        btnRecordIncome.Name = "btnRecordIncome"
        btnRecordIncome.Size = New Size(188, 96)
        btnRecordIncome.TabIndex = 2
        btnRecordIncome.Text = "RECORD INCOME"
        btnRecordIncome.UseVisualStyleBackColor = False
        ' 
        ' btnManageBudget
        ' 
        btnManageBudget.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        btnManageBudget.Font = New Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnManageBudget.Location = New Point(756, 307)
        btnManageBudget.Margin = New Padding(5, 4, 5, 4)
        btnManageBudget.Name = "btnManageBudget"
        btnManageBudget.Size = New Size(203, 96)
        btnManageBudget.TabIndex = 3
        btnManageBudget.Text = "MANAGE BUDGET"
        btnManageBudget.UseVisualStyleBackColor = False
        ' 
        ' btnRecordExpense
        ' 
        btnRecordExpense.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        btnRecordExpense.Font = New Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnRecordExpense.Location = New Point(552, 429)
        btnRecordExpense.Margin = New Padding(5, 4, 5, 4)
        btnRecordExpense.Name = "btnRecordExpense"
        btnRecordExpense.Size = New Size(188, 104)
        btnRecordExpense.TabIndex = 4
        btnRecordExpense.Text = "RECORD EXPENSE"
        btnRecordExpense.UseVisualStyleBackColor = False
        ' 
        ' btnGenerateReport
        ' 
        btnGenerateReport.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        btnGenerateReport.Font = New Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnGenerateReport.Location = New Point(756, 429)
        btnGenerateReport.Margin = New Padding(5, 4, 5, 4)
        btnGenerateReport.Name = "btnGenerateReport"
        btnGenerateReport.Size = New Size(203, 104)
        btnGenerateReport.TabIndex = 5
        btnGenerateReport.Text = "GENERATE REPORT"
        btnGenerateReport.UseVisualStyleBackColor = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Silver
        btnLogout.Font = New Font("Stencil", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnLogout.Location = New Point(806, 595)
        btnLogout.Margin = New Padding(5, 4, 5, 4)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(189, 93)
        btnLogout.TabIndex = 6
        btnLogout.Text = "LOGOUT"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' lblWelcome
        ' 
        lblWelcome.BackColor = Color.Transparent
        lblWelcome.Font = New Font("Showcard Gothic", 48F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblWelcome.ForeColor = Color.Black
        lblWelcome.Location = New Point(552, 121)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(689, 115)
        lblWelcome.TabIndex = 7
        lblWelcome.Text = "EXPENSEMATE"
        ' 
        ' lblError
        ' 
        lblError.AutoSize = True
        lblError.BackColor = Color.Transparent
        lblError.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblError.ForeColor = Color.Red
        lblError.Location = New Point(1050, 453)
        lblError.Name = "lblError"
        lblError.Size = New Size(77, 28)
        lblError.TabIndex = 8
        lblError.Text = "lblError"
        lblError.Visible = False
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.ImageScalingSize = New Size(20, 20)
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ContextMenuStrip1.Size = New Size(61, 4)
        ' 
        ' lbldisTotalIncome
        ' 
        lbldisTotalIncome.BackColor = Color.White
        lbldisTotalIncome.Font = New Font("Stencil", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lbldisTotalIncome.Location = New Point(990, 375)
        lbldisTotalIncome.Name = "lbldisTotalIncome"
        lbldisTotalIncome.Size = New Size(286, 65)
        lbldisTotalIncome.TabIndex = 9
        lbldisTotalIncome.Text = "TOTAL INCOME:"
        ' 
        ' DASHBOARD
        ' 
        AutoScaleDimensions = New SizeF(13F, 24F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1693, 741)
        Controls.Add(lbldisTotalIncome)
        Controls.Add(lblError)
        Controls.Add(lblWelcome)
        Controls.Add(btnLogout)
        Controls.Add(btnGenerateReport)
        Controls.Add(btnRecordExpense)
        Controls.Add(btnManageBudget)
        Controls.Add(btnRecordIncome)
        Font = New Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Margin = New Padding(5, 4, 5, 4)
        Name = "DASHBOARD"
        Text = "DASHBOARD"
        WindowState = FormWindowState.Maximized
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblWelcome As Label
    Friend WithEvents btnRecordIncome As Button
    Friend WithEvents btnManageBudget As Button
    Friend WithEvents btnRecordExpense As Button
    Friend WithEvents btnGenerateReport As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents lblError As Label
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents lbldisTotalIncome As Label
End Class
