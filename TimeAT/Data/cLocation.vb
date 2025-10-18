Imports System.Data.SqlClient
Imports TimeAttendance.utils

Public Class cLocation
    Public Shared Sub Add(LocationName As String, Register As Boolean, Issue As Boolean)
        Dim dbMgr As New DBManager
        Dim cn As New SqlConnection
        Dim Da As New SqlDataAdapter
        Dim Ds As New DataSet
        Dim strSQL As String
        Dim dCmd As New SqlCommand
        Dim db As New db

        Dim Id As Integer = GetId()

        strSQL = String.Format("insert into Locations(LocationId,LocationName,LocationRegister,LocationIssue) values({0},'{1}',{2},{3})",
                                Id, LocationName, If(Register, 1, 0), If(Issue, 1, 0))

        Call dbMgr.OpenDatabase(cn, True)

        db.ExecuteCommand(cn, dCmd, strSQL)
        Da.SelectCommand = dCmd
        Call dbMgr.OpenDatabase(cn, False)

    End Sub

    Public Shared Sub Edit(LocationId As Integer, LocationName As String, Register As Boolean, Issue As Boolean)
        Dim dbMgr As New DBManager
        Dim cn As New SqlConnection
        Dim Da As New SqlDataAdapter
        Dim Ds As New DataSet
        Dim strSQL As String
        Dim dCmd As New SqlCommand
        Dim db As New db

        strSQL = String.Format("Update Locations set LocationName = '{1}',LocationRegister = {2},LocationIssue = {3},
                                                    ModifyDate = getdate() 
                                Where LocationId = {0}", LocationId, LocationName, If(Register, 1, 0), If(Issue, 1, 0))

        Call dbMgr.OpenDatabase(cn, True)

        db.ExecuteCommand(cn, dCmd, strSQL)
        Da.SelectCommand = dCmd
        Call dbMgr.OpenDatabase(cn, False)

    End Sub

    Public Shared Sub Delete(LocationId As Integer)
        Dim dbMgr As New DBManager
        Dim cn As New SqlConnection
        Dim Da As New SqlDataAdapter
        Dim Ds As New DataSet
        Dim strSQL As String
        Dim dCmd As New SqlCommand
        Dim db As New db

        strSQL = String.Format("Delete Locations 
                                Where LocationId = {0}", LocationId)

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
        strSQL = "select ROW_NUMBER() over(order by l.LocationId) as rw, 
                            l.LocationId,l.LocationName,l.LocationRegister,l.LocationIssue,
		                    LocationType = case 
						                    when l.LocationRegister = 1 then 'Register'
						                    when l.LocationIssue = 1 then 'Issue'
						                    else 'Other'
						                    End,
		                    LocationTypeId = case 
						                    when l.LocationRegister = 1 then 1
						                    when l.LocationIssue = 1 then 2
						                    else 3
						                    End
                    from Locations l
                    order by l.LocationId"

        Call dbMgr.OpenDatabase(cn, True)

        db.ExecuteCommand_Select(cn, dCmd, strSQL)
        Da.SelectCommand = dCmd
        Da.Fill(Ds, "data")
        Call dbMgr.OpenDatabase(cn, False)

        Return Ds
    End Function

    Public Shared Function LocationId_IsExist(Id As Integer) As Boolean
        Dim dbMgr As New DBManager
        Dim cn As New SqlConnection
        Dim Da As New SqlDataAdapter
        Dim Ds As New DataSet
        Dim strSQL As String
        Dim dCmd As New SqlCommand
        Dim db As New db
        strSQL = String.Format("select l.LocationId
                    from Locations l
                    where l.LocationId = {0}", Id)

        Call dbMgr.OpenDatabase(cn, True)

        db.ExecuteCommand_Select(cn, dCmd, strSQL)
        Da.SelectCommand = dCmd
        Da.Fill(Ds, "data")
        Call dbMgr.OpenDatabase(cn, False)

        With Ds.Tables(0)
            If .Rows.Count = 0 Then
                Return False
            Else
                Return True
            End If
        End With
    End Function

    Public Shared Function GetId() As Integer
        Dim dbMgr As New DBManager
        Dim cn As New SqlConnection
        Dim Da As New SqlDataAdapter
        Dim Ds As New DataSet
        Dim strSQL As String
        Dim dCmd As New SqlCommand
        Dim db As New db
        strSQL = "select max(l.LocationId) as LocationId
                    from Locations l"

        Call dbMgr.OpenDatabase(cn, True)

        db.ExecuteCommand_Select(cn, dCmd, strSQL)
        Da.SelectCommand = dCmd
        Da.Fill(Ds, "data")
        Call dbMgr.OpenDatabase(cn, False)

        With Ds.Tables(0)
            If .Rows.Count > 0 Then
                If IsDBNull(.Rows(0)) = True Then
                    Return 1
                Else
                    Dim Id As Integer = CType(.Rows(0).Item("LocationId"), Integer)
                    Return Id + 1
                End If
            Else
                Return 1
            End If
        End With
    End Function

End Class
