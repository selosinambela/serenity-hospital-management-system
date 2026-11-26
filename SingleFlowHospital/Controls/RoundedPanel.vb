Option Strict On
Option Explicit On
Option Infer On

Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports SingleFlowHospital.Helpers

Namespace Controls
    Public Class RoundedPanel
        Inherits Panel

        Public Property CornerRadius As Integer = 14
        Public Property BorderColor As Color = Color.Transparent
        Public Property BorderThickness As Integer = 0

        Public Sub New()
            DoubleBuffered = True
            BackColor = Color.White
            Font = Theme.FontBody
            Padding = New Padding(1)
        End Sub

        Protected Overrides Sub OnResize(e As EventArgs)
            MyBase.OnResize(e)
            UpdateRegion()
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit
            Using path = CreateRoundedPath(ClientRectangle, CornerRadius)
                Using brush As New SolidBrush(BackColor)
                    e.Graphics.FillPath(brush, path)
                End Using
                If BorderThickness > 0 AndAlso BorderColor <> Color.Transparent Then
                    Using pen As New Pen(BorderColor, BorderThickness)
                        e.Graphics.DrawPath(pen, path)
                    End Using
                End If
            End Using
            MyBase.OnPaint(e)
        End Sub

        Private Sub UpdateRegion()
            If Width <= 0 OrElse Height <= 0 Then Return
            Using path = CreateRoundedPath(ClientRectangle, CornerRadius)
                Dim previousRegion = Region
                Region = New Region(path)
                If previousRegion IsNot Nothing Then previousRegion.Dispose()
            End Using
        End Sub

        Private Shared Function CreateRoundedPath(rectangle As Rectangle, radius As Integer) As GraphicsPath
            Dim path As New GraphicsPath()
            Dim diameter = Math.Max(2, Math.Min(radius * 2, Math.Min(rectangle.Width, rectangle.Height)))
            Dim arc As New Rectangle(rectangle.X, rectangle.Y, diameter, diameter)
            path.AddArc(arc, 180, 90)
            arc.X = rectangle.Right - diameter
            path.AddArc(arc, 270, 90)
            arc.Y = rectangle.Bottom - diameter
            path.AddArc(arc, 0, 90)
            arc.X = rectangle.Left
            path.AddArc(arc, 90, 90)
            path.CloseFigure()
            Return path
        End Function
    End Class
End Namespace
