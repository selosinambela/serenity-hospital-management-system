Option Strict On
Option Explicit On
Option Infer On

Imports System.Linq
Imports System.ComponentModel
Imports System.Globalization
Imports SingleFlowHospital.Helpers
Imports SingleFlowHospital.Models
Imports SingleFlowHospital.Services

Namespace Forms
    Partial Public Class MedicalRecordForm
        Implements IWorkspaceForm
        Implements IWorkspaceGuard

        Private ReadOnly actionLines As New BindingList(Of MedicalActionLine)()
        Private ReadOnly prescriptionLines As New BindingList(Of PrescriptionLine)()
        Private lookupsLoaded As Boolean
        Private loadingQueue As Boolean
        Private loadingPatient As Boolean
        Private processing As Boolean
        Private selectedRegistrationId As Guid?
        Private selectedPatientId As Guid?
        Private selectedStatus As String = String.Empty
        Private draftDirty As Boolean
        Private ReadOnly queueTimer As New System.Windows.Forms.Timer() With {.Interval = AppConfig.AutoRefreshMilliseconds}

        Public Sub New()
            InitializeComponent()
            dgvActions.DataSource = actionLines
            dgvPrescription.DataSource = prescriptionLines
            AddHandler dgvQueue.SelectionChanged, AddressOf QueueSelectionChanged
            ClearPatientSelection()
            For Each input As TextBox In New TextBox() {txtComplaint, txtDiagnosis, txtSystolic, txtDiastolic, txtTemperature, txtWeight, txtActionsSummary, txtClinicalNotes, txtPrescriptionNotes, txtDosage, txtFrequency}
                AddHandler input.TextChanged, AddressOf DraftChanged
            Next
            AddHandler actionLines.ListChanged, AddressOf LinesChanged
            AddHandler prescriptionLines.ListChanged, AddressOf LinesChanged
            components.Add(queueTimer)
            AddHandler queueTimer.Tick, Async Sub(sender, e)
                Try
                    Await RefreshDataAsync()
                Catch
                    If Not IsDisposed Then lblNextStep.Text = "Sinkronisasi antrean tertunda. Klik Muat untuk mencoba kembali."
                End Try
            End Sub
            queueTimer.Start()
        End Sub

        Public ReadOnly Property WorkspaceTitle As String Implements IWorkspaceForm.WorkspaceTitle
            Get
                Return "Rekam Medis Elektronik / Poli"
            End Get
        End Property

        Public Async Function RefreshDataAsync() As Task Implements IWorkspaceForm.RefreshDataAsync
            If loadingQueue OrElse loadingPatient OrElse processing OrElse draftDirty OrElse IsDisposed Then Return
            Dim rowToLoad As DataRow = Nothing
            loadingQueue = True
            Try
                If Not lookupsLoaded Then Await LoadLookupsAsync()
                Dim doctorId As Guid? = Nothing
                Dim user = ServiceHub.Session.CurrentUser
                If user IsNot Nothing AndAlso user.Role = "DOKTER_POLI" Then
                    If Not user.DoctorId.HasValue Then Throw New InvalidOperationException("Akun dokter belum terhubung ke data dokter. Hubungi admin.")
                    doctorId = user.DoctorId
                End If
                Dim table = Await ServiceHub.MedicalRecord.GetActiveQueueAsync(dtpDate.Value.Date, doctorId)
                If IsDisposed OrElse Disposing Then Return
                dgvQueue.DataSource = table
                UiFactory.HideTechnicalColumns(dgvQueue)
                If dgvQueue.Columns.Contains("queue_label") Then dgvQueue.Columns("queue_label").HeaderText = "Antrean"
                If dgvQueue.Columns.Contains("patient_name") Then dgvQueue.Columns("patient_name").HeaderText = "Pasien"
                If dgvQueue.Columns.Contains("flow_status") Then dgvQueue.Columns("flow_status").HeaderText = "Status"

                If table.Rows.Count = 0 Then
                    ClearPatientSelection()
                Else
                    Dim selectedIndex = FindRowIndex(table, "id", selectedRegistrationId)
                    If selectedIndex < 0 Then selectedIndex = 0
                    SelectQueueRow(selectedIndex)
                    Dim selectedRow = table.Rows(selectedIndex)
                    If Not selectedRegistrationId.HasValue OrElse FormatHelper.SafeGuid(selectedRow, "id") <> selectedRegistrationId Then
                        rowToLoad = selectedRow
                    Else
                        selectedStatus = FormatHelper.SafeString(selectedRow, "flow_status")
                        btnStartExam.Enabled = selectedStatus = "ANTREAN_POLI"
                        btnSaveMedical.Enabled = selectedStatus = "SEDANG_DIPERIKSA"
                    End If
                End If
            Finally
                loadingQueue = False
            End Try

            If rowToLoad IsNot Nothing Then
                Dim registrationId = FormatHelper.SafeGuid(rowToLoad, "id")
                Dim patientId = FormatHelper.SafeGuid(rowToLoad, "patient_id")
                If registrationId.HasValue AndAlso patientId.HasValue Then
                    Await LoadPatientAsync(rowToLoad, registrationId.Value, patientId.Value)
                End If
            End If
        End Function

        Private Shared Function FindRowIndex(table As DataTable, columnName As String, targetId As Guid?) As Integer
            If Not targetId.HasValue OrElse Not table.Columns.Contains(columnName) Then Return -1
            For index = 0 To table.Rows.Count - 1
                Dim id = FormatHelper.SafeGuid(table.Rows(index), columnName)
                If id.HasValue AndAlso id.Value = targetId.Value Then Return index
            Next
            Return -1
        End Function

        Private Sub SelectQueueRow(rowIndex As Integer)
            If rowIndex < 0 OrElse rowIndex >= dgvQueue.Rows.Count Then Return
            dgvQueue.ClearSelection()
            dgvQueue.Rows(rowIndex).Selected = True
            For Each cell As DataGridViewCell In dgvQueue.Rows(rowIndex).Cells
                If cell.Visible Then
                    dgvQueue.CurrentCell = cell
                    Exit For
                End If
            Next
        End Sub

        Private Async Function LoadLookupsAsync() As Task
            Dim actions = Await ServiceHub.MasterData.GetMedicalActionsAsync(True)
            If IsDisposed OrElse Disposing Then Return
            UiFactory.FillComboFromTable(cboAction, actions, "name", "id")
            Dim medicines = Await ServiceHub.MasterData.GetMedicinesAsync(True)
            If IsDisposed OrElse Disposing Then Return
            medicines.Columns.Add("display_name", GetType(String))
            For Each row As DataRow In medicines.Rows
                row("display_name") = FormatHelper.SafeString(row, "name") & " • stok " & FormatHelper.SafeInteger(row, "stock").ToString("N0")
            Next
            UiFactory.FillComboFromTable(cboMedicine, medicines, "display_name", "id")
            lookupsLoaded = True
        End Function

        Private Async Sub QueueSelectionChanged(sender As Object, e As EventArgs)
            If loadingQueue OrElse loadingPatient Then Return
            Dim row = FormatHelper.SelectedDataRow(dgvQueue)
            If row Is Nothing Then Return
            Dim registrationId = FormatHelper.SafeGuid(row, "id")
            Dim patientId = FormatHelper.SafeGuid(row, "patient_id")
            If Not registrationId.HasValue OrElse Not patientId.HasValue Then Return
            If registrationId = selectedRegistrationId Then Return
            If Not CanLeaveWorkspace() Then
                loadingQueue = True
                Try
                    SelectQueueRow(FindRowIndex(DirectCast(dgvQueue.DataSource, DataTable), "id", selectedRegistrationId))
                Finally
                    loadingQueue = False
                End Try
                Return
            End If
            Await LoadPatientAsync(row, registrationId.Value, patientId.Value)
        End Sub

        Private Async Function LoadPatientAsync(queueRow As DataRow, registrationId As Guid, patientId As Guid) As Task
            loadingPatient = True
            Enabled = False
            Try
                selectedRegistrationId = registrationId
                selectedPatientId = patientId
                selectedStatus = FormatHelper.SafeString(queueRow, "flow_status")
                lblPatientHeader.Text = FormatHelper.SafeString(queueRow, "queue_label") & "  •  " & FormatHelper.SafeString(queueRow, "patient_name")
                lblPatientDetail.Text = "RM " & FormatHelper.SafeString(queueRow, "medical_record_no") &
                    "  |  NIK " & FormatHelper.SafeString(queueRow, "national_id") &
                    "  |  " & FormatHelper.SafeString(queueRow, "clinic_name") &
                    "  |  " & FormatHelper.StatusDisplay(selectedStatus)
                btnStartExam.Enabled = selectedStatus = "ANTREAN_POLI"
                btnSaveMedical.Enabled = selectedStatus = "SEDANG_DIPERIKSA"

                ClearClinicalInputs()
                Dim historyTask = ServiceHub.MedicalRecord.GetHistoryAsync(patientId)
                Dim recordTask = ServiceHub.MedicalRecord.GetMedicalRecordAsync(registrationId)
                Dim actionTask = ServiceHub.MedicalRecord.GetActionDetailsAsync(registrationId)
                Dim prescriptionTask = ServiceHub.MedicalRecord.GetPrescriptionDetailsAsync(registrationId)
                Await Task.WhenAll(historyTask, recordTask, actionTask, prescriptionTask)
                If IsDisposed OrElse Disposing Then Return
                dgvHistory.DataSource = historyTask.Result
                UiFactory.HideTechnicalColumns(dgvHistory)
                PopulateExistingRecord(recordTask.Result, actionTask.Result, prescriptionTask.Result)
            Catch ex As Exception
                ClearPatientSelection()
                UiFactory.ShowError(Me, ex)
            Finally
                loadingPatient = False
                draftDirty = False
                UpdateNextStep()
                If Not IsDisposed Then Enabled = True
            End Try
        End Function

        Private Sub PopulateExistingRecord(recordTable As DataTable, actionTable As DataTable, prescriptionTable As DataTable)
            If recordTable.Rows.Count > 0 Then
                Dim row = recordTable.Rows(0)
                txtComplaint.Text = FormatHelper.SafeString(row, "main_complaint")
                txtSystolic.Text = FormatHelper.SafeString(row, "systolic")
                txtDiastolic.Text = FormatHelper.SafeString(row, "diastolic")
                txtTemperature.Text = FormatHelper.SafeString(row, "temperature")
                txtWeight.Text = FormatHelper.SafeString(row, "weight")
                txtDiagnosis.Text = FormatHelper.SafeString(row, "diagnosis")
                txtActionsSummary.Text = FormatHelper.SafeString(row, "actions_summary")
                txtClinicalNotes.Text = FormatHelper.SafeString(row, "clinical_notes")
                chkAdditionalInfo.Checked = {txtSystolic, txtDiastolic, txtTemperature, txtWeight, txtClinicalNotes}.Any(Function(input) Not String.IsNullOrWhiteSpace(input.Text))
            End If
            actionLines.Clear()
            For Each row As DataRow In actionTable.Rows
                actionLines.Add(New MedicalActionLine() With {
                    .ActionId = ValidationHelper.ToGuid(row("action_id"), "Tindakan"),
                    .Code = FormatHelper.SafeString(row, "code"),
                    .Name = FormatHelper.SafeString(row, "name"),
                    .Quantity = FormatHelper.SafeInteger(row, "quantity"),
                    .UnitPrice = FormatHelper.SafeDecimal(row, "unit_price")
                })
            Next
            prescriptionLines.Clear()
            For Each row As DataRow In prescriptionTable.Rows
                prescriptionLines.Add(New PrescriptionLine() With {
                    .MedicineId = ValidationHelper.ToGuid(row("medicine_id"), "Obat"),
                    .Code = FormatHelper.SafeString(row, "code"),
                    .Name = FormatHelper.SafeString(row, "name"),
                    .Dosage = FormatHelper.SafeString(row, "dosage"),
                    .Frequency = FormatHelper.SafeString(row, "frequency"),
                    .DurationDays = FormatHelper.SafeInteger(row, "duration_days"),
                    .Quantity = FormatHelper.SafeInteger(row, "quantity"),
                    .UnitPrice = FormatHelper.SafeDecimal(row, "unit_price")
                })
            Next
            ConfigureLineGrids()
        End Sub

        Private Sub ConfigureLineGrids()
            UiFactory.HideTechnicalColumns(dgvActions)
            UiFactory.HideTechnicalColumns(dgvPrescription)
            If dgvActions.Columns.Contains("UnitPrice") Then dgvActions.Columns("UnitPrice").DefaultCellStyle.Format = "N0"
            If dgvActions.Columns.Contains("Subtotal") Then dgvActions.Columns("Subtotal").DefaultCellStyle.Format = "N0"
            If dgvPrescription.Columns.Contains("UnitPrice") Then dgvPrescription.Columns("UnitPrice").DefaultCellStyle.Format = "N0"
            If dgvPrescription.Columns.Contains("Subtotal") Then dgvPrescription.Columns("Subtotal").DefaultCellStyle.Format = "N0"
            UiFactory.ShowColumns(dgvActions, "Name", "Quantity", "UnitPrice", "Subtotal")
            UiFactory.ShowColumns(dgvPrescription, "Name", "Dosage", "Frequency", "DurationDays", "Quantity", "UnitPrice", "Subtotal")
        End Sub

        Private Sub ClearPatientSelection()
            selectedRegistrationId = Nothing
            selectedPatientId = Nothing
            selectedStatus = String.Empty
            lblPatientHeader.Text = "Belum ada pasien dipilih"
            lblPatientDetail.Text = "Pilih pasien dari antrean poli."
            dgvHistory.DataSource = Nothing
            btnStartExam.Enabled = False
            btnSaveMedical.Enabled = False
            ClearClinicalInputs()
        End Sub

        Private Sub ClearClinicalInputs()
            chkAdditionalInfo.Checked = False
            txtComplaint.Clear()
            txtSystolic.Clear()
            txtDiastolic.Clear()
            txtTemperature.Clear()
            txtWeight.Clear()
            txtDiagnosis.Clear()
            txtActionsSummary.Clear()
            txtClinicalNotes.Clear()
            txtPrescriptionNotes.Clear()
            txtDosage.Clear()
            txtFrequency.Clear()
            actionLines.Clear()
            prescriptionLines.Clear()
            draftDirty = False
            dtpDate.Enabled = True
        End Sub

        Private Async Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click, dtpDate.ValueChanged
            If draftDirty Then
                UpdateNextStep()
                Return
            End If
            Try
                Await RefreshDataAsync()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
            End Try
        End Sub

        Private Async Sub btnStartExam_Click(sender As Object, e As EventArgs) Handles btnStartExam.Click
            If Not selectedRegistrationId.HasValue OrElse loadingPatient OrElse processing Then Return
            processing = True
            Enabled = False
            Try
                Await ServiceHub.Queue.StartExaminationAsync(selectedRegistrationId.Value)
                If IsDisposed Then Return
                selectedStatus = "SEDANG_DIPERIKSA"
                btnStartExam.Enabled = False
                btnSaveMedical.Enabled = True
                lblPatientDetail.Text &= "  •  Pemeriksaan dimulai"
                processing = False
                Await RefreshDataAsync()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
            Finally
                processing = False
                If Not IsDisposed Then Enabled = True
            End Try
        End Sub

        Private Sub btnAddAction_Click(sender As Object, e As EventArgs) Handles btnAddAction.Click
            Dim view = TryCast(cboAction.SelectedItem, DataRowView)
            If view Is Nothing Then Return
            Dim id = ValidationHelper.ToGuid(view.Row("id"), "Tindakan")
            If actionLines.Any(Function(line) line.ActionId = id) Then
                MessageBox.Show(Me, "Tindakan tersebut sudah ditambahkan.", "Duplikasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            actionLines.Add(New MedicalActionLine() With {
                .ActionId = id,
                .Code = FormatHelper.SafeString(view.Row, "code"),
                .Name = FormatHelper.SafeString(view.Row, "name"),
                .Quantity = Decimal.ToInt32(nudActionQty.Value),
                .UnitPrice = FormatHelper.SafeDecimal(view.Row, "price")
            })
            ConfigureLineGrids()
        End Sub

        Private Sub btnRemoveAction_Click(sender As Object, e As EventArgs) Handles btnRemoveAction.Click
            Dim line = TryCast(If(dgvActions.CurrentRow Is Nothing, Nothing, dgvActions.CurrentRow.DataBoundItem), MedicalActionLine)
            If line IsNot Nothing Then actionLines.Remove(line)
        End Sub

        Private Sub btnAddMedicine_Click(sender As Object, e As EventArgs) Handles btnAddMedicine.Click
            Try
                Dim view = TryCast(cboMedicine.SelectedItem, DataRowView)
                If view Is Nothing Then Return
                Dim id = ValidationHelper.ToGuid(view.Row("id"), "Obat")
                If prescriptionLines.Any(Function(line) line.MedicineId = id) Then
                    MessageBox.Show(Me, "Obat tersebut sudah ditambahkan.", "Duplikasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If
                Dim quantity = Decimal.ToInt32(nudMedicineQty.Value)
                If FormatHelper.SafeInteger(view.Row, "stock") < quantity Then Throw New InvalidOperationException("Stok obat saat ini tidak mencukupi jumlah resep.")
                prescriptionLines.Add(New PrescriptionLine() With {
                    .MedicineId = id,
                    .Code = FormatHelper.SafeString(view.Row, "code"),
                    .Name = FormatHelper.SafeString(view.Row, "name"),
                    .Dosage = ValidationHelper.Required(txtDosage.Text, "Dosis"),
                    .Frequency = ValidationHelper.Required(txtFrequency.Text, "Frekuensi"),
                    .DurationDays = Decimal.ToInt32(nudDuration.Value),
                    .Quantity = quantity,
                    .UnitPrice = FormatHelper.SafeDecimal(view.Row, "selling_price")
                })
                ConfigureLineGrids()
                txtDosage.Clear()
                txtFrequency.Clear()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
            End Try
        End Sub

        Private Sub btnRemoveMedicine_Click(sender As Object, e As EventArgs) Handles btnRemoveMedicine.Click
            Dim line = TryCast(If(dgvPrescription.CurrentRow Is Nothing, Nothing, dgvPrescription.CurrentRow.DataBoundItem), PrescriptionLine)
            If line IsNot Nothing Then prescriptionLines.Remove(line)
        End Sub

        Private Async Sub btnSaveMedical_Click(sender As Object, e As EventArgs) Handles btnSaveMedical.Click
            If Not selectedRegistrationId.HasValue OrElse loadingPatient OrElse processing Then Return
            If Not String.IsNullOrWhiteSpace(txtDosage.Text) OrElse Not String.IsNullOrWhiteSpace(txtFrequency.Text) Then
                MessageBox.Show(Me, "Masih ada isian obat yang belum masuk daftar. Klik Tambah obat atau kosongkan dosis dan frekuensinya.", "Resep belum ditambahkan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                tabsMedical.SelectedIndex = 1
                Return
            End If
            processing = True
            Enabled = False
            btnSaveMedical.Enabled = False
            Try
                Dim result = Await ServiceHub.MedicalRecord.SaveAsync(
                    selectedRegistrationId.Value,
                    ValidationHelper.Required(txtComplaint.Text, "Keluhan utama", 3),
                    ParseOptionalInteger(txtSystolic.Text, "Sistolik", 40, 300),
                    ParseOptionalInteger(txtDiastolic.Text, "Diastolik", 20, 200),
                    ParseOptionalDecimal(txtTemperature.Text, "Suhu", 30D, 45D),
                    ParseOptionalDecimal(txtWeight.Text, "Berat badan", 0.1D, 500D),
                    ValidationHelper.Required(txtDiagnosis.Text, "Diagnosis", 2),
                    txtActionsSummary.Text.Trim(), txtClinicalNotes.Text.Trim(),
                    actionLines.ToList(), prescriptionLines.ToList(), txtPrescriptionNotes.Text.Trim())
                If IsDisposed Then Return
                draftDirty = False
                MessageBox.Show(Me, "RME tersimpan. Status berikutnya: " & FormatHelper.StatusDisplay(result.NextStatus), "Pemeriksaan Selesai", MessageBoxButtons.OK, MessageBoxIcon.Information)
                selectedRegistrationId = Nothing
                selectedPatientId = Nothing
                ClearClinicalInputs()
                lblPatientHeader.Text = "Belum ada pasien dipilih"
                lblPatientDetail.Text = "Pilih pasien dari antrean poli."
                btnStartExam.Enabled = False
                btnSaveMedical.Enabled = False
                processing = False
                If IsDisposed Then Return
                Await RefreshDataAsync()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
                btnSaveMedical.Enabled = selectedStatus = "SEDANG_DIPERIKSA"
            Finally
                processing = False
                If Not IsDisposed Then Enabled = True
            End Try
        End Sub

        Private Sub DraftChanged(sender As Object, e As EventArgs)
            If Not loadingPatient AndAlso Not processing AndAlso selectedRegistrationId.HasValue Then draftDirty = True
            UpdateNextStep()
        End Sub

        Private Sub LinesChanged(sender As Object, e As ListChangedEventArgs)
            DraftChanged(sender, e)
        End Sub

        Private Sub UpdateNextStep()
            If IsDisposed Then Return
            dtpDate.Enabled = Not draftDirty AndAlso Not processing
            lblNextStep.Text = If(prescriptionLines.Count > 0, "Tujuan otomatis: Apotek (" & prescriptionLines.Count.ToString() & " obat)", "Tujuan otomatis: Kasir (tanpa resep)") &
                If(draftDirty, " • Belum disimpan", String.Empty)
        End Sub

        Public Function CanLeaveWorkspace() As Boolean Implements IWorkspaceGuard.CanLeaveWorkspace
            If processing Then
                MessageBox.Show(Me, "Penyimpanan sedang berlangsung. Tunggu hingga selesai.", "Sedang memproses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return False
            End If
            If Not draftDirty Then Return True
            Return MessageBox.Show(Me, "Isian RME belum disimpan. Tinggalkan dan buang perubahan?", "RME belum disimpan", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes
        End Function

        Private Shared Function ParseOptionalInteger(text As String, fieldName As String, minimum As Integer, maximum As Integer) As Integer?
            If String.IsNullOrWhiteSpace(text) Then Return Nothing
            Dim value As Integer
            If Not Integer.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, value) OrElse value < minimum OrElse value > maximum Then
                Throw New ArgumentException(fieldName & " harus antara " & minimum & " dan " & maximum & ".")
            End If
            Return value
        End Function

        Private Shared Function ParseOptionalDecimal(text As String, fieldName As String, minimum As Decimal, maximum As Decimal) As Decimal?
            If String.IsNullOrWhiteSpace(text) Then Return Nothing
            Dim normalized = text.Trim().Replace(",", ".")
            Dim value As Decimal
            If Not Decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, value) OrElse value < minimum OrElse value > maximum Then
                Throw New ArgumentException(fieldName & " harus antara " & minimum.ToString(CultureInfo.InvariantCulture) & " dan " & maximum.ToString(CultureInfo.InvariantCulture) & ".")
            End If
            Return value
        End Function
    End Class
End Namespace
