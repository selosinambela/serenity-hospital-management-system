Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Helpers

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class MainForm
        Inherits Form

        Private components As ComponentModel.IContainer
        Friend WithEvents pnlContent As Panel
        Friend WithEvents lblPageTitle As Label
        Friend WithEvents lblUser As Label
        Friend WithEvents lblRole As Label
        Friend WithEvents btnDashboard As Button
        Friend WithEvents btnRegistration As Button
        Friend WithEvents btnCheckIn As Button
        Friend WithEvents btnQueue As Button
        Friend WithEvents btnMedical As Button
        Friend WithEvents btnPharmacy As Button
        Friend WithEvents btnCashier As Button
        Friend WithEvents btnMaster As Button
        Friend WithEvents btnReports As Button
        Friend WithEvents btnQueueDisplay As Button
        Friend WithEvents btnLogout As Button

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
            MyBase.Dispose(disposing)
        End Sub

        Private Sub InitializeComponent()
            components = New ComponentModel.Container()
            AutoScaleDimensions = New SizeF(96.0F, 96.0F)
            AutoScaleMode = AutoScaleMode.Dpi
            Icon = BrandAssets.HospitalIcon
            SuspendLayout()
            Text = AppConfig.ApplicationName
            WindowState = FormWindowState.Maximized
            MinimumSize = New Size(980, 620)
            BackColor = Theme.Background
            Font = Theme.FontBody
            StartPosition = FormStartPosition.CenterScreen

            Dim sidebar As New Panel() With {.Dock = DockStyle.Left, .Width = 280, .BackColor = Theme.Primary, .Padding = New Padding(16, 20, 16, 18)}
            Dim brand As New Panel() With {
                .Dock = DockStyle.Top,
                .Height = 82,
                .BackColor = Theme.Primary
            }
            Dim brandLogo As New PictureBox() With {
                .Dock = DockStyle.Left,
                .Width = 62,
                .Image = BrandAssets.HospitalLogo,
                .SizeMode = PictureBoxSizeMode.Zoom
            }
            Dim brandTitle As New Label() With {
                .Name = "lblHospitalBrand",
                .Text = "SERENITY" & Environment.NewLine & "HOSPITAL",
                .Dock = DockStyle.Fill,
                .Font = Theme.FontSubtitle,
                .ForeColor = Color.White,
                .TextAlign = ContentAlignment.MiddleLeft
            }
            brand.Controls.Add(brandTitle)
            brand.Controls.Add(brandLogo)
            Dim tagline As New Label() With {
                .Text = "Single-Flow Hospital System",
                .Dock = DockStyle.Top,
                .Height = 44,
                .Font = Theme.FontSmall,
                .ForeColor = Color.FromArgb(230, Color.White),
                .Padding = New Padding(11, 0, 0, 0)
            }
            Dim navPanel As New FlowLayoutPanel() With {
                .Dock = DockStyle.Fill,
                .FlowDirection = FlowDirection.TopDown,
                .WrapContents = False,
                .AutoScroll = True,
                .Padding = New Padding(0, 12, 0, 0)
            }
            btnDashboard = CreateNavButton("▦  Dashboard")
            btnRegistration = CreateNavButton("＋  Pendaftaran")
            btnCheckIn = CreateNavButton("✓  Check-In QR")
            btnQueue = CreateNavButton("☷  Antrean Digital")
            btnMedical = CreateNavButton("✚  RME / Poli")
            btnPharmacy = CreateNavButton("◆  Farmasi")
            btnCashier = CreateNavButton("Rp  Kasir")
            btnMaster = CreateNavButton("⚙  Master Data")
            btnReports = CreateNavButton("▤  Laporan")
            btnQueueDisplay = CreateNavButton("▣  Layar Panggilan")
            navPanel.Controls.AddRange(New Control() {btnDashboard, btnRegistration, btnCheckIn, btnQueue, btnMedical, btnPharmacy, btnCashier, btnMaster, btnReports, btnQueueDisplay})
            AddHandler navPanel.ClientSizeChanged,
                Sub(sender, e)
                    For Each item As Control In navPanel.Controls
                        item.Width = Math.Max(80, navPanel.ClientSize.Width - navPanel.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth - item.Margin.Horizontal - 2)
                        Dim textSize = TextRenderer.MeasureText(item.Text, item.Font,
                            New Size(Math.Max(1, item.Width - item.Padding.Horizontal - 12), Integer.MaxValue), TextFormatFlags.WordBreak)
                        item.Height = Math.Max(44, textSize.Height + 12)
                    Next
                End Sub

            Dim userPanel As New Panel() With {.Dock = DockStyle.Bottom, .Height = 112, .BackColor = Theme.PrimaryDark, .Padding = New Padding(14, 12, 14, 10)}
            lblUser = New Label() With {.Dock = DockStyle.Top, .Height = 30, .Font = Theme.FontBodyBold, .ForeColor = Color.White, .TextAlign = ContentAlignment.MiddleLeft}
            lblRole = New Label() With {.Dock = DockStyle.Top, .Height = 24, .Font = Theme.FontSmall, .ForeColor = Color.FromArgb(230, Color.White), .TextAlign = ContentAlignment.MiddleLeft}
            btnLogout = New Button() With {
                .Text = "Keluar",
                .Dock = DockStyle.Bottom,
                .Height = 34,
                .BackColor = Color.White,
                .ForeColor = Theme.PrimaryDark,
                .FlatStyle = FlatStyle.Flat,
                .Font = Theme.FontBodyBold,
                .Cursor = Cursors.Hand
            }
            btnLogout.FlatAppearance.BorderSize = 0
            userPanel.Controls.Add(btnLogout)
            userPanel.Controls.Add(lblRole)
            userPanel.Controls.Add(lblUser)
            sidebar.Controls.Add(navPanel)
            sidebar.Controls.Add(tagline)
            sidebar.Controls.Add(brand)
            sidebar.Controls.Add(userPanel)

            Dim mainArea As New Panel() With {.Dock = DockStyle.Fill, .BackColor = Theme.Background}
            Dim header As New Panel() With {.Dock = DockStyle.Top, .Height = 76, .BackColor = Theme.Surface, .Padding = New Padding(28, 0, 28, 0)}
            lblPageTitle = New Label() With {
                .Text = "Dashboard",
                .Dock = DockStyle.Fill,
                .Font = Theme.FontSubtitle,
                .ForeColor = Theme.TextPrimary,
                .TextAlign = ContentAlignment.MiddleLeft
            }
            Dim clockLabel As New Label() With {
                .Name = "lblHeaderClock",
                .Dock = DockStyle.Right,
                .Width = 270,
                .Font = Theme.FontBody,
                .ForeColor = Theme.TextSecondary,
                .TextAlign = ContentAlignment.MiddleRight
            }
            header.Controls.Add(lblPageTitle)
            header.Controls.Add(clockLabel)
            Dim toggleMenu = UiFactory.CreateSecondaryButton("Menu", 90)
            toggleMenu.Dock = DockStyle.Left
            AddHandler toggleMenu.Click, Sub(sender, e) sidebar.Visible = Not sidebar.Visible
            header.Controls.Add(toggleMenu)
            pnlContent = New Panel() With {.Dock = DockStyle.Fill, .BackColor = Theme.Background, .Padding = New Padding(20)}
            mainArea.Controls.Add(pnlContent)
            mainArea.Controls.Add(header)

            Controls.Add(mainArea)
            Controls.Add(sidebar)
            ResumeLayout(False)
        End Sub

        Private Shared Function CreateNavButton(text As String) As Button
            Dim button As New Button() With {
                .Text = text,
                .Width = 224,
                .Height = 44,
                .Margin = New Padding(2, 3, 2, 3),
                .BackColor = Theme.Primary,
                .ForeColor = Color.White,
                .FlatStyle = FlatStyle.Flat,
                .Font = Theme.FontBodyBold,
                .TextAlign = ContentAlignment.MiddleLeft,
                .Padding = New Padding(14, 0, 0, 0),
                .Cursor = Cursors.Hand,
                .UseVisualStyleBackColor = False
            }
            button.FlatAppearance.BorderSize = 0
            button.FlatAppearance.MouseOverBackColor = Theme.PrimaryDark
            Return button
        End Function
    End Class
End Namespace
