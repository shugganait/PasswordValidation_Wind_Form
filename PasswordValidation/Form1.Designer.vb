<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        tbPW1 = New TextBox()
        tbWrong = New TextBox()
        btn_confirm = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(204))
        Label1.Location = New Point(303, 49)
        Label1.Name = "Label1"
        Label1.Size = New Size(191, 31)
        Label1.TabIndex = 0
        Label1.Text = "Введите пароль"
        ' 
        ' tbPW1
        ' 
        tbPW1.Font = New Font("Segoe UI", 10F)
        tbPW1.Location = New Point(251, 149)
        tbPW1.Name = "tbPW1"
        tbPW1.PasswordChar = "*"c
        tbPW1.ScrollBars = ScrollBars.Both
        tbPW1.Size = New Size(298, 30)
        tbPW1.TabIndex = 1
        ' 
        ' tbWrong
        ' 
        tbWrong.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        tbWrong.BorderStyle = BorderStyle.None
        tbWrong.Font = New Font("Segoe UI", 10F)
        tbWrong.ForeColor = Color.Red
        tbWrong.Location = New Point(251, 333)
        tbWrong.Name = "tbWrong"
        tbWrong.ScrollBars = ScrollBars.Both
        tbWrong.Size = New Size(298, 23)
        tbWrong.TabIndex = 3
        tbWrong.TextAlign = HorizontalAlignment.Center
        ' 
        ' btn_confirm
        ' 
        btn_confirm.BackColor = Color.Cyan
        btn_confirm.Font = New Font("Segoe UI", 10.8F, FontStyle.Bold)
        btn_confirm.Location = New Point(280, 235)
        btn_confirm.Name = "btn_confirm"
        btn_confirm.Size = New Size(236, 61)
        btn_confirm.TabIndex = 4
        btn_confirm.Text = "Подтвердить пароль"
        btn_confirm.UseVisualStyleBackColor = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        ClientSize = New Size(800, 450)
        Controls.Add(btn_confirm)
        Controls.Add(tbWrong)
        Controls.Add(tbPW1)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents tbPW1 As TextBox
    Friend WithEvents tbWrong As TextBox
    Friend WithEvents btn_confirm As Button

End Class
