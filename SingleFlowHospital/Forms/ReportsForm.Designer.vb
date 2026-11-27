Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Helpers

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class ReportsForm
        Inherits Form

        Private components As ComponentModel.IContainer
        Friend WithEvents dtpFrom As DateTimePicker
        Friend WithEvents dtpTo As DateTimePicker
        Friend WithEvents cboClinic As ComboBox
        Friend WithEvents cboReportType As ComboBox
        Friend WithEvents btnRefresh As Button
        Friend WithEvents btnExport As Button
        Friend WithEvents dgvReport As DataGridView
        Friend WithEvents lblRecordCount As Label
        Friend WithEvents lblTotalService As Label
        Friend WithEvents lblPatientRevenue As Label
        Friend WithEvents lblBpjsValue As Label
        Friend WithEvents txtSearch As TextBox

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
            ForeColor = Theme.TextPrimary

            Dim root As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .BackColor = Theme.Background}
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 174.0F))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 108.0F))
            root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

            Dim filterCard As New Panel() With {.Dock = DockStyle.Fill, .BackColor = Theme.Surface, .Padding = New Padding(16, 12, 16, 10)}
            Dim filters As New FlowLayoutPanel() With {.Dock = DockStyle.Top, .AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink, .WrapContents = True, .FlowDirection = FlowDirection.LeftToRight}
            cboReportType = UiFactory.CreateComboBox()
            cboReportType.Width = 150
            cboReportType.Items.AddRange(New Object() {"Pembayaran", "Pendaftaran"})
            cboReportType.SelectedIndex = 0
            dtpFrom = New DateTimePicker() With {.Format = DateTimePickerFormat.Custom, .CustomFormat = "dd MMM yyyy", .Width = 145, .Font = Theme.FontBody}
            dtpTo = New DateTimePicker() With {.Format = DateTimePickerFormat.Custom, .CustomFormat = "dd MMM yyyy", .Width = 145, .Font = Theme.FontBody}
            cboClinic = UiFactory.CreateComboBox()
            cboClinic.Width = 180
            btnRefresh = UiFactory.CreateSecondaryButton("Tampilkan", 115)
            btnExport = UiFactory.CreatePrimaryButton("Ekspor CSV", 120)
            filters.Controls.Add(UiFactory.CreateLabel("Laporan", True))
            filters.Controls.Add(cboReportType)
            filters.Controls.Add(UiFactory.CreateLabel("Dari", True))
            filters.Controls.Add(dtpFrom)
            filters.Controls.Add(UiFactory.CreateLabel("Sampai", True))
            filters.Controls.Add(dtpTo)
            filters.Controls.Add(UiFactory.CreateLabel("Poli", True))
            filters.Controls.Add(cboClinic)
            filters.Controls.Add(btnRefresh)
            filters.Controls.Add(btnExport)

            Dim searchFlow As New FlowLayoutPanel() With {.Dock = DockStyle.Bottom, .Height = 44, .WrapContents = False}
            searchFlow.Controls.Add(UiFactory.CreateLabel("Cari", True))
            txtSearch = UiFactory.CreateTextBox()
            txtSearch.Width = 340
            txtSearch.PlaceholderText = "Cari pasien, invoice, dokter, status..."
            searchFlow.Controls.Add(txtSearch)
            filterCard.Controls.Add(searchFlow)
            filterCard.Controls.Add(filters)

            Dim metrics As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 4, .RowCount = 1, .BackColor = Theme.Background, .Padding = New Padding(0, 12, 0, 12)}
            For i = 0 To 3
                metrics.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
            Next
            lblRecordCount = CreateMetricValue("0")
            lblTotalService = CreateMetricValue("Rp0")
            lblPatientRevenue = CreateMetricValue("Rp0")
            lblBpjsValue = CreateMetricValue("Rp0")
            metrics.Controls.Add(CreateMetricCard("Jumlah Data", lblRecordCount), 0, 0)
            metrics.Controls.Add(CreateMetricCard("Nilai Layanan", lblTotalService), 1, 0)
            metrics.Controls.Add(CreateMetricCard("Beban pasien", lblPatientRevenue), 2, 0)
            metrics.Controls.Add(CreateMetricCard("Nilai BPJS", lblBpjsValue), 3, 0)

            Dim gridCard As New Panel() With {.Dock = DockStyle.Fill, .BackColor = Theme.Surface, .Padding = New Padding(16)}
            dgvReport = UiFactory.CreateGrid()
            dgvReport.Dock = DockStyle.Fill
            AddHandler dgvReport.CellFormatting, AddressOf UiFactory.FormatStatusCells
            gridCard.Controls.Add(dgvReport)

            root.Controls.Add(filterCard, 0, 0)
            root.Controls.Add(metrics, 0, 1)
            root.Controls.Add(gridCard, 0, 2)
            Controls.Add(root)
            ResumeLayout(False)
        End Sub

        Private Shared Function CreateMetricValue(text As String) As Label
            Return New Label() With {.Text = text, .Dock = DockStyle.Fill, .Font = Theme.FontSubtitle, .ForeColor = Theme.PrimaryDark, .TextAlign = ContentAlignment.MiddleLeft}
        End Function

        Private Shared Function CreateMetricCard(caption As String, valueLabel As Label) As Panel
            Dim card As New Panel() With {.Dock = DockStyle.Fill, .BackColor = Theme.Surface, .Margin = New Padding(6, 0, 6, 0), .Padding = New Padding(16, 10, 16, 8)}
            Dim label As New Label() With {.Text = caption, .Dock = DockStyle.Top, .Height = 25, .Font = Theme.FontSmallBold, .ForeColor = Theme.TextSecondary}
            card.Controls.Add(valueLabel)
            card.Controls.Add(label)
            Return card
        End Function
    End Class
End Namespace
