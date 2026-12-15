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
        btn1Board = New Button()
        btn2Board = New Button()
        btn3Board = New Button()
        btn6Board = New Button()
        btn7Board = New Button()
        btn8Board = New Button()
        btn9Board = New Button()
        btn4Board = New Button()
        btn5Board = New Button()
        btnPlayAgain = New Button()
        SuspendLayout()
        ' 
        ' btn1Board
        ' 
        btn1Board.Location = New Point(246, 47)
        btn1Board.Name = "btn1Board"
        btn1Board.Size = New Size(136, 108)
        btn1Board.TabIndex = 0
        btn1Board.Text = "1"
        btn1Board.UseVisualStyleBackColor = True
        ' 
        ' btn2Board
        ' 
        btn2Board.Location = New Point(388, 47)
        btn2Board.Name = "btn2Board"
        btn2Board.Size = New Size(136, 108)
        btn2Board.TabIndex = 0
        btn2Board.Text = "2"
        btn2Board.UseVisualStyleBackColor = True
        ' 
        ' btn3Board
        ' 
        btn3Board.Location = New Point(530, 47)
        btn3Board.Name = "btn3Board"
        btn3Board.Size = New Size(136, 108)
        btn3Board.TabIndex = 0
        btn3Board.Text = "3"
        btn3Board.UseVisualStyleBackColor = True
        ' 
        ' btn6Board
        ' 
        btn6Board.Location = New Point(530, 161)
        btn6Board.Name = "btn6Board"
        btn6Board.Size = New Size(136, 108)
        btn6Board.TabIndex = 0
        btn6Board.Text = "6"
        btn6Board.UseVisualStyleBackColor = True
        ' 
        ' btn7Board
        ' 
        btn7Board.Location = New Point(246, 275)
        btn7Board.Name = "btn7Board"
        btn7Board.Size = New Size(136, 108)
        btn7Board.TabIndex = 0
        btn7Board.Text = "7"
        btn7Board.UseVisualStyleBackColor = True
        ' 
        ' btn8Board
        ' 
        btn8Board.Location = New Point(388, 275)
        btn8Board.Name = "btn8Board"
        btn8Board.Size = New Size(136, 108)
        btn8Board.TabIndex = 0
        btn8Board.Text = "8"
        btn8Board.UseVisualStyleBackColor = True
        ' 
        ' btn9Board
        ' 
        btn9Board.Location = New Point(530, 275)
        btn9Board.Name = "btn9Board"
        btn9Board.Size = New Size(136, 108)
        btn9Board.TabIndex = 0
        btn9Board.Text = "9"
        btn9Board.UseVisualStyleBackColor = True
        ' 
        ' btn4Board
        ' 
        btn4Board.Location = New Point(246, 161)
        btn4Board.Name = "btn4Board"
        btn4Board.Size = New Size(136, 108)
        btn4Board.TabIndex = 1
        btn4Board.Text = "4"
        btn4Board.UseVisualStyleBackColor = True
        ' 
        ' btn5Board
        ' 
        btn5Board.Location = New Point(388, 161)
        btn5Board.Name = "btn5Board"
        btn5Board.Size = New Size(136, 108)
        btn5Board.TabIndex = 1
        btn5Board.Text = "5"
        btn5Board.UseVisualStyleBackColor = True
        ' 
        ' btnPlayAgain
        ' 
        btnPlayAgain.Location = New Point(767, 389)
        btnPlayAgain.Name = "btnPlayAgain"
        btnPlayAgain.Size = New Size(139, 97)
        btnPlayAgain.TabIndex = 2
        btnPlayAgain.Text = "Play Again"
        btnPlayAgain.UseVisualStyleBackColor = True
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(182), CByte(198), CByte(250))
        ClientSize = New Size(929, 498)
        Controls.Add(btnPlayAgain)
        Controls.Add(btn5Board)
        Controls.Add(btn4Board)
        Controls.Add(btn9Board)
        Controls.Add(btn8Board)
        Controls.Add(btn6Board)
        Controls.Add(btn7Board)
        Controls.Add(btn3Board)
        Controls.Add(btn2Board)
        Controls.Add(btn1Board)
        Cursor = Cursors.Cross
        Name = "Form2"
        Text = "Form2"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btn1Board As Button
    Friend WithEvents btn2Board As Button
    Friend WithEvents btn3Board As Button
    Friend WithEvents btn6Board As Button
    Friend WithEvents btn7Board As Button
    Friend WithEvents btn8Board As Button
    Friend WithEvents btn9Board As Button
    Friend WithEvents btn4Board As Button
    Friend WithEvents btn5Board As Button
    Friend WithEvents btnPlayAgain As Button




End Class
