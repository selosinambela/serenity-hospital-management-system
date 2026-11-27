Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Controls
Imports SingleFlowHospital.Helpers

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class CheckInForm
        Inherits Form

        Private components As ComponentModel.IContainer
        Friend WithEvents txtCode As TextBox
        Friend WithEvents btnCheckIn As Button
        Friend WithEvents lblResultTitle As Label
        Friend WithEvents lblResultQueue As Label
        Friend WithEvents lblResultPatient As Label
        Friend WithEvents dgvRecent As DataGridView
        Friend WithEvents btnRefresh As Button

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
            MyBase.Dispose(disposing)
        End Sub

        Private Sub InitializeComponent()
            components = New ComponentModel.Container()
            AutoScaleDimensions = New SizeF(96.0F, 96.0F)
            AutoScaleMode = AutoScaleMode.Dpi
            Icon = BrandAssets.HospitalIcon
            BackColor = Theme.Background
            Font = Theme.FontBody
            Padding = New Padding(8)

            Dim root As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3}
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 250))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 48))
            root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

            Dim top As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1, .Padding = New Padding(0, 0, 0, 12)}
            top.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 56))
            top.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 44))
            Dim scannerCard As New RoundedPanel() With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 8, 0), .Padding = New Padding(20), .CornerRadius = 16, .BorderColor = Theme.Border, .BorderThickness = 1}
            Dim scannerLayout As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 4}
            scannerLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 42))
            scannerLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 54))
            scannerLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 54))
            scannerLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 54))
            scannerLayout.Controls.Add(New Label() With {.Text = "Check-In Tiket QR", .Dock = DockStyle.Fill, .Font = Theme.FontSubtitle, .ForeColor = Theme.TextPrimary}, 0, 0)
            scannerLayout.Controls.Add(New Label() With {.Text = "Scan QR atau masukkan kode REG-... lalu tekan Enter.", .Dock = DockStyle.Fill, .Font = Theme.FontBody, .ForeColor = Theme.TextSecondary, .AutoEllipsis = False, .TextAlign = ContentAlignment.MiddleLeft}, 0, 1)
            txtCode = UiFactory.CreateTextBox() : txtCode.Dock = DockStyle.Fill : txtCode.Font = Theme.FontBodyBold : txtCode.CharacterCasing = CharacterCasing.Upper
            btnCheckIn = UiFactory.CreatePrimaryButton("KONFIRMASI CHECK-IN", 230) : btnCheckIn.Dock = DockStyle.Right
            scannerLayout.Controls.Add(txtCode, 0, 2)
            scannerLayout.Controls.Add(btnCheckIn, 0, 3)
            scannerCard.Controls.Add(scannerLayout)

            Dim resultCard As New RoundedPanel() With {.Dock = DockStyle.Fill, .Margin = New Padding(8, 0, 0, 0), .Padding = New Padding(26), .CornerRadius = 16, .BorderColor = Theme.Border, .BorderThickness = 1}
            lblResultTitle = New Label() With {.Text = "Menunggu tiket...", .Dock = DockStyle.Top, .Height = 35, .Font = Theme.FontBodyBold, .ForeColor = Theme.TextSecondary}
            lblResultQueue = New Label() With {.Text = "—", .Dock = DockStyle.Fill, .Font = Theme.FontQueue, .ForeColor = Theme.PrimaryDark, .TextAlign = ContentAlignment.MiddleCenter}
            lblResultPatient = New Label() With {.Text = "", .Dock = DockStyle.Bottom, .Height = 38, .Font = Theme.FontBodyBold, .ForeColor = Theme.TextPrimary, .TextAlign = ContentAlignment.MiddleCenter}
            resultCard.Controls.Add(lblResultQueue)
            resultCard.Controls.Add(lblResultPatient)
            resultCard.Controls.Add(lblResultTitle)
            top.Controls.Add(scannerCard, 0, 0)
            top.Controls.Add(resultCard, 1, 0)

            Dim listHeader As New Panel() With {.Dock = DockStyle.Fill}
            Dim listTitle As New Label() With {.Text = "Check-In Hari Ini", .Dock = DockStyle.Fill, .Font = Theme.FontSubtitle, .ForeColor = Theme.TextPrimary, .TextAlign = ContentAlignment.MiddleLeft}
            btnRefresh = UiFactory.CreateSecondaryButton("Muat Ulang", 110) : btnRefresh.Dock = DockStyle.Right
            listHeader.Controls.Add(listTitle)
            listHeader.Controls.Add(btnRefresh)
            dgvRecent = UiFactory.CreateGrid() : dgvRecent.Dock = DockStyle.Fill
            AddHandler dgvRecent.CellFormatting, AddressOf UiFactory.FormatStatusCells
            root.Controls.Add(top, 0, 0)
            root.Controls.Add(listHeader, 0, 1)
            root.Controls.Add(dgvRecent, 0, 2)
            Controls.Add(root)
        End Sub
    End Class
End Namespace
