Imports System.Drawing
Imports System.Windows.Forms

Partial Class CameraControlPanel2
    Friend WithEvents valueModeButton As Button
    Private valueModeMenu As ContextMenuStrip
    Friend WithEvents valueOutputItem As ToolStripMenuItem
    Friend WithEvents valueInputItem As ToolStripMenuItem
    Friend WithEvents applyButton As Button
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
    Friend WithEvents autoFocusButton As Button
    Friend WithEvents irisMinus As Button
    Friend WithEvents irisPlus As Button
    Friend WithEvents shutterMinus As Button
    Friend WithEvents shutterPlus As Button
    Friend WithEvents gainMinus As Button
    Friend WithEvents gainPlus As Button
    Friend WithEvents iris As ComboBox
    Friend WithEvents shutter As ComboBox
    Friend WithEvents gain As TextBox
    Friend WithEvents autoExposureButton As Button
    Friend WithEvents loginButton As Button
    Friend WithEvents readButton As Button
    Friend WithEvents message As Label
    <System.Diagnostics.DebuggerStepThrough>
    Private Sub InitializeComponent()
        components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CameraControlPanel2))
        valueModeMenu = New ContextMenuStrip(components)
        valueOutputItem = New ToolStripMenuItem()
        valueInputItem = New ToolStripMenuItem()
        valueModeButton = New Button()
        applyButton = New Button()
        focusModeLabel = New Label()
        focusModeTimer = New Timer(components)
        panLabel = New Label()
        tiltLabel = New Label()
        zoomLabel = New Label()
        focusLabel = New Label()
        irisLabel = New Label()
        shutterLabel = New Label()
        gainLabel = New Label()
        leftButton = New Button()
        rightButton = New Button()
        upButton = New Button()
        downButton = New Button()
        zoomInButton = New Button()
        zoomOutButton = New Button()
        focusInButton = New Button()
        focusOutButton = New Button()
        focusValue = New TextBox()
        panValue = New TextBox()
        tiltValue = New TextBox()
        zoomValue = New TextBox()
        autoFocusButton = New Button()
        irisMinus = New Button()
        irisPlus = New Button()
        shutterMinus = New Button()
        shutterPlus = New Button()
        gainMinus = New Button()
        gainPlus = New Button()
        iris = New ComboBox()
        shutter = New ComboBox()
        gain = New TextBox()
        autoExposureButton = New Button()
        loginButton = New Button()
        readButton = New Button()
        message = New Label()
        valueModeMenu.SuspendLayout()
        SuspendLayout()
        ' 
        ' valueModeMenu
        ' 
        valueModeMenu.Items.AddRange(New ToolStripItem() {valueOutputItem, valueInputItem})
        valueModeMenu.Name = "valueModeMenu"
        valueModeMenu.Size = New Size(110, 48)
        ' 
        ' valueOutputItem
        ' 
        valueOutputItem.Name = "valueOutputItem"
        valueOutputItem.Size = New Size(109, 22)
        valueOutputItem.Text = "Вывод"
        ' 
        ' valueInputItem
        ' 
        valueInputItem.Name = "valueInputItem"
        valueInputItem.Size = New Size(109, 22)
        valueInputItem.Text = "Ввод"
        ' 
        ' valueModeButton
        ' 
        valueModeButton.Location = New Point(335, 219)
        valueModeButton.Name = "valueModeButton"
        valueModeButton.Size = New Size(80, 24)
        valueModeButton.TabIndex = 45
        valueModeButton.Text = "Вывод  | ▼"
        ' 
        ' applyButton
        ' 
        applyButton.Cursor = Cursors.Hand
        applyButton.Location = New Point(129, 219)
        applyButton.Name = "applyButton"
        applyButton.Size = New Size(83, 24)
        applyButton.TabIndex = 0
        applyButton.Text = "Применить"
        ' 
        ' focusModeLabel
        ' 
        focusModeLabel.AutoSize = True
        focusModeLabel.Font = New Font("Segoe UI", 8.25F)
        focusModeLabel.Location = New Point(290, 76)
        focusModeLabel.Name = "focusModeLabel"
        focusModeLabel.Size = New Size(60, 13)
        focusModeLabel.TabIndex = 0
        focusModeLabel.Text = "Режим: —"
        ' 
        ' focusModeTimer
        ' 
        focusModeTimer.Interval = 2000
        ' 
        ' panLabel
        ' 
        panLabel.AutoSize = True
        panLabel.Font = New Font("Segoe UI", 8.25F)
        panLabel.Location = New Point(15, 17)
        panLabel.Name = "panLabel"
        panLabel.Size = New Size(54, 13)
        panLabel.TabIndex = 1
        panLabel.Text = "Поворот"
        ' 
        ' tiltLabel
        ' 
        tiltLabel.AutoSize = True
        tiltLabel.Font = New Font("Segoe UI", 8.25F)
        tiltLabel.Location = New Point(20, 42)
        tiltLabel.Name = "tiltLabel"
        tiltLabel.Size = New Size(47, 13)
        tiltLabel.TabIndex = 2
        tiltLabel.Text = "Наклон"
        ' 
        ' zoomLabel
        ' 
        zoomLabel.AutoSize = True
        zoomLabel.Font = New Font("Segoe UI", 8.25F)
        zoomLabel.Location = New Point(41, 66)
        zoomLabel.Name = "zoomLabel"
        zoomLabel.Size = New Size(26, 13)
        zoomLabel.TabIndex = 3
        zoomLabel.Text = "Зум"
        ' 
        ' focusLabel
        ' 
        focusLabel.AutoSize = True
        focusLabel.Font = New Font("Segoe UI", 8.25F)
        focusLabel.Location = New Point(29, 92)
        focusLabel.Name = "focusLabel"
        focusLabel.Size = New Size(37, 13)
        focusLabel.TabIndex = 4
        focusLabel.Text = "Фокус"
        ' 
        ' irisLabel
        ' 
        irisLabel.AutoSize = True
        irisLabel.Font = New Font("Segoe UI", 8.25F)
        irisLabel.Location = New Point(9, 118)
        irisLabel.Name = "irisLabel"
        irisLabel.Size = New Size(58, 13)
        irisLabel.TabIndex = 5
        irisLabel.Text = "Диафраг."
        ' 
        ' shutterLabel
        ' 
        shutterLabel.AutoSize = True
        shutterLabel.Font = New Font("Segoe UI", 8.25F)
        shutterLabel.Location = New Point(25, 146)
        shutterLabel.Name = "shutterLabel"
        shutterLabel.Size = New Size(44, 13)
        shutterLabel.TabIndex = 6
        shutterLabel.Text = "Затвор"
        ' 
        ' gainLabel
        ' 
        gainLabel.AutoSize = True
        gainLabel.Font = New Font("Segoe UI", 8.25F)
        gainLabel.Location = New Point(13, 173)
        gainLabel.Name = "gainLabel"
        gainLabel.Size = New Size(57, 13)
        gainLabel.TabIndex = 7
        gainLabel.Text = "Усиление"
        ' 
        ' leftButton
        ' 
        leftButton.BackColor = Color.White
        leftButton.Font = New Font("Tahoma", 8F)
        leftButton.Location = New Point(71, 9)
        leftButton.Name = "leftButton"
        leftButton.Size = New Size(28, 28)
        leftButton.TabIndex = 8
        leftButton.Text = "◄"
        leftButton.UseVisualStyleBackColor = False
        ' 
        ' rightButton
        ' 
        rightButton.BackColor = Color.White
        rightButton.Font = New Font("Tahoma", 8F)
        rightButton.Location = New Point(98, 9)
        rightButton.Name = "rightButton"
        rightButton.Size = New Size(28, 28)
        rightButton.TabIndex = 9
        rightButton.Text = "►"
        rightButton.UseVisualStyleBackColor = False
        ' 
        ' upButton
        ' 
        upButton.BackColor = Color.White
        upButton.Font = New Font("Tahoma", 8F)
        upButton.Location = New Point(71, 34)
        upButton.Name = "upButton"
        upButton.Size = New Size(28, 28)
        upButton.TabIndex = 10
        upButton.Text = "▲"
        upButton.UseVisualStyleBackColor = False
        ' 
        ' downButton
        ' 
        downButton.BackColor = Color.White
        downButton.Font = New Font("Tahoma", 8F)
        downButton.Location = New Point(98, 34)
        downButton.Name = "downButton"
        downButton.Size = New Size(28, 28)
        downButton.TabIndex = 11
        downButton.Text = "▼"
        downButton.UseVisualStyleBackColor = False
        ' 
        ' zoomInButton
        ' 
        zoomInButton.Image = CType(resources.GetObject("zoomInButton.Image"), Image)
        zoomInButton.Location = New Point(71, 59)
        zoomInButton.Name = "zoomInButton"
        zoomInButton.Size = New Size(28, 28)
        zoomInButton.TabIndex = 12
        ' 
        ' zoomOutButton
        ' 
        zoomOutButton.Image = CType(resources.GetObject("zoomOutButton.Image"), Image)
        zoomOutButton.Location = New Point(98, 59)
        zoomOutButton.Name = "zoomOutButton"
        zoomOutButton.Size = New Size(28, 28)
        zoomOutButton.TabIndex = 13
        ' 
        ' focusInButton
        ' 
        focusInButton.Image = CType(resources.GetObject("focusInButton.Image"), Image)
        focusInButton.Location = New Point(71, 85)
        focusInButton.Name = "focusInButton"
        focusInButton.Size = New Size(28, 28)
        focusInButton.TabIndex = 14
        ' 
        ' focusOutButton
        ' 
        focusOutButton.Image = CType(resources.GetObject("focusOutButton.Image"), Image)
        focusOutButton.Location = New Point(98, 85)
        focusOutButton.Name = "focusOutButton"
        focusOutButton.Size = New Size(28, 28)
        focusOutButton.TabIndex = 15
        ' 
        ' focusValue
        ' 
        focusValue.BackColor = Color.White
        focusValue.Font = New Font("Segoe UI", 9F)
        focusValue.Location = New Point(132, 88)
        focusValue.Name = "focusValue"
        focusValue.Size = New Size(80, 23)
        focusValue.TabIndex = 22
        focusValue.Text = "00000"
        ' 
        ' panValue
        ' 
        panValue.BackColor = Color.White
        panValue.Font = New Font("Segoe UI", 9F)
        panValue.Location = New Point(132, 13)
        panValue.Name = "panValue"
        panValue.Size = New Size(80, 23)
        panValue.TabIndex = 16
        panValue.Text = "00000"
        ' 
        ' tiltValue
        ' 
        tiltValue.BackColor = Color.White
        tiltValue.Font = New Font("Segoe UI", 9F)
        tiltValue.Location = New Point(132, 38)
        tiltValue.Name = "tiltValue"
        tiltValue.Size = New Size(80, 23)
        tiltValue.TabIndex = 17
        tiltValue.Text = "00000"
        ' 
        ' zoomValue
        ' 
        zoomValue.BackColor = Color.White
        zoomValue.Font = New Font("Segoe UI", 9F)
        zoomValue.Location = New Point(132, 62)
        zoomValue.Name = "zoomValue"
        zoomValue.Size = New Size(80, 23)
        zoomValue.TabIndex = 18
        zoomValue.Text = "00000"
        ' 
        ' autoFocusButton
        ' 
        autoFocusButton.Location = New Point(280, 92)
        autoFocusButton.Name = "autoFocusButton"
        autoFocusButton.Size = New Size(90, 28)
        autoFocusButton.TabIndex = 24
        autoFocusButton.Text = "Автофокус"
        ' 
        ' irisMinus
        ' 
        irisMinus.Image = CType(resources.GetObject("irisMinus.Image"), Image)
        irisMinus.Location = New Point(71, 112)
        irisMinus.Name = "irisMinus"
        irisMinus.Size = New Size(28, 28)
        irisMinus.TabIndex = 25
        irisMinus.UseVisualStyleBackColor = True
        ' 
        ' irisPlus
        ' 
        irisPlus.Image = CType(resources.GetObject("irisPlus.Image"), Image)
        irisPlus.Location = New Point(98, 112)
        irisPlus.Name = "irisPlus"
        irisPlus.Size = New Size(28, 28)
        irisPlus.TabIndex = 26
        irisPlus.UseVisualStyleBackColor = True
        ' 
        ' shutterMinus
        ' 
        shutterMinus.Image = CType(resources.GetObject("shutterMinus.Image"), Image)
        shutterMinus.Location = New Point(71, 139)
        shutterMinus.Name = "shutterMinus"
        shutterMinus.Size = New Size(28, 28)
        shutterMinus.TabIndex = 27
        shutterMinus.UseVisualStyleBackColor = True
        ' 
        ' shutterPlus
        ' 
        shutterPlus.Image = CType(resources.GetObject("shutterPlus.Image"), Image)
        shutterPlus.Location = New Point(98, 139)
        shutterPlus.Name = "shutterPlus"
        shutterPlus.Size = New Size(28, 28)
        shutterPlus.TabIndex = 28
        shutterPlus.UseVisualStyleBackColor = True
        ' 
        ' gainMinus
        ' 
        gainMinus.Image = CType(resources.GetObject("gainMinus.Image"), Image)
        gainMinus.Location = New Point(71, 166)
        gainMinus.Name = "gainMinus"
        gainMinus.Size = New Size(28, 28)
        gainMinus.TabIndex = 29
        gainMinus.UseVisualStyleBackColor = True
        ' 
        ' gainPlus
        ' 
        gainPlus.Image = CType(resources.GetObject("gainPlus.Image"), Image)
        gainPlus.Location = New Point(98, 166)
        gainPlus.Name = "gainPlus"
        gainPlus.Size = New Size(28, 28)
        gainPlus.TabIndex = 30
        gainPlus.UseVisualStyleBackColor = True
        ' 
        ' iris
        ' 
        iris.DropDownStyle = ComboBoxStyle.DropDownList
        iris.DrawMode = DrawMode.OwnerDrawFixed
        iris.Location = New Point(132, 114)
        iris.Name = "iris"
        iris.Size = New Size(80, 23)
        iris.TabIndex = 31
        ' 
        ' shutter
        ' 
        shutter.DropDownStyle = ComboBoxStyle.DropDownList
        shutter.DrawMode = DrawMode.OwnerDrawFixed
        shutter.Location = New Point(132, 142)
        shutter.Name = "shutter"
        shutter.Size = New Size(80, 23)
        shutter.TabIndex = 33
        ' 
        ' gain
        ' 
        gain.Location = New Point(132, 169)
        gain.Name = "gain"
        gain.Size = New Size(80, 23)
        gain.TabIndex = 35
        gain.Text = "00000"
        ' 
        ' autoExposureButton
        ' 
        autoExposureButton.Location = New Point(280, 166)
        autoExposureButton.Name = "autoExposureButton"
        autoExposureButton.Size = New Size(135, 28)
        autoExposureButton.TabIndex = 37
        autoExposureButton.Text = "Автоэкспозиция"
        ' 
        ' loginButton
        ' 
        loginButton.Location = New Point(170, 262)
        loginButton.Name = "loginButton"
        loginButton.Size = New Size(90, 28)
        loginButton.TabIndex = 40
        loginButton.Text = "Вход SDK"
        ' 
        ' readButton
        ' 
        readButton.Location = New Point(265, 262)
        readButton.Name = "readButton"
        readButton.Size = New Size(105, 28)
        readButton.TabIndex = 41
        readButton.Text = "Прочитать"
        ' 
        ' message
        ' 
        message.AutoSize = True
        message.Font = New Font("Segoe UI", 8.25F)
        message.Location = New Point(20, 303)
        message.Name = "message"
        message.Size = New Size(83, 13)
        message.TabIndex = 44
        message.Text = "SDK отключён"
        ' 
        ' CameraControlPanel2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(valueModeButton)
        Controls.Add(applyButton)
        Controls.Add(focusModeLabel)
        Controls.Add(panLabel)
        Controls.Add(tiltLabel)
        Controls.Add(zoomLabel)
        Controls.Add(focusLabel)
        Controls.Add(irisLabel)
        Controls.Add(shutterLabel)
        Controls.Add(gainLabel)
        Controls.Add(leftButton)
        Controls.Add(rightButton)
        Controls.Add(upButton)
        Controls.Add(downButton)
        Controls.Add(zoomInButton)
        Controls.Add(zoomOutButton)
        Controls.Add(focusInButton)
        Controls.Add(focusOutButton)
        Controls.Add(panValue)
        Controls.Add(tiltValue)
        Controls.Add(zoomValue)
        Controls.Add(focusValue)
        Controls.Add(autoFocusButton)
        Controls.Add(irisMinus)
        Controls.Add(irisPlus)
        Controls.Add(shutterMinus)
        Controls.Add(shutterPlus)
        Controls.Add(gainMinus)
        Controls.Add(gainPlus)
        Controls.Add(iris)
        Controls.Add(shutter)
        Controls.Add(gain)
        Controls.Add(autoExposureButton)
        Controls.Add(loginButton)
        Controls.Add(readButton)
        Controls.Add(message)
        Margin = New Padding(2)
        Name = "CameraControlPanel2"
        Size = New Size(432, 343)
        valueModeMenu.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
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











