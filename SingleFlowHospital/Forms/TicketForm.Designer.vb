Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Controls
Imports SingleFlowHospital.Helpers

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class TicketForm
        Inherits Form

        Private components As ComponentModel.IContainer
        Friend WithEvents picQr As PictureBox
        Friend WithEvents lblQueue As Label
        Friend WithEvents lblCode As Label
        Friend WithEvents lblPatient As Label
        Friend WithEvents lblMedicalRecord As Label
        Friend WithEvents lblClinic As Label
        Friend WithEvents lblDoctor As Label
        Friend WithEvents lblDate As Label
        Friend WithEvents lblPayer As Label
        Friend WithEvents btnPrint As Button
        Friend WithEvents btnClose As Button

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing Then
                If picQr IsNot Nothing AndAlso picQr.Image IsNot Nothing Then picQr.Image.Dispose()
                If components IsNot Nothing Then components.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        Private Sub InitializeComponent()
            components = New ComponentModel.Container()
            AutoScaleDimensions = New SizeF(96.0F, 96.0F)
            AutoScaleMode = AutoScaleMode.Dpi
            Icon = BrandAssets.HospitalIcon
            ClientSize = New Size(760, 560)
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            StartPosition = FormStartPosition.CenterParent
            ShowInTaskbar = False
            Text = "Tiket Pendaftaran"
            BackColor = Theme.Background
            Font = Theme.FontBody
            Padding = New Padding(22)

            Dim card As New RoundedPanel() With {.Dock = DockStyle.Fill, .Padding = New Padding(30), .CornerRadius = 20, .BorderColor = Theme.Border, .BorderThickness = 1}
            Dim root As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 3}
            root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 58))
            root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 42))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 80))
            root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 60))
            Dim header As New Label() With {.Text = AppConfig.HospitalName & Environment.NewLine & "TIKET PENDAFTARAN & CHECK-IN", .Dock = DockStyle.Fill, .Font = Theme.FontSubtitle, .ForeColor = Theme.TextPrimary, .TextAlign = ContentAlignment.MiddleLeft}
            root.Controls.Add(header, 0, 0)
            root.SetColumnSpan(header, 2)

            Dim info As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 9, .Padding = New Padding(0, 5, 20, 0)}
            info.RowStyles.Add(New RowStyle(SizeType.Absolute, 90))
            For i = 1 To 8
                info.RowStyles.Add(New RowStyle(SizeType.Absolute, 35))
            Next
            lblQueue = New Label() With {.Text = "U-000", .Dock = DockStyle.Fill, .Font = Theme.FontQueue, .ForeColor = Theme.PrimaryDark, .TextAlign = ContentAlignment.MiddleLeft}
            lblPatient = CreateInfoLabel()
            lblMedicalRecord = CreateInfoLabel()
            lblClinic = CreateInfoLabel()
            lblDoctor = CreateInfoLabel()
            lblDate = CreateInfoLabel()
            lblPayer = CreateInfoLabel()
            lblCode = CreateInfoLabel()
            Dim instruction As New Label() With {.Text = "Tunjukkan QR atau masukkan kode tiket pada mesin check-in.", .Dock = DockStyle.Fill, .Font = Theme.FontSmallBold, .ForeColor = Theme.Warning}
            info.Controls.Add(lblQueue, 0, 0)
            info.Controls.Add(lblPatient, 0, 1)
            info.Controls.Add(lblMedicalRecord, 0, 2)
            info.Controls.Add(lblClinic, 0, 3)
            info.Controls.Add(lblDoctor, 0, 4)
            info.Controls.Add(lblDate, 0, 5)
            info.Controls.Add(lblPayer, 0, 6)
            info.Controls.Add(lblCode, 0, 7)
            info.Controls.Add(instruction, 0, 8)
            picQr = New PictureBox() With {.Dock = DockStyle.Fill, .SizeMode = PictureBoxSizeMode.Zoom, .BackColor = Color.White, .Margin = New Padding(20)}
            root.Controls.Add(info, 0, 1)
            root.Controls.Add(picQr, 1, 1)

            Dim buttons As New FlowLayoutPanel() With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.RightToLeft, .Padding = New Padding(0, 10, 0, 0)}
            btnClose = UiFactory.CreateSecondaryButton("Tutup", 110)
            btnPrint = UiFactory.CreatePrimaryButton("Pratinjau Cetak", 150)
            buttons.Controls.Add(btnClose)
            buttons.Controls.Add(btnPrint)
            root.Controls.Add(buttons, 0, 2)
            root.SetColumnSpan(buttons, 2)
            card.Controls.Add(root)
            Controls.Add(card)
        End Sub

        Private Shared Function CreateInfoLabel() As Label
            Return New Label() With {.Dock = DockStyle.Fill, .Font = Theme.FontBody, .ForeColor = Theme.TextPrimary, .TextAlign = ContentAlignment.MiddleLeft}
        End Function
    End Class
End Namespace
