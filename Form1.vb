Public Class Form1

    Dim Player1 As String = ""
    Dim Player2 As String = ""


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        BackgroundImageLayout = ImageLayout.Zoom
        ResponsiveLayout.Attach(Me)
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnStartGame.Click
        Player1 = txtPly1.Text
        Player2 = txtPly2.Text
        RefreshScoreDisplay()
        Form2.lblPly1Turn.Text = Player1
        Form2.lblPly2Turn.Text = Player2
        Form2.Show() 'Makes form2 appear which has the board where the user will play
    End Sub

    Public Sub RefreshScoreDisplay()
        lblMainMenuScoreBoard.Text = txtPly1.Text & " - (" & ScoreStorage.GetScore(txtPly1.Text) & ")" & vbCrLf & txtPly2.Text & " - (" & ScoreStorage.GetScore(txtPly2.Text) & ")"
    End Sub

    Public Sub RecordWin(playerName As String)
        ScoreStorage.AddWin(playerName)
        Dim otherPlayer = If(playerName = Form2.lblPly1Turn.Text, Form2.lblPly2Turn.Text, Form2.lblPly1Turn.Text)
        ScoreStorage.AddLoss(otherPlayer)
        MessageBox.Show(playerName & " wins!")
        RefreshScoreDisplay()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnResetGame.Click
        ScoreStorage.ClearAll()
        RefreshScoreDisplay()
        MessageBox.Show("All saved scores have been reset.")
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtPly1.TextChanged, txtPly2.TextChanged
        RefreshScoreDisplay()
    End Sub

    Private Sub lblPlayer1Name_Click(sender As Object, e As EventArgs) Handles lblPlayer1Name.Click, lblMainMenuScoreBoard.Click

    End Sub

    Private Sub bntExitTheGame_Click(sender As Object, e As EventArgs) Handles bntExitTheGame.Click
        Me.Close() 'command to close the game
    End Sub

    Private Sub lblPlayer2Name_Click(sender As Object, e As EventArgs) Handles lblPlayer2Name.Click

    End Sub
End Class
