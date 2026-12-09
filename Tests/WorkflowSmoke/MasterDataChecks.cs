using System.Data;
using System.Net;
using System.Reflection;
using System.Text.Json.Nodes;
using SingleFlowHospital.Forms;
using SingleFlowHospital.Helpers;
using SingleFlowHospital.Models;
using SingleFlowHospital.Services;

internal static class MasterDataChecks
{
    public static void Run(Action<string, Action> check)
    {
        check("Master CRUD uses database responses, pagination and fresh reads", () =>
        {
            using var client = new SupabaseRestClient("https://example.invalid", "test");
            var api = new MasterApi();
            var field = typeof(SupabaseRestClient).GetField("httpClient", BindingFlags.Instance | BindingFlags.NonPublic)!;
            ((HttpClient)field.GetValue(client)!).Dispose();
            field.SetValue(client, new HttpClient(api) { BaseAddress = new Uri("https://example.invalid/") });
            client.SessionToken = "synthetic-session";
            var service = new MasterDataService(client);
            var changes = 0;
            EventHandler changed = (_, _) => changes++;
            WorkflowEvents.Changed += changed;
            try
            {
                foreach (var kind in Enum.GetValues<MasterEntityKind>())
                {
                    var values = new Dictionary<string, object> { ["name"] = "Synthetic master", ["full_name"] = "Synthetic master" };
                    if (kind == MasterEntityKind.Pengguna)
                    {
                        values["username"] = "synthetic"; values["role"] = "APOTEKER";
                        values["password"] = "Synthetic123!";
                    }
                    var id = service.SaveEntityAsync(kind, null, values).GetAwaiter().GetResult();
                    if (id == null || id == Guid.Empty) throw new Exception("Missing saved ID");
                    var reloaded = new MasterDataService(client).GetEntityTableAsync(kind).GetAwaiter().GetResult();
                    if (reloaded.Rows.Count != 1 || (Guid)reloaded.Rows[0]["id"] != id) throw new Exception("Saved data missing on fresh read: " + kind);
                    values["name"] = values["full_name"] = "Updated master";
                    service.SaveEntityAsync(kind, id, values).GetAwaiter().GetResult();
                    reloaded = service.GetEntityTableAsync(kind).GetAwaiter().GetResult();
                    if ((string)reloaded.Rows[0]["full_name"] != "Updated master") throw new Exception("Update missing: " + kind);
                }
                // Simulate a server-side page cap smaller than the requested limit.
                service.SaveEntityAsync(MasterEntityKind.Obat, null, new Dictionary<string, object> { ["name"] = "Second medicine" }).GetAwaiter().GetResult();
                if (service.GetMedicinesAsync().GetAwaiter().GetResult().Rows.Count != 2) throw new Exception("Pagination lost a medicine");
                var before = changes;
                api.EmptyWrite = true;
                try
                {
                    service.SaveEntityAsync(MasterEntityKind.Obat, Guid.NewGuid(), new Dictionary<string, object>()).GetAwaiter().GetResult();
                    throw new Exception("Empty write was accepted");
                }
                catch (InvalidOperationException) { }
                if (changes != before) throw new Exception("Unconfirmed write published success");
                api.EmptyWrite = false;
                api.FailWrite = true;
                try
                {
                    service.SaveEntityAsync(MasterEntityKind.Obat, null, new Dictionary<string, object>()).GetAwaiter().GetResult();
                    throw new Exception("Rejected write was accepted");
                }
                catch (SupabaseApiException) { }
                if (changes != before) throw new Exception("Rejected write published success");
                if (changes != Enum.GetValues<MasterEntityKind>().Length * 2 + 1) throw new Exception("Missing master notifications");
            }
            finally { WorkflowEvents.Changed -= changed; }
        });
        check("Master editor waits for committed save and prevents duplicate submission", () =>
        {
            var pending = new TaskCompletionSource<Guid?>();
            var calls = 0;
            using var dialog = new MasterEditorDialog(MasterEntityKind.Obat, null, new DataTable(), new DataTable(), values =>
            {
                calls++;
                if ((string)values["code"] != "TEST") throw new Exception("Code not normalized");
                return pending.Task;
            });
            dialog.StartPosition = FormStartPosition.Manual;
            dialog.Location = new Point(-20000, -20000);
            dialog.ShowInTaskbar = false;
            dialog.Show();
            var editors = (Dictionary<string, Control>)typeof(MasterEditorDialog).GetField("editors", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(dialog)!;
            editors["code"].Text = "test"; editors["name"].Text = "Synthetic medicine"; editors["unit"].Text = "Tablet";
            var save = (Button)typeof(MasterEditorDialog).GetProperty("btnSave", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(dialog)!;
            save.PerformClick();
            save.PerformClick();
            dialog.Close();
            Application.DoEvents();
            if (!dialog.Visible || save.Enabled || calls != 1 || dialog.DialogResult == DialogResult.OK) throw new Exception("Dialog closed before database acknowledgement");
            var id = Guid.NewGuid();
            pending.SetResult(id);
            Application.DoEvents();
            if (dialog.SavedId != id || dialog.DialogResult != DialogResult.OK) throw new Exception("Confirmed save did not complete");
        });
    }

    private sealed class MasterApi : HttpMessageHandler
    {
        private readonly Dictionary<string, List<JsonObject>> tables = new();
        public bool EmptyWrite, FailWrite;
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (!request.Headers.TryGetValues("X-App-Session", out var tokens) || tokens.Single() != "synthetic-session") throw new Exception("Session not sent");
            var resource = request.RequestUri!.Segments.Last();
            var table = resource switch { "v_doctor_master" => "dokter", "v_schedule_master" => "jadwal_dokter", "v_users_safe" or "admin_save_user" => "users", _ => resource };
            if (!tables.TryGetValue(table, out var rows)) tables[table] = rows = new();
            string body;
            if (request.Method == HttpMethod.Get)
            {
                if (resource == "v_schedule_master" && request.RequestUri.Query.Contains("schedule_date=")) throw new Exception("Master schedule hides dates");
                var offset = request.RequestUri.Query.TrimStart('?').Split('&').Single(x => x.StartsWith("offset=")).Split('=')[1];
                body = new JsonArray(rows.Skip(int.Parse(offset)).Take(1).Select(x => (JsonNode)x.DeepClone()).ToArray()).ToJsonString();
            }
            else
            {
                if (FailWrite) return new HttpResponseMessage(HttpStatusCode.Forbidden) { Content = new StringContent("{\"message\":\"Denied\"}") };
                if (EmptyWrite) return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("[]") };
                if (request.Headers.GetValues("Prefer").Single() != "return=representation") throw new Exception("Missing database confirmation preference");
                var payload = JsonNode.Parse(await request.Content!.ReadAsStringAsync(cancellationToken))!.AsObject();
                var id = table == "users" ? payload["p_id"]?.GetValue<string>() : request.RequestUri.Query.Split("id=eq.").LastOrDefault();
                if (!Guid.TryParse(id, out var parsed)) parsed = Guid.NewGuid();
                JsonObject row = table == "users" ? new() { ["full_name"] = payload["p_full_name"]!.DeepClone() } : payload;
                row["id"] = parsed.ToString();
                rows.RemoveAll(x => x["id"]!.GetValue<string>() == parsed.ToString());
                rows.Add(row);
                body = table == "users" ? System.Text.Json.JsonSerializer.Serialize(parsed) : new JsonArray(row.DeepClone()).ToJsonString();
            }
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body) };
        }
    }
}
