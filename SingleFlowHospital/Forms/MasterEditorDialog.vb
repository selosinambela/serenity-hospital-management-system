Option Strict On
Option Explicit On
Option Infer On

Imports System.Globalization
Imports System.Linq
Imports SingleFlowHospital.Helpers
Imports SingleFlowHospital.Models

Namespace Forms
    Partial Public Class MasterEditorDialog
        Private ReadOnly kind As MasterEntityKind
        Private ReadOnly existing As DataRow
        Private ReadOnly clinics As DataTable
        Private ReadOnly doctors As DataTable
        Private ReadOnly editors As New Dictionary(Of String, Control)(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly definitions As New List(Of EditorFieldDefinition)()
        Private ReadOnly persist As Func(Of IDictionary(Of String, Object), Task(Of Guid?))
        Private saving As Boolean
        Public ReadOnly Property SavedId As Guid?

        Public Sub New(entityKind As MasterEntityKind, existingRow As DataRow, clinicTable As DataTable, doctorTable As DataTable,
                       Optional saveAsync As Func(Of IDictionary(Of String, Object), Task(Of Guid?)) = Nothing)
            InitializeComponent()
            kind = entityKind
            existing = existingRow
            clinics = clinicTable
            doctors = doctorTable
            persist = saveAsync
            lblTitle.Text = If(existing Is Nothing, "Tambah ", "Ubah ") & EntityTitle(kind)
            lblSubtitle.Text = If(existing Is Nothing,
                                  "Buat data baru. Kolom bertanda * wajib diisi.",
                                  "Perbarui data terpilih. Kolom bertanda * wajib diisi.")
            BuildDefinitions()
            BuildEditorControls()
        End Sub

        Public ReadOnly Property Values As IDictionary(Of String, Object)
            Get
                Return BuildValues()
            End Get
        End Property

        Private Shared Function EntityTitle(value As MasterEntityKind) As String
            Select Case value
                Case MasterEntityKind.Poliklinik : Return "Poliklinik"
                Case MasterEntityKind.Dokter : Return "Dokter"
                Case MasterEntityKind.JadwalDokter : Return "Jadwal Dokter"
                Case MasterEntityKind.Pasien : Return "Pasien"
                Case MasterEntityKind.Obat : Return "Obat"
                Case MasterEntityKind.TindakanMedis : Return "Tindakan Medis"
                Case MasterEntityKind.Pengguna : Return "Pengguna"
                Case Else : Return "Data"
            End Select
        End Function

        Private Sub BuildDefinitions()
            Select Case kind
                Case MasterEntityKind.Poliklinik
                    AddText("code", "Kode", True, 12)
                    AddText("name", "Nama Poliklinik", True, 100)
                    AddText("queue_prefix", "Prefix Antrean", True, 5)
                    AddDecimal("registration_fee", "Biaya Pendaftaran", True)
                    AddDecimal("consultation_fee", "Biaya Konsultasi", True)
                    AddBoolean("active", "Aktif")
                Case MasterEntityKind.Dokter
                    AddLookup("poliklinik_id", "Poliklinik", clinics, "name", True)
                    AddText("code", "Kode Dokter", True, 20)
                    AddText("full_name", "Nama Lengkap", True, 150)
                    AddText("sip_number", "Nomor SIP", True, 80)
                    AddText("specialization", "Spesialisasi", True, 100)
                    AddDecimal("consultation_fee_override", "Tarif Khusus (0 = tarif poli)", False)
                    AddBoolean("active", "Aktif")
                Case MasterEntityKind.JadwalDokter
                    AddLookup("dokter_id", "Dokter", doctors, "full_name", True)
                    AddDate("schedule_date", "Tanggal", True)
                    AddTime("start_time", "Jam Mulai", True)
                    AddTime("end_time", "Jam Selesai", True)
                    AddInteger("daily_quota", "Kuota Harian", True)
                    AddBoolean("active", "Aktif")
                Case MasterEntityKind.Pasien
                    If existing IsNot Nothing Then AddText("medical_record_no", "Nomor Rekam Medis", True, 30)
                    AddText("national_id", "NIK", True, 16)
                    AddText("full_name", "Nama Lengkap", True, 150)
                    AddDate("birth_date", "Tanggal Lahir", True)
                    AddChoice("gender", "Jenis Kelamin", New String() {"L", "P"}, True)
                    AddMultiline("address", "Alamat", True, 300)
                    AddText("phone", "Telepon", False, 30)
                    AddText("email", "Email", False, 120)
                    AddText("bpjs_card_no", "Nomor Kartu BPJS", False, 13)
                    AddChoice("bpjs_status", "Status BPJS", New String() {"BELUM_DIVERIFIKASI", "AKTIF", "TIDAK_AKTIF"}, True)
                Case MasterEntityKind.Obat
                    AddText("code", "Kode Obat", True, 30)
                    AddText("name", "Nama Obat", True, 150)
                    AddText("unit", "Satuan", True, 30)
                    AddInteger("stock", "Stok", True)
                    AddInteger("minimum_stock", "Stok Minimum", True)
                    AddDecimal("selling_price", "Harga Jual", True)
                    AddBoolean("active", "Aktif")
                Case MasterEntityKind.TindakanMedis
                    AddText("code", "Kode Tindakan", True, 20)
                    AddText("name", "Nama Tindakan", True, 150)
                    AddDecimal("price", "Tarif", True)
                    AddBoolean("active", "Aktif")
                Case MasterEntityKind.Pengguna
                    AddText("username", "Username", True, 50)
                    AddText("full_name", "Nama Lengkap", True, 150)
                    AddChoice("role", "Peran", New String() {"ADMIN_LOKET", "DOKTER_POLI", "APOTEKER", "KASIR"}, True)
                    definitions.Add(New EditorFieldDefinition() With {.Key = "password", .Label = If(existing Is Nothing, "Password", "Password Baru (opsional)"), .FieldType = EditorFieldType.Password, .Required = existing Is Nothing, .MaxLength = 100})
                    AddLookup("dokter_id", "Tautan Dokter", doctors, "full_name", False, True)
                    AddBoolean("active", "Aktif")
            End Select
        End Sub

        Private Sub BuildEditorControls()
            pnlFields.SuspendLayout()
            Try
                Dim rowIndex As Integer
                For Each definition In definitions
                    pnlFields.RowCount += 1
                    pnlFields.RowStyles.Add(New RowStyle(SizeType.AutoSize))
                    Dim label = UiFactory.CreateLabel(definition.Label & If(definition.Required, " *", String.Empty), definition.Required)
                    label.Dock = DockStyle.Fill
                    label.TextAlign = ContentAlignment.MiddleLeft
                    label.Margin = New Padding(3, 9, 10, 8)
                    Dim editor = CreateEditor(definition)
                    editor.Dock = If(TypeOf editor Is CheckBox, DockStyle.Left, DockStyle.Top)
                    editor.Margin = New Padding(3, 4, 3, 8)
                    editor.Tag = definition.Key
                    editors(definition.Key) = editor
                    pnlFields.Controls.Add(label, 0, rowIndex)
                    pnlFields.Controls.Add(editor, 1, rowIndex)
                    rowIndex += 1
                Next
            Finally
                pnlFields.ResumeLayout(True)
            End Try
        End Sub

        Private Function CreateEditor(definition As EditorFieldDefinition) As Control
            Select Case definition.FieldType
                Case EditorFieldType.Text, EditorFieldType.MultilineText, EditorFieldType.Password
                    Dim box = UiFactory.CreateTextBox(definition.FieldType = EditorFieldType.MultilineText)
                    box.MaxLength = definition.MaxLength
                    box.Height = If(definition.FieldType = EditorFieldType.MultilineText, 82, 34)
                    If definition.FieldType = EditorFieldType.Password Then box.UseSystemPasswordChar = True
                    box.Text = ExistingText(definition.Key)
                    Return box
                Case EditorFieldType.IntegerNumber
                    Dim numeric As New NumericUpDown() With {.Minimum = 0D, .Maximum = 1000000000D, .DecimalPlaces = 0, .ThousandsSeparator = True, .Height = 34, .Font = Theme.FontBody}
                    If definition.Key = "daily_quota" Then numeric.Maximum = 500D
                    numeric.Value = Math.Min(Math.Max(ExistingDecimal(definition.Key), numeric.Minimum), numeric.Maximum)
                    Return numeric
                Case EditorFieldType.DecimalNumber
                    Dim numeric As New NumericUpDown() With {.Minimum = 0D, .Maximum = 1000000000000D, .DecimalPlaces = 2, .ThousandsSeparator = True, .Increment = 1000D, .Height = 34, .Font = Theme.FontBody}
                    numeric.Value = Math.Min(Math.Max(ExistingDecimal(definition.Key), numeric.Minimum), numeric.Maximum)
                    Return numeric
                Case EditorFieldType.DateValue
                    Dim picker As New DateTimePicker() With {.Format = DateTimePickerFormat.Custom, .CustomFormat = "dd MMMM yyyy", .Font = Theme.FontBody, .Height = 34}
                    picker.Value = ExistingDate(definition.Key)
                    Return picker
                Case EditorFieldType.TimeValue
                    Dim picker As New DateTimePicker() With {.Format = DateTimePickerFormat.Custom, .CustomFormat = "HH:mm", .ShowUpDown = True, .Font = Theme.FontBody, .Height = 34}
                    picker.Value = Date.Today.Add(ExistingTime(definition.Key))
                    Return picker
                Case EditorFieldType.BooleanValue
                    Dim check As New CheckBox() With {.Text = "Ya", .AutoSize = True, .Font = Theme.FontBody, .Checked = ExistingBoolean(definition.Key, True)}
                    Return check
                Case EditorFieldType.Choice
                    Dim combo = UiFactory.CreateComboBox()
                    combo.Items.AddRange(definition.Choices.Cast(Of Object)().ToArray())
                    Dim current = ExistingText(definition.Key)
                    combo.SelectedItem = If(current.Length > 0, current, If(combo.Items.Count > 0, combo.Items(0), Nothing))
                    Return combo
                Case EditorFieldType.Lookup
                    Dim combo = UiFactory.CreateComboBox()
                    Dim items As New List(Of LookupItem)()
                    If definition.AllowEmptyLookup Then items.Add(New LookupItem() With {.Id = Guid.Empty, .Display = "— Tidak ditautkan —"})
                    items.AddRange(definition.LookupItems)
                    combo.BindingContext = BindingContext
                    combo.DisplayMember = "Display"
                    combo.ValueMember = "Id"
                    combo.DataSource = items
                    Dim current = ExistingGuid(definition.Key)
                    If current.HasValue Then combo.SelectedValue = current.Value Else combo.SelectedIndex = If(items.Count > 0, 0, -1)
                    Return combo
                Case Else
                    Throw New ArgumentOutOfRangeException(NameOf(definition.FieldType))
            End Select
        End Function

        Private Function BuildValues() As IDictionary(Of String, Object)
            Dim result As New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase)
            For Each definition In definitions
                Dim editor = editors(definition.Key)
                Dim value = ReadValue(definition, editor)
                If definition.Required AndAlso IsEmptyValue(value) Then Throw New ArgumentException(definition.Label & " wajib diisi.")
                result(definition.Key) = value
            Next
            NormalizeAndValidate(result)
            Return result
        End Function

        Private Shared Function ReadValue(definition As EditorFieldDefinition, editor As Control) As Object
            Select Case definition.FieldType
                Case EditorFieldType.Text, EditorFieldType.MultilineText, EditorFieldType.Password
                    Dim text = DirectCast(editor, TextBox).Text.Trim()
                    Return If(text.Length = 0, Nothing, CType(text, Object))
                Case EditorFieldType.IntegerNumber
                    Return Decimal.ToInt32(DirectCast(editor, NumericUpDown).Value)
                Case EditorFieldType.DecimalNumber
                    Return DirectCast(editor, NumericUpDown).Value
                Case EditorFieldType.DateValue
                    Return DirectCast(editor, DateTimePicker).Value.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                Case EditorFieldType.TimeValue
                    Return DirectCast(editor, DateTimePicker).Value.ToString("HH:mm:ss", CultureInfo.InvariantCulture)
                Case EditorFieldType.BooleanValue
                    Return DirectCast(editor, CheckBox).Checked
                Case EditorFieldType.Choice
                    Return Convert.ToString(DirectCast(editor, ComboBox).SelectedItem, CultureInfo.InvariantCulture)
                Case EditorFieldType.Lookup
                    Dim raw = DirectCast(editor, ComboBox).SelectedValue
                    Dim id As Guid
                    If raw Is Nothing OrElse Not Guid.TryParse(Convert.ToString(raw, CultureInfo.InvariantCulture), id) OrElse id = Guid.Empty Then Return Nothing
                    Return id
                Case Else
                    Throw New ArgumentOutOfRangeException(NameOf(definition.FieldType))
            End Select
        End Function

        Private Sub NormalizeAndValidate(values As IDictionary(Of String, Object))
            If values.ContainsKey("code") AndAlso values("code") IsNot Nothing Then values("code") = Convert.ToString(values("code"), CultureInfo.InvariantCulture).Trim().ToUpperInvariant()
            If values.ContainsKey("queue_prefix") AndAlso values("queue_prefix") IsNot Nothing Then values("queue_prefix") = Convert.ToString(values("queue_prefix"), CultureInfo.InvariantCulture).Trim().ToUpperInvariant()
            If values.ContainsKey("username") AndAlso values("username") IsNot Nothing Then values("username") = Convert.ToString(values("username"), CultureInfo.InvariantCulture).Trim().ToLowerInvariant()

            If kind = MasterEntityKind.Pasien Then
                Dim birthDate As Date
                If Not Date.TryParseExact(Convert.ToString(values("birth_date"), CultureInfo.InvariantCulture), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, birthDate) Then
                    Throw New ArgumentException("Tanggal lahir tidak valid.")
                End If
                values("birth_date") = ValidationHelper.ValidateBirthDate(birthDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                values("national_id") = ValidationHelper.ValidateNik(Convert.ToString(values("national_id"), CultureInfo.InvariantCulture))
                Dim email = Convert.ToString(values("email"), CultureInfo.InvariantCulture)
                values("email") = If(email.Length = 0, Nothing, ValidationHelper.OptionalEmail(email))
                Dim bpjs = Convert.ToString(values("bpjs_card_no"), CultureInfo.InvariantCulture)
                values("bpjs_card_no") = If(bpjs.Length = 0, Nothing, ValidationHelper.ValidateBpjs(bpjs))
                If Convert.ToString(values("bpjs_status"), CultureInfo.InvariantCulture) = "AKTIF" AndAlso values("bpjs_card_no") Is Nothing Then
                    Throw New ArgumentException("Nomor kartu BPJS wajib diisi ketika status kepesertaan AKTIF.")
                End If
            ElseIf kind = MasterEntityKind.JadwalDokter Then
                Dim startText = Convert.ToString(values("start_time"), CultureInfo.InvariantCulture)
                Dim endText = Convert.ToString(values("end_time"), CultureInfo.InvariantCulture)
                Dim startValue As TimeSpan
                Dim endValue As TimeSpan
                If Not TimeSpan.TryParse(startText, CultureInfo.InvariantCulture, startValue) OrElse Not TimeSpan.TryParse(endText, CultureInfo.InvariantCulture, endValue) OrElse endValue <= startValue Then
                    Throw New ArgumentException("Jam selesai harus lebih besar dari jam mulai.")
                End If
                If Convert.ToInt32(values("daily_quota"), CultureInfo.InvariantCulture) <= 0 Then Throw New ArgumentException("Kuota harian harus lebih dari nol.")
            ElseIf kind = MasterEntityKind.Pengguna Then
                Dim password = Convert.ToString(values("password"), CultureInfo.InvariantCulture)
                If password.Length > 0 AndAlso password.Length < 8 Then Throw New ArgumentException("Password minimal 8 karakter.")
                If Convert.ToString(values("role"), CultureInfo.InvariantCulture) = "DOKTER_POLI" AndAlso values("dokter_id") Is Nothing Then
                    Throw New ArgumentException("Akun dokter wajib ditautkan ke master dokter.")
                End If
            End If

            If values.ContainsKey("consultation_fee_override") AndAlso Convert.ToDecimal(values("consultation_fee_override"), CultureInfo.InvariantCulture) = 0D Then
                values("consultation_fee_override") = Nothing
            End If
            If kind = MasterEntityKind.Pasien AndAlso existing Is Nothing Then values.Remove("medical_record_no")
        End Sub

        Private Shared Function IsEmptyValue(value As Object) As Boolean
            Return value Is Nothing OrElse value Is DBNull.Value OrElse (TypeOf value Is String AndAlso String.IsNullOrWhiteSpace(DirectCast(value, String)))
        End Function

        Private Async Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
            If saving Then Return
            Try
                Dim payload = Values
                saving = True
                btnSave.Enabled = False
                btnCancel.Enabled = False
                pnlFields.Enabled = False
                btnSave.Text = "Menyimpan..."
                If persist IsNot Nothing Then
                    _SavedId = Await persist(payload)
                    If Not SavedId.HasValue OrElse SavedId.Value = Guid.Empty Then
                        Throw New InvalidOperationException("Database belum mengonfirmasi penyimpanan data.")
                    End If
                End If
                saving = False
                DialogResult = DialogResult.OK
                Close()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
            Finally
                saving = False
                If Not IsDisposed Then
                    btnSave.Text = "Simpan"
                    btnSave.Enabled = True
                    btnCancel.Enabled = True
                    pnlFields.Enabled = True
                End If
            End Try
        End Sub

        Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
            If saving Then e.Cancel = True
            MyBase.OnFormClosing(e)
        End Sub

        Private Function ExistingText(key As String) As String
            If existing Is Nothing OrElse Not existing.Table.Columns.Contains(key) OrElse existing.IsNull(key) Then Return String.Empty
            Return Convert.ToString(existing(key), CultureInfo.InvariantCulture)
        End Function

        Private Function ExistingDecimal(key As String) As Decimal
            Dim text = ExistingText(key)
            Dim result As Decimal
            Decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, result)
            Return result
        End Function

        Private Function ExistingDate(key As String) As Date
            Dim value As Date
            If Date.TryParse(ExistingText(key), CultureInfo.InvariantCulture, DateTimeStyles.None, value) Then Return value.Date
            Return Date.Today
        End Function

        Private Function ExistingTime(key As String) As TimeSpan
            Dim value As TimeSpan
            If TimeSpan.TryParse(ExistingText(key), CultureInfo.InvariantCulture, value) Then Return value
            Return New TimeSpan(8, 0, 0)
        End Function

        Private Function ExistingBoolean(key As String, defaultValue As Boolean) As Boolean
            If existing Is Nothing OrElse Not existing.Table.Columns.Contains(key) OrElse existing.IsNull(key) Then Return defaultValue
            Dim result As Boolean
            If Boolean.TryParse(Convert.ToString(existing(key), CultureInfo.InvariantCulture), result) Then Return result
            Return defaultValue
        End Function

        Private Function ExistingGuid(key As String) As Guid?
            Dim value As Guid
            If Guid.TryParse(ExistingText(key), value) Then Return value
            Return Nothing
        End Function

        Private Shared Function ToLookup(table As DataTable, displayColumn As String) As IReadOnlyList(Of LookupItem)
            Return table.AsEnumerable().Select(Function(row) New LookupItem() With {
                .Id = ValidationHelper.ToGuid(row("id"), displayColumn),
                .Display = FormatHelper.SafeString(row, displayColumn)
            }).OrderBy(Function(item) item.Display).ToList()
        End Function

        Private Sub AddText(key As String, label As String, required As Boolean, maxLength As Integer)
            definitions.Add(New EditorFieldDefinition() With {.Key = key, .Label = label, .FieldType = EditorFieldType.Text, .Required = required, .MaxLength = maxLength})
        End Sub

        Private Sub AddMultiline(key As String, label As String, required As Boolean, maxLength As Integer)
            definitions.Add(New EditorFieldDefinition() With {.Key = key, .Label = label, .FieldType = EditorFieldType.MultilineText, .Required = required, .MaxLength = maxLength})
        End Sub

        Private Sub AddInteger(key As String, label As String, required As Boolean)
            definitions.Add(New EditorFieldDefinition() With {.Key = key, .Label = label, .FieldType = EditorFieldType.IntegerNumber, .Required = required})
        End Sub

        Private Sub AddDecimal(key As String, label As String, required As Boolean)
            definitions.Add(New EditorFieldDefinition() With {.Key = key, .Label = label, .FieldType = EditorFieldType.DecimalNumber, .Required = required})
        End Sub

        Private Sub AddDate(key As String, label As String, required As Boolean)
            definitions.Add(New EditorFieldDefinition() With {.Key = key, .Label = label, .FieldType = EditorFieldType.DateValue, .Required = required})
        End Sub

        Private Sub AddTime(key As String, label As String, required As Boolean)
            definitions.Add(New EditorFieldDefinition() With {.Key = key, .Label = label, .FieldType = EditorFieldType.TimeValue, .Required = required})
        End Sub

        Private Sub AddBoolean(key As String, label As String)
            definitions.Add(New EditorFieldDefinition() With {.Key = key, .Label = label, .FieldType = EditorFieldType.BooleanValue, .Required = False})
        End Sub

        Private Sub AddChoice(key As String, label As String, choices As IReadOnlyList(Of String), required As Boolean)
            definitions.Add(New EditorFieldDefinition() With {.Key = key, .Label = label, .FieldType = EditorFieldType.Choice, .Required = required, .Choices = choices})
        End Sub

        Private Sub AddLookup(key As String, label As String, source As DataTable, displayColumn As String, required As Boolean, Optional allowEmpty As Boolean = False)
            definitions.Add(New EditorFieldDefinition() With {
                .Key = key,
                .Label = label,
                .FieldType = EditorFieldType.Lookup,
                .Required = required,
                .LookupItems = ToLookup(source, displayColumn),
                .AllowEmptyLookup = allowEmpty
            })
        End Sub
    End Class
End Namespace
