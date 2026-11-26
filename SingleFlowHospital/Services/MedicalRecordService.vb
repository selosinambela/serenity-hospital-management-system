Option Strict On
Option Explicit On
Option Infer On

Imports System.Linq
Imports System.Globalization
Imports SingleFlowHospital.Models

Namespace Services
    Public NotInheritable Class MedicalRecordService
        Private ReadOnly client As SupabaseRestClient

        Public Sub New(client As SupabaseRestClient)
            Me.client = client
        End Sub

        Public Function GetActiveQueueAsync(serviceDate As Date, Optional doctorId As Guid? = Nothing,
                                            Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Dim query = "select=*&service_date=eq." & serviceDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) &
                        "&flow_status=in.(ANTREAN_POLI,SEDANG_DIPERIKSA)&order=checkin_at.asc&limit=500"
            If doctorId.HasValue Then query &= "&doctor_id=eq." & doctorId.Value.ToString("D")
            Return client.GetTableAsync("v_registration_queue", query, cancellationToken)
        End Function

        Public Function GetHistoryAsync(patientId As Guid, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Return client.GetTableAsync("v_medical_history", "select=*&pasien_id=eq." & patientId.ToString("D") & "&order=service_date.desc&limit=100", cancellationToken)
        End Function

        Public Function GetMedicalRecordAsync(registrationId As Guid, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Return client.GetTableAsync("rekam_medis", "select=*&pendaftaran_id=eq." & registrationId.ToString("D") & "&limit=1", cancellationToken)
        End Function

        Public Function GetActionDetailsAsync(registrationId As Guid, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Return client.GetTableAsync("v_medical_action_detail", "select=*&registration_id=eq." & registrationId.ToString("D") & "&order=name.asc", cancellationToken)
        End Function

        Public Function GetPrescriptionDetailsAsync(registrationId As Guid, Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of DataTable)
            Return client.GetTableAsync("v_prescription_detail", "select=*&registration_id=eq." & registrationId.ToString("D") & "&order=name.asc", cancellationToken)
        End Function

        Public Function SaveAsync(registrationId As Guid, mainComplaint As String, systolic As Integer?, diastolic As Integer?,
                                  temperature As Decimal?, weight As Decimal?, diagnosis As String, actionsSummary As String,
                                  clinicalNotes As String, actions As IEnumerable(Of MedicalActionLine),
                                  prescription As IEnumerable(Of PrescriptionLine), prescriptionNotes As String,
                                  Optional cancellationToken As Threading.CancellationToken = Nothing) As Task(Of MedicalSaveResult)
            Dim actionPayload = actions.Select(Function(item) New Dictionary(Of String, Object) From {
                {"action_id", item.ActionId}, {"quantity", item.Quantity}
            }).ToList()
            Dim prescriptionPayload = prescription.Select(Function(item) New Dictionary(Of String, Object) From {
                {"medicine_id", item.MedicineId}, {"dosage", item.Dosage}, {"frequency", item.Frequency},
                {"duration_days", item.DurationDays}, {"quantity", item.Quantity}
            }).ToList()

            Dim payload As New Dictionary(Of String, Object) From {
                {"p_registration_id", registrationId},
                {"p_main_complaint", mainComplaint},
                {"p_systolic", If(systolic.HasValue, CType(systolic.Value, Object), Nothing)},
                {"p_diastolic", If(diastolic.HasValue, CType(diastolic.Value, Object), Nothing)},
                {"p_temperature", If(temperature.HasValue, CType(temperature.Value, Object), Nothing)},
                {"p_weight", If(weight.HasValue, CType(weight.Value, Object), Nothing)},
                {"p_diagnosis", diagnosis},
                {"p_actions_summary", If(String.IsNullOrWhiteSpace(actionsSummary), Nothing, actionsSummary)},
                {"p_clinical_notes", If(String.IsNullOrWhiteSpace(clinicalNotes), Nothing, clinicalNotes)},
                {"p_actions", actionPayload},
                {"p_prescription", prescriptionPayload},
                {"p_prescription_notes", If(String.IsNullOrWhiteSpace(prescriptionNotes), Nothing, prescriptionNotes)}
            }
            Return client.RpcAsync(Of MedicalSaveResult)("save_medical_record", payload, cancellationToken)
        End Function
    End Class
End Namespace
