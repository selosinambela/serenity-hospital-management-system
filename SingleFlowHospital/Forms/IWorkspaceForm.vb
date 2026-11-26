Option Strict On
Option Explicit On
Option Infer On

Namespace Forms
    Public Interface IWorkspaceForm
        ReadOnly Property WorkspaceTitle As String
        Function RefreshDataAsync() As Task
    End Interface
End Namespace
