Imports System.Windows.Forms

' Окно размещает пользовательский контрол управления камерой.
Public Class CameraControlForm
    Inherits Form

    ' Создаёт экземпляр и выполняет начальную настройку.
    Public Sub New()
        InitializeComponent()
    End Sub

    ' Передаём контролу параметры подключения из основной формы.
    ' ip — IPv4-адрес камеры.
    ' login — Имя пользователя камеры.
    ' pass — Пароль камеры.
    Public Sub New(ip As String, login As String, pass As String)
        Me.New()
        cameraPanel.Configure(ip, login, pass)
    End Sub

End Class


