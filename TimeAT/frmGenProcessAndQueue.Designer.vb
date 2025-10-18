<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmGenProcessAndQueue
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.btnStart = New DevExpress.XtraEditors.SimpleButton()
        Me.btnStop = New DevExpress.XtraEditors.SimpleButton()
        Me.XtraTabControl1 = New DevExpress.XtraTab.XtraTabControl()
        Me.XtraTabPage1 = New DevExpress.XtraTab.XtraTabPage()
        Me.memLogs = New DevExpress.XtraEditors.MemoEdit()
        Me.btnExit = New DevExpress.XtraEditors.SimpleButton()
        Me.btnClearLogs = New DevExpress.XtraEditors.SimpleButton()
        Me.btnTestLogs = New DevExpress.XtraEditors.SimpleButton()
        Me.pnlButton = New System.Windows.Forms.Panel()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.XtraTabPage1.SuspendLayout()
        CType(Me.memLogs.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlButton.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnStart
        '
        Me.btnStart.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnStart.Appearance.Options.UseFont = True
        Me.btnStart.Location = New System.Drawing.Point(3, 12)
        Me.btnStart.Name = "btnStart"
        Me.btnStart.Size = New System.Drawing.Size(150, 58)
        Me.btnStart.TabIndex = 1
        Me.btnStart.Text = "Start"
        '
        'btnStop
        '
        Me.btnStop.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnStop.Appearance.Options.UseFont = True
        Me.btnStop.Enabled = False
        Me.btnStop.Location = New System.Drawing.Point(159, 12)
        Me.btnStop.Name = "btnStop"
        Me.btnStop.Size = New System.Drawing.Size(161, 58)
        Me.btnStop.TabIndex = 1
        Me.btnStop.Text = "Stop"
        '
        'XtraTabControl1
        '
        Me.XtraTabControl1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.XtraTabControl1.Location = New System.Drawing.Point(12, 83)
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.XtraTabPage1
        Me.XtraTabControl1.Size = New System.Drawing.Size(1146, 399)
        Me.XtraTabControl1.TabIndex = 19
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.XtraTabPage1})
        '
        'XtraTabPage1
        '
        Me.XtraTabPage1.Controls.Add(Me.memLogs)
        Me.XtraTabPage1.Name = "XtraTabPage1"
        Me.XtraTabPage1.Size = New System.Drawing.Size(1144, 374)
        Me.XtraTabPage1.Text = "Logs"
        '
        'memLogs
        '
        Me.memLogs.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.memLogs.Location = New System.Drawing.Point(3, 3)
        Me.memLogs.Name = "memLogs"
        Me.memLogs.Properties.ReadOnly = True
        Me.memLogs.Size = New System.Drawing.Size(1138, 368)
        Me.memLogs.TabIndex = 0
        '
        'btnExit
        '
        Me.btnExit.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnExit.Appearance.Options.UseFont = True
        Me.btnExit.Location = New System.Drawing.Point(452, 12)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(132, 58)
        Me.btnExit.TabIndex = 1
        Me.btnExit.Text = "Close"
        '
        'btnClearLogs
        '
        Me.btnClearLogs.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnClearLogs.Appearance.Options.UseFont = True
        Me.btnClearLogs.Location = New System.Drawing.Point(326, 12)
        Me.btnClearLogs.Name = "btnClearLogs"
        Me.btnClearLogs.Size = New System.Drawing.Size(120, 58)
        Me.btnClearLogs.TabIndex = 1
        Me.btnClearLogs.Text = "Clear (Logs)"
        '
        'btnTestLogs
        '
        Me.btnTestLogs.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.btnTestLogs.Appearance.Options.UseFont = True
        Me.btnTestLogs.Location = New System.Drawing.Point(831, 12)
        Me.btnTestLogs.Name = "btnTestLogs"
        Me.btnTestLogs.Size = New System.Drawing.Size(70, 58)
        Me.btnTestLogs.TabIndex = 21
        Me.btnTestLogs.Text = "setLog"
        Me.btnTestLogs.Visible = False
        '
        'pnlButton
        '
        Me.pnlButton.Controls.Add(Me.btnStop)
        Me.pnlButton.Controls.Add(Me.btnExit)
        Me.pnlButton.Controls.Add(Me.btnClearLogs)
        Me.pnlButton.Controls.Add(Me.btnStart)
        Me.pnlButton.Location = New System.Drawing.Point(9, 0)
        Me.pnlButton.Name = "pnlButton"
        Me.pnlButton.Size = New System.Drawing.Size(744, 77)
        Me.pnlButton.TabIndex = 40
        '
        'frmGenProcessAndQueue
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1170, 494)
        Me.Controls.Add(Me.pnlButton)
        Me.Controls.Add(Me.btnTestLogs)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Name = "frmGenProcessAndQueue"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Auto Process RFID"
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.XtraTabPage1.ResumeLayout(False)
        CType(Me.memLogs.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlButton.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnStart As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnStop As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents XtraTabControl1 As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents XtraTabPage1 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents btnExit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnClearLogs As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents memLogs As DevExpress.XtraEditors.MemoEdit
    Friend WithEvents btnTestLogs As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents pnlButton As Panel
End Class
