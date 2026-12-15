Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnStartGame.Click
        Form2.Show() 'This opens the form1 which is where the board is and where the users will actually play the game
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnResetGame.Click

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtPly1.TextChanged

    End Sub

    Private Sub lblPlayer1Name_Click(sender As Object, e As EventArgs) Handles lblPlayer1Name.Click

    End Sub

    Private Sub bntExitTheGame_Click(sender As Object, e As EventArgs) Handles bntExitTheGame.Click
        Me.Close() 'This closes the game
    End Sub
End Class
