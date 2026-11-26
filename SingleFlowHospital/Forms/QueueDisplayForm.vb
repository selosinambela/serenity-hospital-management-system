Option Strict On
Option Explicit On
Option Infer On

Imports System.Linq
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
        Private lastCallId As Long

        Public Sub New()
            InitializeComponent()
            Try
                synthesizer = New SpeechSynthesizer()
                synthesizer.SetOutputToDefaultAudioDevice()
                synthesizer.Rate = -1
                synthesizer.Volume = 100
                speechAvailable = True
            Catch
                speechAvailable = False
                If synthesizer IsNot Nothing Then synthesizer.Dispose()
                synthesizer = Nothing
            End Try
            AddHandler refreshTimer.Tick, Async Sub(sender, e) Await RefreshDisplayAsync()
            refreshTimer.Start()
            AddHandler Shown, Async Sub(sender, e) Await RefreshDisplayAsync()
        End Sub

        Private Async Function RefreshDisplayAsync() As Task
            If loading OrElse IsDisposed Then Return
            loading = True
            Try
                lblClock.Text = DateTime.Now.ToString("dd MMMM yyyy" & Environment.NewLine & "HH:mm:ss", CultureInfo.GetCultureInfo("id-ID"))
                Dim table = Await ServiceHub.Queue.GetQueueDisplayAsync(Date.Today)
                SetUnitCard(table, "LOKET", lblLoketQueue, lblLoketCounter)
                SetUnitCard(table, "POLI", lblPoliQueue, lblPoliCounter)
                SetUnitCard(table, "APOTEK", lblApotekQueue, lblApotekCounter)
                SetUnitCard(table, "KASIR", lblKasirQueue, lblKasirCounter)
                dgvCalls.DataSource = table
                UiFactory.HideTechnicalColumns(dgvCalls)
                If dgvCalls.Columns.Contains("called_at") Then dgvCalls.Columns("called_at").DefaultCellStyle.Format = "HH:mm:ss"
                SpeakNewestCall(table)
            Catch ex As Exception
                Text = "Layar Antrean - Koneksi terganggu: " & ex.Message
            Finally
                loading = False
            End Try
        End Function

        Private Shared Sub SetUnitCard(table As DataTable, unitName As String, queueLabel As Label, counterLabel As Label)
            Dim row = table.AsEnumerable().FirstOrDefault(Function(item) String.Equals(Convert.ToString(item("unit_name"), CultureInfo.InvariantCulture), unitName, StringComparison.OrdinalIgnoreCase))
            If row Is Nothing Then
                queueLabel.Text = "—"
                counterLabel.Text = "Menunggu panggilan"
                Return
            End If
            queueLabel.Text = Convert.ToString(row("queue_label"), CultureInfo.InvariantCulture)
            counterLabel.Text = Convert.ToString(row("counter_name"), CultureInfo.InvariantCulture) & Environment.NewLine & Convert.ToString(row("patient_name"), CultureInfo.InvariantCulture)
        End Sub

        Private Sub SpeakNewestCall(table As DataTable)
            If table.Rows.Count = 0 OrElse Not table.Columns.Contains("call_id") Then Return
            Dim newest = table.AsEnumerable().OrderByDescending(Function(row) Convert.ToInt64(row("call_id"), CultureInfo.InvariantCulture)).First()
            Dim id = Convert.ToInt64(newest("call_id"), CultureInfo.InvariantCulture)
            If lastCallId = 0 Then
                lastCallId = id
                Return
            End If
            If id <= lastCallId Then Return
            lastCallId = id
            Dim message = Convert.ToString(newest("call_message"), CultureInfo.InvariantCulture)
            If speechAvailable AndAlso synthesizer IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(message) Then
                Try
                    synthesizer.SpeakAsyncCancelAll()
                    synthesizer.SpeakAsync(message)
                Catch
                    speechAvailable = False
                End Try
            End If
        End Sub

        Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
            refreshTimer.Stop()
            refreshTimer.Dispose()
            If synthesizer IsNot Nothing Then
                Try
                    synthesizer.SpeakAsyncCancelAll()
                Catch
                    ' Perangkat audio mungkin sudah dilepas saat form ditutup.
                End Try
                synthesizer.Dispose()
                synthesizer = Nothing
            End If
            MyBase.OnFormClosed(e)
        End Sub
    End Class
End Namespace
