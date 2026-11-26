Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Controls
Imports SingleFlowHospital.Helpers

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class MedicalRecordForm
        Inherits Form

        Private components As ComponentModel.IContainer
        Friend WithEvents dtpDate As DateTimePicker
        Friend WithEvents btnRefresh As Button
        Friend WithEvents dgvQueue As DataGridView
        Friend WithEvents lblPatientHeader As Label
        Friend WithEvents lblPatientDetail As Label
        Friend WithEvents btnStartExam As Button
        Friend WithEvents txtComplaint As TextBox
        Friend WithEvents txtSystolic As TextBox
        Friend WithEvents txtDiastolic As TextBox
        Friend WithEvents txtTemperature As TextBox
        Friend WithEvents txtWeight As TextBox
        Friend WithEvents txtDiagnosis As TextBox
        Friend WithEvents txtActionsSummary As TextBox
        Friend WithEvents txtClinicalNotes As TextBox
        Friend WithEvents cboAction As ComboBox
        Friend WithEvents nudActionQty As NumericUpDown
        Friend WithEvents btnAddAction As Button
        Friend WithEvents btnRemoveAction As Button
        Friend WithEvents dgvActions As DataGridView
        Friend WithEvents cboMedicine As ComboBox
        Friend WithEvents txtDosage As TextBox
        Friend WithEvents txtFrequency As TextBox
        Friend WithEvents nudDuration As NumericUpDown
        Friend WithEvents nudMedicineQty As NumericUpDown
        Friend WithEvents btnAddMedicine As Button
        Friend WithEvents btnRemoveMedicine As Button
        Friend WithEvents dgvPrescription As DataGridView
        Friend WithEvents txtPrescriptionNotes As TextBox
        Friend WithEvents btnSaveMedical As Button
        Friend WithEvents dgvHistory As DataGridView
        Friend WithEvents tabsMedical As TabControl

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
            MyBase.Dispose(disposing)
        End Sub

        Private Sub InitializeComponent()
            components = New ComponentModel.Container()
            AutoScaleMode = AutoScaleMode.Dpi
            Icon = BrandAssets.HospitalIcon
            BackColor = Theme.Background
            Font = Theme.FontBody
            Padding = New Padding(6)

            Dim split As New SplitContainer() With {.Dock = DockStyle.Fill, .Orientation = Orientation.Vertical, .SplitterDistance = 360, .FixedPanel = FixedPanel.Panel1, .SplitterWidth = 8, .BackColor = Theme.Border}
            split.Panel1.BackColor = Theme.Background
            split.Panel2.BackColor = Theme.Background
            split.Panel1.Padding = New Padding(0, 0, 4, 0)
            split.Panel2.Padding = New Padding(4, 0, 0, 0)

            Dim leftCard As New RoundedPanel() With {.Dock = DockStyle.Fill, .Padding = New Padding(16), .CornerRadius = 16, .BorderColor = Theme.Border, .BorderThickness = 1}
            Dim leftLayout As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 4}
            leftLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 44))
            leftLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 52))
            leftLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 34))
            leftLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            leftLayout.Controls.Add(New Label() With {.Text = "Antrean Poli Aktif", .Dock = DockStyle.Fill, .Font = Theme.FontSubtitle, .ForeColor = Theme.TextPrimary}, 0, 0)
            Dim leftFilters As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1}
            leftFilters.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            leftFilters.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 105))
            dtpDate = New DateTimePicker() With {.Dock = DockStyle.Fill, .Format = DateTimePickerFormat.Custom, .CustomFormat = "dd MMM yyyy", .Value = Date.Today}
            btnRefresh = UiFactory.CreateSecondaryButton("Muat", 95) : btnRefresh.Dock = DockStyle.Fill
            leftFilters.Controls.Add(dtpDate, 0, 0)
            leftFilters.Controls.Add(btnRefresh, 1, 0)
            leftLayout.Controls.Add(leftFilters, 0, 1)
            leftLayout.Controls.Add(New Label() With {.Text = "Pilih pasien untuk membuka RME dan riwayat.", .Dock = DockStyle.Fill, .Font = Theme.FontSmall, .ForeColor = Theme.TextSecondary}, 0, 2)
            dgvQueue = UiFactory.CreateGrid() : dgvQueue.Dock = DockStyle.Fill : dgvQueue.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            AddHandler dgvQueue.CellFormatting, AddressOf UiFactory.FormatStatusCells
            leftLayout.Controls.Add(dgvQueue, 0, 3)
            leftCard.Controls.Add(leftLayout)
            split.Panel1.Controls.Add(leftCard)

            Dim rightRoot As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 2}
            rightRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 92))
            rightRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            Dim patientHeader As New RoundedPanel() With {.Dock = DockStyle.Fill, .Padding = New Padding(20, 13, 20, 12), .CornerRadius = 16, .BorderColor = Theme.Border, .BorderThickness = 1}
            lblPatientHeader = New Label() With {.Text = "Belum ada pasien dipilih", .Dock = DockStyle.Top, .Height = 34, .Font = Theme.FontSubtitle, .ForeColor = Theme.TextPrimary}
            lblPatientDetail = New Label() With {.Text = "Pilih pasien dari antrean poli.", .Dock = DockStyle.Fill, .Font = Theme.FontBody, .ForeColor = Theme.TextSecondary}
            btnStartExam = UiFactory.CreatePrimaryButton("Mulai Pemeriksaan", 170) : btnStartExam.Dock = DockStyle.Right : btnStartExam.Enabled = False
            patientHeader.Controls.Add(lblPatientDetail)
            patientHeader.Controls.Add(btnStartExam)
            patientHeader.Controls.Add(lblPatientHeader)

            tabsMedical = New TabControl() With {.Dock = DockStyle.Fill, .Font = Theme.FontBodyBold}
            Dim tabExam As New TabPage("Pemeriksaan & E-Resep") With {.BackColor = Theme.Background, .Padding = New Padding(8)}
            Dim tabHistory As New TabPage("Riwayat Kunjungan") With {.BackColor = Theme.Background, .Padding = New Padding(8)}
            tabsMedical.TabPages.AddRange(New TabPage() {tabExam, tabHistory})

            Dim examScroll As New Panel() With {.Dock = DockStyle.Fill, .AutoScroll = True, .BackColor = Theme.Background}
            Dim examLayout As New TableLayoutPanel() With {.Dock = DockStyle.Top, .AutoSize = True, .ColumnCount = 1, .RowCount = 5, .Padding = New Padding(0, 0, 12, 12)}
            examLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 240))
            examLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 250))
            examLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 295))
            examLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 88))
            examLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 64))

            Dim clinicalCard As New RoundedPanel() With {.Dock = DockStyle.Fill, .Padding = New Padding(18), .CornerRadius = 14, .BorderColor = Theme.Border, .BorderThickness = 1, .Margin = New Padding(0, 0, 0, 10)}
            Dim clinical As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 4, .RowCount = 4}
            clinical.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25))
            clinical.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25))
            clinical.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25))
            clinical.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25))
            clinical.RowStyles.Add(New RowStyle(SizeType.Absolute, 28))
            clinical.RowStyles.Add(New RowStyle(SizeType.Absolute, 48))
            clinical.RowStyles.Add(New RowStyle(SizeType.Absolute, 28))
            clinical.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            clinical.Controls.Add(UiFactory.CreateLabel("Keluhan utama", True), 0, 0)
            clinical.SetColumnSpan(clinical.GetControlFromPosition(0, 0), 4)
            txtComplaint = UiFactory.CreateTextBox(True) : txtComplaint.Dock = DockStyle.Fill : txtComplaint.ScrollBars = ScrollBars.Vertical
            clinical.Controls.Add(txtComplaint, 0, 1) : clinical.SetColumnSpan(txtComplaint, 4)
            clinical.Controls.Add(UiFactory.CreateLabel("Tensi sistolik", True), 0, 2)
            clinical.Controls.Add(UiFactory.CreateLabel("Tensi diastolik", True), 1, 2)
            clinical.Controls.Add(UiFactory.CreateLabel("Suhu °C", True), 2, 2)
            clinical.Controls.Add(UiFactory.CreateLabel("Berat kg", True), 3, 2)
            txtSystolic = UiFactory.CreateTextBox() : txtSystolic.Dock = DockStyle.Fill
            txtDiastolic = UiFactory.CreateTextBox() : txtDiastolic.Dock = DockStyle.Fill
            txtTemperature = UiFactory.CreateTextBox() : txtTemperature.Dock = DockStyle.Fill
            txtWeight = UiFactory.CreateTextBox() : txtWeight.Dock = DockStyle.Fill
            clinical.Controls.Add(txtSystolic, 0, 3)
            clinical.Controls.Add(txtDiastolic, 1, 3)
            clinical.Controls.Add(txtTemperature, 2, 3)
            clinical.Controls.Add(txtWeight, 3, 3)
            clinicalCard.Controls.Add(clinical)

            Dim diagnosisCard As New RoundedPanel() With {.Dock = DockStyle.Fill, .Padding = New Padding(18), .CornerRadius = 14, .BorderColor = Theme.Border, .BorderThickness = 1, .Margin = New Padding(0, 0, 0, 10)}
            Dim diagnosisLayout As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 3, .RowCount = 2}
            diagnosisLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34))
            diagnosisLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33))
            diagnosisLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33))
            diagnosisLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 30))
            diagnosisLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            diagnosisLayout.Controls.Add(UiFactory.CreateLabel("Diagnosis", True), 0, 0)
            diagnosisLayout.Controls.Add(UiFactory.CreateLabel("Ringkasan tindakan", True), 1, 0)
            diagnosisLayout.Controls.Add(UiFactory.CreateLabel("Catatan klinis", True), 2, 0)
            txtDiagnosis = UiFactory.CreateTextBox(True) : txtDiagnosis.Dock = DockStyle.Fill : txtDiagnosis.ScrollBars = ScrollBars.Vertical
            txtActionsSummary = UiFactory.CreateTextBox(True) : txtActionsSummary.Dock = DockStyle.Fill : txtActionsSummary.ScrollBars = ScrollBars.Vertical
            txtClinicalNotes = UiFactory.CreateTextBox(True) : txtClinicalNotes.Dock = DockStyle.Fill : txtClinicalNotes.ScrollBars = ScrollBars.Vertical
            diagnosisLayout.Controls.Add(txtDiagnosis, 0, 1)
            diagnosisLayout.Controls.Add(txtActionsSummary, 1, 1)
            diagnosisLayout.Controls.Add(txtClinicalNotes, 2, 1)
            diagnosisCard.Controls.Add(diagnosisLayout)

            Dim actionsAndRx As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1, .Margin = New Padding(0, 0, 0, 10)}
            actionsAndRx.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 42))
            actionsAndRx.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 58))
            Dim actionCard As New RoundedPanel() With {.Dock = DockStyle.Fill, .Padding = New Padding(14), .CornerRadius = 14, .BorderColor = Theme.Border, .BorderThickness = 1, .Margin = New Padding(0, 0, 6, 0)}
            Dim actionLayout As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 4}
            actionLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 35))
            actionLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 48))
            actionLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            actionLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 42))
            actionLayout.Controls.Add(New Label() With {.Text = "Tindakan Medis", .Dock = DockStyle.Fill, .Font = Theme.FontBodyBold, .ForeColor = Theme.TextPrimary}, 0, 0)
            Dim actionInput As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 3, .RowCount = 1}
            actionInput.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            actionInput.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 65))
            actionInput.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 90))
            cboAction = UiFactory.CreateComboBox() : cboAction.Dock = DockStyle.Fill
            nudActionQty = New NumericUpDown() With {.Dock = DockStyle.Fill, .Minimum = 1, .Maximum = 20, .Value = 1, .Font = Theme.FontBody}
            btnAddAction = UiFactory.CreatePrimaryButton("Tambah", 80) : btnAddAction.Dock = DockStyle.Fill
            actionInput.Controls.Add(cboAction, 0, 0)
            actionInput.Controls.Add(nudActionQty, 1, 0)
            actionInput.Controls.Add(btnAddAction, 2, 0)
            dgvActions = UiFactory.CreateGrid() : dgvActions.Dock = DockStyle.Fill : dgvActions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            btnRemoveAction = UiFactory.CreateDangerButton("Hapus Tindakan", 135) : btnRemoveAction.Dock = DockStyle.Right
            actionLayout.Controls.Add(actionInput, 0, 1)
            actionLayout.Controls.Add(dgvActions, 0, 2)
            actionLayout.Controls.Add(btnRemoveAction, 0, 3)
            actionCard.Controls.Add(actionLayout)

            Dim rxCard As New RoundedPanel() With {.Dock = DockStyle.Fill, .Padding = New Padding(14), .CornerRadius = 14, .BorderColor = Theme.Border, .BorderThickness = 1, .Margin = New Padding(6, 0, 0, 0)}
            Dim rxLayout As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 4}
            rxLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 35))
            rxLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 78))
            rxLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            rxLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 42))
            rxLayout.Controls.Add(New Label() With {.Text = "E-Resep", .Dock = DockStyle.Fill, .Font = Theme.FontBodyBold, .ForeColor = Theme.TextPrimary}, 0, 0)
            Dim rxInput As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 6, .RowCount = 2}
            rxInput.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 35))
            rxInput.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 22))
            rxInput.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 22))
            rxInput.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 58))
            rxInput.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 58))
            rxInput.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 82))
            rxInput.Controls.Add(UiFactory.CreateLabel("Obat", True), 0, 0)
            rxInput.Controls.Add(UiFactory.CreateLabel("Dosis", True), 1, 0)
            rxInput.Controls.Add(UiFactory.CreateLabel("Frekuensi", True), 2, 0)
            rxInput.Controls.Add(UiFactory.CreateLabel("Hari", True), 3, 0)
            rxInput.Controls.Add(UiFactory.CreateLabel("Qty", True), 4, 0)
            cboMedicine = UiFactory.CreateComboBox() : cboMedicine.Dock = DockStyle.Fill
            txtDosage = UiFactory.CreateTextBox() : txtDosage.Dock = DockStyle.Fill
            txtFrequency = UiFactory.CreateTextBox() : txtFrequency.Dock = DockStyle.Fill
            nudDuration = New NumericUpDown() With {.Dock = DockStyle.Fill, .Minimum = 1, .Maximum = 365, .Value = 3, .Font = Theme.FontBody}
            nudMedicineQty = New NumericUpDown() With {.Dock = DockStyle.Fill, .Minimum = 1, .Maximum = 9999, .Value = 6, .Font = Theme.FontBody}
            btnAddMedicine = UiFactory.CreatePrimaryButton("Tambah", 75) : btnAddMedicine.Dock = DockStyle.Fill
            rxInput.Controls.Add(cboMedicine, 0, 1)
            rxInput.Controls.Add(txtDosage, 1, 1)
            rxInput.Controls.Add(txtFrequency, 2, 1)
            rxInput.Controls.Add(nudDuration, 3, 1)
            rxInput.Controls.Add(nudMedicineQty, 4, 1)
            rxInput.Controls.Add(btnAddMedicine, 5, 1)
            dgvPrescription = UiFactory.CreateGrid() : dgvPrescription.Dock = DockStyle.Fill : dgvPrescription.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            btnRemoveMedicine = UiFactory.CreateDangerButton("Hapus Obat", 115) : btnRemoveMedicine.Dock = DockStyle.Right
            rxLayout.Controls.Add(rxInput, 0, 1)
            rxLayout.Controls.Add(dgvPrescription, 0, 2)
            rxLayout.Controls.Add(btnRemoveMedicine, 0, 3)
            rxCard.Controls.Add(rxLayout)
            actionsAndRx.Controls.Add(actionCard, 0, 0)
            actionsAndRx.Controls.Add(rxCard, 1, 0)

            Dim prescriptionNoteCard As New RoundedPanel() With {.Dock = DockStyle.Fill, .Padding = New Padding(12), .CornerRadius = 12, .BorderColor = Theme.Border, .BorderThickness = 1, .Margin = New Padding(0, 0, 0, 10)}
            Dim noteLayout As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1}
            noteLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 175))
            noteLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            noteLayout.Controls.Add(New Label() With {.Text = "Catatan untuk apotek", .Dock = DockStyle.Fill, .Font = Theme.FontBodyBold, .ForeColor = Theme.TextPrimary, .TextAlign = ContentAlignment.MiddleLeft}, 0, 0)
            txtPrescriptionNotes = UiFactory.CreateTextBox(True) : txtPrescriptionNotes.Dock = DockStyle.Fill
            noteLayout.Controls.Add(txtPrescriptionNotes, 1, 0)
            prescriptionNoteCard.Controls.Add(noteLayout)
            btnSaveMedical = UiFactory.CreatePrimaryButton("SIMPAN RME & LANJUTKAN ALUR", 270) : btnSaveMedical.Dock = DockStyle.Right : btnSaveMedical.Height = 48 : btnSaveMedical.Enabled = False
            examLayout.Controls.Add(clinicalCard, 0, 0)
            examLayout.Controls.Add(diagnosisCard, 0, 1)
            examLayout.Controls.Add(actionsAndRx, 0, 2)
            examLayout.Controls.Add(prescriptionNoteCard, 0, 3)
            examLayout.Controls.Add(btnSaveMedical, 0, 4)
            examScroll.Controls.Add(examLayout)
            tabExam.Controls.Add(examScroll)

            dgvHistory = UiFactory.CreateGrid() : dgvHistory.Dock = DockStyle.Fill
            tabHistory.Controls.Add(dgvHistory)
            rightRoot.Controls.Add(patientHeader, 0, 0)
            rightRoot.Controls.Add(tabsMedical, 0, 1)
            split.Panel2.Controls.Add(rightRoot)
            Controls.Add(split)
        End Sub
    End Class
End Namespace
