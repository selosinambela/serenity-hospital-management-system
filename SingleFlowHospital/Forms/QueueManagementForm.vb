Option Strict On
Option Explicit On
Option Infer On

Imports System.Globalization
Imports SingleFlowHospital.Helpers
Imports SingleFlowHospital.Services

Namespace Forms
    Partial Public Class QueueManagementForm
        Implements IWorkspaceForm
        Implements IWorkspaceGuard

        Private ReadOnly syncTimer As New System.Windows.Forms.Timer() With {.Interval = AppConfig.AutoRefreshMilliseconds}
        Private loading As Boolean
        Private processing As Boolean
        Private clinicsLoaded As Boolean
        Private initializing As Boolean = True

        Public Sub New()
            InitializeComponent()
            ConfigureRoleAccess()
            components.Add(syncTimer)
            initializing = False
            AddHandler syncTimer.Tick, AddressOf SyncTimerTick
            syncTimer.Start()
            UpdateUnitUi()
        End Sub

        Private Sub ConfigureRoleAccess()
            Dim user = ServiceHub.Session.CurrentUser
            If user Is Nothing Then Throw New InvalidOperationException("Sesi pengguna tidak tersedia.")
            Dim unit As String = Nothing
            Select Case user.Role
                Case "DOKTER_POLI" : unit = "POLI"
                Case "APOTEKER" : unit = "APOTEK"
                Case "KASIR" : unit = "KASIR"
                Case "ADMIN_LOKET"
                Case Else : Throw New UnauthorizedAccessException("Peran tidak dikenal.")
            End Select
            If unit IsNot Nothing Then
                cboUnit.Items.Clear()
                cboUnit.Items.Add(unit)
                cboUnit.SelectedIndex = 0
                cboUnit.Enabled = False
            End If
        End Sub

        Private Async Sub SyncTimerTick(sender As Object, e As EventArgs)
            Try
                Await RefreshDataAsync()
            Catch
                ' Kegagalan sinkronisasi otomatis tidak menutup form; tombol Muat Ulang menampilkan detail error.
            End Try
        End Sub

        Public ReadOnly Property WorkspaceTitle As String Implements IWorkspaceForm.WorkspaceTitle
            Get
                Return "Sistem Antrean Digital"
            End Get
        End Property

        Public Async Function RefreshDataAsync() As Task Implements IWorkspaceForm.RefreshDataAsync
            If loading OrElse processing OrElse IsDisposed Then Return
            loading = True
            Enabled = False
            Try
                If Not clinicsLoaded Then
                    Dim clinics = Await ServiceHub.MasterData.GetClinicsAsync(True)
                    If IsDisposed OrElse Disposing Then Return
                    UiFactory.FillComboFromTable(cboClinic, clinics, "name", "id", True)
                    clinicsLoaded = True
                End If
                Dim doctorId As Guid? = Nothing
                Dim user = ServiceHub.Session.CurrentUser
                If user IsNot Nothing AndAlso user.Role = "DOKTER_POLI" Then
                    If Not user.DoctorId.HasValue Then Throw New InvalidOperationException("Akun dokter belum terhubung ke data dokter. Hubungi admin.")
                    doctorId = user.DoctorId
                End If
                Dim selectedId = FormatHelper.SafeGuid(FormatHelper.SelectedDataRow(dgvQueue), "id")
                Dim table = Await ServiceHub.Queue.GetQueueAsync(dtpDate.Value.Date, UnitValue(), SelectedClinicId(), doctorId)
                If IsDisposed OrElse Disposing Then Return
                dgvQueue.DataSource = table
                UiFactory.HideTechnicalColumns(dgvQueue)
                For Each gridRow As DataGridViewRow In dgvQueue.Rows
                    Dim view = TryCast(gridRow.DataBoundItem, DataRowView)
                    If view IsNot Nothing AndAlso selectedId.HasValue AndAlso Nullable.Equals(FormatHelper.SafeGuid(view.Row, "id"), selectedId) Then
                        For Each cell As DataGridViewCell In gridRow.Cells
                            If cell.Visible Then
                                dgvQueue.CurrentCell = cell
                                Exit For
                            End If
                        Next
                        Exit For
                    End If
                Next
                btnCallNext.Enabled = dtpDate.Value.Date = Date.Today
            Finally
                loading = False
                If Not IsDisposed Then Enabled = True
            End Try
        End Function

        Private Function UnitValue() As String
            Return Convert.ToString(cboUnit.SelectedItem, CultureInfo.InvariantCulture)
        End Function

        Private Function SelectedClinicId() As Guid?
            If cboClinic.SelectedValue Is Nothing OrElse cboClinic.SelectedValue Is DBNull.Value Then Return Nothing
            Dim value As Guid
            If Guid.TryParse(Convert.ToString(cboClinic.SelectedValue, CultureInfo.InvariantCulture), value) Then Return value
            Return Nothing
        End Function

        Private Sub cboUnit_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboUnit.SelectedIndexChanged
            UpdateUnitUi()
        End Sub

        Private Sub UpdateUnitUi()
            If initializing Then Return
            Select Case UnitValue()
                Case "LOKET"
                    btnAdvance.Text = "Check-In Terpilih"
                    btnAdvance.Visible = True
                    txtCounter.Text = "Loket 1"
                Case "POLI"
                    btnAdvance.Text = "Mulai Pemeriksaan"
                    btnAdvance.Visible = True
                    txtCounter.Text = "Ruang Poli"
                Case "APOTEK"
                    btnAdvance.Visible = False
                    txtCounter.Text = "Loket Apotek"
                Case "KASIR"
                    btnAdvance.Visible = False
                    txtCounter.Text = "Kasir 1"
            End Select
        End Sub

        Private Async Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click, dtpDate.ValueChanged, cboClinic.SelectionChangeCommitted, cboUnit.SelectionChangeCommitted
            If initializing OrElse IsDisposed OrElse processing OrElse loading Then Return
            Try
                Await RefreshDataAsync()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
            End Try
        End Sub

        Private Async Sub btnCallNext_Click(sender As Object, e As EventArgs) Handles btnCallNext.Click
            If loading OrElse processing Then Return
            If dtpDate.Value.Date <> Date.Today Then Return
            processing = True
            Enabled = False
            Try
                Dim result = Await ServiceHub.Queue.CallNextAsync(UnitValue(), SelectedClinicId(), ValidationHelper.Required(txtCounter.Text, "Loket / ruang"))
                If IsDisposed Then Return
                ShowCall(result.QueueLabel, result.PatientName, result.CounterName)
                processing = False
                Await RefreshDataAsync()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
            Finally
                processing = False
                If Not IsDisposed Then Enabled = True
            End Try
        End Sub

        Private Async Sub btnCallSelected_Click(sender As Object, e As EventArgs) Handles btnCallSelected.Click
            If loading OrElse processing Then Return
            Dim row = FormatHelper.SelectedDataRow(dgvQueue)
            If row Is Nothing Then Return
            processing = True
            Enabled = False
            Try
                Dim id = ValidationHelper.ToGuid(row("id"), "Antrean")
                Dim result = Await ServiceHub.Queue.CallSelectedAsync(id, UnitValue(), ValidationHelper.Required(txtCounter.Text, "Loket / ruang"))
                If IsDisposed Then Return
                ShowCall(result.QueueLabel, result.PatientName, result.CounterName)
                processing = False
                Await RefreshDataAsync()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
            Finally
                processing = False
                If Not IsDisposed Then Enabled = True
            End Try
        End Sub

        Private Async Sub btnAdvance_Click(sender As Object, e As EventArgs) Handles btnAdvance.Click
            If loading OrElse processing Then Return
            Dim row = FormatHelper.SelectedDataRow(dgvQueue)
            If row Is Nothing Then Return
            processing = True
            Enabled = False
            Try
                If UnitValue() = "LOKET" Then
                    Dim result = Await ServiceHub.Queue.CheckInAsync(FormatHelper.SafeString(row, "registration_code"))
                    MessageBox.Show(Me, result.PatientName & " masuk ke antrean poli " & result.QueueLabel & ".", "Check-In Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ElseIf UnitValue() = "POLI" Then
                    Dim id = ValidationHelper.ToGuid(row("id"), "Antrean")
                    Await ServiceHub.Queue.StartExaminationAsync(id)
                    MessageBox.Show(Me, "Pemeriksaan dimulai. Buka modul RME / Poli untuk melengkapi rekam medis.", "Status Diperbarui", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
                processing = False
                Await RefreshDataAsync()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
            Finally
                processing = False
                If Not IsDisposed Then Enabled = True
            End Try
        End Sub

        Public Function CanLeaveWorkspace() As Boolean Implements IWorkspaceGuard.CanLeaveWorkspace
            If Not processing Then Return True
            MessageBox.Show(Me, "Tunggu hingga pemrosesan antrean selesai.", "Sedang memproses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return False
        End Function

        Private Sub ShowCall(queueLabel As String, patientName As String, counterName As String)
            lblLastCall.Text = queueLabel & " • " & patientName & " → " & counterName
        End Sub

        Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
            syncTimer.Stop()
            syncTimer.Dispose()
            MyBase.OnFormClosed(e)
        End Sub
    End Class
End Namespace
