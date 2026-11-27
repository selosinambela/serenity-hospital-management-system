Option Strict On
Option Explicit On
Option Infer On

Imports System.Globalization
Imports System.Speech.Synthesis
Imports SingleFlowHospital.Helpers
Imports SingleFlowHospital.Services

Namespace Forms
    Partial Public Class QueueDisplayForm
        Private ReadOnly refreshTimer As New System.Windows.Forms.Timer() With {.Interval = AppConfig.QueueDisplayRefreshMilliseconds}
        Private synthesizer As SpeechSynthesizer
        Private speechAvailable As Boolean
        Private loading As Boolean
        Private refreshPending As Boolean
        Private callsInitialized As Boolean
        Private lastCallId As Long

        Public Sub New()
            InitializeComponent()
            components.Add(refreshTimer)
            Try
                synthesizer = New SpeechSynthesizer()
                synthesizer.SetOutputToDefaultAudioDevice()
                synthesizer.Rate = -1
                speechAvailable = True
            Catch
                If synthesizer IsNot Nothing Then synthesizer.Dispose()
                synthesizer = Nothing
            End Try
            AddHandler WorkflowEvents.Changed, AddressOf WorkflowChanged
            AddHandler Disposed, AddressOf ReleaseResources
            AddHandler refreshTimer.Tick, Async Sub(sender, e) Await RefreshDisplayAsync()
            AddHandler Shown, Async Sub(sender, e) Await RefreshDisplayAsync()
            refreshTimer.Start()
        End Sub

        Private Sub WorkflowChanged(sender As Object, e As EventArgs)
            If IsDisposed OrElse Disposing OrElse Not IsHandleCreated Then Return
            Try
                BeginInvoke(New Action(Async Sub() Await RefreshDisplayAsync()))
            Catch ex As InvalidOperationException
                ' Window closed while the transaction completed.
            End Try
        End Sub

        Private Async Function RefreshDisplayAsync() As Task
            If IsDisposed OrElse Disposing Then Return
            If loading Then
                refreshPending = True
                Return
            End If
            loading = True
            Try
                Do
                    refreshPending = False
                    Dim serviceDate = Date.Today
                    Dim callsTask = ServiceHub.Queue.GetQueueDisplayAsync(serviceDate)
                    Dim activeTask = ServiceHub.Queue.GetActiveBoardAsync(serviceDate)
                    Await Task.WhenAll(callsTask, activeTask)
                    If IsDisposed OrElse Disposing Then Return
                    Dim calls = callsTask.Result
                    Dim active = activeTask.Result
                    SetUnitCard(active, calls, "LOKET", lblLoketQueue, lblLoketCounter)
                    SetUnitCard(active, calls, "POLI", lblPoliQueue, lblPoliCounter)
                    SetUnitCard(active, calls, "APOTEK", lblApotekQueue, lblApotekCounter)
                    SetUnitCard(active, calls, "KASIR", lblKasirQueue, lblKasirCounter)
                    dgvActive.DataSource = QueueBoardHelper.ActiveRows(active)
                    dgvCalls.DataSource = QueueBoardHelper.CallHistory(calls)
                    dgvCalls.Columns("Waktu panggil").DefaultCellStyle.Format = "HH:mm:ss"
                    lblClock.Text = DateTime.Now.ToString("dd MMMM yyyy" & Environment.NewLine & "HH:mm:ss", CultureInfo.GetCultureInfo("id-ID"))
                    lblSync.Text = "Tersinkron " & DateTime.Now.ToString("HH:mm:ss") & " • Antrean berpindah otomatis; panggilan dilakukan petugas." &
                        If(speechAvailable, String.Empty, " Audio tidak tersedia.")
                    lblSync.ForeColor = Theme.TextSecondary
                    Text = "Layar Antrean - " & AppConfig.HospitalName
                    SpeakNewestCall(calls)
                Loop While refreshPending AndAlso Not IsDisposed
            Catch ex As Exception
                If Not IsDisposed Then
                    lblSync.Text = "Sinkronisasi gagal — data terakhir mungkin tidak terbaru. Mencoba lagi otomatis."
                    lblSync.ForeColor = Theme.Danger
                End If
            Finally
                loading = False
            End Try
        End Function

        Private Shared Sub SetUnitCard(active As DataTable, calls As DataTable, unitName As String, queueLabel As Label, counterLabel As Label)
            Dim waiting = active.AsEnumerable().Where(Function(row) QueueBoardHelper.UnitForStatus(FormatHelper.SafeString(row, "flow_status")) = unitName).ToList()
            If waiting.Count = 0 Then
                queueLabel.Text = "—"
                counterLabel.Text = "Tidak ada antrean aktif"
                Return
            End If
            Dim latest = calls.AsEnumerable().FirstOrDefault(Function(callRow)
                Return FormatHelper.SafeString(callRow, "unit_name") = unitName AndAlso
                    waiting.Any(Function(row) Nullable.Equals(FormatHelper.SafeGuid(row, "id"), FormatHelper.SafeGuid(callRow, "registration_id")))
            End Function)
            Dim first = waiting.FirstOrDefault(Function(row) FormatHelper.SafeString(row, "flow_status") <> "SEDANG_DIPERIKSA")
            If latest IsNot Nothing Then
                queueLabel.Text = FormatHelper.SafeString(latest, "queue_label")
                counterLabel.Text = "Dipanggil: " & FormatHelper.SafeString(latest, "counter_name")
            ElseIf first IsNot Nothing Then
                queueLabel.Text = FormatHelper.SafeString(first, "queue_label")
                counterLabel.Text = "Berikutnya • belum dipanggil"
            Else
                queueLabel.Text = FormatHelper.SafeString(waiting(0), "queue_label")
                counterLabel.Text = "Sedang diperiksa"
            End If
            counterLabel.Text &= Environment.NewLine & waiting.Count.ToString() & " pasien aktif"
        End Sub

        Private Sub SpeakNewestCall(table As DataTable)
            Dim newest = table.AsEnumerable().OrderByDescending(Function(row) Convert.ToInt64(row("call_id"), CultureInfo.InvariantCulture)).FirstOrDefault()
            Dim id = If(newest Is Nothing, 0L, Convert.ToInt64(newest("call_id"), CultureInfo.InvariantCulture))
            If Not callsInitialized Then
                callsInitialized = True
                lastCallId = id
                Return
            End If
            If id <= lastCallId Then Return
            lastCallId = id
            If Not speechAvailable OrElse synthesizer Is Nothing Then Return
            Dim message = "Nomor antrean " & FormatHelper.SafeString(newest, "queue_label") &
                ", silakan menuju " & FormatHelper.SafeString(newest, "counter_name") & "."
            Try
                synthesizer.SpeakAsyncCancelAll()
                synthesizer.SpeakAsync(message)
            Catch
                speechAvailable = False
            End Try
        End Sub

        Private Sub ReleaseResources(sender As Object, e As EventArgs)
            RemoveHandler WorkflowEvents.Changed, AddressOf WorkflowChanged
            If synthesizer IsNot Nothing Then
                synthesizer.Dispose()
                synthesizer = Nothing
            End If
        End Sub
    End Class
End Namespace
