Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Controls
Imports SingleFlowHospital.Helpers

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class LoginForm
        Inherits Form

        Private components As ComponentModel.IContainer
        Friend WithEvents txtUsername As TextBox
        Friend WithEvents txtPassword As TextBox
        Friend WithEvents btnLogin As Button
        Friend WithEvents lblStatus As Label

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
            ClientSize = New Size(980, 600)
            MinimumSize = New Size(820, 600)
            FormBorderStyle = FormBorderStyle.Sizable
            BackColor = Theme.Background
            Font = Theme.FontBody
            StartPosition = FormStartPosition.CenterScreen

            Dim root As New TableLayoutPanel() With {
                .Dock = DockStyle.Fill,
                .ColumnCount = 2,
                .RowCount = 1,
                .Padding = New Padding(0)
            }
            root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34))
            root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 66))

            Dim brandPanel As New Panel() With {.Dock = DockStyle.Fill, .BackColor = Theme.Primary, .Padding = New Padding(32, 38, 24, 24)}
            Dim brandLayout As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 7}
            brandLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 96))
            brandLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 96))
            brandLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 35))
            brandLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 14))
            brandLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 210))
            brandLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            brandLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 32))
            Dim brandLogo As New PictureBox() With {
                .Dock = DockStyle.Left,
                .Width = 88,
                .Image = BrandAssets.HospitalLogo,
                .SizeMode = PictureBoxSizeMode.Zoom,
                .Margin = New Padding(0)
            }
            Dim brandTitle As New Label() With {
                .Text = "SERENITY" & Environment.NewLine & "HOSPITAL",
                .Dock = DockStyle.Fill,
                .Font = Theme.FontBrand,
                .ForeColor = Color.White,
                .TextAlign = ContentAlignment.MiddleLeft
            }
            Dim brandSubtitle As New Label() With {
                .Text = "Sistem RS Terpadu",
                .Dock = DockStyle.Fill,
                .Font = Theme.FontBody,
                .ForeColor = Color.White,
                .TextAlign = ContentAlignment.MiddleLeft
            }
            Dim separator As New Panel() With {.Dock = DockStyle.Top, .Height = 2, .BackColor = Color.FromArgb(110, Color.White), .Margin = New Padding(0, 6, 0, 0)}
            Dim flowText As New Label() With {
                .Text = "SATU DATA • SATU ALUR" & Environment.NewLine & "TANPA INPUT ULANG" & Environment.NewLine & Environment.NewLine &
                        "01  Pendaftaran" & Environment.NewLine &
                        "02  Check-in & antrean" & Environment.NewLine &
                        "03  Pemeriksaan & e-resep" & Environment.NewLine &
                        "04  Farmasi & kasir",
                .Dock = DockStyle.Fill,
                .Font = Theme.FontSmall,
                .ForeColor = Color.White
            }
            Dim footer As New Label() With {
                .Text = "Serenity UI  •  Supabase",
                .Dock = DockStyle.Fill,
                .Font = Theme.FontSmall,
                .ForeColor = Color.FromArgb(225, Color.White),
                .TextAlign = ContentAlignment.BottomLeft
            }
            brandLayout.Controls.Add(brandLogo, 0, 0)
            brandLayout.Controls.Add(brandTitle, 0, 1)
            brandLayout.Controls.Add(brandSubtitle, 0, 2)
            brandLayout.Controls.Add(separator, 0, 3)
            brandLayout.Controls.Add(flowText, 0, 4)
            brandLayout.Controls.Add(footer, 0, 6)
            brandPanel.Controls.Add(brandLayout)

            Dim rightPanel As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .BackColor = Theme.Background, .Padding = New Padding(36, 28, 36, 28), .ColumnCount = 1, .RowCount = 3}
            rightPanel.RowStyles.Add(New RowStyle(SizeType.Percent, 50))
            rightPanel.RowStyles.Add(New RowStyle(SizeType.Absolute, 390))
            rightPanel.RowStyles.Add(New RowStyle(SizeType.Percent, 50))
            Dim card As New RoundedPanel() With {
                .Dock = DockStyle.Fill,
                .BackColor = Theme.Surface,
                .BorderColor = Theme.Border,
                .BorderThickness = 1,
                .CornerRadius = 20,
                .Padding = New Padding(36, 24, 36, 20)
            }
            Dim cardLayout As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 8}
            cardLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 48))
            cardLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 32))
            cardLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 26))
            cardLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 44))
            cardLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 26))
            cardLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 44))
            cardLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 54))
            cardLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 42))

            Dim loginTitle = UiFactory.CreateTitle("Masuk ke Sistem")
            loginTitle.Dock = DockStyle.Fill
            Dim loginSubtitle As New Label() With {.Text = "Gunakan akun sesuai unit pelayanan Anda.", .Dock = DockStyle.Fill, .Font = Theme.FontBody, .ForeColor = Theme.TextSecondary}
            Dim lblUsername As New Label() With {.Text = "Username", .Dock = DockStyle.Fill, .Font = Theme.FontBodyBold, .ForeColor = Theme.TextPrimary, .TextAlign = ContentAlignment.MiddleLeft, .Margin = New Padding(3, 0, 3, 0)}
            txtUsername = UiFactory.CreateTextBox()
            txtUsername.Dock = DockStyle.Fill
            txtUsername.MaxLength = 50
            Dim lblPassword As New Label() With {.Text = "Password", .Dock = DockStyle.Fill, .Font = Theme.FontBodyBold, .ForeColor = Theme.TextPrimary, .TextAlign = ContentAlignment.MiddleLeft, .Margin = New Padding(3, 0, 3, 0)}
            txtPassword = UiFactory.CreateTextBox()
            txtPassword.Dock = DockStyle.Fill
            txtPassword.UseSystemPasswordChar = True
            txtPassword.MaxLength = 100
            btnLogin = UiFactory.CreatePrimaryButton("MASUK")
            btnLogin.Dock = DockStyle.Fill
            lblStatus = New Label() With {.Dock = DockStyle.Fill, .Font = Theme.FontSmall, .ForeColor = Theme.Danger, .TextAlign = ContentAlignment.MiddleLeft, .AutoEllipsis = True}

            cardLayout.Controls.Add(loginTitle, 0, 0)
            cardLayout.Controls.Add(loginSubtitle, 0, 1)
            cardLayout.Controls.Add(lblUsername, 0, 2)
            cardLayout.Controls.Add(txtUsername, 0, 3)
            cardLayout.Controls.Add(lblPassword, 0, 4)
            cardLayout.Controls.Add(txtPassword, 0, 5)
            cardLayout.Controls.Add(btnLogin, 0, 6)
            cardLayout.Controls.Add(lblStatus, 0, 7)
            card.Controls.Add(cardLayout)
            rightPanel.Controls.Add(card, 0, 1)

            root.Controls.Add(brandPanel, 0, 0)
            root.Controls.Add(rightPanel, 1, 0)
            Controls.Add(root)
            AcceptButton = btnLogin
            ResumeLayout(False)
        End Sub
    End Class
End Namespace
