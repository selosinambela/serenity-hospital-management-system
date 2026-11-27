Option Strict On
Option Explicit On
Option Infer On

Imports SingleFlowHospital.Helpers

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class MasterEditorDialog
        Inherits Form

        Private components As ComponentModel.IContainer
        Friend WithEvents lblTitle As Label
        Friend WithEvents lblSubtitle As Label
        Friend WithEvents pnlFields As TableLayoutPanel
        Friend WithEvents btnSave As Button
        Friend WithEvents btnCancel As Button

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

            Text = "Editor Master Data"
            StartPosition = FormStartPosition.CenterParent
            Size = New Size(650, 720)
            MinimumSize = New Size(600, 560)
            MaximizeBox = False
            MinimizeBox = False
            BackColor = Theme.Background
            Font = Theme.FontBody
            ForeColor = Theme.TextPrimary

            Dim header As New Panel() With {.Dock = DockStyle.Top, .Height = 96, .BackColor = Theme.Primary, .Padding = New Padding(24, 17, 24, 10)}
            lblTitle = New Label() With {.Text = "Editor", .Dock = DockStyle.Top, .Height = 38, .Font = Theme.FontTitle, .ForeColor = Color.White, .TextAlign = ContentAlignment.MiddleLeft}
            lblSubtitle = New Label() With {.Text = "Isi data dengan lengkap.", .Dock = DockStyle.Fill, .Font = Theme.FontSmall, .ForeColor = Color.FromArgb(235, Color.White), .TextAlign = ContentAlignment.TopLeft}
            header.Controls.Add(lblSubtitle)
            header.Controls.Add(lblTitle)

            Dim scroll As New Panel() With {.Dock = DockStyle.Fill, .AutoScroll = True, .BackColor = Theme.Surface, .Padding = New Padding(24, 18, 24, 18)}
            pnlFields = New TableLayoutPanel() With {
                .Dock = DockStyle.Top,
                .AutoSize = True,
                .AutoSizeMode = AutoSizeMode.GrowAndShrink,
                .ColumnCount = 2,
                .RowCount = 0,
                .BackColor = Theme.Surface,
                .GrowStyle = TableLayoutPanelGrowStyle.AddRows
            }
            pnlFields.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 190.0F))
            pnlFields.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            scroll.Controls.Add(pnlFields)

            Dim footer As New FlowLayoutPanel() With {
                .Dock = DockStyle.Bottom,
                .Height = 72,
                .BackColor = Theme.Surface,
                .FlowDirection = FlowDirection.RightToLeft,
                .WrapContents = False,
                .Padding = New Padding(24, 16, 24, 12)
            }
            btnSave = UiFactory.CreatePrimaryButton("Simpan", 125)
            btnCancel = UiFactory.CreateSecondaryButton("Batal", 110)
            btnCancel.DialogResult = DialogResult.Cancel
            footer.Controls.Add(btnSave)
            footer.Controls.Add(btnCancel)

            AcceptButton = btnSave
            CancelButton = btnCancel
            Controls.Add(scroll)
            Controls.Add(footer)
            Controls.Add(header)
            ResumeLayout(False)
        End Sub
    End Class
End Namespace
