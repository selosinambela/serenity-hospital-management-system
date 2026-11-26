Option Strict On
Option Explicit On
Option Infer On

Imports System.Globalization
Imports SingleFlowHospital.Helpers
Imports SingleFlowHospital.Models
Imports SingleFlowHospital.Services

Namespace Forms
    Partial Public Class RegistrationForm
        Implements IWorkspaceForm

        Private clinicsLoaded As Boolean
        Private bpjsValidated As Boolean
        Private registrationTable As DataTable

        Public Sub New()
            InitializeComponent()
            dtpBirthDate.Value = Date.Today.AddYears(-25)
        End Sub

        Public ReadOnly Property WorkspaceTitle As String Implements IWorkspaceForm.WorkspaceTitle
            Get
                Return "Pendaftaran Multi-Kanal"
            End Get
        End Property

        Public Async Function RefreshDataAsync() As Task Implements IWorkspaceForm.RefreshDataAsync
            If Not clinicsLoaded Then
                Dim clinics = Await ServiceHub.MasterData.GetClinicsAsync(True)
                UiFactory.FillComboFromTable(cboClinic, clinics, "name", "id")
                clinicsLoaded = True
            End If
            Await LoadSchedulesAsync()
            Await LoadRegistrationsAsync()
        End Function

        Private Async Function LoadSchedulesAsync() As Task
            Dim clinicId As Guid? = Nothing
            If cboClinic.SelectedValue IsNot Nothing Then
                Dim parsed As Guid
                If Guid.TryParse(Convert.ToString(cboClinic.SelectedValue, CultureInfo.InvariantCulture), parsed) Then clinicId = parsed
            End If
            Dim table = Await ServiceHub.Registration.GetAvailableSchedulesAsync(dtpServiceDate.Value.Date, clinicId)
            dgvSchedules.DataSource = table
            UiFactory.HideTechnicalColumns(dgvSchedules)
            If dgvSchedules.Columns.Contains("schedule_date") Then dgvSchedules.Columns("schedule_date").DefaultCellStyle.Format = "dd/MM/yyyy"
            If dgvSchedules.Columns.Contains("remaining_quota") Then dgvSchedules.Columns("remaining_quota").HeaderText = "Sisa Kuota"
        End Function

        Private Async Function LoadRegistrationsAsync() As Task
            registrationTable = Await ServiceHub.Registration.GetRegistrationsAsync(dtpListDate.Value.Date)
            dgvRegistrations.DataSource = registrationTable
            UiFactory.HideTechnicalColumns(dgvRegistrations)
            ApplyRegistrationFilter()
        End Function

        Private Async Sub btnLoadSchedules_Click(sender As Object, e As EventArgs) Handles btnLoadSchedules.Click
            Try
                Await LoadSchedulesAsync()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
            End Try
        End Sub

        Private Sub cboPayer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboPayer.SelectedIndexChanged
            Dim isBpjs = String.Equals(Convert.ToString(cboPayer.SelectedItem), "BPJS", StringComparison.OrdinalIgnoreCase)
            txtBpjs.Enabled = isBpjs
            btnValidateBpjs.Enabled = isBpjs
            If Not isBpjs Then
                txtBpjs.Clear()
                lblBpjsStatus.Text = String.Empty
                bpjsValidated = False
            End If
        End Sub

        Private Sub txtBpjs_TextChanged(sender As Object, e As EventArgs) Handles txtBpjs.TextChanged
            bpjsValidated = False
            lblBpjsStatus.Text = If(txtBpjs.TextLength > 0, "Belum diverifikasi", String.Empty)
            lblBpjsStatus.ForeColor = Theme.TextSecondary
        End Sub

        Private Async Sub btnValidateBpjs_Click(sender As Object, e As EventArgs) Handles btnValidateBpjs.Click
            Try
                Dim card = ValidationHelper.ValidateBpjs(txtBpjs.Text)
                Dim result = Await ServiceHub.Registration.ValidateBpjsAsync(card)
                bpjsValidated = result.FormatValid AndAlso result.Active
                lblBpjsStatus.Text = result.Message
                lblBpjsStatus.ForeColor = If(bpjsValidated, Theme.Success, Theme.Danger)
            Catch ex As Exception
                bpjsValidated = False
                lblBpjsStatus.Text = ex.Message
                lblBpjsStatus.ForeColor = Theme.Danger
            End Try
        End Sub

        Private Async Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
            Try
                Dim selected = FormatHelper.SelectedDataRow(dgvSchedules)
                If selected Is Nothing Then Throw New ArgumentException("Pilih satu jadwal dokter.")
                If FormatHelper.SafeInteger(selected, "remaining_quota") <= 0 Then Throw New InvalidOperationException("Kuota jadwal ini sudah penuh.")
                Dim scheduleId = ValidationHelper.ToGuid(selected("id"), "Jadwal dokter")
                Dim payer = Convert.ToString(cboPayer.SelectedItem, CultureInfo.InvariantCulture)
                Dim bpjs = String.Empty
                If payer = "BPJS" Then
                    bpjs = ValidationHelper.ValidateBpjs(txtBpjs.Text)
                    If Not bpjsValidated Then Throw New InvalidOperationException("Validasi status BPJS terlebih dahulu.")
                End If
                Dim patient As New PatientRegistrationInput() With {
                    .NationalId = ValidationHelper.ValidateNik(txtNik.Text),
                    .FullName = ValidationHelper.Required(txtPatientName.Text, "Nama pasien", 3),
                    .BirthDate = ValidationHelper.ValidateBirthDate(dtpBirthDate.Value.Date),
                    .Gender = If(cboGender.SelectedIndex = 0, "L", "P"),
                    .Address = ValidationHelper.Required(txtAddress.Text, "Alamat", 5),
                    .Phone = txtPhone.Text.Trim(),
                    .Email = ValidationHelper.OptionalEmail(txtEmail.Text)
                }
                btnRegister.Enabled = False
                Dim ticket = Await ServiceHub.Registration.RegisterAsync(patient, scheduleId,
                    Convert.ToString(cboChannel.SelectedItem, CultureInfo.InvariantCulture), payer, bpjs, txtNotes.Text)
                Using dialog As New TicketForm(ticket)
                    dialog.ShowDialog(Me)
                End Using
                ClearEntry()
                Await LoadSchedulesAsync()
                dtpListDate.Value = ticket.ServiceDate
                Await LoadRegistrationsAsync()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
            Finally
                btnRegister.Enabled = True
            End Try
        End Sub

        Private Sub ClearEntry()
            txtNik.Clear()
            txtPatientName.Clear()
            dtpBirthDate.Value = Date.Today.AddYears(-25)
            cboGender.SelectedIndex = 0
            txtAddress.Clear()
            txtPhone.Clear()
            txtEmail.Clear()
            cboPayer.SelectedIndex = 0
            txtBpjs.Clear()
            txtNotes.Clear()
            bpjsValidated = False
            txtNik.Focus()
        End Sub

        Private Async Sub btnListRefresh_Click(sender As Object, e As EventArgs) Handles btnListRefresh.Click, dtpListDate.ValueChanged
            Try
                Await LoadRegistrationsAsync()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
            End Try
        End Sub

        Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
            ApplyRegistrationFilter()
        End Sub

        Private Sub ApplyRegistrationFilter()
            If registrationTable Is Nothing Then Return
            Dim view = registrationTable.DefaultView
            Dim term = txtSearch.Text.Trim().Replace("'", "''")
            If term.Length = 0 Then
                view.RowFilter = String.Empty
            Else
                view.RowFilter = "Convert(registration_code, 'System.String') LIKE '%" & term & "%' OR " &
                                 "Convert(patient_name, 'System.String') LIKE '%" & term & "%' OR " &
                                 "Convert(national_id, 'System.String') LIKE '%" & term & "%' OR " &
                                 "Convert(medical_record_no, 'System.String') LIKE '%" & term & "%'"
            End If
        End Sub

        Private Async Sub btnEditRegistration_Click(sender As Object, e As EventArgs) Handles btnEditRegistration.Click
            Dim row = FormatHelper.SelectedDataRow(dgvRegistrations)
            If row Is Nothing Then Return
            If FormatHelper.SafeString(row, "flow_status") <> "MENUNGGU_LOKET" Then
                MessageBox.Show(Me, "Hanya pendaftaran yang masih menunggu loket dapat diubah.", "Tidak Dapat Diubah", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Using editor As New RegistrationEditDialog(row)
                If editor.ShowDialog(Me) <> DialogResult.OK Then Return
                Try
                    Dim id = ValidationHelper.ToGuid(row("id"), "Pendaftaran")
                    Await ServiceHub.Registration.UpdateBasicAsync(id, editor.ChannelValue, editor.PayerValue, editor.BpjsCardValue, editor.NotesValue)
                    Await LoadRegistrationsAsync()
                Catch ex As Exception
                    UiFactory.ShowError(Me, ex)
                End Try
            End Using
        End Sub

        Private Async Sub btnCancelRegistration_Click(sender As Object, e As EventArgs) Handles btnCancelRegistration.Click
            Dim row = FormatHelper.SelectedDataRow(dgvRegistrations)
            If row Is Nothing Then Return
            Using prompt As New TextPromptDialog("Batalkan Pendaftaran", "Tuliskan alasan pembatalan:", True)
                If prompt.ShowDialog(Me) <> DialogResult.OK Then Return
                Try
                    Dim id = ValidationHelper.ToGuid(row("id"), "Pendaftaran")
                    Await ServiceHub.Registration.CancelAsync(id, prompt.InputText)
                    Await LoadRegistrationsAsync()
                Catch ex As Exception
                    UiFactory.ShowError(Me, ex)
                End Try
            End Using
        End Sub

        Private Async Sub btnDeleteRegistration_Click(sender As Object, e As EventArgs) Handles btnDeleteRegistration.Click
            Dim row = FormatHelper.SelectedDataRow(dgvRegistrations)
            If row Is Nothing Then Return
            If MessageBox.Show(Me, "Hapus permanen pendaftaran yang dipilih? Hanya data yang belum check-in dapat dihapus.", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            Try
                Dim id = ValidationHelper.ToGuid(row("id"), "Pendaftaran")
                Await ServiceHub.Registration.DeleteAsync(id)
                Await LoadRegistrationsAsync()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
            End Try
        End Sub
    End Class
End Namespace
