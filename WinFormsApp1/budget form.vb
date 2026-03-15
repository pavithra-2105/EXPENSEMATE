Imports MySql.Data.MySqlClient
Public Class budget_form
    Private userID As Integer
    Private budgetID As Integer
    ' Constructor to receive userID from Dashboard
    Public Sub New(uid As Integer)
        InitializeComponent()
        userID = uid
    End Sub
    ' List to track dynamically added rows
    Dim rowList As New List(Of Panel)
    Private Sub budget_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpDate.MinDate = DateTime.Today
        dtpDate.MaxDate = DateTime.Today
        dtpDate.Value = DateTime.Today
        '🔹 Fetch Total Income when Form Loads
        lblAmountLeft.Text = "Amount Left: " & GetTotalIncome(userID).ToString("C")
    End Sub
    ' 🔹 Event to update "Amount Left" dynamically when budget amount is entered
    Private Sub txtBudgetAmt_TextChanged(sender As Object, e As EventArgs) Handles txtBudget_Amt.TextChanged
        UpdateAmountLeft()
    End Sub

    ' 🔹 Function to calculate and update "Amount Left"
    Private Sub UpdateAmountLeft()
        Dim totalIncome As Decimal = GetTotalIncome(userID) ' Fetch total income from DB
        Dim totalBudget As Decimal = 0

        ' Add pre-designed budget amount
        If Decimal.TryParse(txtBudget_Amt.Text, totalBudget) = False Then totalBudget = 0

        ' Add dynamically added budget amounts
        For Each rowPanel As Panel In rowList
            Dim txtAmount As TextBox = rowPanel.Controls(1) ' Get Budget Amount TextBox
            Dim amount As Decimal
            If Decimal.TryParse(txtAmount.Text, amount) Then
                totalBudget += amount
            End If
        Next

        ' Update Amount Left
        Dim amountLeft As Decimal = totalIncome - totalBudget
        lblAmountLeft.Text = "Amount Left: " & amountLeft.ToString("C")
    End Sub

    ' 🔹 Function to fetch total income from database
    Function GetTotalIncome(ByVal uid As Integer) As Decimal
        Dim income As Decimal = 0
        Dim conn As MySqlConnection = DBConnection.OpenConnection()

        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            Dim cmd As New MySqlCommand("SELECT total_income FROM user WHERE userid = @uid", conn)
            cmd.Parameters.AddWithValue("@uid", uid)

            Dim result = cmd.ExecuteScalar()
            If result IsNot Nothing AndAlso Not DBNull.Value.Equals(result) Then
                income = Convert.ToDecimal(result)
            End If

        Catch ex As Exception
            MessageBox.Show("Error fetching income: " & ex.Message)
        Finally
            conn.Close()
        End Try

        Return income
    End Function



    ' 🔹 Add Budget Row (Dynamic)
    Private Sub btnAddBudget_Click(sender As Object, e As EventArgs) Handles btnAddBudget.Click
        Dim rowHeight As Integer = 30
        Dim marginTop As Integer = 10
        Dim yPos As Integer = (rowList.Count * (rowHeight + marginTop)) + 40 ' Adjust position dynamically

        ' Create row Panel
        Dim rowPanel As New Panel()
        rowPanel.Size = New Size(panelBudget.Width - 20, rowHeight)
        rowPanel.Location = New Point(10, yPos)
        rowPanel.BorderStyle = BorderStyle.None

        ' Create Expense Category TextBox
        Dim txtExpenseCategory As New TextBox()
        txtExpenseCategory.Width = 150
        txtExpenseCategory.Location = New Point(10, 10)

        ' Create Expense Amount TextBox
        Dim txtExpenseAmount As New TextBox()
        txtExpenseAmount.Width = 140
        txtExpenseAmount.Location = New Point(250, 10)
        AddHandler txtExpenseAmount.TextChanged, AddressOf UpdateAmountLeft ' Update balance dynamically

        ' Create Expense Date Picker
        Dim dtpExpenseDate As New DateTimePicker()
        dtpExpenseDate.Width = 170
        dtpExpenseDate.Format = DateTimePickerFormat.Long ' Set to Long Format
        dtpExpenseDate.Location = New Point(450, 10)
        dtpExpenseDate.MinDate = DateTime.Today

        ' Add controls to rowPanel
        rowPanel.Controls.Add(txtExpenseCategory)
        rowPanel.Controls.Add(txtExpenseAmount)
        rowPanel.Controls.Add(dtpExpenseDate)

        ' Add rowPanel to panelExpense
        panelBudget.Controls.Add(rowPanel)
        rowList.Add(rowPanel)
    End Sub

    ' 🔹 Save Budget to Database
    Private Sub btnSaveBudget_Click(sender As Object, e As EventArgs) Handles btnSaveBudget.Click
        Try
            Dim conn As MySqlConnection = DBConnection.GetConnection()
            conn.Open() ' Ensure connection is open

            Dim query As String = "INSERT INTO Budget (userid, category, budget_amt, date, due_date) VALUES (@userid, @category, @budget_amt, @date, @due_date)"
            Dim cmd As New MySqlCommand(query, conn)

            ' Insert Pre-Designed Controls (First Row)
            cmd.Parameters.AddWithValue("@userid", userID) ' Replace with dynamic user ID
            cmd.Parameters.AddWithValue("@category", txtCategory.Text)
            cmd.Parameters.AddWithValue("@budget_amt", Convert.ToDecimal(txtBudget_Amt.Text))
            cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@due_date", dtpDueDate.Value.ToString("yyyy-MM-dd"))
            cmd.ExecuteNonQuery()

            ' Insert Dynamically Added Rows
            For Each rowPanel As Panel In rowList
                Dim txtCategory As TextBox = rowPanel.Controls(0)
                Dim txtAmount As TextBox = rowPanel.Controls(1)
                Dim dtpDueDate As DateTimePicker = rowPanel.Controls(2)

                cmd = New MySqlCommand(query, conn) ' Create a new command object for each row
                cmd.Parameters.AddWithValue("@userid", userID)
                cmd.Parameters.AddWithValue("@category", txtCategory.Text)
                cmd.Parameters.AddWithValue("@budget_amt", Convert.ToDecimal(txtAmount.Text))
                cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@due_date", dtpDueDate.Value.ToString("yyyy-MM-dd"))
                cmd.ExecuteNonQuery()
            Next

            ' Success Message
            MessageBox.Show("Budget saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Clear Fields After Saving
            txtCategory.Clear()
            txtBudget_Amt.Clear()
            dtpDueDate.Value = DateTime.Now
            lblAmountLeft.Text = "Amount Left: " ' Reset Label

            ' Remove dynamically added rows
            For Each rowPanel As Panel In rowList
                panelBudget.Controls.Remove(rowPanel)
            Next
            rowList.Clear()

            conn.Close() ' Close connection
        Catch ex As Exception
            MessageBox.Show("Error saving budget: " & ex.Message)
        End Try
    End Sub
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Hide()
        Dim dash As New DASHBOARD(userID)
        dash.Show()
    End Sub
End Class