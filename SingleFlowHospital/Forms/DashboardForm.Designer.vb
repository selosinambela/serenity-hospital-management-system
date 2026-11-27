Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Controls
Imports SingleFlowHospital.Helpers

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class DashboardForm
        Inherits Form

        Private components As ComponentModel.IContainer
        Friend WithEvents dtpDate As DateTimePicker
        Friend WithEvents cboClinic As ComboBox
        Friend WithEvents btnRefresh As Button
        Friend WithEvents cardPatients As MetricCard
        Friend WithEvents cardQuota As MetricCard
        Friend WithEvents cardQueue As MetricCard
        Friend WithEvents cardRevenue As MetricCard
        Friend WithEvents dgvRecent As DataGridView
        Friend WithEvents lblLastSync As Label

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
            MyBase.Dispose(disposing)
        End Sub

        Private Sub InitializeComponent()
            components = New ComponentModel.Container()
            AutoScaleDimensions = New SizeF(96.0F, 96.0F)
            AutoScaleMode = AutoScaleMode.Dpi
            Icon = BrandAssets.HospitalIcon
            SuspendLayout()
            BackColor = Theme.Background
            Font = Theme.FontBody
            Padding = New Padding(6)

            Dim root As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 4}
            root.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 145))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 42))
            root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

            Dim filters As New FlowLayoutPanel() With {.Dock = DockStyle.Fill, .AutoSize = True, .FlowDirection = FlowDirection.LeftToRight, .WrapContents = True, .Padding = New Padding(0, 7, 0, 5)}
            filters.Controls.Add(UiFactory.CreateLabel("Tanggal", True))
            dtpDate = New DateTimePicker() With {.Format = DateTimePickerFormat.Custom, .CustomFormat = "dd MMMM yyyy", .Width = 240, .Height = 34, .Font = Theme.FontBody}
            filters.Controls.Add(dtpDate)
            filters.Controls.Add(UiFactory.CreateLabel("Poliklinik", True))
            cboClinic = UiFactory.CreateComboBox() : cboClinic.Width = 250
            filters.Controls.Add(cboClinic)
            btnRefresh = UiFactory.CreatePrimaryButton("Sinkronkan", 125)
            filters.Controls.Add(btnRefresh)
            lblLastSync = New Label() With {.AutoSize = True, .Font = Theme.FontSmall, .ForeColor = Theme.TextSecondary, .Margin = New Padding(14, 12, 0, 0)}
            filters.Controls.Add(lblLastSync)

            Dim cards As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 4, .RowCount = 1, .Padding = New Padding(0, 4, 0, 10)}
            For index = 1 To 4
                cards.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25))
            Next
            cardPatients = New MetricCard() With {.Title = "Total Pasien Hari Ini", .MetricValue = "0", .Subtitle = "Semua kanal", .Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 12, 0), .AccentColor = Theme.Primary}
            cardQuota = New MetricCard() With {.Title = "Sisa Kuota Poli", .MetricValue = "0", .Subtitle = "Jadwal aktif", .Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 12, 0), .AccentColor = Theme.Info}
            cardQueue = New MetricCard() With {.Title = "Antrean Aktif", .MetricValue = "0", .Subtitle = "Belum selesai", .Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 12, 0), .AccentColor = Theme.Warning}
            cardRevenue = New MetricCard() With {.Title = "Pendapatan / Klaim", .MetricValue = "Rp0", .Subtitle = "Tunai Rp0 • BPJS Rp0", .Dock = DockStyle.Fill, .Margin = New Padding(0), .AccentColor = Theme.Success}
            cards.Controls.Add(cardPatients, 0, 0)
            cards.Controls.Add(cardQuota, 1, 0)
            cards.Controls.Add(cardQueue, 2, 0)
            cards.Controls.Add(cardRevenue, 3, 0)
            Dim compactCards As Boolean? = Nothing
            AddHandler root.SizeChanged,
                Sub(sender, e)
                    Dim compact = root.ClientSize.Width < 1120
                    If compactCards.HasValue AndAlso compactCards.Value = compact Then Return
                    compactCards = compact
                    cards.SuspendLayout()
                    cards.ColumnCount = If(compact, 2, 4)
                    cards.RowCount = If(compact, 2, 1)
                    cards.ColumnStyles.Clear()
                    cards.RowStyles.Clear()
                    For index = 1 To cards.ColumnCount
                        cards.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F / cards.ColumnCount))
                    Next
                    For index = 1 To cards.RowCount
                        cards.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F / cards.RowCount))
                    Next
                    Dim items As Control() = {cardPatients, cardQuota, cardQueue, cardRevenue}
                    For index = 0 To items.Length - 1
                        cards.SetCellPosition(items(index), New TableLayoutPanelCellPosition(index Mod cards.ColumnCount, index \ cards.ColumnCount))
                    Next
                    root.RowStyles(1).Height = If(compact, 280.0F, 145.0F)
                    cards.ResumeLayout(True)
                End Sub

            Dim sectionTitle As New Label() With {.Text = "Aktivitas Pendaftaran Terbaru", .Dock = DockStyle.Fill, .Font = Theme.FontSubtitle, .ForeColor = Theme.TextPrimary, .TextAlign = ContentAlignment.MiddleLeft}
            dgvRecent = UiFactory.CreateGrid()
            dgvRecent.Dock = DockStyle.Fill
            AddHandler dgvRecent.CellFormatting, AddressOf UiFactory.FormatStatusCells

            root.Controls.Add(filters, 0, 0)
            root.Controls.Add(cards, 0, 1)
            root.Controls.Add(sectionTitle, 0, 2)
            root.Controls.Add(dgvRecent, 0, 3)
            Controls.Add(root)
            ResumeLayout(False)
        End Sub
    End Class
End Namespace
