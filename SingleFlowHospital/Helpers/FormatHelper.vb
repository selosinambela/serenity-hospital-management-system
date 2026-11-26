Option Strict On
Option Explicit On
Option Infer On

Imports System.Globalization
Imports System.Linq

Namespace Helpers
    Public NotInheritable Class FormatHelper
        Private Shared ReadOnly IndonesianCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        Private Sub New()
        End Sub

        Public Shared Function Rupiah(value As Decimal) As String
            Return value.ToString("C0", IndonesianCulture)
        End Function

        Public Shared Function StatusDisplay(value As String) As String
            Return If(value, String.Empty).Replace("_", " ").ToLowerInvariant().Split(" "c).
                Select(Function(part) If(part.Length = 0, part, Char.ToUpperInvariant(part(0)) & part.Substring(1))).
                Aggregate(String.Empty, Function(current, part) If(current.Length = 0, part, current & " " & part))
        End Function

        Public Shared Function SafeString(row As DataRow, columnName As String) As String
            If row Is Nothing OrElse Not row.Table.Columns.Contains(columnName) OrElse row.IsNull(columnName) Then Return String.Empty
            Return Convert.ToString(row(columnName), CultureInfo.InvariantCulture)
        End Function

        Public Shared Function SafeGuid(row As DataRow, columnName As String) As Guid?
            Dim text = SafeString(row, columnName)
            Dim value As Guid
            If Guid.TryParse(text, value) Then Return value
            Return Nothing
        End Function

        Public Shared Function SafeDecimal(row As DataRow, columnName As String) As Decimal
            If row Is Nothing OrElse Not row.Table.Columns.Contains(columnName) OrElse row.IsNull(columnName) Then Return 0D
            Dim value As Decimal
            Decimal.TryParse(Convert.ToString(row(columnName), CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, value)
            Return value
        End Function

        Public Shared Function SafeInteger(row As DataRow, columnName As String) As Integer
            If row Is Nothing OrElse Not row.Table.Columns.Contains(columnName) OrElse row.IsNull(columnName) Then Return 0
            Dim value As Integer
            Integer.TryParse(Convert.ToString(row(columnName), CultureInfo.InvariantCulture), value)
            Return value
        End Function

        Public Shared Function SelectedDataRow(grid As DataGridView) As DataRow
            If grid.CurrentRow Is Nothing Then Return Nothing
            Dim view = TryCast(grid.CurrentRow.DataBoundItem, DataRowView)
            Return If(view Is Nothing, Nothing, view.Row)
        End Function
    End Class
End Namespace
