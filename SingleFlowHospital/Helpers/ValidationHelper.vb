Option Strict On
Option Explicit On
Option Infer On

Imports System.Net.Mail
Imports System.Text.RegularExpressions

Namespace Helpers
    Public NotInheritable Class ValidationHelper
        Private Sub New()
        End Sub

        Public Shared Function Required(value As String, fieldName As String, Optional minimumLength As Integer = 1) As String
            Dim clean = If(value, String.Empty).Trim()
            If clean.Length < minimumLength Then Throw New ArgumentException(fieldName & " wajib diisi dengan benar.")
            Return clean
        End Function

        Public Shared Function NormalizeDigits(value As String) As String
            Return Regex.Replace(If(value, String.Empty), "[^0-9]", String.Empty)
        End Function

        Public Shared Function ValidateNik(value As String) As String
            Dim clean = NormalizeDigits(value)
            If clean.Length <> 16 Then Throw New ArgumentException("NIK harus tepat 16 digit.")
            Return clean
        End Function

        Public Shared Function ValidateBpjs(value As String) As String
            Dim clean = NormalizeDigits(value)
            If clean.Length <> 13 Then Throw New ArgumentException("Nomor kartu BPJS harus tepat 13 digit.")
            Return clean
        End Function

        Public Shared Function OptionalEmail(value As String) As String
            Dim clean = If(value, String.Empty).Trim()
            If clean.Length = 0 Then Return String.Empty
            Try
                Dim address As New MailAddress(clean)
                If Not String.Equals(address.Address, clean, StringComparison.OrdinalIgnoreCase) Then Throw New FormatException()
            Catch ex As FormatException
                Throw New ArgumentException("Format email tidak valid.")
            End Try
            Return clean.ToLowerInvariant()
        End Function

        Public Shared Function ValidateBirthDate(value As Date) As Date
            If value.Date > Date.Today Then Throw New ArgumentException("Tanggal lahir tidak boleh di masa depan.")
            If value.Date < Date.Today.AddYears(-130) Then Throw New ArgumentException("Tanggal lahir tidak masuk akal.")
            Return value.Date
        End Function

        Public Shared Function ToGuid(value As Object, fieldName As String) As Guid
            If value Is Nothing OrElse value Is DBNull.Value Then Throw New ArgumentException(fieldName & " wajib dipilih.")
            Dim result As Guid
            If Not Guid.TryParse(Convert.ToString(value, Globalization.CultureInfo.InvariantCulture), result) Then
                Throw New ArgumentException(fieldName & " tidak valid.")
            End If
            Return result
        End Function
    End Class
End Namespace
