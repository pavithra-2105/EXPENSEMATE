<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class registration_form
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(registration_form))
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        txtMobileNo = New Label()
        lblError = New Label()
        lnkBackToLogin = New LinkLabel()
        btnRegister = New Button()
        txtUserID = New TextBox()
        txtEmail = New TextBox()
        txtPassword = New TextBox()
        txtConfirmPassword = New TextBox()
        txtMobile = New TextBox()
        Label10 = New Label()
        txtName = New TextBox()
        Label6 = New Label()
        Label7 = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Showcard Gothic", 36F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Black
        Label1.Location = New Point(531, 106)
        Label1.Name = "Label1"
        Label1.Size = New Size(595, 87)
        Label1.TabIndex = 0
        Label1.Text = "USER REGISTRATION"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(517, 518)
        Label2.Name = "Label2"
        Label2.Size = New Size(68, 28)
        Label2.TabIndex = 1
        Label2.Text = "NAME"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(508, 599)
        Label3.Name = "Label3"
        Label3.Size = New Size(67, 28)
        Label3.TabIndex = 2
        Label3.Text = "EMAIL"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(866, 439)
        Label4.Name = "Label4"
        Label4.Size = New Size(117, 28)
        Label4.TabIndex = 3
        Label4.Text = "PASSWORD"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(843, 518)
        Label5.Name = "Label5"
        Label5.Size = New Size(208, 28)
        Label5.TabIndex = 4
        Label5.Text = "CONFIRM PASSWORD"
        ' 
        ' txtMobileNo
        ' 
        txtMobileNo.AutoSize = True
        txtMobileNo.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtMobileNo.Location = New Point(876, 596)
        txtMobileNo.Name = "txtMobileNo"
        txtMobileNo.Size = New Size(115, 28)
        txtMobileNo.TabIndex = 7
        txtMobileNo.Text = "MOBILE NO"
        ' 
        ' lblError
        ' 
        lblError.AutoSize = True
        lblError.ForeColor = Color.Red
        lblError.Location = New Point(799, 667)
        lblError.Name = "lblError"
        lblError.Size = New Size(58, 20)
        lblError.TabIndex = 8
        lblError.Text = "lblError"
        lblError.Visible = False
        ' 
        ' lnkBackToLogin
        ' 
        lnkBackToLogin.AutoSize = True
        lnkBackToLogin.BackColor = Color.Transparent
        lnkBackToLogin.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lnkBackToLogin.LinkColor = Color.Red
        lnkBackToLogin.Location = New Point(772, 806)
        lnkBackToLogin.Name = "lnkBackToLogin"
        lnkBackToLogin.Size = New Size(130, 28)
        lnkBackToLogin.TabIndex = 9
        lnkBackToLogin.TabStop = True
        lnkBackToLogin.Text = "Back to login."
        ' 
        ' btnRegister
        ' 
        btnRegister.BackColor = Color.Silver
        btnRegister.Font = New Font("Stencil", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnRegister.Location = New Point(767, 749)
        btnRegister.Name = "btnRegister"
        btnRegister.Size = New Size(135, 54)
        btnRegister.TabIndex = 10
        btnRegister.Text = "REGISTER"
        btnRegister.UseVisualStyleBackColor = False
        ' 
        ' txtUserID
        ' 
        txtUserID.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtUserID.Location = New Point(629, 439)
        txtUserID.Name = "txtUserID"
        txtUserID.Size = New Size(125, 34)
        txtUserID.TabIndex = 12
        ' 
        ' txtEmail
        ' 
        txtEmail.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtEmail.Location = New Point(629, 599)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(125, 34)
        txtEmail.TabIndex = 13
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtPassword.Location = New Point(1070, 429)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(125, 34)
        txtPassword.TabIndex = 14
        ' 
        ' txtConfirmPassword
        ' 
        txtConfirmPassword.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtConfirmPassword.Location = New Point(1070, 514)
        txtConfirmPassword.Name = "txtConfirmPassword"
        txtConfirmPassword.PasswordChar = "*"c
        txtConfirmPassword.Size = New Size(125, 34)
        txtConfirmPassword.TabIndex = 15
        ' 
        ' txtMobile
        ' 
        txtMobile.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtMobile.Location = New Point(1070, 598)
        txtMobile.Name = "txtMobile"
        txtMobile.Size = New Size(125, 34)
        txtMobile.TabIndex = 17
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(508, 439)
        Label10.Name = "Label10"
        Label10.Size = New Size(78, 28)
        Label10.TabIndex = 19
        Label10.Text = "USERID"
        ' 
        ' txtName
        ' 
        txtName.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtName.Location = New Point(629, 518)
        txtName.Name = "txtName"
        txtName.Size = New Size(125, 34)
        txtName.TabIndex = 20
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Showcard Gothic", 48.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(427, -240)
        Label6.Name = "Label6"
        Label6.Size = New Size(593, 98)
        Label6.TabIndex = 21
        Label6.Text = "EXPENSEMATE"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Showcard Gothic", 48.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.Black
        Label7.Location = New Point(570, 109)
        Label7.Name = "Label7"
        Label7.Size = New Size(588, 98)
        Label7.TabIndex = 22
        Label7.Text = "EXPENSEMATE"
        ' 
        ' registration_form
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1731, 845)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(txtName)
        Controls.Add(Label10)
        Controls.Add(txtMobile)
        Controls.Add(txtConfirmPassword)
        Controls.Add(txtPassword)
        Controls.Add(txtEmail)
        Controls.Add(txtUserID)
        Controls.Add(btnRegister)
        Controls.Add(lnkBackToLogin)
        Controls.Add(lblError)
        Controls.Add(txtMobileNo)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "registration_form"
        Text = "registration_form"
        WindowState = FormWindowState.Maximized
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtMobileNo As Label
    Friend WithEvents lblError As Label
    Friend WithEvents lnkBackToLogin As LinkLabel
    Friend WithEvents btnRegister As Button
    Friend WithEvents txtUserID As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents txtConfirmPassword As TextBox
    Friend WithEvents txtMobile As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
End Class
