Imports System.Drawing
Imports System.Windows.Forms

Partial Class CameraControlForm
    Private components As System.ComponentModel.IContainer
    Friend WithEvents cameraPanel As CameraControlPanel2

    <System.Diagnostics.DebuggerStepThrough>
    Private Sub InitializeComponent()
        cameraPanel = New CameraControlPanel2()
        SuspendLayout()
        ' 
        ' cameraPanel
        ' 
        cameraPanel.BorderStyle = BorderStyle.FixedSingle
        cameraPanel.Dock = DockStyle.Fill
        cameraPanel.Location = New Point(0, 0)
        cameraPanel.Margin = New Padding(2)
        cameraPanel.Name = "cameraPanel"
        cameraPanel.Size = New Size(430, 374)
        cameraPanel.TabIndex = 0
        ' 
        ' CameraControlForm
        ' 
        ClientSize = New Size(430, 374)
        Controls.Add(cameraPanel)
        Name = "CameraControlForm"
        Text = "Управление Hikvision"
        ResumeLayout(False)
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub
End Class

