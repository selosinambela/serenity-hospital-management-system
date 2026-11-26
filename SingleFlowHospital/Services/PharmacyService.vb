Option Strict On
Option Explicit On
Option Infer On

Imports System.Globalization
Imports SingleFlowHospital.Models

Namespace Services
    Public NotInheritable Class PharmacyService
        Private ReadOnly client As SupabaseRestClient

        Public Sub New(client As SupabaseRestClient)
            Me.client = client
        End Sub

        Public Function GetQueueAsync(serviceDate As Date, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Dim query = "select=*&service_date=eq." & serviceDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) &
                        "&flow_status=eq.ANTREAN_APOTEK&order=prescribed_at.asc&limit=500"
            Return client.GetTableAsync("v_prescription_queue", query, cancellationToken)
        End Function

        Public Function GetDetailsAsync(registrationId As Guid, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Return client.GetTableAsync("v_prescription_detail", "select=*&registration_id=eq." & registrationId.ToString("D") & "&order=name.asc", cancellationToken)
        End Function

        Public Function GetStockAsync(Optional lowStockOnly As Boolean = False, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Dim query = "select=*&active=eq.true&order=name.asc&limit=2000"
            Return client.GetTableAsync("obat", query, cancellationToken)
        End Function

        Public Function ProcessAsync(registrationId As Guid, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of PharmacyProcessResult)
            Return client.RpcAsync(Of PharmacyProcessResult)("process_prescription", New With {.p_registration_id = registrationId}, cancellationToken)
        End Function
    End Class
End Namespace
