Imports System
Imports System.IO
Imports System.Globalization
Imports System.Configuration
Imports System.Threading
Imports System.Data.SqlClient

Namespace utils
    Public Class DBManager
        Dim enc As Boolean = False
        Dim conn As SqlConnection = Nothing

        Public Function getConnString() As String
            'Dim strConnString As String = "" ConfigurationManager.ConnectionStrings(strConfName).ConnectionString
            'Dim strConnString As String = "Data Source=" & getServerName.Trim & ";" & _
            '                                "Initial Catalog=" & getDatabaseName.Trim & ";" & _
            '                                "User ID=" & getUserName.Trim & ";" & _
            '                                "Password=" & getPassword.Trim & ";"

            'Return strConnString.Trim
            Return getConnStringReadTags()
        End Function

        Public Function getConnString(ByVal ServerName As String, ByVal DatabaseName As String, ByVal UserName As String, ByVal Password As String) As String
            'Dim strConnString As String = "" ConfigurationManager.ConnectionStrings(strConfName).ConnectionString
            'Dim strConnString As String = "Data Source=" & ServerName.Trim & ";" &
            '                                "Initial Catalog=" & DatabaseName.Trim & ";" &
            '                                "User ID=" & UserName.Trim & ";" &
            '                                "Password=" & Password.Trim & ";"

            'Return strConnString.Trim
            Return getConnStringReadTags()
        End Function

        Public Function getConnStringReadTags() As String
            Return System.Configuration.ConfigurationManager.ConnectionStrings.Item("ReadTagsConnection").ConnectionString
        End Function

        Public Function getDecryptStr(ByVal strTmp As String) As String
            Return SecDecLib.Dec.Decrypt(strTmp, AppConstants.pwdPhrase, AppConstants.pwdSalt, AppConstants.hash, 2, AppConstants.pwdIVector, AppConstants.iKey)
        End Function


        Public Function getEncryptStr(ByVal strTmp As String) As String
            Return SecEncLib.Encryption.Encrypt(strTmp, AppConstants.pwdPhrase, AppConstants.pwdSalt, AppConstants.hash, 2, AppConstants.pwdIVector, AppConstants.iKey)
        End Function


        Public Shared Function AutoStart() As Integer
            Return System.Configuration.ConfigurationManager.AppSettings.Item("AutoStart").Trim
        End Function

        Public Function getUserName() As String
            Return System.Configuration.ConfigurationManager.AppSettings.Item("UserName").Trim
        End Function

        Public Function getDefaultLanguage() As String
            Return System.Configuration.ConfigurationManager.AppSettings.Item("DefaultCulture").Trim
        End Function

        Public Function getSkinName() As String
            Return System.Configuration.ConfigurationManager.AppSettings.Item("SkinName").Trim
        End Function

        Public Function getDBConnection() As SqlConnection
            Dim strConnString As String = getConnString()
            Return New SqlClient.SqlConnection(strConnString)
        End Function

        Public Function getDBConnectionReadTags() As SqlConnection
            Dim strConnString As String = getConnStringReadTags()
            Return New SqlClient.SqlConnection(strConnString)
        End Function

        Public Function getDBConnection(ByVal ServerName As String, ByVal DatabaseName As String, ByVal UserName As String, ByVal Password As String) As SqlConnection
            Dim strConnString As String = getConnString(ServerName.Trim, DatabaseName.Trim, UserName.Trim, Password.Trim)
            Return New SqlClient.SqlConnection(strConnString)
        End Function


        Public Sub OpenDatabase(ByRef Conn As SqlConnection, ByVal Open As Boolean)
            If Open = True Then
                If Conn.State <> ConnectionState.Open Then
                    Conn.Close()
                End If
                Conn = getDBConnection()
                Conn.Open()
            Else
                Conn.Close()
            End If
        End Sub

        Public Sub OpenDatabaseReadTag(ByRef cn As SqlConnection, ByVal Open As Boolean)
            If Open = True Then
                If cn.State <> ConnectionState.Open Then
                    cn.Close()
                End If
                cn = getDBConnectionReadTags()
                cn.Open()
            Else
                cn.Close()
            End If
        End Sub

        Public Function getServerTime() As Date
            Dim strSQL As String = "Select SrvTime = GetDate()"
            'Dim Conn As New SqlConnection

            ' Open DB
            'Call OpenDatabase(Conn, True)
            Dim Da As New SqlDataAdapter(strSQL, Conn)
            Dim Ds As New DataSet
            Da.Fill(Ds, "data")

            Return Ds.Tables("Data").Rows(0).Item("SrvTime")
        End Function


        Private Function ConfigurationManager() As Object
            Throw New NotImplementedException
        End Function


    End Class
End Namespace
