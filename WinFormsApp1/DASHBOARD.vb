Imports MySql.Data.MySqlClient
Public Class DASHBOARD
    Private userID As Integer  ' Store logged-in user ID

    ' Constructor to receive userID
    Public Sub New(uid As Integer)
        InitializeComponent()
        userID = uid
    End Sub
    Private Sub DASHBOARD_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadUserData()
    End Sub
    ' Load User Data (Total Income, Expenses)
    Private Sub LoadUserData()
        Try
            ' Open database connection
            Dim conn As MySqlConnection = DBConnection.OpenConnection()
            If conn Is Nothing Then Exit Sub ' Exit if connection fails

            ' Get logged-in user ID
            Dim userId As Integer = DBConnection.LoggedInUserID

            ' Fetch total income for this user
            Dim query As String = "SELECT total_income FROM user WHERE userid = @userid"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@userid", userId)
                Dim result As Object = cmd.ExecuteScalar()
                lbldisTotalIncome.Text = "Total Income = " & If(result IsNot DBNull.Value, result.ToString(), "0")
            End Using

            ' Close connection
            DBConnection.CloseConnection(conn)

        Catch ex As Exception
            MessageBox.Show("Error loading income: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Logout to Login Form
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Me.Hide()
        Dim loginForm As New LOGIN1()
        loginForm.Show()
    End Sub

    Private Sub btnRecordIncome_Click(sender As Object, e As EventArgs) Handles btnRecordIncome.Click
        Me.Hide()
        Dim incomeform As New INCOME()
        incomeform.Show()
    End Sub

    Private Sub btnManageBudget_Click(sender As Object, e As EventArgs) Handles btnManageBudget.Click
        Me.Hide()
        Dim budgetform As New budget_form(Me.userID)
        budgetform.Show()
    End Sub

    Private Sub btnRecordExpense_Click(sender As Object, e As EventArgs) Handles btnRecordExpense.Click
        Me.Hide()
        Dim expenseform As New EXPENSE_FORM(userID)
        expenseform.Show()
    End Sub

    Private Sub btnGenerateReport_Click(sender As Object, e As EventArgs) Handles btnGenerateReport.Click
        Me.Hide()
        Dim reportform As New REPORT_FORM()
        reportform.Show()
    End Sub
End Class
