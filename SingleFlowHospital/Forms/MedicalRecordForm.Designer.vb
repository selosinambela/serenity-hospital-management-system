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
        Friend WithEvents lblNextStep As Label
        Friend WithEvents tabsMedical As TabControl
        Friend WithEvents chkAdditionalInfo As CheckBox

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
            MyBase.Dispose(disposing)
        End Sub

        Private Sub InitializeComponent()
            components = New ComponentModel.Container()
            SuspendLayout()
            AutoScaleDimensions = New SizeF(96.0F, 96.0F)
            AutoScaleMode = AutoScaleMode.Dpi
            Icon = BrandAssets.HospitalIcon
            BackColor = Theme.Background
            Font = Theme.FontBody
            Padding = New Padding(6)
            ClientSize = New Size(1080, 700)

            Dim root As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1}
            root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 28))
            root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 72))
            Dim queue As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .Padding = New Padding(10), .BackColor = Theme.Surface}
            queue.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            queue.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            queue.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            queue.Controls.Add(UiFactory.CreateLabel("1. Pilih pasien poli", True), 0, 0)
            Dim filters As New FlowLayoutPanel() With {.Dock = DockStyle.Fill, .AutoSize = True, .WrapContents = True}
            dtpDate = New DateTimePicker() With {.Format = DateTimePickerFormat.Custom, .CustomFormat = "dd MMM yyyy", .Width = 160, .Font = Theme.FontBody}
            btnRefresh = UiFactory.CreateSecondaryButton("Muat", 90)
            filters.Controls.AddRange(New Control() {dtpDate, btnRefresh})
            queue.Controls.Add(filters, 0, 1)
            dgvQueue = UiFactory.CreateGrid() : dgvQueue.Dock = DockStyle.Fill
            AddHandler dgvQueue.CellFormatting, AddressOf UiFactory.FormatStatusCells
            queue.Controls.Add(dgvQueue, 0, 2)

            Dim editor As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .Padding = New Padding(10, 0, 0, 0)}
            editor.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            editor.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            editor.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            Dim patient As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 1, .AutoSize = True, .Padding = New Padding(12), .BackColor = Theme.Surface}
            lblPatientHeader = UiFactory.CreateLabel("Belum ada pasien dipilih", True)
            lblPatientDetail = UiFactory.CreateLabel("Pilih pasien, lalu mulai pemeriksaan.")
            lblPatientDetail.Font = Theme.FontSmall
            btnStartExam = UiFactory.CreatePrimaryButton("Mulai pemeriksaan", 220) : btnStartExam.Enabled = False
            patient.Controls.Add(lblPatientHeader)
            patient.Controls.Add(lblPatientDetail)
            patient.Controls.Add(btnStartExam)
            AddHandler patient.SizeChanged, Sub(sender, e)
                Dim available = Math.Max(200, patient.ClientSize.Width - patient.Padding.Horizontal - 12)
                lblPatientHeader.MaximumSize = New Size(available, 0)
                lblPatientDetail.MaximumSize = New Size(available, 0)
            End Sub
            editor.Controls.Add(patient, 0, 0)

            tabsMedical = New TabControl() With {.Dock = DockStyle.Fill, .Font = Theme.FontBodyBold}
            Dim exam = New TabPage("2. Pemeriksaan") With {.BackColor = Theme.Surface, .Padding = New Padding(8), .AutoScroll = True}
            Dim therapy = New TabPage("3. Tindakan & resep") With {.BackColor = Theme.Surface, .Padding = New Padding(8), .AutoScroll = True}
            Dim history = New TabPage("Riwayat") With {.BackColor = Theme.Surface}
            tabsMedical.TabPages.AddRange(New TabPage() {exam, therapy, history})
            Dim clinical = SectionLayout()
            txtComplaint = UiFactory.CreateTextBox(True) : txtComplaint.Height = 70
            txtComplaint.PlaceholderText = "Keluhan utama pasien (wajib)"
            txtDiagnosis = UiFactory.CreateTextBox(True) : txtDiagnosis.Height = 70
            txtDiagnosis.PlaceholderText = "Diagnosis / hasil pemeriksaan dokter (wajib)"
            AddEditorField(clinical, "Keluhan utama *", txtComplaint)
            AddEditorField(clinical, "Diagnosis *", txtDiagnosis)
            chkAdditionalInfo = New CheckBox() With {.Text = "Tanda vital dan catatan tambahan (opsional)", .AutoSize = True, .Font = Theme.FontBody}
            clinical.Controls.Add(chkAdditionalInfo)
            Dim optionalFields = SectionLayout()
            optionalFields.Dock = DockStyle.Fill
            optionalFields.Visible = False
            Dim vitals As New FlowLayoutPanel() With {.AutoSize = True, .Dock = DockStyle.Fill, .WrapContents = True}
            txtSystolic = UiFactory.CreateTextBox()
            txtDiastolic = UiFactory.CreateTextBox()
            txtTemperature = UiFactory.CreateTextBox()
            txtWeight = UiFactory.CreateTextBox()
            AddCompactField(vitals, "Sistolik (mmHg)", txtSystolic, 140)
            AddCompactField(vitals, "Diastolik (mmHg)", txtDiastolic, 140)
            AddCompactField(vitals, "Suhu (°C)", txtTemperature, 120)
            AddCompactField(vitals, "Berat (kg)", txtWeight, 120)
            optionalFields.Controls.Add(vitals)
            txtClinicalNotes = UiFactory.CreateTextBox(True) : txtClinicalNotes.Height = 85
            AddEditorField(optionalFields, "Catatan klinis / hasil pemeriksaan lainnya", txtClinicalNotes)
            clinical.Controls.Add(optionalFields)
            AddHandler chkAdditionalInfo.CheckedChanged, Sub(sender, e) optionalFields.Visible = chkAdditionalInfo.Checked
            exam.Controls.Add(clinical)

            Dim treatment = SectionLayout()
            treatment.Controls.Add(UiFactory.CreateLabel("Tindakan medis (opsional)", True))
            Dim actionInput As New FlowLayoutPanel() With {.Dock = DockStyle.Fill, .AutoSize = True, .WrapContents = True}
            cboAction = UiFactory.CreateComboBox() : cboAction.Width = 260
            nudActionQty = New NumericUpDown() With {.Minimum = 1, .Maximum = 20, .Value = 1, .Width = 85, .Font = Theme.FontBody}
            btnAddAction = UiFactory.CreatePrimaryButton("Tambah tindakan", 190)
            AddCompactField(actionInput, "Pilih tindakan", cboAction, 260)
            AddCompactField(actionInput, "Jumlah", nudActionQty, 85)
            actionInput.Controls.Add(btnAddAction)
            treatment.Controls.Add(actionInput)
            dgvActions = UiFactory.CreateGrid() : dgvActions.Dock = DockStyle.Fill : dgvActions.Height = 140
            treatment.Controls.Add(dgvActions)
            btnRemoveAction = UiFactory.CreateDangerButton("Hapus terpilih", 180)
            treatment.Controls.Add(btnRemoveAction)
            txtActionsSummary = UiFactory.CreateTextBox(True) : txtActionsSummary.Height = 65
            txtActionsSummary.PlaceholderText = "Isi hanya bila ada detail di luar daftar tindakan."
            AddEditorField(treatment, "Detail tindakan tambahan (opsional)", txtActionsSummary)
            treatment.Controls.Add(UiFactory.CreateLabel("Resep (kosongkan jika tidak ada obat)", True))
            Dim rxInput As New FlowLayoutPanel() With {.Dock = DockStyle.Fill, .AutoSize = True, .WrapContents = True}
            cboMedicine = UiFactory.CreateComboBox() : cboMedicine.Width = 280
            txtDosage = UiFactory.CreateTextBox() : txtDosage.PlaceholderText = "Contoh: 1 tablet"
            txtFrequency = UiFactory.CreateTextBox() : txtFrequency.PlaceholderText = "Contoh: 3x sehari"
            nudDuration = New NumericUpDown() With {.Minimum = 1, .Maximum = 365, .Value = 3, .Font = Theme.FontBody}
            nudMedicineQty = New NumericUpDown() With {.Minimum = 1, .Maximum = 9999, .Value = 6, .Font = Theme.FontBody}
            AddCompactField(rxInput, "Obat", cboMedicine, 280)
            AddCompactField(rxInput, "Dosis *", txtDosage, 170)
            AddCompactField(rxInput, "Frekuensi *", txtFrequency, 170)
            AddCompactField(rxInput, "Durasi (hari)", nudDuration, 130)
            AddCompactField(rxInput, "Jumlah obat", nudMedicineQty, 130)
            btnAddMedicine = UiFactory.CreatePrimaryButton("Tambah obat", 170)
            rxInput.Controls.Add(btnAddMedicine)
            treatment.Controls.Add(rxInput)
            dgvPrescription = UiFactory.CreateGrid() : dgvPrescription.Dock = DockStyle.Fill : dgvPrescription.Height = 160
            treatment.Controls.Add(dgvPrescription)
            btnRemoveMedicine = UiFactory.CreateDangerButton("Hapus terpilih", 180)
            treatment.Controls.Add(btnRemoveMedicine)
            txtPrescriptionNotes = UiFactory.CreateTextBox(True) : txtPrescriptionNotes.Height = 65
            AddEditorField(treatment, "Instruksi tambahan untuk apotek (opsional)", txtPrescriptionNotes)
            therapy.Controls.Add(treatment)
            AddHandler exam.SizeChanged, Sub(sender, e) FitEditorSection(exam, clinical)
            AddHandler therapy.SizeChanged, Sub(sender, e) FitEditorSection(therapy, treatment)
            dgvHistory = UiFactory.CreateGrid() : dgvHistory.Dock = DockStyle.Fill
            history.Controls.Add(dgvHistory)
            editor.Controls.Add(tabsMedical, 0, 1)

            Dim footer As New FlowLayoutPanel() With {.Dock = DockStyle.Fill, .AutoSize = True, .WrapContents = True, .Padding = New Padding(4)}
            lblNextStep = UiFactory.CreateLabel("Tujuan otomatis: Kasir (tanpa resep)")
            lblNextStep.Font = Theme.FontSmall
            btnSaveMedical = UiFactory.CreatePrimaryButton("Selesaikan pemeriksaan", 280) : btnSaveMedical.Enabled = False
            footer.Controls.AddRange(New Control() {lblNextStep, btnSaveMedical})
            editor.Controls.Add(footer, 0, 2)
            root.Controls.Add(queue, 0, 0)
            root.Controls.Add(editor, 1, 0)
            Controls.Add(root)
            ResumeLayout(True)
        End Sub

        Private Shared Function SectionLayout() As TableLayoutPanel
            Dim section As New TableLayoutPanel() With {.Dock = DockStyle.Top, .ColumnCount = 1, .AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink, .Padding = New Padding(8), .BackColor = Theme.Surface}
            section.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            Return section
        End Function

        Private Shared Sub FitEditorSection(page As TabPage, section As TableLayoutPanel)
            Dim width = Math.Max(260, page.ClientSize.Width - page.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth - 6)
            section.MaximumSize = New Size(width, 0)
            section.Width = width
            For Each child As Control In section.Controls
                Dim flow = TryCast(child, FlowLayoutPanel)
                If flow IsNot Nothing Then
                    flow.MaximumSize = New Size(Math.Max(240, width - section.Padding.Horizontal - 6), 0)
                End If
                Dim nested = TryCast(child, TableLayoutPanel)
                If nested IsNot Nothing Then
                    nested.MaximumSize = New Size(Math.Max(240, width - section.Padding.Horizontal - 6), 0)
                    For Each inner As Control In nested.Controls
                        If TypeOf inner Is FlowLayoutPanel Then inner.MaximumSize = New Size(Math.Max(220, width - section.Padding.Horizontal - nested.Padding.Horizontal - 12), 0)
                    Next
                End If
            Next
        End Sub

        Private Shared Sub AddEditorField(layout As TableLayoutPanel, caption As String, editor As Control)
            layout.Controls.Add(UiFactory.CreateLabel(caption, True))
            editor.Dock = DockStyle.Fill
            editor.Margin = New Padding(3, 3, 3, 12)
            If TypeOf editor Is TextBox Then DirectCast(editor, TextBox).ScrollBars = ScrollBars.Vertical
            layout.Controls.Add(editor)
        End Sub

        Private Shared Sub AddCompactField(layout As FlowLayoutPanel, caption As String, editor As Control, width As Integer)
            Dim group As New TableLayoutPanel() With {.AutoSize = True, .ColumnCount = 1, .Width = width, .Margin = New Padding(3, 3, 10, 8)}
            group.Controls.Add(UiFactory.CreateLabel(caption, True))
            editor.Width = width
            editor.Dock = DockStyle.Top
            group.Controls.Add(editor)
            layout.Controls.Add(group)
        End Sub
    End Class
End Namespace
