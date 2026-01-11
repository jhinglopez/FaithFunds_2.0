Imports System.Data.OleDb
Imports System.Transactions
Imports System.Configuration

Public Class Register
    Dim dbcom As OleDbCommand
    Dim dbcon As OleDbConnection
    Dim dbrd As OleDbDataReader
    Dim dbda As OleDbDataAdapter

    Private Sub MyCon()
        dbcon = New OleDbConnection("provider=microsoft.jet.oledb.4.0;data source=" & Application.StartupPath & ConfigurationManager.AppSettings("mdbpath"))
        dbcon.Open()
    End Sub


    Private Sub btnUserAdd_Click(sender As Object, e As EventArgs) Handles btnUserAdd.Click
        Try
            MyCon()

            Dim requiredFields As TextBox() = {txtUsername, txtFullname, txtAddress, txtContact, txtRole}

            For Each tb As TextBox In requiredFields
                If String.IsNullOrWhiteSpace(tb.Text) Then
                    MsgBox("You must fill all required data.", MsgBoxStyle.Exclamation)
                    tb.Focus()
                    Exit Sub
                End If
            Next

            Dim Sql As String = "Select Count(*) from UserParishAcc Where [UserName]='" & txtUsername.Text & "' "
            dbcom = New OleDbCommand(Sql, dbcon)

            If txtUPass.Text = txtConfirmPass.Text Then
                Sql = "INSERT into UserParishAcc (UserName,FullName,UADD,Contc,UserPassword,URole) values ('" & txtUsername.Text & "', '" & txtFullname.Text & "', '" & txtAddress.Text & "', '" & txtContact.Text & "', '" & txtConfirmPass.Text & "','" & txtRole.Text & "')"
                dbcom = New OleDbCommand(Sql, dbcon)
                dbcom.ExecuteNonQuery()

                ' Audit Log
                Dim newValues = "Username: " & txtUsername.Text
                SaveAuditLog(Uname.ToLower(), "Insert", "User", newValues, "")

                MsgBox("User is succesfully added.", MsgBoxStyle.Information)
                txtUsername.Clear()
                txtFullname.Clear()
                txtConfirmPass.Clear()
                txtUPass.Clear()
                txtAddress.Clear()
                txtContact.Clear()
                txtRole.Clear()
            Else
                MsgBox("incorrect Credentials.", MsgBoxStyle.Information)
                txtConfirmPass.Clear()
            End If
        Catch ex As Exception
            MsgBox("Error in proccess pf adding: " & ex.Message, MsgBoxStyle.Critical)
        Finally
            If dbcon IsNot Nothing AndAlso dbcon.State = ConnectionState.Open Then dbcon.Close()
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