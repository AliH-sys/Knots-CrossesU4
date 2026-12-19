Public Class Form1


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnStartGame.Click
        Form2.Show() 'Makes form2 appear whcih has the board where the user will play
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