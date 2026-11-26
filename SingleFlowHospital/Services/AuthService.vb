Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Models

Namespace Services
    Public NotInheritable Class AuthService
        Private ReadOnly client As SupabaseRestClient
        Private ReadOnly session As SessionService

        Public Sub New(client As SupabaseRestClient, session As SessionService)
            Me.client = client
            Me.session = session
        End Sub

        Public Async Function LoginAsync(username As String, password As String, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of SessionUser)
            session.Clear()
            client.SessionToken = String.Empty
            If String.IsNullOrWhiteSpace(username) OrElse String.IsNullOrWhiteSpace(password) Then
                Throw New ArgumentException("Username dan password wajib diisi.")
            End If
            Dim payload = New With {
                .p_username = username.Trim(),
                .p_password = password
            }
            Dim result = Await client.RpcAsync(Of LoginResult)("login_app", payload, cancellationToken)
            If result Is Nothing OrElse String.IsNullOrWhiteSpace(result.SessionToken) OrElse result.User Is Nothing OrElse
               result.User.Id = Guid.Empty OrElse Not result.User.Active OrElse
               Not ({"ADMIN_LOKET", "DOKTER_POLI", "APOTEKER", "KASIR"}).Contains(result.User.Role, StringComparer.Ordinal) Then
                Throw New InvalidOperationException("Sesi atau peran dari Supabase tidak valid.")
            End If
            client.SessionToken = result.SessionToken
            session.Start(result.User)
            Return result.User
        End Function

        Public Async Function LogoutAsync(Optional cancellationToken As Threading.CancellationToken = Nothing) As Task
            Try
                If session.IsSignedIn Then Await client.RpcAsync(Of Boolean)("logout_app", New Dictionary(Of String, Object)(), cancellationToken)
            Finally
                client.SessionToken = String.Empty
                session.Clear()
            End Try
        End Function
    End Class
End Namespace
