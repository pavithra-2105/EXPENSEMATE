Imports MySql.Data.MySqlClient
Public Class LOGIN1
    Private userID As Integer  ' Store logged-in user ID

    ' Constructor that requires userID
    Public Sub New()
        InitializeComponent()
    End Sub
    ' Form Load Event (Initialize form, hide error label)
    Private Sub LOGIN1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblError.Visible = False
    End Sub

    ' Login Button Click Event
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ' Get user input
        Dim email As String = txtEmail.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()

        ' Validate input
        If email = "" Or password = "" Then
            lblError.Text = "Please enter email and password."
            lblError.Visible = True
            Exit Sub
        End If
        MessageBox.Show("Login successfull!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Open database connection
        Dim conn As MySqlConnection = DBConnection.OpenConnection()
        If conn IsNot Nothing Then
            Try
                ' Query to check if user exists
                Dim query As String = "SELECT userid, password FROM user WHERE email = @Email"
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@Email", email)

                Dim reader As MySqlDataReader = cmd.ExecuteReader()

                ' Check if user exists
                If reader.Read() Then
                    Dim storedPassword As String = reader("password").ToString()

                    ' Verify password
                    If password = storedPassword Then
                        ' Store Logged-in user ID
                        userID = Convert.ToInt32(reader("userid"))
                        DBConnection.LoggedInUserID = Convert.ToInt32(reader("userid"))

                        ' Close reader before navigating
                        reader.Close()

                        ' Navigate to Dashboard
                        Dim dashboard As New DASHBOARD(userID)
                        dashboard.Show()
                        Me.Hide()
                    Else
                        lblError.Text = "Incorrect password."
                        lblError.Visible = True
                    End If
                Else
                    lblError.Text = "User not found."
                    lblError.Visible = True
                End If

                ' Close reader if not closed already
                If Not reader.IsClosed Then reader.Close()

            Catch ex As Exception
                MessageBox.Show("Login failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                ' Close connection properly
                DBConnection.CloseConnection(conn)
            End Try
        Else
            MessageBox.Show("Database connection failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    ' Link to Registration Form
    Private Sub linkRegister_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles linkRegister.LinkClicked
        Dim registerForm As New registration_form(userID)
        registerForm.Show()
        Me.Hide()
    End Sub
End Class
