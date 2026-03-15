Imports MySql.Data.MySqlClient
Public Class FINAL_REPORT
    ' User ID, Start Date, and End Date received from Report Form
    Public userID As Integer
    Public startDate As Date
    Public endDate As Date
    Private Sub FINAL_REPORT_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadReportData()
    End Sub
    ' Fetch Report Data using Global Connection
    Private Sub LoadReportData()
        Try
            ' Open database connection
            Dim conn As MySqlConnection = DBConnection.OpenConnection()
            If conn Is Nothing Then Exit Sub ' Exit if connection fails

            ' Clear existing rows before loading new data
            dgvFinalReport.Rows.Clear()

            ' Query to fetch data for the logged-in user
            Dim query As String = "SELECT u.name, @startDate AS start_date, @endDate AS end_date, 
                                  IFNULL(u.total_income, 0) AS total_income, 
                                  IFNULL(SUM(e.expense_amt), 0) AS total_expense,
                                  (IFNULL(u.total_income, 0) - IFNULL(SUM(e.expense_amt), 0)) AS balance
                                  FROM user u
                                  LEFT JOIN expense e ON u.userid = e.userid AND e.expense_date BETWEEN @startDate AND @endDate
                                  WHERE u.userid = @userID
                                  GROUP BY u.name, u.total_income;"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@userID", userID)
                cmd.Parameters.AddWithValue("@startDate", startDate)
                cmd.Parameters.AddWithValue("@endDate", endDate)

                Dim reader As MySqlDataReader = cmd.ExecuteReader()

                If reader.HasRows Then
                    While reader.Read()
                        ' Add data manually to DataGridView columns
                        dgvFinalReport.Rows.Add(reader("NAME"),
                                               reader("START_DATE"),
                                               reader("END_DATE"),
                                               reader("TOTAL_INCOME"),
                                               reader("TOTAL_EXPENSE"),
                                               reader("BALANCE"))
                    End While
                Else
                    MessageBox.Show("No data found for the selected period.")
                End If

                reader.Close()
                conn.Close() ' Close connection after use
            End Using
        Catch ex As Exception
            MessageBox.Show("Error Loading Report: " & ex.Message)
        End Try
    End Sub

    ' Back Button → Navigates back to Report Form
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        REPORT_FORM.Show()
        Me.Hide()
    End Sub


End Class