Imports System.Drawing
Imports System.Windows.Forms
Imports System.Threading
Imports System.Threading.Tasks
Imports Emgu.CV
Imports Emgu.CV.CvEnum
Imports Emgu.CV.Structure
Imports Emgu.CV.Util

' Основная форма принимает видеопоток и показывает обработанные кадры.
Public Class MainForm
    Inherits Form

    ' Эти поля координируют остановку фонового чтения и обновление интерфейса.
    Private cancellation As CancellationTokenSource
    Private running As Task
    Private pendingFrame As Integer
    Private showContours As Integer = 1
    Private closeRequested As Boolean

    Public Sub New()
        InitializeComponent()
    End Sub

    ' Открываем форму управления с параметрами подключения основной формы.
    Private Sub cameraButton_Click(sender As Object, e As EventArgs) Handles cameraButton.Click
        Using window As New CameraControlForm(ip.Text.Trim(), username.Text, password.Text)
            window.ShowDialog(Me)
        End Using
    End Sub

    ' Запрашиваем остановку фонового чтения видеопотока.
    Private Sub stopButton_Click(sender As Object, e As EventArgs) Handles stopButton.Click
        If cancellation IsNot Nothing Then
            status.Text = "Остановка..."
            cancellation.Cancel()
        End If
    End Sub

    ' Фоновый поток читает этот флаг при обработке очередного кадра.
    Private Sub contours_CheckedChanged(sender As Object, e As EventArgs) Handles contours.CheckedChanged
        Interlocked.Exchange(showContours, If(contours.Checked, 1, 0))
    End Sub

    ' Проверяем адрес и запускаем чтение RTSP в фоновом потоке.
    Private Async Sub connectButton_Click(sender As Object, e As EventArgs) Handles connectButton.Click
        If cancellation IsNot Nothing Then Return
        Dim address As System.Net.IPAddress = Nothing
        If Not System.Net.IPAddress.TryParse(ip.Text.Trim(), address) OrElse address.AddressFamily <> System.Net.Sockets.AddressFamily.InterNetwork Then
            status.Text = "Некорректный IPv4"
            Return
        End If
        Dim url = $"rtsp://{Uri.EscapeDataString(username.Text)}:{Uri.EscapeDataString(password.Text)}@{address}:554/Streaming/Channels/101"
        cancellation = New CancellationTokenSource()
        Dim token = cancellation.Token
        connectButton.Enabled = False
        stopButton.Enabled = True
        status.Text = "Подключение..."
        Try
            running = Task.Run(Sub() ReadCamera(url, token))
            Await running
            status.Text = "Отключено"
        Catch ex As Exception
            status.Text = "Ошибка открытия или чтения потока"
        Finally
            cancellation.Dispose()
            cancellation = Nothing
            running = Nothing
            connectButton.Enabled = True
            stopButton.Enabled = False
        End Try
    End Sub

    ' Читаем кадры через Emgu CV и передаём изображения в поток интерфейса.
    Private Sub ReadCamera(url As String, token As CancellationToken)
        Using capture As New VideoCapture(url, VideoCapture.API.Ffmpeg), frame As New Mat()
            If Not capture.IsOpened Then Throw New InvalidOperationException("Не удалось открыть поток")
            While Not token.IsCancellationRequested
                If Not capture.Read(frame) OrElse frame.IsEmpty Then Throw New InvalidOperationException("Поток прерван")
                ' Не ставим новые кадры в очередь, пока предыдущий ожидает показа.
                If Interlocked.CompareExchange(pendingFrame, 1, 0) <> 0 Then Continue While
                Dim bitmap As Bitmap = Nothing
                Try
                    If Volatile.Read(showContours) = 1 Then DrawContours(frame)
                    bitmap = frame.ToBitmap()
                    Dim image = bitmap
                    ' PictureBox обновляется в потоке интерфейса. Старое изображение освобождаем.
                    BeginInvoke(New Action(Of Bitmap, CancellationToken)(AddressOf DisplayFrame), image, token)
                Catch
                    If bitmap IsNot Nothing Then bitmap.Dispose()
                    Interlocked.Exchange(pendingFrame, 0)
                    Throw
                End Try
            End While
        End Using
    End Sub

    ' Показываем кадр в потоке интерфейса и освобождаем предыдущее изображение.
    Private Sub DisplayFrame(image As Bitmap, token As CancellationToken)
        Try
            If token.IsCancellationRequested OrElse closeRequested Then
                image.Dispose()
            Else
                Dim old = video.Image
                video.Image = image
                If old IsNot Nothing Then old.Dispose()
                status.Text = $"{image.Width} × {image.Height}"
            End If
        Finally
            Interlocked.Exchange(pendingFrame, 0)
        End Try
    End Sub
    ' Выделяем границы и подписываем размеры ограничивающих прямоугольников в пикселях.
    Private Shared Sub DrawContours(frame As Mat)
        Using gray As New Mat(), edges As New Mat(), found As New VectorOfVectorOfPoint()
            ' Переводим кадр в оттенки серого, сглаживаем и выделяем границы.
            CvInvoke.CvtColor(frame, gray, ColorConversion.Bgr2Gray)
            CvInvoke.GaussianBlur(gray, gray, New Size(5, 5), 0)
            CvInvoke.Canny(gray, edges, 60, 150)
            CvInvoke.FindContours(edges, found, Nothing, RetrType.External, ChainApproxMethod.ChainApproxSimple)
            ' Отбрасываем мелкие контуры и рисуем оставшиеся на исходном кадре.
            For i As Integer = 0 To found.Size - 1
                Using contour As VectorOfPoint = found(i)
                    If CvInvoke.ContourArea(contour) < 500 Then Continue For
                    Dim rect = CvInvoke.BoundingRectangle(contour)
                    CvInvoke.Rectangle(frame, rect, New MCvScalar(0, 255, 0), 2)
                    CvInvoke.PutText(frame, $"{rect.Width}x{rect.Height} px", New Point(rect.X, Math.Max(15, rect.Y - 4)), HersheyFonts.Simplex, 0.5, New MCvScalar(0, 255, 0), 1)
                End Using
            Next
        End Using
    End Sub

    ' При закрытии сначала останавливаем чтение, затем освобождаем изображение.
    Private Async Sub MainForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If cancellation IsNot Nothing Then
            e.Cancel = True
            If closeRequested Then Return
            closeRequested = True
            cancellation.Cancel()
            Try
                If running IsNot Nothing Then Await running
            Catch ex As Exception
            End Try
            ' Даём обработчику подключения освободить ресурсы.
            Await Task.Yield()
            Close()
            Return
        End If
        If video.Image IsNot Nothing Then video.Image.Dispose()
    End Sub
End Class




