Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Controls
Imports SingleFlowHospital.Helpers

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class QueueDisplayForm
        Inherits Form

        Private components As ComponentModel.IContainer
        Friend WithEvents lblClock As Label
        Friend WithEvents lblLoketQueue As Label
        Friend WithEvents lblLoketCounter As Label
        Friend WithEvents lblPoliQueue As Label
        Friend WithEvents lblPoliCounter As Label
        Friend WithEvents lblApotekQueue As Label
        Friend WithEvents lblApotekCounter As Label
        Friend WithEvents lblKasirQueue As Label
        Friend WithEvents lblKasirCounter As Label
        Friend WithEvents dgvCalls As DataGridView
        Friend WithEvents dgvActive As DataGridView
        Friend WithEvents lblSync As Label

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
            MyBase.Dispose(disposing)
        End Sub

        Private Sub InitializeComponent()
            components = New ComponentModel.Container()
            AutoScaleDimensions = New SizeF(96.0F, 96.0F)
            AutoScaleMode = AutoScaleMode.Dpi
            Icon = BrandAssets.HospitalIcon
            Text = "Layar Pemanggil Antrean - " & AppConfig.HospitalName
            WindowState = FormWindowState.Maximized
            MinimumSize = New Size(900, 650)
            BackColor = Theme.Background
            Font = Theme.FontBody
            Padding = New Padding(22)

            Dim root As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 5}
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 92))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 240))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 54))
            root.RowStyles.Add(New RowStyle(SizeType.Percent, 52))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 64))
            Dim header As New Panel() With {.Dock = DockStyle.Fill, .BackColor = Theme.Primary, .Padding = New Padding(28, 0, 28, 0)}
            Dim logo As New PictureBox() With {.Dock = DockStyle.Left, .Width = 72, .Image = BrandAssets.HospitalLogo, .SizeMode = PictureBoxSizeMode.Zoom, .Padding = New Padding(8)}
            Dim title As New Label() With {.Text = AppConfig.HospitalName & Environment.NewLine & "LAYAR ANTREAN", .Dock = DockStyle.Fill, .Font = Theme.FontSubtitle, .ForeColor = Color.White, .TextAlign = ContentAlignment.MiddleLeft}
            lblClock = New Label() With {.Dock = DockStyle.Right, .Width = 240, .Font = Theme.FontBodyBold, .ForeColor = Color.White, .TextAlign = ContentAlignment.MiddleRight}
            header.Controls.Add(title)
            header.Controls.Add(lblClock)
            header.Controls.Add(logo)

            Dim cards As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 4, .RowCount = 1, .Padding = New Padding(0, 16, 0, 14)}
            For i = 1 To 4
                cards.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25))
            Next
            Dim loket = CreateQueueCard("LOKET", lblLoketQueue, lblLoketCounter, Theme.Primary)
            Dim poli = CreateQueueCard("POLI", lblPoliQueue, lblPoliCounter, Theme.Info)
            Dim apotek = CreateQueueCard("APOTEK", lblApotekQueue, lblApotekCounter, Theme.Success)
            Dim kasir = CreateQueueCard("KASIR", lblKasirQueue, lblKasirCounter, Theme.Warning)
            loket.Margin = New Padding(0, 0, 12, 0)
            poli.Margin = New Padding(0, 0, 12, 0)
            apotek.Margin = New Padding(0, 0, 12, 0)
            cards.Controls.Add(loket, 0, 0)
            cards.Controls.Add(poli, 1, 0)
            cards.Controls.Add(apotek, 2, 0)
            cards.Controls.Add(kasir, 3, 0)
            Dim historyTitle As New Label() With {.Text = "Perjalanan Pasien Hari Ini", .Dock = DockStyle.Fill, .Font = Theme.FontSubtitle, .ForeColor = Theme.TextPrimary, .TextAlign = ContentAlignment.MiddleLeft}
            dgvCalls = UiFactory.CreateGrid() : dgvCalls.Dock = DockStyle.Fill
            dgvActive = UiFactory.CreateGrid() : dgvActive.Dock = DockStyle.Fill
            Dim tabs As New TabControl() With {.Dock = DockStyle.Fill, .Font = Theme.FontBodyBold}
            Dim activeTab As New TabPage("Antrean aktif (otomatis)")
            Dim callTab As New TabPage("Riwayat panggilan")
            activeTab.Controls.Add(dgvActive)
            callTab.Controls.Add(dgvCalls)
            tabs.TabPages.AddRange(New TabPage() {activeTab, callTab})
            lblSync = New Label() With {.Dock = DockStyle.Fill, .Text = "Memuat antrean...", .Font = Theme.FontSmall, .TextAlign = ContentAlignment.MiddleLeft}
            root.Controls.Add(header, 0, 0)
            root.Controls.Add(cards, 0, 1)
            root.Controls.Add(historyTitle, 0, 2)
            root.Controls.Add(tabs, 0, 3)
            root.Controls.Add(lblSync, 0, 4)
            Controls.Add(root)
        End Sub

        Private Shared Function CreateQueueCard(unitName As String, ByRef queueLabel As Label, ByRef counterLabel As Label, accent As Color) As RoundedPanel
            Dim card As New RoundedPanel() With {.Dock = DockStyle.Fill, .Padding = New Padding(12), .CornerRadius = 18, .BorderColor = accent, .BorderThickness = 2, .BackColor = Theme.Surface}
            Dim unitLabel As New Label() With {.Text = unitName, .Dock = DockStyle.Top, .Height = 40, .Font = Theme.FontSubtitle, .ForeColor = accent, .TextAlign = ContentAlignment.MiddleCenter}
            queueLabel = New Label() With {.Text = "—", .Dock = DockStyle.Fill, .Font = Theme.FontMetric, .ForeColor = Theme.TextPrimary, .TextAlign = ContentAlignment.MiddleCenter}
            counterLabel = New Label() With {.Text = "Memuat antrean", .Dock = DockStyle.Bottom, .Height = 88, .Font = Theme.FontSmallBold, .ForeColor = Theme.TextSecondary, .TextAlign = ContentAlignment.MiddleCenter}
            card.Controls.Add(queueLabel)
            card.Controls.Add(counterLabel)
            card.Controls.Add(unitLabel)
            Return card
        End Function
    End Class
End Namespace
