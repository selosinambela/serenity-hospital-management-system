using System.Data;
using System.Reflection;
using System.Net;
using System.Net.Http;
using SingleFlowHospital.Forms;
using SingleFlowHospital.Helpers;
using SingleFlowHospital.Models;
using SingleFlowHospital.Services;

internal static class Program
{
    private static int failures;

    [STAThread]
    private static int Main()
    {
        // Offline regression checks: never read credentials or modify the real database.
        Environment.SetEnvironmentVariable("SFH_SUPABASE_URL", "https://example.invalid");
        Environment.SetEnvironmentVariable("SFH_SUPABASE_PUBLISHABLE_KEY", "sb_publishable_TEST_ONLY");
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.SetDefaultFont(Theme.FontBody);
        Application.EnableVisualStyles();
        ServiceHub.Initialize();
        var client = typeof(ServiceHub).GetField("restClientValue", BindingFlags.Static | BindingFlags.NonPublic)!.GetValue(null)!;
        var httpField = typeof(SupabaseRestClient).GetField("httpClient", BindingFlags.Instance | BindingFlags.NonPublic)!;
        ((HttpClient)httpField.GetValue(client)!).Dispose();
        httpField.SetValue(client, new HttpClient(new EmptyApi()) { BaseAddress = new Uri("https://example.invalid/") });
        ServiceHub.Session.Start(new SessionUser { Id = Guid.NewGuid(), Active = true, Role = "ADMIN_LOKET", Username = "test" });
        MasterDataChecks.Run(Check);
        Check("Hospital branding fits", () =>
        {
            using var form = new MainForm { WindowState = FormWindowState.Normal, ClientSize = new Size(1280, 720) };
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(-20000, -20000);
            form.ShowInTaskbar = false;
            form.Show();
            Application.DoEvents();
            form.PerformLayout();
            var title = (Label)form.Controls.Find("lblHospitalBrand", true).Single();
            var needed = TextRenderer.MeasureText(title.Text, title.Font);
            if (needed.Width > title.ClientSize.Width || needed.Height > title.ClientSize.Height)
                throw new Exception($"Brand clipped: {needed} in {title.ClientSize}, DPI {form.DeviceDpi}");
            using var bitmap = new Bitmap(form.Width, form.Height);
            form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
            var output = Path.Combine(AppContext.BaseDirectory, "main-layout.png");
            bitmap.Save(output);
            Console.WriteLine($"Layout DPI: {form.DeviceDpi}");
        });
        foreach (Type type in typeof(LoginForm).Assembly.GetTypes()
                     .Where(t => typeof(Form).IsAssignableFrom(t) && !t.IsAbstract && t.GetConstructor(Type.EmptyTypes) != null))
        {
            Check("Construct " + type.Name, () =>
            {
                using var form = (Form)Activator.CreateInstance(type)!;
                form.ClientSize = new Size(1280, 720);
                form.PerformLayout();
                if (form.AutoScaleMode != AutoScaleMode.Dpi) throw new Exception("DPI scaling missing");
                if (form is IWorkspaceForm workspace) Complete(workspace.RefreshDataAsync());
                foreach (var field in type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                    if (field.PropertyType == typeof(TextBox) && field.Name == "txtSearch")
                        ((TextBox)field.GetValue(form)!).Text = "[50%]*'";
                var timers = type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic)
                    .Where(f => f.FieldType == typeof(System.Windows.Forms.Timer))
                    .Select(f => (System.Windows.Forms.Timer)f.GetValue(form)!).ToArray();
                form.Dispose();
                if (timers.Any(t => t.Enabled)) throw new Exception("Timer still active after Dispose");
            });
        }
        Check("Empty lookup with Semua", () =>
        {
            using var combo = new ComboBox();
            UiFactory.FillComboFromTable(combo, JsonTableHelper.ToDataTable("[]"), "name", "id", true);
            if (((DataTable)combo.DataSource!).Rows.Count != 1) throw new Exception("Missing Semua item");
        });
        foreach (var kind in Enum.GetValues<MasterEntityKind>())
            Check("Empty master editor " + kind, () =>
            {
                using var form = new MasterEditorDialog(kind, null!, new DataTable(), new DataTable());
                form.PerformLayout();
            });
        Check("Literal search special characters", () =>
        {
            var table = new DataTable(); table.Columns.Add("name");
            table.Rows.Add("[50%]*' exact"); table.Rows.Add("unrelated");
            table.DefaultView.RowFilter = "name LIKE '%" + UiFactory.EscapeFilterText("[50%]*'") + "%'";
            if (table.DefaultView.Count != 1) throw new Exception("Search did not match literal text");
        });
        Check("Registration edit dialog", () =>
        {
            var table = JsonTableHelper.ToDataTable("[{\"channel\":\"LOKET\",\"payer_type\":\"UMUM\"}]");
            using var form = new RegistrationEditDialog(table.Rows[0]);
        });
        Check("Ticket and QR generation", () =>
        {
            using var form = new TicketForm(new RegistrationTicket { RegistrationCode = "TEST-OFFLINE", QueueLabel = "A001", ServiceDate = DateTime.Today });
        });
        Check("Text prompt", () => { using var form = new TextPromptDialog("Test", "Test", true); });
        EmptyApi.WithPatient = true;
        foreach (var type in new[] { typeof(CashierForm), typeof(PharmacyForm), typeof(MedicalRecordForm) })
            Check("Populated queue and input preservation " + type.Name, () =>
            {
                using var form = (Form)Activator.CreateInstance(type)!;
                form.BindingContext = new BindingContext();
                Complete(((IWorkspaceForm)form).RefreshDataAsync());
                if (!form.Enabled) throw new Exception("Form remained disabled after loading");
                var actionField = type.GetProperty(type == typeof(MedicalRecordForm) ? "btnSaveMedical" : "btnProcess", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!;
                if (!((Button)actionField.GetValue(form)!).Enabled) throw new Exception("Processing button unavailable after loading");
                var textField = type.GetProperty(type == typeof(CashierForm) ? "txtAmountPaid" : "txtComplaint", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                var input = textField?.GetValue(form) as TextBox;
                if (input != null) input.Text = "123456";
                Complete(((IWorkspaceForm)form).RefreshDataAsync());
                if (input != null && input.Text != "123456") throw new Exception("Refresh discarded user input");
            });
        foreach (var type in new[] { typeof(CashierForm), typeof(PharmacyForm), typeof(MedicalRecordForm), typeof(RegistrationForm), typeof(DashboardForm), typeof(ReportsForm), typeof(QueueManagementForm), typeof(CheckInForm) })
            Check("Dispose during refresh " + type.Name, () =>
            {
                using var form = (Form)Activator.CreateInstance(type)!;
                EmptyApi.Delay = true;
                var pending = ((IWorkspaceForm)form).RefreshDataAsync();
                form.Dispose();
                Complete(pending);
                EmptyApi.Delay = false;
            });
        EmptyApi.WithPatient = false;
        foreach (var role in new[] { "ADMIN_LOKET", "DOKTER_POLI", "APOTEKER", "KASIR" })
            Check("Menu access " + role, () =>
            {
                ServiceHub.Session.Start(new SessionUser { Id = Guid.NewGuid(), Active = true, Role = role });
                var access = typeof(MainForm).GetMethod("CanOpenWorkspace", BindingFlags.NonPublic | BindingFlags.Static)!;
                using var registration = new RegistrationForm();
                using var medical = new MedicalRecordForm();
                using var pharmacy = new PharmacyForm();
                using var cashier = new CashierForm();
                foreach (var item in new[] { (registration as Form, role == "ADMIN_LOKET"), (medical as Form, role is "ADMIN_LOKET" or "DOKTER_POLI"), (pharmacy as Form, role is "ADMIN_LOKET" or "APOTEKER"), (cashier as Form, role is "ADMIN_LOKET" or "KASIR") })
                    if ((bool)access.Invoke(null, new object[] { item.Item1 })! != item.Item2) throw new Exception("Incorrect access: " + item.Item1.GetType().Name);
            });
        ServiceHub.Session.Start(new SessionUser { Id = Guid.NewGuid(), Active = true, Role = "ADMIN_LOKET" });
        foreach (var size in new[] { new Size(1000, 640), new Size(1280, 720), new Size(1600, 900) })
            Check("RME responsive layout " + size.Width, () =>
            {
                using var form = new MedicalRecordForm { StartPosition = FormStartPosition.Manual, Location = new Point(-20000, -20000), ShowInTaskbar = false };
                form.Show();
                form.ClientSize = size;
                Application.DoEvents();
                var save = GetControl<Button>(form, "btnSaveMedical");
                var tabs = GetControl<TabControl>(form, "tabsMedical");
                var rect = form.RectangleToClient(save.RectangleToScreen(save.ClientRectangle));
                if (!form.ClientRectangle.Contains(rect)) throw new Exception("Completion button is outside viewport: " + rect);
                if (tabs.Height < 200) throw new Exception("Editor is too short: " + tabs.Height);
                foreach (var index in new[] { 0, 1 })
                {
                    tabs.SelectedIndex = index;
                    Application.DoEvents();
                    using var bitmap = new Bitmap(form.Width, form.Height);
                    form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
                    bitmap.Save(Path.Combine(AppContext.BaseDirectory, $"rme-{size.Width}-tab{index}.png"));
                }
            });
        foreach (var type in new[] { typeof(RegistrationForm), typeof(CheckInForm), typeof(QueueManagementForm), typeof(MedicalRecordForm), typeof(PharmacyForm), typeof(CashierForm), typeof(MasterDataForm), typeof(ReportsForm), typeof(DashboardForm) })
            Check("Page text layout " + type.Name, () =>
            {
                using var form = (Form)Activator.CreateInstance(type)!;
                form.StartPosition = FormStartPosition.Manual;
                form.Location = new Point(-20000, -20000);
                form.ShowInTaskbar = false;
                form.Show();
                form.ClientSize = new Size(1000, 640);
                Application.DoEvents();
                Complete(((IWorkspaceForm)form).RefreshDataAsync());
                Application.DoEvents();
                foreach (var split in AllControls(form).OfType<SplitContainer>())
                    if (split.ClientSize.Width > form.ClientSize.Width) throw new Exception($"Split view exceeds page width: {split.ClientSize.Width} > {form.ClientSize.Width}");
                foreach (var button in AllControls(form).OfType<Button>().Where(button => button.Visible))
                {
                    var measured = TextRenderer.MeasureText(button.Text, button.Font);
                    if (measured.Height > button.ClientSize.Height - button.Padding.Vertical)
                        throw new Exception($"Button text clipped: {button.Name} ({button.Text}) in {button.ClientSize}");
                    if (measured.Width > button.ClientSize.Width - button.Padding.Horizontal)
                        throw new Exception($"Button text exceeds width: {button.Name} ({button.Text}) in {button.ClientSize}");
                }
                using var bitmap = new Bitmap(form.Width, form.Height);
                form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
                bitmap.Save(Path.Combine(AppContext.BaseDirectory, $"page-{type.Name}-1000.png"));
            });
        Check("Registration schedule headers are concise", () =>
        {
            EmptyApi.WithSchedule = true;
            using var form = new RegistrationForm { StartPosition = FormStartPosition.Manual, Location = new Point(-20000, -20000), ShowInTaskbar = false };
            form.Show();
            form.ClientSize = new Size(1000, 640);
            Complete(form.RefreshDataAsync());
            var grid = GetControl<DataGridView>(form, "dgvSchedules");
            var headers = grid.Columns.Cast<DataGridViewColumn>().Where(column => column.Visible).Select(column => column.HeaderText).ToArray();
            if (!headers.SequenceEqual(new[] { "Dokter", "Poliklinik", "Tanggal", "Mulai", "Selesai", "Kuota", "Sisa" }))
                throw new Exception("Unexpected schedule columns: " + string.Join(", ", headers));
            using var bitmap = new Bitmap(form.Width, form.Height);
            form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
            bitmap.Save(Path.Combine(AppContext.BaseDirectory, "registration-schedules-1000.png"));
            EmptyApi.WithSchedule = false;
        });
        Check("Automatic queue projections preserve public privacy", () =>
        {
            var table = new DataTable();
            table.Columns.Add("queue_label"); table.Columns.Add("flow_status"); table.Columns.Add("patient_name");
            foreach (var status in new[] { "MENUNGGU_LOKET", "ANTREAN_POLI", "SEDANG_DIPERIKSA", "ANTREAN_APOTEK", "MENUNGGU_KASIR", "SELESAI", "BATAL" })
                table.Rows.Add("A001", status, "PRIVATE");
            var board = QueueBoardHelper.ActiveRows(table);
            if (board.Rows.Count != 5 || board.Columns.Count != 3 || board.Columns.Contains("patient_name")) throw new Exception("Incorrect active/public projection");
            if ((string)board.Rows[3]["Unit tujuan"] != "APOTEK" || (string)board.Rows[4]["Unit tujuan"] != "KASIR") throw new Exception("Wrong automatic destination");
        });
        foreach (var item in new[] { ("DOKTER_POLI", "POLI"), ("APOTEKER", "APOTEK"), ("KASIR", "KASIR") })
            Check("Queue unit restriction " + item.Item1, () =>
            {
                ServiceHub.Session.Start(new SessionUser { Id = Guid.NewGuid(), Active = true, Role = item.Item1, DoctorId = Guid.NewGuid() });
                using var form = new QueueManagementForm();
                var unit = GetControl<ComboBox>(form, "cboUnit");
                if (unit.Enabled || unit.Items.Count != 1 || (string)unit.SelectedItem! != item.Item2) throw new Exception("Unit restriction missing");
                Complete(form.RefreshDataAsync());
            });
        Check("Public display shows automatic transitions and sync errors", () =>
        {
            EmptyApi.WithPatient = true;
            EmptyApi.BoardStatus = "ANTREAN_APOTEK";
            using var form = new QueueDisplayForm { WindowState = FormWindowState.Normal, StartPosition = FormStartPosition.Manual, Location = new Point(-20000, -20000), ShowInTaskbar = false };
            form.Show();
            form.ClientSize = new Size(1000, 640);
            var refresh = typeof(QueueDisplayForm).GetMethod("RefreshDisplayAsync", BindingFlags.Instance | BindingFlags.NonPublic)!;
            Complete((Task)refresh.Invoke(form, null)!);
            if (GetControl<Label>(form, "lblApotekQueue").Text != "A001") throw new Exception("Automatic pharmacy queue missing");
            EmptyApi.BoardStatus = "MENUNGGU_KASIR";
            WorkflowEvents.Publish();
            Application.DoEvents();
            Complete((Task)refresh.Invoke(form, null)!);
            if (GetControl<Label>(form, "lblKasirQueue").Text != "A001" || GetControl<Label>(form, "lblApotekQueue").Text == "A001") throw new Exception("Automatic transfer not reflected");
            var active = GetControl<DataGridView>(form, "dgvActive");
            if (((DataTable)active.DataSource!).Columns.Contains("patient_name")) throw new Exception("Public patient-name leak");
            using var bitmap = new Bitmap(form.Width, form.Height);
            form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
            bitmap.Save(Path.Combine(AppContext.BaseDirectory, "queue-display-1000.png"));
            EmptyApi.FailBoard = true;
            Complete((Task)refresh.Invoke(form, null)!);
            if (!GetControl<Label>(form, "lblSync").Text.Contains("gagal")) throw new Exception("Failed sync looks successful");
            EmptyApi.FailBoard = false;
            EmptyApi.BoardStatus = "SEDANG_DIPERIKSA";
            EmptyApi.WithPatient = false;
        });
        Check("CSV formula input is escaped", () =>
        {
            foreach (var text in new[] { "=1+1", " +SUM(A1)", "@SUM(1)", "\tformula", "-1+1" })
                if (!CsvExportHelper.SafeSpreadsheetText(text).StartsWith("'")) throw new Exception("Unsafe spreadsheet text");
            if (CsvExportHelper.SafeSpreadsheetText("Normal patient") != "Normal patient") throw new Exception("Ordinary text altered");
        });
        Check("Notification failure cannot fail a committed operation", () =>
        {
            EventHandler fail = (_, _) => throw new Exception("simulated subscriber failure");
            WorkflowEvents.Changed += fail;
            try { WorkflowEvents.Publish(); }
            finally { WorkflowEvents.Changed -= fail; }
        });
        ServiceHub.Dispose();
        Console.WriteLine($"Failures: {failures}");
        return failures == 0 ? 0 : 1;
    }

    private static T GetControl<T>(Form form, string name) where T : Control =>
        (T)form.GetType().GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(form)!;

    private static IEnumerable<Control> AllControls(Control parent) => parent.Controls.Cast<Control>()
        .SelectMany(control => new[] { control }.Concat(AllControls(control)));

    private static void Complete(Task task)
    {
        var timeout = DateTime.UtcNow.AddSeconds(10);
        while (!task.IsCompleted && DateTime.UtcNow < timeout) { Application.DoEvents(); Thread.Sleep(1); }
        if (!task.IsCompleted) throw new TimeoutException("Offline test did not complete");
        task.GetAwaiter().GetResult();
    }

    private sealed class EmptyApi : HttpMessageHandler
    {
        public static bool WithPatient;
        public static bool WithSchedule;
        public static bool Delay;
        public static bool FailBoard;
        public static string BoardStatus = "SEDANG_DIPERIKSA";
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            // No network is used: exercise actual services and forms with empty server data.
            var resource = request.RequestUri!.Segments.Last();
            if (FailBoard && resource == "v_registration_queue") return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
            var body = resource == "dashboard_summary" ? "{}" : "[]";
            if (WithSchedule && resource == "v_schedule_master")
                body = "[{\"id\":\"30000000-0000-0000-0000-000000000001\",\"doctor_name\":\"dr. Maya Lestari, Sp.A\",\"clinic_name\":\"Poli Anak\",\"schedule_date\":\"2026-11-27\",\"start_time\":\"10:00:00\",\"end_time\":\"14:00:00\",\"daily_quota\":25,\"remaining_quota\":17}]";
            if (WithPatient)
                body = resource switch
                {
                    "v_payment_queue" or "v_prescription_queue" or "v_registration_queue" => "[{\"id\":\"10000000-0000-0000-0000-000000000001\",\"registration_id\":\"10000000-0000-0000-0000-000000000001\",\"patient_id\":\"20000000-0000-0000-0000-000000000001\",\"flow_status\":\"SEDANG_DIPERIKSA\",\"patient_name\":\"Synthetic Patient\",\"registration_code\":\"TEST\",\"queue_label\":\"A001\"}]",
                    "v_prescription_detail" => "[{\"medicine_id\":\"60000000-0000-0000-0000-000000000001\",\"name\":\"Synthetic medicine\",\"quantity\":1,\"unit_price\":1000,\"subtotal\":1000}]",
                    "refresh_invoice" => "{\"patient_amount\":10000,\"total_bill\":10000,\"payer_type\":\"UMUM\",\"payment_status\":\"BELUM_LUNAS\",\"invoice_no\":\"TEST\"}",
                    _ => body
                };
            if (resource == "v_registration_queue") body = body.Replace("SEDANG_DIPERIKSA", BoardStatus);
            if (Delay) await Task.Delay(25, cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body) };
        }
    }

    private static void Check(string name, Action test)
    {
        try { test(); Console.WriteLine("PASS " + name); }
        catch (Exception ex)
        {
            failures++;
            var error = ex is TargetInvocationException ? ex.InnerException! : ex;
            Console.WriteLine("FAIL " + name + ": " + error);
        }
    }
}
