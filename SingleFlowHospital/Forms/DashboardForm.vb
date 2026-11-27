Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Helpers
Imports SingleFlowHospital.Services

Namespace Forms
    Partial Public Class DashboardForm
        Implements IWorkspaceForm

        Private ReadOnly syncTimer As New System.Windows.Forms.Timer() With {.Interval = AppConfig.AutoRefreshMilliseconds}
        Private loading As Boolean
        Private clinicsLoaded As Boolean

        Public Sub New()
            InitializeComponent()
            components.Add(syncTimer)
            dtpDate.Value = Date.Today
            AddHandler syncTimer.Tick, AddressOf SyncTimerTick
            syncTimer.Start()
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
                Return "Dashboard Ringkasan"
            End Get
        End Property

        Public Async Function RefreshDataAsync() As Task Implements IWorkspaceForm.RefreshDataAsync
            If loading OrElse IsDisposed Then Return
            loading = True
            Try
                If Not clinicsLoaded Then
                    Dim clinics = Await ServiceHub.MasterData.GetClinicsAsync(True)
                    If IsDisposed OrElse Disposing Then Return
                    UiFactory.FillComboFromTable(cboClinic, clinics, "name", "id", True)
                    clinicsLoaded = True
                End If
                Dim clinicId = SelectedClinicId()
                Dim summary = Await ServiceHub.Dashboard.GetSummaryAsync(dtpDate.Value.Date, clinicId)
                Dim recent = Await ServiceHub.Dashboard.GetRecentRegistrationsAsync(dtpDate.Value.Date, clinicId)
                If IsDisposed OrElse Disposing Then Return
                cardPatients.MetricValue = summary.TotalPatients.ToString("N0")
                cardQuota.MetricValue = summary.RemainingQuota.ToString("N0")
                cardQueue.MetricValue = summary.ActiveQueues.ToString("N0")
                cardRevenue.MetricValue = FormatHelper.Rupiah(summary.CombinedValue)
                cardRevenue.Subtitle = "Tunai " & FormatHelper.Rupiah(summary.CashRevenue) & " • BPJS " & FormatHelper.Rupiah(summary.BpjsClaims)
                dgvRecent.DataSource = recent
                UiFactory.HideTechnicalColumns(dgvRecent)
                If dgvRecent.Columns.Contains("registered_at") Then dgvRecent.Columns("registered_at").DefaultCellStyle.Format = "dd/MM HH:mm"
                lblLastSync.Text = "Sinkron terakhir " & DateTime.Now.ToString("HH:mm:ss")
            Finally
                loading = False
            End Try
        End Function

        Private Function SelectedClinicId() As Guid?
            If cboClinic.SelectedValue Is Nothing OrElse cboClinic.SelectedValue Is DBNull.Value Then Return Nothing
            Dim parsed As Guid
            If Guid.TryParse(Convert.ToString(cboClinic.SelectedValue), parsed) Then Return parsed
            Return Nothing
        End Function

        Private Async Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
            Try
                Await RefreshDataAsync()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
            End Try
        End Sub

        Private Async Sub FilterChanged(sender As Object, e As EventArgs) Handles dtpDate.ValueChanged, cboClinic.SelectionChangeCommitted
            If Not IsHandleCreated Then Return
            Try
                Await RefreshDataAsync()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
            End Try
        End Sub

        Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
            syncTimer.Stop()
            syncTimer.Dispose()
            MyBase.OnFormClosed(e)
        End Sub
    End Class
End Namespace
