Imports System.Windows.Forms

' Окно размещает пользовательский контрол управления камерой.
Public Class CameraControlForm
    Inherits Form

    Public Sub New()
        InitializeComponent()
    End Sub

    ' Передаём контролу параметры подключения из основной формы.
    Public Sub New(ip As String, login As String, pass As String)
        Me.New()
        cameraPanel.Configure(ip, login, pass)
    End Sub


End Class


