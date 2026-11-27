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
        Private signingOut As Boolean
        Private ReadOnly clockTimer As New System.Windows.Forms.Timer() With {.Interval = 1000}

        Public Sub New()
            InitializeComponent()
            components.Add(clockTimer)
            pnlContent.AutoScroll = True
            AddHandler pnlContent.SizeChanged, Sub(sender, e) ResizeWorkspace()
            Dim user = ServiceHub.Session.CurrentUser
            If user Is Nothing Then Throw New InvalidOperationException("Sesi pengguna tidak tersedia.")
            lblUser.Text = user.FullName
            lblRole.Text = user.RoleDisplay
            ConfigureRoleAccess(user.Role)
            AddHandler clockTimer.Tick, AddressOf UpdateClock
            clockTimer.Start()
            UpdateClock(Nothing, EventArgs.Empty)
            AddHandler Shown, Sub(sender, e) OpenWorkspace(Of DashboardForm)()
        End Sub

        Private Sub ConfigureRoleAccess(role As String)
            If Not ({"ADMIN_LOKET", "DOKTER_POLI", "APOTEKER", "KASIR"}).Contains(role, StringComparer.Ordinal) Then
                Throw New UnauthorizedAccessException("Peran pengguna tidak dikenal.")
            End If
            Dim isAdmin = role = "ADMIN_LOKET"
            btnRegistration.Visible = isAdmin
            btnCheckIn.Visible = isAdmin
            btnQueue.Visible = True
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

        Private Async Sub OpenWorkspace(Of T As {Form, New})()
            If Not CanLeaveCurrentWorkspace() Then Return
            Dim workspace As T
            Try
                workspace = New T()
            Catch ex As Exception
                UiFactory.ShowError(Me, ex)
                Return
            End Try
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
            workspace.Dock = DockStyle.None
            pnlContent.Controls.Add(workspace)
            ResizeWorkspace()
            workspace.Show()
            Dim refreshable = TryCast(workspace, IWorkspaceForm)
            If refreshable IsNot Nothing Then
                lblPageTitle.Text = refreshable.WorkspaceTitle
                Try
                    Await refreshable.RefreshDataAsync()
                Catch ex As Exception
                    If currentWorkspace Is workspace AndAlso Not workspace.IsDisposed Then UiFactory.ShowError(Me, ex)
                End Try
            End If
        End Sub

        Private Shared Function CanOpenWorkspace(workspace As Form) As Boolean
            If Not ServiceHub.Session.IsSignedIn Then Return False
            If TypeOf workspace Is DashboardForm Then Return True
            If TypeOf workspace Is RegistrationForm OrElse TypeOf workspace Is CheckInForm OrElse TypeOf workspace Is MasterDataForm Then
                Return ServiceHub.Session.HasRole("ADMIN_LOKET")
            End If
            If TypeOf workspace Is QueueManagementForm Then Return True
            If TypeOf workspace Is MedicalRecordForm Then
                Return ServiceHub.Session.HasRole("ADMIN_LOKET", "DOKTER_POLI")
            End If
            If TypeOf workspace Is PharmacyForm Then Return ServiceHub.Session.HasRole("ADMIN_LOKET", "APOTEKER")
            If TypeOf workspace Is CashierForm OrElse TypeOf workspace Is ReportsForm Then
                Return ServiceHub.Session.HasRole("ADMIN_LOKET", "KASIR")
            End If
            Return False
        End Function

        Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
            OpenWorkspace(Of DashboardForm)()
        End Sub

        Private Sub btnRegistration_Click(sender As Object, e As EventArgs) Handles btnRegistration.Click
            OpenWorkspace(Of RegistrationForm)()
        End Sub

        Private Sub btnCheckIn_Click(sender As Object, e As EventArgs) Handles btnCheckIn.Click
            OpenWorkspace(Of CheckInForm)()
        End Sub

        Private Sub btnQueue_Click(sender As Object, e As EventArgs) Handles btnQueue.Click
            OpenWorkspace(Of QueueManagementForm)()
        End Sub

        Private Sub btnMedical_Click(sender As Object, e As EventArgs) Handles btnMedical.Click
            OpenWorkspace(Of MedicalRecordForm)()
        End Sub

        Private Sub btnPharmacy_Click(sender As Object, e As EventArgs) Handles btnPharmacy.Click
            OpenWorkspace(Of PharmacyForm)()
        End Sub

        Private Sub btnCashier_Click(sender As Object, e As EventArgs) Handles btnCashier.Click
            OpenWorkspace(Of CashierForm)()
        End Sub

        Private Sub btnMaster_Click(sender As Object, e As EventArgs) Handles btnMaster.Click
            OpenWorkspace(Of MasterDataForm)()
        End Sub

        Private Sub btnReports_Click(sender As Object, e As EventArgs) Handles btnReports.Click
            OpenWorkspace(Of ReportsForm)()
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
            If signingOut Then Return
            If Not CanLeaveCurrentWorkspace() Then Return
            If MessageBox.Show(Me, "Keluar dari sesi saat ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            Await LogoutAndCloseAsync()
        End Sub

        Private Async Function LogoutAndCloseAsync() As Task
            If signingOut Then Return
            signingOut = True
            Enabled = False
            Try
                Using timeout As New Threading.CancellationTokenSource(TimeSpan.FromSeconds(5))
                    Await ServiceHub.Auth.LogoutAsync(timeout.Token)
                End Using
            Catch ex As Exception
                If Not IsDisposed Then
                    MessageBox.Show(Me, "Sesi lokal telah dihapus. Pencabutan sesi di server belum terkonfirmasi karena koneksi bermasalah; sesi server akan kedaluwarsa otomatis.", "Keluar dari aplikasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Finally
                loggedOut = True
                If Not IsDisposed Then Close()
            End Try
        End Function

        Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
            clockTimer.Stop()
            clockTimer.Dispose()
            If queueDisplay IsNot Nothing AndAlso Not queueDisplay.IsDisposed Then queueDisplay.Close()
            If Not loggedOut AndAlso ServiceHub.Session.IsSignedIn Then
                ServiceHub.Session.Clear()
            End If
            MyBase.OnFormClosed(e)
        End Sub

        Private Function CanLeaveCurrentWorkspace() As Boolean
            Dim guard = TryCast(currentWorkspace, IWorkspaceGuard)
            Return guard Is Nothing OrElse guard.CanLeaveWorkspace()
        End Function

        Protected Overrides Async Sub OnFormClosing(e As FormClosingEventArgs)
            If loggedOut Then
                MyBase.OnFormClosing(e)
                Return
            End If
            e.Cancel = True
            MyBase.OnFormClosing(e)
            If signingOut OrElse Not CanLeaveCurrentWorkspace() Then Return
            Await LogoutAndCloseAsync()
        End Sub

        Private Sub ResizeWorkspace()
            If currentWorkspace Is Nothing OrElse currentWorkspace.IsDisposed Then Return
            Dim minimumWidth = If(TypeOf currentWorkspace Is MedicalRecordForm, 1000, 1080)
            Dim minimumHeight = If(TypeOf currentWorkspace Is CashierForm, 760, 640)
            pnlContent.AutoScrollMinSize = New Size(minimumWidth + pnlContent.Padding.Horizontal, minimumHeight + pnlContent.Padding.Vertical)
            currentWorkspace.Location = New Point(pnlContent.Padding.Left + pnlContent.AutoScrollPosition.X, pnlContent.Padding.Top + pnlContent.AutoScrollPosition.Y)
            currentWorkspace.Size = New Size(Math.Max(minimumWidth, pnlContent.ClientSize.Width - pnlContent.Padding.Horizontal),
                Math.Max(minimumHeight, pnlContent.ClientSize.Height - pnlContent.Padding.Vertical))
        End Sub
    End Class
End Namespace
