Imports System.Data.SqlClient
Imports TimeAttendance.utils

Public Class cLocationDevices
    Public Shared Sub Add(Id As Guid, LocationId As Guid, DeviceIp As String, Antenna As Integer)
        Dim dbMgr As New DBManager
        Dim cn As New SqlConnection
        Dim Da As New SqlDataAdapter
        Dim Ds As New DataSet
        Dim strSQL As String
        Dim dCmd As New SqlCommand
        Dim db As New db

        If Id = Guid.Empty Then
            strSQL = String.Format("insert into Warehouse_RFIDDevice(Id,DeviceIp,Antenna,LocationId) values(newid(),'{1}','{2}','{3}')",
                        Id, DeviceIp, Antenna, LocationId)
        Else
            strSQL = String.Format("update Warehouse_RFIDDevice set DeviceIp = '{1}',Antenna = {2},LocationId = '{3}'
                                    where Id ='{0}'",
                        Id, DeviceIp, Antenna, LocationId)
        End If

        Call dbMgr.OpenDatabase(cn, True)

        db.ExecuteCommand(cn, dCmd, strSQL)
        Da.SelectCommand = dCmd
        Call dbMgr.OpenDatabase(cn, False)

    End Sub

    Public Shared Sub Delete(Id As Guid)
        Dim dbMgr As New DBManager
        Dim cn As New SqlConnection
        Dim Da As New SqlDataAdapter
        Dim Ds As New DataSet
        Dim strSQL As String
        Dim dCmd As New SqlCommand
        Dim db As New db

        strSQL = String.Format("delete from Warehouse_RFIDDevice where Id = '{0}'", Id.ToString())

        Call dbMgr.OpenDatabase(cn, True)

        db.ExecuteCommand(cn, dCmd, strSQL)
        Da.SelectCommand = dCmd
        Call dbMgr.OpenDatabase(cn, False)

    End Sub

    Public Shared Function GetLocation() As DataSet
        Dim dbMgr As New DBManager
        Dim cn As New SqlConnection
        Dim Da As New SqlDataAdapter
        Dim Ds As New DataSet
        Dim strSQL As String
        Dim dCmd As New SqlCommand
        Dim db As New db
        strSQL = "  select ROW_NUMBER() over(order by w.StockId,w.ZoneId,w.AreaId,w.SubAreaId) as rw,
		                    r.Id,r.LocationId,w.StockId,st.StockName,w.ZoneId,z.ZoneName,w.AreaId,a.AreaName,w.SubAreaId,sa.SubAreaName,r.DeviceIp,r.Antenna
                    from Warehouse_RFIDDevice r
						inner join warehouse w
							on r.LocationId = w.Id
	                    inner join stock st
		                    on w.StockId = st.StockId
	                    inner join Zone z
		                    on w.ZoneId = z.ZoneId
	                    inner join Area a
		                    on w.AreaId = a.AreaId
	                    inner join SubArea sa
		                    on w.SubAreaId = sa.SubAreaId
                    order by w.StockId,w.ZoneId,w.AreaId,w.SubAreaId"

        Call dbMgr.OpenDatabase(cn, True)

        db.ExecuteCommand_Select(cn, dCmd, strSQL)
        Da.SelectCommand = dCmd
        Da.Fill(Ds, "data")
        Call dbMgr.OpenDatabase(cn, False)

        Return Ds
    End Function
End Class
