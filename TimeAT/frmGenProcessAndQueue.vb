Imports System.Data
Imports System.Data.SqlClient
Imports TimeAttendance.utils
Imports System.Threading.Thread
Imports System.Threading.Tasks
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraGrid
Imports System.ComponentModel
Imports System.Linq

Public Class frmGenProcessAndQueue
    Dim worker As New BackgroundWorker()

    Dim dbMgr As New DBManager
    Dim ProcessGen As Boolean = False
    Dim QueueGen As Boolean = False

    Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        worker.WorkerSupportsCancellation = True
        worker.WorkerReportsProgress = True

        AddHandler worker.DoWork, AddressOf Worker_DoWork

    End Sub

    Private Async Sub Worker_DoWork(sender As Object, e As DoWorkEventArgs)
        Do
            Await RFID_Checkin()
        Loop While Not GetData.isCancelProcess

        GetData.isCancelProcess = False
        stopProcessEnableButton(True)
    End Sub

    Public Sub stopProcessEnableButton(isStop As Boolean)
        If Me.InvokeRequired Then
            Me.Invoke(New Action(Of Boolean)(AddressOf stopProcessEnableButton), New Object() {isStop})
            Return
        End If

        btnStart.Enabled = True
        btnStop.Enabled = False
    End Sub



    Private Sub Timer_Process_Tick(sender As Object, e As EventArgs)
        If ProcessGen = False Then
            Dim err As String = ""

            ' ใช้ Task.Run เพื่อให้งานทำงานใน background thread
            Task.Run(Sub()
                         Dim result = RFID_Checkin() ' ไม่ได้แตะ UI elements ในฟังก์ชันนี้

                         ' ใช้ Invoke เพื่อทำการอัปเดต UI elements ใน UI thread
                         Me.Invoke(Sub()
                                       ' อัปเดต UI elements ตามต้องการ
                                       load_process_Log()
                                   End Sub)
                     End Sub)
        End If
    End Sub

