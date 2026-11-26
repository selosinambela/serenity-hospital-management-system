Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Helpers
Imports SingleFlowHospital.Models

Namespace Forms
    Partial Public Class TicketForm
        Private ReadOnly ticket As RegistrationTicket

        Public Sub New(value As RegistrationTicket)
            InitializeComponent()
            ticket = value
            lblQueue.Text = ticket.QueueLabel
            lblPatient.Text = "Pasien: " & ticket.PatientName
            lblMedicalRecord.Text = "No. RM: " & ticket.MedicalRecordNo
            lblClinic.Text = "Poliklinik: " & ticket.ClinicName
            lblDoctor.Text = "Dokter: " & ticket.DoctorName
            lblDate.Text = "Jadwal: " & ticket.ServiceDate.ToString("dd MMMM yyyy") & "  " & ticket.StartTime
            lblPayer.Text = "Penjamin: " & ticket.PayerType
            lblCode.Text = "Kode tiket: " & ticket.RegistrationCode
            picQr.Image = QrCodeHelper.CreateBitmap(ticket.RegistrationCode, 14)
        End Sub

        Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
            PrintHelper.PreviewTicket(Me, ticket, picQr.Image)
        End Sub

        Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
            Close()
        End Sub

        Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
            If picQr.Image IsNot Nothing Then
                picQr.Image.Dispose()
                picQr.Image = Nothing
            End If
            MyBase.OnFormClosed(e)
        End Sub
    End Class
End Namespace
