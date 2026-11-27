Option Strict On
Option Explicit On
Option Infer On

Imports System

Public NotInheritable Class AppConfig
    Private Sub New()
    End Sub

    ' Hanya Project URL dan publishable key yang boleh dipakai di aplikasi desktop.
    ' Konfigurasi lokal disimpan sebagai environment variable, bukan di source code.
    Private Const SupabaseUrlPlaceholder As String = "https://lhfmztfqaaqhmunqwlva.supabase.co"
    Private Const SupabasePublishableKeyPlaceholder As String = "sb_publishable_4K50cOrv5aIg-Qu6FRKrGQ_7_V3NMGK"

    Public Const ApplicationName As String = "Serenity Hospital - Single Flow HIS"
    Public Const HospitalName As String = "RS Serenity Medika"
    Public Const AutoRefreshMilliseconds As Integer = 5000
    Public Const QueueDisplayRefreshMilliseconds As Integer = 3000
    Public Const DefaultRequestTimeoutSeconds As Integer = 35

    Public Shared ReadOnly Property SupabaseUrl As String
        Get
            Dim environmentValue = Environment.GetEnvironmentVariable("SFH_SUPABASE_URL")
            Return If(String.IsNullOrWhiteSpace(environmentValue), SupabaseUrlPlaceholder, environmentValue.Trim())
        End Get
    End Property

    Public Shared ReadOnly Property SupabasePublishableKey As String
        Get
            Dim environmentValue = Environment.GetEnvironmentVariable("SFH_SUPABASE_PUBLISHABLE_KEY")
            Return If(String.IsNullOrWhiteSpace(environmentValue), SupabasePublishableKeyPlaceholder, environmentValue.Trim())
        End Get
    End Property

    Public Shared Sub EnsureConfigured()
        Dim parsed As Uri = Nothing
        If SupabaseUrl.Contains("YOUR_PROJECT_REF", StringComparison.OrdinalIgnoreCase) OrElse
           Not Uri.TryCreate(SupabaseUrl, UriKind.Absolute, parsed) OrElse
           parsed.Scheme <> Uri.UriSchemeHttps OrElse
           parsed.AbsolutePath.Trim("/"c).Length > 0 OrElse
           Not String.IsNullOrEmpty(parsed.Query) OrElse
           Not String.IsNullOrEmpty(parsed.Fragment) Then
            Throw New InvalidOperationException("Atur SFH_SUPABASE_URL dengan Project URL Supabase yang valid.")
        End If

        If SupabasePublishableKey.Contains("REPLACE", StringComparison.OrdinalIgnoreCase) OrElse
           Not SupabasePublishableKey.StartsWith("sb_publishable_", StringComparison.Ordinal) Then
            Throw New InvalidOperationException("Atur SFH_SUPABASE_PUBLISHABLE_KEY dengan publishable key Supabase.")
        End If
    End Sub
End Class
