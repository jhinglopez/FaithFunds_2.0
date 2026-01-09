<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Home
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Home))
        Me.DATAENTRYToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.REPORTGENERATIONToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.USERMANAGEMENTToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AddUserToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EditUserToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DeleteUserToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.AuditLogsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RequestToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip3 = New System.Windows.Forms.MenuStrip()
        Me.SignOutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.ToolStripStatusLabel2 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.statusbarUserName = New System.Windows.Forms.ToolStripStatusLabel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.statusbarUserCopyrightVersion = New System.Windows.Forms.ToolStripStatusLabel()
        Me.MenuStrip3.SuspendLayout
        Me.StatusStrip1.SuspendLayout
        Me.Panel1.SuspendLayout
        CType(Me.PictureBox1,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'DATAENTRYToolStripMenuItem
        '
        Me.DATAENTRYToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI Semibold", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.DATAENTRYToolStripMenuItem.ForeColor = System.Drawing.Color.Black
        Me.DATAENTRYToolStripMenuItem.Image = Global.WindowsApplication1.My.Resources.Resources.data_input2
        Me.DATAENTRYToolStripMenuItem.Margin = New System.Windows.Forms.Padding(25, 0, 25, 0)
        Me.DATAENTRYToolStripMenuItem.Name = "DATAENTRYToolStripMenuItem"
        Me.DATAENTRYToolStripMenuItem.Size = New System.Drawing.Size(177, 36)
        Me.DATAENTRYToolStripMenuItem.Text = " Data Entry"
        '
        'REPORTGENERATIONToolStripMenuItem
        '
        Me.REPORTGENERATIONToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI Semibold", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.REPORTGENERATIONToolStripMenuItem.ForeColor = System.Drawing.Color.Black
        Me.REPORTGENERATIONToolStripMenuItem.Image = Global.WindowsApplication1.My.Resources.Resources.report2
        Me.REPORTGENERATIONToolStripMenuItem.Margin = New System.Windows.Forms.Padding(25, 0, 25, 0)
        Me.REPORTGENERATIONToolStripMenuItem.Name = "REPORTGENERATIONToolStripMenuItem"
        Me.REPORTGENERATIONToolStripMenuItem.Size = New System.Drawing.Size(264, 36)
        Me.REPORTGENERATIONToolStripMenuItem.Text = " Report Generation"
        '
        'USERMANAGEMENTToolStripMenuItem
        '
        Me.USERMANAGEMENTToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AddUserToolStripMenuItem, Me.EditUserToolStripMenuItem, Me.DeleteUserToolStripMenuItem, Me.ToolStripSeparator1, Me.AuditLogsToolStripMenuItem})
        Me.USERMANAGEMENTToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI Semibold", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.USERMANAGEMENTToolStripMenuItem.ForeColor = System.Drawing.Color.Black
        Me.USERMANAGEMENTToolStripMenuItem.Image = Global.WindowsApplication1.My.Resources.Resources.user_icon3
        Me.USERMANAGEMENTToolStripMenuItem.Margin = New System.Windows.Forms.Padding(25, 0, 25, 0)
        Me.USERMANAGEMENTToolStripMenuItem.Name = "USERMANAGEMENTToolStripMenuItem"
        Me.USERMANAGEMENTToolStripMenuItem.Size = New System.Drawing.Size(131, 36)
        Me.USERMANAGEMENTToolStripMenuItem.Text = "System"
        '
        'AddUserToolStripMenuItem
        '
        Me.AddUserToolStripMenuItem.Name = "AddUserToolStripMenuItem"
        Me.AddUserToolStripMenuItem.Size = New System.Drawing.Size(242, 40)
        Me.AddUserToolStripMenuItem.Text = "Add user"
        '
        'EditUserToolStripMenuItem
        '
        Me.EditUserToolStripMenuItem.Name = "EditUserToolStripMenuItem"
        Me.EditUserToolStripMenuItem.Size = New System.Drawing.Size(242, 40)
        Me.EditUserToolStripMenuItem.Text = "Edit user"
        '
        'DeleteUserToolStripMenuItem
        '
        Me.DeleteUserToolStripMenuItem.Name = "DeleteUserToolStripMenuItem"
        Me.DeleteUserToolStripMenuItem.Size = New System.Drawing.Size(242, 40)
        Me.DeleteUserToolStripMenuItem.Text = "Delete user"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(239, 6)
        '
        'AuditLogsToolStripMenuItem
        '
        Me.AuditLogsToolStripMenuItem.Name = "AuditLogsToolStripMenuItem"
        Me.AuditLogsToolStripMenuItem.Size = New System.Drawing.Size(242, 40)
        Me.AuditLogsToolStripMenuItem.Text = "Audit Logs"
        '
        'RequestToolStripMenuItem
        '
        Me.RequestToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.RequestToolStripMenuItem.ForeColor = System.Drawing.Color.Black
        Me.RequestToolStripMenuItem.Image = Global.WindowsApplication1.My.Resources.Resources.request_icon2
        Me.RequestToolStripMenuItem.Margin = New System.Windows.Forms.Padding(25, 0, 100, 0)
        Me.RequestToolStripMenuItem.Name = "RequestToolStripMenuItem"
        Me.RequestToolStripMenuItem.Size = New System.Drawing.Size(268, 36)
        Me.RequestToolStripMenuItem.Text = " Request Management"
        '
        'MenuStrip3
        '
        Me.MenuStrip3.BackColor = System.Drawing.Color.Transparent
        Me.MenuStrip3.BackgroundImage = Global.WindowsApplication1.My.Resources.Resources.pattern_menu
        Me.MenuStrip3.Font = New System.Drawing.Font("Segoe UI", 9!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.MenuStrip3.GripMargin = New System.Windows.Forms.Padding(2)
        Me.MenuStrip3.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.MenuStrip3.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DATAENTRYToolStripMenuItem, Me.REPORTGENERATIONToolStripMenuItem, Me.USERMANAGEMENTToolStripMenuItem, Me.RequestToolStripMenuItem, Me.SignOutToolStripMenuItem})
        Me.MenuStrip3.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip3.Name = "MenuStrip3"
        Me.MenuStrip3.Padding = New System.Windows.Forms.Padding(11, 25, 11, 25)
        Me.MenuStrip3.Size = New System.Drawing.Size(1264, 86)
        Me.MenuStrip3.Stretch = false
        Me.MenuStrip3.TabIndex = 5
        Me.MenuStrip3.Text = "MenuStrip3"
        '
        'SignOutToolStripMenuItem
        '
        Me.SignOutToolStripMenuItem.BackColor = System.Drawing.Color.Transparent
        Me.SignOutToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.SignOutToolStripMenuItem.Name = "SignOutToolStripMenuItem"
        Me.SignOutToolStripMenuItem.Size = New System.Drawing.Size(112, 36)
        Me.SignOutToolStripMenuItem.Text = "Sign Out"
        '
        'StatusStrip1
        '
        Me.StatusStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripStatusLabel2, Me.statusbarUserName, Me.statusbarUserCopyrightVersion})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 564)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1264, 47)
        Me.StatusStrip1.TabIndex = 18
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'ToolStripStatusLabel2
        '
        Me.ToolStripStatusLabel2.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner
        Me.ToolStripStatusLabel2.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.ToolStripStatusLabel2.Name = "ToolStripStatusLabel2"
        Me.ToolStripStatusLabel2.Padding = New System.Windows.Forms.Padding(5, 5, 0, 5)
        Me.ToolStripStatusLabel2.Size = New System.Drawing.Size(156, 40)
        Me.ToolStripStatusLabel2.Text = "Logged User:"
        Me.ToolStripStatusLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'statusbarUserName
        '
        Me.statusbarUserName.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner
        Me.statusbarUserName.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.statusbarUserName.Name = "statusbarUserName"
        Me.statusbarUserName.Padding = New System.Windows.Forms.Padding(2, 5, 50, 5)
        Me.statusbarUserName.Size = New System.Drawing.Size(119, 40)
        Me.statusbarUserName.Text = "USER"
        Me.statusbarUserName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.Transparent
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Location = New System.Drawing.Point(134, 94)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1002, 468)
        Me.Panel1.TabIndex = 27
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.Image = Global.WindowsApplication1.My.Resources.Resources.BuenPator_Green_Colorway_homeMax
        Me.PictureBox1.Location = New System.Drawing.Point(3, 2)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(385, 461)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 30
        Me.PictureBox1.TabStop = false
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Font = New System.Drawing.Font("Verdana", 28!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label1.Location = New System.Drawing.Point(417, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(279, 67)
        Me.Label1.TabIndex = 29
        Me.Label1.Text = "Welcome"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Century Gothic", 80!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(209,Byte),Integer), CType(CType(0,Byte),Integer))
        Me.Label2.Location = New System.Drawing.Point(415, 90)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(662, 386)
        Me.Label2.TabIndex = 28
        Me.Label2.Text = "Faith"&Global.Microsoft.VisualBasic.ChrW(13)&Global.Microsoft.VisualBasic.ChrW(10)&"   Funds"
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Verdana", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label3.Location = New System.Drawing.Point(422, 384)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(552, 63)
        Me.Label3.TabIndex = 27
        Me.Label3.Text = "Empowering faith through trust and care, Committed to support the Church’s missio"& _ 
    "n and strengthening our community with purpose."
        '
        'statusbarUserCopyrightVersion
        '
        Me.statusbarUserCopyrightVersion.Name = "statusbarUserCopyrightVersion"
        Me.statusbarUserCopyrightVersion.Padding = New System.Windows.Forms.Padding(5)
        Me.statusbarUserCopyrightVersion.Size = New System.Drawing.Size(928, 40)
        Me.statusbarUserCopyrightVersion.Spring = true
        Me.statusbarUserCopyrightVersion.Text = "Copyright 2026 - Build 1.0.0"
        Me.statusbarUserCopyrightVersion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Home
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.BackgroundImage = Global.WindowsApplication1.My.Resources.Resources.pattern
        Me.ClientSize = New System.Drawing.Size(1264, 611)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.MenuStrip3)
        Me.Controls.Add(Me.Panel1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MinimumSize = New System.Drawing.Size(1278, 650)
        Me.Name = "Home"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Faith Funds"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.MenuStrip3.ResumeLayout(false)
        Me.MenuStrip3.PerformLayout
        Me.StatusStrip1.ResumeLayout(false)
        Me.StatusStrip1.PerformLayout
        Me.Panel1.ResumeLayout(false)
        Me.Panel1.PerformLayout
        CType(Me.PictureBox1,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub
    Friend WithEvents DATAENTRYToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents REPORTGENERATIONToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents USERMANAGEMENTToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents AddUserToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents EditUserToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DeleteUserToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents RequestToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents MenuStrip3 As System.Windows.Forms.MenuStrip
    Friend WithEvents SignOutToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents ToolStripStatusLabel2 As ToolStripStatusLabel
    Friend WithEvents statusbarUserName As ToolStripStatusLabel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents AuditLogsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents statusbarUserCopyrightVersion As ToolStripStatusLabel
End Class
