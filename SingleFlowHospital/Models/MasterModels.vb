Option Strict On
Option Explicit On
Option Infer On

Namespace Models
    Public NotInheritable Class LookupItem
        Public Property Id As Guid
        Public Property Display As String = String.Empty
        Public Property Secondary As String = String.Empty
        Public Property NumericValue As Decimal
        Public Property IntegerValue As Integer

        Public Overrides Function ToString() As String
            Return Display
        End Function
    End Class

    Public Enum EditorFieldType
        Text
        MultilineText
        IntegerNumber
        DecimalNumber
        DateValue
        TimeValue
        BooleanValue
        Choice
        Lookup
        Password
    End Enum

    Public NotInheritable Class EditorFieldDefinition
        Public Property Key As String = String.Empty
        Public Property Label As String = String.Empty
        Public Property FieldType As EditorFieldType
        Public Property Required As Boolean
        Public Property MaxLength As Integer = 250
        Public Property Choices As IReadOnlyList(Of String) = Array.Empty(Of String)()
        Public Property LookupItems As IReadOnlyList(Of LookupItem) = Array.Empty(Of LookupItem)()
        Public Property AllowEmptyLookup As Boolean
    End Class
End Namespace
