Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports SingleFlowHospital.Forms
Imports SingleFlowHospital.Helpers
Imports SingleFlowHospital.Services

Friend Module Program
    <STAThread>
    Friend Sub Main()
        Application.SetHighDpiMode(HighDpiMode.SystemAware)
        Application.SetDefaultFont(Theme.FontBody)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        AddHandler Application.ThreadException, AddressOf HandleUiException
        AddHandler TaskScheduler.UnobservedTaskException, AddressOf HandleUnobservedTaskException

        Try
            AppConfig.EnsureConfigured()
            ServiceHub.Initialize()
            Application.Run(New LoginForm())
        Catch ex As Exception
            MessageBox.Show(ex.Message & Environment.NewLine & Environment.NewLine &
                            "Periksa SFH_SUPABASE_URL dan SFH_SUPABASE_PUBLISHABLE_KEY pada environment Windows, serta koneksi jaringan. Jangan menjalankan ulang skrip schema pada database yang sudah berisi data. Lihat README untuk setup atau migrasi.",
                            "Konfigurasi Belum Siap", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ServiceHub.Dispose()
        End Try
    End Sub

    Private Sub HandleUiException(sender As Object, e As Threading.ThreadExceptionEventArgs)
        MessageBox.Show(e.Exception.Message, "Kesalahan Aplikasi", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    Private Sub HandleUnobservedTaskException(sender As Object, e As UnobservedTaskExceptionEventArgs)
        e.SetObserved()
    End Sub
End Module
