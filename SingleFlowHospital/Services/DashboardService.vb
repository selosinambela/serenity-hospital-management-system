Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Models

Namespace Services
    Public NotInheritable Class DashboardService
        Private ReadOnly client As SupabaseRestClient

        Public Sub New(client As SupabaseRestClient)
            Me.client = client
        End Sub

        Public Function GetSummaryAsync(summaryDate As Date, clinicId As Guid?, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DashboardSummary)
            Dim payload As New Dictionary(Of String, Object) From {
                {"p_date", summaryDate.ToString("yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture)},
                {"p_poliklinik_id", If(clinicId.HasValue, CType(clinicId.Value, Object), Nothing)}
            }
            Return client.RpcAsync(Of DashboardSummary)("dashboard_summary", payload, cancellationToken)
        End Function

        Public Function GetRecentRegistrationsAsync(summaryDate As Date, Optional clinicId As Guid? = Nothing,
                                                    Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Dim query = "select=id,registration_code,queue_label,patient_name,clinic_name,doctor_name,channel,payer_type,arrival_status,flow_status,registered_at" &
                        "&service_date=eq." & summaryDate.ToString("yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture) &
                        "&order=registered_at.desc&limit=50"
            If clinicId.HasValue Then query &= "&clinic_id=eq." & clinicId.Value.ToString("D")
            Return client.GetTableAsync("v_registration_queue", query, cancellationToken)
        End Function
    End Class
End Namespace
