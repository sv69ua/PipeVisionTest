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
    Friend WithEvents contour1 As CheckBox
    Friend WithEvents contour2 As CheckBox
    Friend WithEvents status As Label
    Friend WithEvents video As PictureBox
    Friend WithEvents ipLabel As Label
    Friend WithEvents userLabel As Label
    Friend WithEvents passwordLabel As Label
    <System.Diagnostics.DebuggerStepThrough>
    Private Sub InitializeComponent()
        toolbar = New FlowLayoutPanel()
        ipLabel = New Label()
        ip = New TextBox()
        userLabel = New Label()
        username = New TextBox()
        passwordLabel = New Label()
        password = New TextBox()
        connectButton = New Button()
        stopButton = New Button()
        cameraButton = New Button()
        contour1 = New CheckBox()
        contour2 = New CheckBox()
        status = New Label()
        video = New PictureBox()
        toolbar.SuspendLayout()
        CType(video, System.ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' toolbar
        ' 
        toolbar.AutoSize = True
        toolbar.Controls.Add(ipLabel)
        toolbar.Controls.Add(ip)
        toolbar.Controls.Add(userLabel)
        toolbar.Controls.Add(username)
        toolbar.Controls.Add(passwordLabel)
        toolbar.Controls.Add(password)
        toolbar.Controls.Add(connectButton)
        toolbar.Controls.Add(stopButton)
        toolbar.Controls.Add(cameraButton)
        toolbar.Controls.Add(contour1)
        toolbar.Controls.Add(contour2)
        toolbar.Controls.Add(status)
        toolbar.Dock = DockStyle.Top
        toolbar.Location = New Point(0, 0)
        toolbar.Name = "toolbar"
        toolbar.Padding = New Padding(8)
        toolbar.Size = New Size(1000, 47)
        toolbar.TabIndex = 1
        ' 
        ' ipLabel
        ' 
        ipLabel.AutoSize = True
        ipLabel.Location = New Point(11, 8)
        ipLabel.Name = "ipLabel"
        ipLabel.Size = New Size(17, 15)
        ipLabel.TabIndex = 0
        ipLabel.Text = "IP"
        ' 
        ' ip
        ' 
        ip.Location = New Point(34, 11)
        ip.Name = "ip"
        ip.Size = New Size(125, 23)
        ip.TabIndex = 1
        ip.Text = "169.254.0.223"
        ' 
        ' userLabel
        ' 
        userLabel.AutoSize = True
        userLabel.Location = New Point(165, 8)
        userLabel.Name = "userLabel"
        userLabel.Size = New Size(41, 15)
        userLabel.TabIndex = 2
        userLabel.Text = "Логин"
        ' 
        ' username
        ' 
        username.Location = New Point(212, 11)
        username.Name = "username"
        username.Size = New Size(90, 23)
        username.TabIndex = 3
        username.Text = "admin"
        ' 
        ' passwordLabel
        ' 
        passwordLabel.AutoSize = True
        passwordLabel.Location = New Point(308, 8)
        passwordLabel.Name = "passwordLabel"
        passwordLabel.Size = New Size(49, 15)
        passwordLabel.TabIndex = 4
        passwordLabel.Text = "Пароль"
        ' 
        ' password
        ' 
        password.Location = New Point(363, 11)
        password.Name = "password"
        password.Size = New Size(110, 23)
        password.TabIndex = 5
        password.Text = "Pci7396+"
        password.UseSystemPasswordChar = True
        ' 
        ' connectButton
        ' 
        connectButton.AutoSize = True
        connectButton.Location = New Point(479, 11)
        connectButton.Name = "connectButton"
        connectButton.Size = New Size(87, 25)
        connectButton.TabIndex = 6
        connectButton.Text = "Подключить"
        ' 
        ' stopButton
        ' 
        stopButton.AutoSize = True
        stopButton.Enabled = False
        stopButton.Location = New Point(572, 11)
        stopButton.Name = "stopButton"
        stopButton.Size = New Size(75, 25)
        stopButton.TabIndex = 7
        stopButton.Text = "Стоп"
        ' 
        ' cameraButton
        ' 
        cameraButton.AutoSize = True
        cameraButton.Location = New Point(653, 11)
        cameraButton.Name = "cameraButton"
        cameraButton.Size = New Size(134, 25)
        cameraButton.TabIndex = 8
        cameraButton.Text = "Управление камерой"
        ' 
        ' contour1
        ' 
        contour1.AutoSize = True
        contour1.Checked = True
        contour1.CheckState = CheckState.Checked
        contour1.Location = New Point(793, 11)
        contour1.Name = "contour1"
        contour1.Size = New Size(74, 19)
        contour1.TabIndex = 9
        contour1.Text = "Контур1"
        contour2.AutoSize = True
        contour2.Name = "contour2"
        contour2.TabIndex = 10
        contour2.Text = "Контур2"
        ' 
        ' status
        ' 
        status.AutoSize = True
        status.Location = New Point(873, 8)
        status.Name = "status"
        status.Size = New Size(71, 15)
        status.TabIndex = 10
        status.Text = "Отключено"
        ' 
        ' video
        ' 
        video.BackColor = Color.Black
        video.Dock = DockStyle.Fill
        video.Location = New Point(0, 47)
        video.Name = "video"
        video.Size = New Size(1000, 603)
        video.SizeMode = PictureBoxSizeMode.Zoom
        video.TabIndex = 0
        video.TabStop = False
        ' 
        ' MainForm
        ' 
        ClientSize = New Size(1000, 650)
        Controls.Add(video)
        Controls.Add(toolbar)
        Name = "MainForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "PipeVision"
        toolbar.ResumeLayout(False)
        toolbar.PerformLayout()
        CType(video, System.ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub
End Class
