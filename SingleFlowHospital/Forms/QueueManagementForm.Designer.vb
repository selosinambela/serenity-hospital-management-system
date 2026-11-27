Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Helpers

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class QueueManagementForm
        Inherits Form

        Private components As ComponentModel.IContainer
        Friend WithEvents cboUnit As ComboBox
        Friend WithEvents cboClinic As ComboBox
        Friend WithEvents txtCounter As TextBox
        Friend WithEvents dtpDate As DateTimePicker
        Friend WithEvents btnRefresh As Button
        Friend WithEvents btnCallNext As Button
        Friend WithEvents btnCallSelected As Button
        Friend WithEvents btnAdvance As Button
        Friend WithEvents dgvQueue As DataGridView
        Friend WithEvents lblLastCall As Label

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
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 90))
            root.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

            Dim filters As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 8, .RowCount = 2, .Padding = New Padding(0, 3, 0, 3)}
            filters.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 150))
            filters.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 210))
            filters.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 180))
            filters.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 180))
            filters.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 115))
            filters.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            filters.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 1))
            filters.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 1))
            filters.RowStyles.Add(New RowStyle(SizeType.Absolute, 26))
            filters.RowStyles.Add(New RowStyle(SizeType.Absolute, 48))
            filters.Controls.Add(UiFactory.CreateLabel("Unit", True), 0, 0)
            filters.Controls.Add(UiFactory.CreateLabel("Poliklinik", True), 1, 0)
            filters.Controls.Add(UiFactory.CreateLabel("Tanggal", True), 2, 0)
            filters.Controls.Add(UiFactory.CreateLabel("Loket / Ruang", True), 3, 0)
            cboUnit = UiFactory.CreateComboBox() : cboUnit.Dock = DockStyle.Fill : cboUnit.Items.AddRange(New Object() {"LOKET", "POLI", "APOTEK", "KASIR"}) : cboUnit.SelectedIndex = 0
            cboClinic = UiFactory.CreateComboBox() : cboClinic.Dock = DockStyle.Fill
            dtpDate = New DateTimePicker() With {.Dock = DockStyle.Fill, .Format = DateTimePickerFormat.Custom, .CustomFormat = "dd MMM yyyy", .Value = Date.Today}
            txtCounter = UiFactory.CreateTextBox() : txtCounter.Dock = DockStyle.Fill : txtCounter.Text = "Loket 1"
            btnRefresh = UiFactory.CreateSecondaryButton("Muat", 100) : btnRefresh.Dock = DockStyle.Fill
            filters.Controls.Add(cboUnit, 0, 1)
            filters.Controls.Add(cboClinic, 1, 1)
            filters.Controls.Add(dtpDate, 2, 1)
            filters.Controls.Add(txtCounter, 3, 1)
            filters.Controls.Add(btnRefresh, 4, 1)

            Dim actions As New FlowLayoutPanel() With {.Dock = DockStyle.Fill, .AutoSize = True, .FlowDirection = FlowDirection.LeftToRight, .WrapContents = True, .Padding = New Padding(0, 8, 0, 5)}
            btnCallNext = UiFactory.CreatePrimaryButton("Panggil Berikutnya", 160)
            btnCallSelected = UiFactory.CreateSecondaryButton("Panggil Terpilih", 150)
            btnAdvance = UiFactory.CreatePrimaryButton("Proses Terpilih", 160)
            lblLastCall = New Label() With {.AutoSize = True, .Font = Theme.FontBodyBold, .ForeColor = Theme.PrimaryDark, .Margin = New Padding(18, 10, 0, 0)}
            actions.Controls.AddRange(New Control() {btnCallNext, btnCallSelected, btnAdvance, lblLastCall})
            dgvQueue = UiFactory.CreateGrid() : dgvQueue.Dock = DockStyle.Fill
            AddHandler dgvQueue.CellFormatting, AddressOf UiFactory.FormatStatusCells
            root.Controls.Add(filters, 0, 0)
            root.Controls.Add(actions, 0, 1)
            root.Controls.Add(dgvQueue, 0, 2)
            Controls.Add(root)
        End Sub
    End Class
End Namespace
