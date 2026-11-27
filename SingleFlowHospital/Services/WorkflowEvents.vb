Option Strict On
Option Explicit On

Namespace Services
    ' Local invalidation only; the database remains the authoritative workflow state.
    Public NotInheritable Class WorkflowEvents
        Public Shared Event Changed As EventHandler

        Private Sub New()
        End Sub

        Public Shared Sub Publish()
            Try
                RaiseEvent Changed(Nothing, EventArgs.Empty)
            Catch
                ' Notification failure must never report a committed RPC as failed.
                ' Each screen also polls the authoritative server state.
            End Try
        End Sub
    End Class
End Namespace
