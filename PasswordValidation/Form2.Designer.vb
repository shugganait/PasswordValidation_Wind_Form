<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form2))
        axWMP = New AxWMPLib.AxWindowsMediaPlayer()
        CType(axWMP, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' axWMP
        ' 
        axWMP.Enabled = True
        axWMP.Location = New Point(12, 12)
        axWMP.Name = "axWMP"
        axWMP.OcxState = CType(resources.GetObject("axWMP.OcxState"), AxHost.State)
        axWMP.Size = New Size(1752, 791)
        axWMP.TabIndex = 0
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1776, 815)
        Controls.Add(axWMP)
        Name = "Form2"
        Text = "Form2"
        CType(axWMP, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents axWMP As AxWMPLib.AxWindowsMediaPlayer
End Class
