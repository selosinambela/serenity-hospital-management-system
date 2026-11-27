Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Helpers

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class CashierForm
        Inherits Form

        Private components As ComponentModel.IContainer
        Friend WithEvents dtpDate As DateTimePicker
        Friend WithEvents btnRefresh As Button
        Friend WithEvents dgvQueue As DataGridView
        Friend WithEvents lblQueueCount As Label
        Friend WithEvents lblPatientHeader As Label
        Friend WithEvents lblPatientDetail As Label
        Friend WithEvents lblPayer As Label
        Friend WithEvents lblRegistrationFee As Label
        Friend WithEvents lblConsultationFee As Label
        Friend WithEvents lblActionFee As Label
        Friend WithEvents lblMedicineFee As Label
        Friend WithEvents lblTotalBill As Label
        Friend WithEvents lblPatientAmount As Label
        Friend WithEvents cboPaymentMethod As ComboBox
        Friend WithEvents txtAmountPaid As TextBox
        Friend WithEvents lblChange As Label
        Friend WithEvents btnProcess As Button
        Friend WithEvents btnPrint As Button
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
            ForeColor = Theme.TextPrimary

            Dim root As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 2, .BackColor = Theme.Background}
            root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 78.0F))
            root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

            Dim toolbar As New Panel() With {.Dock = DockStyle.Fill, .BackColor = Theme.Surface, .Padding = New Padding(18, 14, 18, 12)}
            Dim toolbarFlow As New FlowLayoutPanel() With {.Dock = DockStyle.Left, .AutoSize = True, .WrapContents = False}
            toolbarFlow.Controls.Add(UiFactory.CreateLabel("Tanggal layanan", True))
            dtpDate = New DateTimePicker() With {
                .Format = DateTimePickerFormat.Custom,
                .CustomFormat = "dd MMMM yyyy",
                .Width = 175,
                .Font = Theme.FontBody,
                .Margin = New Padding(8, 2, 12, 0)
            }
            btnRefresh = UiFactory.CreateSecondaryButton("Sinkronkan", 120)
            toolbarFlow.Controls.Add(dtpDate)
            toolbarFlow.Controls.Add(btnRefresh)
            lblLastSync = New Label() With {
                .Dock = DockStyle.Right,
                .Width = 190,
                .Text = "Belum disinkronkan",
                .TextAlign = ContentAlignment.MiddleRight,
                .Font = Theme.FontSmall,
                .ForeColor = Theme.TextSecondary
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
                    split.SplitterDistance = Math.Clamp(CInt(split.ClientSize.Width * 0.34), split.Panel1MinSize, maxDistance)
                End Sub

            Dim queueCard As New Panel() With {.Dock = DockStyle.Fill, .BackColor = Theme.Surface, .Padding = New Padding(16)}
            Dim queueHeader As New Panel() With {.Dock = DockStyle.Top, .Height = 56}
            Dim queueTitle As New Label() With {.Text = "Menunggu Kasir", .Dock = DockStyle.Fill, .Font = Theme.FontSubtitle, .TextAlign = ContentAlignment.MiddleLeft}
            lblQueueCount = New Label() With {.Text = "0 pasien", .Dock = DockStyle.Right, .Width = 110, .Font = Theme.FontBodyBold, .ForeColor = Theme.PrimaryDark, .TextAlign = ContentAlignment.MiddleRight}
            queueHeader.Controls.Add(queueTitle)
            queueHeader.Controls.Add(lblQueueCount)
            dgvQueue = UiFactory.CreateGrid()
            dgvQueue.Dock = DockStyle.Fill
            AddHandler dgvQueue.CellFormatting, AddressOf UiFactory.FormatStatusCells
            queueCard.Controls.Add(dgvQueue)
            queueCard.Controls.Add(queueHeader)
            split.Panel1.Padding = New Padding(0, 14, 8, 0)
            split.Panel1.Controls.Add(queueCard)

            Dim invoiceCard As New Panel() With {.Dock = DockStyle.Fill, .BackColor = Theme.Surface, .Padding = New Padding(22)}
            Dim patientHeader As New Panel() With {.Dock = DockStyle.Top, .Height = 70}
            lblPatientHeader = New Label() With {.Text = "Belum ada pasien dipilih", .Dock = DockStyle.Top, .Height = 34, .Font = Theme.FontSubtitle, .TextAlign = ContentAlignment.MiddleLeft}
            lblPatientDetail = New Label() With {.Text = "Pilih pasien untuk menghitung tagihan.", .Dock = DockStyle.Fill, .ForeColor = Theme.TextSecondary, .TextAlign = ContentAlignment.TopLeft}
            patientHeader.Controls.Add(lblPatientDetail)
            patientHeader.Controls.Add(lblPatientHeader)

            Dim summary As New TableLayoutPanel() With {
                .Dock = DockStyle.Top,
                .ColumnCount = 2,
                .RowCount = 7,
                .Height = 228,
                .BackColor = Theme.Surface,
                .Padding = New Padding(0, 8, 0, 8)
            }
            summary.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 55.0F))
            summary.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 45.0F))
            For i = 0 To 6
                summary.RowStyles.Add(New RowStyle(SizeType.Percent, 14.2857F))
            Next
            lblPayer = CreateMoneyLabel("-")
            lblRegistrationFee = CreateMoneyLabel("Rp0")
            lblConsultationFee = CreateMoneyLabel("Rp0")
            lblActionFee = CreateMoneyLabel("Rp0")
            lblMedicineFee = CreateMoneyLabel("Rp0")
            lblTotalBill = CreateMoneyLabel("Rp0", True)
            lblPatientAmount = CreateMoneyLabel("Rp0", True)
            AddSummaryRow(summary, 0, "Penjamin", lblPayer)
            AddSummaryRow(summary, 1, "Biaya pendaftaran", lblRegistrationFee)
            AddSummaryRow(summary, 2, "Jasa konsultasi", lblConsultationFee)
            AddSummaryRow(summary, 3, "Tindakan medis", lblActionFee)
            AddSummaryRow(summary, 4, "Obat", lblMedicineFee)
            AddSummaryRow(summary, 5, "Total layanan", lblTotalBill, True)
            AddSummaryRow(summary, 6, "Beban pasien", lblPatientAmount, True)

            Dim paymentPanel As New TableLayoutPanel() With {
                .Dock = DockStyle.Top,
                .ColumnCount = 2,
                .RowCount = 3,
                .Height = 144,
                .Padding = New Padding(0, 12, 0, 0)
            }
            paymentPanel.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 170.0F))
            paymentPanel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            paymentPanel.RowStyles.Add(New RowStyle(SizeType.Absolute, 44.0F))
            paymentPanel.RowStyles.Add(New RowStyle(SizeType.Absolute, 44.0F))
            paymentPanel.RowStyles.Add(New RowStyle(SizeType.Absolute, 44.0F))
            cboPaymentMethod = UiFactory.CreateComboBox()
            cboPaymentMethod.Dock = DockStyle.Fill
            cboPaymentMethod.Items.AddRange(New Object() {"TUNAI", "DEBIT", "QRIS", "TRANSFER", "BPJS"})
            txtAmountPaid = UiFactory.CreateTextBox()
            txtAmountPaid.Dock = DockStyle.Fill
            txtAmountPaid.TextAlign = HorizontalAlignment.Right
            lblChange = New Label() With {.Text = "Rp0", .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleRight, .Font = Theme.FontBodyBold, .ForeColor = Theme.Success}
            paymentPanel.Controls.Add(UiFactory.CreateLabel("Metode", True), 0, 0)
            paymentPanel.Controls.Add(cboPaymentMethod, 1, 0)
            paymentPanel.Controls.Add(UiFactory.CreateLabel("Dibayar", True), 0, 1)
            paymentPanel.Controls.Add(txtAmountPaid, 1, 1)
            paymentPanel.Controls.Add(UiFactory.CreateLabel("Kembalian", True), 0, 2)
            paymentPanel.Controls.Add(lblChange, 1, 2)

            Dim actionPanel As New FlowLayoutPanel() With {
                .Dock = DockStyle.Bottom,
                .Height = 58,
                .FlowDirection = FlowDirection.RightToLeft,
                .WrapContents = False,
                .Padding = New Padding(0, 12, 0, 0)
            }
            btnProcess = UiFactory.CreatePrimaryButton("Selesaikan Pembayaran", 205)
            btnProcess.Enabled = False
            btnPrint = UiFactory.CreateSecondaryButton("Cetak Struk / Bukti", 175)
            btnPrint.Enabled = False
            actionPanel.Controls.Add(btnProcess)
            actionPanel.Controls.Add(btnPrint)

            invoiceCard.Controls.Add(paymentPanel)
            invoiceCard.Controls.Add(summary)
            invoiceCard.Controls.Add(patientHeader)
            invoiceCard.Controls.Add(actionPanel)
            split.Panel2.Padding = New Padding(8, 14, 0, 0)
            split.Panel2.Controls.Add(invoiceCard)

            root.Controls.Add(toolbar, 0, 0)
            root.Controls.Add(split, 0, 1)
            Controls.Add(root)
            ResumeLayout(False)
        End Sub

        Private Shared Function CreateMoneyLabel(text As String, Optional emphasized As Boolean = False) As Label
            Return New Label() With {
                .Text = text,
                .Dock = DockStyle.Fill,
                .Font = If(emphasized, Theme.FontSubtitle, Theme.FontBodyBold),
                .ForeColor = If(emphasized, Theme.PrimaryDark, Theme.TextPrimary),
                .TextAlign = ContentAlignment.MiddleRight
            }
        End Function

        Private Shared Sub AddSummaryRow(table As TableLayoutPanel, rowIndex As Integer, caption As String, valueLabel As Label, Optional emphasized As Boolean = False)
            Dim label As New Label() With {
                .Text = caption,
                .Dock = DockStyle.Fill,
                .Font = If(emphasized, Theme.FontBodyBold, Theme.FontBody),
                .ForeColor = If(emphasized, Theme.TextPrimary, Theme.TextSecondary),
                .TextAlign = ContentAlignment.MiddleLeft
            }
            table.Controls.Add(label, 0, rowIndex)
            table.Controls.Add(valueLabel, 1, rowIndex)
        End Sub
    End Class
End Namespace
