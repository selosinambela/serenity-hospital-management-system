Option Strict On
Option Explicit On
Option Infer On

Imports System.Globalization
Imports SingleFlowHospital.Models

Namespace Services
    Public NotInheritable Class MasterDataService
        Private ReadOnly client As SupabaseRestClient

        Public Sub New(client As SupabaseRestClient)
            Me.client = client
        End Sub

        Public Function GetClinicsAsync(Optional activeOnly As Boolean = False, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Dim query = "select=*&order=name.asc,id.asc&limit=1000"
            If activeOnly Then query &= "&active=eq.true"
            Return GetAllAsync("poliklinik", query, cancellationToken)
        End Function

        Public Function GetDoctorsAsync(Optional activeOnly As Boolean = False, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Dim query = "select=*&order=full_name.asc,id.asc&limit=1000"
            If activeOnly Then query &= "&active=eq.true"
            Return GetAllAsync("v_doctor_master", query, cancellationToken)
        End Function

        Public Function GetSchedulesAsync(fromDate As Date, toDate As Date, Optional activeOnly As Boolean = False,
                                          Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Dim query = "select=*&schedule_date=gte." & fromDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) &
                        "&schedule_date=lte." & toDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) &
                        "&order=schedule_date.asc,start_time.asc&limit=2000"
            If activeOnly Then query &= "&active=eq.true"
            Return client.GetTableAsync("v_schedule_master", query, cancellationToken)
        End Function

        Public Function GetPatientsAsync(Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Return GetAllAsync("pasien", "select=*&order=full_name.asc,id.asc", cancellationToken)
        End Function

        Public Function GetMedicinesAsync(Optional activeOnly As Boolean = False, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Dim query = "select=*&order=name.asc,id.asc&limit=1000"
            If activeOnly Then query &= "&active=eq.true"
            Return GetAllAsync("obat", query, cancellationToken)
        End Function

        Public Function GetMedicalActionsAsync(Optional activeOnly As Boolean = False, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Dim query = "select=*&order=name.asc,id.asc&limit=1000"
            If activeOnly Then query &= "&active=eq.true"
            Return GetAllAsync("tindakan_medis", query, cancellationToken)
        End Function

        Public Function GetUsersAsync(Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Return GetAllAsync("v_users_safe", "select=*&order=full_name.asc,id.asc", cancellationToken)
        End Function

        Public Async Function GetEntityTableAsync(kind As MasterEntityKind, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Select Case kind
                Case MasterEntityKind.Poliklinik
                    Return Await GetClinicsAsync(False, cancellationToken)
                Case MasterEntityKind.Dokter
                    Return Await GetDoctorsAsync(False, cancellationToken)
                Case MasterEntityKind.JadwalDokter
                    Return Await GetAllAsync("v_schedule_master", "select=*&order=schedule_date.asc,start_time.asc,id.asc", cancellationToken)
                Case MasterEntityKind.Pasien
                    Return Await GetPatientsAsync(cancellationToken)
                Case MasterEntityKind.Obat
                    Return Await GetMedicinesAsync(False, cancellationToken)
                Case MasterEntityKind.TindakanMedis
                    Return Await GetMedicalActionsAsync(False, cancellationToken)
                Case MasterEntityKind.Pengguna
                    Return Await GetUsersAsync(cancellationToken)
                Case Else
                    Throw New ArgumentOutOfRangeException(NameOf(kind))
            End Select
        End Function

        Public Async Function SaveEntityAsync(kind As MasterEntityKind, id As Guid?, values As IDictionary(Of String, Object),
                                              Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of Guid?)
            If kind = MasterEntityKind.Pengguna Then
                Dim payload As New Dictionary(Of String, Object) From {
                    {"p_id", If(id.HasValue, CType(id.Value, Object), Nothing)},
                    {"p_username", GetValue(values, "username", String.Empty)},
                    {"p_full_name", GetValue(values, "full_name", String.Empty)},
                    {"p_role", GetValue(values, "role", String.Empty)},
                    {"p_password", GetValue(values, "password", String.Empty)},
                    {"p_dokter_id", GetNullableGuid(values, "dokter_id")},
                    {"p_active", GetValue(values, "active", True)}
                }
                Dim savedUserId = Await client.RpcAsync(Of Guid)("admin_save_user", payload, cancellationToken)
                If savedUserId = Guid.Empty Then Throw New InvalidOperationException("Database tidak mengembalikan ID pengguna yang disimpan.")
                WorkflowEvents.Publish()
                Return savedUserId
            End If

            Dim tableName = GetTableName(kind)
            Dim result As DataTable
            If id.HasValue Then
                result = Await client.UpdateAsync(tableName, "id=eq." & id.Value.ToString("D"), values, cancellationToken)
            Else
                result = Await client.InsertAsync(tableName, values, cancellationToken)
            End If
            Dim parsed As Guid
            If result.Rows.Count <> 1 OrElse Not result.Columns.Contains("id") OrElse
                Not Guid.TryParse(Convert.ToString(result.Rows(0)("id"), CultureInfo.InvariantCulture), parsed) OrElse parsed = Guid.Empty Then
                Throw New InvalidOperationException("Database tidak mengonfirmasi data yang disimpan. Muat ulang daftar dan periksa sesi serta hak akses Anda.")
            End If
            WorkflowEvents.Publish()
            Return parsed
        End Function

        Public Async Function DeleteEntityAsync(kind As MasterEntityKind, id As Guid,
                                                Optional cancellationToken As Threading.CancellationToken = Nothing) As Task
            If kind = MasterEntityKind.Pengguna Then
                Await client.RpcAsync(Of Boolean)("admin_delete_user", New With {.p_id = id}, cancellationToken)
                WorkflowEvents.Publish()
                Return
            End If
            Await client.DeleteAsync(GetTableName(kind), "id=eq." & id.ToString("D"), cancellationToken)
            WorkflowEvents.Publish()
        End Function

        Private Async Function GetAllAsync(resource As String, query As String, cancellationToken As Threading.CancellationToken) As Task(Of DataTable)
            Dim result As New DataTable()
            Dim offset As Integer = 0
            Do
                Dim page = Await client.GetTableAsync(resource, query & "&offset=" & offset.ToString(CultureInfo.InvariantCulture), cancellationToken)
                If page.Rows.Count = 0 Then Exit Do
                result.Merge(page)
                offset += page.Rows.Count
            Loop
            Return result
        End Function

        Private Shared Function GetTableName(kind As MasterEntityKind) As String
            Select Case kind
                Case MasterEntityKind.Poliklinik : Return "poliklinik"
                Case MasterEntityKind.Dokter : Return "dokter"
                Case MasterEntityKind.JadwalDokter : Return "jadwal_dokter"
                Case MasterEntityKind.Pasien : Return "pasien"
                Case MasterEntityKind.Obat : Return "obat"
                Case MasterEntityKind.TindakanMedis : Return "tindakan_medis"
                Case Else : Throw New ArgumentOutOfRangeException(NameOf(kind))
            End Select
        End Function

        Private Shared Function GetValue(Of T)(values As IDictionary(Of String, Object), key As String, defaultValue As T) As T
            Dim raw As Object = Nothing
            If Not values.TryGetValue(key, raw) OrElse raw Is Nothing OrElse raw Is DBNull.Value Then Return defaultValue
            Return DirectCast(Convert.ChangeType(raw, GetType(T), CultureInfo.InvariantCulture), T)
        End Function

        Private Shared Function GetNullableGuid(values As IDictionary(Of String, Object), key As String) As Object
            Dim raw As Object = Nothing
            If Not values.TryGetValue(key, raw) OrElse raw Is Nothing OrElse raw Is DBNull.Value OrElse String.IsNullOrWhiteSpace(Convert.ToString(raw, CultureInfo.InvariantCulture)) Then Return Nothing
            Dim parsed As Guid
            If Guid.TryParse(Convert.ToString(raw, CultureInfo.InvariantCulture), parsed) Then Return parsed
            Return Nothing
        End Function
    End Class
End Namespace
