Imports System.Data
Imports System.Data.OleDb
Imports System.IO
Imports System.Text
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports ClosedXML.Excel
Imports NReco.PdfGenerator
Imports System.Configuration

Public Class ReportGeneration

    Dim dbcom As OleDbCommand
    Dim dbcon As OleDbConnection
    Dim dbrd As OleDbDataReader
    Dim dbda As OleDbDataAdapter
    Dim entryType As String = ""
    Dim dtForExport As DataTable

    Private Sub MyCon()
        dbcon = New OleDbConnection("provider = microsoft.jet.oledb.4.0; data source = " & Application.StartupPath & ConfigurationManager.AppSettings("mdbpath"))
        dbcon.Open()

    End Sub

    Private Sub btnGo_Click(sender As Object, e As EventArgs) Handles btnGo.Click
        Try
            MyCon()

           ' Validation 
           'If textboxFrom.Text.Trim() = "" Or textboxDateTo.Text.Trim() = "" Then
           '     MsgBox("You must fill all required data.", MsgBoxStyle.Exclamation)
           '     Exit Sub
           'End If

            Dim requiredComboBoxes As ComboBox() = {
                comboboxChapel,
                comboxEntry,
                comboxTranstype
            }

            For Each cb As ComboBox In requiredComboBoxes
                If cb.SelectedIndex = -1 Then
                    MsgBox("You must fill all required data.", MsgBoxStyle.Exclamation)
                    cb.Focus()
                    Exit Sub
                End If
            Next



            Dim chapelText As String = comboboxChapel.Text.Trim
            Dim transText As String = comboxTranstype.Text.Trim
            Dim entryText As String = comboxEntry.Text.Trim

            Dim chapID As String = If(chapelText = "All", "All", chapelText.Substring(0, 2))
            Dim transID As String = If(transText = "All", "All", transText.Substring(0, 2))
            Dim entryID As String = entryText

            Dim transDate1 As String = dtpFrom.Value.ToString("MM/dd/yyyy")
            Dim transDate2 As String = dtpTo.Value.ToString("MM/dd/yyyy")
            'Dim transDate1 As String = textboxFrom.Text
            'Dim transDate2 As String = textboxDateTo.Text

            Dim sql As String = "SELECT Trans_ID AS [Transaction ID], Chapel_ID AS [Chapel], Trans_Type AS [Transaction Type], Entry, Trans_Date AS [Transaction Date], Trans_Time AS [Time], Persons_Name AS [Name], Ref_Title AS [Reference], Amount, Receipt_Num AS [Receipt No], Request_Status AS [Request Status] FROM Transaction_Table "
            Dim where As String = "WHERE (CDate(Trans_Date) >= #" & transDate1 & "#) AND (CDate(Trans_Date) <= #" & transDate2 & "#) "

            If chapID <> "All" Then
                where &= "AND Chapel_ID = '" & chapID & "' "
            End If


            If entryID <> "All" Then
                where &= "AND Entry = '" & entryID & "' "
            End If


            If transID <> "All" Then
                where &= "AND Trans_Type = '" & transID & "' "
            End If

            where &= "ORDER BY Trans_Date ASC"

            dbda = New OleDbDataAdapter(sql & where, dbcon)
            Dim dt As New DataTable
            dbda.Fill(dt)

            dtForExport = dt

            ComputeFinancialTotals(dt)

            gvTransData.DataSource = dt

            If dt.Rows.Count > 0 Then
                btnPdf.Visible = True
                btnExcel.Visible = True
            Else
                btnPdf.Visible = False  
                btnExcel.Visible = False
            End If

            ' Audit Log
            SaveAuditLog(Uname.ToLower(), "Generate", "Report Generation", chapID & "|" & entryID & "|" & transID & "|" & transDate1 & "|" & transDate2, "")

        Catch ex As Exception
            MsgBox("Error during Viewing: " & ex.Message, MsgBoxStyle.Critical)
        Finally
            If dbcon IsNot Nothing AndAlso dbcon.State = ConnectionState.Open Then
                dbcon.Close()
            End If
        End Try
    End Sub


    ' a function for classifying transaction type in order 
    'Classify transaction codes into IN, OUT, FOR
    Private Function GetEntryByTransType(code As String) As String

        code = code.Trim().ToUpper()

        'Inflow codes
        Dim inflowCodes As String() = {"DN", "MC", "S2", "SI", "SP", "VR"}

        'Outflow codes
        Dim outflowCodes As String() = {"SU", "SE", "ST", "UB"}

        'Forwarding codes
        Dim forwardCodes As String() = {"AF", "VA", "PS"}

        'Check group
        If inflowCodes.Contains(code) Then
            Return "IN"
        ElseIf outflowCodes.Contains(code) Then
                Return "OUT"
            ElseIf forwardCodes.Contains(code) Then
                Return "FOR"
            End If

            Return ""   'Unknown type
    End Function


    'This class is for computation of totals
   Private Sub ComputeFinancialTotals(dt As DataTable)

        Try
            ' Chapel fund = ALL inflows (lifetime)
            Dim chapelFund As Decimal = GetChapelFund(comboboxChapel.Text.Trim)

            Dim totalInflow As Decimal = 0D
            Dim totalOutflow As Decimal = 0D
            Dim totalForwarding As Decimal = 0D

            ' Extract selected transaction type code
            Dim selectedType As String = comboxTranstype.Text.Trim()
            Dim selectedCode As String =
                If(selectedType = "All", "All", selectedType.Substring(0, 2))

            For Each row As DataRow In dt.Rows

                Dim code As String = row("Transaction Type").ToString().Trim().Substring(0, 2)
                Dim amount As Decimal = Val(row("Amount"))

                ' Get entry classification
                Dim entryType As String = GetEntryByTransType(code)

                ' Get request status (safe read)
                Dim requestStatus As String = ""
                If dt.Columns.Contains("Request Status") AndAlso Not IsDBNull(row("Request Status")) Then
                    requestStatus = row("Request Status").ToString().Trim().ToUpper()
                End If


                ' Filter: Transaction Type

                If selectedCode <> "All" AndAlso code <> selectedCode Then
                    Continue For
                End If


                ' Filtering of status denied
                If (entryType = "OUT" OrElse entryType = "FOR") AndAlso requestStatus = "DENIED" Then
                    Continue For
                End If
                ' Determine category (IN/OUT/FOR)
                Select Case entryType
                    Case "IN" : totalInflow += amount
                    Case "OUT" : totalOutflow += amount
                    Case "FOR" : totalForwarding += amount
                End Select
            Next


            '   Display logic based on the comboboxEntryType

            Dim selectedEntry As String = comboxEntry.Text.Trim().ToUpper()

            Dim selectedTransType As String = comboxTranstype.Text.Trim()
            Dim typeCode As String =
                If(selectedTransType = "All", "All", selectedTransType.Substring(0, 2))


            'CASE 1: ENTRY FILTER ONLY (IN / OUT / FOR) 
            If selectedEntry = "IN" Then

                lblTotal.Text =
                    "Inflow Only | Total Inflow: ₱" & totalInflow.ToString("N2")
                Exit Sub

            ElseIf selectedEntry = "OUT" Then

                lblTotal.Text = "Outflow Only | Total Outflow: ₱" & totalOutflow.ToString("N2")
                Exit Sub

            ElseIf selectedEntry = "FOR" Then

                lblTotal.Text = "Forwardings Only | Total Forwardings: ₱" & totalForwarding.ToString("N2")
                Exit Sub

            End If



            'CASE 2: TRANSACTION TYPE FILTER (MC / SP / AF / VA / etc.) 

            If typeCode <> "All" Then

                lblTotal.Text = "Filtered Type (" & typeCode & ") | Total Amount: ₱" & (totalInflow + totalOutflow + totalForwarding).ToString("N2")
                Exit Sub

            End If



            'CASE 3: FULL SUMMARY 

            Dim finalAmount As Decimal = totalInflow - (totalOutflow + totalForwarding)
            'Dim finalAmount As Decimal = chapelFund - (totalOutflow + totalForwarding)
            Dim adjustedFund As Decimal = chapelFund - totalInflow

            lblTotal.Text =
                "   Inflow: ₱" & totalInflow.ToString("N2") &
                "   |   Outflow: ₱" & totalOutflow.ToString("N2") &
                "   |   Forwardings: ₱" & totalForwarding.ToString("N2")
                '"Chapel Fund: ₱" & adjustedFund.ToString("N2") &
                '"   |   Inflow: ₱" & totalInflow.ToString("N2") &
                '"   |   Outflow: ₱" & totalOutflow.ToString("N2") &
                '"   |   Forwardings: ₱" & totalForwarding.ToString("N2")

            lblTotal2.Text = "Total Amount: ₱" & finalAmount.ToString("N2")

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            lblTotal.Text = "No financial data available."
        End Try

    End Sub


   Private Function GetChapelFund(chapelName As String) As Decimal
        Dim totalInflow As Decimal = 0D

        Try
            Dim chapelID As String = If(chapelName = "All", "All", chapelName.Substring(0, 2))

            Dim query As String = "SELECT SUM(Amount) FROM Transaction_Table WHERE Entry = 'IN'"

            If chapelID <> "All" Then
                query &= " AND Chapel_ID = @chapelID"
            End If

            MyCon()

            Using cmd As New OleDbCommand(query, dbcon)
                If chapelID <> "All" Then
                    cmd.Parameters.AddWithValue("@chapelID", chapelID)
                End If

                Dim result = cmd.ExecuteScalar()

                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    totalInflow = Convert.ToDecimal(result)
                End If
            End Using

        Catch ex As Exception
            MsgBox("Error retrieving Chapel Fund: " & ex.Message)
        Finally
            If dbcon IsNot Nothing AndAlso dbcon.State = ConnectionState.Open Then dbcon.Close()
        End Try

        Return Math.Max(totalInflow, 0D)
    End Function

    Private Sub ExportReportPdf()

        Try

            Dim isLineFeed As Boolean = False

            ' Checker for there is data filled the gridview

            If gvTransData.Rows.Count = 0 Then
                MsgBox("No data to print!", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            Dim html As New System.Text.StringBuilder()

            ' Dynamic title header based on comboboxChapel

            Dim chapelTitle As String = ""

            If comboboxChapel.Text = "All" Or comboboxChapel.Text.Trim = "" Then
                chapelTitle = "Buen Pastor Parish Chapel Financial Report - All Chapels"
            Else
                chapelTitle = "Buen Pastor Parish - " & comboboxChapel.Text & " Financial Report"
            End If


            ' Date range lines

            Dim d1 As String = textboxFrom.Text
            Dim d2 As String = textboxDateTo.Text

            Dim dateRangeLine As String = "All data is secured and generated from " & d1 & " to " & d2 & "."
            Dim generateByUser As String = "This report is generated by " & Uname.ToUpper
            Dim documentedLine As String = "Documented on: " & Date.Now.ToString("MMMM dd, yyyy hh:mm tt")
            Dim footerLine As String = "<table style='width:100%; border-top:1px solid #ccc; padding-top:5px; padding-bottom:2px; margin-top:10px;'>"
            footerLine &= "<tr>"
            footerLine &= "<td style='text-align:left; font-size: 10px;'>" & documentedLine & "</td>"
            footerLine &= "<td style='text-align:right; font-size: 10px;'>Page <span class='page'></span> of <span class='topage'></span></td>"
            footerLine &= "</tr>"
            footerLine &= "</table>"

            ' <div style='text-align:center; border-top: 1px solid #ccc; padding-top: 5px; font-size: 10px;'></div>

            ' start of html document
            html.Append("<html><head><meta charset='utf-8'>")
            html.Append("<title>" & chapelTitle & "</title>")


            ' CSS Style Script
            html.Append("<style>")
            html.Append("body{font-family:Arial;margin:20px;}")
            html.Append(".title{text-align:center;font-size:22px;font-weight:bold;margin-top:10px;}")
            html.Append(".sub{text-align:center;font-size:13px;margin-bottom:5px;}")
            html.Append(".section{margin-top:20px;}")
            html.Append("table{width:100%;border-collapse:collapse;margin-top:10px;}")
            html.Append("th,td{border:1px solid #333;padding:6px;font-size:12px;}")
            html.Append("th{background:#eee;font-weight:bold;}")
            html.Append(".summary{text-align:right;font-weight:bold;margin-top:10px;}")
            html.Append(".toolbar{width:100%;text-align:right;margin-bottom:15px;}")
            html.Append(".toolbar button{background:#2b5db9;color:white;border:none;padding:8px 14px;margin-left:5px;border-radius:5px;cursor:pointer;font-size:12px;}")
            html.Append(".toolbar button:hover{background:#1d4a99;}")

            html.Append("@media print{ .toolbar{display:none!important;} button{display:none!important;} }")

            html.Append("</style>")

            html.Append("</head><body>")


            ' TITLE AND DATE RANGE  

            html.Append("<div><br></div>")
            html.Append("<div class='title'>" & chapelTitle & "</div>")
            html.Append("<div class='sub'>" & dateRangeLine & "</div>")
            html.Append("<div class='sub'>" & generateByUser & "</div>")


            'copy of gvTransData
            Dim dt As DataTable = CType(gvTransData.DataSource, DataTable).Copy()


            ' array of list of tables rows and colummn

            Dim inflowList As New List(Of DataRow)
            Dim outflowList As New List(Of DataRow)
            Dim forwardList As New List(Of DataRow)

            Dim inflowTotal As Decimal = 0
            Dim outflowTotal As Decimal = 0
            Dim forwardTotal As Decimal = 0

            ' classification of type of entry
            For Each r As DataRow In dt.Rows

                Dim entryType As String = r("Entry").ToString().Trim().ToUpper()
                Dim amount As Decimal = Val(r("Amount").ToString())

                ' Read Request Status safely
                Dim requestStatus As String = ""
                If dt.Columns.Contains("Request Status") AndAlso Not IsDBNull(r("Request Status")) Then
                    requestStatus = r("Request Status").ToString().Trim().ToUpper()
                End If

                'Skip DENIED Outflow & Forwardings
                If (entryType = "OUT" OrElse entryType = "FOR") AndAlso requestStatus = "DENIED" Then
                    Continue For
                End If

                ' Classification
                Select Case entryType
                    Case "IN"
                        inflowList.Add(r)
                        inflowTotal += amount

                    Case "OUT"
                        outflowList.Add(r)
                        outflowTotal += amount

                    Case "FOR"
                        forwardList.Add(r)
                        forwardTotal += amount
                End Select

            Next


            ' column header

            Dim colList As String() = {
                "Transaction Date",
                "Time",
                "Chapel",
                "Transaction Type",
                "Name",
                "Reference",
                "Amount",
                "Receipt No",
                "Request Status"
            }

            Dim createSection As Action(Of String, List(Of DataRow), Decimal) =
                Sub(title As String, rows As List(Of DataRow), ttotal As Decimal)

                    If isLineFeed Then
                        html.Append("<div style='page-break-after: always;'></div><br><br><br><br>")
                    Else
                        html.Append("<br><br>")
                    End If
                    html.Append("<div class='section'><h3>" & title & "</h3>")
                    html.Append("Total Record: " & rows.Count & "<br>")
                    html.Append("<table><tr>")

                    For Each col As String In colList
                        html.Append("<th style='font-size:14px;'>" & col & "</th>")
                    Next

                    html.Append("</tr>")

                    For Each r As DataRow In rows
                        html.Append("<tr>")
                        For Each col As String In colList

                            Dim val As String = ""
                            If r.Table.Columns.Contains(col) AndAlso Not IsDBNull(r(col)) Then
                                val = r(col).ToString()
                            End If

                            If col = "Amount" Then
                                Dim amountVal As Decimal = 0
                                Decimal.TryParse(val, amountVal)
                                html.Append("<td style='font-size:14px; text-align:right;'>₱" & amountVal.ToString("N2") & "</td>")
                            Else
                                html.Append("<td style='font-size:14px;'>" & val & "</td>")
                            End If

                        Next
                        html.Append("</tr>")
                    Next

                    html.Append("</table>")
                    html.Append("<div class='summary'>Total " & title & ": ₱" & ttotal.ToString("N2") & "</div>")
                    html.Append("</div>")

                    isLineFeed = True
                End Sub


            ' build of sections

         
            Select Case comboxEntry.Text

                Case "IN"
                    createSection("INFLOW (Received)", inflowList, inflowTotal)

                Case "OUT"
                    createSection("OUTFLOW (Expenses)", outflowList, outflowTotal)

                Case "FOR"
                    createSection("FORWARDINGS", forwardList, forwardTotal)

                Case Else
                    ' ALL or empty
                    createSection("INFLOW (Received)", inflowList, inflowTotal)
                    createSection("OUTFLOW (Expenses)", outflowList, outflowTotal)
                    createSection("FORWARDINGS", forwardList, forwardTotal)

            End Select



            ' Financial report Summary

            Dim chapelFund As Decimal = GetChapelFund(comboboxChapel.Text.Trim)
            Dim adjustedFund As Decimal = chapelFund - inflowTotal
            Dim finalAmount As Decimal = inflowTotal - (outflowTotal + forwardTotal)
            'Dim finalAmount As Decimal = chapelFund - (outflowTotal + forwardTotal)

            html.Append("<div style='page-break-after: always;'></div><br><br><br><br>")
            html.Append("<div class='section summary-card'>")
            html.Append("<h3>FINANCIAL SUMMARY</h3>")
            html.Append("<table class='summary-table'>")

            ' Chapel Fund (LIFETIME INFLOW)
            'html.Append("<tr>")
            'html.Append("<td class='label'>Remaining Chapel Fund:</td>")
            'html.Append("<td class='value'>₱" & adjustedFund.ToString("N2") & "</td>")
            'html.Append("</tr>")

            ' Inflow (DATE RANGE)
            html.Append("<tr>")
            html.Append("<td class='label'>Total Inflow:</td>")
            html.Append("<td class='value'>₱" & inflowTotal.ToString("N2") & "</td>")
            html.Append("</tr>")

            ' Outflow (DATE RANGE)
            html.Append("<tr>")
            html.Append("<td class='label'>Total Outflow:</td>")
            html.Append("<td class='value'>₱" & outflowTotal.ToString("N2") & "</td>")
            html.Append("</tr>")

            ' Forwardings (DATE RANGE)
            html.Append("<tr>")
            html.Append("<td class='label'>Total Forwardings:</td>")
            html.Append("<td class='value'>₱" & forwardTotal.ToString("N2") & "</td>")
            html.Append("</tr>")

            ' Final Computed Fund
            html.Append("<tr class='final-row'>")
            html.Append("<td class='label final-label'>Total Amount:</td>")
            html.Append("<td class='value final-value'>₱" & finalAmount.ToString("N2") & "</td>")
            html.Append("</tr>")

            html.Append("</table></div>")

            'end of body and html script 
            html.Append("</body></html>")

            Dim exportFilename As String = "Financial_Report_" & Date.Now.ToString("yyyyMMddHHmmss")

            Using dialog As SaveFileDialog = New SaveFileDialog() With { .Filter = "PDF File|*.pdf" }
                dialog.FileName = "Financial_Report_" & Date.Now.ToString("yyyyMMddHHmmss")
                If dialog.ShowDialog() = DialogResult.OK Then
                    Try
                        Dim htmlToPdf As HtmlToPdfConverter = New HtmlToPdfConverter()
                        htmlToPdf.Orientation = PageOrientation.Landscape
                        htmlToPdf.PageFooterHtml = footerLine
                        htmlToPdf.GeneratePdf(html.ToString(), Nothing, dialog.FileName)
                        Dim margins As New PageMargins()
                        margins.Top = 10
                        margins.Right = 10
                        margins.Bottom = 50
                        margins.Left = 10
                        htmlToPdf.Margins = margins
                        MessageBox.Show("Financial report has been exported to " & dialog.FileName & ".", "Export to PDF", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Catch ex As Exception
                        MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    End Try
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End Try

    End Sub

    Private Sub ExportReportXls()

        Using dialog As SaveFileDialog = New SaveFileDialog() With { .Filter = "Excel Workbook|*.xlsx" }
            dialog.FileName = "Financial_Report_" & Date.Now.ToString("yyyyMMddHHmmss")
            If dialog.ShowDialog() = DialogResult.OK Then
                Try
                    Using workbook As XLWorkbook = New XLWorkbook
                        workbook.Worksheets.Add(dtForExport, "Report")
                        workbook.SaveAs(dialog.FileName)
                    End Using
                    MessageBox.Show("Financial report has been exported to " & dialog.FileName & ".", "Export to XLS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As Exception
                    MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End Try
            End If
        End Using

    End Sub

    Private Sub Close_btn_Click(sender As Object, e As EventArgs) Handles Close_btn.Click
        
        Me.Close()

    End Sub

    Private Sub btnPdf_Click(sender As Object, e As EventArgs) Handles btnPdf.Click

        ExportReportPdf()

    End Sub

    Private Sub btnExcel_Click(sender As Object, e As EventArgs) Handles btnExcel.Click

        ExportReportXls()

    End Sub

    Private Sub SaveAuditLog(auditUser As String, auditDml As String, auditModule As String, auditNewValue As String, auditOldValue As string)

        Dim sqlInsert As String = "INSERT INTO tblAuditLogs (AuditId, AuditDate, AuditUser, AuditDml, AuditModule, AuditNewValue, AuditOldValue) "
        Dim sqlInsertValues As String = "VALUES ('" & Guid.NewGuid().ToString() & "', '" & Date.Now.ToString() & "', '" & auditUser & "', '" & auditDml & "', '" & auditModule & "', '" & auditNewValue & "', '" & auditOldValue & "') "

        MyCon()

        dbcom = New OleDbCommand(SqlInsert & sqlInsertValues, dbcon)
        dbcom.ExecuteNonQuery()

        If dbcon IsNot Nothing AndAlso dbcon.State = ConnectionState.Open Then
            dbcon.Close()
        End If

    End Sub

End Class