Imports System.IO
Imports System.Text

Public Module ScoreStorage
    Private ReadOnly ScoreFile As String = Path.Combine(Application.UserAppDataPath, "scores.txt")

    Private Function ReadAll() As Dictionary(Of String, Integer())
        Dim result As New Dictionary(Of String, Integer())(StringComparer.OrdinalIgnoreCase)
        If Not File.Exists(ScoreFile) Then Return result
        For Each line In File.ReadAllLines(ScoreFile)
            Dim parts = line.Split("|"c)
            Try
                If parts.Length >= 2 Then
                    Dim name = Encoding.UTF8.GetString(Convert.FromBase64String(parts(0)))
                    Dim values(2) As Integer
                    For i = 0 To Math.Min(2, parts.Length - 2)
                        Integer.TryParse(parts(i + 1), values(i))
                    Next
                    result(name) = values
                End If
            Catch
            End Try
        Next
        Return result
    End Function

    Private Sub SaveAll(scores As Dictionary(Of String, Integer()))
        Directory.CreateDirectory(Path.GetDirectoryName(ScoreFile))
        Dim lines = scores.Select(Function(item) Convert.ToBase64String(Encoding.UTF8.GetBytes(item.Key)) & "|" & String.Join("|", item.Value))
        File.WriteAllLines(ScoreFile, lines)
    End Sub

    Public Function GetScore(playerName As String) As Integer
        Return GetStat(playerName, 0)
    End Function

    Public Function GetStat(playerName As String, statIndex As Integer) As Integer
        Dim scores = ReadAll()
        If String.IsNullOrWhiteSpace(playerName) OrElse Not scores.ContainsKey(playerName) Then Return 0
        Return scores(playerName)(statIndex)
    End Function

    Public Sub ClearAll()
        If File.Exists(ScoreFile) Then File.Delete(ScoreFile)
    End Sub

    Public Sub AddWin(playerName As String)
        ChangeStat(playerName, 0)
    End Sub

    Public Sub AddLoss(playerName As String)
        ChangeStat(playerName, 1)
    End Sub

    Public Sub AddDraw(playerName As String)
        ChangeStat(playerName, 2)
    End Sub

    Private Sub ChangeStat(playerName As String, statIndex As Integer)
        If String.IsNullOrWhiteSpace(playerName) Then Return
        Dim scores = ReadAll()
        If Not scores.ContainsKey(playerName) Then scores(playerName) = New Integer(2) {}
        scores(playerName)(statIndex) += 1
        SaveAll(scores)
    End Sub
End Module
