Public Class cImport_CheckField
    Public Shared Function check_string(obj As Object) As String
        If obj Is Nothing Then
            Return ""
        Else
            Return obj.ToString()
        End If
    End Function

    Public Shared Function check_numeric(obj As Object, ByRef err As String) As Double
        err = ""
        If obj Is Nothing Then
            Return 0
        Else
            If IsNumeric(obj.ToString) = False Then
                err = "<ป้อนตัวเลขไม่ถูกต้อง>"
                Return 0
            Else
                Return CDbl(obj.ToString())
            End If
        End If
    End Function

    Public Shared Function check_date(obj As Object, ByRef err As String) As Date
        err = ""
        If obj Is Nothing Then
            Return Nothing
        Else
            If IsDate(obj.ToString) = False Then
                err = "<วันนี้ไม่ถูกต้อง>"
                Return Nothing
            Else
                Return CDate(obj.ToString)
            End If
        End If
    End Function

End Class
