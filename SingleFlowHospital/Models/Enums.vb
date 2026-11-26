Option Strict On
Option Explicit On
Option Infer On

Namespace Models
    Public Enum UserRole
        AdminLoket
        DokterPoli
        Apoteker
        Kasir
    End Enum

    Public Enum RegistrationChannel
        Loket
        Online
        Kiosk
    End Enum

    Public Enum PayerType
        Umum
        BPJS
    End Enum

    Public Enum MasterEntityKind
        Poliklinik
        Dokter
        JadwalDokter
        Pasien
        Obat
        TindakanMedis
        Pengguna
    End Enum

    Public Module EnumText
        Public Function RoleToDatabase(value As UserRole) As String
            Select Case value
                Case UserRole.AdminLoket : Return "ADMIN_LOKET"
                Case UserRole.DokterPoli : Return "DOKTER_POLI"
                Case UserRole.Apoteker : Return "APOTEKER"
                Case UserRole.Kasir : Return "KASIR"
                Case Else : Throw New ArgumentOutOfRangeException(NameOf(value))
            End Select
        End Function

        Public Function ParseRole(value As String) As UserRole
            Select Case value
                Case "ADMIN_LOKET" : Return UserRole.AdminLoket
                Case "DOKTER_POLI" : Return UserRole.DokterPoli
                Case "APOTEKER" : Return UserRole.Apoteker
                Case "KASIR" : Return UserRole.Kasir
                Case Else : Throw New ArgumentException("Peran pengguna tidak dikenal: " & value)
            End Select
        End Function

        Public Function RoleDisplay(value As String) As String
            Select Case value
                Case "ADMIN_LOKET" : Return "Admin / Loket"
                Case "DOKTER_POLI" : Return "Dokter / Poli"
                Case "APOTEKER" : Return "Apoteker"
                Case "KASIR" : Return "Kasir"
                Case Else : Return value
            End Select
        End Function

        Public Function ChannelToDatabase(value As RegistrationChannel) As String
            Return value.ToString().ToUpperInvariant()
        End Function

        Public Function PayerToDatabase(value As PayerType) As String
            Return If(value = PayerType.BPJS, "BPJS", "UMUM")
        End Function
    End Module
End Namespace
