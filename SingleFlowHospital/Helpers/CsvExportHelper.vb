Option Strict On
Option Explicit On
Option Infer On

Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text

Namespace Helpers
    Public NotInheritable Class CsvExportHelper
        Private Sub New()
        End Sub

        Public Shared Sub Export(table As DataTable, filePath As String)
            If table Is Nothing Then Throw New ArgumentNullException(NameOf(table))
            Dim folderPath = Path.GetDirectoryName(filePath)
            If Not String.IsNullOrWhiteSpace(folderPath) Then IO.Directory.CreateDirectory(folderPath)
            Using writer As New StreamWriter(filePath, False, New UTF8Encoding(True))
                writer.WriteLine(String.Join(",", table.Columns.Cast(Of DataColumn)().Select(Function(column) Escape(SafeSpreadsheetText(column.ColumnName)))))
                For Each row As DataRow In table.Rows
                    writer.WriteLine(String.Join(",", table.Columns.Cast(Of DataColumn)().Select(Function(column) Escape(FormatValue(row(column))))))
                Next
            End Using
        End Sub

        Private Shared Function FormatValue(value As Object) As String
            If value Is Nothing OrElse value Is DBNull.Value Then Return String.Empty
            If TypeOf value Is String Then Return SafeSpreadsheetText(DirectCast(value, String))
            If TypeOf value Is DateTime Then Return DirectCast(value, DateTime).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
            If TypeOf value Is Decimal Then Return DirectCast(value, Decimal).ToString(CultureInfo.InvariantCulture)
            Return Convert.ToString(value, CultureInfo.InvariantCulture)
        End Function

        Private Shared Function Escape(value As String) As String
            Dim clean = If(value, String.Empty)
            If clean.Contains(",", StringComparison.Ordinal) OrElse clean.Contains("""", StringComparison.Ordinal) OrElse clean.Contains(ControlChars.Cr) OrElse clean.Contains(ControlChars.Lf) Then
                Return """" & clean.Replace("""", """""") & """"
            End If
            Return clean
        End Function

        Public Shared Function SafeSpreadsheetText(value As String) As String
            Dim text = If(value, String.Empty)
            Dim trimmed = text.TrimStart()
            If trimmed.Length > 0 AndAlso "=+-@".Contains(trimmed(0)) Then Return "'" & text
            If text.StartsWith(ControlChars.Tab) OrElse text.StartsWith(ControlChars.Cr) OrElse text.StartsWith(ControlChars.Lf) Then Return "'" & text
            Return text
        End Function
    End Class
End Namespace
