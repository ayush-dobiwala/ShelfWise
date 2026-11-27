' 50 cents a day late, hard cap at $20
Public Class FineCalculator

    Public Const DailyRate As Decimal = 0.5D
    Public Const MaxFine As Decimal = 20D

    Public Shared Function CalculateFine(dueDate As DateTime, returnDate As DateTime) As Decimal
        Dim daysLate As Integer = CInt((returnDate.Date - dueDate.Date).TotalDays)

        If daysLate <= 0 Then
            Return 0D
        End If

        Dim fine As Decimal = daysLate * DailyRate
        If fine > MaxFine Then
            Return MaxFine
        End If

        Return fine
    End Function

End Class
