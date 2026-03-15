<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EXPENSE_FORM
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EXPENSE_FORM))
        pnlExpenseEntries = New Panel()
        lblExpense_Date = New Label()
        lblExpense_Amt = New Label()
        lblExp_Category = New Label()
        lblBalanceAmt = New Label()
        Label1 = New Label()
        txtExpenseID = New TextBox()
        btnAddExpense = New Button()
        btnSaveExpense = New Button()
        Label2 = New Label()
        btnBack = New Button()
        pnlExpenseEntries.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlExpenseEntries
        ' 
        pnlExpenseEntries.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        pnlExpenseEntries.Controls.Add(lblExpense_Date)
        pnlExpenseEntries.Controls.Add(lblExpense_Amt)
        pnlExpenseEntries.Controls.Add(lblExp_Category)
        pnlExpenseEntries.Location = New Point(462, 306)
        pnlExpenseEntries.Name = "pnlExpenseEntries"
        pnlExpenseEntries.Size = New Size(976, 513)
        pnlExpenseEntries.TabIndex = 0
        ' 
        ' lblExpense_Date
        ' 
        lblExpense_Date.AutoSize = True
        lblExpense_Date.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblExpense_Date.Location = New Point(734, 11)
        lblExpense_Date.Name = "lblExpense_Date"
        lblExpense_Date.Size = New Size(145, 28)
        lblExpense_Date.TabIndex = 2
        lblExpense_Date.Text = "EXPENSE_DATE"
        ' 
        ' lblExpense_Amt
        ' 
        lblExpense_Amt.AutoSize = True
        lblExpense_Amt.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblExpense_Amt.Location = New Point(436, 11)
        lblExpense_Amt.Name = "lblExpense_Amt"
        lblExpense_Amt.Size = New Size(140, 28)
        lblExpense_Amt.TabIndex = 1
        lblExpense_Amt.Text = "EXPENSE_AMT"
        ' 
        ' lblExp_Category
        ' 
        lblExp_Category.AutoSize = True
        lblExp_Category.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblExp_Category.Location = New Point(84, 11)
        lblExp_Category.Name = "lblExp_Category"
        lblExp_Category.Size = New Size(149, 28)
        lblExp_Category.TabIndex = 0
        lblExp_Category.Text = "EXP_CATEGORY"
        ' 
        ' lblBalanceAmt
        ' 
        lblBalanceAmt.BackColor = Color.White
        lblBalanceAmt.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblBalanceAmt.Location = New Point(1165, 121)
        lblBalanceAmt.Name = "lblBalanceAmt"
        lblBalanceAmt.Size = New Size(132, 129)
        lblBalanceAmt.TabIndex = 1
        lblBalanceAmt.Text = "BALANCE:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(514, 141)
        Label1.Name = "Label1"
        Label1.Size = New Size(115, 28)
        Label1.TabIndex = 2
        Label1.Text = "EXPENSE ID"
        ' 
        ' txtExpenseID
        ' 
        txtExpenseID.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtExpenseID.Location = New Point(656, 141)
        txtExpenseID.Name = "txtExpenseID"
        txtExpenseID.Size = New Size(125, 34)
        txtExpenseID.TabIndex = 3
        ' 
        ' btnAddExpense
        ' 
        btnAddExpense.BackColor = Color.Silver
        btnAddExpense.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnAddExpense.ForeColor = Color.Black
        btnAddExpense.Location = New Point(730, 236)
        btnAddExpense.Name = "btnAddExpense"
        btnAddExpense.Size = New Size(148, 42)
        btnAddExpense.TabIndex = 4
        btnAddExpense.Text = "ADD EXPENSE "
        btnAddExpense.UseVisualStyleBackColor = False
        ' 
        ' btnSaveExpense
        ' 
        btnSaveExpense.BackColor = Color.Silver
        btnSaveExpense.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnSaveExpense.Location = New Point(941, 236)
        btnSaveExpense.Name = "btnSaveExpense"
        btnSaveExpense.Size = New Size(160, 42)
        btnSaveExpense.TabIndex = 5
        btnSaveExpense.Text = "SAVE EXPENSE"
        btnSaveExpense.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.Font = New Font("Showcard Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(744, 32)
        Label2.Name = "Label2"
        Label2.Size = New Size(331, 92)
        Label2.TabIndex = 6
        Label2.Text = "MANAGE EXPENSE"
        ' 
        ' btnBack
        ' 
        btnBack.Location = New Point(12, 12)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(94, 29)
        btnBack.TabIndex = 7
        btnBack.Text = "BACK"
        btnBack.UseVisualStyleBackColor = True
        ' 
        ' EXPENSE_FORM
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1765, 821)
        Controls.Add(btnBack)
        Controls.Add(Label2)
        Controls.Add(btnSaveExpense)
        Controls.Add(btnAddExpense)
        Controls.Add(txtExpenseID)
        Controls.Add(Label1)
        Controls.Add(lblBalanceAmt)
        Controls.Add(pnlExpenseEntries)
        Name = "EXPENSE_FORM"
        Text = "EXPENSE_FORM"
        WindowState = FormWindowState.Maximized
        pnlExpenseEntries.ResumeLayout(False)
        pnlExpenseEntries.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pnlExpenseEntries As Panel
    Friend WithEvents lblExpense_Date As Label
    Friend WithEvents lblExpense_Amt As Label
    Friend WithEvents lblExp_Category As Label
    Friend WithEvents lblBalanceAmt As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtExpenseID As TextBox
    Friend WithEvents btnAddExpense As Button
    Friend WithEvents btnSaveExpense As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents btnBack As Button
End Class
