Option Strict On
Option Explicit On
Option Infer On

Namespace Helpers
    Public NotInheritable Class BrandAssets
        Private Sub New()
        End Sub

        Private Shared ReadOnly logoImage As Image = LoadLogo()
        Private Shared ReadOnly logoIcon As Icon = LoadIcon()

        Public Shared ReadOnly Property HospitalLogo As Image
            Get
                Return logoImage
            End Get
        End Property

        Public Shared ReadOnly Property HospitalIcon As Icon
            Get
                Return logoIcon
            End Get
        End Property

        Private Shared Function LoadLogo() As Image
            Using stream = GetType(BrandAssets).Assembly.GetManifestResourceStream("SingleFlowHospital.Assets.HospitalLogo.png")
                If stream Is Nothing Then Throw New InvalidOperationException("Resource logo rumah sakit tidak ditemukan.")
                Using original = Image.FromStream(stream)
                    Return New Bitmap(original)
                End Using
            End Using
        End Function

        Private Shared Function LoadIcon() As Icon
            Using stream = GetType(BrandAssets).Assembly.GetManifestResourceStream("SingleFlowHospital.Assets.HospitalLogo.ico")
                If stream Is Nothing Then Throw New InvalidOperationException("Resource ikon rumah sakit tidak ditemukan.")
                Using original As New Icon(stream)
                    Return DirectCast(original.Clone(), Icon)
                End Using
            End Using
        End Function
    End Class
End Namespace
