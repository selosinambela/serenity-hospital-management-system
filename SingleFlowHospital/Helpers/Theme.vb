Option Strict On
Option Explicit On
Option Infer On

Imports System.Drawing.Text

Namespace Helpers
    Public NotInheritable Class Theme
        Private Sub New()
        End Sub

        Public Shared ReadOnly Primary As Color = ColorTranslator.FromHtml("#20B2AA")
        Public Shared ReadOnly PrimaryDark As Color = ColorTranslator.FromHtml("#168A84")
        Public Shared ReadOnly Background As Color = ColorTranslator.FromHtml("#FFF8DC")
        Public Shared ReadOnly Surface As Color = ColorTranslator.FromHtml("#FFFFFF")
        Public Shared ReadOnly Selection As Color = ColorTranslator.FromHtml("#E0F5F3")
        Public Shared ReadOnly TextPrimary As Color = ColorTranslator.FromHtml("#1E293B")
        Public Shared ReadOnly TextSecondary As Color = ColorTranslator.FromHtml("#475569")
        Public Shared ReadOnly Border As Color = ColorTranslator.FromHtml("#D6E4E3")
        Public Shared ReadOnly Success As Color = ColorTranslator.FromHtml("#16A34A")
        Public Shared ReadOnly Warning As Color = ColorTranslator.FromHtml("#D97706")
        Public Shared ReadOnly Danger As Color = ColorTranslator.FromHtml("#DC2626")
        Public Shared ReadOnly Info As Color = ColorTranslator.FromHtml("#2563EB")
        Public Shared ReadOnly Muted As Color = ColorTranslator.FromHtml("#94A3B8")

        Private Shared ReadOnly activeFontFamily As FontFamily = ResolveFontFamily()

        Public Shared ReadOnly FontBody As Font = CreateFont(9.75F)
        Public Shared ReadOnly FontBodyBold As Font = CreateFont(9.75F, FontStyle.Bold)
        Public Shared ReadOnly FontSmall As Font = CreateFont(9.0F)
        Public Shared ReadOnly FontSmallBold As Font = CreateFont(9.0F, FontStyle.Bold)
        Public Shared ReadOnly FontTable As Font = CreateFont(9.0F)
        Public Shared ReadOnly FontTableBold As Font = CreateFont(9.0F, FontStyle.Bold)
        Public Shared ReadOnly FontTitle As Font = CreateFont(17.0F, FontStyle.Bold)
        Public Shared ReadOnly FontSubtitle As Font = CreateFont(13.0F, FontStyle.Bold)
        Public Shared ReadOnly FontBrand As Font = CreateFont(18.0F, FontStyle.Bold)
        Public Shared ReadOnly FontMetric As Font = CreateFont(22.0F, FontStyle.Bold)
        Public Shared ReadOnly FontQueue As Font = CreateFont(36.0F, FontStyle.Bold)

        Public Shared ReadOnly Property FontName As String
            Get
                Return activeFontFamily.Name
            End Get
        End Property

        Public Shared Function CreateFont(size As Single, Optional style As FontStyle = FontStyle.Regular) As Font
            Return New Font(activeFontFamily, size, style, GraphicsUnit.Point)
        End Function

        Private Shared Function ResolveFontFamily() As FontFamily
            Dim installedFonts As New InstalledFontCollection()
            For Each family As FontFamily In installedFonts.Families
                If String.Equals(family.Name, "Poppins", StringComparison.OrdinalIgnoreCase) Then
                    Return New FontFamily(family.Name)
                End If
            Next
            Return New FontFamily("Segoe UI")
        End Function

        Public Shared Function StatusColor(status As String) As Color
            Select Case If(status, String.Empty).Trim().ToUpperInvariant()
                Case "SELESAI", "LUNAS", "DITANGGUNG_BPJS", "AKTIF", "HADIR"
                    Return Success
                Case "BATAL", "TIDAK_AKTIF"
                    Return Danger
                Case "SEDANG_DIPERIKSA", "DIPROSES"
                    Return Info
                Case "ANTREAN_APOTEK", "MENUNGGU_KASIR", "MENUNGGU_LOKET", "ANTREAN_POLI", "BELUM_DIBAYAR"
                    Return Warning
                Case Else
                    Return Muted
            End Select
        End Function
    End Class
End Namespace
