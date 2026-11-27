Option Strict On
Option Explicit On
Option Infer On

Imports System.Linq
Imports System.Net
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Text
Imports System.Text.Json
Imports System.Text.Json.Serialization
Imports SingleFlowHospital.Helpers

Namespace Services
    Public NotInheritable Class SupabaseApiException
        Inherits Exception

        Public ReadOnly Property StatusCode As HttpStatusCode
        Public ReadOnly Property ErrorCode As String
        Public ReadOnly Property Details As String

        Public Sub New(statusCode As HttpStatusCode, message As String, errorCode As String, details As String)
            MyBase.New(message)
            Me.StatusCode = statusCode
            Me.ErrorCode = errorCode
            Me.Details = details
        End Sub
    End Class

    Public NotInheritable Class SupabaseRestClient
        Implements IDisposable

        Private Shared ReadOnly PatchMethod As New HttpMethod("PATCH")
        Private ReadOnly httpClient As HttpClient
        Private ReadOnly publishableKey As String
        Private ReadOnly jsonOptions As JsonSerializerOptions
        Private disposed As Boolean
        Private sessionTokenValue As String = String.Empty

        Public Sub New(projectUrl As String, key As String)
            Dim baseUrl = projectUrl.TrimEnd("/"c) & "/"
            publishableKey = key
            httpClient = New HttpClient(New HttpClientHandler() With {
                .AllowAutoRedirect = False,
                .AutomaticDecompression = DecompressionMethods.GZip Or DecompressionMethods.Deflate
            }) With {
                .BaseAddress = New Uri(baseUrl, UriKind.Absolute),
                .Timeout = TimeSpan.FromSeconds(AppConfig.DefaultRequestTimeoutSeconds)
            }
            jsonOptions = New JsonSerializerOptions() With {
                .PropertyNameCaseInsensitive = True,
                .DefaultIgnoreCondition = JsonIgnoreCondition.Never,
                .WriteIndented = False
            }
        End Sub

        Public Property SessionToken As String
            Get
                Return sessionTokenValue
            End Get
            Set(value As String)
                sessionTokenValue = If(value, String.Empty).Trim()
            End Set
        End Property

        Public Async Function RpcAsync(Of TResult)(functionName As String, payload As Object, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of TResult)
            Dim content = Await SendAsync(HttpMethod.Post, "rest/v1/rpc/" & ValidateResourceName(functionName), payload, "return=representation", cancellationToken)
            Dim result = JsonSerializer.Deserialize(Of TResult)(content, jsonOptions)
            If ({"register_patient_and_queue", "update_registration_basic", "check_in_registration", "call_queue", "call_next_queue",
                 "start_examination", "save_medical_record", "process_prescription", "finalize_payment", "cancel_registration", "delete_registration"}).Contains(functionName) Then
                WorkflowEvents.Publish()
            End If
            Return result
        End Function

        Public Async Function GetTableAsync(resource As String, Optional query As String = "", Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Dim path = "rest/v1/" & ValidateResourceName(resource)
            If Not String.IsNullOrWhiteSpace(query) Then path &= "?" & query.TrimStart("?"c)
            Dim json = Await SendAsync(HttpMethod.Get, path, Nothing, Nothing, cancellationToken)
            Return JsonTableHelper.ToDataTable(json)
        End Function

        Public Async Function InsertAsync(resource As String, payload As Object, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Dim json = Await SendAsync(HttpMethod.Post, "rest/v1/" & ValidateResourceName(resource), payload, "return=representation", cancellationToken)
            Return JsonTableHelper.ToDataTable(json)
        End Function

        Public Async Function UpdateAsync(resource As String, filterQuery As String, payload As Object, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Dim path = "rest/v1/" & ValidateResourceName(resource) & "?" & filterQuery.TrimStart("?"c)
            Dim json = Await SendAsync(PatchMethod, path, payload, "return=representation", cancellationToken)
            Return JsonTableHelper.ToDataTable(json)
        End Function

        Public Async Function DeleteAsync(resource As String, filterQuery As String, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task
            Dim path = "rest/v1/" & ValidateResourceName(resource) & "?" & filterQuery.TrimStart("?"c)
            Await SendAsync(HttpMethod.Delete, path, Nothing, "return=minimal", cancellationToken)
        End Function

        Public Shared Function Escape(value As String) As String
            Return Uri.EscapeDataString(If(value, String.Empty))
        End Function

        Public Shared Function Eq(value As String) As String
            Return "eq." & Escape(value)
        End Function

        Public Shared Function InValues(ParamArray values As String()) As String
            Return "in.(" & String.Join(",", values.Select(Function(value) Escape(value))) & ")"
        End Function

        Private Async Function SendAsync(method As HttpMethod, relativePath As String, payload As Object, prefer As String,
                                         cancellationToken As Threading.CancellationToken) As Task(Of String)
            ThrowIfDisposed()
            Using request As New HttpRequestMessage(method, relativePath)
                request.Headers.Accept.Add(New MediaTypeWithQualityHeaderValue("application/json"))
                request.Headers.TryAddWithoutValidation("apikey", publishableKey)
                If Not String.IsNullOrWhiteSpace(sessionTokenValue) Then
                    request.Headers.TryAddWithoutValidation("X-App-Session", sessionTokenValue)
                End If
                If Not String.IsNullOrWhiteSpace(prefer) Then request.Headers.TryAddWithoutValidation("Prefer", prefer)
                If payload IsNot Nothing Then
                    Dim json = JsonSerializer.Serialize(payload, jsonOptions)
                    request.Content = New StringContent(json, Encoding.UTF8, "application/json")
                End If

                Using response = Await httpClient.SendAsync(request, HttpCompletionOption.ResponseContentRead, cancellationToken)
                    Dim responseText = If(response.Content Is Nothing, String.Empty, Await response.Content.ReadAsStringAsync(cancellationToken))
                    If Not response.IsSuccessStatusCode Then Throw CreateException(response.StatusCode, response.ReasonPhrase, responseText)
                    If String.IsNullOrWhiteSpace(responseText) Then Return "null"
                    Return responseText
                End Using
            End Using
        End Function

        Private Shared Function CreateException(statusCode As HttpStatusCode, reason As String, responseText As String) As SupabaseApiException
            Dim message = If(String.IsNullOrWhiteSpace(reason), "Permintaan ke Supabase gagal.", reason)
            Dim code = String.Empty
            Dim details = String.Empty
            If Not String.IsNullOrWhiteSpace(responseText) Then
                Try
                    Using document = JsonDocument.Parse(responseText)
                        Dim root = document.RootElement
                        Dim element As JsonElement
                        If root.TryGetProperty("message", element) Then message = If(element.GetString(), message)
                        If root.TryGetProperty("code", element) Then code = If(element.GetString(), String.Empty)
                        If root.TryGetProperty("details", element) AndAlso element.ValueKind <> JsonValueKind.Null Then details = If(element.GetString(), String.Empty)
                        If root.TryGetProperty("hint", element) AndAlso element.ValueKind <> JsonValueKind.Null Then
                            Dim hint = If(element.GetString(), String.Empty)
                            If hint.Length > 0 Then details = If(details.Length = 0, hint, details & Environment.NewLine & hint)
                        End If
                    End Using
                Catch ex As JsonException
                    details = responseText
                End Try
            End If
            Return New SupabaseApiException(statusCode, message, code, details)
        End Function

        Private Shared Function ValidateResourceName(value As String) As String
            If String.IsNullOrWhiteSpace(value) OrElse Not value.All(Function(character) Char.IsLetterOrDigit(character) OrElse character = "_"c) Then
                Throw New ArgumentException("Nama resource Supabase tidak valid.", NameOf(value))
            End If
            Return value
        End Function

        Private Sub ThrowIfDisposed()
            If disposed Then Throw New ObjectDisposedException(NameOf(SupabaseRestClient))
        End Sub

        Public Sub Dispose() Implements IDisposable.Dispose
            If disposed Then Return
            disposed = True
            httpClient.Dispose()
        End Sub
    End Class
End Namespace
