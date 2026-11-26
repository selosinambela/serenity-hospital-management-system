Option Strict On
Option Explicit On
Option Infer On

Imports System.IO
Imports QRCoder

Namespace Helpers
    Public NotInheritable Class QrCodeHelper
        Private Sub New()
        End Sub

        Public Shared Function CreateBitmap(payload As String, Optional pixelsPerModule As Integer = 12) As Bitmap
            If String.IsNullOrWhiteSpace(payload) Then Throw New ArgumentException("Payload QR Code tidak boleh kosong.", NameOf(payload))
            Using generator As New QRCodeGenerator()
                Using data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q)
                    Dim renderer As New PngByteQRCode(data)
                    Dim bytes = renderer.GetGraphic(pixelsPerModule)
                    Using stream As New MemoryStream(bytes)
                        Using temporary = Image.FromStream(stream)
                            Return New Bitmap(temporary)
                        End Using
                    End Using
                End Using
            End Using
        End Function
    End Class
End Namespace
