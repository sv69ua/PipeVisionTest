Imports System.Drawing
Imports System.Windows.Forms

Partial Class CameraControlPanel
    Private components As System.ComponentModel.IContainer
    Friend WithEvents focusModeLabel As Label
    Private WithEvents focusModeTimer As System.Windows.Forms.Timer
    Friend WithEvents panLabel As Label
    Friend WithEvents tiltLabel As Label
    Friend WithEvents zoomLabel As Label
    Friend WithEvents focusLabel As Label
    Friend WithEvents irisLabel As Label
    Friend WithEvents shutterLabel As Label
    Friend WithEvents gainLabel As Label
    Friend WithEvents leftButton As Button
    Friend WithEvents rightButton As Button
    Friend WithEvents upButton As Button
    Friend WithEvents downButton As Button
    Friend WithEvents zoomInButton As Button
    Friend WithEvents zoomOutButton As Button
    Friend WithEvents focusInButton As Button
    Friend WithEvents focusOutButton As Button
    Friend WithEvents focusValue As TextBox
    Friend WithEvents panValue As TextBox
    Friend WithEvents tiltValue As TextBox
    Friend WithEvents zoomValue As TextBox
    Friend WithEvents panApply As Button
    Friend WithEvents tiltApply As Button
    Friend WithEvents zoomApply As Button
    Friend WithEvents focusButton As Button
    Friend WithEvents autoFocusButton As Button
    Friend WithEvents irisMinus As Button
    Friend WithEvents irisPlus As Button
    Friend WithEvents shutterMinus As Button
    Friend WithEvents shutterPlus As Button
    Friend WithEvents gainMinus As Button
    Friend WithEvents gainPlus As Button
    Friend WithEvents iris As ComboBox
    Friend WithEvents irisApply As Button
    Friend WithEvents shutter As ComboBox
    Friend WithEvents shutterApply As Button
    Friend WithEvents gain As TextBox
    Friend WithEvents gainApply As Button
    Friend WithEvents autoExposureButton As Button
    Friend WithEvents portLabel As Label
    Friend WithEvents port As NumericUpDown
    Friend WithEvents loginButton As Button
    Friend WithEvents readButton As Button
    Friend WithEvents speedLabel As Label
    Friend WithEvents speed As NumericUpDown
    Friend WithEvents message As Label
    <System.Diagnostics.DebuggerStepThrough>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.focusModeLabel = New Label()
        Me.focusModeTimer = New System.Windows.Forms.Timer(Me.components)
        Dim resources As New System.ComponentModel.ComponentResourceManager(GetType(CameraControlPanel))
        Me.panLabel = New Label()
        Me.tiltLabel = New Label()
        Me.zoomLabel = New Label()
        Me.focusLabel = New Label()
        Me.irisLabel = New Label()
        Me.shutterLabel = New Label()
        Me.gainLabel = New Label()
        Me.leftButton = New Button()
        Me.rightButton = New Button()
        Me.upButton = New Button()
        Me.downButton = New Button()
        Me.zoomInButton = New Button()
        Me.zoomOutButton = New Button()
        Me.focusInButton = New Button()
        Me.focusOutButton = New Button()
        Me.focusValue = New TextBox()
        Me.panValue = New TextBox()
        Me.tiltValue = New TextBox()
        Me.zoomValue = New TextBox()
        Me.panApply = New Button()
        Me.tiltApply = New Button()
        Me.zoomApply = New Button()
        Me.focusButton = New Button()
        Me.autoFocusButton = New Button()
        Me.irisMinus = New Button()
        Me.irisPlus = New Button()
        Me.shutterMinus = New Button()
        Me.shutterPlus = New Button()
        Me.gainMinus = New Button()
        Me.gainPlus = New Button()
        Me.iris = New ComboBox()
        Me.irisApply = New Button()
        Me.shutter = New ComboBox()
        Me.shutterApply = New Button()
        Me.gain = New TextBox()
        Me.gainApply = New Button()
        Me.autoExposureButton = New Button()
        Me.portLabel = New Label()
        Me.port = New NumericUpDown()
        Me.loginButton = New Button()
        Me.readButton = New Button()
        Me.speedLabel = New Label()
        Me.speed = New NumericUpDown()
        Me.message = New Label()
        Me.SuspendLayout()
        CType(Me.port, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.speed, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panLabel.Location = New Point(15, 17)
        Me.panLabel.Name = "panLabel"
        Me.panLabel.AutoSize = True
        Me.panLabel.Font = New Font("Segoe UI", 8.25F)
        Me.panLabel.Text = "Поворот"
        Me.tiltLabel.Location = New Point(20, 42)
        Me.tiltLabel.Name = "tiltLabel"
        Me.tiltLabel.AutoSize = True
        Me.tiltLabel.Font = New Font("Segoe UI", 8.25F)
        Me.tiltLabel.Text = "Наклон"
        Me.zoomLabel.Location = New Point(41, 66)
        Me.zoomLabel.Name = "zoomLabel"
        Me.zoomLabel.AutoSize = True
        Me.zoomLabel.Font = New Font("Segoe UI", 8.25F)
        Me.zoomLabel.Text = "Зум"
        Me.focusLabel.Location = New Point(29, 92)
        Me.focusLabel.Name = "focusLabel"
        Me.focusLabel.AutoSize = True
        Me.focusLabel.Font = New Font("Segoe UI", 8.25F)
        Me.focusLabel.Text = "Фокус"
        Me.irisLabel.Location = New Point(30, 119)
        Me.irisLabel.Name = "irisLabel"
        Me.irisLabel.AutoSize = True
        Me.irisLabel.Font = New Font("Segoe UI", 8.25F)
        Me.irisLabel.Text = "Диаф."
        Me.shutterLabel.Location = New Point(25, 146)
        Me.shutterLabel.Name = "shutterLabel"
        Me.shutterLabel.AutoSize = True
        Me.shutterLabel.Font = New Font("Segoe UI", 8.25F)
        Me.shutterLabel.Text = "Затвор"
        Me.gainLabel.Location = New Point(13, 173)
        Me.gainLabel.Name = "gainLabel"
        Me.gainLabel.AutoSize = True
        Me.gainLabel.Font = New Font("Segoe UI", 8.25F)
        Me.gainLabel.Text = "Усиление"
        Me.leftButton.Location = New Point(71, 9)
        Me.leftButton.Name = "leftButton"
        Me.leftButton.Size = New Size(28, 28)
        Me.leftButton.Text = "◄"
        Me.leftButton.BackColor = Color.White
        Me.leftButton.Font = New Font("Tahoma", 8.0F)
        Me.leftButton.UseVisualStyleBackColor = False
        Me.rightButton.Location = New Point(98, 9)
        Me.rightButton.Name = "rightButton"
        Me.rightButton.Size = New Size(28, 28)
        Me.rightButton.Text = "►"
        Me.rightButton.BackColor = Color.White
        Me.rightButton.Font = New Font("Tahoma", 8.0F)
        Me.rightButton.UseVisualStyleBackColor = False
        Me.upButton.Location = New Point(71, 34)
        Me.upButton.Name = "upButton"
        Me.upButton.Size = New Size(28, 28)
        Me.upButton.Text = "▲"
        Me.upButton.BackColor = Color.White
        Me.upButton.Font = New Font("Tahoma", 8.0F)
        Me.upButton.UseVisualStyleBackColor = False
        Me.downButton.Location = New Point(98, 34)
        Me.downButton.Name = "downButton"
        Me.downButton.Size = New Size(28, 28)
        Me.downButton.Text = "▼"
        Me.downButton.BackColor = Color.White
        Me.downButton.Font = New Font("Tahoma", 8.0F)
        Me.downButton.UseVisualStyleBackColor = False
        Me.zoomInButton.Location = New Point(71, 59)
        Me.zoomInButton.Name = "zoomInButton"
        Me.zoomInButton.Size = New Size(28, 28)
        Me.zoomInButton.Image = CType(resources.GetObject("zoomInButton.Image"), Image)
        Me.zoomOutButton.Location = New Point(98, 59)
        Me.zoomOutButton.Name = "zoomOutButton"
        Me.zoomOutButton.Size = New Size(28, 28)
        Me.zoomOutButton.Image = CType(resources.GetObject("zoomOutButton.Image"), Image)
        Me.focusInButton.Location = New Point(71, 85)
        Me.focusInButton.Name = "focusInButton"
        Me.focusInButton.Size = New Size(28, 28)
        Me.focusInButton.Image = CType(resources.GetObject("focusInButton.Image"), Image)
        Me.focusOutButton.Location = New Point(98, 85)
        Me.focusOutButton.Name = "focusOutButton"
        Me.focusOutButton.Size = New Size(28, 28)
        Me.focusOutButton.Image = CType(resources.GetObject("focusOutButton.Image"), Image)
        Me.focusValue.Location = New Point(132, 92)
        Me.focusValue.Name = "focusValue"
        Me.focusValue.Size = New Size(36, 16)
        Me.focusButton.Location = New Point(174, 85)
        Me.focusButton.Name = "focusButton"
        Me.focusButton.Size = New Size(28, 28)
        Me.focusButton.Text = "↵"
        Me.focusButton.Font = New Font("Tahoma", 12.0F)
        Me.focusButton.Cursor = Cursors.Hand
        Me.autoFocusButton.Location = New Point(206, 85)
        Me.autoFocusButton.Name = "autoFocusButton"
        Me.autoFocusButton.Size = New Size(90, 28)
        Me.autoFocusButton.Text = "Автофокус"
        Me.irisMinus.Location = New Point(71, 112)
        Me.irisMinus.Name = "irisMinus"
        Me.irisMinus.Size = New Size(28, 28)
        Me.irisMinus.Image = CType(resources.GetObject("irisMinus.Image"), Image)
        Me.irisMinus.UseVisualStyleBackColor = True
        Me.irisPlus.Location = New Point(98, 112)
        Me.irisPlus.Name = "irisPlus"
        Me.irisPlus.Size = New Size(28, 28)
        Me.irisPlus.Image = CType(resources.GetObject("irisPlus.Image"), Image)
        Me.irisPlus.UseVisualStyleBackColor = True
        Me.shutterMinus.Location = New Point(71, 139)
        Me.shutterMinus.Name = "shutterMinus"
        Me.shutterMinus.Size = New Size(28, 28)
        Me.shutterMinus.Image = CType(resources.GetObject("shutterMinus.Image"), Image)
        Me.shutterMinus.UseVisualStyleBackColor = True
        Me.shutterPlus.Location = New Point(98, 139)
        Me.shutterPlus.Name = "shutterPlus"
        Me.shutterPlus.Size = New Size(28, 28)
        Me.shutterPlus.Image = CType(resources.GetObject("shutterPlus.Image"), Image)
        Me.shutterPlus.UseVisualStyleBackColor = True
        Me.gainMinus.Location = New Point(71, 166)
        Me.gainMinus.Name = "gainMinus"
        Me.gainMinus.Size = New Size(28, 28)
        Me.gainMinus.Image = CType(resources.GetObject("gainMinus.Image"), Image)
        Me.gainMinus.UseVisualStyleBackColor = True
        Me.gainPlus.Location = New Point(98, 166)
        Me.gainPlus.Name = "gainPlus"
        Me.gainPlus.Size = New Size(28, 28)
        Me.gainPlus.Image = CType(resources.GetObject("gainPlus.Image"), Image)
        Me.gainPlus.UseVisualStyleBackColor = True
        Me.iris.Location = New Point(132, 116)
        Me.iris.Name = "iris"
        Me.iris.Size = New Size(110, 23)
        Me.iris.DropDownStyle = ComboBoxStyle.DropDownList
        Me.irisApply.Location = New Point(246, 112)
        Me.irisApply.Name = "irisApply"
        Me.irisApply.Size = New Size(28, 28)
        Me.irisApply.Text = "↵"
        Me.irisApply.Font = New Font("Tahoma", 12.0F)
        Me.irisApply.Cursor = Cursors.Hand
        Me.shutter.Location = New Point(132, 143)
        Me.shutter.Name = "shutter"
        Me.shutter.Size = New Size(110, 23)
        Me.shutter.DropDownStyle = ComboBoxStyle.DropDownList
        Me.shutterApply.Location = New Point(246, 139)
        Me.shutterApply.Name = "shutterApply"
        Me.shutterApply.Size = New Size(28, 28)
        Me.shutterApply.Text = "↵"
        Me.shutterApply.Font = New Font("Tahoma", 12.0F)
        Me.shutterApply.Cursor = Cursors.Hand
        Me.gain.Location = New Point(132, 170)
        Me.gain.Name = "gain"
        Me.gain.Size = New Size(110, 23)
        Me.gainApply.Location = New Point(246, 166)
        Me.gainApply.Name = "gainApply"
        Me.gainApply.Size = New Size(28, 28)
        Me.gainApply.Text = "↵"
        Me.gainApply.Font = New Font("Tahoma", 12.0F)
        Me.gainApply.Cursor = Cursors.Hand
        Me.autoExposureButton.Location = New Point(280, 166)
        Me.autoExposureButton.Name = "autoExposureButton"
        Me.autoExposureButton.Size = New Size(135, 28)
        Me.autoExposureButton.Text = "Автоэкспозиция"
        Me.portLabel.Location = New Point(10, 211)
        Me.portLabel.Name = "portLabel"
        Me.portLabel.AutoSize = True
        Me.portLabel.Font = New Font("Segoe UI", 8.25F)
        Me.portLabel.Text = "Порт SDK"
        Me.port.Location = New Point(80, 207)
        Me.port.Name = "port"
        Me.port.Size = New Size(75, 23)
        Me.loginButton.Location = New Point(160, 204)
        Me.loginButton.Name = "loginButton"
        Me.loginButton.Size = New Size(90, 28)
        Me.loginButton.Text = "Вход SDK"
        Me.readButton.Location = New Point(255, 204)
        Me.readButton.Name = "readButton"
        Me.readButton.Size = New Size(105, 28)
        Me.readButton.Text = "Прочитать"
        Me.speedLabel.Location = New Point(10, 248)
        Me.speedLabel.Name = "speedLabel"
        Me.speedLabel.AutoSize = True
        Me.speedLabel.Font = New Font("Segoe UI", 8.25F)
        Me.speedLabel.Text = "Скорость"
        Me.speed.Location = New Point(80, 244)
        Me.speed.Name = "speed"
        Me.speed.Size = New Size(75, 23)
        Me.message.Location = New Point(165, 248)
        Me.message.Name = "message"
        Me.message.AutoSize = True
        Me.message.Font = New Font("Segoe UI", 8.25F)
        Me.message.Text = "SDK отключён"
        Me.port.Minimum = 1D
        Me.port.Maximum = 65535D
        Me.port.Value = 8000D
        Me.speed.Minimum = 1D
        Me.speed.Maximum = 7D
        Me.speed.Value = 2D
        Me.gain.TextAlign = HorizontalAlignment.Center
        Me.panValue.BackColor = SystemColors.Control
        Me.panValue.BorderStyle = BorderStyle.None
        Me.panValue.Font = New Font("Segoe UI", 9.0F)
        Me.panValue.TextAlign = HorizontalAlignment.Center
        Me.panValue.Text = "00000"
        Me.panValue.Location = New Point(132, 17)
        Me.panValue.Name = "panValue"
        Me.panValue.Size = New Size(36, 16)
        Me.tiltValue.BackColor = SystemColors.Control
        Me.tiltValue.BorderStyle = BorderStyle.None
        Me.tiltValue.Font = New Font("Segoe UI", 9.0F)
        Me.tiltValue.TextAlign = HorizontalAlignment.Center
        Me.tiltValue.Text = "00000"
        Me.tiltValue.Location = New Point(132, 42)
        Me.tiltValue.Name = "tiltValue"
        Me.tiltValue.Size = New Size(36, 16)
        Me.zoomValue.BackColor = SystemColors.Control
        Me.zoomValue.BorderStyle = BorderStyle.None
        Me.zoomValue.Font = New Font("Segoe UI", 9.0F)
        Me.zoomValue.TextAlign = HorizontalAlignment.Center
        Me.zoomValue.Text = "00000"
        Me.zoomValue.Location = New Point(132, 67)
        Me.zoomValue.Name = "zoomValue"
        Me.zoomValue.Size = New Size(36, 16)
        Me.focusValue.BackColor = SystemColors.Control
        Me.focusValue.BorderStyle = BorderStyle.None
        Me.focusValue.Font = New Font("Segoe UI", 9.0F)
        Me.focusValue.TextAlign = HorizontalAlignment.Center
        Me.focusValue.Text = "4096"
        Me.panApply.Location = New Point(174, 9)
        Me.panApply.Name = "panApply"
        Me.panApply.Size = New Size(28, 28)
        Me.panApply.Text = "↵"
        Me.panApply.Font = New Font("Tahoma", 12.0F)
        Me.panApply.Cursor = Cursors.Hand
        Me.tiltApply.Location = New Point(174, 34)
        Me.tiltApply.Name = "tiltApply"
        Me.tiltApply.Size = New Size(28, 28)
        Me.tiltApply.Text = "↵"
        Me.tiltApply.Font = New Font("Tahoma", 12.0F)
        Me.tiltApply.Cursor = Cursors.Hand
        Me.zoomApply.Location = New Point(174, 59)
        Me.zoomApply.Name = "zoomApply"
        Me.zoomApply.Size = New Size(28, 28)
        Me.zoomApply.Text = "↵"
        Me.zoomApply.Font = New Font("Tahoma", 12.0F)
        Me.zoomApply.Cursor = Cursors.Hand
        Me.focusModeLabel.AutoSize = True
        Me.focusModeLabel.Font = New Font("Segoe UI", 8.25F)
        Me.focusModeLabel.Location = New Point(280, 65)
        Me.focusModeLabel.Name = "focusModeLabel"
        Me.focusModeLabel.Text = "Режим: —"
        Me.focusModeTimer.Interval = 2000
        Me.Controls.Add(Me.focusModeLabel)
        Me.Controls.Add(Me.panLabel)
        Me.Controls.Add(Me.tiltLabel)
        Me.Controls.Add(Me.zoomLabel)
        Me.Controls.Add(Me.focusLabel)
        Me.Controls.Add(Me.irisLabel)
        Me.Controls.Add(Me.shutterLabel)
        Me.Controls.Add(Me.gainLabel)
        Me.Controls.Add(Me.leftButton)
        Me.Controls.Add(Me.rightButton)
        Me.Controls.Add(Me.upButton)
        Me.Controls.Add(Me.downButton)
        Me.Controls.Add(Me.zoomInButton)
        Me.Controls.Add(Me.zoomOutButton)
        Me.Controls.Add(Me.focusInButton)
        Me.Controls.Add(Me.focusOutButton)
        Me.Controls.Add(Me.panValue)
        Me.Controls.Add(Me.tiltValue)
        Me.Controls.Add(Me.zoomValue)
        Me.Controls.Add(Me.panApply)
        Me.Controls.Add(Me.tiltApply)
        Me.Controls.Add(Me.zoomApply)
        Me.Controls.Add(Me.focusValue)
        Me.Controls.Add(Me.focusButton)
        Me.Controls.Add(Me.autoFocusButton)
        Me.Controls.Add(Me.irisMinus)
        Me.Controls.Add(Me.irisPlus)
        Me.Controls.Add(Me.shutterMinus)
        Me.Controls.Add(Me.shutterPlus)
        Me.Controls.Add(Me.gainMinus)
        Me.Controls.Add(Me.gainPlus)
        Me.Controls.Add(Me.iris)
        Me.Controls.Add(Me.irisApply)
        Me.Controls.Add(Me.shutter)
        Me.Controls.Add(Me.shutterApply)
        Me.Controls.Add(Me.gain)
        Me.Controls.Add(Me.gainApply)
        Me.Controls.Add(Me.autoExposureButton)
        Me.Controls.Add(Me.portLabel)
        Me.Controls.Add(Me.port)
        Me.Controls.Add(Me.loginButton)
        Me.Controls.Add(Me.readButton)
        Me.Controls.Add(Me.speedLabel)
        Me.Controls.Add(Me.speed)
        Me.Controls.Add(Me.message)
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BorderStyle = BorderStyle.FixedSingle
        Me.Margin = New Padding(2)
        Me.Name = "CameraControlPanel"
        Me.Size = New Size(430, 280)
        CType(Me.port, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.speed, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing Then
                Shutdown()
                If components IsNot Nothing Then components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub
End Class











