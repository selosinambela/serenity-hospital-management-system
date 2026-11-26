Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Helpers
Imports SingleFlowHospital.Services

Namespace Forms
    Partial Public Class CheckInForm
        Implements IWorkspaceForm

        Private ReadOnly syncTimer As New System.Windows.Forms.Timer() With {.Interval = AppConfig.AutoRefreshMilliseconds}
        Private loading As Boolean

        Public Sub New()
            InitializeComponent()
            AddHandler syncTimer.Tick, AddressOf SyncTimerTick
            AddHandler txtCode.KeyDown, AddressOf CodeKeyDown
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
                Return "Check-In QR / Tiket"
            End Get
        End Property

        Public Async Function RefreshDataAsync() As Task Implements IWorkspaceForm.RefreshDataAsync
            If loading OrElse IsDisposed Then Return
            loading = True
            Try
                Dim table = Await ServiceHub.Queue.GetRecentCheckInsAsync(Date.Today)
                dgvRecent.DataSource = table
                UiFactory.HideTechnicalColumns(dgvRecent)
            Finally
                loading = False
            End Try
        End Function

        Private Sub CodeKeyDown(sender As Object, e As KeyEventArgs)
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                btnCheckIn.PerformClick()
            End If
        End Sub

        Private Async Sub btnCheckIn_Click(sender As Object, e As EventArgs) Handles btnCheckIn.Click
            If String.IsNullOrWhiteSpace(txtCode.Text) Then Return
            btnCheckIn.Enabled = False
            Try
                Dim result = Await ServiceHub.Queue.CheckInAsync(txtCode.Text.Trim())
                lblResultTitle.Text = "CHECK-IN BERHASIL • LANJUT KE POLI"
                lblResultTitle.ForeColor = Theme.Success
                lblResultQueue.Text = result.QueueLabel
                lblResultPatient.Text = result.PatientName
                txtCode.Clear()
                Await RefreshDataAsync()
            Catch ex As Exception
                lblResultTitle.Text = "CHECK-IN GAGAL"
                lblResultTitle.ForeColor = Theme.Danger
                lblResultQueue.Text = "!"
                lblResultPatient.Text = ex.Message
            Finally
                btnCheckIn.Enabled = True
                txtCode.Focus()
            End Try
        End Sub

        Private Async Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
            Await RefreshDataAsync()
        End Sub

        Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
            syncTimer.Stop()
            syncTimer.Dispose()
            MyBase.OnFormClosed(e)
        End Sub
    End Class
End Namespace
