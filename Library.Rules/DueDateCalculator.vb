' due date = checkout + 14 days
Public Class DueDateCalculator

    Public Const LoanPeriodDays As Integer = 14

    Public Shared Function CalculateDueDate(checkoutDate As DateTime) As DateTime
        Return checkoutDate.Date.AddDays(LoanPeriodDays)
    End Function

End Class
