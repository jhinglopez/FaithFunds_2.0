Imports System.ComponentModel
Imports System.Data.OleDb
Imports System.Security.Cryptography
Imports System.Text
Imports System.Configuration

Public Class Home
    Dim dbcom As OleDbCommand
    Dim dbcon As OleDbConnection
    Dim dbrd As OleDbDataReader
    Dim dbda As OleDbDataAdapter

    Private Const CP_NOCLOSE_BUTTON As Integer = &H200
    Protected Overrides ReadOnly Property CreateParams() As Windows.Forms.CreateParams
        Get
            Dim mdiCp As Windows.Forms.CreateParams = MyBase.CreateParams
            mdiCp.ClassStyle = mdiCp.ClassStyle Or CP_NOCLOSE_BUTTON
            Return mdiCp
        End Get
    End Property

    Private Sub SignOutToolStripMenuItem_Click_1(sender As Object, e As EventArgs) Handles SignOutToolStripMenuItem.Click

        Dim result As DialogResult = MessageBox.Show("Are you sure you want to sign out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            MyCon()
            ' Audit Log
            Dim newValues = "Logout success"
            SaveAuditLog(Uname.ToLower(), "Logout", "Application", newValues, "")

            Me.Close()
            Login.Show()
        End If

    End Sub

    Private Sub AddUserToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddUserToolStripMenuItem.Click
        Register.ShowDialog()
    End Sub

    Private Sub EditUserToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EditUserToolStripMenuItem.Click
        UserEdit.ShowDialog()
    End Sub

    Private Sub DeleteUserToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DeleteUserToolStripMenuItem.Click
        UserDeletion.ShowDialog()
    End Sub

    Private Sub DATAENTRYToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DATAENTRYToolStripMenuItem.Click
        Data_Entry.ShowDialog()
    End Sub

    Private Sub RequestToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RequestToolStripMenuItem.Click
        Request_Management.ShowDialog()
    End Sub

    Private Sub REPORTGENERATIONToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles REPORTGENERATIONToolStripMenuItem.Click
        ReportGeneration.ShowDialog()
    End Sub


    Private Sub MyCon()
        dbcon = New OleDbConnection("provider=microsoft.jet.oledb.4.0;data source=" & Application.StartupPath & ConfigurationManager.AppSettings("mdbpath"))
        dbcon.Open()
    End Sub

    'Responsiveness
    Private originalFormSize As Size
    Private originalControlBounds As New Dictionary(Of Control, Rectangle)

    Private Sub Home_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try
            ' Show logged username in ui
            statusbarUserName.Text = Uname.ToUpper()
            statusbarUserCopyrightVersion.Text = "© " & Now.ToString("yyyy") & " - " & Library.BuildVersion()

            MyCon()

            ' Fetch the user's role based on their username
            Dim sql As String = "SELECT URole FROM UserParishAcc WHERE StrComp([UserName], @uname, 1) = 0"
            Using cmd As New OleDbCommand(sql, dbcon)
                cmd.Parameters.AddWithValue("@uname", Uname)
                Dim role As Object = cmd.ExecuteScalar()

                If role IsNot Nothing Then
                    Dim userRole As String = role.ToString().Trim()


                    USERMANAGEMENTToolStripMenuItem.Visible = True
                    REPORTGENERATIONToolStripMenuItem.Visible = True
                    RequestToolStripMenuItem.Visible = True


                    Select Case userRole
                        Case "Admin"

                        Case "CoAdmin"
                            USERMANAGEMENTToolStripMenuItem.Visible = False
                        Case "User"
                            USERMANAGEMENTToolStripMenuItem.Visible = False
                            RequestToolStripMenuItem.Visible = False
                        Case Else
                            MsgBox("Unknown role detected: " & userRole, MsgBoxStyle.Exclamation)
                    End Select

                Else
                    MsgBox("Unable to retrieve user role.", MsgBoxStyle.Critical)
                End If
            End Using

        Catch ex As Exception
            MsgBox("Error checking role: " & ex.Message, MsgBoxStyle.Critical)
        Finally
            If dbcon IsNot Nothing AndAlso dbcon.State = ConnectionState.Open Then dbcon.Close()
        End Try

        originalFormSize = Me.Size
        For Each ctrl As Control In Me.Controls
            originalControlBounds(ctrl) = ctrl.Bounds
        Next

    End Sub

    Private Sub AuditLogsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AuditLogsToolStripMenuItem.Click
        AuditLogs.ShowDialog()
    End Sub

    Private Sub SaveAuditLog(auditUser As String, auditDml As String, auditModule As String, auditNewValue As String, auditOldValue As string)

        Dim sqlInsert As String = "INSERT INTO tblAuditLogs (AuditId, AuditDate, AuditUser, AuditDml, AuditModule, AuditNewValue, AuditOldValue) "
        Dim sqlInsertValues As String = "VALUES ('" & Guid.NewGuid().ToString() & "', '" & Date.Now.ToString() & "', '" & auditUser & "', '" & auditDml & "', '" & auditModule & "', '" & auditNewValue & "', '" & auditOldValue & "') "

        dbcom = New OleDbCommand(SqlInsert & sqlInsertValues, dbcon)
        dbcom.ExecuteNonQuery()

    End Sub

End Class