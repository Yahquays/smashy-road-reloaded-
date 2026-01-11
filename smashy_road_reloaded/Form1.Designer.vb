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
        components = New ComponentModel.Container()
        Game_Canvas = New PictureBox()
        Gametimer = New Timer(components)
        CType(Game_Canvas, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Game_Canvas
        ' 
        Game_Canvas.BackColor = Color.Gray
        Game_Canvas.Dock = DockStyle.Fill
        Game_Canvas.Location = New Point(0, 0)
        Game_Canvas.Name = "Game_Canvas"
        Game_Canvas.Size = New Size(1379, 951)
        Game_Canvas.TabIndex = 0
        Game_Canvas.TabStop = False
        ' 
        ' Gametimer
        ' 
        Gametimer.Interval = 16
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1379, 951)
        Controls.Add(Game_Canvas)
        Name = "Form1"
        Text = "Form1"
        CType(Game_Canvas, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Game_Canvas As PictureBox
    Friend WithEvents Gametimer As Timer

End Class
