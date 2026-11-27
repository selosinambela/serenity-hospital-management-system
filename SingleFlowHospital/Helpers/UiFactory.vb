Option Strict On
Option Explicit On
Option Infer On

Imports System.ComponentModel

Namespace Helpers
    Public NotInheritable Class UiFactory
        Private Sub New()
        End Sub

        Public Shared Function CreatePrimaryButton(text As String, Optional width As Integer = 130) As Button
            Dim button As New Button() With {
                .Text = text,
                .Width = Math.Max(width, TextRenderer.MeasureText(text, Theme.FontBodyBold).Width + 24),
                .Height = 42,
                .BackColor = Theme.Primary,
                .ForeColor = Color.White,
                .FlatStyle = FlatStyle.Flat,
                .Font = Theme.FontBodyBold,
                .Cursor = Cursors.Hand,
                .UseVisualStyleBackColor = False
            }
            button.FlatAppearance.BorderSize = 0
            button.FlatAppearance.MouseOverBackColor = Theme.PrimaryDark
            Return button
        End Function

        Public Shared Function CreateSecondaryButton(text As String, Optional width As Integer = 120) As Button
            Dim button As New Button() With {
                .Text = text,
                .Width = Math.Max(width, TextRenderer.MeasureText(text, Theme.FontBodyBold).Width + 24),
                .Height = 42,
                .BackColor = Theme.Selection,
                .ForeColor = Theme.PrimaryDark,
                .FlatStyle = FlatStyle.Flat,
                .Font = Theme.FontBodyBold,
                .Cursor = Cursors.Hand,
                .UseVisualStyleBackColor = False
            }
            button.FlatAppearance.BorderColor = Theme.Border
            button.FlatAppearance.MouseOverBackColor = Color.White
            Return button
        End Function

        Public Shared Function CreateDangerButton(text As String, Optional width As Integer = 110) As Button
            Dim button = CreatePrimaryButton(text, width)
            button.BackColor = Theme.Danger
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(180, 30, 30)
            Return button
        End Function

        Public Shared Function CreateTextBox(Optional multiline As Boolean = False) As TextBox
            Return New TextBox() With {
                .BorderStyle = BorderStyle.FixedSingle,
                .Font = Theme.FontBody,
                .Multiline = multiline,
                .AutoSize = False,
                .Height = If(multiline, 90, 38),
                .BackColor = Theme.Surface,
                .ForeColor = Theme.TextPrimary,
                .Margin = New Padding(3, 3, 3, 3)
            }
        End Function

        Public Shared Function CreateComboBox() As ComboBox
            Return New ComboBox() With {
                .DropDownStyle = ComboBoxStyle.DropDownList,
                .Font = Theme.FontBody,
                .Height = 38,
                .BackColor = Theme.Surface,
                .ForeColor = Theme.TextPrimary,
                .IntegralHeight = False,
                .DropDownHeight = 240,
                .Margin = New Padding(3, 3, 3, 3)
            }
        End Function

        Public Shared Function CreateLabel(text As String, Optional bold As Boolean = False) As Label
            Return New Label() With {
                .Text = text,
                .AutoSize = True,
                .Font = If(bold, Theme.FontBodyBold, Theme.FontBody),
                .ForeColor = Theme.TextPrimary,
                .Margin = New Padding(3, 2, 3, 2)
            }
        End Function

        Public Shared Function CreateTitle(text As String) As Label
            Return New Label() With {
                .Text = text,
                .AutoSize = True,
                .Font = Theme.FontTitle,
                .ForeColor = Theme.TextPrimary
            }
        End Function

        Public Shared Function CreateGrid() As DataGridView
            Dim grid As New DataGridView()
            ConfigureGrid(grid)
            Return grid
        End Function

        Public Shared Sub ConfigureGrid(grid As DataGridView)
            grid.Font = Theme.FontTable
            grid.AllowUserToAddRows = False
            grid.AllowUserToDeleteRows = False
            grid.AllowUserToResizeRows = False
            grid.AutoGenerateColumns = True
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells
            grid.BackgroundColor = Theme.Surface
            grid.BorderStyle = BorderStyle.None
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            grid.ColumnHeadersDefaultCellStyle = New DataGridViewCellStyle() With {
                .BackColor = Theme.Primary,
                .ForeColor = Color.White,
                .Font = Theme.FontTableBold,
                .SelectionBackColor = Theme.PrimaryDark,
                .Alignment = DataGridViewContentAlignment.MiddleLeft,
                .WrapMode = DataGridViewTriState.True,
                .Padding = New Padding(5)
            }
            grid.ColumnHeadersHeight = 46
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
            grid.DefaultCellStyle = New DataGridViewCellStyle() With {
                .BackColor = Theme.Surface,
                .ForeColor = Theme.TextPrimary,
                .Font = Theme.FontTable,
                .SelectionBackColor = Theme.Selection,
                .SelectionForeColor = Theme.TextPrimary,
                .Padding = New Padding(4, 6, 4, 6)
            }
            grid.EnableHeadersVisualStyles = False
            grid.GridColor = Theme.Border
            grid.MultiSelect = False
            grid.ReadOnly = True
            grid.RowHeadersVisible = False
            grid.RowTemplate.Height = 40
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        End Sub

        Public Shared Sub FormatStatusCells(sender As Object, e As DataGridViewCellFormattingEventArgs)
            Dim grid = DirectCast(sender, DataGridView)
            If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
            Dim columnName = grid.Columns(e.ColumnIndex).Name.ToLowerInvariant()
            If Not columnName.Contains("status") Then Return
            Dim value = Convert.ToString(e.Value, Globalization.CultureInfo.InvariantCulture)
            If String.IsNullOrWhiteSpace(value) Then Return
            e.CellStyle.ForeColor = Color.White
            e.CellStyle.BackColor = Theme.StatusColor(value)
            e.CellStyle.SelectionForeColor = Color.White
            e.CellStyle.SelectionBackColor = Theme.StatusColor(value)
            e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            e.CellStyle.Font = Theme.FontSmallBold
        End Sub

        Public Shared Sub HideTechnicalColumns(grid As DataGridView)
            For Each column As DataGridViewColumn In grid.Columns
                Dim name = column.Name.ToLowerInvariant()
                If name = "id" OrElse name.EndsWith("_id", StringComparison.Ordinal) OrElse name = "patient_id" OrElse name = "registration_id" Then
                    column.Visible = False
                End If
            Next
        End Sub

        Public Shared Sub ShowColumns(grid As DataGridView, ParamArray names As String())
            For Each column As DataGridViewColumn In grid.Columns
                column.Visible = Array.IndexOf(names, column.Name) >= 0
                Select Case column.Name
                    Case "Name" : column.HeaderText = "Nama"
                    Case "Quantity" : column.HeaderText = "Jumlah"
                    Case "UnitPrice" : column.HeaderText = "Harga satuan"
                    Case "Subtotal" : column.HeaderText = "Subtotal"
                    Case "Dosage" : column.HeaderText = "Dosis"
                    Case "Frequency" : column.HeaderText = "Frekuensi"
                    Case "DurationDays" : column.HeaderText = "Hari"
                End Select
            Next
        End Sub

        Public Shared Sub SetBusy(owner As Control, busy As Boolean, Optional message As String = "Memproses...")
            owner.Cursor = If(busy, Cursors.WaitCursor, Cursors.Default)
            owner.Enabled = Not busy
            If TypeOf owner Is Form Then
                DirectCast(owner, Form).Text = If(busy, message & " - " & AppConfig.ApplicationName, AppConfig.ApplicationName)
            End If
        End Sub

        Public Shared Sub ShowError(owner As IWin32Window, ex As Exception)
            Dim control = TryCast(owner, Control)
            If control IsNot Nothing AndAlso (control.IsDisposed OrElse control.Disposing) Then Return
            MessageBox.Show(owner, ex.Message, "Operasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Sub

        Public Shared Sub ApplyBaseForm(form As Form)
            form.AutoScaleMode = AutoScaleMode.Dpi
            form.BackColor = Theme.Background
            form.Font = Theme.FontBody
            form.ForeColor = Theme.TextPrimary
            form.StartPosition = FormStartPosition.CenterScreen
        End Sub

        Public Shared Sub FillComboFromTable(combo As ComboBox, table As DataTable, displayMember As String, valueMember As String, Optional includeAll As Boolean = False)
            Dim copy = table.Copy()
            ' JSON [] has no schema. Keep empty lookups usable, including the Semua option.
            If copy.Rows.Count = 0 Then
                If Not copy.Columns.Contains(displayMember) Then copy.Columns.Add(displayMember, GetType(String))
                If Not copy.Columns.Contains(valueMember) Then copy.Columns.Add(valueMember, GetType(Object))
            End If
            If includeAll Then
                Dim row = copy.NewRow()
                row(displayMember) = "Semua"
                row(valueMember) = DBNull.Value
                copy.Rows.InsertAt(row, 0)
            End If
            combo.DataSource = Nothing
            combo.DisplayMember = displayMember
            combo.ValueMember = valueMember
            combo.DataSource = copy
            combo.SelectedIndex = If(combo.Items.Count > 0, 0, -1)
        End Sub

        Public Shared Function EscapeFilterText(value As String) As String
            Dim escaped As New System.Text.StringBuilder()
            For Each character As Char In value
                Select Case character
                    Case "'"c : escaped.Append("''")
                    Case "["c : escaped.Append("[[]")
                    Case "]"c : escaped.Append("[]]")
                    Case "*"c : escaped.Append("[*]")
                    Case "%"c : escaped.Append("[%]")
                    Case Else : escaped.Append(character)
                End Select
            Next
            Return escaped.ToString()
        End Function
    End Class
End Namespace
