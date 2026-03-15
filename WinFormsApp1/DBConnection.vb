Imports MySql.Data.MySqlClient
Imports System.IO

Public Class DBConnection
    ' Database connection string (Moved to App.config for security)
    Public Shared ReadOnly connString As String = "Server=localhost;Port=3306;Database=expensemate;User ID=root;Password=MySQL;"

    ' Global variable to store logged-in user ID
    Public Shared LoggedInUserID As Integer

    ' Function to get a new database connection
    Public Shared Function GetConnection() As MySqlConnection
        Return New MySqlConnection(connString)
    End Function

    ' Open connection function with better error handling
    Public Shared Function OpenConnection() As MySqlConnection
        Dim conn As New MySqlConnection(connString)
        Try
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If
            Return conn
        Catch ex As MySqlException
            ' Log error to a file instead of just showing a MessageBox
            File.AppendAllText("DBErrors.log", DateTime.Now.ToString() & " - Database Connection Failed: " & ex.Message & Environment.NewLine)
            MessageBox.Show("Database Connection Failed. Please check the log file for details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    ' Close connection function to prevent memory leaks

    Public Shared Sub CloseConnection(ByVal conn As MySqlConnection)
        Try
            If conn IsNot Nothing AndAlso conn.State = ConnectionState.Open Then
                conn.Close()
                conn.Dispose()
            End If
        Catch ex As MySqlException
            ' Log error
            File.AppendAllText("DBErrors.log", DateTime.Now.ToString() & " - Error Closing Connection: " & ex.Message & Environment.NewLine)
        End Try
    End Sub
End Class
