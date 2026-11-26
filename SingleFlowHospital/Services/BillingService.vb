Option Strict On
Option Explicit On
Option Infer On

Imports System.Globalization
Imports SingleFlowHospital.Models

Namespace Services
    Public NotInheritable Class BillingService
        Private ReadOnly client As SupabaseRestClient

        Public Sub New(client As SupabaseRestClient)
            Me.client = client
        End Sub

        Public Function GetPendingAsync(serviceDate As Date, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Dim query = "select=*&service_date=eq." & serviceDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) &
                        "&flow_status=eq.MENUNGGU_KASIR&order=queue_label.asc&limit=500"
            Return client.GetTableAsync("v_payment_queue", query, cancellationToken)
        End Function

        Public Function GetInvoiceAsync(registrationId As Guid, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Return client.GetTableAsync("v_payment_queue", "select=*&registration_id=eq." & registrationId.ToString("D") & "&limit=1", cancellationToken)
        End Function

        Public Function RefreshInvoiceAsync(registrationId As Guid, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of PaymentReceipt)
            Return client.RpcAsync(Of PaymentReceipt)("refresh_invoice", New With {.p_registration_id = registrationId}, cancellationToken)
        End Function

        Public Function FinalizeAsync(registrationId As Guid, paymentMethod As String, amountPaid As Decimal,
                                      Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of PaymentReceipt)
            Return client.RpcAsync(Of PaymentReceipt)("finalize_payment", New With {
                .p_registration_id = registrationId,
                .p_payment_method = paymentMethod,
                .p_amount_paid = amountPaid
            }, cancellationToken)
        End Function
    End Class
End Namespace
