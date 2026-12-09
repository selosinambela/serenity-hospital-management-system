# Serenity Hospital

<p align="center">
  <img src="SingleFlowHospital/Assets/HospitalLogo.png" alt="Logo Serenity Hospital" width="128">
</p>

**Satu alur pelayanan pasien—dari pendaftaran sampai selesai, tanpa input berulang.**

Serenity Hospital adalah aplikasi desktop Windows untuk membantu rumah sakit atau klinik mengelola pendaftaran, antrean, pemeriksaan, resep, dan pembayaran. Aplikasi dibuat dengan VB.NET Windows Forms dan menggunakan Supabase PostgreSQL.

**Platform:** Windows · **Runtime:** .NET 10 · **UI:** Windows Forms · **Database:** Supabase PostgreSQL

Nama produk adalah **Serenity Hospital**; nama solution, project, dan namespace tetap **SingleFlowHospital**.

**Navigasi:** [Fitur](#fitur-utama) · [Alur pasien](#alur-pasien) · [Instalasi](#mulai-menjalankan) · [Pengujian](#pengujian-untuk-pengembang) · [Troubleshooting](#troubleshooting) · [Dokumentasi](#dokumentasi-lanjutan)

## Fitur utama

| Modul | Kemampuan |
|---|---|
| Pendaftaran & check-in | Mendaftarkan pasien, memilih jadwal dokter, dan check-in dengan kode registrasi atau QR |
| Antrean digital | Mengelola antrean per unit, memanggil pasien dengan suara, dan menampilkan informasi antrean di layar publik |
| Rekam Medis Elektronik (RME) | Mencatat keluhan, diagnosis, tanda vital, tindakan, dan resep dalam alur pemeriksaan |
| Apotek | Memproses resep, menyerahkan obat, dan mengelola stok |
| Kasir | Mengelola tagihan, pembayaran, dan pencetakan bukti layanan |
| Administrasi | Mengelola master data, pengguna, laporan, dan jejak audit sesuai hak akses |

> **Batas integrasi:** pengecekan BPJS masih berupa simulasi lokal. Sinkronisasi antrean menggunakan polling, bukan Supabase Realtime. Lihat [keamanan dan batasan](#keamanan-dan-batasan) sebelum merencanakan penggunaan produksi.

## Alur pasien

```text
Pendaftaran → Check-in → Antrean → Pemeriksaan → Apotek (jika ada resep) → Kasir → Selesai
```

1. Loket mendaftarkan pasien dan memilih jadwal dokter.
2. Pasien check-in menggunakan kode registrasi atau QR.
3. Antrean tersusun berdasarkan poli dan dokter.
4. Dokter mencatat keluhan, diagnosis, tindakan, dan resep di RME.
5. Setelah pemeriksaan diselesaikan, pasien otomatis masuk antrean Apotek jika ada resep, atau langsung ke Kasir jika tidak. Apotek memproses obat dan meneruskan pasien ke Kasir.
6. Kasir memproses pembayaran dan mencetak bukti layanan. Aktivitas penting tercatat untuk pelaporan dan audit.

## Siapa mengerjakan apa?

| Peran | Pekerjaan utama |
|---|---|
| Admin / Loket | Pendaftaran, check-in, antrean, master data, dan laporan |
| Dokter / Poli | Antrean poli, pemeriksaan, RME, tindakan, dan resep |
| Apoteker | Antrean resep, penyerahan obat, dan stok |
| Kasir | Tagihan, pembayaran, dan laporan keuangan |

Menu mengikuti peran pengguna, dan database juga memeriksa hak akses pada operasi penting. Setiap pengguna masuk dengan username dan password yang disiapkan melalui database.

## Catatan penggunaan

- **Master Data:** tombol **Simpan** menunggu konfirmasi database. Jika gagal, dialog tetap terbuka agar isian dapat diperbaiki. Setelah berhasil, pencarian dibersihkan dan daftar dimuat ulang dengan baris tersimpan dipilih. Dokter baru perlu jadwal aktif sebelum dapat dipilih untuk pendaftaran; obat aktif tersedia pada katalog resep. Akun apoteker dibuat melalui **Master Data → Pengguna** dengan peran **APOTEKER**.
- **RME:** pilih pasien lalu tekan **Mulai pemeriksaan**. Keluhan dan diagnosis diperlukan; tanda vital serta catatan tambahan tersedia bila dibutuhkan. Tindakan dan obat baru masuk ke catatan setelah **Tambah tindakan** atau **Tambah obat** ditekan. Periksa dosis, frekuensi, durasi, dan jumlah sebelum menyelesaikan pemeriksaan.
- **Perpindahan otomatis:** **Selesaikan pemeriksaan** menyimpan RME sekaligus memperbarui antrean. Pasien dengan resep menuju Apotek; tanpa resep langsung ke Kasir. Setelah obat diserahkan, antrean berlanjut ke Kasir.
- **Layar panggilan:** perubahan pada komputer yang sama tampil setelah transaksi berhasil. Perubahan dari komputer lain diperiksa kira-kira setiap 3 detik (ditambah waktu jaringan); aplikasi menggunakan polling, bukan Supabase Realtime. Jika sinkronisasi gagal, aplikasi menampilkan peringatan.
- **Panggilan suara:** perpindahan antrean tidak otomatis membunyikan panggilan. Petugas memilih **Antrean Digital → Panggil Berikutnya** untuk memanggil pasien berikut yang belum dipanggil, atau **Panggil Terpilih** untuk mengulang panggilan. Petugas dokter, apotek, dan kasir hanya dapat memanggil unitnya sendiri.
- **Privasi:** layar publik menampilkan nomor antrean, unit, status, dan ruang panggilan—bukan nama, NIK, atau diagnosis pasien.
- **Layar kecil:** tombol **Menu** melipat sidebar. Gunakan scrollbar untuk menjangkau area kerja dan isian RME tambahan.

## Mulai menjalankan

### Yang diperlukan

- Windows dengan **.NET 10 SDK**. Untuk Visual Studio, gunakan versi yang mendukung .NET 10 dengan workload **.NET Desktop Development**.
- Proyek Supabase baru atau database khusus pengujian.
- Project URL dan **publishable key** Supabase (`sb_publishable_...`). Jangan gunakan secret key atau `service_role` key di aplikasi desktop.
- Akses jaringan ke NuGet untuk restore paket dan ke proyek Supabase saat menjalankan aplikasi.

### Ambil source code

```powershell
git clone https://github.com/selosinambela/serenity-hospital-management-system.git
cd serenity-hospital-management-system
dotnet --list-sdks
```

Pastikan daftar SDK memuat versi `10.0.x`. Jika menggunakan arsip ZIP, ekstrak lalu buka terminal di folder yang berisi [`SingleFlowHospital.slnx`](SingleFlowHospital.slnx). Semua perintah berikut dijalankan dari folder tersebut.

### Siapkan database baru

1. Buka Supabase SQL Editor pada proyek baru atau database kosong.
2. Jalankan seluruh isi [`Database/schema_dan_seed.sql`](Database/schema_dan_seed.sql) satu kali.
3. Skrip membuat tabel, fungsi, aturan akses, dan akun awal dengan password acak.
4. Simpan password dari hasil query terakhir di password manager. Jangan commit atau membagikannya di tempat publik.

> **Perhatian:** skrip setup dapat menghapus atau membuat ulang objek aplikasi dengan nama yang sama. Jangan jalankan pada database berisi data tanpa backup dan persetujuan administrator database.

### Perbarui database yang sudah digunakan

Jangan jalankan ulang schema/seed pada instalasi lama. Setelah membuat backup, jalankan [`Database/migrations/20261127_workflow_hardening.sql`](Database/migrations/20261127_workflow_hardening.sql) melalui Supabase SQL Editor sebagai pemilik proyek. Migrasi ini dapat dijalankan ulang dan tidak menghapus tabel, pasien, akun, ataupun password.

Migrasi memperketat pendaftaran duplikat, pemanggilan bersamaan, penguncian stok/tagihan, validasi input, dan akses RME. Tarif pendaftaran/konsultasi mengikuti nilai saat pendaftaran. Perubahan source code saja tidak menerapkan migrasi ke Supabase.

### Atur koneksi

Atur URL dan publishable key sebagai environment variable. Contoh untuk sesi PowerShell saat ini:

```powershell
$env:SFH_SUPABASE_URL = 'https://PROJECT_REF.supabase.co'
$env:SFH_SUPABASE_PUBLISHABLE_KEY = 'sb_publishable_YOUR_KEY'
```

Environment variable di atas hanya berlaku pada sesi PowerShell tersebut; jalankan aplikasi dari terminal yang sama. Variabel ini mengambil prioritas atas nilai fallback di [`SingleFlowHospital/AppConfig.vb`](SingleFlowHospital/AppConfig.vb), sehingga instalasi menggunakan proyek Supabase milik Anda sendiri.

Jangan menaruh nilai asli pada source code atau file yang di-commit. Untuk Visual Studio atau F5 di VS Code, atur environment variable pada akun Windows lalu buka ulang editor agar konfigurasi terbaca.

### Build dan jalankan

```powershell
dotnet restore SingleFlowHospital.slnx
dotnet build SingleFlowHospital.slnx
dotnet run --project SingleFlowHospital/SingleFlowHospital.vbproj
```

Masuk menggunakan akun dan password yang dibuat oleh skrip SQL; aplikasi tidak menyediakan login demo atau login cepat.

Di Visual Studio, buka solution dan pilih project aplikasi sebagai startup project. Di VS Code, pasang dukungan debugger .NET/C#, jalankan task **Serenity: build**, lalu pilih **Serenity Hospital** di Run and Debug (F5). Environment variable dibaca dari Windows dan tidak disimpan ke repository.

### Verifikasi instalasi

Gunakan data pasien sintetis pada database uji untuk memeriksa alur berikut:

1. Login menggunakan akun awal yang dibuat SQL, lalu pastikan menu sesuai dengan perannya.
2. Daftarkan pasien, lakukan check-in, dan pastikan pasien muncul pada antrean poli yang tepat.
3. Mulai pemeriksaan dan isi RME. Coba satu kunjungan dengan resep dan satu tanpa resep.
4. Pastikan kunjungan dengan resep menuju Apotek, sedangkan kunjungan tanpa resep langsung menuju Kasir.
5. Selesaikan penyerahan obat bila ada, proses pembayaran, lalu periksa bukti layanan.
6. Uji layar panggilan, audio, dan printer pada perangkat yang akan digunakan.

## Pengujian untuk pengembang

```powershell
dotnet run --project Tests/WorkflowSmoke/WorkflowSmoke.csproj --artifacts-path Tests/WorkflowSmoke/obj/artifacts
& ./Tests/DatabaseSmoke/Run.ps1
```

Uji UI memakai respons HTTP sintetis dan tidak memerlukan koneksi jaringan. Uji database memerlukan PostgreSQL 18 lokal (gunakan parameter `-PostgresBin` bila perlu). Uji tersebut membuat database sementara yang hanya menerima koneksi lokal, memakai data sintetis, lalu menghentikannya. Artefak disimpan di `obj` yang diabaikan Git.

Cakupan pengujian termasuk login salah, alur dengan/tanpa resep dan BPJS, stok, transaksi berulang, pemanggilan bersamaan, pembayaran, hak akses, sinkronisasi, serta layout RME pada beberapa ukuran layar dan DPI. Uji lokal tidak menggantikan uji penerimaan dengan konfigurasi Supabase, printer, dan audio rumah sakit.

Jika PostgreSQL terpasang di lokasi lain, sesuaikan direktori binari:

```powershell
& ./Tests/DatabaseSmoke/Run.ps1 -PostgresBin 'D:\PostgreSQL\18\bin'
```

## Troubleshooting

| Gejala | Langkah pemeriksaan |
|---|---|
| `dotnet` tidak ditemukan atau target .NET 10 tidak didukung | Pasang .NET 10 SDK, buka ulang terminal, lalu periksa `dotnet --list-sdks`. Runtime saja tidak cukup untuk build. |
| Restore paket gagal | Periksa akses ke NuGet, koneksi internet, serta konfigurasi proxy, lalu ulangi `dotnet restore SingleFlowHospital.slnx`. |
| Konfigurasi Supabase tidak valid atau aplikasi mengarah ke proyek yang salah | Atur kedua environment variable dengan Project URL HTTPS dan publishable key dari proyek yang sama. Buka ulang editor jika variabel diatur melalui Windows. |
| Login ditolak | Gunakan username dan password dari hasil setup database proyek tersebut. Tidak ada password demo tetap; jangan menjalankan ulang schema/seed hanya untuk mereset password. |
| Operasi database gagal setelah pembaruan aplikasi | Pastikan migrasi workflow telah diterapkan pada proyek yang digunakan. Pembaruan source code tidak otomatis memperbarui database. |
| Layar antrean belum berubah | Tunggu interval polling sekitar 3 detik ditambah latensi jaringan. Jika ada peringatan sinkronisasi, periksa koneksi ke Supabase. |
| Antrean berpindah tetapi tidak ada suara | Gunakan **Panggil Berikutnya** atau **Panggil Terpilih** dari Antrean Digital, lalu periksa volume dan perangkat output Windows. |
| Tombol atau isian tidak terlihat pada layar kecil | Lipat sidebar melalui tombol **Menu** dan gunakan scrollbar area kerja. |
| Uji database tidak menemukan `initdb.exe` atau `pg_ctl.exe` | Pastikan PostgreSQL 18 terpasang dan arahkan `-PostgresBin` ke folder binari yang benar. |

## Keamanan dan batasan

- Password diverifikasi di Supabase menggunakan hash bcrypt; token sesi berlaku terbatas dan disimpan sebagai hash di database.
- Repository tidak seharusnya berisi URL proyek aktif, API key asli, password, token, atau data pasien. File build, cache, log, ekspor, dan konfigurasi lokal diabaikan oleh Git.
- Pengecekan BPJS pada versi ini adalah simulasi lokal. Integrasi resmi memerlukan backend, kontrak, dan kredensial fasilitas kesehatan yang aman.
- Sebelum digunakan di lingkungan produksi, tinjau RLS, audit, backup, pemulihan bencana, dan kepatuhan perlindungan data kesehatan.

## Isi repository

- [`SingleFlowHospital.slnx`](SingleFlowHospital.slnx) — solution.
- [`SingleFlowHospital/SingleFlowHospital.vbproj`](SingleFlowHospital/SingleFlowHospital.vbproj) — project aplikasi.
- [`SingleFlowHospital/Forms/`](SingleFlowHospital/Forms/) — form dan dialog Windows Forms.
- [`SingleFlowHospital/Services/`](SingleFlowHospital/Services/) — koneksi Supabase dan layanan bisnis.
- [`SingleFlowHospital/Models/`](SingleFlowHospital/Models/) — model data dan hasil transaksi.
- [`SingleFlowHospital/Helpers/`](SingleFlowHospital/Helpers/) — tema, validasi, format, QR, cetak, dan utilitas UI.
- [`Database/schema_dan_seed.sql`](Database/schema_dan_seed.sql) — skema dan data awal database.
- [`Database/migrations/`](Database/migrations/) — migrasi untuk database yang sudah digunakan.
- [`Tests/`](Tests/) — smoke test workflow UI dan regresi database.
- [`Docs/`](Docs/) — panduan instalasi, operasional, dan arsitektur database.

## Dokumentasi lanjutan

| Panduan | Isi |
|---|---|
| [Instalasi dan konfigurasi](Docs/PANDUAN_INSTALASI.md) | Persiapan lingkungan, database, konfigurasi aplikasi, dan pertimbangan produksi |
| [Operasional](Docs/PANDUAN_OPERASIONAL.md) | Panduan penggunaan modul dan alur pelayanan |
| [Arsitektur database](Docs/ARSITEKTUR_DATABASE.md) | Struktur dan rancangan database aplikasi |

Saat melaporkan kendala, sertakan langkah reproduksi, peran pengguna, versi SDK, dan pesan error yang sudah disamarkan. Jangan sertakan password, token sesi, atau data pasien nyata.
