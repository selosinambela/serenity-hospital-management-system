Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Helpers
Imports SingleFlowHospital.Services

Namespace Forms
    Partial Public Class LoginForm
        Public Sub New()
            InitializeComponent()
            AddHandler Shown, Sub(sender, e) txtUsername.Focus()
        End Sub

        Private Async Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
            Await PerformLoginAsync(txtUsername.Text, txtPassword.Text)
        End Sub

        Private Async Function PerformLoginAsync(username As String, password As String) As Task
            lblStatus.Text = String.Empty
            If String.IsNullOrWhiteSpace(username) OrElse String.IsNullOrWhiteSpace(password) Then
                lblStatus.Text = "Username dan password wajib diisi."
                Return
            End If

            SetBusy(True)
            Try
                Await ServiceHub.Auth.LoginAsync(username, password)
                txtPassword.Clear()
                Hide()
                Using main As New MainForm()
                    main.ShowDialog(Me)
                End Using
                Show()
                txtUsername.Focus()
            Catch ex As Exception
                lblStatus.Text = ex.Message
                txtPassword.Clear()
                txtPassword.Focus()
            Finally
                SetBusy(False)
            End Try
        End Function

        Private Sub SetBusy(busy As Boolean)
            btnLogin.Enabled = Not busy
            txtUsername.Enabled = Not busy
            txtPassword.Enabled = Not busy
            UseWaitCursor = busy
        End Sub
    End Class
End Namespace
