Imports System.Drawing
Imports System.Windows.Forms

Partial Class MainForm
    Private components As System.ComponentModel.IContainer
    Friend WithEvents toolbar As FlowLayoutPanel
    Friend WithEvents ip As TextBox
    Friend WithEvents username As TextBox
    Friend WithEvents password As TextBox
    Friend WithEvents connectButton As Button
    Friend WithEvents stopButton As Button
    Friend WithEvents cameraButton As Button
    Friend WithEvents contours As CheckBox
    Friend WithEvents status As Label
    Friend WithEvents video As PictureBox
    Friend WithEvents ipLabel As Label
    Friend WithEvents userLabel As Label
    Friend WithEvents passwordLabel As Label
    <System.Diagnostics.DebuggerStepThrough>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.toolbar = New FlowLayoutPanel()
        Me.ip = New TextBox()
        Me.username = New TextBox()
        Me.password = New TextBox()
        Me.connectButton = New Button()
        Me.stopButton = New Button()
        Me.cameraButton = New Button()
        Me.contours = New CheckBox()
        Me.status = New Label()
        Me.video = New PictureBox()
        Me.ipLabel = New Label()
        Me.userLabel = New Label()
        Me.passwordLabel = New Label()
        Me.SuspendLayout()
        Me.toolbar.SuspendLayout()
        CType(Me.video, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.toolbar.Dock = DockStyle.Top
        Me.toolbar.AutoSize = True
        Me.toolbar.Padding = New Padding(8)
        Me.ip.Text = "169.254.0.223"
        Me.ip.Width = 125
        Me.username.Text = "admin"
        Me.username.Width = 90
        Me.password.UseSystemPasswordChar = True
        Me.password.Width = 110
        Me.connectButton.Text = "Подключить"
        Me.stopButton.Text = "Стоп"
        Me.stopButton.Enabled = False
        Me.cameraButton.Text = "Управление камерой"
        Me.contours.Text = "Контуры"
        Me.contours.Checked = True
        Me.status.Text = "Отключено"
        Me.video.Dock = DockStyle.Fill
        Me.video.BackColor = Color.Black
        Me.video.SizeMode = PictureBoxSizeMode.Zoom
        Me.ipLabel.Text = "IP"
        Me.userLabel.Text = "Логин"
        Me.passwordLabel.Text = "Пароль"
        Me.ipLabel.AutoSize = True
        Me.userLabel.AutoSize = True
        Me.passwordLabel.AutoSize = True
        Me.status.AutoSize = True
        Me.connectButton.AutoSize = True
        Me.stopButton.AutoSize = True
        Me.cameraButton.AutoSize = True
        Me.contours.AutoSize = True
        Me.toolbar.Controls.Add(Me.ipLabel)
        Me.toolbar.Controls.Add(Me.ip)
        Me.toolbar.Controls.Add(Me.userLabel)
        Me.toolbar.Controls.Add(Me.username)
        Me.toolbar.Controls.Add(Me.passwordLabel)
        Me.toolbar.Controls.Add(Me.password)
        Me.toolbar.Controls.Add(Me.connectButton)
        Me.toolbar.Controls.Add(Me.stopButton)
        Me.toolbar.Controls.Add(Me.cameraButton)
        Me.toolbar.Controls.Add(Me.contours)
        Me.toolbar.Controls.Add(Me.status)
        Me.ClientSize = New Size(1000, 650)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Name = "MainForm"
        Me.Text = "PipeVision"
        Me.Controls.Add(Me.video)
        Me.Controls.Add(Me.toolbar)
        CType(Me.video, System.ComponentModel.ISupportInitialize).EndInit()
        Me.toolbar.ResumeLayout(False)
        Me.toolbar.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub
End Class
