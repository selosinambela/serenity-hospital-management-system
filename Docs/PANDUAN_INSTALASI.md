# Panduan Instalasi dan Konfigurasi

## Prasyarat

- Windows 10/11 atau Windows Server dengan dukungan desktop.
- .NET 10 SDK atau Visual Studio dengan workload **.NET Desktop Development**.
- Proyek Supabase baru/khusus uji dan akses internet ke domain proyek.

## Database

1. Buka Supabase SQL Editor pada proyek baru/kosong.
2. Jalankan seluruh `Database/schema_dan_seed.sql` sekali. Skrip menghapus dan membuat ulang objek aplikasi bernama sama; jangan jalankan ulang pada produksi tanpa backup.
3. Hasil query terakhir berisi password acak untuk akun awal `admin`, `dokter`, `apoteker`, dan `kasir`. Simpan sekali di password manager. Jangan unggah hasil tersebut ke repository.
4. Password disimpan sebagai hash bcrypt oleh skrip SQL. Jika akun sudah ada dari versi sebelumnya, jangan mengulang skrip skema untuk mengganti password; gunakan menu Master Data > Pengguna.

## Konfigurasi aplikasi

Gunakan hanya Project URL dan publishable key Supabase. Jangan taruh `service_role`, secret key, password database, atau connection string PostgreSQL di desktop atau repository.

Tetapkan `SFH_SUPABASE_URL` dan `SFH_SUPABASE_PUBLISHABLE_KEY` sebagai environment variable di komputer masing-masing. Contoh untuk sesi PowerShell saat ini:

```powershell
$env:SFH_SUPABASE_URL = 'https://PROJECT_REF.supabase.co'
$env:SFH_SUPABASE_PUBLISHABLE_KEY = 'sb_publishable_YOUR_KEY'
```

Jika menggunakan Visual Studio, tetapkan kedua environment variable pada akun Windows, lalu buka ulang Visual Studio. Jangan mengubah placeholder di `AppConfig.vb` dengan nilai asli.

## Build dan uji

1. `dotnet restore SingleFlowHospital.slnx`
2. `dotnet build SingleFlowHospital.slnx`
3. `dotnet run --project SingleFlowHospital/SingleFlowHospital.vbproj`
4. Login dengan akun awal dan password masing-masing dari hasil SQL Editor. Uji menu sesuai peran dan login dengan password salah.

## Produksi

- Batasi akses SQL Editor dan simpan password awal secara aman; ganti secara berkala sesuai kebijakan organisasi.
- Tinjau RLS, audit, backup, disaster recovery, dan perlindungan data kesehatan.
- Integrasikan BPJS resmi melalui backend aman; jangan menaruh consumer secret/signature key di aplikasi desktop.
