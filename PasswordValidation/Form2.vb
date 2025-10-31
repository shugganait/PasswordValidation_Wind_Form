Imports AxWMPLib
Imports WMPLib

Public Class Form2
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        axWMP.URL = "C:\Users\USER\Downloads\musica_flex.avi"
        axWMP.settings.autoStart = True
        axWMP.settings.setMode("loop", False)
    End Sub
End Class