#Region "Gen Process"

    Async Function RFID_Checkin() As Task(Of String)
        ProcessGen = True

        ReadTags_SetToProcess()
        Dim Rfids As List(Of RFIDModel) = ReadTags_GetRFIDModel()

        If Rfids Is Nothing Then
            ProcessGen = False
            Return ""
            Exit Function
        End If

        Dim err As String = ""

        For Each rfid As RFIDModel In Rfids

            Dim res = Process_CheckIn(rfid)

            AddLogs(res)

        Next

        ProcessGen = False
        ReadTags_ClearProcess()
        Return ""
    End Function

    Private Sub ReadTags_SetToProcess()
        Dim cn As New SqlConnection
        Dim Da As New SqlDataAdapter
        Dim Ds As New DataSet
        Dim strSQL As String
        Dim dCmd As New SqlCommand
        Dim db As New db
        strSQL = "Update ReadTags set [Process] = 1 where [Process] = 0"

        Call dbMgr.OpenDatabaseReadTag(cn, True)
        Try
            db.ExecuteCommand(cn, dCmd, strSQL)
            Call dbMgr.OpenDatabaseReadTag(cn, False)

        Catch ex As Exception
            MessageBox.Show(ex.Message, "ReadTags")
        End Try
    End Sub

    Function ReadTags_GetRFID() As DataTable
        Dim cn As New SqlConnection
        Dim Da As New SqlDataAdapter
        Dim Ds As New DataSet
        Dim strSQL As String
        Dim dCmd As New SqlCommand
        Dim db As New db
        strSQL = "select r.ReaderIP as DeviceIP,r.Antenna,r.EPC,min(r.ReadDate) as ReadDate
                from ReadTags r
                where r.Process = 1
                group by r.ReaderIP,r.Antenna,r.EPC,format(r.ReadDate,'yyyy/MM/dd HH:mm')"

        Call dbMgr.OpenDatabaseReadTag(cn, True)
        Try
            db.ExecuteCommand_Select(cn, dCmd, strSQL)
            Da.SelectCommand = dCmd
            Da.Fill(Ds, "data")
            Call dbMgr.OpenDatabaseReadTag(cn, False)

            Return Ds.Tables("data")
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Function ReadTags_GetRFIDModel() As List(Of RFIDModel)
        Dim cn As New SqlConnection
        Dim Da As New SqlDataAdapter
        Dim Ds As New DataSet
        Dim strSQL As String
        Dim dCmd As New SqlCommand
        Dim db As New db
        strSQL = "select r.ReaderIP as DeviceIP,r.Antenna,r.EPC,min(r.ReadDate) as ReadDate
              from ReadTags r
              where r.Process = 1
              group by r.ReaderIP,r.Antenna,r.EPC,format(r.ReadDate,'yyyy/MM/dd HH:mm')"

        Call dbMgr.OpenDatabaseReadTag(cn, True)
        Try
            db.ExecuteCommand_Select(cn, dCmd, strSQL)
            Da.SelectCommand = dCmd
            Da.Fill(Ds, "data")
            Call dbMgr.OpenDatabaseReadTag(cn, False)

            ' Convert DataTable to List(Of RFIDModel) using traditional loop
            Dim result As New List(Of RFIDModel)()
            For Each row As DataRow In Ds.Tables("data").Rows
                Dim model As New RFIDModel With {
                .DeviceIP = row("DeviceIP"),
                .Antenna = row("Antenna"),
                .EPC = row("EPC"),
                .ReadDate = row("ReadDate")
            }
                result.Add(model)
            Next

            Return result
        Catch ex As Exception
            Return New List(Of RFIDModel)()
        End Try
    End Function





    Private Sub ReadTags_ClearProcess()
        Dim cn As New SqlConnection
        Dim Da As New SqlDataAdapter
        Dim Ds As New DataSet
        Dim strSQL As String
        Dim dCmd As New SqlCommand
        Dim db As New db
        strSQL = "Delete ReadTags Where Process = 1"

        Call dbMgr.OpenDatabaseReadTag(cn, True)
        Try
            db.ExecuteCommand(cn, dCmd, strSQL)
            Call dbMgr.OpenDatabaseReadTag(cn, False)

        Catch ex As Exception
            MessageBox.Show(ex.Message, "ReadTags")
        End Try
    End Sub

    Private Sub Clear_Logs()
        Dim cn As New SqlConnection
        Dim Da As New SqlDataAdapter
        Dim Ds As New DataSet
        Dim strSQL As String
        Dim dCmd As New SqlCommand
        Dim db As New db
        'strSQL = "Delete Log_Process_RFID"

        strSQL = "IF (SELECT COUNT(*) FROM Log_Process_RFID) > 50
BEGIN
    -- ใช้ ROW_NUMBER() เพื่อระบุลำดับของแต่ละ row
    ;WITH OrderedLogs AS (
        SELECT
            LogDate, -- เพิ่มหรือลดตามความต้องการ
            ROW_NUMBER() OVER (ORDER BY LogDate DESC) AS RowNum
        FROM
            Log_Process_RFID
    )
    -- ลบทุกรายการที่มี RowNum มากกว่า 100
    DELETE FROM OrderedLogs WHERE RowNum > 50;
