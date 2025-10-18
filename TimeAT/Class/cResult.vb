Public Class cResult
    Dim _success As Boolean = False
    Dim _message As String = ""
    Dim _errMessage As String = ""
    Dim _err_array As List(Of String)
    Dim _value As String = ""
    Dim _dataset As DataSet
    Dim _datatable As DataTable
    Dim _Code As String = ""

    Property success() As Boolean
        Get
            Return _success
        End Get
        Set(value As Boolean)
            _success = value
        End Set
    End Property
    Property Code() As String
        Get
            Return _Code
        End Get
        Set(value As String)
            _Code = value
        End Set
    End Property
    Property errMessage() As String
        Get
            Return _errMessage
        End Get
        Set(value As String)
            _errMessage = value
        End Set
    End Property

    Property message() As String
        Get
            Return _message
        End Get
        Set(value As String)
            _message = value
        End Set
    End Property

    Property value() As String
        Get
            Return _value
        End Get
        Set(value As String)
            _value = value
        End Set
    End Property

    Property DataSet() As DataSet
        Get
            Return _dataset
        End Get
        Set(value As DataSet)
            _dataset = value
        End Set
    End Property

    Property DataTable() As DataTable
        Get
            Return _datatable
        End Get
        Set(value As DataTable)
            _datatable = value
        End Set
    End Property

    Property err_array() As List(Of String)
        Get
            Return _err_array
        End Get
        Set(value As List(Of String))
            _err_array = value
        End Set
    End Property

    Sub New()
        _success = False
        _errMessage = ""
        _message = ""
        _value = ""
    End Sub
End Class
