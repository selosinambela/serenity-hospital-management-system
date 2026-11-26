Option Strict On
Option Explicit On
Option Infer On

Imports System.Linq
Imports SingleFlowHospital.Helpers
Imports SingleFlowHospital.Services

Namespace Forms
    Partial Public Class MainForm
        Private currentWorkspace As Form
        Private queueDisplay As QueueDisplayForm
        Private loggedOut As Boolean
        Private ReadOnly clockTimer As New System.Windows.Forms.Timer() With {.Interval = 1000}

        Public Sub New()
            InitializeComponent()
            Dim user = ServiceHub.Session.CurrentUser
            If user Is Nothing Then Throw New InvalidOperationException("Sesi pengguna tidak tersedia.")
            lblUser.Text = user.FullName
            lblRole.Text = user.RoleDisplay
            ConfigureRoleAccess(user.Role)
            AddHandler clockTimer.Tick, AddressOf UpdateClock
            clockTimer.Start()
            UpdateClock(Nothing, EventArgs.Empty)
            AddHandler Shown, Sub(sender, e) OpenWorkspace(New DashboardForm())
        End Sub

        Private Sub ConfigureRoleAccess(role As String)
            If Not ({"ADMIN_LOKET", "DOKTER_POLI", "APOTEKER", "KASIR"}).Contains(role, StringComparer.Ordinal) Then
                Throw New UnauthorizedAccessException("Peran pengguna tidak dikenal.")
            End If
            Dim isAdmin = role = "ADMIN_LOKET"
            btnRegistration.Visible = isAdmin
            btnCheckIn.Visible = isAdmin
            btnQueue.Visible = isAdmin OrElse role = "DOKTER_POLI"
            btnMedical.Visible = isAdmin OrElse role = "DOKTER_POLI"
            btnPharmacy.Visible = isAdmin OrElse role = "APOTEKER"
            btnCashier.Visible = isAdmin OrElse role = "KASIR"
            btnMaster.Visible = isAdmin
            btnReports.Visible = isAdmin OrElse role = "KASIR"
        End Sub

        Private Sub UpdateClock(sender As Object, e As EventArgs)
            Dim label = TryCast(Controls.Find("lblHeaderClock", True).FirstOrDefault(), Label)
            If label IsNot Nothing Then label.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy  •  HH:mm:ss")
        End Sub

        Private Async Sub OpenWorkspace(workspace As Form)
            If Not CanOpenWorkspace(workspace) Then
                workspace.Dispose()
                MessageBox.Show(Me, "Anda tidak memiliki akses ke menu ini.", "Akses ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            If currentWorkspace IsNot Nothing Then
                pnlContent.Controls.Remove(currentWorkspace)
                currentWorkspace.Dispose()
            End If
            currentWorkspace = workspace
            workspace.TopLevel = False
            workspace.FormBorderStyle = FormBorderStyle.None
            workspace.Dock = DockStyle.Fill
            pnlContent.Controls.Add(workspace)
            workspace.Show()
            Dim refreshable = TryCast(workspace, IWorkspaceForm)
            If refreshable IsNot Nothing Then
                lblPageTitle.Text = refreshable.WorkspaceTitle
                Try
                    Await refreshable.RefreshDataAsync()
                Catch ex As Exception
                    UiFactory.ShowError(Me, ex)
                End Try
            End If
        End Sub

        Private Shared Function CanOpenWorkspace(workspace As Form) As Boolean
            If Not ServiceHub.Session.IsSignedIn Then Return False
            If TypeOf workspace Is DashboardForm Then Return True
            If TypeOf workspace Is RegistrationForm OrElse TypeOf workspace Is CheckInForm OrElse TypeOf workspace Is MasterDataForm Then
                Return ServiceHub.Session.HasRole("ADMIN_LOKET")
            End If
            If TypeOf workspace Is QueueManagementForm OrElse TypeOf workspace Is MedicalRecordForm Then
                Return ServiceHub.Session.HasRole("ADMIN_LOKET", "DOKTER_POLI")
            End If
            If TypeOf workspace Is PharmacyForm Then Return ServiceHub.Session.HasRole("ADMIN_LOKET", "APOTEKER")
            If TypeOf workspace Is CashierForm OrElse TypeOf workspace Is ReportsForm Then
                Return ServiceHub.Session.HasRole("ADMIN_LOKET", "KASIR")
            End If
            Return False
        End Function

        Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
            OpenWorkspace(New DashboardForm())
        End Sub

        Private Sub btnRegistration_Click(sender As Object, e As EventArgs) Handles btnRegistration.Click
            OpenWorkspace(New RegistrationForm())
        End Sub

        Private Sub btnCheckIn_Click(sender As Object, e As EventArgs) Handles btnCheckIn.Click
            OpenWorkspace(New CheckInForm())
        End Sub

        Private Sub btnQueue_Click(sender As Object, e As EventArgs) Handles btnQueue.Click
            OpenWorkspace(New QueueManagementForm())
        End Sub

        Private Sub btnMedical_Click(sender As Object, e As EventArgs) Handles btnMedical.Click
            OpenWorkspace(New MedicalRecordForm())
        End Sub

        Private Sub btnPharmacy_Click(sender As Object, e As EventArgs) Handles btnPharmacy.Click
            OpenWorkspace(New PharmacyForm())
        End Sub

        Private Sub btnCashier_Click(sender As Object, e As EventArgs) Handles btnCashier.Click
            OpenWorkspace(New CashierForm())
        End Sub

        Private Sub btnMaster_Click(sender As Object, e As EventArgs) Handles btnMaster.Click
            OpenWorkspace(New MasterDataForm())
        End Sub

        Private Sub btnReports_Click(sender As Object, e As EventArgs) Handles btnReports.Click
            OpenWorkspace(New ReportsForm())
        End Sub

        Private Sub btnQueueDisplay_Click(sender As Object, e As EventArgs) Handles btnQueueDisplay.Click
            If Not ServiceHub.Session.IsSignedIn Then Return
            If queueDisplay Is Nothing OrElse queueDisplay.IsDisposed Then
                queueDisplay = New QueueDisplayForm()
                queueDisplay.Show(Me)
            Else
                queueDisplay.Activate()
            End If
        End Sub

        Private Async Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
            If MessageBox.Show(Me, "Keluar dari sesi saat ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            btnLogout.Enabled = False
            Try
                Await ServiceHub.Auth.LogoutAsync()
                loggedOut = True
                Close()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
                btnLogout.Enabled = True
            End Try
        End Sub

        Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
            clockTimer.Stop()
            clockTimer.Dispose()
            If queueDisplay IsNot Nothing AndAlso Not queueDisplay.IsDisposed Then queueDisplay.Close()
            If Not loggedOut AndAlso ServiceHub.Session.IsSignedIn Then
                ServiceHub.Session.Clear()
            End If
            MyBase.OnFormClosed(e)
        End Sub
    End Class
End Namespace
