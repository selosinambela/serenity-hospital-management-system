Option Strict On
Option Explicit On
Option Infer On

Imports System.Globalization
Imports SingleFlowHospital.Helpers
Imports SingleFlowHospital.Models
Imports SingleFlowHospital.Services

Namespace Forms
    Partial Public Class CashierForm
        Implements IWorkspaceForm
        Implements IWorkspaceGuard

        Private ReadOnly syncTimer As New System.Windows.Forms.Timer() With {.Interval = AppConfig.AutoRefreshMilliseconds}
        Private loading As Boolean
        Private processing As Boolean
        Private loadingInvoice As Boolean
        Private selectedRegistrationId As Guid?
        Private currentReceipt As PaymentReceipt
        Private selectedRowSnapshot As DataRow
        Private lastPrintableReceipt As PaymentReceipt
        Private lastPrintableRow As DataRow

        Public Sub New()
            InitializeComponent()
            components.Add(syncTimer)
            dtpDate.Value = Date.Today
            cboPaymentMethod.SelectedIndex = 0
            AddHandler dgvQueue.SelectionChanged, AddressOf QueueSelectionChanged
            AddHandler txtAmountPaid.TextChanged, AddressOf PaymentInputChanged
            AddHandler cboPaymentMethod.SelectionChangeCommitted, AddressOf PaymentInputChanged
            AddHandler syncTimer.Tick, AddressOf SyncTimerTick
            syncTimer.Start()
        End Sub

        Private Async Sub SyncTimerTick(sender As Object, e As EventArgs)
            Try
                Await RefreshDataAsync()
            Catch
                If Not IsDisposed Then lblLastSync.Text = "Sinkron tertunda"
            End Try
        End Sub

        Public ReadOnly Property WorkspaceTitle As String Implements IWorkspaceForm.WorkspaceTitle
            Get
                Return "Kasir dan Penagihan"
            End Get
        End Property

        Public Async Function RefreshDataAsync() As Task Implements IWorkspaceForm.RefreshDataAsync
            If loading OrElse loadingInvoice OrElse processing OrElse IsDisposed Then Return
            Dim rowToLoad As DataRow = Nothing
            loading = True
            dtpDate.Enabled = False
            Try
                Dim table = Await ServiceHub.Billing.GetPendingAsync(dtpDate.Value.Date)
                If IsDisposed OrElse Disposing Then Return
                dgvQueue.DataSource = table
                UiFactory.HideTechnicalColumns(dgvQueue)
                ConfigureQueueColumns()
                lblQueueCount.Text = table.Rows.Count.ToString("N0", CultureInfo.GetCultureInfo("id-ID")) & " pasien"
                lblLastSync.Text = "Sinkron " & DateTime.Now.ToString("HH:mm", CultureInfo.InvariantCulture)
                If table.Rows.Count = 0 Then
                    ClearInvoice()
                Else
                    Dim selectedIndex = FindQueueRowIndex(table, selectedRegistrationId)
                    If selectedIndex < 0 Then
                        selectedIndex = 0
                        rowToLoad = table.Rows(0)
                    End If
                    SelectQueueRow(selectedIndex)
                End If
            Finally
                loading = False
                If Not IsDisposed Then dtpDate.Enabled = True
            End Try

            If rowToLoad IsNot Nothing Then
                Dim registrationId = FormatHelper.SafeGuid(rowToLoad, "registration_id")
                If registrationId.HasValue Then Await LoadInvoiceAsync(rowToLoad, registrationId.Value)
            End If
        End Function

        Private Shared Function FindQueueRowIndex(table As DataTable, targetId As Guid?) As Integer
            If Not targetId.HasValue Then Return -1
            For index = 0 To table.Rows.Count - 1
                Dim id = FormatHelper.SafeGuid(table.Rows(index), "registration_id")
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

        Private Sub ConfigureQueueColumns()
            If dgvQueue.Columns.Contains("queue_label") Then dgvQueue.Columns("queue_label").HeaderText = "Antrean"
            If dgvQueue.Columns.Contains("patient_name") Then dgvQueue.Columns("patient_name").HeaderText = "Pasien"
            If dgvQueue.Columns.Contains("medical_record_no") Then dgvQueue.Columns("medical_record_no").HeaderText = "No. RM"
            If dgvQueue.Columns.Contains("clinic_name") Then dgvQueue.Columns("clinic_name").HeaderText = "Poli"
            If dgvQueue.Columns.Contains("payer_type") Then dgvQueue.Columns("payer_type").HeaderText = "Penjamin"
            For Each columnName As String In New String() {"total_bill", "patient_amount"}
                If dgvQueue.Columns.Contains(columnName) Then dgvQueue.Columns(columnName).DefaultCellStyle.Format = "N0"
            Next
        End Sub

        Private Async Sub QueueSelectionChanged(sender As Object, e As EventArgs)
            If loading OrElse loadingInvoice Then Return
            Dim row = FormatHelper.SelectedDataRow(dgvQueue)
            If row Is Nothing Then Return
            Dim id = FormatHelper.SafeGuid(row, "registration_id")
            If Not id.HasValue Then Return
            If id = selectedRegistrationId Then Return
            Await LoadInvoiceAsync(row, id.Value)
        End Sub

        Private Async Function LoadInvoiceAsync(row As DataRow, registrationId As Guid) As Task
            loadingInvoice = True
            dtpDate.Enabled = False
            dgvQueue.Enabled = False
            btnProcess.Enabled = False
            Try
                selectedRegistrationId = registrationId
                selectedRowSnapshot = row.Table.Clone().NewRow()
                For Each column As DataColumn In row.Table.Columns
                    selectedRowSnapshot(column.ColumnName) = row(column.ColumnName)
                Next
                currentReceipt = Nothing
                Dim receipt = Await ServiceHub.Billing.RefreshInvoiceAsync(registrationId)
                If IsDisposed OrElse Disposing Then Return
                currentReceipt = receipt
                PopulateInvoice(row, currentReceipt)
            Catch ex As Exception
                ClearInvoice()
                UiFactory.ShowError(Me, ex)
            Finally
                loadingInvoice = False
                If Not IsDisposed Then
                    dgvQueue.Enabled = True
                    dtpDate.Enabled = True
                End If
            End Try
        End Function

        Private Sub PopulateInvoice(row As DataRow, receipt As PaymentReceipt)
            lblPatientHeader.Text = FormatHelper.SafeString(row, "queue_label") & "  •  " & FormatHelper.SafeString(row, "patient_name")
            lblPatientDetail.Text = "RM " & FormatHelper.SafeString(row, "medical_record_no") &
                "  |  " & FormatHelper.SafeString(row, "clinic_name") &
                "  |  Dokter " & FormatHelper.SafeString(row, "doctor_name") &
                "  |  " & receipt.InvoiceNo
            lblPayer.Text = receipt.PayerType
            lblRegistrationFee.Text = FormatHelper.Rupiah(receipt.RegistrationFee)
            lblConsultationFee.Text = FormatHelper.Rupiah(receipt.ConsultationFee)
            lblActionFee.Text = FormatHelper.Rupiah(receipt.ActionFee)
            lblMedicineFee.Text = FormatHelper.Rupiah(receipt.MedicineFee)
            lblTotalBill.Text = FormatHelper.Rupiah(receipt.TotalBill)
            lblPatientAmount.Text = FormatHelper.Rupiah(receipt.PatientAmount)

            Dim isBpjs = receipt.BpjsCovered
            If isBpjs Then
                cboPaymentMethod.SelectedItem = "BPJS"
                cboPaymentMethod.Enabled = False
                txtAmountPaid.Text = "0"
                txtAmountPaid.Enabled = False
            Else
                cboPaymentMethod.Enabled = True
                If cboPaymentMethod.SelectedItem Is Nothing OrElse String.Equals(Convert.ToString(cboPaymentMethod.SelectedItem, CultureInfo.InvariantCulture), "BPJS", StringComparison.OrdinalIgnoreCase) Then
                    cboPaymentMethod.SelectedItem = "TUNAI"
                End If
                txtAmountPaid.Enabled = True
                txtAmountPaid.Text = receipt.PatientAmount.ToString("0", CultureInfo.InvariantCulture)
            End If
            btnProcess.Text = If(isBpjs, "Selesaikan Layanan BPJS", "Selesaikan Pembayaran")
            btnProcess.Enabled = True
            btnPrint.Enabled = lastPrintableReceipt IsNot Nothing OrElse
                               receipt.PaymentStatus = "LUNAS" OrElse
                               receipt.PaymentStatus = "DITANGGUNG_BPJS"
            UpdateChange()
        End Sub

        Private Sub PaymentInputChanged(sender As Object, e As EventArgs)
            UpdateChange()
        End Sub

        Private Sub UpdateChange()
            If currentReceipt Is Nothing Then
                lblChange.Text = FormatHelper.Rupiah(0D)
                Return
            End If
            Dim paid = ParseAmount(txtAmountPaid.Text)
            Dim change = Math.Max(paid - currentReceipt.PatientAmount, 0D)
            lblChange.Text = FormatHelper.Rupiah(change)
            lblChange.ForeColor = If(paid >= currentReceipt.PatientAmount, Theme.Success, Theme.Warning)
        End Sub

        Private Shared Function ParseAmount(text As String) As Decimal
            Dim normalized = If(text, String.Empty).Trim().Replace("Rp", String.Empty, StringComparison.OrdinalIgnoreCase).Replace(".", String.Empty).Replace(",", ".")
            Dim value As Decimal
            If Decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, value) Then Return Math.Max(value, 0D)
            Return 0D
        End Function

        Private Async Sub btnProcess_Click(sender As Object, e As EventArgs) Handles btnProcess.Click
            If Not selectedRegistrationId.HasValue OrElse currentReceipt Is Nothing OrElse processing OrElse loadingInvoice Then Return
            Dim isBpjs = currentReceipt.BpjsCovered
            Dim method = If(isBpjs, "BPJS", Convert.ToString(cboPaymentMethod.SelectedItem, CultureInfo.InvariantCulture))
            If String.IsNullOrWhiteSpace(method) Then
                MessageBox.Show(Me, "Pilih metode pembayaran.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Dim amount = If(isBpjs, 0D, ParseAmount(txtAmountPaid.Text))
            If Not isBpjs AndAlso amount < currentReceipt.PatientAmount Then
                MessageBox.Show(Me, "Jumlah pembayaran kurang dari beban pasien.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Dim message = lblPatientHeader.Text & Environment.NewLine & If(isBpjs,
                             "Konfirmasi penyelesaian layanan yang ditanggung BPJS?",
                             "Konfirmasi pembayaran " & FormatHelper.Rupiah(currentReceipt.PatientAmount) & " melalui " & method & "?")
            processing = True
            If MessageBox.Show(Me, message, "Konfirmasi Kasir", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
                processing = False
                Return
            End If

            Enabled = False
            btnProcess.Enabled = False
            Try
                currentReceipt = Await ServiceHub.Billing.FinalizeAsync(selectedRegistrationId.Value, method, amount)
                lastPrintableReceipt = currentReceipt
                lastPrintableRow = selectedRowSnapshot
                selectedRegistrationId = Nothing
                currentReceipt = Nothing
                selectedRowSnapshot = Nothing
                btnPrint.Enabled = True
                MessageBox.Show(Me,
                                If(isBpjs, "Layanan BPJS selesai dan bukti layanan siap dicetak.", "Pembayaran berhasil dan struk siap dicetak."),
                                "Transaksi Selesai",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)
                processing = False
                If IsDisposed Then Return
                Await RefreshDataAsync()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
                btnProcess.Enabled = selectedRegistrationId.HasValue AndAlso currentReceipt IsNot Nothing
            Finally
                processing = False
                If Not IsDisposed Then Enabled = True
            End Try
        End Sub

        Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
            Dim receipt = If(lastPrintableReceipt, currentReceipt)
            Dim row = If(lastPrintableRow, selectedRowSnapshot)
            If receipt Is Nothing OrElse row Is Nothing Then Return
            Dim data As New ReceiptPrintData() With {
                .InvoiceNo = receipt.InvoiceNo,
                .RegistrationCode = FormatHelper.SafeString(row, "registration_code"),
                .PatientName = FormatHelper.SafeString(row, "patient_name"),
                .MedicalRecordNo = FormatHelper.SafeString(row, "medical_record_no"),
                .ClinicName = FormatHelper.SafeString(row, "clinic_name"),
                .DoctorName = FormatHelper.SafeString(row, "doctor_name"),
                .PayerType = receipt.PayerType,
                .RegistrationFee = receipt.RegistrationFee,
                .ConsultationFee = receipt.ConsultationFee,
                .ActionFee = receipt.ActionFee,
                .MedicineFee = receipt.MedicineFee,
                .TotalBill = receipt.TotalBill,
                .PatientAmount = receipt.PatientAmount,
                .AmountPaid = receipt.AmountPaid,
                .ChangeAmount = receipt.ChangeAmount,
                .PaymentMethod = receipt.PaymentMethod,
                .PaymentStatus = receipt.PaymentStatus,
                .PaidAt = If(receipt.PaidAt.HasValue, receipt.PaidAt.Value.LocalDateTime, DateTime.Now)
            }
            PrintHelper.PreviewReceipt(Me, data)
        End Sub

        Private Sub ClearInvoice()
            selectedRegistrationId = Nothing
            currentReceipt = Nothing
            selectedRowSnapshot = Nothing
            lblPatientHeader.Text = "Belum ada pasien dipilih"
            lblPatientDetail.Text = "Pilih pasien untuk menghitung tagihan."
            lblPayer.Text = "-"
            lblRegistrationFee.Text = FormatHelper.Rupiah(0D)
            lblConsultationFee.Text = FormatHelper.Rupiah(0D)
            lblActionFee.Text = FormatHelper.Rupiah(0D)
            lblMedicineFee.Text = FormatHelper.Rupiah(0D)
            lblTotalBill.Text = FormatHelper.Rupiah(0D)
            lblPatientAmount.Text = FormatHelper.Rupiah(0D)
            txtAmountPaid.Clear()
            lblChange.Text = FormatHelper.Rupiah(0D)
            cboPaymentMethod.Enabled = True
            txtAmountPaid.Enabled = True
            btnProcess.Enabled = False
            btnPrint.Enabled = lastPrintableReceipt IsNot Nothing AndAlso lastPrintableRow IsNot Nothing
        End Sub

        Private Async Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click, dtpDate.ValueChanged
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

        Public Function CanLeaveWorkspace() As Boolean Implements IWorkspaceGuard.CanLeaveWorkspace
            If Not processing Then Return True
            MessageBox.Show(Me, "Transaksi sedang diproses. Tunggu hingga hasil diterima.", "Sedang memproses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return False
        End Function
    End Class
End Namespace
