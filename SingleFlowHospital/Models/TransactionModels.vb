Option Strict On
Option Explicit On
Option Infer On

Imports System.Text.Json.Serialization

Namespace Models
    Public NotInheritable Class PatientRegistrationInput
        Public Property NationalId As String = String.Empty
        Public Property FullName As String = String.Empty
        Public Property BirthDate As Date
        Public Property Gender As String = String.Empty
        Public Property Address As String = String.Empty
        Public Property Phone As String = String.Empty
        Public Property Email As String = String.Empty
    End Class

    Public NotInheritable Class RegistrationTicket
        <JsonPropertyName("id")>
        Public Property Id As Guid
        <JsonPropertyName("registration_code")>
        Public Property RegistrationCode As String = String.Empty
        <JsonPropertyName("queue_label")>
        Public Property QueueLabel As String = String.Empty
        <JsonPropertyName("service_date")>
        Public Property ServiceDate As Date
        <JsonPropertyName("patient_id")>
        Public Property PatientId As Guid
        <JsonPropertyName("medical_record_no")>
        Public Property MedicalRecordNo As String = String.Empty
        <JsonPropertyName("patient_name")>
        Public Property PatientName As String = String.Empty
        <JsonPropertyName("clinic_name")>
        Public Property ClinicName As String = String.Empty
        <JsonPropertyName("doctor_name")>
        Public Property DoctorName As String = String.Empty
        <JsonPropertyName("start_time")>
        Public Property StartTime As String = String.Empty
        <JsonPropertyName("payer_type")>
        Public Property PayerType As String = String.Empty
        <JsonPropertyName("flow_status")>
        Public Property FlowStatus As String = String.Empty
    End Class

    Public NotInheritable Class BpjsValidationResult
        <JsonPropertyName("format_valid")>
        Public Property FormatValid As Boolean
        <JsonPropertyName("active")>
        Public Property Active As Boolean
        <JsonPropertyName("message")>
        Public Property Message As String = String.Empty
        <JsonPropertyName("patient_name")>
        Public Property PatientName As String = String.Empty
    End Class

    Public NotInheritable Class CheckInResult
        <JsonPropertyName("id")>
        Public Property Id As Guid
        <JsonPropertyName("queue_label")>
        Public Property QueueLabel As String = String.Empty
        <JsonPropertyName("patient_name")>
        Public Property PatientName As String = String.Empty
        <JsonPropertyName("status")>
        Public Property Status As String = String.Empty
    End Class

    Public NotInheritable Class QueueCallResult
        <JsonPropertyName("call_id")>
        Public Property CallId As Long
        <JsonPropertyName("registration_id")>
        Public Property RegistrationId As Guid
        <JsonPropertyName("unit_name")>
        Public Property UnitName As String = String.Empty
        <JsonPropertyName("queue_label")>
        Public Property QueueLabel As String = String.Empty
        <JsonPropertyName("patient_name")>
        Public Property PatientName As String = String.Empty
        <JsonPropertyName("clinic_name")>
        Public Property ClinicName As String = String.Empty
        <JsonPropertyName("counter_name")>
        Public Property CounterName As String = String.Empty
        <JsonPropertyName("call_message")>
        Public Property CallMessage As String = String.Empty
        <JsonPropertyName("called_at")>
        Public Property CalledAt As DateTimeOffset
    End Class

    Public NotInheritable Class MedicalSaveResult
        <JsonPropertyName("medical_record_id")>
        Public Property MedicalRecordId As Guid
        <JsonPropertyName("next_status")>
        Public Property NextStatus As String = String.Empty
        <JsonPropertyName("prescription_count")>
        Public Property PrescriptionCount As Integer
    End Class

    Public NotInheritable Class PharmacyProcessResult
        <JsonPropertyName("success")>
        Public Property Success As Boolean
        <JsonPropertyName("next_status")>
        Public Property NextStatus As String = String.Empty
    End Class

    Public NotInheritable Class PaymentReceipt
        <JsonPropertyName("id")>
        Public Property Id As Guid
        <JsonPropertyName("pendaftaran_id")>
        Public Property RegistrationId As Guid
        <JsonPropertyName("invoice_no")>
        Public Property InvoiceNo As String = String.Empty
        <JsonPropertyName("payer_type")>
        Public Property PayerType As String = String.Empty
        <JsonPropertyName("registration_fee")>
        Public Property RegistrationFee As Decimal
        <JsonPropertyName("consultation_fee")>
        Public Property ConsultationFee As Decimal
        <JsonPropertyName("action_fee")>
        Public Property ActionFee As Decimal
        <JsonPropertyName("medicine_fee")>
        Public Property MedicineFee As Decimal
        <JsonPropertyName("total_bill")>
        Public Property TotalBill As Decimal
        <JsonPropertyName("bpjs_covered")>
        Public Property BpjsCovered As Boolean
        <JsonPropertyName("patient_amount")>
        Public Property PatientAmount As Decimal
        <JsonPropertyName("payment_method")>
        Public Property PaymentMethod As String = String.Empty
        <JsonPropertyName("amount_paid")>
        Public Property AmountPaid As Decimal
        <JsonPropertyName("change_amount")>
        Public Property ChangeAmount As Decimal
        <JsonPropertyName("payment_status")>
        Public Property PaymentStatus As String = String.Empty
        <JsonPropertyName("paid_at")>
        Public Property PaidAt As DateTimeOffset?
    End Class

    Public NotInheritable Class MedicalActionLine
        Public Property ActionId As Guid
        Public Property Code As String = String.Empty
        Public Property Name As String = String.Empty
        Public Property Quantity As Integer = 1
        Public Property UnitPrice As Decimal
        Public ReadOnly Property Subtotal As Decimal
            Get
                Return Quantity * UnitPrice
            End Get
        End Property
    End Class

    Public NotInheritable Class PrescriptionLine
        Public Property MedicineId As Guid
        Public Property Code As String = String.Empty
        Public Property Name As String = String.Empty
        Public Property Dosage As String = String.Empty
        Public Property Frequency As String = String.Empty
        Public Property DurationDays As Integer = 1
        Public Property Quantity As Integer = 1
        Public Property UnitPrice As Decimal
        Public ReadOnly Property Subtotal As Decimal
            Get
                Return Quantity * UnitPrice
            End Get
        End Property
    End Class
End Namespace
