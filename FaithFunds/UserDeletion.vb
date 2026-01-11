Imports System.Data.OleDb
Imports System.Configuration

Public Class UserDeletion
    Dim dbcom As OleDbCommand
    Dim dbcon As OleDbConnection
    Dim dbrd As OleDbDataReader
    Dim dbda As OleDbDataAdapter

    Private Sub MyCon()
        dbcon = New OleDbConnection("provider=microsoft.jet.oledb.4.0;data source=" & Application.StartupPath & ConfigurationManager.AppSettings("mdbpath"))
        dbcon.Open()
    End Sub


    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click


        Try
            MyCon()


            If String.IsNullOrWhiteSpace(txtUsername.Text) Then
                MsgBox("You must fill all required data.", MsgBoxStyle.Exclamation)
                txtUsername.Focus()
                Exit Sub
            End If


            Dim SqlSearch_btn As String = "SELECT * from UserParishAcc Where strComp([UserName], @uname,0) =0"
            dbcom = New OleDbCommand(SqlSearch_btn, dbcon)
            dbcom.Parameters.AddWithValue("@uname", txtUsername.Text)

            dbrd = dbcom.ExecuteReader()

            If dbrd.Read() Then
                MsgBox("The user '" & dbrd("UserName") & "' does exists.", MsgBoxStyle.Information)
            Else
                MsgBox("User '" & txtUsername.Text & "' does not exists!", MsgBoxStyle.Exclamation)
                txtUsername.Clear()
            End If

        Catch ex As Exception
            MsgBox("Error during search: " & ex.Message, MsgBoxStyle.Critical)
        Finally
            If dbcon IsNot Nothing AndAlso dbcon.State = ConnectionState.Open Then
                dbcon.Close()
            End If

        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        Try
            MyCon()

            If String.IsNullOrWhiteSpace(txtUsername.Text) Then
                MsgBox("You must fill all required data.", MsgBoxStyle.Exclamation)
                txtUsername.Focus()
                Exit Sub
            End If

            Dim SqlSearch As New OleDbCommand("SELECT COUNT (*) from UserParishAcc Where strComp([UserName]= @uname,0)=0", dbcon)
            SqlSearch.Parameters.AddWithValue("@uname", txtUsername.Text)

            Dim exists As Integer = Convert.ToInt32(SqlSearch.ExecuteScalar())


            If exists = 0 Then
                MsgBox("No account found for '" & txtUsername.Text & "'.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If


            If txtUsername.Text = "" Then
                MsgBox("You must fill all required data.", MsgBoxStyle.Exclamation)
            End If



            Dim confirm = MsgBox("Are you sure you want to permanently delete the account of '" & txtUsername.Text & "'?", MsgBoxStyle.YesNo + MsgBoxStyle.Critical, "Confirm Deletion")

            If confirm = MsgBoxResult.Yes Then
                Dim SqlDelete As String = "DELETE from UserParishAcc Where StrComp([UserName], @username, 0) = 0"
                dbcom = New OleDbCommand(SqlDelete, dbcon)
                dbcom.Parameters.AddWithValue("@username", txtUsername.Text)
                dbcom.ExecuteNonQuery()

                ' Audit Log
                Dim newValues = "Username: " & txtUsername.Text
                SaveAuditLog(Uname.ToLower(), "Delete", "User", newValues, "")

                MsgBox("The record of the" & txtUsername.Text & " is successfuly deleted.", MsgBoxStyle.Information)
                txtUsername.Clear()
            Else
                MsgBox("Deletion cancelled.", MsgBoxStyle.Information)
            End If

        Catch ex As Exception
            MsgBox("Error during deletion: " & ex.Message, MsgBoxStyle.Critical)
        Finally
            If dbcon IsNot Nothing AndAlso dbcon.State = ConnectionState.Open Then
                dbcon.Close()
            End If

        End Try



    End Sub
    Private Sub Close_btn_Click(sender As Object, e As EventArgs) Handles Close_btn.Click
        Me.Close()
    End Sub

    Private Sub SaveAuditLog(auditUser As String, auditDml As String, auditModule As String, auditNewValue As String, auditOldValue As string)

        Dim sqlInsert As String = "INSERT INTO tblAuditLogs (AuditId, AuditDate, AuditUser, AuditDml, AuditModule, AuditNewValue, AuditOldValue) "
        Dim sqlInsertValues As String = "VALUES ('" & Guid.NewGuid().ToString() & "', '" & Date.Now.ToString() & "', '" & auditUser & "', '" & auditDml & "', '" & auditModule & "', '" & auditNewValue & "', '" & auditOldValue & "') "

        dbcom = New OleDbCommand(SqlInsert & sqlInsertValues, dbcon)
        dbcom.ExecuteNonQuery()

    End Sub

End Class