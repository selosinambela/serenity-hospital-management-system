Option Strict On
Option Explicit On
Option Infer On

Imports System.Data
Imports System.Globalization
Imports System.Linq
Imports SingleFlowHospital.Helpers
Imports SingleFlowHospital.Services

Namespace Forms
    Partial Public Class ReportsForm
        Implements IWorkspaceForm

        Private reportTable As DataTable
        Private clinicsLoaded As Boolean
        Private loading As Boolean

        Public Sub New()
            InitializeComponent()
            dtpFrom.Value = New Date(Date.Today.Year, Date.Today.Month, 1)
            dtpTo.Value = Date.Today
        End Sub

        Public ReadOnly Property WorkspaceTitle As String Implements IWorkspaceForm.WorkspaceTitle
            Get
                Return "Laporan dan Ekspor"
            End Get
        End Property

        Public Async Function RefreshDataAsync() As Task Implements IWorkspaceForm.RefreshDataAsync
            If loading OrElse IsDisposed Then Return
            If dtpFrom.Value.Date > dtpTo.Value.Date Then Throw New ArgumentException("Tanggal awal tidak boleh lebih besar dari tanggal akhir.")
            loading = True
            Try
                If Not clinicsLoaded Then
                    Dim clinics = Await ServiceHub.MasterData.GetClinicsAsync(False)
                    If IsDisposed OrElse Disposing Then Return
                    UiFactory.FillComboFromTable(cboClinic, clinics, "name", "id", True)
                    clinicsLoaded = True
                End If
                Dim clinicId = SelectedClinicId()
                If String.Equals(Convert.ToString(cboReportType.SelectedItem, CultureInfo.InvariantCulture), "Pembayaran", StringComparison.OrdinalIgnoreCase) Then
                    reportTable = Await ServiceHub.Reports.GetPaymentReportAsync(dtpFrom.Value.Date, dtpTo.Value.Date, clinicId)
                Else
                    reportTable = Await ServiceHub.Reports.GetRegistrationReportAsync(dtpFrom.Value.Date, dtpTo.Value.Date, clinicId)
                End If
                If IsDisposed OrElse Disposing Then Return
                dgvReport.DataSource = reportTable
                UiFactory.HideTechnicalColumns(dgvReport)
                ConfigureColumns()
                ApplySearch()
            Finally
                loading = False
            End Try
        End Function

        Private Function SelectedClinicId() As Guid?
            If cboClinic.SelectedValue Is Nothing OrElse cboClinic.SelectedValue Is DBNull.Value Then Return Nothing
            Dim id As Guid
            If Guid.TryParse(Convert.ToString(cboClinic.SelectedValue, CultureInfo.InvariantCulture), id) Then Return id
            Return Nothing
        End Function

        Private Sub ConfigureColumns()
            For Each column As DataGridViewColumn In dgvReport.Columns
                Dim name = column.Name.ToLowerInvariant()
                column.HeaderText = CultureInfo.GetCultureInfo("id-ID").TextInfo.ToTitleCase(name.Replace("_", " "))
                If name.Contains("fee") OrElse name.Contains("amount") OrElse name.Contains("total") Then
                    column.DefaultCellStyle.Format = "N0"
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                ElseIf name = "service_date" Then
                    column.DefaultCellStyle.Format = "dd/MM/yyyy"
                ElseIf name.EndsWith("_at", StringComparison.Ordinal) Then
                    column.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm"
                End If
            Next
        End Sub

        Private Sub ApplySearch()
            If reportTable Is Nothing Then Return
            Dim term = UiFactory.EscapeFilterText(txtSearch.Text.Trim())
            Dim view = reportTable.DefaultView
            If term.Length = 0 Then
                view.RowFilter = String.Empty
            Else
                Dim clauses = reportTable.Columns.Cast(Of DataColumn)().
                    Select(Function(column) "Convert([" & column.ColumnName.Replace("]", "]]", StringComparison.Ordinal) & "], 'System.String') LIKE '%" & term & "%'" ).
                    ToArray()
                view.RowFilter = If(clauses.Length = 0, String.Empty, String.Join(" OR ", clauses))
            End If
            UpdateMetrics(view.ToTable())
        End Sub

        Private Sub UpdateMetrics(visibleTable As DataTable)
            lblRecordCount.Text = visibleTable.Rows.Count.ToString("N0", CultureInfo.GetCultureInfo("id-ID"))
            Dim totalService = SumColumn(visibleTable, "total_bill")
            Dim patientValue = SumColumn(visibleTable, "patient_amount")
            If totalService = 0D AndAlso visibleTable.Columns.Contains("registration_fee") Then
                totalService = SumColumn(visibleTable, "registration_fee")
            End If
            Dim bpjsValue As Decimal
            If visibleTable.Columns.Contains("bpjs_covered") Then
                For Each row As DataRow In visibleTable.Rows
                    Dim covered As Boolean
                    Boolean.TryParse(FormatHelper.SafeString(row, "bpjs_covered"), covered)
                    If covered Then bpjsValue += FormatHelper.SafeDecimal(row, "total_bill")
                Next
            ElseIf visibleTable.Columns.Contains("payer_type") Then
                For Each row As DataRow In visibleTable.Rows
                    If FormatHelper.SafeString(row, "payer_type") = "BPJS" Then bpjsValue += FormatHelper.SafeDecimal(row, "total_bill")
                Next
            End If
            lblTotalService.Text = FormatHelper.Rupiah(totalService)
            lblPatientRevenue.Text = FormatHelper.Rupiah(patientValue)
            lblBpjsValue.Text = FormatHelper.Rupiah(bpjsValue)
        End Sub

        Private Shared Function SumColumn(table As DataTable, columnName As String) As Decimal
            If Not table.Columns.Contains(columnName) Then Return 0D
            Dim result As Decimal
            For Each row As DataRow In table.Rows
                result += FormatHelper.SafeDecimal(row, columnName)
            Next
            Return result
        End Function

        Private Async Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click, cboReportType.SelectionChangeCommitted, cboClinic.SelectionChangeCommitted
            Try
                Await RefreshDataAsync()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
            End Try
        End Sub

        Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
            ApplySearch()
        End Sub

        Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
            If reportTable Is Nothing OrElse reportTable.DefaultView.Count = 0 Then
                MessageBox.Show(Me, "Tidak ada data untuk diekspor.", "Ekspor CSV", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Using dialog As New SaveFileDialog() With {
                .Filter = "CSV UTF-8 (*.csv)|*.csv",
                .FileName = "laporan_" & Convert.ToString(cboReportType.SelectedItem, CultureInfo.InvariantCulture).ToLowerInvariant() & "_" & DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) & ".csv",
                .AddExtension = True,
                .DefaultExt = "csv"
            }
                If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
                Try
                    CsvExportHelper.Export(reportTable.DefaultView.ToTable(), dialog.FileName)
                    MessageBox.Show(Me, "Laporan berhasil diekspor ke:" & Environment.NewLine & dialog.FileName, "Ekspor CSV", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As Exception
                    UiFactory.ShowError(Me, ex)
                End Try
            End Using
        End Sub
    End Class
End Namespace
