Option Strict On
Option Explicit On
Option Infer On

Imports System.Data
Imports System.Globalization
Imports System.Linq
Imports SingleFlowHospital.Helpers
Imports SingleFlowHospital.Models
Imports SingleFlowHospital.Services

Namespace Forms
    Partial Public Class MasterDataForm
        Implements IWorkspaceForm

        Private NotInheritable Class EntityChoice
            Public Sub New(kind As MasterEntityKind, text As String)
                Me.Kind = kind
                Me.Text = text
            End Sub
            Public ReadOnly Property Kind As MasterEntityKind
            Public ReadOnly Property Text As String
            Public Overrides Function ToString() As String
                Return Text
            End Function
        End Class

        Private currentTable As DataTable
        Private loading As Boolean
        Private editing As Boolean

        Public Sub New()
            InitializeComponent()
            cboEntity.Items.AddRange(New Object() {
                New EntityChoice(MasterEntityKind.Poliklinik, "Poliklinik"),
                New EntityChoice(MasterEntityKind.Dokter, "Dokter"),
                New EntityChoice(MasterEntityKind.JadwalDokter, "Jadwal Dokter"),
                New EntityChoice(MasterEntityKind.Pasien, "Pasien"),
                New EntityChoice(MasterEntityKind.Obat, "Obat"),
                New EntityChoice(MasterEntityKind.TindakanMedis, "Tindakan Medis"),
                New EntityChoice(MasterEntityKind.Pengguna, "Pengguna")
            })
            cboEntity.SelectedIndex = 0
            AddHandler dgvData.CellDoubleClick, AddressOf GridDoubleClick
        End Sub

        Public ReadOnly Property WorkspaceTitle As String Implements IWorkspaceForm.WorkspaceTitle
            Get
                Return "Master Data"
            End Get
        End Property

        Private ReadOnly Property SelectedKind As MasterEntityKind
            Get
                Dim choice = TryCast(cboEntity.SelectedItem, EntityChoice)
                If choice Is Nothing Then Return MasterEntityKind.Poliklinik
                Return choice.Kind
            End Get
        End Property

        Public Async Function RefreshDataAsync() As Task Implements IWorkspaceForm.RefreshDataAsync
            If loading OrElse IsDisposed Then Return
            loading = True
            cboEntity.Enabled = False
            btnAdd.Enabled = False
            btnEdit.Enabled = False
            btnDelete.Enabled = False
            Try
                currentTable = Await ServiceHub.MasterData.GetEntityTableAsync(SelectedKind)
                If IsDisposed OrElse Disposing Then Return
                dgvData.DataSource = currentTable
                ApplyGridPresentation()
                ApplySearchFilter()
                lblDescription.Text = DescriptionFor(SelectedKind)
            Finally
                loading = False
                If Not IsDisposed Then
                    cboEntity.Enabled = True
                    btnAdd.Enabled = True
                    btnEdit.Enabled = True
                    btnDelete.Enabled = True
                End If
            End Try
        End Function

        Private Sub ApplyGridPresentation()
            UiFactory.HideTechnicalColumns(dgvData)
            For Each column As DataGridViewColumn In dgvData.Columns
                column.HeaderText = HeaderText(column.Name)
                Dim name = column.Name.ToLowerInvariant()
                If name.Contains("fee") OrElse name.Contains("price") OrElse name.Contains("total") Then
                    column.DefaultCellStyle.Format = "N0"
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                ElseIf name.Contains("date") AndAlso Not name.Contains("updated") AndAlso Not name.Contains("created") Then
                    column.DefaultCellStyle.Format = "dd/MM/yyyy"
                ElseIf name.EndsWith("_at", StringComparison.Ordinal) Then
                    column.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm"
                End If
            Next
        End Sub

        Private Shared Function HeaderText(name As String) As String
            Dim mappings As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase) From {
                {"code", "Kode"}, {"name", "Nama"}, {"full_name", "Nama Lengkap"}, {"username", "Username"},
                {"role", "Peran"}, {"active", "Aktif"}, {"queue_prefix", "Prefix Antrean"},
                {"registration_fee", "Biaya Daftar"}, {"consultation_fee", "Biaya Konsultasi"},
                {"consultation_fee_override", "Override Konsultasi"}, {"clinic_name", "Poliklinik"},
                {"sip_number", "Nomor SIP"}, {"specialization", "Spesialisasi"}, {"doctor_name", "Dokter"},
                {"schedule_date", "Tanggal"}, {"start_time", "Mulai"}, {"end_time", "Selesai"},
                {"daily_quota", "Kuota"}, {"booked_count", "Terpesan"}, {"remaining_quota", "Sisa Kuota"},
                {"medical_record_no", "No. RM"}, {"national_id", "NIK"}, {"birth_date", "Tanggal Lahir"},
                {"gender", "JK"}, {"address", "Alamat"}, {"phone", "Telepon"}, {"email", "Email"},
                {"bpjs_card_no", "No. BPJS"}, {"bpjs_status", "Status BPJS"}, {"unit", "Satuan"},
                {"stock", "Stok"}, {"minimum_stock", "Stok Minimum"}, {"selling_price", "Harga Jual"},
                {"price", "Tarif"}, {"created_at", "Dibuat"}, {"updated_at", "Diubah"}
            }
            Dim result As String = Nothing
            If mappings.TryGetValue(name, result) Then Return result
            Return CultureInfo.GetCultureInfo("id-ID").TextInfo.ToTitleCase(name.Replace("_", " "))
        End Function

        Private Shared Function DescriptionFor(kind As MasterEntityKind) As String
            Select Case kind
                Case MasterEntityKind.Poliklinik : Return "Kelola poli, prefix antrean, serta tarif dasar pendaftaran dan konsultasi."
                Case MasterEntityKind.Dokter : Return "Kelola dokter, SIP, spesialisasi, poli, serta tarif konsultasi khusus."
                Case MasterEntityKind.JadwalDokter : Return "Kelola seluruh jadwal harian dan kuota dokter. Gunakan pencarian untuk menyaring data."
                Case MasterEntityKind.Pasien : Return "Kelola identitas pasien, nomor rekam medis, kontak, dan status BPJS."
                Case MasterEntityKind.Obat : Return "Kelola katalog obat, stok minimum, stok berjalan, satuan, dan harga jual."
                Case MasterEntityKind.TindakanMedis : Return "Kelola tindakan medis dan tarif yang otomatis masuk ke tagihan."
                Case MasterEntityKind.Pengguna : Return "Kelola akun aplikasi dan pembatasan akses berbasis peran."
                Case Else : Return "Kelola master data rumah sakit."
            End Select
        End Function

        Private Async Sub cboEntity_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboEntity.SelectionChangeCommitted
            txtSearch.Clear()
            Try
                Await RefreshDataAsync()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
            End Try
        End Sub

        Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
            ApplySearchFilter()
        End Sub

        Private Sub ApplySearchFilter()
            If currentTable Is Nothing Then Return
            Dim view = currentTable.DefaultView
            Dim term = UiFactory.EscapeFilterText(txtSearch.Text.Trim())
            If term.Length = 0 Then
                view.RowFilter = String.Empty
            Else
                Dim clauses = currentTable.Columns.Cast(Of DataColumn)().
                    Select(Function(column) "Convert([" & column.ColumnName.Replace("]", "]]", StringComparison.Ordinal) & "], 'System.String') LIKE '%" & term & "%'" ).
                    ToArray()
                view.RowFilter = If(clauses.Length = 0, String.Empty, String.Join(" OR ", clauses))
            End If
            lblRecordCount.Text = view.Count.ToString("N0", CultureInfo.GetCultureInfo("id-ID")) & " data"
        End Sub

        Private Async Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
            Try
                Await RefreshDataAsync()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
            End Try
        End Sub

        Private Async Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
            Await OpenEditorAsync(Nothing)
        End Sub

        Private Async Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
            Await OpenEditorAsync(FormatHelper.SelectedDataRow(dgvData))
        End Sub

        Private Async Sub GridDoubleClick(sender As Object, e As DataGridViewCellEventArgs)
            If e.RowIndex < 0 Then Return
            Await OpenEditorAsync(FormatHelper.SelectedDataRow(dgvData))
        End Sub

        Private Async Function OpenEditorAsync(existing As DataRow) As Task
            If loading OrElse editing Then Return
            editing = True
            Dim kind = SelectedKind
            Try
                Dim clinicTask = ServiceHub.MasterData.GetClinicsAsync(False)
                Dim doctorTask = ServiceHub.MasterData.GetDoctorsAsync(False)
                Await Task.WhenAll(clinicTask, doctorTask)
                If IsDisposed Then Return
                Dim id As Guid? = Nothing
                If existing IsNot Nothing Then id = ValidationHelper.ToGuid(existing("id"), "ID")
                Dim savedId As Guid?
                Using dialog As New MasterEditorDialog(kind, existing, clinicTask.Result, doctorTask.Result,
                    Function(values) ServiceHub.MasterData.SaveEntityAsync(kind, id, values))
                    If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
                    savedId = dialog.SavedId
                End Using
                txtSearch.Clear()
                Try
                    Await RefreshDataAsync()
                    If IsDisposed Then Return
                    For Each row As DataGridViewRow In dgvData.Rows
                        Dim data = TryCast(row.DataBoundItem, DataRowView)
                        If data IsNot Nothing AndAlso ValidationHelper.ToGuid(data("id"), "ID") = savedId Then
                            dgvData.ClearSelection()
                            row.Selected = True
                            dgvData.FirstDisplayedScrollingRowIndex = row.Index
                            Exit For
                        End If
                    Next
                Catch ex As Exception
                    MessageBox.Show(Me, "Data sudah tersimpan di database, tetapi daftar belum dapat dimuat ulang. Tekan Muat Ulang. " & ex.Message,
                                    "Master Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
            Finally
                editing = False
            End Try
        End Function

        Private Async Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
            Dim row = FormatHelper.SelectedDataRow(dgvData)
            If row Is Nothing Then
                MessageBox.Show(Me, "Pilih data yang akan dihapus.", "Master Data", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim id = ValidationHelper.ToGuid(row("id"), "ID")
            Dim label = FirstNonEmpty(row, "name", "full_name", "doctor_name", "username", "code", "medical_record_no")
            If MessageBox.Show(Me,
                               "Hapus data " & If(label.Length = 0, id.ToString("D"), "'" & label & "'") & "? Data yang sudah dipakai transaksi mungkin tidak dapat dihapus.",
                               "Konfirmasi Hapus",
                               MessageBoxButtons.YesNo,
                               MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            Try
                Await ServiceHub.MasterData.DeleteEntityAsync(SelectedKind, id)
                MessageBox.Show(Me, "Data berhasil dihapus.", "Master Data", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Await RefreshDataAsync()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
            End Try
        End Sub

        Private Shared Function FirstNonEmpty(row As DataRow, ParamArray columns As String()) As String
            For Each column In columns
                Dim value = FormatHelper.SafeString(row, column)
                If value.Length > 0 Then Return value
            Next
            Return String.Empty
        End Function
    End Class
End Namespace
