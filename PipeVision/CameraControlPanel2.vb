Imports System.Runtime.InteropServices
Imports System.Text
Imports QuickNV.HikvisionNetSDK.Defines
Imports QuickNV.HikvisionNetSDK.Methods
Imports System.Windows.Forms
Imports System.Drawing

' Контрол управления настройками и движением камеры.
Public Class CameraControlPanel2
    Inherits UserControl

    Private address As String               ' Адрес камеры или сетевой адрес подключения.
    Private user As String                  ' Имя пользователя камеры.
    Private password As String              ' Пароль для подключения к камере.
    Private portCam As Integer                 ' Порт для подключения к камере.
    Private activeCommand As Integer = -1   ' Код текущей команды движения; −1 означает отсутствие движения.
    Private activeSpeed As Integer = 3      ' Скорость текущего движения.
    Private connected As Boolean            ' Признак открытого подключения к камере.
    Private closed As Boolean               ' Признак завершения работы контрола.

    ' Создаём элементы из дизайнера и заполняем списки значениями SDK.
    Public Sub New()
        InitializeComponent()
        PopulateOptions()
        SetValueMode(False)
    End Sub

    Private editingValues As Boolean

    ' Рисуем фон закрытого списка с учётом BackColor, который системная отрисовка может игнорировать.
    Private Sub exposureCombo_DrawItem(sender As Object, e As DrawItemEventArgs) Handles iris.DrawItem, shutter.DrawItem
        Dim box = DirectCast(sender, ComboBox)
        Dim isEditField = (e.State And DrawItemState.ComboBoxEdit) = DrawItemState.ComboBoxEdit
        Dim isSelected = (e.State And DrawItemState.Selected) = DrawItemState.Selected
        Dim background = If(Not isEditField AndAlso isSelected, SystemColors.Highlight, box.BackColor)
        Dim foreground = If(Not isEditField AndAlso isSelected, SystemColors.HighlightText, box.ForeColor)
        Using brush As New SolidBrush(background)
            e.Graphics.FillRectangle(brush, e.Bounds)
        End Using
        ' При отсутствии выбранного пункта оставляем поле пустым.
        Dim itemText = If(e.Index >= 0 AndAlso e.Index < box.Items.Count, box.GetItemText(box.Items(e.Index)), String.Empty)
        TextRenderer.DrawText(e.Graphics, itemText, box.Font, e.Bounds, foreground, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
        If Not isEditField Then e.DrawFocusRectangle()
    End Sub

    ' Меняем оформление полей. Списки остаются на месте и сохраняют своё поведение.
    Private Sub SetValueMode(editing As Boolean)
        editingValues = editing
        valueModeButton.Text = If(editing, "Ввод |▼", "Вывод |▼")
        valueOutputItem.Checked = Not editing
        valueInputItem.Checked = editing
        For Each field As TextBox In {focusValue, panValue, tiltValue, zoomValue, gain}
            field.ReadOnly = Not editing
            field.BackColor = If(editing, Color.White, SystemColors.Control)
            field.BorderStyle = If(editing, BorderStyle.Fixed3D, BorderStyle.None)
        Next
        iris.BackColor = If(editing, Color.White, SystemColors.Control)
        shutter.BackColor = If(editing, Color.White, SystemColors.Control)
    End Sub

    ' Кнопка открывает список режимов под полем управления.
    Private Sub valueModeButton_Click(sender As Object, e As EventArgs) Handles valueModeButton.Click
        valueModeMenu.Show(valueModeButton, New Point(0, valueModeButton.Height))
    End Sub

    Private Sub valueOutputItem_Click(sender As Object, e As EventArgs) Handles valueOutputItem.Click
        SetValueMode(False)
    End Sub

    Private Sub valueInputItem_Click(sender As Object, e As EventArgs) Handles valueInputItem.Click
        SetValueMode(True)
    End Sub
    ' Сохраняет параметры подключения к камере.
    ' ip — IPv4-адрес камеры.
    ' login — Имя пользователя камеры.
    ' pass — Пароль камеры.
    Public Sub Configure(ip As String, login As String, pass As String, Optional port As Integer = 8000)
        address = ip
        user = login
        password = pass
        portCam = port
    End Sub

    ' Вариант настройки с кодом SDK и подписью.
    Private NotInheritable Class SettingOption
        ' Код настройки, передаваемый SDK.
        Public ReadOnly Code As Integer
        ' Текст подписи размеров.
        Private ReadOnly caption As String

        ' Создаёт экземпляр и выполняет начальную настройку.
        ' value — Код варианта настройки.
        ' label — Подпись варианта.
        Public Sub New(value As Integer, label As String)
            Code = value
            caption = label
        End Sub

        ' Возвращает подпись для отображения варианта в списке.
        Public Overrides Function ToString() As String
            Return caption
        End Function
    End Class

    ' Сопоставляем понятные подписи с кодами диафрагмы и выдержки.
    Private Sub PopulateOptions()
        ' Поддерживаемые коды диафрагмы.
        Dim irisCodes As Integer() = {160, 200, 240, 280, 340, 400, 480, 560, 680, 960, 1100, 1400, 1600, 1900, 2200}
        ' Код диафрагмы текущего варианта.
        For Each code In irisCodes
            iris.Items.Add(New SettingOption(code, $"f/{(code / 100.0).ToString("0.##", Globalization.CultureInfo.InvariantCulture)}"))
        Next
        ' Подписи вариантов выдержки по коду SDK.
        Dim captions As String() = {"Выкл.", "авто ×1", "авто ×2", "авто ×4", "авто ×8", "авто ×16", "авто ×32", "авто ×64", "авто ×128", "1/1", "1/2", "1/3", "1/4", "1/6", "1/8", "1/12", "1/15", "1/25", "1/30", "1/50", "1/60", "1/75", "1/90", "1/100", "1/120", "1/125", "1/150", "1/180", "1/200", "1/215", "1/250", "1/300", "1/350", "1/425", "1/500", "1/600", "1/725", "1/1000", "1/1250", "1/1500", "1/1750", "1/2000", "1/2500", "1/3000", "1/3500", "1/4000", "1/6000", "1/10000", "1/30000", "1/100000", "1/175", "1/195", "1/225", "1/230"}
        ' Порядок отображения кодов выдержки.
        Dim shutterOrder = Enumerable.Range(0, 27).Concat({50, 27, 51, 28, 29, 52, 53}).Concat(Enumerable.Range(30, 20))
        ' Код варианта настройки SDK.
        For Each code In shutterOrder
            shutter.Items.Add(New SettingOption(code, captions(code)))
        Next
    End Sub

    ' Показываем значение камеры, даже если его нет в стандартном списке.
    ' box — Список вариантов настройки.
    ' code — Код варианта настройки SDK.
    Private Shared Sub SelectCode(box As ComboBox, code As Integer)
        ' Индекс текущего элемента.
        For index As Integer = 0 To box.Items.Count - 1
            If DirectCast(box.Items(index), SettingOption).Code = code Then
                box.SelectedIndex = index
                Return
            End If
        Next
        box.Items.Add(New SettingOption(code, $"Код {code}"))
        box.SelectedIndex = box.Items.Count - 1
    End Sub

    ' Кнопки шага выбирают соседнее значение и сразу отправляют его камере.
    ' box — Список вариантов настройки.
    ' direction — Направление шага по списку.
    ' setting — Имя изменяемого параметра экспозиции.
    Private Sub StepOption(box As ComboBox, direction As Integer, setting As String)
        If box.SelectedIndex < 0 Then
            ' Текущая конфигурация камеры для чтения или изменения.
            Dim cfg = ReadExposure()
            SelectCode(box, If(setting = "iris", cfg.iIrisSet, CInt(cfg.byShutterSet)))
        End If
        ' Индекс следующего допустимого варианта.
        Dim nextIndex = Math.Clamp(box.SelectedIndex + direction, 0, box.Items.Count - 1)
        If nextIndex = box.SelectedIndex Then Return
        box.SelectedIndex = nextIndex
        ApplyExposure(setting)
    End Sub

    ' Изменяем усиление с шагом в дБ и сохраняем остальные параметры экспозиции.
    Private Sub StepGain(delta As Decimal)
        Dim cfg = ReadExposure()
        Dim value As Decimal
        If Not Decimal.TryParse(gain.Text, Globalization.NumberStyles.Number, Globalization.CultureInfo.CurrentCulture, value) Then
            value = cfg.iGainSet / 100D
        End If
        value = Math.Clamp(value + delta, -60D, 60D)
        gain.Text = value.ToString("0.##", Globalization.CultureInfo.CurrentCulture)
        ' SDK хранит усиление в сотых долях децибела.
        cfg.iGainSet = CInt(Decimal.Round(value * 100D))
        cfg.byExposureModeSet = 0
        WriteExposure(cfg)
        message.Text = "Экспозиция применена"
    End Sub

    ' При изменении одного параметра сохраняем остальные настройки экспозиции.
    ' setting — Имя изменяемого параметра экспозиции.
    Private Sub ApplyExposure(setting As String)
        ' Текущая конфигурация камеры для чтения или изменения.
        Dim cfg = ReadExposure()
        Select Case setting
            Case "iris"
                If iris.SelectedItem Is Nothing Then Throw New InvalidOperationException("Выберите диафрагму")
                cfg.iIrisSet = DirectCast(iris.SelectedItem, SettingOption).Code
            Case "shutter"
                If shutter.SelectedItem Is Nothing Then Throw New InvalidOperationException("Выберите выдержку")
                cfg.byShutterSet = CByte(DirectCast(shutter.SelectedItem, SettingOption).Code)
        End Select
        cfg.byExposureModeSet = 0
        WriteExposure(cfg)
        message.Text = "Экспозиция применена"
    End Sub

    ' Проверяем поля до отправки настроек в камеру.
    Private Shared Function ReadPosition(field As TextBox, minimum As Integer, maximum As Integer) As UShort
        Dim value As Integer
        If Not Integer.TryParse(field.Text, value) OrElse value < minimum OrElse value > maximum Then
            Throw New ArgumentException($"Введите значение от {minimum} до {maximum}")
        End If
        ' SDK ожидает десятичные цифры в четырёх полубайтах.
        Return Convert.ToUInt16(value.ToString("D4"), 16)
    End Function

    ' Применяем положения и параметры экспозиции одним нажатием.
    Private Sub ApplyAll_Click(sender As Object, e As EventArgs) Handles applyButton.Click
        RunAction(Sub()
                      Dim pan = ReadPosition(panValue, 0, 3599)
                      Dim tilt = ReadPosition(tiltValue, 0, 3599)
                      Dim zoom = ReadPosition(zoomValue, 10, 1600)
                      Dim focus As UInteger
                      If Not UInteger.TryParse(focusValue.Text, focus) OrElse focus < 4096UI OrElse focus > 49152UI Then
                          Throw New ArgumentException("Фокус должен быть от 4096 до 49152")
                      End If
                      If iris.SelectedItem Is Nothing OrElse shutter.SelectedItem Is Nothing Then
                          Throw New ArgumentException("Выберите диафрагму и выдержку")
                      End If
                      Dim gainValue As Decimal
                      If Not Decimal.TryParse(gain.Text, Globalization.NumberStyles.Number, Globalization.CultureInfo.CurrentCulture, gainValue) OrElse gainValue < -60D OrElse gainValue > 60D Then
                          Throw New ArgumentException("Усиление должно быть числом от -60 до 60 дБ")
                      End If
                      ' Читаем конфигурации для сохранения остальных параметров SDK.
                      Dim ptz = ReadPtz()
                      Dim lens = ReadLens()
                      Dim exposure = ReadExposure()
                      ptz.wPanPos = pan
                      ptz.wTiltPos = tilt
                      ptz.wZoomPos = zoom
                      lens.byFocusMode = 1
                      lens.byAutoFocusMode = 0
                      lens.dwFocusPos = focus
                      exposure.iIrisSet = DirectCast(iris.SelectedItem, SettingOption).Code
                      exposure.byShutterSet = CByte(DirectCast(shutter.SelectedItem, SettingOption).Code)
                      ' Усиление SDK хранит в сотых долях децибела.
                      exposure.iGainSet = CInt(Decimal.Round(gainValue * 100D))
                      exposure.byExposureModeSet = 0
                      ' SDK записывает группы параметров отдельными вызовами.
                      ptz.wAction = 2
                      WritePtz(ptz)
                      ptz.wAction = 3
                      WritePtz(ptz)
                      ptz.wAction = 4
                      WritePtz(ptz)
                      WriteLens(lens)
                      WriteExposure(exposure)
                      RefreshFocusMode()
                      message.Text = "Настройки применены"
                  End Sub)
    End Sub

    ' Общая обработка ошибок для действий, выполняемых кнопками.
    ' action — Действие, выполняемое с обработкой исключений.
    Private Sub RunAction(action As Action)
        Try
            action()
        Catch ex As Exception
            message.Text = ex.Message
        End Try
    End Sub

    ' Подключает камеру и подтверждает ручной режим фокусировки.
    ' sender — Объект, вызвавший событие.
    ' e — Данные события.
    Private Sub loginButton_Click(sender As Object, e As EventArgs) Handles loginButton.Click
        RunAction(Sub()
                      focusCycleVersion += 1
                      connected = False
                      focusModeTimer.Stop()
                      focusModeLabel.Text = "Режим: —"
                      Connect(address, portCam, user, password)
                      Try
                          ' При подключении фиксируем текущее положение объектива в ручном режиме.
                          ' Настройки объектива, полученные от камеры.
                          Dim lens = ReadLens()
                          If lens.byFocusMode <> 1 OrElse lens.byAutoFocusMode <> 0 Then
                              lens.byFocusMode = 1
                              lens.byAutoFocusMode = 0
                              WriteLens(lens)
                          End If
                          ' Фактические настройки, прочитанные из камеры.
                          Dim actual = ReadLens()
                          UpdateFocusMode(actual.byFocusMode)
                          If actual.byFocusMode <> 1 Then Throw New InvalidOperationException("Камера не перешла в ручной режим")
                      Catch
                          Disconnect()
                          Throw
                      End Try
                      connected = True
                      message.Text = "SDK подключён, ручной режим подтверждён"
                      focusModeTimer.Start()
                      RefreshFocusMode()
                  End Sub)
    End Sub

    ' Читает текущие настройки камеры.
    ' sender — Объект, вызвавший событие.
    ' e — Данные события.
    Private Sub readButton_Click(sender As Object, e As EventArgs) Handles readButton.Click
        RunAction(AddressOf ReadSettings)
    End Sub

    ' Номер цикла фокусировки для отмены устаревшего ожидания.
    Private focusCycleVersion As Integer
    ' Признак выполняющегося цикла автофокуса.
    Private focusCycleActive As Boolean

    ' После включения автофокуса ждём стабилизации показаний объектива.
    ' SDK не сообщает о завершении фокусировки, поэтому ожидание ограничено по времени.
    ' sender — Объект, вызвавший событие.
    ' e — Данные события.
    Private Async Sub autoFocusButton_Click(sender As Object, e As EventArgs) Handles autoFocusButton.Click
        If focusCycleActive Then Return
        focusCycleActive = True
        focusCycleVersion += 1
        ' Номер текущего цикла фокусировки.
        Dim version = focusCycleVersion
        autoFocusButton.Enabled = False
        Try
            ' Текущая конфигурация камеры для чтения или изменения.
            Dim cfg = ReadLens()
            cfg.byFocusMode = 0
            If cfg.byAutoFocusMode = 0 Then cfg.byAutoFocusMode = 1
            WriteLens(cfg)
            ' Фактические настройки, прочитанные из камеры.
            Dim actual = ReadLens()
            UpdateFocusMode(actual.byFocusMode)
            If actual.byFocusMode <> 0 OrElse actual.byAutoFocusMode = 0 Then
                Throw New InvalidOperationException($"Камера не включила автофокус (режим {actual.byFocusMode}, настройка {actual.byAutoFocusMode})")
            End If
            message.Text = "Ожидание стабилизации фокуса"
            ' Предыдущее измеренное положение фокуса.
            Dim previous = actual.dwFocusPos
            ' Число последовательных неизменных измерений.
            Dim stable As Integer = 0
            ' Признак стабилизации фокуса.
            Dim settled As Boolean = False
            ' Номер измерения положения фокуса.
            For sample As Integer = 1 To 20
                Await System.Threading.Tasks.Task.Delay(500)
                If closed OrElse Not connected OrElse version <> focusCycleVersion Then Return
                actual = ReadLens()
                If actual.byFocusMode <> 0 Then Throw New InvalidOperationException("Режим фокуса изменён во время ожидания")
                If actual.dwFocusPos = previous Then
                    stable += 1
                Else
                    stable = 0
                End If
                previous = actual.dwFocusPos
                If sample >= 6 AndAlso stable >= 4 Then
                    settled = True
                    Exit For
                End If
            Next
            If actual.dwFocusPos < 4096UI OrElse actual.dwFocusPos > 49152UI Then
                Throw New InvalidOperationException($"Камера вернула недопустимое положение фокуса: {actual.dwFocusPos}")
            End If
            ' Передаём последнее измеренное положение при переходе в ручной режим..
            actual.byFocusMode = 1
            actual.byAutoFocusMode = 0
            WriteLens(actual)
            ' Настройки объектива после переключения в ручной режим.
            Dim locked = ReadLens()
            UpdateFocusMode(locked.byFocusMode)
            focusValue.Text = locked.dwFocusPos.ToString()
            If locked.byFocusMode <> 1 Then Throw New InvalidOperationException("Камера не перешла в ручной режим")
            message.Text = If(settled, "Фокус стабилизировался, включён ручной режим", "Время ожидания истекло, включён ручной режим.")
        Catch ex As Exception
            message.Text = ex.Message
            RefreshFocusMode()
        Finally
            focusCycleActive = False
            If Not closed Then autoFocusButton.Enabled = True
        End Try
    End Sub

    ' Периодически сверяем индикатор с режимом, который сообщает камера.
    ' sender — Объект, вызвавший событие.
    ' e — Данные события.
    Private Sub focusModeTimer_Tick(sender As Object, e As EventArgs) Handles focusModeTimer.Tick
        RefreshFocusMode()
    End Sub

    ' Читает режим фокусировки и обновляет индикатор.
    Private Sub RefreshFocusMode()
        If Not connected Then
            focusModeLabel.Text = "Режим: —"
            Return
        End If
        Try
            UpdateFocusMode(ReadLens().byFocusMode)
        Catch ex As Exception
            focusModeLabel.Text = "Режим: неизвестен"
        End Try
    End Sub

    ' Отображает полученный от камеры режим фокусировки.
    ' mode — Код режима фокусировки.
    Private Sub UpdateFocusMode(mode As Byte)
        Select Case mode
            Case 0
                focusModeLabel.Text = "Режим: авто"
            Case 1
                focusModeLabel.Text = "Режим: ручной"
            Case 2
                focusModeLabel.Text = "Режим: полуавто"
            Case Else
                focusModeLabel.Text = $"Режим: {mode}"
        End Select
    End Sub

    ' Уменьшает значение диафрагмы на один шаг.
    ' sender — Объект, вызвавший событие.
    ' e — Данные события.
    Private Sub irisMinus_Click(sender As Object, e As EventArgs) Handles irisMinus.Click
        RunAction(Sub() StepOption(iris, 1, "iris"))
    End Sub

    ' Увеличивает значение диафрагмы на один шаг.
    ' sender — Объект, вызвавший событие.
    ' e — Данные события.
    Private Sub irisPlus_Click(sender As Object, e As EventArgs) Handles irisPlus.Click
        RunAction(Sub() StepOption(iris, -1, "iris"))
    End Sub

    ' Уменьшает выдержку на один шаг.
    ' sender — Объект, вызвавший событие.
    ' e — Данные события.
    Private Sub shutterMinus_Click(sender As Object, e As EventArgs) Handles shutterMinus.Click
        RunAction(Sub() StepOption(shutter, -1, "shutter"))
    End Sub

    ' Увеличивает выдержку на один шаг.
    ' sender — Объект, вызвавший событие.
    ' e — Данные события.
    Private Sub shutterPlus_Click(sender As Object, e As EventArgs) Handles shutterPlus.Click
        RunAction(Sub() StepOption(shutter, 1, "shutter"))
    End Sub

    ' Уменьшает усиление на 0,6 дБ.
    ' sender — Объект, вызвавший событие.
    ' e — Данные события.
    Private Sub gainMinus_Click(sender As Object, e As EventArgs) Handles gainMinus.Click
        RunAction(Sub() StepGain(-0.6D))
    End Sub

    ' Увеличивает усиление на 0,6 дБ.
    ' sender — Объект, вызвавший событие.
    ' e — Данные события.
    Private Sub gainPlus_Click(sender As Object, e As EventArgs) Handles gainPlus.Click
        RunAction(Sub() StepGain(0.6D))
    End Sub

    ' Включает автоматическую экспозицию.
    ' sender — Объект, вызвавший событие.
    ' e — Данные события.
    Private Sub autoExposureButton_Click(sender As Object, e As EventArgs) Handles autoExposureButton.Click
        RunAction(Sub()
                      ' Текущая конфигурация камеры для чтения или изменения.
                      Dim cfg = ReadExposure()
                      cfg.byExposureModeSet = 1
                      WriteExposure(cfg)
                  End Sub)
    End Sub

    ' Движение продолжается, пока кнопка мыши удерживается.
    ' sender — Объект, вызвавший событие.
    ' e — Данные события.
    Private Sub movementButton_MouseDown(sender As Object, e As MouseEventArgs) Handles leftButton.MouseDown, rightButton.MouseDown, upButton.MouseDown, downButton.MouseDown, zoomInButton.MouseDown, zoomOutButton.MouseDown, focusInButton.MouseDown, focusOutButton.MouseDown
        If e.Button <> MouseButtons.Left OrElse Not connected Then Return
        ' Кнопка, вызвавшая событие.
        Dim button = DirectCast(sender, Button)
        ' Код команды SDK.
        Dim command As Integer
        Select Case button.Name
            Case NameOf(leftButton)
                command = 23
            Case NameOf(rightButton)
                command = 24
            Case NameOf(upButton)
                command = 21
            Case NameOf(downButton)
                command = 22
            Case NameOf(zoomInButton)
                command = 12
            Case NameOf(zoomOutButton)
                command = 11
            Case NameOf(focusInButton)
                command = 14
            Case NameOf(focusOutButton)
                command = 13
            Case Else
                Return
        End Select
        StopMove()
        RunAction(Sub()
                      'activeSpeed = CInt(speed.Value)
                      MoveCamera(command, False, activeSpeed)
                      activeCommand = command
                      button.Capture = True
                  End Sub)
    End Sub

    ' Останавливает движение при отпускании кнопки мыши.
    ' sender — Объект, вызвавший событие.
    ' e — Данные события.
    Private Sub movementButton_MouseUp(sender As Object, e As MouseEventArgs) Handles leftButton.MouseUp, rightButton.MouseUp, upButton.MouseUp, downButton.MouseUp, zoomInButton.MouseUp, zoomOutButton.MouseUp, focusInButton.MouseUp, focusOutButton.MouseUp
        StopMove()
    End Sub

    ' Останавливаем движение и при потере захвата мыши.
    ' sender — Объект, вызвавший событие.
    ' e — Данные события.
    Private Sub movementButton_MouseCaptureChanged(sender As Object, e As EventArgs) Handles leftButton.MouseCaptureChanged, rightButton.MouseCaptureChanged, upButton.MouseCaptureChanged, downButton.MouseCaptureChanged, zoomInButton.MouseCaptureChanged, zoomOutButton.MouseCaptureChanged, focusInButton.MouseCaptureChanged, focusOutButton.MouseCaptureChanged
        If Not DirectCast(sender, Button).Capture Then StopMove()
    End Sub

    ' Отправляет команду остановки активного движения.
    Private Sub StopMove()
        If activeCommand < 0 Then Return
        ' Код движения, которое нужно остановить.
        Dim command = activeCommand
        activeCommand = -1
        Try
            MoveCamera(command, True, activeSpeed)
        Catch ex As Exception
            message.Text = ex.Message
        End Try
    End Sub

    ' Форматирует координату в четыре цифры упакованного формата SDK.
    ' value — Значение для преобразования или записи.
    Private Shared Function PositionText(value As UShort) As String
        Return value.ToString("X4", Globalization.CultureInfo.InvariantCulture)
    End Function

    ' Обновляем поля значениями, прочитанными с камеры.
    Private Sub ReadSettings()
        ' Настройки объектива, полученные от камеры.
        Dim lens = ReadLens()
        ' Параметры экспозиции, прочитанные из камеры.
        Dim exposure = ReadExposure()
        focusValue.Text = lens.dwFocusPos.ToString()
        SelectCode(iris, exposure.iIrisSet)
        SelectCode(shutter, CInt(exposure.byShutterSet))
        gain.Text = (exposure.iGainSet / 100D).ToString("0.##", Globalization.CultureInfo.CurrentCulture)
        ' Текущая конфигурация абсолютного положения PTZ.
        Dim ptz = ReadPtz()
        panValue.Text = PositionText(ptz.wPanPos)
        tiltValue.Text = PositionText(ptz.wTiltPos)
        zoomValue.Text = PositionText(ptz.wZoomPos)
        UpdateFocusMode(lens.byFocusMode)
        message.Text = "Настройки прочитаны"
    End Sub

    ' Останавливаем таймер и движение перед освобождением SDK...
    Public Sub Shutdown()
        If closed Then Return
        closed = True
        focusCycleVersion += 1
        focusModeTimer.Stop()
        StopMove()
        Disconnect()
        connected = False
    End Sub

#Region "Работа с Hikvision SDK"
    ' Дескриптор сеанса SDK; −1 означает отсутствие сеанса.
    Private session As Integer = -1
    ' Признак инициализации SDK.
    Private initialized As Boolean
    ' Номер канала управления камерой.
    Private Const Channel As Integer = 1

    ' Инициализируем SDK и открываем сеанс камеры.
    ' address — Адрес камеры или сетевой адрес подключения.
    ' port — Порт подключения к SDK.
    ' user — Имя пользователя камеры.
    ' password — Пароль для подключения к камере.
    Private Sub Connect(address As String, port As Integer, user As String, password As String)
        Disconnect()
        If Not NET_DVR_Init() Then Throw New InvalidOperationException("Ошибка инициализации SDK")
        initialized = True
        Try
            ' Параметры входа в камеру для SDK.
            Dim info As New NET_DVR_USER_LOGIN_INFO With {
                .sDeviceAddress = FixedBytes(address, 129),
                .wPort = CUShort(port),
                .sUserName = FixedBytes(user, 64),
                .sPassword = FixedBytes(password, 64)
            }
            ' Сведения об устройстве, заполняемые SDK.
            Dim device As New NET_DVR_DEVICEINFO_V40()
            session = NET_DVR_Login_V40(info, device)
            If session < 0 Then Throw SdkError("Вход в камеру")
        Catch
            Disconnect()
            Throw
        End Try
    End Sub

    ' SDK ожидает массив фиксированной длины с нулевым окончанием строки.
    ' value — Значение для преобразования или записи.
    ' length — Горизонтальная длина в пикселях.
    Private Shared Function FixedBytes(value As String, length As Integer) As Byte()
        ' Буфер фиксированной длины с нулевым окончанием.
        Dim bytes(length - 1) As Byte
        ' Байты исходной строки в кодировке ASCII.
        Dim source = Encoding.ASCII.GetBytes(value)
        If source.Length >= length Then Throw New ArgumentException("Слишком длинное значение")
        Array.Copy(source, bytes, source.Length)
        Return bytes
    End Function

    ' Формирует исключение с последним кодом ошибки SDK.
    ' operation — Название операции SDK.
    Private Shared Function SdkError(operation As String) As Exception
        Return New InvalidOperationException($"{operation}. Код SDK {NET_DVR_GetLastError()}")
    End Function

    ' Передаём команду начала или остановки движения с заданной скоростью.
    ' command — Код команды SDK.
    ' stopMove — Признак остановки движения.
    ' speed — Скорость движения.
    Private Sub MoveCamera(command As Integer, stopMove As Boolean, speed As Integer)
        RequireSession()
        If speed < 1 OrElse speed > 7 Then Throw New ArgumentOutOfRangeException(NameOf(speed))
        If Not NET_DVR_PTZControlWithSpeed_Other(session, Channel, CUInt(command), If(stopMove, 1UI, 0UI), CUInt(speed)) Then Throw SdkError("PTZ")
    End Sub

    ' Отправляем камере запрос на однократную фокусировку.
    Private Sub OnePushFocus()
        RequireSession()
        ' Hikvision ISAPI uses the spelling "onepushfoucs".
        ' Строка запроса ISAPI.
        Const request As String = "PUT /ISAPI/PTZCtrl/channels/1/onepushfoucs/start"
        ' Размер буферов ответа в байтах.
        Const bufferSize As Integer = 4096
        ' Указатель на строку запроса в неуправляемой памяти.
        Dim url = Marshal.StringToHGlobalAnsi(request)
        ' Буфер ответа камеры в неуправляемой памяти.
        Dim outputBuffer = Marshal.AllocHGlobal(bufferSize)
        ' Буфер статуса запроса в неуправляемой памяти.
        Dim statusBuffer = Marshal.AllocHGlobal(bufferSize)
        Try
            ' Нулевые байты для инициализации буферов.
            Dim zeros(bufferSize - 1) As Byte
            Marshal.Copy(zeros, 0, outputBuffer, bufferSize)
            Marshal.Copy(zeros, 0, statusBuffer, bufferSize)
            ' Передаём SDK адрес команды и буферы для ответа камеры.
            ' Описание входного запроса для SDK.
            Dim input As New NET_DVR_XML_CONFIG_INPUT With {
                .dwSize = CUInt(Marshal.SizeOf(Of NET_DVR_XML_CONFIG_INPUT)()),
                .lpRequestUrl = url,
                .dwRequestUrlLen = CUInt(Encoding.ASCII.GetByteCount(request)),
                .dwRecvTimeOut = 5000UI,
                .byRes = New Byte(31) {}
            }
            ' Описание буферов ответа для SDK.
            Dim output As New NET_DVR_XML_CONFIG_OUTPUT With {
                .dwSize = CUInt(Marshal.SizeOf(Of NET_DVR_XML_CONFIG_OUTPUT)()),
                .lpOutBuffer = outputBuffer,
                .dwOutBufferSize = bufferSize,
                .lpStatusBuffer = statusBuffer,
                .dwStatusSize = bufferSize,
                .byRes = New Byte(31) {}
            }
            If Not NET_DVR_STDXMLConfig(session, input, output) Then Throw SdkError("Однократная фокусировка")
            ' Проверяем статус ответа, если камера его вернула.
            ' Текст ответа камеры.
            Dim response = Marshal.PtrToStringUTF8(statusBuffer)
            If Not String.IsNullOrWhiteSpace(response) Then
                ' XML-документ ответа камеры.
                Dim document = System.Xml.Linq.XDocument.Parse(response)
                ' Элемент XML с кодом статуса.
                Dim statusCode = document.Descendants().FirstOrDefault(Function(element) element.Name.LocalName = "statusCode")
                If statusCode IsNot Nothing AndAlso statusCode.Value <> "1" AndAlso statusCode.Value <> "0" Then
                    ' Элемент XML с уточнением статуса.
                    Dim detail = document.Descendants().FirstOrDefault(Function(element) element.Name.LocalName = "subStatusCode")
                    ' Уточнение причины отказа камеры.
                    Dim description = If(detail Is Nothing, "", detail.Value)
                    Throw New InvalidOperationException($"Камера отклонила однократную фокусировку (код {statusCode.Value}, {description})")
                End If
            End If
        Finally
            Marshal.FreeHGlobal(statusBuffer)
            Marshal.FreeHGlobal(outputBuffer)
            Marshal.FreeHGlobal(url)
        End Try
    End Sub

    ' Чтение и запись абсолютного положения, объектива и экспозиции.
    Private Function ReadPtz() As NET_DVR_PTZPOS
        Return ReadConfig(Of NET_DVR_PTZPOS)(NET_DVR_GET_PTZPOS)
    End Function

    ' Записывает абсолютное положение PTZ.
    ' value — Значение для преобразования или записи.
    Private Sub WritePtz(value As NET_DVR_PTZPOS)
        WriteConfig(NET_DVR_SET_PTZPOS, value)
    End Sub

    ' Читает настройки фокусировки объектива.
    Private Function ReadLens() As NET_DVR_FOCUSMODE_CFG
        ' Настройки объектива, прочитанные из SDK.
        Dim value = ReadConfig(Of NET_DVR_FOCUSMODE_CFG)(3305UI)
        Return value
    End Function

    ' Записывает настройки фокусировки объектива.
    ' value — Значение для преобразования или записи.
    Private Sub WriteLens(value As NET_DVR_FOCUSMODE_CFG)
        WriteConfig(3306UI, value)
    End Sub

    ' Читает настройки экспозиции.
    Private Function ReadExposure() As NET_DVR_AEMODECFG
        Return ReadConfig(Of NET_DVR_AEMODECFG)(3309UI)
    End Function

    ' Записывает настройки экспозиции.
    ' value — Значение для преобразования или записи.
    Private Sub WriteExposure(value As NET_DVR_AEMODECFG)
        WriteConfig(3310UI, value)
    End Sub

    ' Выделяем неуправляемую память для структуры, которую заполняет SDK.
    ' command — Код команды SDK.
    Private Function ReadConfig(Of T As Structure)(command As UInteger) As T
        RequireSession()
        ' Размер структуры в байтах.
        Dim size = Marshal.SizeOf(Of T)()
        ' Указатель на временный буфер неуправляемой памяти.
        Dim buffer = Marshal.AllocHGlobal(size)
        Try
            Marshal.Copy(New Byte(size - 1) {}, 0, buffer, size)
            If GetType(T) Is GetType(NET_DVR_FOCUSMODE_CFG) OrElse GetType(T) Is GetType(NET_DVR_AEMODECFG) Then Marshal.WriteInt32(buffer, size)
            If Not NET_DVR_GetDVRConfig(session, command, Channel, buffer, CUInt(size), Nothing) Then Throw SdkError("Чтение параметров")
            Return Marshal.PtrToStructure(Of T)(buffer)
        Finally
            Marshal.FreeHGlobal(buffer)
        End Try
    End Function

    ' Передаём структуру в SDK и освобождаем выделенную память.
    ' command — Код команды SDK.
    ' value — Значение для преобразования или записи.
    Private Sub WriteConfig(Of T As Structure)(command As UInteger, value As T)
        RequireSession()
        ' Размер структуры в байтах.
        Dim size = Marshal.SizeOf(Of T)()
        ' Указатель на временный буфер неуправляемой памяти.
        Dim buffer = Marshal.AllocHGlobal(size)
        Try
            Marshal.StructureToPtr(value, buffer, False)
            If Not NET_DVR_SetDVRConfig(session, command, Channel, buffer, CUInt(size)) Then Throw SdkError("Запись параметров")
        Finally
            Marshal.DestroyStructure(Of T)(buffer)
            Marshal.FreeHGlobal(buffer)
        End Try
    End Sub

    ' Проверяет наличие открытого сеанса SDK.
    Private Sub RequireSession()
        If session < 0 Then Throw New InvalidOperationException("Сначала подключите SDK")
    End Sub

    ' Закрываем сеанс и завершаем работу SDK, если он был инициализирован.
    Private Sub Disconnect()
        If session >= 0 Then
            NET_DVR_Logout(session)
            session = -1
        End If
        If initialized Then
            NET_DVR_Cleanup()
            initialized = False
        End If
    End Sub


#End Region

#Region "Структуры и константы, не вошедшие в QuickNV.HikvisionNetSDK"
    ' Команды чтения и записи настроек объектива.
    ' Параметры фокусировки
    ' Команда чтения режима фокусировки.
    Private Const NET_DVR_GET_FOCUSMODECFG As UInteger = 3305
    ' Команда записи режима фокусировки.
    Private Const NET_DVR_SET_FOCUSMODECFG As UInteger = 3306
    <StructLayout(LayoutKind.Sequential, Pack:=1)>
    Public Structure NET_DVR_FOCUSMODE_CFG
        Dim dwSize As UInteger           ' Размер структуры
        Dim byFocusMode As Byte          ' Режим фокусировки: 0-автоматический, 1-ручной, 2-полуавтоматический
        Dim byAutoFocusMode As Byte      ' Режим автофокусировки: 0-выкл., 1-режим A, 2-режим B, 3-режим AB, 4-режим C
        Dim wMinFocusDistance As UShort  ' Минимальная дистанция фокусировки, единица CM: 0-авто, 0xffff-бесконечность
        Dim byZoomSpeedLevel As Byte     ' Скорость масштабирования, фактическое значение, диапазон: 1~3
        Dim byFocusSpeedLevel As Byte    ' Скорость фокусировки, фактическое значение, диапазон: 1~3
        Dim byOpticalZoom As Byte        ' Оптический зум, диапазон значений: 0~255
        Dim byDigtitalZoom As Byte       ' Цифровой зум, диапазон значений: 0~255
        Dim fOpticalZoomLevel As Single  ' Оптический зум (значение увеличения), диапазон значений: [1,32], минимальный интервал 0,5, *1000 при взаимодействии с внутренним устройством
        Dim dwFocusPos As UInteger       ' Значение фокусировки, диапазон: [0x1000, 0xC000], это значение является значением координат Sony, это значение используется для внешней унификации, чтобы гарантировать, что внешние значения фокусировки разных объективов преобразуются в пределах этого диапазона (применяется в режиме ручной фокусировки)
        <MarshalAs(UnmanagedType.ByValArray, SizeConst:=56)>
        Dim byRes As Byte()              ' Резерв
    End Structure

    ' Настройки экспозиции, включая диафрагму, выдержку и усиление.
    ' Другие параметры объектива
    ' Команда чтения настроек экспозиции.
    Private Const NET_DVR_GET_AEMODECFG As UInteger = 3309
    ' Команда записи настроек экспозиции.
    Private Const NET_DVR_SET_AEMODECFG As UInteger = 3310

    <StructLayout(LayoutKind.Sequential, Pack:=1)>
    Public Structure NET_DVR_AEMODECFG
        Dim dwSize As UInteger               ' Размер структуры
        Dim iIrisSet As Integer              ' Диафрагма, значение принимается как *100, 0 означает закрытую диафрагму
        Dim iGainSet As Integer              ' Коэффициент усиления (компенсация экспозиции, используемая для регулировки усиления в режиме ручной экспозиции) — это фактическое значение, умноженное на 100, и может быть отрицательным.
        Dim iGainLimit As Integer            ' Предел усиления (компенсация экспозиции, используемая для регулировки предела усиления в режиме ручной экспозиции) — это фактическое значение, умноженное на 100, и может быть отрицательным значением.
        Dim iExposureCompensate As Integer   ' Компенсация экспозиции — это фактическое значение * 100, например, 1050 представляет 10,5 дБ, -750 представляет -7,5 дБ.
        Dim byExposureModeSet As Byte        ' Режим экспозиции купольной камеры: 0-ручной режим, 1-автоматическая экспозиция, 2-приоритет диафрагмы, 3-приоритет выдержки, 4-приоритет усиления
        Dim byShutterSet As Byte             ' Уровень затвора: 0-выкл., 1-авто x1, 2-авто x2, 3-авто x4, 4-авто x8, 5-авто x16, 6-авто x32, 7-авто x64, 8-авто x128, 9-1/1, 10-1/2, 11-1/3, 12-1/4, 13-1/6, 14-1/8, 15-1/12, 16-1/15, 17-1/25 ，18-1/30，19-1/50，20-1/60，21-1/75，22-1/90，23-1/100，24-1/120，25-1/125， 26 -1/150, 27-1/180, 28-1/200, 29-1 /215, 30-1/250, 31-1/300, 32-1/350, 33-1/425, 34-1/500, 35-1/600, 36-1/725, 37-1/1000 ，38-1/1250，39-1500,40-1/1750，41-1/2000，42-1/2500，43-3000,44-1/3500，45-1/4000，46-1/6000 ，47-1/10000，48-1/30000，49-1/100000，50-1/175，51-1/195，52-1/225，53-1/230
        Dim byImageStabilizeLevel As Byte    ' Уровень защиты от сотрясений, диапазон значений: 0~3
        Dim byCameraIrCorrect As Byte        ' Инфракрасная коррекция: 0-выкл., 1-вкл., 2-автоматическая
        Dim byHighSensitivity As Byte        ' Настройка высокой чувствительности: 0-выкл., 1-вкл.
        Dim byInitializeLens As Byte         ' Инициализация объектива: 0-выкл, 1-вкл
        Dim byChromaSuppress As Byte         ' Подавление цвета, диапазон значений: 0~255
        Dim byMaxShutterSet As Byte          ' Максимальная скорость затвора, значение индекса такое же, как у ShutterSet (эффективно в режиме автоматической экспозиции)
        Dim byMinShutterSet As Byte          ' Минимальная выдержка, значение индекса такое же, как у ShutterSet (эффективно в режиме автоматической экспозиции)
        Dim byMaxIrisSet As Byte             ' Максимальное предельное значение диафрагмы (действует в режиме автоматической экспозиции), диапазон значений: [0,100]
        Dim byMinIrisSet As Byte             ' Минимальное предельное значение диафрагмы (действует в режиме автоматической экспозиции), диапазон значений: [0,100]
        Dim byExposureLevel As Byte          ' Уровень экспозиции (действителен, когда режим экспозиции — автоматический, приоритет диафрагмы, приоритет выдержки), диапазон значений: уровень 1~5, по умолчанию — 4 (для совместимости со старыми версиями, когда этот байт равен 0, по умолчанию используется уровень экспозиции 1)
        <MarshalAs(UnmanagedType.ByValArray, SizeConst:=60)>
        Dim byRes2 As Byte()                 ' Резерв
    End Structure
#End Region
End Class



