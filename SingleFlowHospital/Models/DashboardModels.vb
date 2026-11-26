Option Strict On
Option Explicit On
Option Infer On

Imports System.Text.Json.Serialization

Namespace Models
    Public NotInheritable Class DashboardSummary
        <JsonPropertyName("total_patients")>
        Public Property TotalPatients As Integer

        <JsonPropertyName("remaining_quota")>
        Public Property RemainingQuota As Integer

        <JsonPropertyName("active_queues")>
        Public Property ActiveQueues As Integer

        <JsonPropertyName("cash_revenue")>
        Public Property CashRevenue As Decimal

        <JsonPropertyName("bpjs_claims")>
        Public Property BpjsClaims As Decimal

        <JsonPropertyName("combined_value")>
        Public Property CombinedValue As Decimal
    End Class
End Namespace