END"

        Call dbMgr.OpenDatabase(cn, True)
        Try
            db.ExecuteCommand(cn, dCmd, strSQL)
            Call dbMgr.OpenDatabase(cn, False)

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Clear Logs")
        End Try
    End Sub

    Private Function check_truck_isExist_process(cn As SqlConnection, RFID As String, ByRef err As String) As Boolean
        'Dim cn As New SqlConnection
        Dim Da As New SqlDataAdapter
        Dim Ds As New DataSet
        Dim strSQL As String
        Dim dCmd As New SqlCommand
        Dim db As New db
        'strSQL = "select t.TruckID,t.licence_plate_number
        '            from Truck t
        '             inner join AssetInProcess p
        '              on t.TruckID = p.TruckId
        '            where t.RFID = '" & RFID & "'"

        strSQL = "select t.TruckID,t.licence_plate_number
                    from Truck t
                    where t.RFID = '" & RFID & "'"

        'Call dbMgr.OpenDatabase(cn, True)
        Try
            db.ExecuteCommand_Select(cn, dCmd, strSQL)
            Da.SelectCommand = dCmd
            Da.Fill(Ds, "data")
            'Call dbMgr.OpenDatabase(cn, False)

            With Ds.Tables("data")
                If .Rows.Count = 0 Then
                    Return False
                Else
                    Return True
                    'Dim dr As DataRow = .Rows(0)
                    'If dr("licence_plate_number").ToString.Trim() = "" Then
                    '    Return False
                    'Else
                    '    Return True
                    'End If
                End If
                Return 0
            End With

        Catch ex As Exception
            err = ex.Message
            Return False
        Finally
            'Call dbMgr.OpenDatabase(cn, False)
        End Try
    End Function

    Private Function check_truck_isExist(cn As SqlConnection, RFID As String, ByRef err As String) As Boolean
        'Dim cn As New SqlConnection
        Dim Da As New SqlDataAdapter
        Dim Ds As New DataSet
        Dim strSQL As String
        Dim dCmd As New SqlCommand
        Dim db As New db
        strSQL = "select t.*
                    from Truck t
                    where t.RFID = '" & RFID & "'"

        'Call dbMgr.OpenDatabase(cn, True)
        Try
            db.ExecuteCommand_Select(cn, dCmd, strSQL)
            Da.SelectCommand = dCmd
            Da.Fill(Ds, "data")
            'Call dbMgr.OpenDatabase(cn, False)

            With Ds.Tables("data")
                If .Rows.Count = 0 Then
                    Return False
                Else
                    Return True
                End If
                Return 0
            End With

        Catch ex As Exception
            err = ex.Message
            Return False
        Finally
            'Call dbMgr.OpenDatabase(cn, False)
        End Try
    End Function

    Private Function check_emp_isExist(RFID As String, ByRef err As String) As Boolean
        Dim cn As New SqlConnection
        Dim Da As New SqlDataAdapter
        Dim Ds As New DataSet
        Dim strSQL As String
        Dim dCmd As New SqlCommand
        Dim db As New db
        strSQL = "select t.*
                    from Emp t
	                    inner join EmpInProcess p
		                    on t.Code = p.EmpId
                    where t.RFID = '" & RFID & "'"

        Call dbMgr.OpenDatabase(cn, True)
        Try
            db.ExecuteCommand_Select(cn, dCmd, strSQL)
            Da.SelectCommand = dCmd
            Da.Fill(Ds, "data")
            Call dbMgr.OpenDatabase(cn, False)

            With Ds.Tables("data")
                If .Rows.Count = 0 Then
                    Return False
                Else
                    Return True

                    'Dim dr As DataRow = .Rows(0)
                    'If dr("licence_plate_number").ToString.Trim() = "" Then
                    '    Return False
                    'Else
                    '    Return True
                    'End If
                End If
                Return False
            End With

        Catch ex As Exception
            err = ex.Message
            Return False
        Finally
            Call dbMgr.OpenDatabase(cn, False)
        End Try
    End Function

    Private Function Process_CheckIn(rfid As RFIDModel) As String
        Dim cn As New SqlConnection(dbMgr.getConnString)
        Dim Da As New SqlDataAdapter
        Dim Ds As New DataSet
        Dim strSQL As String = "spProcessTag"
        Dim dCmd As New SqlCommand
        Dim tn As SqlTransaction

        Try
            cn.Open()
            tn = cn.BeginTransaction()

            dCmd.Connection = cn
            dCmd.Transaction = tn
            dCmd.CommandType = CommandType.StoredProcedure
            dCmd.CommandText = strSQL

            ' Add parameters
            dCmd.Parameters.Add(New SqlParameter("@DeviceIp", SqlDbType.NVarChar, 50)).Value = rfid.DeviceIP
            dCmd.Parameters.Add(New SqlParameter("@Ant", SqlDbType.Int)).Value = rfid.Antenna
            dCmd.Parameters.Add(New SqlParameter("@Tag", SqlDbType.NVarChar, 50)).Value = rfid.EPC
            dCmd.Parameters.Add(New SqlParameter("@TagDate", SqlDbType.DateTime)).Value = rfid.ReadDate

            ' Output parameter
            Dim outputMessage As New SqlParameter("@outputMessage", SqlDbType.NVarChar, -1)
            outputMessage.Direction = ParameterDirection.Output
            dCmd.Parameters.Add(outputMessage)

            dCmd.ExecuteNonQuery()

            tn.Commit()

            ' Return the output message
            Return outputMessage.Value.ToString()

        Catch ex As Exception
            If tn IsNot Nothing Then tn.Rollback()
            Return ex.Message
        Finally
            If cn.State = ConnectionState.Open Then cn.Close()
        End Try
    End Function

    Private Function clear_rfid(EPC As String, ReaderIP As String, Antenna As Integer, ReadDate As DateTime) As String
        Dim cn As New SqlConnection
        Dim Da As New SqlDataAdapter
        Dim Ds As New DataSet
        Dim strSQL As String
        Dim dCmd As New SqlCommand
        Dim db As New db
        'strSQL = "update pmts..readtags set Process = 1 " &
        '        " where id = " & id

        strSQL = String.Format("Delete ReadTags
                    where Process = 1 and 
		                    EPC = '{0}' and 
		                    ReaderIP = '{1}' and 
		                    Antenna = {2} and
		                    format(ReadDate,'yyyy/MM/dd HH:mm') = '{3}'", EPC, ReaderIP, Antenna, ReadDate.ToString("yyyy/MM/dd HH:mm"))

        Call dbMgr.OpenDatabaseReadTag(cn, True)
        Try
            db.ExecuteCommand(cn, dCmd, strSQL)
        Catch ex As Exception
            Return ex.Message
        Finally
            Call dbMgr.OpenDatabaseReadTag(cn, False)
        End Try
        Return ""
    End Function


    Private Function log_update(cn As SqlConnection, logName As String, log_complete As Boolean) As String
        'Dim cn As New SqlConnection
        Dim Da As New SqlDataAdapter
        Dim Ds As New DataSet
        Dim strSQL As String
        Dim dCmd As New SqlCommand
        Dim db As New db

        Dim strType As String
        Dim Data As New ArrayList

        Data.Clear() : strType = ""
        Data.Add(logName) : strType &= "T"
        Data.Add(log_complete) : strType &= "B"
        strSQL = "insert into Log_Process_RFID(LogDesc,LogComplete) values(@P1,@P2)"

        'Call dbMgr.OpenDatabase(cn, True)
        Try
            db.ExecuteCommand(cn, dCmd, strSQL, strType, Data)
        Catch ex As Exception
            Return ex.Message
        Finally
            'Call dbMgr.OpenDatabase(cn, False)
        End Try
        Return ""
    End Function

    Private Sub load_process_Log()
        Dim cn As New SqlConnection
        Dim Da As New SqlDataAdapter
        Dim Ds As New DataSet
        Dim strSQL As String
        Dim dCmd As New SqlCommand
        Dim db As New db
        strSQL = "select top 100 row_number() over(order by r.LogDate Desc) as row,*" &
                " from Log_Process_RFID r" &
                " order by r.LogDate Desc"

        Call dbMgr.OpenDatabase(cn, True)
        Try
            db.ExecuteCommand_Select(cn, dCmd, strSQL)
            Da.SelectCommand = dCmd
            Da.Fill(Ds, "data")
            Call dbMgr.OpenDatabase(cn, False)

            If Me.InvokeRequired Then
                Me.Invoke(New MethodInvoker(AddressOf load_process_Log))
            Else
                'gcProcess.DataSource = Ds
                'gcProcess.DataMember = "data"
            End If

        Catch ex As Exception

        End Try
    End Sub

#End Region

    Private Sub btnManualGen_Click(sender As Object, e As EventArgs)
        Call RFID_Checkin()
        Call load_process_Log()

        'Call Gen_Que()
        'Call load_queue_Log()
        ProcessGen = False
        QueueGen = False
        'MsgBox("OK")
    End Sub

    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
        Try
            worker.RunWorkerAsync()
        Catch ex As Exception

        End Try

        'Timer_Process.Enabled = True
        'Timer_Queue.Enabled = True
        btnStart.Enabled = False
        btnStop.Enabled = True
    End Sub

    Private Sub btnStop_Click(sender As Object, e As EventArgs) Handles btnStop.Click
        GetData.isCancelProcess = True
        worker.CancelAsync()

        'Timer_Process.Enabled = False
        'Timer_Queue.Enabled = False
        'btnStart.Enabled = True
        'btnStop.Enabled = False
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub frmGenProcessAndQueue_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Auto Process RFID v." & Application.ProductVersion

        'load_license()

        If DBManager.AutoStart() = 1 Then
            btnStart_Click(btnStart, System.EventArgs.Empty)
        End If
    End Sub

    Private Async Sub Timer_Queue_Tick(sender As Object, e As EventArgs)
        'Await Task.Run(Sub()
        '                   If QueueGen = False Then
        '                       Dim err As String = ""
        '                       Call Gen_Que()
        '                       Call load_queue_Log()
        '                   End If

        '               End Sub)
    End Sub

    Private Sub btnClearLogs_Click(sender As Object, e As EventArgs) Handles btnClearLogs.Click
        memLogs.Text = ""
    End Sub

    Private Sub Timer_ClearLog_Tick(sender As Object, e As EventArgs)
        'Task.Run(Sub()
        '             ' ใช้ Invoke เพื่อทำการอัปเดต UI elements ใน UI thread
        '             Me.Invoke(Sub()
        '                           ' อัปเดต UI elements ตามต้องการ
        '                           Clear_Logs()
        '                       End Sub)
        '         End Sub)
    End Sub

    Private Sub btnTestLogs_Click(sender As Object, e As EventArgs) Handles btnTestLogs.Click
        memLogs.Text = "Test Logs : " & DateTime.Now.ToString("dd-MM-yyy HH:mm:ss") & Environment.NewLine & memLogs.Text

        ' แยก memLogs.Text ออกเป็นแถวๆ
        Dim lines As String() = memLogs.Text.Split(New String() {Environment.NewLine}, StringSplitOptions.None)

        ' ตรวจสอบจำนวนแถว
        If lines.Length > 20 Then
            ' ถ้ามีมากกว่า 20 แถว ให้ตัดแถวที่เกินออกไป
            memLogs.Text = String.Join(Environment.NewLine, lines.Take(20))
        End If
    End Sub


    Private Sub AddLogs(Log As String)
        If memLogs.InvokeRequired Then
            memLogs.Invoke(New Action(Of String)(AddressOf AddLogs), Log)
        Else
            memLogs.Text = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss") & " - " & Log & Environment.NewLine & memLogs.Text

            ' แยก memLogs.Text ออกเป็นแถวๆ
            Dim lines As String() = memLogs.Text.Split(New String() {Environment.NewLine}, StringSplitOptions.None)

            ' ตรวจสอบจำนวนแถว
            If lines.Length > 100 Then
                ' ถ้ามีมากกว่า 20 แถว ให้ตัดแถวที่เกินออกไป
                memLogs.Text = String.Join(Environment.NewLine, lines.Take(20))
            End If
        End If
    End Sub

End Class