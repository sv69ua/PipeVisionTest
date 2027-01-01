Imports System.Windows.Forms

' Модуль запуска приложения Windows Forms.
Module Program
    ' Точка входа Windows Forms. Настраиваем отображение и запускаем главную форму.
    <STAThread>
    Sub Main()
        Application.SetHighDpiMode(HighDpiMode.DpiUnawareGdiScaled)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New MainForm())
    End Sub
End Module


