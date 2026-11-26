Option Strict On
Option Explicit On
Option Infer On

Imports System.Drawing.Printing
Imports SingleFlowHospital.Models

Namespace Helpers
    Public NotInheritable Class ReceiptPrintData
        Public Property HospitalName As String = AppConfig.HospitalName
        Public Property InvoiceNo As String = String.Empty
        Public Property RegistrationCode As String = String.Empty
        Public Property PatientName As String = String.Empty
        Public Property MedicalRecordNo As String = String.Empty
        Public Property ClinicName As String = String.Empty
        Public Property DoctorName As String = String.Empty
        Public Property PayerType As String = String.Empty
        Public Property RegistrationFee As Decimal
        Public Property ConsultationFee As Decimal
        Public Property ActionFee As Decimal
        Public Property MedicineFee As Decimal
        Public Property TotalBill As Decimal
        Public Property PatientAmount As Decimal
        Public Property AmountPaid As Decimal
        Public Property ChangeAmount As Decimal
        Public Property PaymentMethod As String = String.Empty
        Public Property PaymentStatus As String = String.Empty
        Public Property PaidAt As DateTime = DateTime.Now
    End Class

    Public NotInheritable Class PrintHelper
        Private Sub New()
        End Sub

        Public Shared Sub PreviewReceipt(owner As IWin32Window, data As ReceiptPrintData)
            Dim document As New PrintDocument() With {.DocumentName = data.InvoiceNo}
            document.DefaultPageSettings.Margins = New Margins(40, 40, 35, 35)
            AddHandler document.PrintPage, Sub(sender, e) DrawReceipt(e.Graphics, e.MarginBounds, data)
            Using preview As New PrintPreviewDialog() With {
                .Document = document,
                .Width = 1000,
                .Height = 760,
                .AutoScaleMode = AutoScaleMode.Dpi,
                .Font = Theme.FontBody,
                .Icon = BrandAssets.HospitalIcon,
                .StartPosition = FormStartPosition.CenterParent
            }
                preview.ShowDialog(owner)
            End Using
            document.Dispose()
        End Sub

        Public Shared Sub PreviewTicket(owner As IWin32Window, ticket As RegistrationTicket, qrImage As Image)
            Dim document As New PrintDocument() With {.DocumentName = ticket.RegistrationCode}
            document.DefaultPageSettings.Margins = New Margins(50, 50, 40, 40)
            AddHandler document.PrintPage,
                Sub(sender, e)
                    Dim g = e.Graphics
                    Dim bounds = e.MarginBounds
                    Using titleFont As Font = Theme.CreateFont(17.0F, FontStyle.Bold),
                          queueFont As Font = Theme.CreateFont(36.0F, FontStyle.Bold),
                          bodyFont As Font = Theme.CreateFont(10.0F),
                          brush As New SolidBrush(Theme.TextPrimary),
                          accentBrush As New SolidBrush(Theme.PrimaryDark)
                        g.DrawString(AppConfig.HospitalName, titleFont, brush, bounds.Left, bounds.Top)
                        g.DrawString("TIKET PENDAFTARAN", Theme.FontSubtitle, brush, bounds.Left, bounds.Top + 42)
                        g.DrawString(ticket.QueueLabel, queueFont, accentBrush, bounds.Left, bounds.Top + 82)
                        Dim y = bounds.Top + 145
                        g.DrawString("Pasien: " & ticket.PatientName, bodyFont, brush, bounds.Left, y) : y += 27
                        g.DrawString("No. RM: " & ticket.MedicalRecordNo, bodyFont, brush, bounds.Left, y) : y += 27
                        g.DrawString("Poli: " & ticket.ClinicName, bodyFont, brush, bounds.Left, y) : y += 27
                        g.DrawString("Dokter: " & ticket.DoctorName, bodyFont, brush, bounds.Left, y) : y += 27
                        g.DrawString("Tanggal: " & ticket.ServiceDate.ToString("dd MMMM yyyy"), bodyFont, brush, bounds.Left, y) : y += 27
                        g.DrawString("Kode: " & ticket.RegistrationCode, bodyFont, brush, bounds.Left, y)
                        g.DrawImage(qrImage, bounds.Right - 230, bounds.Top + 75, 200, 200)
                    End Using
                End Sub
            Using preview As New PrintPreviewDialog() With {.Document = document, .Width = 900, .Height = 700, .AutoScaleMode = AutoScaleMode.Dpi, .Font = Theme.FontBody, .Icon = BrandAssets.HospitalIcon, .StartPosition = FormStartPosition.CenterParent}
                preview.ShowDialog(owner)
            End Using
            document.Dispose()
        End Sub

        Private Shared Sub DrawReceipt(graphics As Graphics, bounds As Rectangle, data As ReceiptPrintData)
            Using titleFont As Font = Theme.CreateFont(17.0F, FontStyle.Bold),
                  headingFont As Font = Theme.CreateFont(12.0F, FontStyle.Bold),
                  bodyFont As Font = Theme.CreateFont(10.0F),
                  totalFont As Font = Theme.CreateFont(13.0F, FontStyle.Bold),
                  primaryBrush As New SolidBrush(Theme.TextPrimary),
                  secondaryBrush As New SolidBrush(Theme.TextSecondary),
                  accentBrush As New SolidBrush(Theme.PrimaryDark),
                  linePen As New Pen(Theme.Border, 1)

                Dim y = bounds.Top
                graphics.DrawString(data.HospitalName, titleFont, primaryBrush, bounds.Left, y)
                y += 35
                graphics.DrawString(If(data.PayerType = "BPJS", "BUKTI LAYANAN BPJS", "STRUK PEMBAYARAN"), headingFont, accentBrush, bounds.Left, y)
                y += 30
                graphics.DrawString("Invoice: " & data.InvoiceNo, bodyFont, primaryBrush, bounds.Left, y)
                graphics.DrawString(data.PaidAt.ToString("dd/MM/yyyy HH:mm"), bodyFont, secondaryBrush, bounds.Right - 170, y)
                y += 25
                graphics.DrawLine(linePen, bounds.Left, y, bounds.Right, y)
                y += 15
                DrawPair(graphics, bodyFont, primaryBrush, bounds, y, "Pasien", data.PatientName) : y += 24
                DrawPair(graphics, bodyFont, primaryBrush, bounds, y, "No. RM", data.MedicalRecordNo) : y += 24
                DrawPair(graphics, bodyFont, primaryBrush, bounds, y, "Registrasi", data.RegistrationCode) : y += 24
                DrawPair(graphics, bodyFont, primaryBrush, bounds, y, "Poli / Dokter", data.ClinicName & " / " & data.DoctorName) : y += 30
                graphics.DrawLine(linePen, bounds.Left, y, bounds.Right, y) : y += 15
                DrawMoney(graphics, bodyFont, primaryBrush, bounds, y, "Biaya pendaftaran", data.RegistrationFee) : y += 24
                DrawMoney(graphics, bodyFont, primaryBrush, bounds, y, "Jasa konsultasi", data.ConsultationFee) : y += 24
                DrawMoney(graphics, bodyFont, primaryBrush, bounds, y, "Tindakan medis", data.ActionFee) : y += 24
                DrawMoney(graphics, bodyFont, primaryBrush, bounds, y, "Obat", data.MedicineFee) : y += 28
                graphics.DrawLine(linePen, bounds.Left, y, bounds.Right, y) : y += 15
                DrawMoney(graphics, totalFont, primaryBrush, bounds, y, "TOTAL LAYANAN", data.TotalBill) : y += 32
                DrawMoney(graphics, totalFont, accentBrush, bounds, y, "BEBAN PASIEN", data.PatientAmount) : y += 34
                DrawPair(graphics, bodyFont, primaryBrush, bounds, y, "Metode / Status", data.PaymentMethod & " / " & data.PaymentStatus) : y += 24
                If data.PayerType <> "BPJS" Then
                    DrawMoney(graphics, bodyFont, primaryBrush, bounds, y, "Dibayar", data.AmountPaid) : y += 24
                    DrawMoney(graphics, bodyFont, primaryBrush, bounds, y, "Kembalian", data.ChangeAmount) : y += 28
                End If
                graphics.DrawString("Terima kasih. Semoga lekas sehat.", bodyFont, secondaryBrush, bounds.Left, y)
            End Using
        End Sub

        Private Shared Sub DrawPair(graphics As Graphics, font As Font, brush As Brush, bounds As Rectangle, y As Integer, label As String, value As String)
            graphics.DrawString(label, font, brush, bounds.Left, y)
            graphics.DrawString(value, font, brush, bounds.Left + 160, y)
        End Sub

        Private Shared Sub DrawMoney(graphics As Graphics, font As Font, brush As Brush, bounds As Rectangle, y As Integer, label As String, value As Decimal)
            graphics.DrawString(label, font, brush, bounds.Left, y)
            Dim text = FormatHelper.Rupiah(value)
            Dim size = graphics.MeasureString(text, font)
            graphics.DrawString(text, font, brush, bounds.Right - size.Width, y)
        End Sub
    End Class
End Namespace
