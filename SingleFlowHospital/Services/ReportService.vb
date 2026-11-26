Option Strict On
Option Explicit On
Option Infer On

Imports System.Globalization

Namespace Services
    Public NotInheritable Class ReportService
        Private ReadOnly client As SupabaseRestClient

        Public Sub New(client As SupabaseRestClient)
            Me.client = client
        End Sub

        Public Function GetPaymentReportAsync(fromDate As Date, toDate As Date, Optional clinicId As Guid? = Nothing,
                                              Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Dim query = "select=*&service_date=gte." & fromDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) &
                        "&service_date=lte." & toDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) &
                        "&order=service_date.desc,paid_at.desc&limit=10000"
            If clinicId.HasValue Then query &= "&clinic_id=eq." & clinicId.Value.ToString("D")
            Return client.GetTableAsync("v_payment_report", query, cancellationToken)
        End Function

        Public Function GetRegistrationReportAsync(fromDate As Date, toDate As Date, Optional clinicId As Guid? = Nothing,
                                                   Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Dim query = "select=*&service_date=gte." & fromDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) &
                        "&service_date=lte." & toDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) &
                        "&order=service_date.desc,registered_at.desc&limit=10000"
            If clinicId.HasValue Then query &= "&clinic_id=eq." & clinicId.Value.ToString("D")
            Return client.GetTableAsync("v_registration_queue", query, cancellationToken)
        End Function
    End Class
End Namespace
