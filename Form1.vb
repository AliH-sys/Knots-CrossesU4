Public Class Form1

    Dim Player1 As String = ""
    Dim Player2 As String = ""


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnStartGame.Click
        Player1 = txtPly1.Text
        Player2 = txtPly2.Text
        Label2.Text = Player1 & " - (Score)" & vbCrLf & Player2 & " - (Score)"
        Form2.lblPly1Turn.Text = Player1
        Form2.lblPly2Turn.Text = Player2
        Form2.Show() 'Makes form2 appear which has the board where the user will play
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnResetGame.Click

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtPly1.TextChanged

    End Sub

    Private Sub lblPlayer1Name_Click(sender As Object, e As EventArgs) Handles lblPlayer1Name.Click, Label2.Click

    End Sub

    Private Sub bntExitTheGame_Click(sender As Object, e As EventArgs) Handles bntExitTheGame.Click
        Me.Close() 'command to close the game
    End Sub
End Class
