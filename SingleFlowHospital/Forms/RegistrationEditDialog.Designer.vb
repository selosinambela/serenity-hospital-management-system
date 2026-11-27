Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Controls
Imports SingleFlowHospital.Helpers

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class RegistrationEditDialog
        Inherits Form

        Private components As ComponentModel.IContainer
        Friend WithEvents cboChannel As ComboBox
        Friend WithEvents cboPayer As ComboBox
        Friend WithEvents txtBpjs As TextBox
        Friend WithEvents btnCheckBpjs As Button
        Friend WithEvents lblBpjs As Label
        Friend WithEvents txtNotes As TextBox
        Friend WithEvents btnSave As Button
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
            ClientSize = New Size(620, 460)
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            StartPosition = FormStartPosition.CenterParent
            ShowInTaskbar = False
            Text = "Ubah Pendaftaran"
            BackColor = Theme.Background
            Font = Theme.FontBody
            Padding = New Padding(20)

            Dim card As New RoundedPanel() With {.Dock = DockStyle.Fill, .Padding = New Padding(26), .CornerRadius = 16, .BorderColor = Theme.Border, .BorderThickness = 1}
            Dim layout As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 9}
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 45))
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 28))
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 45))
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 28))
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 78))
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 28))
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 28))
            layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 52))
            Dim title As New Label() With {.Text = "Ubah Kanal dan Penjamin", .Dock = DockStyle.Fill, .Font = Theme.FontSubtitle, .ForeColor = Theme.TextPrimary}
            cboChannel = UiFactory.CreateComboBox() : cboChannel.Dock = DockStyle.Fill : cboChannel.Items.AddRange(New Object() {"LOKET", "ONLINE", "KIOSK"})
            Dim bpjsPanel As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 2}
            bpjsPanel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            bpjsPanel.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 120))
            cboPayer = UiFactory.CreateComboBox() : cboPayer.Dock = DockStyle.Fill : cboPayer.Items.AddRange(New Object() {"UMUM", "BPJS"})
            txtBpjs = UiFactory.CreateTextBox() : txtBpjs.Dock = DockStyle.Fill : txtBpjs.MaxLength = 13
            btnCheckBpjs = UiFactory.CreateSecondaryButton("Cek BPJS", 110) : btnCheckBpjs.Dock = DockStyle.Fill
            lblBpjs = New Label() With {.Dock = DockStyle.Fill, .Font = Theme.FontSmallBold, .ForeColor = Theme.TextSecondary}
            bpjsPanel.Controls.Add(cboPayer, 0, 0)
            bpjsPanel.SetColumnSpan(cboPayer, 2)
            bpjsPanel.Controls.Add(txtBpjs, 0, 1)
            bpjsPanel.Controls.Add(btnCheckBpjs, 1, 1)
            txtNotes = UiFactory.CreateTextBox(True) : txtNotes.Dock = DockStyle.Fill : txtNotes.ScrollBars = ScrollBars.Vertical
            Dim buttons As New FlowLayoutPanel() With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.RightToLeft, .Padding = New Padding(0, 7, 0, 0)}
            btnSave = UiFactory.CreatePrimaryButton("Simpan", 110)
            btnCancel = UiFactory.CreateSecondaryButton("Batal", 100) : btnCancel.DialogResult = DialogResult.Cancel
            buttons.Controls.Add(btnSave)
            buttons.Controls.Add(btnCancel)
            layout.Controls.Add(title, 0, 0)
            layout.Controls.Add(UiFactory.CreateLabel("Kanal", True), 0, 1)
            layout.Controls.Add(cboChannel, 0, 2)
            layout.Controls.Add(UiFactory.CreateLabel("Penjamin dan nomor BPJS", True), 0, 3)
            layout.Controls.Add(bpjsPanel, 0, 4)
            layout.Controls.Add(lblBpjs, 0, 5)
            layout.Controls.Add(UiFactory.CreateLabel("Catatan", True), 0, 6)
            layout.Controls.Add(txtNotes, 0, 7)
            layout.Controls.Add(buttons, 0, 8)
            card.Controls.Add(layout)
            Controls.Add(card)
            CancelButton = btnCancel
        End Sub
    End Class
End Namespace
