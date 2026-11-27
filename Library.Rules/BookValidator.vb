Imports System.Collections.Generic

' quick checks before we save a book
Public Class BookValidator

    Public Shared Function Validate(title As String,
                                    isbn As String,
                                    copiesTotal As Integer,
                                    copiesAvailable As Integer) As List(Of String)
        Dim errors As New List(Of String)()

        If String.IsNullOrWhiteSpace(title) Then
            errors.Add("Title is required.")
        End If

        ' strip dashes/spaces then make sure length is 10 or 13
        Dim cleanIsbn As String = If(isbn, String.Empty).Replace("-", "").Replace(" ", "")
        If cleanIsbn.Length <> 10 AndAlso cleanIsbn.Length <> 13 Then
            errors.Add("ISBN must be 10 or 13 characters (dashes optional).")
        End If

        If copiesTotal < 0 Then
            errors.Add("Total copies cannot be negative.")
        End If

        If copiesAvailable < 0 Then
            errors.Add("Available copies cannot be negative.")
        End If

        If copiesAvailable > copiesTotal Then
            errors.Add("Available copies cannot exceed total copies.")
        End If

        Return errors
    End Function

    Public Shared Function IsValid(title As String,
                                   isbn As String,
                                   copiesTotal As Integer,
                                   copiesAvailable As Integer) As Boolean
        Return Validate(title, isbn, copiesTotal, copiesAvailable).Count = 0
    End Function

End Class
