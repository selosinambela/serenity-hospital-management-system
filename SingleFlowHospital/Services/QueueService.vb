Option Strict On
Option Explicit On
Option Infer On

Imports System.Globalization
Imports SingleFlowHospital.Models

Namespace Services
    Public NotInheritable Class QueueService
        Private ReadOnly client As SupabaseRestClient

        Public Sub New(client As SupabaseRestClient)
            Me.client = client
        End Sub

        Public Function CheckInAsync(registrationCode As String, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of CheckInResult)
            Return client.RpcAsync(Of CheckInResult)("check_in_registration", New With {.p_registration_code = registrationCode}, cancellationToken)
        End Function

        Public Function GetQueueAsync(serviceDate As Date, unitName As String, Optional clinicId As Guid? = Nothing,
                                      Optional doctorId As Guid? = Nothing,
                                      Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Dim status = StatusForUnit(unitName)
            Dim query = "select=*&service_date=eq." & serviceDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) &
                        "&flow_status=eq." & status & "&order=registered_at.asc&limit=1000"
            If clinicId.HasValue Then query &= "&clinic_id=eq." & clinicId.Value.ToString("D")
            If doctorId.HasValue Then query &= "&doctor_id=eq." & doctorId.Value.ToString("D")
            Return client.GetTableAsync("v_registration_queue", query, cancellationToken)
        End Function

        Public Function GetRecentCheckInsAsync(serviceDate As Date, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Dim query = "select=*&service_date=eq." & serviceDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) &
                        "&arrival_status=eq.HADIR&order=checkin_at.desc&limit=100"
            Return client.GetTableAsync("v_registration_queue", query, cancellationToken)
        End Function

        Public Function CallSelectedAsync(registrationId As Guid, unitName As String, counterName As String,
                                          Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of QueueCallResult)
            Return client.RpcAsync(Of QueueCallResult)("call_queue", New With {
                .p_registration_id = registrationId,
                .p_unit = unitName,
                .p_counter_name = counterName
            }, cancellationToken)
        End Function

        Public Function CallNextAsync(unitName As String, clinicId As Guid?, counterName As String,
                                      Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of QueueCallResult)
            Dim payload As New Dictionary(Of String, Object) From {
                {"p_unit", unitName},
                {"p_poliklinik_id", If(clinicId.HasValue, CType(clinicId.Value, Object), Nothing)},
                {"p_counter_name", counterName}
            }
            Return client.RpcAsync(Of QueueCallResult)("call_next_queue", payload, cancellationToken)
        End Function

        Public Function StartExaminationAsync(registrationId As Guid, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of Boolean)
            Return client.RpcAsync(Of Boolean)("start_examination", New With {.p_registration_id = registrationId}, cancellationToken)
        End Function

        Public Function GetActiveBoardAsync(serviceDate As Date, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Dim query = "select=id,queue_label,flow_status,clinic_name&service_date=eq." & serviceDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) &
                "&flow_status=in.(MENUNGGU_LOKET,ANTREAN_POLI,SEDANG_DIPERIKSA,ANTREAN_APOTEK,MENUNGGU_KASIR)&order=registered_at.asc&limit=2000"
            Return client.GetTableAsync("v_registration_queue", query, cancellationToken)
        End Function

        Public Function GetQueueDisplayAsync(serviceDate As Date, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Dim query = "select=call_id,registration_id,unit_name,queue_label,counter_name,called_at&service_date=eq." & serviceDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) &
                        "&order=called_at.desc&limit=60"
            Return client.GetTableAsync("v_queue_display", query, cancellationToken)
        End Function

        Private Shared Function StatusForUnit(unitName As String) As String
            Select Case unitName.Trim().ToUpperInvariant()
                Case "LOKET" : Return "MENUNGGU_LOKET"
                Case "POLI" : Return "ANTREAN_POLI"
                Case "APOTEK" : Return "ANTREAN_APOTEK"
                Case "KASIR" : Return "MENUNGGU_KASIR"
                Case Else : Throw New ArgumentException("Unit antrean tidak valid.", NameOf(unitName))
            End Select
        End Function
    End Class
End Namespace
