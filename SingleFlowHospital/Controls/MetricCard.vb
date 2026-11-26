Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Helpers
Imports System.Drawing.Drawing2D
Imports System.Drawing.Text

Namespace Controls
    Public NotInheritable Class MetricCard
        Inherits RoundedPanel

        Private ReadOnly titleLabel As Label
        Private ReadOnly valueLabel As Label
        Private ReadOnly subtitleLabel As Label
        Private ReadOnly accentPanel As Panel

        Public Sub New()
            CornerRadius = 16
            BackColor = Theme.Surface
            BorderColor = Theme.Border
            BorderThickness = 1
            MinimumSize = New Size(210, 118)
            Padding = New Padding(18, 16, 18, 14)

            accentPanel = New Panel() With {
                .BackColor = Theme.Primary,
                .Dock = DockStyle.Left,
                .Width = 6
            }
            titleLabel = New Label() With {
                .AutoSize = False,
                .Dock = DockStyle.Top,
                .Height = 26,
                .Font = Theme.FontSmallBold,
                .ForeColor = Theme.TextSecondary,
                .TextAlign = ContentAlignment.MiddleLeft
            }
            valueLabel = New Label() With {
                .AutoSize = False,
                .Dock = DockStyle.Fill,
                .Font = Theme.FontMetric,
                .ForeColor = Theme.TextPrimary,
                .TextAlign = ContentAlignment.MiddleLeft
            }
            subtitleLabel = New Label() With {
                .AutoSize = False,
                .Dock = DockStyle.Bottom,
                .Height = 22,
                .Font = Theme.FontSmall,
                .ForeColor = Theme.TextSecondary,
                .TextAlign = ContentAlignment.MiddleLeft
            }

            Controls.Add(valueLabel)
            Controls.Add(subtitleLabel)
            Controls.Add(titleLabel)
            Controls.Add(accentPanel)
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            MyBase.OnPaint(e)
        End Sub

        Public Property Title As String
            Get
                Return titleLabel.Text
            End Get
            Set(value As String)
                titleLabel.Text = value
            End Set
        End Property

        Public Property MetricValue As String
            Get
                Return valueLabel.Text
            End Get
            Set(value As String)
                valueLabel.Text = value
            End Set
        End Property

        Public Property Subtitle As String
            Get
                Return subtitleLabel.Text
            End Get
            Set(value As String)
                subtitleLabel.Text = value
            End Set
        End Property

        Public Property AccentColor As Color
            Get
                Return accentPanel.BackColor
            End Get
            Set(value As Color)
                accentPanel.BackColor = value
            End Set
        End Property
    End Class
End Namespace
