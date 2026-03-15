<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class budget_form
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(budget_form))
        btnBack = New Button()
        btnAddBudget = New Button()
        btnSaveBudget = New Button()
        panelBudget = New Panel()
        dtpDueDate = New DateTimePicker()
        txtBudget_Amt = New TextBox()
        txtCategory = New TextBox()
        lblDueDate = New Label()
        lblBudgetAmt = New Label()
        lblCategory = New Label()
        lblTitle = New Label()
        Label3 = New Label()
        dtpDate = New DateTimePicker()
        lblAmountLeft = New Label()
        panelBudget.SuspendLayout()
        SuspendLayout()
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.Silver
        btnBack.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBack.Location = New Point(12, 12)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(94, 37)
        btnBack.TabIndex = 0
        btnBack.Text = "BACK"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' btnAddBudget
        ' 
        btnAddBudget.BackColor = Color.Silver
        btnAddBudget.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAddBudget.Location = New Point(669, 307)
        btnAddBudget.Name = "btnAddBudget"
        btnAddBudget.Size = New Size(183, 57)
        btnAddBudget.TabIndex = 1
        btnAddBudget.Text = "ADD BUDGET"
        btnAddBudget.UseVisualStyleBackColor = False
        ' 
        ' btnSaveBudget
        ' 
        btnSaveBudget.BackColor = Color.Silver
        btnSaveBudget.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSaveBudget.Location = New Point(919, 307)
        btnSaveBudget.Name = "btnSaveBudget"
        btnSaveBudget.Size = New Size(178, 57)
        btnSaveBudget.TabIndex = 2
        btnSaveBudget.Text = "SAVE BUDGET"
        btnSaveBudget.UseVisualStyleBackColor = False
        ' 
        ' panelBudget
        ' 
        panelBudget.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        panelBudget.Controls.Add(dtpDueDate)
        panelBudget.Controls.Add(txtBudget_Amt)
        panelBudget.Controls.Add(txtCategory)
        panelBudget.Controls.Add(lblDueDate)
        panelBudget.Controls.Add(lblBudgetAmt)
        panelBudget.Controls.Add(lblCategory)
        panelBudget.Location = New Point(523, 400)
        panelBudget.Name = "panelBudget"
        panelBudget.Size = New Size(783, 493)
        panelBudget.TabIndex = 3
        ' 
        ' dtpDueDate
        ' 
        dtpDueDate.Location = New Point(529, 31)
        dtpDueDate.Name = "dtpDueDate"
        dtpDueDate.Size = New Size(208, 27)
        dtpDueDate.TabIndex = 5
        ' 
        ' txtBudget_Amt
        ' 
        txtBudget_Amt.Location = New Point(291, 31)
        txtBudget_Amt.Name = "txtBudget_Amt"
        txtBudget_Amt.Size = New Size(167, 27)
        txtBudget_Amt.TabIndex = 4
        ' 
        ' txtCategory
        ' 
        txtCategory.Location = New Point(25, 31)
        txtCategory.Name = "txtCategory"
        txtCategory.Size = New Size(170, 27)
        txtCategory.TabIndex = 3
        ' 
        ' lblDueDate
        ' 
        lblDueDate.AutoSize = True
        lblDueDate.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDueDate.Location = New Point(560, 0)
        lblDueDate.Name = "lblDueDate"
        lblDueDate.Size = New Size(109, 28)
        lblDueDate.TabIndex = 2
        lblDueDate.Text = "DUE DATE"
        ' 
        ' lblBudgetAmt
        ' 
        lblBudgetAmt.AutoSize = True
        lblBudgetAmt.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblBudgetAmt.Location = New Point(301, 2)
        lblBudgetAmt.Name = "lblBudgetAmt"
        lblBudgetAmt.Size = New Size(144, 28)
        lblBudgetAmt.TabIndex = 1
        lblBudgetAmt.Text = "BUDGET_AMT"
        ' 
        ' lblCategory
        ' 
        lblCategory.AutoSize = True
        lblCategory.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblCategory.Location = New Point(55, 0)
        lblCategory.Name = "lblCategory"
        lblCategory.Size = New Size(114, 28)
        lblCategory.TabIndex = 0
        lblCategory.Text = "CATEGORY"
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Showcard Gothic", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(739, 37)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(358, 50)
        lblTitle.TabIndex = 4
        lblTitle.Text = "MANAGE BUDGET"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(523, 174)
        Label3.Name = "Label3"
        Label3.Size = New Size(66, 31)
        Label3.TabIndex = 6
        Label3.Text = "DATE"
        ' 
        ' dtpDate
        ' 
        dtpDate.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpDate.Location = New Point(633, 174)
        dtpDate.Name = "dtpDate"
        dtpDate.Size = New Size(250, 38)
        dtpDate.TabIndex = 8
        ' 
        ' lblAmountLeft
        ' 
        lblAmountLeft.BackColor = Color.White
        lblAmountLeft.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAmountLeft.Location = New Point(1118, 153)
        lblAmountLeft.Name = "lblAmountLeft"
        lblAmountLeft.Size = New Size(176, 109)
        lblAmountLeft.TabIndex = 9
        lblAmountLeft.Text = "AMOUNT LEFT:"
        ' 
        ' budget_form
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1725, 834)
        Controls.Add(lblAmountLeft)
        Controls.Add(dtpDate)
        Controls.Add(Label3)
        Controls.Add(lblTitle)
        Controls.Add(panelBudget)
        Controls.Add(btnSaveBudget)
        Controls.Add(btnAddBudget)
        Controls.Add(btnBack)
        Name = "budget_form"
        Text = "budget_form"
        WindowState = FormWindowState.Maximized
        panelBudget.ResumeLayout(False)
        panelBudget.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnBack As Button
    Friend WithEvents btnAddBudget As Button
    Friend WithEvents btnSaveBudget As Button
    Friend WithEvents panelBudget As Panel
    Friend WithEvents dtpDueDate As DateTimePicker
    Friend WithEvents txtBudget_Amt As TextBox
    Friend WithEvents txtCategory As TextBox
    Friend WithEvents lblDueDate As Label
    Friend WithEvents lblBudgetAmt As Label
    Friend WithEvents lblCategory As Label
    Friend WithEvents lblTitle As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents dtpDate As DateTimePicker
    Friend WithEvents lblAmountLeft As Label
End Class
