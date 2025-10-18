Imports System.Data.SqlClient
Imports TimeAttendance.utils

Public Class cTickets
    Public Shared Sub Create()
        Dim dbMgr As New DBManager
        Dim cn As New SqlConnection
        Dim Da As New SqlDataAdapter
        Dim Ds As New DataSet
        Dim strSQL As String
        Dim dCmd As New SqlCommand
        Dim db As New db

        Dim TicketId As String = "TK" & DateTime.Now.ToString("yyMMddHHmmss")

        strSQL = String.Format("insert into Tickets(TicketId,Rfid,Rfid2,CreatedDate) Values('{0}','','',getdate())", TicketId)

        Call dbMgr.OpenDatabase(cn, True)

        db.ExecuteCommand(cn, dCmd, strSQL)
        Da.SelectCommand = dCmd
        Call dbMgr.OpenDatabase(cn, False)

    End Sub

    Public Shared Function GetTicket() As DataSet
        Dim dbMgr As New DBManager
        Dim cn As New SqlConnection
        Dim Da As New SqlDataAdapter
        Dim Ds As New DataSet
        Dim strSQL As String
        Dim dCmd As New SqlCommand
        Dim db As New db
        strSQL = "select ROW_NUMBER() over(order by t.CreatedDate desc) as rw,
                        t.TicketId,t.Rfid,t.Rfid2,t.CreatedDate,
	                    t.LocationId,l.LocationName,
	                    t.Issued,t.IssuedDate,t.ModifyDate
                    From Tickets t
	                    left join Locations l
		                    on t.LocationId = l.LocationId
                    order by t.CreatedDate desc"

        Call dbMgr.OpenDatabase(cn, True)

        db.ExecuteCommand_Select(cn, dCmd, strSQL)
        Da.SelectCommand = dCmd
        Da.Fill(Ds, "data")
        Call dbMgr.OpenDatabase(cn, False)

        Return Ds
    End Function

End Class
