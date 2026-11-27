Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Helpers

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class MasterDataForm
        Inherits Form

        Private components As ComponentModel.IContainer
        Friend WithEvents cboEntity As ComboBox
        Friend WithEvents txtSearch As TextBox
        Friend WithEvents btnRefresh As Button
        Friend WithEvents btnAdd As Button
        Friend WithEvents btnEdit As Button
        Friend WithEvents btnDelete As Button
        Friend WithEvents dgvData As DataGridView
        Friend WithEvents lblRecordCount As Label
        Friend WithEvents lblDescription As Label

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
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 92.0F))
            root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 38.0F))

            Dim toolbar As New Panel() With {.Dock = DockStyle.Fill, .BackColor = Theme.Surface, .Padding = New Padding(18, 12, 18, 10)}
            Dim filterFlow As New FlowLayoutPanel() With {
                .Dock = DockStyle.Top,
                .Height = 45,
                .WrapContents = False,
                .FlowDirection = FlowDirection.LeftToRight
            }
            cboEntity = UiFactory.CreateComboBox()
            cboEntity.Width = 190
            cboEntity.Margin = New Padding(0, 1, 12, 0)
            txtSearch = UiFactory.CreateTextBox()
            txtSearch.Width = 270
            txtSearch.Height = 34
            txtSearch.PlaceholderText = "Cari pada data aktif..."
            txtSearch.Margin = New Padding(0, 1, 12, 0)
            btnRefresh = UiFactory.CreateSecondaryButton("Muat Ulang", 115)
            btnRefresh.Margin = New Padding(0, 0, 18, 0)
            btnAdd = UiFactory.CreatePrimaryButton("Tambah", 105)
            btnEdit = UiFactory.CreateSecondaryButton("Ubah", 95)
            btnDelete = UiFactory.CreateDangerButton("Hapus", 95)
            filterFlow.Controls.Add(cboEntity)
            filterFlow.Controls.Add(txtSearch)
            filterFlow.Controls.Add(btnRefresh)
            filterFlow.Controls.Add(btnAdd)
            filterFlow.Controls.Add(btnEdit)
            filterFlow.Controls.Add(btnDelete)
            lblDescription = New Label() With {
                .Dock = DockStyle.Bottom,
                .Height = 25,
                .Text = "Kelola master data rumah sakit.",
                .ForeColor = Theme.TextSecondary,
                .Font = Theme.FontSmall,
                .TextAlign = ContentAlignment.MiddleLeft
            }
            toolbar.Controls.Add(lblDescription)
            toolbar.Controls.Add(filterFlow)

            Dim card As New Panel() With {.Dock = DockStyle.Fill, .BackColor = Theme.Surface, .Padding = New Padding(16)}
            dgvData = UiFactory.CreateGrid()
            dgvData.Dock = DockStyle.Fill
            AddHandler dgvData.CellFormatting, AddressOf UiFactory.FormatStatusCells
            card.Controls.Add(dgvData)

            Dim footer As New Panel() With {.Dock = DockStyle.Fill, .BackColor = Theme.Surface, .Padding = New Padding(16, 0, 16, 0)}
            lblRecordCount = New Label() With {
                .Text = "0 data",
                .Dock = DockStyle.Fill,
                .ForeColor = Theme.TextSecondary,
                .Font = Theme.FontSmall,
                .TextAlign = ContentAlignment.MiddleLeft
            }
            footer.Controls.Add(lblRecordCount)

            root.Controls.Add(toolbar, 0, 0)
            root.Controls.Add(card, 0, 1)
            root.Controls.Add(footer, 0, 2)
            Controls.Add(root)
            ResumeLayout(False)
        End Sub
    End Class
End Namespace
