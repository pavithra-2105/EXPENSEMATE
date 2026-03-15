<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class INCOME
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(INCOME))
        lblIncome = New Label()
        lblCategory = New Label()
        btnSave = New Button()
        btnBack = New Button()
        clbIncomeSource = New CheckedListBox()
        lblTotalIncome = New Label()
        txtTotalIncome = New TextBox()
        SuspendLayout()
        ' 
        ' lblIncome
        ' 
        lblIncome.AutoSize = True
        lblIncome.BackColor = Color.Transparent
        lblIncome.Font = New Font("Showcard Gothic", 36F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblIncome.ForeColor = Color.Black
        lblIncome.Location = New Point(759, 162)
        lblIncome.Name = "lblIncome"
        lblIncome.Size = New Size(253, 74)
        lblIncome.TabIndex = 0
        lblIncome.Text = "INCOME"
        ' 
        ' lblCategory
        ' 
        lblCategory.AutoSize = True
        lblCategory.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblCategory.Location = New Point(702, 280)
        lblCategory.Name = "lblCategory"
        lblCategory.Size = New Size(125, 31)
        lblCategory.TabIndex = 1
        lblCategory.Text = "CATEGORY"
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = Color.Silver
        btnSave.Font = New Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnSave.Location = New Point(816, 560)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(143, 52)
        btnSave.TabIndex = 4
        btnSave.Text = "SAVE"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' btnBack
        ' 
        btnBack.Font = New Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnBack.Location = New Point(12, 12)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(137, 42)
        btnBack.TabIndex = 5
        btnBack.Text = "BACK"
        btnBack.UseVisualStyleBackColor = True
        ' 
        ' clbIncomeSource
        ' 
        clbIncomeSource.BackColor = Color.White
        clbIncomeSource.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        clbIncomeSource.FormattingEnabled = True
        clbIncomeSource.Items.AddRange(New Object() {"Salary", "Business Income", "Freelancing", "Rental Income", "Investment Returns (Stocks, Mutual Funds, etc.)", "Interest from Savings", "Pension", "Bonuses & Commissions", "Dividends", "Government Benefits", "OTHERS"})
        clbIncomeSource.Location = New Point(875, 280)
        clbIncomeSource.Name = "clbIncomeSource"
        clbIncomeSource.Size = New Size(249, 103)
        clbIncomeSource.TabIndex = 7
        ' 
        ' lblTotalIncome
        ' 
        lblTotalIncome.AutoSize = True
        lblTotalIncome.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTotalIncome.Location = New Point(689, 445)
        lblTotalIncome.Name = "lblTotalIncome"
        lblTotalIncome.Size = New Size(169, 31)
        lblTotalIncome.TabIndex = 8
        lblTotalIncome.Text = "TOTAL INCOME"
        ' 
        ' txtTotalIncome
        ' 
        txtTotalIncome.BackColor = Color.White
        txtTotalIncome.Font = New Font("Stencil", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtTotalIncome.Location = New Point(875, 442)
        txtTotalIncome.Name = "txtTotalIncome"
        txtTotalIncome.Size = New Size(249, 35)
        txtTotalIncome.TabIndex = 9
        ' 
        ' INCOME
        ' 
        AutoScaleDimensions = New SizeF(13F, 24F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1685, 804)
        Controls.Add(txtTotalIncome)
        Controls.Add(lblTotalIncome)
        Controls.Add(clbIncomeSource)
        Controls.Add(btnBack)
        Controls.Add(btnSave)
        Controls.Add(lblCategory)
        Controls.Add(lblIncome)
        Font = New Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Margin = New Padding(5, 4, 5, 4)
        Name = "INCOME"
        Text = "INCOME"
        WindowState = FormWindowState.Maximized
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblIncome As Label
    Friend WithEvents lblCategory As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents btnBack As Button
    Friend WithEvents clbIncomeSource As CheckedListBox
    Friend WithEvents lblTotalIncome As Label
    Friend WithEvents txtTotalIncome As TextBox
End Class
