Imports System.IO

Public Module ScoreStorage
    Private ReadOnly ScoreFile As String = Path.Combine(Application.UserAppDataPath, "scores.txt")

    Public Function GetScore(playerName As String) As Integer
        If String.IsNullOrWhiteSpace(playerName) OrElse Not File.Exists(ScoreFile) Then Return 0
        For Each line In File.ReadAllLines(ScoreFile)
            Dim parts = line.Split("|"c)
            If parts.Length = 2 AndAlso parts(0) = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(playerName)) Then
                Dim result As Integer
                If Integer.TryParse(parts(1), result) Then Return result
            End If
        Next
        Return 0
    End Function

    Public Sub AddWin(playerName As String)
        If String.IsNullOrWhiteSpace(playerName) Then Return
        Dim scores As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
        If File.Exists(ScoreFile) Then
            For Each line In File.ReadAllLines(ScoreFile)
                Dim parts = line.Split("|"c)
                If parts.Length = 2 Then
                    Try
                        Dim name = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(parts(0)))
                        Dim value As Integer
                        If Integer.TryParse(parts(1), value) Then scores(name) = value
                    Catch
                    End Try
                End If
            Next
        End If
        scores(playerName) = GetScore(playerName) + 1
        Directory.CreateDirectory(Path.GetDirectoryName(ScoreFile))
        File.WriteAllLines(ScoreFile, scores.Select(Function(item) Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(item.Key)) & "|" & item.Value))
    End Sub
End Module
