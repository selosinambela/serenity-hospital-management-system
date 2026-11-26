Option Strict On
Option Explicit On
Option Infer On

Namespace Services
    Public NotInheritable Class ServiceHub
        Private Shared initialized As Boolean
        Private Shared restClientValue As SupabaseRestClient
        Private Shared sessionValue As SessionService
        Private Shared authValue As AuthService
        Private Shared masterValue As MasterDataService
        Private Shared registrationValue As RegistrationService
        Private Shared queueValue As QueueService
        Private Shared medicalValue As MedicalRecordService
        Private Shared pharmacyValue As PharmacyService
        Private Shared billingValue As BillingService
        Private Shared dashboardValue As DashboardService
        Private Shared reportValue As ReportService

        Private Sub New()
        End Sub

        Public Shared ReadOnly Property Session As SessionService
            Get
                EnsureInitialized()
                Return sessionValue
            End Get
        End Property

        Public Shared ReadOnly Property Auth As AuthService
            Get
                EnsureInitialized()
                Return authValue
            End Get
        End Property

        Public Shared ReadOnly Property MasterData As MasterDataService
            Get
                EnsureInitialized()
                Return masterValue
            End Get
        End Property

        Public Shared ReadOnly Property Registration As RegistrationService
            Get
                EnsureInitialized()
                Return registrationValue
            End Get
        End Property

        Public Shared ReadOnly Property Queue As QueueService
            Get
                EnsureInitialized()
                Return queueValue
            End Get
        End Property

        Public Shared ReadOnly Property MedicalRecord As MedicalRecordService
            Get
                EnsureInitialized()
                Return medicalValue
            End Get
        End Property

        Public Shared ReadOnly Property Pharmacy As PharmacyService
            Get
                EnsureInitialized()
                Return pharmacyValue
            End Get
        End Property

        Public Shared ReadOnly Property Billing As BillingService
            Get
                EnsureInitialized()
                Return billingValue
            End Get
        End Property

        Public Shared ReadOnly Property Dashboard As DashboardService
            Get
                EnsureInitialized()
                Return dashboardValue
            End Get
        End Property

        Public Shared ReadOnly Property Reports As ReportService
            Get
                EnsureInitialized()
                Return reportValue
            End Get
        End Property

        Public Shared Sub Initialize()
            If initialized Then Return
            restClientValue = New SupabaseRestClient(AppConfig.SupabaseUrl, AppConfig.SupabasePublishableKey)
            sessionValue = New SessionService()
            authValue = New AuthService(restClientValue, sessionValue)
            masterValue = New MasterDataService(restClientValue)
            registrationValue = New RegistrationService(restClientValue)
            queueValue = New QueueService(restClientValue)
            medicalValue = New MedicalRecordService(restClientValue)
            pharmacyValue = New PharmacyService(restClientValue)
            billingValue = New BillingService(restClientValue)
            dashboardValue = New DashboardService(restClientValue)
            reportValue = New ReportService(restClientValue)
            initialized = True
        End Sub

        Public Shared Sub Dispose()
            If Not initialized Then Return
            restClientValue.Dispose()
            restClientValue = Nothing
            sessionValue = Nothing
            authValue = Nothing
            masterValue = Nothing
            registrationValue = Nothing
            queueValue = Nothing
            medicalValue = Nothing
            pharmacyValue = Nothing
            billingValue = Nothing
            dashboardValue = Nothing
            reportValue = Nothing
            initialized = False
        End Sub

        Private Shared Sub EnsureInitialized()
            If Not initialized Then Initialize()
        End Sub
    End Class
End Namespace
