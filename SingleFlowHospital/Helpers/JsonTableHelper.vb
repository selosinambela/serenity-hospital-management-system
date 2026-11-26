Option Strict On
Option Explicit On
Option Infer On

Imports System.Globalization
Imports System.Text.Json

Namespace Helpers
    Public NotInheritable Class JsonTableHelper
        Private Sub New()
        End Sub

        Public Shared Function ToDataTable(json As String) As DataTable
            Using document = JsonDocument.Parse(If(String.IsNullOrWhiteSpace(json), "[]", json))
                Return ToDataTable(document.RootElement)
            End Using
        End Function

        Public Shared Function ToDataTable(root As JsonElement) As DataTable
            Dim table As New DataTable()
            If root.ValueKind <> JsonValueKind.Array Then Return table

            For Each item In root.EnumerateArray()
                If item.ValueKind <> JsonValueKind.Object Then Continue For
                For Each propertyItem In item.EnumerateObject()
                    If Not table.Columns.Contains(propertyItem.Name) Then table.Columns.Add(propertyItem.Name, GetType(Object))
                Next
            Next

            For Each item In root.EnumerateArray()
                If item.ValueKind <> JsonValueKind.Object Then Continue For
                Dim row = table.NewRow()
                For Each propertyItem In item.EnumerateObject()
                    row(propertyItem.Name) = ConvertValue(propertyItem.Value)
                Next
                table.Rows.Add(row)
            Next
            Return table
        End Function

        Private Shared Function ConvertValue(value As JsonElement) As Object
            Select Case value.ValueKind
                Case JsonValueKind.Null, JsonValueKind.Undefined
                    Return DBNull.Value
                Case JsonValueKind.True
                    Return True
                Case JsonValueKind.False
                    Return False
                Case JsonValueKind.Number
                    Dim integerValue As Long
                    If value.TryGetInt64(integerValue) Then Return integerValue
                    Dim decimalValue As Decimal
                    If value.TryGetDecimal(decimalValue) Then Return decimalValue
                    Return value.GetDouble()
                Case JsonValueKind.String
                    Dim text = value.GetString()
                    If text Is Nothing Then Return String.Empty
                    Dim dateValue As DateTimeOffset
                    If text.Contains("T", StringComparison.Ordinal) AndAlso DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, dateValue) Then
                        Return dateValue.LocalDateTime
                    End If
                    Dim guidValue As Guid
                    If Guid.TryParse(text, guidValue) Then Return guidValue
                    Return text
                Case Else
                    Return value.GetRawText()
            End Select
        End Function
    End Class
End Namespace
