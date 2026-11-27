Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Controls
Imports SingleFlowHospital.Helpers

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class TextPromptDialog
        Inherits Form

        Private components As ComponentModel.IContainer
        Friend WithEvents lblPrompt As Label
        Friend WithEvents txtInput As TextBox
        Friend WithEvents btnOk As Button
        Friend WithEvents btnCancel As Button

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
            MyBase.Dispose(disposing)
        End Sub

        Private Sub InitializeComponent()
            components = New ComponentModel.Container()
            AutoScaleDimensions = New SizeF(96.0F, 96.0F)
            AutoScaleMode = AutoScaleMode.Dpi
            Icon = BrandAssets.HospitalIcon
            ClientSize = New Size(520, 280)
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            ShowInTaskbar = False
            StartPosition = FormStartPosition.CenterParent
            BackColor = Theme.Background
            Font = Theme.FontBody
            Padding = New Padding(18)

            Dim card As New RoundedPanel() With {.Dock = DockStyle.Fill, .Padding = New Padding(22), .CornerRadius = 16, .BorderColor = Theme.Border, .BorderThickness = 1}
            Dim layout As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3}
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 42))
            layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 52))
            lblPrompt = New Label() With {.Dock = DockStyle.Fill, .Font = Theme.FontBodyBold, .ForeColor = Theme.TextPrimary}
            txtInput = UiFactory.CreateTextBox(True) : txtInput.Dock = DockStyle.Fill : txtInput.ScrollBars = ScrollBars.Vertical
            Dim buttons As New FlowLayoutPanel() With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.RightToLeft, .WrapContents = False, .Padding = New Padding(0, 7, 0, 0)}
            btnOk = UiFactory.CreatePrimaryButton("Simpan", 110)
            btnCancel = UiFactory.CreateSecondaryButton("Batal", 100)
            buttons.Controls.Add(btnOk)
            buttons.Controls.Add(btnCancel)
            layout.Controls.Add(lblPrompt, 0, 0)
            layout.Controls.Add(txtInput, 0, 1)
            layout.Controls.Add(buttons, 0, 2)
            card.Controls.Add(layout)
            Controls.Add(card)
            AcceptButton = btnOk
            CancelButton = btnCancel
        End Sub
    End Class
End Namespace
