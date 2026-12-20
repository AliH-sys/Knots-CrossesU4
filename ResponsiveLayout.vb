Imports System.Drawing
Imports System.Windows.Forms

Public Module ResponsiveLayout
    Private Class LayoutSnapshot
        Public Property ClientSize As Size
        Public Property Bounds As New Dictionary(Of Control, Rectangle)
        Public Property FontSizes As New Dictionary(Of Control, Single)
    End Class

    Private ReadOnly Snapshots As New Dictionary(Of Form, LayoutSnapshot)

    Public Sub Attach(target As Form)
        If Snapshots.ContainsKey(target) Then Return
        Dim snapshot As New LayoutSnapshot With {.ClientSize = target.ClientSize}
        SaveControls(target.Controls, snapshot)
        Snapshots(target) = snapshot
        AddHandler target.Resize, Sub() ApplyScale(target, snapshot)
    End Sub

    Private Sub SaveControls(controls As Control.ControlCollection, snapshot As LayoutSnapshot)
        For Each control As Control In controls
            snapshot.Bounds(control) = control.Bounds
            snapshot.FontSizes(control) = control.Font.Size
            If control.HasChildren Then SaveControls(control.Controls, snapshot)
        Next
    End Sub

    Private Sub ApplyScale(target As Form, snapshot As LayoutSnapshot)
        If snapshot.ClientSize.Width = 0 OrElse snapshot.ClientSize.Height = 0 Then Return
        Dim scaleX As Single = CSng(target.ClientSize.Width) / snapshot.ClientSize.Width
        Dim scaleY As Single = CSng(target.ClientSize.Height) / snapshot.ClientSize.Height
        Dim fontScale As Single = Math.Min(scaleX, scaleY)
        For Each control In snapshot.Bounds.Keys
            Dim original = snapshot.Bounds(control)
            control.Bounds = New Rectangle(CInt(original.X * scaleX), CInt(original.Y * scaleY), Math.Max(1, CInt(original.Width * scaleX)), Math.Max(1, CInt(original.Height * scaleY)))
            Dim size = Math.Max(6.0F, snapshot.FontSizes(control) * fontScale)
            control.Font = New Font(control.Font.FontFamily, size, control.Font.Style)
        Next
    End Sub
End Module
