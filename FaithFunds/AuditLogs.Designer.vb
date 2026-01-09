<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AuditLogs
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Close_btn = New System.Windows.Forms.PictureBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.textboxDateTo = New System.Windows.Forms.TextBox()
        Me.textboxFrom = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtFilter = New System.Windows.Forms.TextBox()
        Me.btnGo = New System.Windows.Forms.Button()
        Me.gvTransData = New System.Windows.Forms.DataGridView()
        Me.dtpTo = New System.Windows.Forms.DateTimePicker()
        Me.dtpFrom = New System.Windows.Forms.DateTimePicker()
        CType(Me.Close_btn,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.gvTransData,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'Label6
        '
        Me.Label6.AutoSize = true
        Me.Label6.BackColor = System.Drawing.Color.FromArgb(CType(CType(115,Byte),Integer), CType(CType(145,Byte),Integer), CType(CType(64,Byte),Integer))
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(205,Byte),Integer), CType(CType(0,Byte),Integer))
        Me.Label6.Location = New System.Drawing.Point(34, 32)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(211, 45)
        Me.Label6.TabIndex = 154
        Me.Label6.Text = "AUDIT LOGS"
        '
        'Close_btn
        '
        Me.Close_btn.BackColor = System.Drawing.Color.Transparent
        Me.Close_btn.Image = Global.WindowsApplication1.My.Resources.Resources.remove
        Me.Close_btn.Location = New System.Drawing.Point(1472, 13)
        Me.Close_btn.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Close_btn.Name = "Close_btn"
        Me.Close_btn.Size = New System.Drawing.Size(32, 32)
        Me.Close_btn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.Close_btn.TabIndex = 155
        Me.Close_btn.TabStop = false
        Me.Close_btn.Visible = false
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(242, 116)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(183, 25)
        Me.Label3.TabIndex = 159
        Me.Label3.Text = "Date to: MM/DD/YY"
        '
        'textboxDateTo
        '
        Me.textboxDateTo.Font = New System.Drawing.Font("Segoe UI", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.textboxDateTo.Location = New System.Drawing.Point(246, 140)
        Me.textboxDateTo.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.textboxDateTo.Name = "textboxDateTo"
        Me.textboxDateTo.Size = New System.Drawing.Size(190, 39)
        Me.textboxDateTo.TabIndex = 158
        Me.textboxDateTo.Visible = false
        '
        'textboxFrom
        '
        Me.textboxFrom.Font = New System.Drawing.Font("Segoe UI", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.textboxFrom.Location = New System.Drawing.Point(32, 140)
        Me.textboxFrom.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.textboxFrom.Name = "textboxFrom"
        Me.textboxFrom.Size = New System.Drawing.Size(190, 39)
        Me.textboxFrom.TabIndex = 157
        Me.textboxFrom.Visible = false
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(27, 116)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(206, 25)
        Me.Label4.TabIndex = 156
        Me.Label4.Text = "Date from: MM/DD/YY"
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(451, 116)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(61, 25)
        Me.Label1.TabIndex = 161
        Me.Label1.Text = "Filter:"
        '
        'txtFilter
        '
        Me.txtFilter.Font = New System.Drawing.Font("Segoe UI", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.txtFilter.Location = New System.Drawing.Point(455, 140)
        Me.txtFilter.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtFilter.Name = "txtFilter"
        Me.txtFilter.Size = New System.Drawing.Size(739, 39)
        Me.txtFilter.TabIndex = 160
        '
        'btnGo
        '
        Me.btnGo.BackColor = System.Drawing.Color.FromArgb(CType(CType(58,Byte),Integer), CType(CType(73,Byte),Integer), CType(CType(32,Byte),Integer))
        Me.btnGo.Font = New System.Drawing.Font("Segoe UI", 14!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.btnGo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(209,Byte),Integer), CType(CType(0,Byte),Integer))
        Me.btnGo.Location = New System.Drawing.Point(1239, 123)
        Me.btnGo.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnGo.Name = "btnGo"
        Me.btnGo.Size = New System.Drawing.Size(246, 77)
        Me.btnGo.TabIndex = 162
        Me.btnGo.Text = "Generate"
        Me.btnGo.UseVisualStyleBackColor = false
        '
        'gvTransData
        '
        Me.gvTransData.AllowUserToAddRows = false
        Me.gvTransData.AllowUserToDeleteRows = false
        Me.gvTransData.AllowUserToResizeRows = false
        Me.gvTransData.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.gvTransData.BackgroundColor = System.Drawing.Color.White
        Me.gvTransData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gvTransData.Location = New System.Drawing.Point(32, 232)
        Me.gvTransData.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gvTransData.Name = "gvTransData"
        Me.gvTransData.ReadOnly = true
        Me.gvTransData.RowHeadersWidth = 62
        Me.gvTransData.RowTemplate.Height = 24
        Me.gvTransData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.gvTransData.Size = New System.Drawing.Size(1453, 431)
        Me.gvTransData.TabIndex = 163
        '
        'dtpTo
        '
        Me.dtpTo.CustomFormat = "MM/dd/yyyy"
        Me.dtpTo.Font = New System.Drawing.Font("Segoe UI", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpTo.Location = New System.Drawing.Point(247, 142)
        Me.dtpTo.Name = "dtpTo"
        Me.dtpTo.Size = New System.Drawing.Size(190, 39)
        Me.dtpTo.TabIndex = 165
        '
        'dtpFrom
        '
        Me.dtpFrom.CustomFormat = "MM/dd/yyyy"
        Me.dtpFrom.Font = New System.Drawing.Font("Segoe UI", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFrom.Location = New System.Drawing.Point(32, 141)
        Me.dtpFrom.Name = "dtpFrom"
        Me.dtpFrom.Size = New System.Drawing.Size(190, 39)
        Me.dtpFrom.TabIndex = 164
        '
        'AuditLogs
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9!, 20!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(58,Byte),Integer), CType(CType(73,Byte),Integer), CType(CType(32,Byte),Integer))
        Me.BackgroundImage = Global.WindowsApplication1.My.Resources.Resources.pattern
        Me.ClientSize = New System.Drawing.Size(1516, 693)
        Me.Controls.Add(Me.dtpTo)
        Me.Controls.Add(Me.dtpFrom)
        Me.Controls.Add(Me.gvTransData)
        Me.Controls.Add(Me.btnGo)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtFilter)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.textboxDateTo)
        Me.Controls.Add(Me.textboxFrom)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Close_btn)
        Me.Controls.Add(Me.Label6)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MinimizeBox = false
        Me.Name = "AuditLogs"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Audit Logs"
        CType(Me.Close_btn,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.gvTransData,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub

    Friend WithEvents Label6 As Label
    Friend WithEvents Close_btn As PictureBox
    Friend WithEvents Label3 As Label
    Friend WithEvents textboxDateTo As TextBox
    Friend WithEvents textboxFrom As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtFilter As TextBox
    Friend WithEvents btnGo As Button
    Friend WithEvents gvTransData As DataGridView
    Friend WithEvents dtpTo As DateTimePicker
    Friend WithEvents dtpFrom As DateTimePicker
End Class
