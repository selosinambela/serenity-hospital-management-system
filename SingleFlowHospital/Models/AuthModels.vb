Option Strict On
Option Explicit On
Option Infer On

Imports System.Text.Json.Serialization

Namespace Models
    Public NotInheritable Class SessionUser
        <JsonPropertyName("id")>
        Public Property Id As Guid

        <JsonPropertyName("username")>
        Public Property Username As String = String.Empty

        <JsonPropertyName("full_name")>
        Public Property FullName As String = String.Empty

        <JsonPropertyName("role")>
        Public Property Role As String = String.Empty

        <JsonPropertyName("dokter_id")>
        Public Property DoctorId As Guid?

        <JsonPropertyName("active")>
        Public Property Active As Boolean

        <JsonIgnore>
        Public ReadOnly Property RoleDisplay As String
            Get
                Return EnumText.RoleDisplay(Role)
            End Get
        End Property
    End Class

    Public NotInheritable Class LoginResult
        <JsonPropertyName("session_token")>
        Public Property SessionToken As String = String.Empty

        <JsonPropertyName("user")>
        Public Property User As SessionUser = New SessionUser()
    End Class
End Namespace
