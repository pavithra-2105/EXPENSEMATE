<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LOGIN1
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(LOGIN1))
        btnLogin = New Button()
        lblTitle = New Label()
        lblEmail = New Label()
        lblPassword = New Label()
        lblError = New Label()
        linkRegister = New LinkLabel()
        txtEmail = New TextBox()
        txtPassword = New TextBox()
        SuspendLayout()
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.Silver
        btnLogin.Font = New Font("Stencil", 16.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnLogin.Location = New Point(841, 643)
        btnLogin.Margin = New Padding(5, 4, 5, 4)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(182, 60)
        btnLogin.TabIndex = 0
        btnLogin.Text = "LOGIN"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' lblTitle
        ' 
        lblTitle.BackColor = Color.Transparent
        lblTitle.Font = New Font("Stencil", 48F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.ForeColor = Color.Black
        lblTitle.Location = New Point(626, 249)
        lblTitle.Margin = New Padding(5, 0, 5, 0)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(655, 115)
        lblTitle.TabIndex = 2
        lblTitle.Text = "EXPENSEMATE"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblEmail
        ' 
        lblEmail.AutoSize = True
        lblEmail.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblEmail.Location = New Point(807, 422)
        lblEmail.Margin = New Padding(5, 0, 5, 0)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(79, 31)
        lblEmail.TabIndex = 3
        lblEmail.Text = "EMAIL"
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblPassword.Location = New Point(774, 526)
        lblPassword.Margin = New Padding(5, 0, 5, 0)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(132, 31)
        lblPassword.TabIndex = 4
        lblPassword.Text = "PASSWORD"
        ' 
        ' lblError
        ' 
        lblError.AutoSize = True
        lblError.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblError.ForeColor = Color.Red
        lblError.Location = New Point(899, 579)
        lblError.Margin = New Padding(5, 0, 5, 0)
        lblError.Name = "lblError"
        lblError.Size = New Size(58, 20)
        lblError.TabIndex = 5
        lblError.Text = "lblError"
        lblError.Visible = False
        ' 
        ' linkRegister
        ' 
        linkRegister.AutoSize = True
        linkRegister.BackColor = Color.Transparent
        linkRegister.Font = New Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        linkRegister.LinkColor = Color.Red
        linkRegister.Location = New Point(790, 722)
        linkRegister.Margin = New Padding(5, 0, 5, 0)
        linkRegister.Name = "linkRegister"
        linkRegister.Size = New Size(304, 25)
        linkRegister.TabIndex = 7
        linkRegister.TabStop = True
        linkRegister.Text = "Dont have an account? Register here."
        ' 
        ' txtEmail
        ' 
        txtEmail.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtEmail.Location = New Point(956, 415)
        txtEmail.Margin = New Padding(5, 4, 5, 4)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(216, 38)
        txtEmail.TabIndex = 8
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtPassword.Location = New Point(956, 523)
        txtPassword.Margin = New Padding(5, 4, 5, 4)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(216, 38)
        txtPassword.TabIndex = 9
        ' 
        ' LOGIN1
        ' 
        AutoScaleDimensions = New SizeF(14F, 27F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1767, 823)
        Controls.Add(txtPassword)
        Controls.Add(txtEmail)
        Controls.Add(linkRegister)
        Controls.Add(lblError)
        Controls.Add(lblPassword)
        Controls.Add(lblEmail)
        Controls.Add(lblTitle)
        Controls.Add(btnLogin)
        Font = New Font("Stencil", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Margin = New Padding(5, 4, 5, 4)
        Name = "LOGIN1"
        Text = "LOGIN1"
        WindowState = FormWindowState.Maximized
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnLogin As Button
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents lblPassword As Label
    Friend WithEvents lblError As Label
    Friend WithEvents linkRegister As LinkLabel
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtPassword As TextBox
End Class
