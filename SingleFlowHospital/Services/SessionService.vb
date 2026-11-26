Option Strict On
Option Explicit On
Option Infer On

Imports System.Linq
Imports SingleFlowHospital.Models

Namespace Services
    Public NotInheritable Class SessionService
        Public Event SessionChanged As EventHandler
        Private currentUserValue As SessionUser

        Public Property CurrentUser As SessionUser
            Get
                Return currentUserValue
            End Get
            Private Set(value As SessionUser)
                currentUserValue = value
            End Set
        End Property

        Public ReadOnly Property IsSignedIn As Boolean
            Get
                Return CurrentUser IsNot Nothing AndAlso CurrentUser.Active
            End Get
        End Property

        Public Sub Start(user As SessionUser)
            If user Is Nothing Then Throw New ArgumentNullException(NameOf(user))
            CurrentUser = user
            RaiseEvent SessionChanged(Me, EventArgs.Empty)
        End Sub

        Public Sub Clear()
            CurrentUser = Nothing
            RaiseEvent SessionChanged(Me, EventArgs.Empty)
        End Sub

        Public Function HasRole(ParamArray roles As String()) As Boolean
            Return IsSignedIn AndAlso roles.Any(Function(role) String.Equals(role, CurrentUser.Role, StringComparison.OrdinalIgnoreCase))
        End Function
    End Class
End Namespace
