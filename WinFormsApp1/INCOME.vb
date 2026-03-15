Imports MySql.Data.MySqlClient
Public Class INCOME
    Private LoggedInUserID As Integer
    Private Sub INCOME_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
                txtTotalIncome.Text = If(result IsNot DBNull.Value, result.ToString(), "0")
            End Using

            ' Close connection
            DBConnection.CloseConnection(conn)

        Catch ex As Exception
            MessageBox.Show("Error loading income: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Save the new income to the database
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            ' Input Validation
            If txtTotalIncome.Text.Trim() = "" Then
                MessageBox.Show("Please enter an income amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If clbIncomeSource.CheckedItems.Count = 0 Then
                MessageBox.Show("Please select at least one income source.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim incomeAmount As Decimal
            If Not Decimal.TryParse(txtTotalIncome.Text.Trim(), incomeAmount) Then
                MessageBox.Show("Please enter a valid income amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Open database connection
            Dim conn As MySqlConnection = DBConnection.OpenConnection()
            If conn Is Nothing Then Exit Sub ' Exit if connection fails

            ' Get user ID
            Dim userId As Integer = DBConnection.LoggedInUserID
            Dim selectedSources As String = String.Join(", ", clbIncomeSource.CheckedItems.Cast(Of String))

            ' Insert new income record
            Dim query As String = "UPDATE user SET total_income = total_income + @income,income_source = @source WHERE userid = @userid"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@income", incomeAmount)
                cmd.Parameters.AddWithValue("@userid", userId)
                cmd.Parameters.AddWithValue("@source", selectedSources)
                cmd.ExecuteNonQuery()
            End Using

            ' Success Message
            MessageBox.Show("Income updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Clear Fields After Successful Save
            txtTotalIncome.Text = ""
            For i As Integer = 0 To clbIncomeSource.Items.Count - 1
                clbIncomeSource.SetItemChecked(i, False) ' Uncheck all items
            Next

            ' Close connection
            DBConnection.CloseConnection(conn)

        Catch ex As Exception
            MessageBox.Show("Error saving income: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Go back to Dashboard
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Hide()
        Dim dash As New DASHBOARD(LoggedInUserID)
        dash.Show()
    End Sub
End Class
