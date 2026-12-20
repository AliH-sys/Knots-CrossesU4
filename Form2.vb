Public Class Form2
    Dim currentPlayer As String = "X"
    Dim TurnNum As Integer = 9
    Dim Turn As Integer = 0

    Private Sub UpdateTurnLabels()
        lblPly1Turn.Invalidate()
        lblPly2Turn.Invalidate()
    End Sub

    Private Sub lblPly1Turn_Paint(sender As Object, e As PaintEventArgs) Handles lblPly1Turn.Paint
        If currentPlayer = "X" Then
            Using borderPen As New Pen(Color.Gold, 3)
                e.Graphics.DrawRectangle(borderPen, 1, 1, lblPly1Turn.Width - 3, lblPly1Turn.Height - 3)
            End Using
        End If
    End Sub

    Private Sub lblPly2Turn_Paint(sender As Object, e As PaintEventArgs) Handles lblPly2Turn.Paint
        If currentPlayer = "O" Then
            Using borderPen As New Pen(Color.Gold, 3)
                e.Graphics.DrawRectangle(borderPen, 1, 1, lblPly2Turn.Width - 3, lblPly2Turn.Height - 3)
            End Using
        End If
    End Sub

    Private Sub UpdateScoreboard()
        lblPlayer1ScoreBoardPnl.TextAlign = ContentAlignment.TopCenter
        lblPlayer1ScoreBoardPnl.AutoSize = False
        lblPlayer1ScoreBoardPnl.Location = New Point(8, 16)
        lblPlayer1ScoreBoardPnl.Size = New Size(100, 150)
        lblPlayer1ScoreBoardPnl.Text = lblPly1Turn.Text & vbCrLf & "Wins: " & ScoreStorage.GetStat(lblPly1Turn.Text, 0) & vbCrLf & "Losses: " & ScoreStorage.GetStat(lblPly1Turn.Text, 1) & vbCrLf & "Draws: " & ScoreStorage.GetStat(lblPly1Turn.Text, 2)
        lblPlayer2ScoreBoardPnl.TextAlign = ContentAlignment.TopCenter
        lblPlayer2ScoreBoardPnl.AutoSize = False
        lblPlayer2ScoreBoardPnl.Location = New Point(116, 16)
        lblPlayer2ScoreBoardPnl.Size = New Size(104, 150)
        lblPlayer2ScoreBoardPnl.Text = lblPly2Turn.Text & vbCrLf & "Wins: " & ScoreStorage.GetStat(lblPly2Turn.Text, 0) & vbCrLf & "Losses: " & ScoreStorage.GetStat(lblPly2Turn.Text, 1) & vbCrLf & "Draws: " & ScoreStorage.GetStat(lblPly2Turn.Text, 2)
        lblWinsScoreBoardPnl.Visible = False
        lblLossesScoreBoardPnl.Visible = False
        lblDrawsScoreBoardPnl.Visible = False
        FitScoreLabel(lblPlayer1ScoreBoardPnl)
        FitScoreLabel(lblPlayer2ScoreBoardPnl)
    End Sub

    Private Sub FitScoreLabel(label As Label)
        Dim size As Single = label.Font.Size
        While size > 6.0F AndAlso TextRenderer.MeasureText(label.Text, New Font(label.Font.FontFamily, size, label.Font.Style)).Width > label.Width - 4
            size -= 0.5F
        End While
        label.Font = New Font(label.Font.FontFamily, size, label.Font.Style)
    End Sub

    Private Function Draw() As Boolean
        Return Turn = TurnNum
    End Function

    Private Sub SwitchPlayer()
        If currentPlayer = "X" Then
            currentPlayer = "O"
        Else
            currentPlayer = "X"
        End If
        UpdateTurnLabels()
    End Sub

    Private Sub ClearButtons() 'This functions clears out the buttons
        btn1Board.Text = ""
        btn2Board.Text = ""
        btn3Board.Text = ""
        btn4Board.Text = ""
        btn5Board.Text = ""
        btn6Board.Text = ""
        btn7Board.Text = ""
        btn8Board.Text = ""
        btn9Board.Text = ""
    End Sub

    Private Function CalculateWin() As Boolean 'This function calcualtes which player won and then displays the player name and the word "Won"
        If btn1Board.Text = "X" AndAlso
            btn2Board.Text = "X" AndAlso
            btn3Board.Text = "X" Then
            Form1.RecordWin(lblPly1Turn.Text)
            Return True
        ElseIf btn1Board.Text = "O" AndAlso
               btn2Board.Text = "O" AndAlso
               btn3Board.Text = "O" Then
            Form1.RecordWin(lblPly2Turn.Text)
            Return True
        ElseIf btn1Board.Text = "X" AndAlso
               btn5Board.Text = "X" AndAlso
               btn9Board.Text = "X" Then
            Form1.RecordWin(lblPly1Turn.Text)
            Return True
        ElseIf btn1Board.Text = "O" AndAlso
                btn5Board.Text = "O" AndAlso
                btn9Board.Text = "O" Then
            Form1.RecordWin(lblPly2Turn.Text)
            Return True
        ElseIf btn1Board.Text = "X" AndAlso
                btn4Board.Text = "X" AndAlso
                btn7Board.Text = "X" Then
            Form1.RecordWin(lblPly1Turn.Text)
            Return True
        ElseIf btn1Board.Text = "O" AndAlso
                btn4Board.Text = "O" AndAlso
                btn7Board.Text = "O" Then
            Form1.RecordWin(lblPly2Turn.Text)
            Return True
        ElseIf btn2Board.Text = "X" AndAlso
                btn5Board.Text = "X" AndAlso
                btn8Board.Text = "X" Then
            Form1.RecordWin(lblPly1Turn.Text)
            Return True
        ElseIf btn2Board.Text = "O" AndAlso
                btn5Board.Text = "O" AndAlso
                btn8Board.Text = "O" Then
            Form1.RecordWin(lblPly2Turn.Text)
            Return True
        ElseIf btn3Board.Text = "X" AndAlso
                btn6Board.Text = "X" AndAlso
                btn9Board.Text = "X" Then
            Form1.RecordWin(lblPly1Turn.Text)
            Return True
        ElseIf btn3Board.Text = "O" AndAlso
                btn6Board.Text = "O" AndAlso
                btn9Board.Text = "O" Then
            Form1.RecordWin(lblPly2Turn.Text)
            Return True
        ElseIf btn3Board.Text = "X" AndAlso
                btn5Board.Text = "X" AndAlso
                btn7Board.Text = "X" Then
            Form1.RecordWin(lblPly1Turn.Text)
            Return True
        ElseIf btn3Board.Text = "O" AndAlso
                btn5Board.Text = "O" AndAlso
                btn7Board.Text = "O" Then
            Form1.RecordWin(lblPly2Turn.Text)
            Return True
        ElseIf btn4Board.Text = "X" AndAlso
                btn5Board.Text = "X" AndAlso
                btn6Board.Text = "X" Then
            Form1.RecordWin(lblPly1Turn.Text)
            Return True
        ElseIf btn4Board.Text = "O" AndAlso
                btn5Board.Text = "O" AndAlso
                btn6Board.Text = "O" Then
            Form1.RecordWin(lblPly2Turn.Text)
            Return True
        ElseIf btn7Board.Text = "X" AndAlso
                btn8Board.Text = "X" AndAlso
                btn9Board.Text = "X" Then
            Form1.RecordWin(lblPly1Turn.Text)
            Return True
        ElseIf btn7Board.Text = "O" AndAlso
                btn8Board.Text = "O" AndAlso
                btn9Board.Text = "O" Then
            Form1.RecordWin(lblPly2Turn.Text)
            Return True


        End If

        Return False
    End Function

    Private Sub EnabledButtons() ' This functions enables all the buttons
        btn1Board.Enabled = True
        btn2Board.Enabled = True
        btn3Board.Enabled = True
        btn4Board.Enabled = True
        btn5Board.Enabled = True
        btn6Board.Enabled = True
        btn7Board.Enabled = True
        btn8Board.Enabled = True
        btn9Board.Enabled = True
    End Sub

    Private Sub DisableButtons() 'This function disables all the buttons
        btn1Board.Enabled = False
        btn2Board.Enabled = False
        btn3Board.Enabled = False
        btn4Board.Enabled = False
        btn5Board.Enabled = False
        btn6Board.Enabled = False
        btn7Board.Enabled = False
        btn8Board.Enabled = False
        btn9Board.Enabled = False
    End Sub
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblScoreBoardTitle.AutoSize = False
        lblScoreBoardTitle.Location = New Point(pnlScoreBoard.Left, 42)
        lblScoreBoardTitle.Size = New Size(pnlScoreBoard.Width, 43)
        lblScoreBoardTitle.TextAlign = ContentAlignment.MiddleCenter
        ResponsiveLayout.Attach(Me)
        UpdateTurnLabels()
        UpdateScoreboard()
    End Sub

    Private Sub btn1Board_Click(sender As Object, e As EventArgs) Handles btn1Board.Click
        btn1Board.Text = currentPlayer
        Turn += 1
        If CalculateWin() = True Then
            DisableButtons()
        ElseIf Draw() = True Then
            ScoreStorage.AddDraw(lblPly1Turn.Text)
            ScoreStorage.AddDraw(lblPly2Turn.Text)
            UpdateScoreboard()
            MessageBox.Show("It was a draw!")
            DisableButtons()
        Else
            SwitchPlayer()
        End If
        btn1Board.Enabled = False
    End Sub

    Private Sub btn2Board_Click(sender As Object, e As EventArgs) Handles btn2Board.Click
        btn2Board.Text = currentPlayer
        Turn += 1
        If CalculateWin() = True Then
            DisableButtons()
        ElseIf Draw() = True Then
            ScoreStorage.AddDraw(lblPly1Turn.Text)
            ScoreStorage.AddDraw(lblPly2Turn.Text)
            UpdateScoreboard()
            MessageBox.Show("It was a draw!")
            DisableButtons()
        Else
            SwitchPlayer()
        End If
        btn2Board.Enabled = False
    End Sub

    Private Sub btn3Board_Click(sender As Object, e As EventArgs) Handles btn3Board.Click
        btn3Board.Text = currentPlayer
        Turn += 1
        If CalculateWin() = True Then
            DisableButtons()
        ElseIf Draw() = True Then
            ScoreStorage.AddDraw(lblPly1Turn.Text)
            ScoreStorage.AddDraw(lblPly2Turn.Text)
            UpdateScoreboard()
            MessageBox.Show("It was a draw!")
            DisableButtons()
        Else
            SwitchPlayer()
        End If
        btn3Board.Enabled = False
    End Sub

    Private Sub btn4Board_Click(sender As Object, e As EventArgs) Handles btn4Board.Click
        btn4Board.Text = currentPlayer
        Turn += 1
        If CalculateWin() = True Then
            DisableButtons()
        ElseIf Draw() = True Then
            ScoreStorage.AddDraw(lblPly1Turn.Text)
            ScoreStorage.AddDraw(lblPly2Turn.Text)
            UpdateScoreboard()
            MessageBox.Show("It was a draw!")
            DisableButtons()
        Else
            SwitchPlayer()
        End If
        btn4Board.Enabled = False
    End Sub

    Private Sub btn6Board_Click(sender As Object, e As EventArgs) Handles btn6Board.Click
        btn6Board.Text = currentPlayer
        Turn += 1
        If CalculateWin() = True Then
            DisableButtons()
        ElseIf Draw() = True Then
            ScoreStorage.AddDraw(lblPly1Turn.Text)
            ScoreStorage.AddDraw(lblPly2Turn.Text)
            UpdateScoreboard()
            MessageBox.Show("It was a draw!")
            DisableButtons()
        Else
            SwitchPlayer()
        End If
        btn6Board.Enabled = False
    End Sub

    Private Sub btn7Board_Click(sender As Object, e As EventArgs) Handles btn7Board.Click
        btn7Board.Text = currentPlayer
        Turn += 1
        If CalculateWin() = True Then
            DisableButtons()
        ElseIf Draw() = True Then
            ScoreStorage.AddDraw(lblPly1Turn.Text)
            ScoreStorage.AddDraw(lblPly2Turn.Text)
            UpdateScoreboard()
            MessageBox.Show("It was a draw!")
            DisableButtons()
        Else
            SwitchPlayer()
        End If
        btn7Board.Enabled = False
    End Sub

    Private Sub btn8Board_Click(sender As Object, e As EventArgs) Handles btn8Board.Click
        btn8Board.Text = currentPlayer
        Turn += 1
        If CalculateWin() = True Then
            DisableButtons()
        ElseIf Draw() = True Then
            ScoreStorage.AddDraw(lblPly1Turn.Text)
            ScoreStorage.AddDraw(lblPly2Turn.Text)
            UpdateScoreboard()
            MessageBox.Show("It was a draw!")
            DisableButtons()
        Else
            SwitchPlayer()
        End If
        btn8Board.Enabled = False
    End Sub

    Private Sub btn9Board_Click(sender As Object, e As EventArgs) Handles btn9Board.Click
        btn9Board.Text = currentPlayer
        Turn += 1
        If CalculateWin() = True Then
            DisableButtons()
        ElseIf Draw() = True Then
            ScoreStorage.AddDraw(lblPly1Turn.Text)
            ScoreStorage.AddDraw(lblPly2Turn.Text)
            UpdateScoreboard()
            MessageBox.Show("It was a draw!")
            DisableButtons()
        Else
            SwitchPlayer()
        End If
        btn9Board.Enabled = False
    End Sub

    Private Sub btnStartTheNewGame_Click(sender As Object, e As EventArgs) Handles btnStartTheNewGame.Click
        ClearButtons()
        Turn = 0
        currentPlayer = "X"
        UpdateTurnLabels()
        UpdateScoreboard()
        EnabledButtons()
    End Sub

    Private Sub btnGoingBackToTheMainMenu_Click(sender As Object, e As EventArgs) Handles btnGoingBackToTheMainMenu.Click
        Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnPauseTheGame.Click
        DisableButtons()
    End Sub

    Private Sub btnResumeTheGame_Click(sender As Object, e As EventArgs) Handles btnResumeTheGame.Click
        EnabledButtons()
    End Sub

    Private Sub btn5Board_Click(sender As Object, e As EventArgs) Handles btn5Board.Click
        btn5Board.Text = currentPlayer
        Turn += 1
        If CalculateWin() = True Then
            DisableButtons()
        ElseIf Draw() = True Then
            ScoreStorage.AddDraw(lblPly1Turn.Text)
            ScoreStorage.AddDraw(lblPly2Turn.Text)
            UpdateScoreboard()
            MessageBox.Show("It was a draw!")
            DisableButtons()
        Else
            SwitchPlayer()
        End If
        btn5Board.Enabled = False
    End Sub

    Private Sub lblPly1Turn_Click(sender As Object, e As EventArgs) Handles lblPly1Turn.Click
        Show(Form1)
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblScoreBoardTitle.Click

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles lblWinsScoreBoardPnl.Click, Label1.Click, lblDrawsScoreBoardPnl.Click, lblPlayer1ScoreBoardPnl.Click, lblPlayer2ScoreBoardPnl.Click

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub Panel1_Paint_1(sender As Object, e As PaintEventArgs) Handles pnlScoreBoard.Paint

    End Sub

    Private Sub Label2_Click_1(sender As Object, e As EventArgs) Handles lblLossesScoreBoardPnl.Click

    End Sub
End Class
