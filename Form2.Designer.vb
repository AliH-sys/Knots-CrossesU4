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
        btnStartTheNewGame = New Button()
        btnGoingBackToTheMainMenu = New Button()
        btnPauseTheGame = New Button()
        btnResumeTheGame = New Button()
        lblPly2Turn = New Label()
        lblPly1Turn = New Label()
        SuspendLayout()
        ' 
        ' btn1Board
        ' 
        btn1Board.Location = New Point(246, 74)
        btn1Board.Name = "btn1Board"
        btn1Board.Size = New Size(136, 108)
        btn1Board.TabIndex = 0
        btn1Board.UseVisualStyleBackColor = True
        ' 
        ' btn2Board
        ' 
        btn2Board.Location = New Point(388, 74)
        btn2Board.Name = "btn2Board"
        btn2Board.Size = New Size(136, 108)
        btn2Board.TabIndex = 0
        btn2Board.UseVisualStyleBackColor = True
        ' 
        ' btn3Board
        ' 
        btn3Board.Location = New Point(530, 74)
        btn3Board.Name = "btn3Board"
        btn3Board.Size = New Size(136, 108)
        btn3Board.TabIndex = 0
        btn3Board.UseVisualStyleBackColor = True
        ' 
        ' btn6Board
        ' 
        btn6Board.Location = New Point(530, 188)
        btn6Board.Name = "btn6Board"
        btn6Board.Size = New Size(136, 108)
        btn6Board.TabIndex = 0
        btn6Board.UseVisualStyleBackColor = True
        ' 
        ' btn7Board
        ' 
        btn7Board.Location = New Point(246, 302)
        btn7Board.Name = "btn7Board"
        btn7Board.Size = New Size(136, 108)
        btn7Board.TabIndex = 0
        btn7Board.UseVisualStyleBackColor = True
        ' 
        ' btn8Board
        ' 
        btn8Board.Location = New Point(388, 302)
        btn8Board.Name = "btn8Board"
        btn8Board.Size = New Size(136, 108)
        btn8Board.TabIndex = 0
        btn8Board.UseVisualStyleBackColor = True
        ' 
        ' btn9Board
        ' 
        btn9Board.Location = New Point(530, 302)
        btn9Board.Name = "btn9Board"
        btn9Board.Size = New Size(136, 108)
        btn9Board.TabIndex = 0
        btn9Board.UseVisualStyleBackColor = True
        ' 
        ' btn4Board
        ' 
        btn4Board.Location = New Point(246, 188)
        btn4Board.Name = "btn4Board"
        btn4Board.Size = New Size(136, 108)
        btn4Board.TabIndex = 1
        btn4Board.UseVisualStyleBackColor = True
        ' 
        ' btn5Board
        ' 
        btn5Board.Location = New Point(388, 188)
        btn5Board.Name = "btn5Board"
        btn5Board.Size = New Size(136, 108)
        btn5Board.TabIndex = 1
        btn5Board.UseVisualStyleBackColor = True
        ' 
        ' btnStartTheNewGame
        ' 
        btnStartTheNewGame.Location = New Point(802, 392)
        btnStartTheNewGame.Name = "btnStartTheNewGame"
        btnStartTheNewGame.Size = New Size(121, 100)
        btnStartTheNewGame.TabIndex = 2
        btnStartTheNewGame.Text = "Start A New Game"
        btnStartTheNewGame.UseVisualStyleBackColor = True
        ' 
        ' btnGoingBackToTheMainMenu
        ' 
        btnGoingBackToTheMainMenu.Location = New Point(802, 286)
        btnGoingBackToTheMainMenu.Name = "btnGoingBackToTheMainMenu"
        btnGoingBackToTheMainMenu.Size = New Size(121, 100)
        btnGoingBackToTheMainMenu.TabIndex = 3
        btnGoingBackToTheMainMenu.Text = "Go Back To The Main Menu"
        btnGoingBackToTheMainMenu.UseVisualStyleBackColor = True
        ' 
        ' btnPauseTheGame
        ' 
        btnPauseTheGame.Location = New Point(802, 74)
        btnPauseTheGame.Name = "btnPauseTheGame"
        btnPauseTheGame.Size = New Size(119, 100)
        btnPauseTheGame.TabIndex = 4
        btnPauseTheGame.Text = "Pause The Game"
        btnPauseTheGame.UseVisualStyleBackColor = True
        ' 
        ' btnResumeTheGame
        ' 
        btnResumeTheGame.Location = New Point(802, 180)
        btnResumeTheGame.Name = "btnResumeTheGame"
        btnResumeTheGame.Size = New Size(119, 100)
        btnResumeTheGame.TabIndex = 5
        btnResumeTheGame.Text = "Resume The Game"
        btnResumeTheGame.UseVisualStyleBackColor = True
        ' 
        ' lblPly2Turn
        ' 
        lblPly2Turn.AutoSize = True
        lblPly2Turn.Font = New Font("Segoe UI Variable Display", 22F)
        lblPly2Turn.Location = New Point(463, 9)
        lblPly2Turn.Name = "lblPly2Turn"
        lblPly2Turn.Size = New Size(211, 40)
        lblPly2Turn.TabIndex = 6
        lblPly2Turn.Text = "(Player2Name)"
        ' 
        ' lblPly1Turn
        ' 
        lblPly1Turn.AutoSize = True
        lblPly1Turn.Font = New Font("Segoe UI Variable Display", 22F)
        lblPly1Turn.Location = New Point(246, 9)
        lblPly1Turn.Name = "lblPly1Turn"
        lblPly1Turn.Size = New Size(206, 40)
        lblPly1Turn.TabIndex = 6
        lblPly1Turn.Text = "(Player1Name)"
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(182), CByte(198), CByte(250))
        ClientSize = New Size(929, 498)
        Controls.Add(lblPly1Turn)
        Controls.Add(lblPly2Turn)
        Controls.Add(btnResumeTheGame)
        Controls.Add(btnPauseTheGame)
        Controls.Add(btnGoingBackToTheMainMenu)
        Controls.Add(btnStartTheNewGame)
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
        PerformLayout()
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
    Friend WithEvents btnStartTheNewGame As Button
    Friend WithEvents btnGoingBackToTheMainMenu As Button
    Friend WithEvents btnPauseTheGame As Button
    Friend WithEvents btnResumeTheGame As Button
    Friend WithEvents lblPly2Turn As Label
    Friend WithEvents lblPly1Turn As Label




End Class
