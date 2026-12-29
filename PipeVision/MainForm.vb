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
    Private showContour1 As Integer = 1
    Private showContour2 As Integer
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

    ' Независимые флаги позволяют включать оба способа отображения одновременно.
    Private Sub contours_CheckedChanged(sender As Object, e As EventArgs) Handles contour1.CheckedChanged, contour2.CheckedChanged
        Interlocked.Exchange(showContour1, If(contour1.Checked, 1, 0))
        Interlocked.Exchange(showContour2, If(contour2.Checked, 1, 0))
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
                    Dim rectangles = Volatile.Read(showContour1) = 1
                    Dim quadrilaterals = Volatile.Read(showContour2) = 1
                    If rectangles OrElse quadrilaterals Then DrawContours(frame, rectangles, quadrilaterals)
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
    ' Выделяем границы один раз для обоих режимов обработки кадра.
    Private Shared Sub DrawContours(frame As Mat, rectangles As Boolean, quadrilaterals As Boolean)
        Using gray As New Mat(), edges As New Mat(), found As New VectorOfVectorOfPoint()
            CvInvoke.CvtColor(frame, gray, ColorConversion.Bgr2Gray)
            CvInvoke.GaussianBlur(gray, gray, New Size(5, 5), 0)
            CvInvoke.Canny(gray, edges, 60, 150)
            CvInvoke.FindContours(edges, found, Nothing, RetrType.External, ChainApproxMethod.ChainApproxSimple)
            For i As Integer = 0 To found.Size - 1
                Using contour As VectorOfPoint = found(i)
                    If CvInvoke.ContourArea(contour) < 500 Then Continue For
                    If rectangles Then
                        Dim rect = CvInvoke.BoundingRectangle(contour)
                        Dim yellow As New MCvScalar(0, 255, 255)
                        CvInvoke.Rectangle(frame, rect, yellow, 2)
                        CvInvoke.PutText(frame, $"{rect.Width}x{rect.Height} px", New Point(rect.X, Math.Max(15, rect.Y - 4)), HersheyFonts.Simplex, 0.5, yellow, 1)
                    End If
                    If quadrilaterals Then DrawQuadrilateral(frame, contour)
                End Using
            Next
        End Using
    End Sub

    ' Подбираем четырёхугольник с учётом пропорций объекта.
    Private Shared Sub DrawQuadrilateral(frame As Mat, contour As VectorOfPoint)
        Using polygon As New VectorOfPoint()
            ' Для длинных объектов масштабируем допуск по короткой стороне, чтобы сохранить углы.
            Dim box = CvInvoke.MinAreaRect(contour)
            Dim shortSide As Double = Math.Min(box.Size.Width, box.Size.Height)
            Dim area = CvInvoke.ContourArea(contour)
            Dim bestError As Double = Double.PositiveInfinity
            Dim points As Point() = Nothing
            For Each fraction As Double In New Double() {0.005, 0.01, 0.02, 0.03, 0.05, 0.08, 0.12, 0.18, 0.25, 0.35, 0.5, 0.7}
                CvInvoke.ApproxPolyDP(contour, polygon, Math.Max(0.5, shortSide * fraction), True)
                If polygon.Size <> 4 Then Continue For
                Dim candidateArea = CvInvoke.ContourArea(polygon)
                If candidateArea < 500 Then Continue For
                ' Выбираем четырёхугольник с наименьшим отклонением площади от исходного контура.
                Dim errorValue = Math.Abs(candidateArea - area) / area
                If errorValue < bestError Then
                    bestError = errorValue
                    points = polygon.ToArray()
                End If
            Next
            If points Is Nothing OrElse bestError > 0.15 Then Return
            ' Из двух пар противоположных рёбер выбираем более вертикальную пару.
            Dim firstPair = VerticalScore(points(0), points(1)) + VerticalScore(points(2), points(3))
            Dim secondPair = VerticalScore(points(1), points(2)) + VerticalScore(points(3), points(0))
            Dim start As Integer = If(firstPair >= secondPair, 0, 1)
            Dim a = points(start)
            Dim b = points((start + 1) Mod 4)
            Dim c = points((start + 2) Mod 4)
            Dim d = points((start + 3) Mod 4)
            ' Первая ширина относится к левой стороне, вторая к правой.
            Dim leftTop = a
            Dim leftBottom = b
            Dim rightTop = c
            Dim rightBottom = d
            If CDbl(a.X) + b.X > CDbl(c.X) + d.X Then
                leftTop = c
                leftBottom = d
                rightTop = a
                rightBottom = b
            End If
            Dim width1 = Math.Abs(leftTop.Y - leftBottom.Y)
            Dim width2 = Math.Abs(rightTop.Y - rightBottom.Y)
            ' Длина измеряется по горизонтали между серединами боковых рёбер.
            Dim length = CInt(Math.Round(Math.Abs((CDbl(rightTop.X) + rightBottom.X - leftTop.X - leftBottom.X) / 2)))
            Dim green As New MCvScalar(0, 255, 0)
            For index As Integer = 0 To 3
                CvInvoke.Line(frame, points(index), points((index + 1) Mod 4), green, 2)
            Next
            Dim lowerLeft = If(leftTop.Y >= leftBottom.Y, leftTop, leftBottom)
            ' Координата текста задаёт базовую линию, поэтому добавляем высоту букв и отступ.
            Dim caption = $"{width1} x {length} x {width2}"
            Dim textHeight As Integer = 0
            Dim textSize = CvInvoke.GetTextSize(caption, HersheyFonts.Simplex, 0.5, 1, textHeight)
            Dim textX = Math.Clamp(lowerLeft.X, 0, Math.Max(0, frame.Cols - textSize.Width))
            Dim textY = lowerLeft.Y + 5 + textSize.Height
            If textY + textHeight >= frame.Rows Then textY = Math.Max(textSize.Height, frame.Rows - textHeight - 1)
            CvInvoke.PutText(frame, caption, New Point(textX, textY), HersheyFonts.Simplex, 0.5, green, 1)
        End Using
    End Sub

    ' Доля вертикальной составляющей позволяет сравнивать рёбра разной длины.
    Private Shared Function VerticalScore(a As Point, b As Point) As Double
        Dim dx = CDbl(a.X) - b.X
        Dim dy = CDbl(a.Y) - b.Y
        Dim distance = Math.Sqrt(dx * dx + dy * dy)
        Return If(distance = 0, 0, Math.Abs(dy) / distance)
    End Function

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




