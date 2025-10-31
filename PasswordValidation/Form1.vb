Public Class Form1
    Private Sub btn_confirm_Click(sender As Object, e As EventArgs) Handles btn_confirm.Click
        If tbPW1.Text <> "lenakuka" Then
            tbWrong.Text = "Пароли не верен!"

            Dim t As New Timer()
            t.Interval = 3000
            AddHandler t.Tick, Sub()
                                   tbWrong.Text = ""
                                   t.Stop()
                               End Sub
            t.Start()
        Else
            tbWrong.Text = ""
            Dim oForm As Form2
            oForm = New Form2()
            oForm.Show()
        End If
    End Sub
End Class
