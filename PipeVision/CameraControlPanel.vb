Imports System.Runtime.InteropServices
Imports System.Text
Imports QuickNV.HikvisionNetSDK.Defines
Imports QuickNV.HikvisionNetSDK.Methods
Imports System.Windows.Forms
Imports System.Drawing

Public Class CameraControlPanel
    Inherits UserControl


    Private address As String
    Private user As String
    Private password As String
    Private activeCommand As Integer = -1
    Private activeSpeed As Integer
    Private connected As Boolean
    Private closed As Boolean

    ' Создаём элементы из дизайнера и заполняем списки значениями SDK.
    Public Sub New()
        InitializeComponent()
        PopulateOptions()
    End Sub

    Public Sub Configure(ip As String, login As String, pass As String)
        address = ip
        user = login
        password = pass
    End Sub

    Private NotInheritable Class SettingOption
        Public ReadOnly Code As Integer
        Private ReadOnly caption As String

        Public Sub New(value As Integer, label As String)
            Code = value
            caption = label
        End Sub

        Public Overrides Function ToString() As String
            Return caption
        End Function
    End Class

    ' Сопоставляем понятные подписи с кодами диафрагмы и выдержки.
    Private Sub PopulateOptions()
        Dim irisCodes As Integer() = {160, 200, 240, 280, 340, 400, 480, 560, 680, 960, 1100, 1400, 1600, 1900, 2200}
        For Each code In irisCodes
            iris.Items.Add(New SettingOption(code, $"f/{(code / 100.0).ToString("0.##", Globalization.CultureInfo.InvariantCulture)}"))
        Next
        Dim captions As String() = {"Выкл.", "авто ×1", "авто ×2", "авто ×4", "авто ×8", "авто ×16", "авто ×32", "авто ×64", "авто ×128", "1/1", "1/2", "1/3", "1/4", "1/6", "1/8", "1/12", "1/15", "1/25", "1/30", "1/50", "1/60", "1/75", "1/90", "1/100", "1/120", "1/125", "1/150", "1/180", "1/200", "1/215", "1/250", "1/300", "1/350", "1/425", "1/500", "1/600", "1/725", "1/1000", "1/1250", "1/1500", "1/1750", "1/2000", "1/2500", "1/3000", "1/3500", "1/4000", "1/6000", "1/10000", "1/30000", "1/100000", "1/175", "1/195", "1/225", "1/230"}
        Dim shutterOrder = Enumerable.Range(0, 27).Concat({50, 27, 51, 28, 29, 52, 53}).Concat(Enumerable.Range(30, 20))
        For Each code In shutterOrder
            shutter.Items.Add(New SettingOption(code, captions(code)))
        Next
    End Sub

    ' Показываем значение камеры, даже если его нет в стандартном списке.
    Private Shared Sub SelectCode(box As ComboBox, code As Integer)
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
    Private Sub StepOption(box As ComboBox, direction As Integer, setting As String)
        If box.SelectedIndex < 0 Then
            Dim cfg = ReadExposure()
            SelectCode(box, If(setting = "iris", cfg.iIrisSet, CInt(cfg.byShutterSet)))
        End If
        Dim nextIndex = Math.Clamp(box.SelectedIndex + direction, 0, box.Items.Count - 1)
        If nextIndex = box.SelectedIndex Then Return
        box.SelectedIndex = nextIndex
        ApplyExposure(setting)
    End Sub

    ' Шаг усиления задаётся в дБ. В SDK значение передаётся в сотых долях дБ.
    Private Sub StepGain(delta As Decimal)
        Dim value As Decimal
        If Not Decimal.TryParse(gain.Text, Globalization.NumberStyles.Number, Globalization.CultureInfo.CurrentCulture, value) Then
            value = ReadExposure().iGainSet / 100D
        End If
        value = Math.Clamp(value + delta, -60D, 60D)
        gain.Text = value.ToString("0.##", Globalization.CultureInfo.CurrentCulture)
        ApplyExposure("gain")
    End Sub

    ' При изменении одного параметра сохраняем остальные настройки экспозиции.
    Private Sub ApplyExposure(setting As String)
        Dim cfg = ReadExposure()
        Select Case setting
            Case "iris"
                If iris.SelectedItem Is Nothing Then Throw New InvalidOperationException("Выберите диафрагму")
                cfg.iIrisSet = DirectCast(iris.SelectedItem, SettingOption).Code
            Case "shutter"
                If shutter.SelectedItem Is Nothing Then Throw New InvalidOperationException("Выберите выдержку")
                cfg.byShutterSet = CByte(DirectCast(shutter.SelectedItem, SettingOption).Code)
            Case "gain"
                Dim value As Decimal
                If Not Decimal.TryParse(gain.Text, Globalization.NumberStyles.Number, Globalization.CultureInfo.CurrentCulture, value) OrElse value < -60D OrElse value > 60D Then
                    Throw New ArgumentException("Усиление должно быть числом от -60 до 60 дБ")
                End If
                cfg.iGainSet = CInt(Decimal.Round(value * 100D))
        End Select
        cfg.byExposureModeSet = 0
        WriteExposure(cfg)
        message.Text = "Экспозиция применена"
    End Sub


    ' Общая обработка ошибок для действий, выполняемых кнопками.
    Private Sub RunAction(action As Action)
        Try
            action()
        Catch ex As Exception
            message.Text = ex.Message
        End Try
    End Sub

    Private Sub loginButton_Click(sender As Object, e As EventArgs) Handles loginButton.Click
        RunAction(Sub()
                      focusCycleVersion += 1
                      connected = False
                      focusModeTimer.Stop()
                      focusModeLabel.Text = "Режим: —"
                      Connect(address, CInt(port.Value), user, password)
                      Try
                          ' При подключении фиксируем текущее положение объектива в ручном режиме.
                          Dim lens = ReadLens()
                          If lens.byFocusMode <> 1 OrElse lens.byAutoFocusMode <> 0 Then
                              lens.byFocusMode = 1
                              lens.byAutoFocusMode = 0
                              WriteLens(lens)
                          End If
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

    Private Sub readButton_Click(sender As Object, e As EventArgs) Handles readButton.Click
        RunAction(AddressOf ReadSettings)
    End Sub

    Private Sub panApply_Click(sender As Object, e As EventArgs) Handles panApply.Click
        RunAction(Sub() ApplyPosition(panValue, 2))
    End Sub

    Private Sub tiltApply_Click(sender As Object, e As EventArgs) Handles tiltApply.Click
        RunAction(Sub() ApplyPosition(tiltValue, 3))
    End Sub

    Private Sub zoomApply_Click(sender As Object, e As EventArgs) Handles zoomApply.Click
        RunAction(Sub() ApplyPosition(zoomValue, 4))
    End Sub

    ' Применение значения фокуса переводит объектив в ручной режим.
    Private Sub focusButton_Click(sender As Object, e As EventArgs) Handles focusButton.Click
        focusCycleVersion += 1
        RunAction(Sub()
                      Dim position As UInteger
                      If Not UInteger.TryParse(focusValue.Text, position) OrElse position < 4096UI OrElse position > 49152UI Then
                          Throw New ArgumentException("Фокус должен быть от 4096 до 49152")
                      End If
                      Dim cfg = ReadLens()
                      cfg.byFocusMode = 1
                      cfg.byAutoFocusMode = 0
                      cfg.dwFocusPos = position
                      WriteLens(cfg)
                      RefreshFocusMode()
                      message.Text = "Ручной фокус применён"
                  End Sub)
    End Sub

    Private focusCycleVersion As Integer
    Private focusCycleActive As Boolean

    ' После включения автофокуса ждём стабилизации показаний объектива.
    ' SDK не сообщает о завершении фокусировки, поэтому ожидание ограничено по времени.
    Private Async Sub autoFocusButton_Click(sender As Object, e As EventArgs) Handles autoFocusButton.Click
        If focusCycleActive Then Return
        focusCycleActive = True
        focusCycleVersion += 1
        Dim version = focusCycleVersion
        autoFocusButton.Enabled = False
        Try
            Dim cfg = ReadLens()
            cfg.byFocusMode = 0
            If cfg.byAutoFocusMode = 0 Then cfg.byAutoFocusMode = 1
            WriteLens(cfg)
            Dim actual = ReadLens()
            UpdateFocusMode(actual.byFocusMode)
            If actual.byFocusMode <> 0 OrElse actual.byAutoFocusMode = 0 Then
                Throw New InvalidOperationException($"Камера не включила автофокус (режим {actual.byFocusMode}, настройка {actual.byAutoFocusMode})")
            End If
            message.Text = "Ожидание стабилизации фокуса"
            Dim previous = actual.dwFocusPos
            Dim stable As Integer = 0
            Dim settled As Boolean = False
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
    Private Sub focusModeTimer_Tick(sender As Object, e As EventArgs) Handles focusModeTimer.Tick
        RefreshFocusMode()
    End Sub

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

    Private Sub irisApply_Click(sender As Object, e As EventArgs) Handles irisApply.Click
        RunAction(Sub() ApplyExposure("iris"))
    End Sub

    Private Sub shutterApply_Click(sender As Object, e As EventArgs) Handles shutterApply.Click
        RunAction(Sub() ApplyExposure("shutter"))
    End Sub

    Private Sub gainApply_Click(sender As Object, e As EventArgs) Handles gainApply.Click
        RunAction(Sub() ApplyExposure("gain"))
    End Sub

    Private Sub irisMinus_Click(sender As Object, e As EventArgs) Handles irisMinus.Click
        RunAction(Sub() StepOption(iris, 1, "iris"))
    End Sub

    Private Sub irisPlus_Click(sender As Object, e As EventArgs) Handles irisPlus.Click
        RunAction(Sub() StepOption(iris, -1, "iris"))
    End Sub

    Private Sub shutterMinus_Click(sender As Object, e As EventArgs) Handles shutterMinus.Click
        RunAction(Sub() StepOption(shutter, -1, "shutter"))
    End Sub

    Private Sub shutterPlus_Click(sender As Object, e As EventArgs) Handles shutterPlus.Click
        RunAction(Sub() StepOption(shutter, 1, "shutter"))
    End Sub

    Private Sub gainMinus_Click(sender As Object, e As EventArgs) Handles gainMinus.Click
        RunAction(Sub() StepGain(-0.6D))
    End Sub

    Private Sub gainPlus_Click(sender As Object, e As EventArgs) Handles gainPlus.Click
        RunAction(Sub() StepGain(0.6D))
    End Sub

    Private Sub autoExposureButton_Click(sender As Object, e As EventArgs) Handles autoExposureButton.Click
        RunAction(Sub()
                      Dim cfg = ReadExposure()
                      cfg.byExposureModeSet = 1
                      WriteExposure(cfg)
                  End Sub)
    End Sub

    ' Движение продолжается, пока кнопка мыши удерживается.
    Private Sub movementButton_MouseDown(sender As Object, e As MouseEventArgs) Handles leftButton.MouseDown, rightButton.MouseDown, upButton.MouseDown, downButton.MouseDown, zoomInButton.MouseDown, zoomOutButton.MouseDown, focusInButton.MouseDown, focusOutButton.MouseDown
        If e.Button <> MouseButtons.Left OrElse Not connected Then Return
        Dim button = DirectCast(sender, Button)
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
                      activeSpeed = CInt(speed.Value)
                      MoveCamera(command, False, activeSpeed)
                      activeCommand = command
                      button.Capture = True
                  End Sub)
    End Sub

    Private Sub movementButton_MouseUp(sender As Object, e As MouseEventArgs) Handles leftButton.MouseUp, rightButton.MouseUp, upButton.MouseUp, downButton.MouseUp, zoomInButton.MouseUp, zoomOutButton.MouseUp, focusInButton.MouseUp, focusOutButton.MouseUp
        StopMove()
    End Sub

    ' Останавливаем движение и при потере захвата мыши.
    Private Sub movementButton_MouseCaptureChanged(sender As Object, e As EventArgs) Handles leftButton.MouseCaptureChanged, rightButton.MouseCaptureChanged, upButton.MouseCaptureChanged, downButton.MouseCaptureChanged, zoomInButton.MouseCaptureChanged, zoomOutButton.MouseCaptureChanged, focusInButton.MouseCaptureChanged, focusOutButton.MouseCaptureChanged
        If Not DirectCast(sender, Button).Capture Then StopMove()
    End Sub

    Private Sub StopMove()
        If activeCommand < 0 Then Return
        Dim command = activeCommand
        activeCommand = -1
        Try
            MoveCamera(command, True, activeSpeed)
        Catch ex As Exception
            message.Text = ex.Message
        End Try
    End Sub

    ' Координаты PTZ передаются в упакованном десятичном формате SDK.
    Private Sub ApplyPosition(field As TextBox, action As UShort)
        Dim position As Integer
        Dim minimum As Integer = If(action = 4US, 10, 0)
        Dim maximum As Integer = If(action = 4US, 1600, 3599)
        If Not Integer.TryParse(field.Text, position) OrElse position < minimum OrElse position > maximum Then
            Throw New ArgumentException($"Введите значение от {minimum} до {maximum}")
        End If
        Dim packed = Convert.ToUInt16(position.ToString("D4"), 16)
        Dim ptz = ReadPtz()
        ptz.wAction = action
        Select Case action
            Case 2US
                ptz.wPanPos = packed
            Case 3US
                ptz.wTiltPos = packed
            Case 4US
                ptz.wZoomPos = packed
        End Select
        WritePtz(ptz)
        message.Text = "Позиция применена"
    End Sub

    Private Shared Function PositionText(value As UShort) As String
        Return value.ToString("X4", Globalization.CultureInfo.InvariantCulture)
    End Function

    ' Обновляем поля значениями, прочитанными с камеры.
    Private Sub ReadSettings()
        Dim lens = ReadLens()
        Dim exposure = ReadExposure()
        focusValue.Text = lens.dwFocusPos.ToString()
        SelectCode(iris, exposure.iIrisSet)
        SelectCode(shutter, CInt(exposure.byShutterSet))
        gain.Text = (exposure.iGainSet / 100D).ToString("0.##", Globalization.CultureInfo.CurrentCulture)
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
    Private session As Integer = -1
    Private initialized As Boolean
    Private Const Channel As Integer = 1

    ' Инициализируем SDK и открываем сеанс камеры.
    Private Sub Connect(address As String, port As Integer, user As String, password As String)
        Disconnect()
        If Not NET_DVR_Init() Then Throw New InvalidOperationException("Ошибка инициализации SDK")
        initialized = True
        Try
            Dim info As New NET_DVR_USER_LOGIN_INFO With {
                .sDeviceAddress = FixedBytes(address, 129),
                .wPort = CUShort(port),
                .sUserName = FixedBytes(user, 64),
                .sPassword = FixedBytes(password, 64)
            }
            Dim device As New NET_DVR_DEVICEINFO_V40()
            session = NET_DVR_Login_V40(info, device)
            If session < 0 Then Throw SdkError("Вход в камеру")
        Catch
            Disconnect()
            Throw
        End Try
    End Sub

    ' SDK ожидает массив фиксированной длины с нулевым окончанием строки.
    Private Shared Function FixedBytes(value As String, length As Integer) As Byte()
        Dim bytes(length - 1) As Byte
        Dim source = Encoding.ASCII.GetBytes(value)
        If source.Length >= length Then Throw New ArgumentException("Слишком длинное значение")
        Array.Copy(source, bytes, source.Length)
        Return bytes
    End Function

    Private Shared Function SdkError(operation As String) As Exception
        Return New InvalidOperationException($"{operation}. Код SDK {NET_DVR_GetLastError()}")
    End Function

    ' Передаём команду начала или остановки движения с заданной скоростью.
    Private Sub MoveCamera(command As Integer, stopMove As Boolean, speed As Integer)
        RequireSession()
        If speed < 1 OrElse speed > 7 Then Throw New ArgumentOutOfRangeException(NameOf(speed))
        If Not NET_DVR_PTZControlWithSpeed_Other(session, Channel, CUInt(command), If(stopMove, 1UI, 0UI), CUInt(speed)) Then Throw SdkError("PTZ")
    End Sub

    ' Отправляем камере запрос на однократную фокусировку.
    Private Sub OnePushFocus()
        RequireSession()
        ' Hikvision ISAPI uses the spelling "onepushfoucs".
        Const request As String = "PUT /ISAPI/PTZCtrl/channels/1/onepushfoucs/start"
        Const bufferSize As Integer = 4096
        Dim url = Marshal.StringToHGlobalAnsi(request)
        Dim outputBuffer = Marshal.AllocHGlobal(bufferSize)
        Dim statusBuffer = Marshal.AllocHGlobal(bufferSize)
        Try
            Dim zeros(bufferSize - 1) As Byte
            Marshal.Copy(zeros, 0, outputBuffer, bufferSize)
            Marshal.Copy(zeros, 0, statusBuffer, bufferSize)
            ' Передаём SDK адрес команды и буферы для ответа камеры.
            Dim input As New NET_DVR_XML_CONFIG_INPUT With {
                .dwSize = CUInt(Marshal.SizeOf(Of NET_DVR_XML_CONFIG_INPUT)()),
                .lpRequestUrl = url,
                .dwRequestUrlLen = CUInt(Encoding.ASCII.GetByteCount(request)),
                .dwRecvTimeOut = 5000UI,
                .byRes = New Byte(31) {}
            }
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
            Dim response = Marshal.PtrToStringUTF8(statusBuffer)
            If Not String.IsNullOrWhiteSpace(response) Then
                Dim document = System.Xml.Linq.XDocument.Parse(response)
                Dim statusCode = document.Descendants().FirstOrDefault(Function(element) element.Name.LocalName = "statusCode")
                If statusCode IsNot Nothing AndAlso statusCode.Value <> "1" AndAlso statusCode.Value <> "0" Then
                    Dim detail = document.Descendants().FirstOrDefault(Function(element) element.Name.LocalName = "subStatusCode")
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

    Private Sub WritePtz(value As NET_DVR_PTZPOS)
        WriteConfig(NET_DVR_SET_PTZPOS, value)
    End Sub

    Private Function ReadLens() As NET_DVR_FOCUSMODE_CFG
        Dim value = ReadConfig(Of NET_DVR_FOCUSMODE_CFG)(3305UI)
        Return value
    End Function

    Private Sub WriteLens(value As NET_DVR_FOCUSMODE_CFG)
        WriteConfig(3306UI, value)
    End Sub

    Private Function ReadExposure() As NET_DVR_AEMODECFG
        Return ReadConfig(Of NET_DVR_AEMODECFG)(3309UI)
    End Function

    Private Sub WriteExposure(value As NET_DVR_AEMODECFG)
        WriteConfig(3310UI, value)
    End Sub

    ' Выделяем неуправляемую память для структуры, которую заполняет SDK.
    Private Function ReadConfig(Of T As Structure)(command As UInteger) As T
        RequireSession()
        Dim size = Marshal.SizeOf(Of T)()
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
    Private Sub WriteConfig(Of T As Structure)(command As UInteger, value As T)
        RequireSession()
        Dim size = Marshal.SizeOf(Of T)()
        Dim buffer = Marshal.AllocHGlobal(size)
        Try
            Marshal.StructureToPtr(value, buffer, False)
            If Not NET_DVR_SetDVRConfig(session, command, Channel, buffer, CUInt(size)) Then Throw SdkError("Запись параметров")
        Finally
            Marshal.DestroyStructure(Of T)(buffer)
            Marshal.FreeHGlobal(buffer)
        End Try
    End Sub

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
    Private Const NET_DVR_GET_FOCUSMODECFG As UInteger = 3305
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
    Private Const NET_DVR_GET_AEMODECFG As UInteger = 3309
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



