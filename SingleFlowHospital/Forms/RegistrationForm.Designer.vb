Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Controls
Imports SingleFlowHospital.Helpers

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class RegistrationForm
        Inherits Form

        Private components As ComponentModel.IContainer
        Friend WithEvents tabs As TabControl
        Friend WithEvents txtNik As TextBox
        Friend WithEvents txtPatientName As TextBox
        Friend WithEvents dtpBirthDate As DateTimePicker
        Friend WithEvents cboGender As ComboBox
        Friend WithEvents txtAddress As TextBox
        Friend WithEvents txtPhone As TextBox
        Friend WithEvents txtEmail As TextBox
        Friend WithEvents cboChannel As ComboBox
        Friend WithEvents dtpServiceDate As DateTimePicker
        Friend WithEvents cboClinic As ComboBox
        Friend WithEvents btnLoadSchedules As Button
        Friend WithEvents dgvSchedules As DataGridView
        Friend WithEvents cboPayer As ComboBox
        Friend WithEvents txtBpjs As TextBox
        Friend WithEvents btnValidateBpjs As Button
        Friend WithEvents lblBpjsStatus As Label
        Friend WithEvents txtNotes As TextBox
        Friend WithEvents btnRegister As Button
        Friend WithEvents dtpListDate As DateTimePicker
        Friend WithEvents txtSearch As TextBox
        Friend WithEvents btnListRefresh As Button
        Friend WithEvents btnEditRegistration As Button
        Friend WithEvents btnCancelRegistration As Button
        Friend WithEvents btnDeleteRegistration As Button
        Friend WithEvents dgvRegistrations As DataGridView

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
            Padding = New Padding(4)

            tabs = New TabControl() With {.Dock = DockStyle.Fill, .Font = Theme.FontBodyBold}
            Dim tabNew As New TabPage("Pendaftaran Baru") With {.BackColor = Theme.Background, .Padding = New Padding(10)}
            Dim tabList As New TabPage("Data Pendaftaran") With {.BackColor = Theme.Background, .Padding = New Padding(10)}
            tabs.TabPages.AddRange(New TabPage() {tabNew, tabList})

            Dim newRoot As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1}
            newRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40))
            newRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 60))

            Dim patientCard As New RoundedPanel() With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 8, 0), .Padding = New Padding(22), .CornerRadius = 16, .BorderColor = Theme.Border, .BorderThickness = 1}
            Dim patientLayout As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 15, .AutoScroll = True}
            patientLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 42))
            For i = 1 To 14
                patientLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, If(i Mod 2 = 1, 28, If(i = 10, 82, 43))))
            Next
            Dim patientTitle As New Label() With {.Text = "Data Pasien", .Dock = DockStyle.Fill, .Font = Theme.FontSubtitle, .ForeColor = Theme.TextPrimary}
            txtNik = UiFactory.CreateTextBox() : txtNik.Dock = DockStyle.Fill : txtNik.MaxLength = 16
            txtPatientName = UiFactory.CreateTextBox() : txtPatientName.Dock = DockStyle.Fill : txtPatientName.MaxLength = 150
            dtpBirthDate = New DateTimePicker() With {.Dock = DockStyle.Fill, .Format = DateTimePickerFormat.Custom, .CustomFormat = "dd MMMM yyyy", .MaxDate = Date.Today}
            cboGender = UiFactory.CreateComboBox() : cboGender.Dock = DockStyle.Fill : cboGender.Items.AddRange(New Object() {"L - Laki-laki", "P - Perempuan"}) : cboGender.SelectedIndex = 0
            txtAddress = UiFactory.CreateTextBox(True) : txtAddress.Dock = DockStyle.Fill : txtAddress.ScrollBars = ScrollBars.Vertical
            txtPhone = UiFactory.CreateTextBox() : txtPhone.Dock = DockStyle.Fill : txtPhone.MaxLength = 30
            txtEmail = UiFactory.CreateTextBox() : txtEmail.Dock = DockStyle.Fill : txtEmail.MaxLength = 150
            AddField(patientLayout, patientTitle, 0)
            AddField(patientLayout, UiFactory.CreateLabel("NIK (16 digit)", True), 1)
            AddField(patientLayout, txtNik, 2)
            AddField(patientLayout, UiFactory.CreateLabel("Nama lengkap", True), 3)
            AddField(patientLayout, txtPatientName, 4)
            AddField(patientLayout, UiFactory.CreateLabel("Tanggal lahir", True), 5)
            AddField(patientLayout, dtpBirthDate, 6)
            AddField(patientLayout, UiFactory.CreateLabel("Jenis kelamin", True), 7)
            AddField(patientLayout, cboGender, 8)
            AddField(patientLayout, UiFactory.CreateLabel("Alamat", True), 9)
            AddField(patientLayout, txtAddress, 10)
            AddField(patientLayout, UiFactory.CreateLabel("Telepon", True), 11)
            AddField(patientLayout, txtPhone, 12)
            AddField(patientLayout, UiFactory.CreateLabel("Email (opsional)", True), 13)
            AddField(patientLayout, txtEmail, 14)
            patientCard.Controls.Add(patientLayout)

            Dim serviceCard As New RoundedPanel() With {.Dock = DockStyle.Fill, .Margin = New Padding(8, 0, 0, 0), .Padding = New Padding(22), .CornerRadius = 16, .BorderColor = Theme.Border, .BorderThickness = 1}
            Dim serviceLayout As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 9}
            serviceLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 42))
            serviceLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 82))
            serviceLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 54))
            serviceLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 44))
            serviceLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 54))
            serviceLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 82))
            serviceLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 48))
            serviceLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 20))
            serviceLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 58))
            Dim serviceTitle As New Label() With {.Text = "Layanan, Kuota, dan Penjamin", .Dock = DockStyle.Fill, .Font = Theme.FontSubtitle, .ForeColor = Theme.TextPrimary}

            Dim channelPanel As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 4, .RowCount = 2}
            channelPanel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20))
            channelPanel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 26))
            channelPanel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 24))
            channelPanel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 30))
            channelPanel.RowStyles.Add(New RowStyle(SizeType.Absolute, 26))
            channelPanel.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            channelPanel.Controls.Add(UiFactory.CreateLabel("Kanal", True), 0, 0)
            channelPanel.Controls.Add(UiFactory.CreateLabel("Tanggal", True), 1, 0)
            channelPanel.Controls.Add(UiFactory.CreateLabel("Poliklinik", True), 2, 0)
            cboChannel = UiFactory.CreateComboBox() : cboChannel.Dock = DockStyle.Fill : cboChannel.Items.AddRange(New Object() {"LOKET", "ONLINE", "KIOSK"}) : cboChannel.SelectedIndex = 0
            dtpServiceDate = New DateTimePicker() With {.Dock = DockStyle.Fill, .Format = DateTimePickerFormat.Custom, .CustomFormat = "dd/MM/yyyy", .MinDate = Date.Today, .Value = Date.Today}
            cboClinic = UiFactory.CreateComboBox() : cboClinic.Dock = DockStyle.Fill
            btnLoadSchedules = UiFactory.CreatePrimaryButton("Muat Jadwal", 110) : btnLoadSchedules.Dock = DockStyle.Fill
            channelPanel.Controls.Add(cboChannel, 0, 1)
            channelPanel.Controls.Add(dtpServiceDate, 1, 1)
            channelPanel.Controls.Add(cboClinic, 2, 1)
            channelPanel.Controls.Add(btnLoadSchedules, 3, 1)

            Dim scheduleLabel As New Label() With {.Text = "Pilih Jadwal Dokter (baris dengan sisa kuota > 0)", .Dock = DockStyle.Fill, .Font = Theme.FontBodyBold, .ForeColor = Theme.TextPrimary, .TextAlign = ContentAlignment.BottomLeft}
            dgvSchedules = UiFactory.CreateGrid() : dgvSchedules.Dock = DockStyle.Fill

            Dim payerPanel As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 4, .RowCount = 2}
            payerPanel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 22))
            payerPanel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 35))
            payerPanel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 21))
            payerPanel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 22))
            payerPanel.RowStyles.Add(New RowStyle(SizeType.Absolute, 26))
            payerPanel.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            payerPanel.Controls.Add(UiFactory.CreateLabel("Penjamin", True), 0, 0)
            payerPanel.Controls.Add(UiFactory.CreateLabel("Nomor BPJS", True), 1, 0)
            cboPayer = UiFactory.CreateComboBox() : cboPayer.Dock = DockStyle.Fill : cboPayer.Items.AddRange(New Object() {"UMUM", "BPJS"}) : cboPayer.SelectedIndex = 0
            txtBpjs = UiFactory.CreateTextBox() : txtBpjs.Dock = DockStyle.Fill : txtBpjs.Enabled = False : txtBpjs.MaxLength = 13
            btnValidateBpjs = UiFactory.CreateSecondaryButton("Cek BPJS", 110) : btnValidateBpjs.Dock = DockStyle.Fill : btnValidateBpjs.Enabled = False
            lblBpjsStatus = New Label() With {.Dock = DockStyle.Fill, .Font = Theme.FontSmallBold, .ForeColor = Theme.TextSecondary, .TextAlign = ContentAlignment.MiddleLeft}
            payerPanel.Controls.Add(cboPayer, 0, 1)
            payerPanel.Controls.Add(txtBpjs, 1, 1)
            payerPanel.Controls.Add(btnValidateBpjs, 2, 1)
            payerPanel.Controls.Add(lblBpjsStatus, 3, 1)

            Dim notesLabel As New Label() With {.Text = "Catatan pendaftaran", .Dock = DockStyle.Fill, .Font = Theme.FontBodyBold, .ForeColor = Theme.TextPrimary, .TextAlign = ContentAlignment.BottomLeft}
            txtNotes = UiFactory.CreateTextBox(True) : txtNotes.Dock = DockStyle.Fill : txtNotes.ScrollBars = ScrollBars.Vertical
            btnRegister = UiFactory.CreatePrimaryButton("DAFTARKAN & BUAT TIKET QR", 280) : btnRegister.Dock = DockStyle.Right : btnRegister.Height = 46

            serviceLayout.Controls.Add(serviceTitle, 0, 0)
            serviceLayout.Controls.Add(channelPanel, 0, 1)
            serviceLayout.Controls.Add(scheduleLabel, 0, 2)
            serviceLayout.Controls.Add(dgvSchedules, 0, 3)
            serviceLayout.Controls.Add(New Panel(), 0, 4)
            serviceLayout.Controls.Add(payerPanel, 0, 5)
            serviceLayout.Controls.Add(notesLabel, 0, 6)
            serviceLayout.Controls.Add(txtNotes, 0, 7)
            serviceLayout.Controls.Add(btnRegister, 0, 8)
            serviceCard.Controls.Add(serviceLayout)

            newRoot.Controls.Add(patientCard, 0, 0)
            newRoot.Controls.Add(serviceCard, 1, 0)
            tabNew.Controls.Add(newRoot)

            Dim listRoot As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 2}
            listRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 60))
            listRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            Dim listToolbar As New FlowLayoutPanel() With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.LeftToRight, .WrapContents = False, .Padding = New Padding(0, 8, 0, 6)}
            listToolbar.Controls.Add(UiFactory.CreateLabel("Tanggal", True))
            dtpListDate = New DateTimePicker() With {.Format = DateTimePickerFormat.Custom, .CustomFormat = "dd MMM yyyy", .Width = 155, .Value = Date.Today}
            listToolbar.Controls.Add(dtpListDate)
            txtSearch = UiFactory.CreateTextBox() : txtSearch.Width = 250
            txtSearch.PlaceholderText = "Cari kode / nama / NIK / RM"
            listToolbar.Controls.Add(txtSearch)
            btnListRefresh = UiFactory.CreateSecondaryButton("Muat Ulang", 110)
            btnEditRegistration = UiFactory.CreateSecondaryButton("Ubah", 90)
            btnCancelRegistration = UiFactory.CreateDangerButton("Batalkan", 100)
            btnDeleteRegistration = UiFactory.CreateDangerButton("Hapus", 90)
            listToolbar.Controls.AddRange(New Control() {btnListRefresh, btnEditRegistration, btnCancelRegistration, btnDeleteRegistration})
            dgvRegistrations = UiFactory.CreateGrid() : dgvRegistrations.Dock = DockStyle.Fill
            AddHandler dgvRegistrations.CellFormatting, AddressOf UiFactory.FormatStatusCells
            listRoot.Controls.Add(listToolbar, 0, 0)
            listRoot.Controls.Add(dgvRegistrations, 0, 1)
            tabList.Controls.Add(listRoot)

            Controls.Add(tabs)
            ResumeLayout(False)
        End Sub

        Private Shared Sub AddField(layout As TableLayoutPanel, control As Control, row As Integer)
            control.Dock = DockStyle.Fill
            layout.Controls.Add(control, 0, row)
        End Sub
    End Class
End Namespace
