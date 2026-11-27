Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Helpers
Imports SingleFlowHospital.Services

Namespace Forms
    Partial Public Class RegistrationEditDialog
        Private bpjsValidated As Boolean

        Public Sub New(row As DataRow)
            InitializeComponent()
            cboChannel.SelectedItem = FormatHelper.SafeString(row, "channel")
            cboPayer.SelectedItem = FormatHelper.SafeString(row, "payer_type")
            txtBpjs.Text = FormatHelper.SafeString(row, "bpjs_card_no")
            txtNotes.Text = FormatHelper.SafeString(row, "notes")
            bpjsValidated = FormatHelper.SafeString(row, "bpjs_active").Equals("True", StringComparison.OrdinalIgnoreCase)
            UpdateBpjsState()
        End Sub

        Public ReadOnly Property ChannelValue As String
            Get
                Return Convert.ToString(cboChannel.SelectedItem)
            End Get
        End Property

        Public ReadOnly Property PayerValue As String
            Get
                Return Convert.ToString(cboPayer.SelectedItem)
            End Get
        End Property

        Public ReadOnly Property BpjsCardValue As String
            Get
                Return txtBpjs.Text.Trim()
            End Get
        End Property

        Public ReadOnly Property NotesValue As String
            Get
                Return txtNotes.Text.Trim()
            End Get
        End Property

        Private Sub cboPayer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboPayer.SelectedIndexChanged
            UpdateBpjsState()
        End Sub

        Private Sub UpdateBpjsState()
            Dim isBpjs = PayerValue = "BPJS"
            txtBpjs.Enabled = isBpjs
            btnCheckBpjs.Enabled = isBpjs
            If Not isBpjs Then
                txtBpjs.Clear()
                bpjsValidated = False
                lblBpjs.Text = String.Empty
            ElseIf bpjsValidated Then
                lblBpjs.Text = "Status BPJS aktif."
                lblBpjs.ForeColor = Theme.Success
            End If
        End Sub

        Private Sub txtBpjs_TextChanged(sender As Object, e As EventArgs) Handles txtBpjs.TextChanged
            If PayerValue = "BPJS" Then
                bpjsValidated = False
                lblBpjs.Text = "Belum diverifikasi"
                lblBpjs.ForeColor = Theme.TextSecondary
            End If
        End Sub

        Private Async Sub btnCheckBpjs_Click(sender As Object, e As EventArgs) Handles btnCheckBpjs.Click
            Try
                Dim card = ValidationHelper.ValidateBpjs(txtBpjs.Text)
                Dim result = Await ServiceHub.Registration.ValidateBpjsAsync(card)
                If IsDisposed OrElse Disposing Then Return
                If txtBpjs.Text.Trim() <> card OrElse PayerValue <> "BPJS" Then Return
                bpjsValidated = result.FormatValid AndAlso result.Active
                lblBpjs.Text = result.Message
                lblBpjs.ForeColor = If(bpjsValidated, Theme.Success, Theme.Danger)
            Catch ex As Exception
                bpjsValidated = False
                lblBpjs.Text = ex.Message
                lblBpjs.ForeColor = Theme.Danger
            End Try
        End Sub

        Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
            If PayerValue = "BPJS" AndAlso Not bpjsValidated Then
                MessageBox.Show(Me, "Validasi BPJS terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            DialogResult = DialogResult.OK
            Close()
        End Sub
    End Class
End Namespace
