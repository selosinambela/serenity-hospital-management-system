Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Helpers

Namespace Forms
    Partial Public Class TextPromptDialog
        Private ReadOnly requireValue As Boolean

        Public Sub New(title As String, prompt As String, Optional required As Boolean = False, Optional initialValue As String = "")
            InitializeComponent()
            Text = title
            lblPrompt.Text = prompt
            txtInput.Text = initialValue
            requireValue = required
            btnCancel.DialogResult = DialogResult.Cancel
        End Sub

        Public ReadOnly Property InputText As String
            Get
                Return txtInput.Text.Trim()
            End Get
        End Property

        Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
            If requireValue AndAlso txtInput.Text.Trim().Length < 3 Then
                MessageBox.Show(Me, "Isi minimal 3 karakter.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            DialogResult = DialogResult.OK
            Close()
        End Sub
    End Class
End Namespace
