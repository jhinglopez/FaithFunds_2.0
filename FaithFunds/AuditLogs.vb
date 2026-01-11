Imports System.Data.OleDb
Imports Newtonsoft.Json
Imports System.Configuration

Public Class AuditLogs
    
    Dim dbcon As OleDbConnection
    Dim dbcom As OleDbCommand
    Dim dbrd As OleDbDataReader
    Dim dbda As OleDbDataAdapter

    Private Sub MyCon()

        dbcon = New OleDbConnection("provider = microsoft.jet.oledb.4.0; data source = " & Application.StartupPath & ConfigurationManager.AppSettings("mdbpath"))
        dbcon.Open()

    End Sub

    Private Sub Close_btn_Click(sender As Object, e As EventArgs) Handles Close_btn.Click

        Me.Close()

    End Sub

    Private Sub AuditLogs_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        textboxFrom.Text = Date.Now.ToString("MM/dd/yyyy")
        textboxDateTo.Text = Date.Now.ToString("MM/dd/yyyy")
        txtFilter.Text = ""

        GenerateAuditReport(Date.Now.ToString("MM/dd/yyyy"), Date.Now.ToString("MM/dd/yyyy"), txtFilter.Text.Trim())

    End Sub

    Private Sub btnGo_Click(sender As Object, e As EventArgs) Handles btnGo.Click

        Try

            ' Validation 
            If textboxFrom.Text.Trim() = "" Or textboxDateTo.Text.Trim() = "" Then
                MsgBox("You must fill all required data.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            GenerateAuditReport(dtpFrom.Value.ToString("MM/dd/yyyy"), dtpTo.Value.ToString("MM/dd/yyyy"), txtFilter.Text.Trim())

        Catch ex As Exception

            MessageBox.Show("Generation failed. There has been an exception. Try it again later.", "Audit Logs", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try

    End Sub

    Private sub GenerateAuditReport(dateFrom As String, dateTo As String, filter As String)
        
        Dim sql As String = "SELECT AuditDate, AuditUser AS [User], AuditDml AS [DML], AuditModule AS [Module], AuditNewValue AS [NewValue], AuditOldValue AS [OldValue] "
        Dim sqlFrom As String = "FROM tblAuditLogs "
        Dim sqlWhere As String = "WHERE (CDATE(FORMAT(AuditDate, 'MM/dd/yyyy')) >= #" & dateFrom & "#) AND (CDATE(FORMAT(AuditDate, 'MM/dd/yyyy')) <= #" & dateTo & "#) "
        Dim sqlSort As String = "ORDER BY AuditDate DESC "

        If filter <> "" Then
            sqlWhere &= "AND (AuditUser LIKE '%" & filter & "%' "
            sqlWhere &= "OR AuditDml LIKE '%" & filter & "%' "
            sqlWhere &= "OR AuditModule LIKE '%" & filter & "%' "
            sqlWhere &= "OR AuditNewValue LIKE '%" & filter & "%' "
            sqlWhere &= "OR AuditOldValue LIKE '%" & filter & "%') "
        End If
        
        Try

            MyCon()

            dbda = New OleDbDataAdapter(sql & sqlFrom & sqlWhere & sqlSort, dbcon)
            Dim dt As New DataTable
            dbda.Fill(dt)

            gvTransData.DataSource = dt

        Catch ex As Exception
            
            Dim err As String = ex.Message

        Finally

            If dbcon IsNot Nothing AndAlso dbcon.State = ConnectionState.Open Then
                dbcon.Close()
            End If

        End Try

    End sub

End Class