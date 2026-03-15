Imports MySql.Data.MySqlClient

Public Class EXPENSE_FORM
    Private userID As Integer
    Private lastSavedBalance As Decimal
    Private rowList As New List(Of Panel)

    Public Sub New(uid As Integer)
        InitializeComponent()
        userID = uid
    End Sub
    Private Sub EXPENSE_FORM_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lastSavedBalance = CalculateBalance(userID)
        lblBalanceAmt.Text = "Balance: " & lastSavedBalance.ToString("0.00")
        ShowLastExpenseID()
    End Sub
    ' 🔹 Fetch last saved balance from Expense table
    Private Function CalculateBalance(userID As Integer) As Decimal
        Dim balance As Decimal = 0
        Try
            Dim conn As MySqlConnection = DBConnection.GetConnection()
            conn.Open()

            ' Step 1: Get total income
            Dim incomeQuery As String = "SELECT COALESCE(total_income, 0) FROM User WHERE userid = @userID"
            Dim incomeCmd As New MySqlCommand(incomeQuery, conn)
            incomeCmd.Parameters.AddWithValue("@userID", userID)
            Dim incomeResult = incomeCmd.ExecuteScalar()
            Dim totalIncome As Decimal = If(IsDBNull(incomeResult), 0, Convert.ToDecimal(incomeResult))

            ' Step 2: Get total expenses
            Dim expenseQuery As String = "SELECT COALESCE(SUM(expense_amt), 0) FROM Expense WHERE userid = @userID"
            Dim expenseCmd As New MySqlCommand(expenseQuery, conn)
            expenseCmd.Parameters.AddWithValue("@userID", userID)
            Dim expenseResult = expenseCmd.ExecuteScalar()
            Dim totalExpense As Decimal = If(IsDBNull(expenseResult), 0, Convert.ToDecimal(expenseResult))

            ' Step 3: Calculate balance
            balance = totalIncome - totalExpense

            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Error calculating balance: " & ex.Message)
        End Try
        Return balance
    End Function


    ' 🔹 Fetch total income from User table
    Private Function GetTotalIncome(userID As Integer) As Decimal
        Dim total As Decimal = 0
        Try
            Dim conn As MySqlConnection = DBConnection.GetConnection()
            conn.Open()
            Dim query As String = "SELECT COALESCE(total_income, 0) FROM User WHERE userid = @userID"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@userID", userID)
            Dim result = cmd.ExecuteScalar()
            If result IsNot DBNull.Value Then total = Convert.ToDecimal(result)
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Error fetching total income: " & ex.Message)
        End Try
        Return total
    End Function

    ' 🔹 Fetch last Expense ID
    Private Sub ShowLastExpenseID()
        Try
            Dim conn As MySqlConnection = DBConnection.GetConnection()
            conn.Open()
            Dim query As String = "SELECT MAX(expenseid) FROM Expense;"
            Dim cmd As New MySqlCommand(query, conn)
            Dim result = cmd.ExecuteScalar()
            If result IsNot DBNull.Value Then
                txtExpenseID.Text = (Convert.ToInt32(result) + 1).ToString()
            Else
                txtExpenseID.Text = "1"
            End If
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Error retrieving Expense ID: " & ex.Message)
        End Try
    End Sub

    ' 🔹 Update balance dynamically when user enters an expense
    Private Sub UpdateBalanceAmt()
        Dim totalEnteredExpense As Decimal = 0

        ' Loop through each row and sum entered expense amounts
        For Each rowPanel As Panel In rowList
            Dim txtExp_Amt As TextBox = CType(rowPanel.Controls(1), TextBox)
            Dim expenseAmount As Decimal

            If Decimal.TryParse(txtExp_Amt.Text, expenseAmount) Then
                totalEnteredExpense += expenseAmount
            End If
        Next

        ' Calculate new balance
        Dim newBalance As Decimal = lastSavedBalance - totalEnteredExpense

        ' If balance is negative, show error
        If newBalance < 0 Then
            lblBalanceAmt.Text = "Insufficient Funds!"
            lblBalanceAmt.ForeColor = Color.Red
        Else
            lblBalanceAmt.Text = "Balance: " & newBalance.ToString("0.00")
            lblBalanceAmt.ForeColor = Color.Black
        End If
    End Sub
    ' Add Expense Row (Dynamically)
    Private Sub btnAddExpense_Click(sender As Object, e As EventArgs) Handles btnAddExpense.Click
        Dim rowHeight As Integer = 40
        Dim marginTop As Integer = 10
        Dim yPos As Integer = (rowList.Count * (rowHeight + marginTop)) + 40 ' Adjust position dynamically

        ' Create row Panel
        Dim rowPanel As New Panel()
        rowPanel.Size = New Size(pnlExpenseEntries.Width - 20, rowHeight)
        rowPanel.Location = New Point(10, yPos)
        rowPanel.BorderStyle = BorderStyle.None

        ' Create Expense Category TextBox
        Dim txtExpenseCategory As New TextBox()
        txtExpenseCategory.Width = 150
        txtExpenseCategory.Location = New Point(40, 10)

        ' Create Expense Amount TextBox
        Dim txtExpenseAmount As New TextBox()
        txtExpenseAmount.Width = 140
        txtExpenseAmount.Location = New Point(360, 10)
        AddHandler txtExpenseAmount.TextChanged, AddressOf UpdateBalanceAmt ' Update balance dynamically

        ' Create Expense Date Picker
        Dim dtpExpenseDate As New DateTimePicker()
        dtpExpenseDate.Width = 170
        dtpExpenseDate.Format = DateTimePickerFormat.Long ' Set to Long Format
        dtpExpenseDate.Location = New Point(595, 10)
        dtpExpenseDate.MinDate = DateTime.Today

        ' Add controls to rowPanel
        rowPanel.Controls.Add(txtExpenseCategory)
        rowPanel.Controls.Add(txtExpenseAmount)
        rowPanel.Controls.Add(dtpExpenseDate)

        ' Add rowPanel to panelExpense
        pnlExpenseEntries.Controls.Add(rowPanel)
        rowList.Add(rowPanel)
    End Sub



    ' 🔹 Save Expenses to Database
    Private Sub btnSaveExpense_Click(sender As Object, e As EventArgs) Handles btnSaveExpense.Click
        Try
            Dim conn As MySqlConnection = DBConnection.GetConnection()
            conn.Open()

            ' Loop through each row and insert into database
            For Each rowPanel As Panel In rowList
                Dim txtExp_Category As TextBox = CType(rowPanel.Controls(0), TextBox)
                Dim txtExp_Amt As TextBox = CType(rowPanel.Controls(1), TextBox)
                Dim dtpExpense_Date As DateTimePicker = CType(rowPanel.Controls(2), DateTimePicker)

                ' Validate input
                If txtExp_Category.Text.Trim() = "" OrElse txtExp_Amt.Text.Trim() = "" Then
                    MessageBox.Show("Please fill in all fields.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                ' Parse amount
                Dim expenseAmount As Decimal
                If Not Decimal.TryParse(txtExp_Amt.Text, expenseAmount) Then
                    MessageBox.Show("Invalid amount!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                ' Deduct balance before saving
                lastSavedBalance -= expenseAmount

                ' Insert into database
                Dim query As String = "INSERT INTO Expense (expense_category, expense_amt, balance, expense_date, userid) " &
                                      "VALUES (@expense_category, @expense_amt, @balance, @expense_date, @userid)"
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@userid", userID)
                cmd.Parameters.AddWithValue("@expense_category", txtExp_Category.Text)
                cmd.Parameters.AddWithValue("@expense_amt", expenseAmount)
                cmd.Parameters.AddWithValue("@balance", lastSavedBalance)
                cmd.Parameters.AddWithValue("@expense_date", dtpExpense_Date.Value.ToString("yyyy-MM-dd"))

                cmd.ExecuteNonQuery()
            Next

            MessageBox.Show("Expenses saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Error saving expense: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Hide()
        Dim dashboardform As New DASHBOARD(userID)
        dashboardform.Show()
    End Sub

End Class