# Serenity Hospital Management System

Aplikasi desktop VB.NET Windows Forms (.NET 10) untuk alur pendaftaran, check-in, antrean, rekam medis, farmasi, kasir, dan laporan. Backend menggunakan Supabase PostgreSQL/PostgREST.

## Isi repository

- `SingleFlowHospital.slnx` dan `SingleFlowHospital/SingleFlowHospital.vbproj` — solution dan project.
- `SingleFlowHospital/` — source code serta aset logo.
- `Database/schema_dan_seed.sql` — skema, RLS, RPC, dan data referensi contoh. Tidak berisi data pasien atau kredensial tetap.
- `Docs/` — panduan instalasi, operasional, dan arsitektur database.

## Persyaratan

- Windows dengan .NET 10 SDK atau Visual Studio + workload .NET Desktop Development.
- Proyek Supabase tersendiri dan akses ke SQL Editor.
- Project URL dan **publishable key** (`sb_publishable_...`). Jangan gunakan secret key atau `service_role` key di aplikasi desktop.

## Setup

1. Di proyek Supabase **baru/kosong**, jalankan seluruh isi `Database/schema_dan_seed.sql` sekali di SQL Editor. Skrip ini menghapus dan membuat ulang objek aplikasi yang namanya sama; **jangan jalankan ulang pada database berisi data tanpa backup**.
2. Hasil query terakhir menampilkan username dan password acak untuk `admin`, `dokter`, `apoteker`, dan `kasir`. Salin segera ke password manager tim; jangan commit, simpan di tiket publik, atau bagikan lewat chat terbuka. Password hanya disimpan sebagai hash bcrypt di database.
3. Tetapkan konfigurasi pada environment komputer yang menjalankan aplikasi. Contoh PowerShell untuk sesi terminal saat ini (ganti nilainya secara lokal):

   ```powershell
   $env:SFH_SUPABASE_URL = 'https://PROJECT_REF.supabase.co'
   $env:SFH_SUPABASE_PUBLISHABLE_KEY = 'sb_publishable_YOUR_KEY'
   ```

   Untuk Visual Studio, tetapkan environment variable pada akun Windows yang menjalankan IDE, lalu buka ulang Visual Studio. Jangan menulis nilai asli ke `AppConfig.vb` atau file yang di-commit.
4. Jalankan `dotnet restore SingleFlowHospital.slnx`, lalu `dotnet build SingleFlowHospital.slnx` dan `dotnet run --project SingleFlowHospital/SingleFlowHospital.vbproj` dari terminal yang memiliki environment variable tersebut.
5. Login menggunakan username dan password yang dikeluarkan SQL Editor. Tidak ada tombol login demo/cepat.

Jika database sudah terpasang dari versi sebelumnya, **jangan jalankan ulang skrip skema untuk sekadar mengubah password**. Administrator dapat mengganti password akun melalui menu Master Data > Pengguna. Password awal versi lama yang diketahui umum harus segera diganti.

## Hak akses

| Username awal | Peran | Menu utama |
|---|---|---|
| `admin` | Admin / Loket | Pendaftaran, Check-In, Antrean, RME, Farmasi, Kasir, Master Data, Laporan |
| `dokter` | Dokter / Poli | Antrean, RME |
| `apoteker` | Apoteker | Farmasi |
| `kasir` | Kasir | Kasir, Laporan |

Dashboard dan layar panggilan tersedia untuk semua peran. Menu dibatasi di UI; operasi yang mengubah data juga divalidasi oleh RLS/RPC di database. Username tambahan dapat dibuat administrator melalui Master Data.

## Keamanan dan batasan

- Aplikasi memakai publishable key dan token sesi aplikasi 12 jam. Password diverifikasi oleh fungsi Supabase dengan hash bcrypt; token sesi disimpan sebagai hash di database.
- Tidak ada Project URL, API key asli, password, atau data pasien di repository. File build, cache, log, export, dan konfigurasi lokal diabaikan Git.
- Data referensi di SQL hanya untuk demonstrasi. Validasi BPJS pada proyek ini adalah simulasi lokal; integrasi BPJS resmi membutuhkan backend dan kredensial fasilitas kesehatan yang aman.
- Untuk produksi, tinjau RLS, audit, retensi data, backup, pemulihan bencana, dan kewajiban perlindungan data kesehatan.
