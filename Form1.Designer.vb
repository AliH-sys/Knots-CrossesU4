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
        btnStartGame = New Button()
        btnResetGame = New Button()
        bntExitTheGame = New Button()
        txtPly1 = New TextBox()
        lblPlayer1Name = New Label()
        lblPlayer2Name = New Label()
        txtPly2 = New TextBox()
        lblMainMenuScoreBoard = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.FromArgb(CByte(255), CByte(147), CByte(23))
        Label1.Cursor = Cursors.Cross
        Label1.Font = New Font("Century Gothic", 27.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(257, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(439, 44)
        Label1.TabIndex = 0
        Label1.Text = "Knots And Crosses 2026"
        ' 
        ' btnStartGame
        ' 
        btnStartGame.BackColor = Color.FromArgb(CByte(255), CByte(147), CByte(23))
        btnStartGame.Font = New Font("Segoe UI Variable Display", 27.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnStartGame.ForeColor = Color.White
        btnStartGame.Location = New Point(114, 94)
        btnStartGame.Name = "btnStartGame"
        btnStartGame.Size = New Size(314, 91)
        btnStartGame.TabIndex = 1
        btnStartGame.Text = "Start The Game"
        btnStartGame.UseVisualStyleBackColor = False
        ' 
        ' btnResetGame
        ' 
        btnResetGame.BackColor = Color.FromArgb(CByte(255), CByte(147), CByte(23))
        btnResetGame.Font = New Font("Segoe UI Variable Display Semib", 27.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnResetGame.ForeColor = Color.White
        btnResetGame.Location = New Point(115, 198)
        btnResetGame.Name = "btnResetGame"
        btnResetGame.Size = New Size(314, 91)
        btnResetGame.TabIndex = 3
        btnResetGame.Text = "Reset The Score"
        btnResetGame.UseVisualStyleBackColor = False
        ' 
        ' bntExitTheGame
        ' 
        bntExitTheGame.BackColor = Color.FromArgb(CByte(255), CByte(147), CByte(23))
        bntExitTheGame.Font = New Font("Segoe UI Variable Display Semib", 27.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        bntExitTheGame.ForeColor = Color.White
        bntExitTheGame.Location = New Point(114, 305)
        bntExitTheGame.Name = "bntExitTheGame"
        bntExitTheGame.Size = New Size(314, 91)
        bntExitTheGame.TabIndex = 5
        bntExitTheGame.Text = "Exit The Game"
        bntExitTheGame.UseVisualStyleBackColor = False
        ' 
        ' txtPly1
        ' 
        txtPly1.BackColor = Color.FromArgb(CByte(255), CByte(147), CByte(23))
        txtPly1.BorderStyle = BorderStyle.FixedSingle
        txtPly1.Font = New Font("Segoe UI Variable Display Semib", 37.75F, FontStyle.Bold)
        txtPly1.ForeColor = Color.White
        txtPly1.Location = New Point(687, 212)
        txtPly1.Name = "txtPly1"
        txtPly1.Size = New Size(167, 74)
        txtPly1.TabIndex = 6
        ' 
        ' lblPlayer1Name
        ' 
        lblPlayer1Name.AutoSize = True
        lblPlayer1Name.BackColor = Color.FromArgb(CByte(255), CByte(147), CByte(23))
        lblPlayer1Name.BorderStyle = BorderStyle.FixedSingle
        lblPlayer1Name.Font = New Font("Segoe UI Variable Display", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblPlayer1Name.ForeColor = Color.White
        lblPlayer1Name.Location = New Point(464, 212)
        lblPlayer1Name.Name = "lblPlayer1Name"
        lblPlayer1Name.Size = New Size(217, 74)
        lblPlayer1Name.TabIndex = 7
        lblPlayer1Name.Text = "Enter The Name" & vbCrLf & " For Player1"
        ' 
        ' lblPlayer2Name
        ' 
        lblPlayer2Name.AutoSize = True
        lblPlayer2Name.BackColor = Color.FromArgb(CByte(255), CByte(147), CByte(23))
        lblPlayer2Name.BorderStyle = BorderStyle.FixedSingle
        lblPlayer2Name.Font = New Font("Segoe UI Variable Display", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblPlayer2Name.ForeColor = Color.White
        lblPlayer2Name.Location = New Point(464, 326)
        lblPlayer2Name.Name = "lblPlayer2Name"
        lblPlayer2Name.Size = New Size(217, 74)
        lblPlayer2Name.TabIndex = 9
        lblPlayer2Name.Text = "Enter The Name" & vbCrLf & "For Player2"
        ' 
        ' txtPly2
        ' 
        txtPly2.BackColor = Color.FromArgb(CByte(255), CByte(147), CByte(23))
        txtPly2.BorderStyle = BorderStyle.FixedSingle
        txtPly2.Font = New Font("Segoe UI Variable Display Semib", 37.75F, FontStyle.Bold)
        txtPly2.ForeColor = Color.White
        txtPly2.Location = New Point(687, 326)
        txtPly2.Name = "txtPly2"
        txtPly2.Size = New Size(167, 74)
        txtPly2.TabIndex = 8
        ' 
        ' lblMainMenuScoreBoard
        ' 
        lblMainMenuScoreBoard.AutoSize = True
        lblMainMenuScoreBoard.BackColor = Color.FromArgb(CByte(255), CByte(147), CByte(23))
        lblMainMenuScoreBoard.BorderStyle = BorderStyle.FixedSingle
        lblMainMenuScoreBoard.Font = New Font("Segoe UI Variable Display", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblMainMenuScoreBoard.ForeColor = Color.White
        lblMainMenuScoreBoard.Location = New Point(464, 101)
        lblMainMenuScoreBoard.Name = "lblMainMenuScoreBoard"
        lblMainMenuScoreBoard.Size = New Size(248, 74)
        lblMainMenuScoreBoard.TabIndex = 7
        lblMainMenuScoreBoard.Text = "(Player1) - (Score)" & vbCrLf & "(player2) - (Score)"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.Picture1
        ClientSize = New Size(929, 498)
        Controls.Add(lblPlayer2Name)
        Controls.Add(txtPly2)
        Controls.Add(lblMainMenuScoreBoard)
        Controls.Add(lblPlayer1Name)
        Controls.Add(txtPly1)
        Controls.Add(bntExitTheGame)
        Controls.Add(btnResetGame)
        Controls.Add(btnStartGame)
        Controls.Add(Label1)
        Cursor = Cursors.Cross
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents btnStartGame As Button
    Friend WithEvents btnResetGame As Button
    Friend WithEvents bntExitTheGame As Button
    Friend WithEvents txtPly1 As TextBox
    Friend WithEvents lblPlayer1Name As Label
    Friend WithEvents lblPlayer2Name As Label
    Friend WithEvents txtPly2 As TextBox
    Friend WithEvents lblMainMenuScoreBoard As Label

End Class
