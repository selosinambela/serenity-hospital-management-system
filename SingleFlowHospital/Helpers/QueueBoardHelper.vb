Option Strict On
Option Explicit On

Namespace Helpers
    Public NotInheritable Class QueueBoardHelper
        Private Sub New()
        End Sub

        Public Shared Function UnitForStatus(status As String) As String
            Select Case status
                Case "MENUNGGU_LOKET" : Return "LOKET"
                Case "ANTREAN_POLI", "SEDANG_DIPERIKSA" : Return "POLI"
                Case "ANTREAN_APOTEK" : Return "APOTEK"
                Case "MENUNGGU_KASIR" : Return "KASIR"
                Case Else : Return String.Empty
            End Select
        End Function

        ' Public display: no NIK, diagnosis, contact details, or patient names.
        Public Shared Function ActiveRows(source As DataTable) As DataTable
            Dim result As New DataTable()
            result.Columns.Add("Nomor antrean")
            result.Columns.Add("Unit tujuan")
            result.Columns.Add("Status layanan")
            For Each row As DataRow In source.Rows
                Dim status = FormatHelper.SafeString(row, "flow_status")
                Dim unit = UnitForStatus(status)
                If unit.Length > 0 Then result.Rows.Add(FormatHelper.SafeString(row, "queue_label"), unit, FormatHelper.StatusDisplay(status))
            Next
            Return result
        End Function

        Public Shared Function CallHistory(source As DataTable) As DataTable
            Dim result As New DataTable()
            result.Columns.Add("Nomor antrean")
            result.Columns.Add("Unit")
            result.Columns.Add("Loket / ruang")
            result.Columns.Add("Waktu panggil", GetType(Object))
            For Each row As DataRow In source.Rows
                result.Rows.Add(FormatHelper.SafeString(row, "queue_label"), FormatHelper.SafeString(row, "unit_name"),
                    FormatHelper.SafeString(row, "counter_name"), If(source.Columns.Contains("called_at"), row("called_at"), DBNull.Value))
            Next
            Return result
        End Function
    End Class
End Namespace
