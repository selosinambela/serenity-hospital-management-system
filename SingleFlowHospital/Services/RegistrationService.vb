Option Strict On
Option Explicit On
Option Infer On

Imports System.Globalization
Imports SingleFlowHospital.Models

Namespace Services
    Public NotInheritable Class RegistrationService
        Private ReadOnly client As SupabaseRestClient

        Public Sub New(client As SupabaseRestClient)
            Me.client = client
        End Sub

        Public Function ValidateBpjsAsync(cardNumber As String, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of BpjsValidationResult)
            Return client.RpcAsync(Of BpjsValidationResult)("validate_bpjs_card", New With {.p_card_no = cardNumber}, cancellationToken)
        End Function

        Public Function GetAvailableSchedulesAsync(serviceDate As Date, Optional clinicId As Guid? = Nothing,
                                                   Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Dim query = "select=*&schedule_date=eq." & serviceDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) &
                        "&active=eq.true&order=start_time.asc,doctor_name.asc&limit=500"
            If clinicId.HasValue Then query &= "&poliklinik_id=eq." & clinicId.Value.ToString("D")
            Return client.GetTableAsync("v_schedule_master", query, cancellationToken)
        End Function

        Public Async Function RegisterAsync(patient As PatientRegistrationInput, scheduleId As Guid, channel As String,
                                            payerType As String, bpjsCardNumber As String, notes As String,
                                            Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of RegistrationTicket)
            Dim patientPayload As New Dictionary(Of String, Object) From {
                {"national_id", patient.NationalId},
                {"full_name", patient.FullName},
                {"birth_date", patient.BirthDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)},
                {"gender", patient.Gender},
                {"address", patient.Address},
                {"phone", If(String.IsNullOrWhiteSpace(patient.Phone), Nothing, patient.Phone)},
                {"email", If(String.IsNullOrWhiteSpace(patient.Email), Nothing, patient.Email)}
            }
            Dim payload As New Dictionary(Of String, Object) From {
                {"p_patient", patientPayload},
                {"p_schedule_id", scheduleId},
                {"p_channel", channel},
                {"p_payer_type", payerType},
                {"p_bpjs_card_no", If(String.Equals(payerType, "BPJS", StringComparison.OrdinalIgnoreCase), bpjsCardNumber, Nothing)},
                {"p_notes", If(String.IsNullOrWhiteSpace(notes), Nothing, notes.Trim())}
            }
            Return Await client.RpcAsync(Of RegistrationTicket)("register_patient_and_queue", payload, cancellationToken)
        End Function

        Public Function GetRegistrationsAsync(serviceDate As Date, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Dim query = "select=*&service_date=eq." & serviceDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) &
                        "&order=registered_at.desc&limit=2000"
            Return client.GetTableAsync("v_registration_queue", query, cancellationToken)
        End Function

        Public Function UpdateBasicAsync(registrationId As Guid, channel As String, payerType As String, bpjsCardNo As String, notes As String,
                                         Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of Boolean)
            Dim payload As New Dictionary(Of String, Object) From {
                {"p_registration_id", registrationId}, {"p_channel", channel}, {"p_payer_type", payerType},
                {"p_bpjs_card_no", If(String.IsNullOrWhiteSpace(bpjsCardNo), Nothing, bpjsCardNo)},
                {"p_notes", If(String.IsNullOrWhiteSpace(notes), Nothing, notes)}
            }
            Return client.RpcAsync(Of Boolean)("update_registration_basic", payload, cancellationToken)
        End Function

        Public Function CancelAsync(registrationId As Guid, reason As String, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of Boolean)
            Return client.RpcAsync(Of Boolean)("cancel_registration", New With {.p_registration_id = registrationId, .p_reason = reason}, cancellationToken)
        End Function

        Public Function DeleteAsync(registrationId As Guid, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of Boolean)
            Return client.RpcAsync(Of Boolean)("delete_registration", New With {.p_registration_id = registrationId}, cancellationToken)
        End Function
    End Class
End Namespace
