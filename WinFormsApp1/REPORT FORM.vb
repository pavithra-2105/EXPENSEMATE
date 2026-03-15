
Imports MySql.Data.MySqlClient
Public Class REPORT_FORM
    Private Sub REPORT_FORM_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Set default date range (Current Month)
        dtpStartDate.Value = New DateTime(DateTime.Now.Year, DateTime.Now.Month, 1)
        dtpEndDate.Value = DateTime.Now
        dtpEndDate.MaxDate = DateTime.Today
        GenerateReportID() ' Generate new Report ID
    End Sub

    ' Function to generate new Report ID
    Private Sub GenerateReportID()
        Dim conn As MySqlConnection = DBConnection.OpenConnection()
        If conn Is Nothing Then Exit Sub

        Try
            Dim query As String = "SELECT IFNULL(MAX(reportid), 0) + 1 FROM report"
            Using cmd As New MySqlCommand(query, conn)
                Dim newReportID As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                txtReportID.Text = newReportID.ToString()
            End Using
        Catch ex As Exception
            MessageBox.Show("Error generating Report ID: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Generate Report Button → Store Report & Open Final Report Form
    Private Sub btnGenerateReport_Click(sender As Object, e As EventArgs) Handles btnGenerateReport.Click
        Dim startDate As Date = dtpStartDate.Value
        Dim endDate As Date = dtpEndDate.Value
        Dim reportType As String = cmbReportType.SelectedItem?.ToString()
        Dim userID As Integer = DBConnection.LoggedInUserID
        Dim generatedDate As Date = DateTime.Now
        Dim reportID As Integer = Convert.ToInt32(txtReportID.Text)

        ' Validate Report Type Selection
        If String.IsNullOrEmpty(reportType) Then
            MessageBox.Show("Please select a report type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim conn As MySqlConnection = DBConnection.OpenConnection()
        If conn Is Nothing Then Exit Sub

        Try
            ' Insert Report Data into Database
            Dim query As String = "INSERT INTO report (reportid, generated_date, report_type, userid) VALUES (@reportID, @generatedDate, @reportType, @userID)"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@reportID", reportID)
                cmd.Parameters.AddWithValue("@generatedDate", generatedDate)
                cmd.Parameters.AddWithValue("@reportType", reportType)
                cmd.Parameters.AddWithValue("@userID", userID)
                cmd.ExecuteNonQuery()
            End Using

            ' Open Final Report Form & Pass Data
            Dim reportForm As New FINAL_REPORT()
            reportForm.userID = userID
            reportForm.startDate = startDate
            reportForm.endDate = endDate
            reportForm.Show()
            Me.Hide()
        Catch ex As Exception
            MessageBox.Show("Error generating report: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Back Button → Navigate to Dashboard
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Dim dashboard As New DASHBOARD(DBConnection.LoggedInUserID)
        dashboard.Show()
        Me.Hide()
    End Sub
End Class
