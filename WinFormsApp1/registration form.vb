Imports MySql.Data.MySqlClient
Public Class registration_form
    Private userID As Integer

    ' Constructor that requires userID
    Public Sub New(userID As Integer)
        InitializeComponent()
        Me.userID = userID
    End Sub
    ' Database connection variable
    Private conn As MySqlConnection = DBConnection.OpenConnection()
    Private Sub registration_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Auto-generate User ID on form load
        txtUserID.Text = GenerateUserID()
    End Sub
    ' Function to generate a new User ID
    Private Function GenerateUserID() As Integer
        Try
            Dim query As String = "SELECT IFNULL(MAX(userid), 0) + 1 FROM user"
            Dim cmd As New MySqlCommand(query, conn)
            Return Convert.ToInt32(cmd.ExecuteScalar())
        Catch ex As Exception
            MessageBox.Show("Error generating User ID: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0
        End Try
    End Function

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        ' Get user input values
        Dim userID As Integer = Convert.ToInt32(txtUserID.Text)
        Dim name As String = txtName.Text.Trim()
        Dim email As String = txtEmail.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()
        Dim confirmPassword As String = txtConfirmPassword.Text.Trim()
        Dim mobile As String = txtMobile.Text.Trim()

        ' Validation checks
        If name = "" Or email = "" Or password = "" Or confirmPassword = "" Or mobile = "" Then
            lblError.Text = "All fields are required."
            lblError.Visible = True
            Return
        End If

        If Not email.Contains("@") Or Not email.Contains(".") Then
            lblError.Text = "Invalid email format."
            lblError.Visible = True
            Return
        End If

        If password <> confirmPassword Then
            lblError.Text = "Passwords do not match."
            lblError.Visible = True
            Return
        End If

        Try
            ' Insert user data into the database
            Dim query As String = "INSERT INTO user (userid, name, email, password, mobile) VALUES (@userID, @name, @email, @password, @mobile)"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@userID", userID)
            cmd.Parameters.AddWithValue("@name", name)
            cmd.Parameters.AddWithValue("@email", email)
            cmd.Parameters.AddWithValue("@password", password)
            cmd.Parameters.AddWithValue("@mobile", mobile)
            cmd.ExecuteNonQuery()

            MessageBox.Show("Registration successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Navigate to Login Form
            Dim loginForm As New LOGIN1()
            loginForm.Show()
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Back to Login link click event
    Private Sub lblBackToLogin_Click(sender As Object, e As EventArgs) Handles lnkBackToLogin.Click
        Dim loginForm As New LOGIN1()
        loginForm.Show()
        Me.Close()
    End Sub
End Class
