Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Helpers

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class PharmacyForm
        Inherits Form

        Private components As ComponentModel.IContainer
        Friend WithEvents dtpDate As DateTimePicker
        Friend WithEvents btnRefresh As Button
        Friend WithEvents btnProcess As Button
        Friend WithEvents dgvQueue As DataGridView
        Friend WithEvents dgvDetails As DataGridView
        Friend WithEvents dgvStock As DataGridView
        Friend WithEvents lblQueueCount As Label
        Friend WithEvents lblPatientHeader As Label
        Friend WithEvents lblPatientDetail As Label
        Friend WithEvents lblMedicineTotal As Label
        Friend WithEvents lblLastSync As Label
        Friend WithEvents tabDetail As TabControl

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
            Padding = New Padding(0)

            Dim root As New TableLayoutPanel() With {
                .Dock = DockStyle.Fill,
                .ColumnCount = 1,
                .RowCount = 2,
                .BackColor = Theme.Background
            }
            root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 78.0F))
            root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

            Dim toolbar As New Panel() With {.Dock = DockStyle.Fill, .BackColor = Theme.Surface, .Padding = New Padding(18, 14, 18, 12)}
            Dim toolbarFlow As New FlowLayoutPanel() With {
                .Dock = DockStyle.Left,
                .AutoSize = True,
                .WrapContents = False,
                .FlowDirection = FlowDirection.LeftToRight
            }
            toolbarFlow.Controls.Add(UiFactory.CreateLabel("Tanggal layanan", True))
            dtpDate = New DateTimePicker() With {
                .Format = DateTimePickerFormat.Custom,
                .CustomFormat = "dd MMMM yyyy",
                .Width = 175,
                .Height = 34,
                .Font = Theme.FontBody,
                .Margin = New Padding(8, 2, 12, 0)
            }
            btnRefresh = UiFactory.CreateSecondaryButton("Sinkronkan", 120)
            btnRefresh.Margin = New Padding(0, 0, 10, 0)
            toolbarFlow.Controls.Add(dtpDate)
            toolbarFlow.Controls.Add(btnRefresh)

            lblLastSync = New Label() With {
                .Dock = DockStyle.Right,
                .Width = 190,
                .TextAlign = ContentAlignment.MiddleRight,
                .ForeColor = Theme.TextSecondary,
                .Font = Theme.FontSmall,
                .Text = "Belum disinkronkan"
            }
            toolbar.Controls.Add(lblLastSync)
            toolbar.Controls.Add(toolbarFlow)

            Dim split As New SplitContainer() With {
                .Size = New Size(700, 300),
                .MinimumSize = New Size(0, 300),
                .Dock = DockStyle.Fill,
                .Orientation = Orientation.Vertical,
                .SplitterDistance = 320,
                .SplitterWidth = 8,
                .BackColor = Theme.Background,
                .Panel1MinSize = 300,
                .Panel2MinSize = 360
            }
            AddHandler split.SizeChanged,
                Sub(sender, e)
                    Dim maxDistance = split.ClientSize.Width - split.Panel2MinSize - split.SplitterWidth
                    If maxDistance < split.Panel1MinSize Then Return
                    split.SplitterDistance = Math.Clamp(CInt(split.ClientSize.Width * 0.35), split.Panel1MinSize, maxDistance)
                End Sub

            Dim queueCard As New Panel() With {.Dock = DockStyle.Fill, .BackColor = Theme.Surface, .Padding = New Padding(16)}
            Dim queueHeader As New Panel() With {.Dock = DockStyle.Top, .Height = 56, .BackColor = Theme.Surface}
            Dim queueTitle As New Label() With {
                .Text = "Antrean E-Resep",
                .Dock = DockStyle.Fill,
                .Font = Theme.FontSubtitle,
                .ForeColor = Theme.TextPrimary,
                .TextAlign = ContentAlignment.MiddleLeft
            }
            lblQueueCount = New Label() With {
                .Text = "0 resep",
                .Dock = DockStyle.Right,
                .Width = 105,
                .Font = Theme.FontBodyBold,
                .ForeColor = Theme.PrimaryDark,
                .TextAlign = ContentAlignment.MiddleRight
            }
            queueHeader.Controls.Add(queueTitle)
            queueHeader.Controls.Add(lblQueueCount)
            dgvQueue = UiFactory.CreateGrid()
            dgvQueue.Dock = DockStyle.Fill
            AddHandler dgvQueue.CellFormatting, AddressOf UiFactory.FormatStatusCells
            queueCard.Controls.Add(dgvQueue)
            queueCard.Controls.Add(queueHeader)
            split.Panel1.Padding = New Padding(0, 14, 8, 0)
            split.Panel1.Controls.Add(queueCard)

            Dim detailCard As New Panel() With {.Dock = DockStyle.Fill, .BackColor = Theme.Surface, .Padding = New Padding(18)}
            Dim patientHeader As New Panel() With {.Dock = DockStyle.Top, .Height = 82, .BackColor = Theme.Surface}
            lblPatientHeader = New Label() With {
                .Text = "Belum ada resep dipilih",
                .Dock = DockStyle.Top,
                .Height = 34,
                .Font = Theme.FontSubtitle,
                .ForeColor = Theme.TextPrimary,
                .TextAlign = ContentAlignment.MiddleLeft
            }
            lblPatientDetail = New Label() With {
                .Text = "Pilih pasien dari antrean untuk melihat detail obat.",
                .Dock = DockStyle.Fill,
                .Font = Theme.FontBody,
                .ForeColor = Theme.TextSecondary,
                .TextAlign = ContentAlignment.TopLeft
            }
            patientHeader.Controls.Add(lblPatientDetail)
            patientHeader.Controls.Add(lblPatientHeader)

            tabDetail = New TabControl() With {.Dock = DockStyle.Fill, .Font = Theme.FontBody}
            Dim tabPrescription As New TabPage("Detail Resep") With {.BackColor = Theme.Surface, .Padding = New Padding(4, 10, 4, 4)}
            dgvDetails = UiFactory.CreateGrid()
            dgvDetails.Dock = DockStyle.Fill
            tabPrescription.Controls.Add(dgvDetails)
            Dim tabStock As New TabPage("Monitoring Stok") With {.BackColor = Theme.Surface, .Padding = New Padding(4, 10, 4, 4)}
            dgvStock = UiFactory.CreateGrid()
            dgvStock.Dock = DockStyle.Fill
            tabStock.Controls.Add(dgvStock)
            tabDetail.TabPages.Add(tabPrescription)
            tabDetail.TabPages.Add(tabStock)

            Dim actionPanel As New Panel() With {.Dock = DockStyle.Bottom, .Height = 70, .BackColor = Theme.Surface, .Padding = New Padding(0, 14, 0, 0)}
            lblMedicineTotal = New Label() With {
                .Text = "Total obat: Rp0",
                .Dock = DockStyle.Fill,
                .Font = Theme.FontSubtitle,
                .ForeColor = Theme.PrimaryDark,
                .TextAlign = ContentAlignment.MiddleLeft
            }
            btnProcess = UiFactory.CreatePrimaryButton("Serahkan Obat", 165)
            btnProcess.Dock = DockStyle.Right
            btnProcess.Enabled = False
            actionPanel.Controls.Add(lblMedicineTotal)
            actionPanel.Controls.Add(btnProcess)

            detailCard.Controls.Add(tabDetail)
            detailCard.Controls.Add(actionPanel)
            detailCard.Controls.Add(patientHeader)
            split.Panel2.Padding = New Padding(8, 14, 0, 0)
            split.Panel2.Controls.Add(detailCard)

            root.Controls.Add(toolbar, 0, 0)
            root.Controls.Add(split, 0, 1)
            Controls.Add(root)
            ResumeLayout(False)
        End Sub
    End Class
End Namespace
