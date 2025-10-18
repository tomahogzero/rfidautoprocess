Imports System.Data
Imports System.Data.SqlClient
Imports DevExpress.LookAndFeel
Imports DevExpress.Skins
Imports DevExpress.UserSkins
Imports TimeAttendance.utils
Imports System.Globalization
Imports System.Threading
Imports System.Threading.Thread

Module modStartup
    Public LogDBPass As Boolean = False
    Public LogUserPass As Boolean = False

    Public UserId As String = ""
    Public Default_Lang As String = "th"

    Public U_Username As String = ""

    Public sysUsername As String = ""
    Public sysPassword As String = ""
    Public sysServer As String = ""
    Public sysDatabase As String = ""

    Sub Main()
        Dim dbMgr As New DBManager
        'Dim Conn As SqlConnection = Nothing

        Application.EnableVisualStyles()

        BonusSkins.Register()
        SkinManager.EnableFormSkins()
        UserLookAndFeel.Default.SetSkinStyle(dbMgr.getSkinName)

        cValGolbal.SkinName = dbMgr.getSkinName

        If constdef.cLanguage.Language = "MULTI" Then
            cValGolbal.Lang = dbMgr.getDefaultLanguage
        Else
            cValGolbal.Lang = constdef.cLanguage.Language
        End If

        CurrentThread.CurrentCulture = New CultureInfo("en-GB")
        CurrentThread.CurrentUICulture = New CultureInfo("en-GB")


        'Select Case cValGolbal.Lang
        '    Case "TH"  '-- Thai
        '        CurrentThread.CurrentCulture = New CultureInfo("en-GB")
        '        CurrentThread.CurrentUICulture = New CultureInfo("en-GB")
        '        cValGolbal.Lang = "TH"
        '    Case "EN"  '-- English
        '        CurrentThread.CurrentCulture = New CultureInfo("en-US")
        '        CurrentThread.CurrentUICulture = New CultureInfo("en-US")
        '        cValGolbal.Lang = "EN"
        'End Select

        ' Test LogIn
        If TestLogIn() = True Then
            'Dim frmLogIn As New frmLoginPage
            'Application.Run(frmLogIn)
            LogUserPass = True
        Else
            ' Test Login Fail to Open Login Database
            Dim frmLogInUser As New frmLoginDatabase
            Application.Run(frmLogInUser)

            If LogDBPass = True Then
                Dim frmLogin As New frmLoginPage
                Application.Run(frmLogin)
            End If
        End If

        ' Login User Pass Open Mainmenu
        If LogUserPass = True Then
            Dim fGenProcessAndQueue As New frmGenProcessAndQueue
            'fImportMenu = New frmMenuQ
            Application.Run(fGenProcessAndQueue)

        End If

    End Sub

    Function TestLogIn() As Boolean
        Dim dbMgr As New DBManager
        'Dim Conn As SqlConnection = Nothing

        Try
            Conn = dbMgr.getDBConnection()
            Conn.Open()
            'Conn.Close()
        Catch ex As Exception
            Console.WriteLine(ex.Message)
            Return False
        End Try
        Return True
    End Function

    Function TestLogIn(ByVal Password As String) As Boolean
        Dim dbMgr As New DBManager
        'Dim Conn As SqlConnection = Nothing

        Try
            Conn = dbMgr.getDBConnectionReadTags()
            Conn.Open()
            'Conn.Close()
        Catch ex As Exception
            Return False
        End Try
        Return True
    End Function
End Module
