Option Strict On
Option Explicit On
Option Infer On

Imports System.Globalization
Imports SingleFlowHospital.Helpers
Imports SingleFlowHospital.Services

Namespace Forms
    Partial Public Class PharmacyForm
        Implements IWorkspaceForm
        Implements IWorkspaceGuard

        Private ReadOnly syncTimer As New System.Windows.Forms.Timer() With {.Interval = AppConfig.AutoRefreshMilliseconds}
        Private loading As Boolean
        Private processing As Boolean
        Private loadingDetails As Boolean
        Private selectedRegistrationId As Guid?

        Public Sub New()
            InitializeComponent()
            components.Add(syncTimer)
            dtpDate.Value = Date.Today
            AddHandler dgvQueue.SelectionChanged, AddressOf QueueSelectionChanged
            AddHandler dgvStock.CellFormatting, AddressOf StockCellFormatting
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
                Return "Farmasi / E-Resep"
            End Get
        End Property

        Public Async Function RefreshDataAsync() As Task Implements IWorkspaceForm.RefreshDataAsync
            If loading OrElse loadingDetails OrElse processing OrElse IsDisposed Then Return
            Dim rowToLoad As DataRow = Nothing
            loading = True
            dtpDate.Enabled = False
            Try
                Dim queueTask = ServiceHub.Pharmacy.GetQueueAsync(dtpDate.Value.Date)
                Dim stockTask = ServiceHub.Pharmacy.GetStockAsync()
                Await Task.WhenAll(queueTask, stockTask)
                If IsDisposed OrElse Disposing Then Return

                Dim queueTable = queueTask.Result
                dgvQueue.DataSource = queueTable
                UiFactory.HideTechnicalColumns(dgvQueue)
                ConfigureQueueColumns()
                lblQueueCount.Text = queueTable.Rows.Count.ToString("N0", CultureInfo.GetCultureInfo("id-ID")) & " resep"

                dgvStock.DataSource = stockTask.Result
                UiFactory.HideTechnicalColumns(dgvStock)
                ConfigureStockColumns()
                lblLastSync.Text = "Sinkron " & DateTime.Now.ToString("HH:mm", CultureInfo.InvariantCulture)

                If queueTable.Rows.Count = 0 Then
                    ClearSelection()
                Else
                    Dim selectedIndex = FindQueueRowIndex(queueTable, selectedRegistrationId)
                    If selectedIndex < 0 Then
                        selectedIndex = 0
                        rowToLoad = queueTable.Rows(0)
                    End If
                    SelectQueueRow(selectedIndex)
                End If
            Finally
                loading = False
                If Not IsDisposed Then dtpDate.Enabled = True
            End Try

            If rowToLoad IsNot Nothing Then
                Dim registrationId = FormatHelper.SafeGuid(rowToLoad, "registration_id")
                If registrationId.HasValue Then Await LoadDetailsAsync(rowToLoad, registrationId.Value)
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
            If dgvQueue.Columns.Contains("doctor_name") Then dgvQueue.Columns("doctor_name").HeaderText = "Dokter"
            If dgvQueue.Columns.Contains("item_count") Then dgvQueue.Columns("item_count").HeaderText = "Item"
            If dgvQueue.Columns.Contains("medicine_total") Then
                dgvQueue.Columns("medicine_total").HeaderText = "Total"
                dgvQueue.Columns("medicine_total").DefaultCellStyle.Format = "N0"
            End If
            If dgvQueue.Columns.Contains("prescribed_at") Then dgvQueue.Columns("prescribed_at").DefaultCellStyle.Format = "dd/MM HH:mm"
        End Sub

        Private Sub ConfigureStockColumns()
            If dgvStock.Columns.Contains("code") Then dgvStock.Columns("code").HeaderText = "Kode"
            If dgvStock.Columns.Contains("name") Then dgvStock.Columns("name").HeaderText = "Nama Obat"
            If dgvStock.Columns.Contains("unit") Then dgvStock.Columns("unit").HeaderText = "Satuan"
            If dgvStock.Columns.Contains("stock") Then dgvStock.Columns("stock").HeaderText = "Stok"
            If dgvStock.Columns.Contains("minimum_stock") Then dgvStock.Columns("minimum_stock").HeaderText = "Minimum"
            If dgvStock.Columns.Contains("selling_price") Then
                dgvStock.Columns("selling_price").HeaderText = "Harga"
                dgvStock.Columns("selling_price").DefaultCellStyle.Format = "N0"
            End If
        End Sub

        Private Async Sub QueueSelectionChanged(sender As Object, e As EventArgs)
            If loading OrElse loadingDetails Then Return
            Dim row = FormatHelper.SelectedDataRow(dgvQueue)
            If row Is Nothing Then Return
            Dim registrationId = FormatHelper.SafeGuid(row, "registration_id")
            If Not registrationId.HasValue Then Return
            Await LoadDetailsAsync(row, registrationId.Value)
        End Sub

        Private Async Function LoadDetailsAsync(queueRow As DataRow, registrationId As Guid) As Task
            loadingDetails = True
            dtpDate.Enabled = False
            dgvQueue.Enabled = False
            btnProcess.Enabled = False
            Try
                selectedRegistrationId = registrationId
                lblPatientHeader.Text = FormatHelper.SafeString(queueRow, "queue_label") & "  •  " & FormatHelper.SafeString(queueRow, "patient_name")
                lblPatientDetail.Text = "RM " & FormatHelper.SafeString(queueRow, "medical_record_no") &
                    "  |  " & FormatHelper.SafeString(queueRow, "clinic_name") &
                    "  |  Dokter " & FormatHelper.SafeString(queueRow, "doctor_name")
                Dim details = Await ServiceHub.Pharmacy.GetDetailsAsync(registrationId)
                If IsDisposed OrElse Disposing Then Return
                dgvDetails.DataSource = details
                UiFactory.HideTechnicalColumns(dgvDetails)
                ConfigureDetailColumns()
                Dim total As Decimal
                For Each item As DataRow In details.Rows
                    total += FormatHelper.SafeDecimal(item, "subtotal")
                Next
                lblMedicineTotal.Text = "Total obat: " & FormatHelper.Rupiah(total)
                btnProcess.Enabled = details.Rows.Count > 0
            Catch ex As Exception
                ClearSelection()
                UiFactory.ShowError(Me, ex)
            Finally
                loadingDetails = False
                If Not IsDisposed Then
                    dgvQueue.Enabled = True
                    dtpDate.Enabled = True
                End If
            End Try
        End Function

        Private Sub ConfigureDetailColumns()
            If dgvDetails.Columns.Contains("code") Then dgvDetails.Columns("code").HeaderText = "Kode"
            If dgvDetails.Columns.Contains("name") Then dgvDetails.Columns("name").HeaderText = "Obat"
            If dgvDetails.Columns.Contains("dosage") Then dgvDetails.Columns("dosage").HeaderText = "Dosis"
            If dgvDetails.Columns.Contains("frequency") Then dgvDetails.Columns("frequency").HeaderText = "Frekuensi"
            If dgvDetails.Columns.Contains("duration_days") Then dgvDetails.Columns("duration_days").HeaderText = "Hari"
            If dgvDetails.Columns.Contains("quantity") Then dgvDetails.Columns("quantity").HeaderText = "Jumlah"
            If dgvDetails.Columns.Contains("unit_price") Then
                dgvDetails.Columns("unit_price").HeaderText = "Harga"
                dgvDetails.Columns("unit_price").DefaultCellStyle.Format = "N0"
            End If
            If dgvDetails.Columns.Contains("subtotal") Then
                dgvDetails.Columns("subtotal").HeaderText = "Subtotal"
                dgvDetails.Columns("subtotal").DefaultCellStyle.Format = "N0"
            End If
        End Sub

        Private Sub ClearSelection()
            selectedRegistrationId = Nothing
            lblPatientHeader.Text = "Belum ada resep dipilih"
            lblPatientDetail.Text = "Pilih pasien dari antrean untuk melihat detail obat."
            lblMedicineTotal.Text = "Total obat: Rp0"
            dgvDetails.DataSource = Nothing
            btnProcess.Enabled = False
        End Sub

        Private Async Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click, dtpDate.ValueChanged
            Try
                Await RefreshDataAsync()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
            End Try
        End Sub

        Private Async Sub btnProcess_Click(sender As Object, e As EventArgs) Handles btnProcess.Click
            If Not selectedRegistrationId.HasValue OrElse processing OrElse loadingDetails Then Return
            processing = True
            If MessageBox.Show(Me,
                               lblPatientHeader.Text & Environment.NewLine & "Pastikan obat, dosis, dan jumlah telah diverifikasi. Serahkan obat dan teruskan pasien ke kasir?",
                               "Konfirmasi Penyerahan Obat",
                               MessageBoxButtons.YesNo,
                               MessageBoxIcon.Question) <> DialogResult.Yes Then
                processing = False
                Return
            End If
            Enabled = False
            btnProcess.Enabled = False
            Try
                Dim result = Await ServiceHub.Pharmacy.ProcessAsync(selectedRegistrationId.Value)
                If Not result.Success Then Throw New InvalidOperationException("Resep belum berhasil diproses.")
                MessageBox.Show(Me,
                                "Obat berhasil diserahkan. Stok telah dikurangi dan pasien diteruskan ke kasir.",
                                "Farmasi Selesai",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)
                ClearSelection()
                processing = False
                If IsDisposed Then Return
                Await RefreshDataAsync()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
                btnProcess.Enabled = selectedRegistrationId.HasValue
            Finally
                processing = False
                If Not IsDisposed Then Enabled = True
            End Try
        End Sub

        Private Sub StockCellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
            If e.RowIndex < 0 Then Return
            Dim row = TryCast(dgvStock.Rows(e.RowIndex).DataBoundItem, DataRowView)
            If row Is Nothing Then Return
            Dim stock = FormatHelper.SafeInteger(row.Row, "stock")
            Dim minimum = FormatHelper.SafeInteger(row.Row, "minimum_stock")
            If stock <= minimum Then
                e.CellStyle.BackColor = Color.FromArgb(254, 226, 226)
                e.CellStyle.ForeColor = Theme.Danger
                e.CellStyle.SelectionBackColor = Color.FromArgb(254, 202, 202)
                e.CellStyle.SelectionForeColor = Theme.Danger
            End If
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
