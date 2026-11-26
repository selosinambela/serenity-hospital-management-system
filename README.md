# Serenity Hospital

## Gambaran singkat

Serenity Hospital adalah aplikasi manajemen rumah sakit yang membantu setiap unit bekerja dalam satu alur pelayanan. Data pasien cukup dimasukkan satu kali, lalu dapat diteruskan dari loket ke antrean, dokter, farmasi, hingga kasir.

Aplikasi ini ditujukan untuk rumah sakit atau klinik yang ingin mengurangi pencatatan berulang, memperjelas status pelayanan pasien, dan menjaga agar setiap unit melihat informasi yang sesuai dengan tanggung jawabnya.

## Masalah yang dibantu diselesaikan

- Data pasien tidak perlu diketik ulang di setiap unit.
- Petugas dapat melihat antrean dan status pelayanan secara terpusat.
- Dokter dapat mengisi rekam medis dan resep secara digital.
- Farmasi dapat memproses resep sekaligus memantau stok obat.
- Kasir dapat melihat tagihan berdasarkan layanan yang benar-benar diberikan.
- Pengelola dapat memantau ringkasan operasional dan laporan.

## Alur pelayanan pasien

```text
Pendaftaran → Check-in → Antrean → Pemeriksaan dokter → Farmasi/Kasir → Selesai
```

1. Petugas loket mendaftarkan pasien dan memilih jadwal dokter.
2. Pasien melakukan check-in menggunakan kode registrasi atau QR.
3. Sistem mengelola antrean sesuai poli dan dokter.
4. Dokter mengisi pemeriksaan, diagnosis, tindakan, dan resep.
5. Farmasi memproses resep serta memperbarui stok obat.
6. Kasir memproses pembayaran dan mencetak bukti layanan.
7. Aktivitas penting tercatat untuk membantu audit dan pelaporan.

## Siapa yang menggunakan?

| Peran | Fokus pekerjaan |
|---|---|
| Admin / Loket | Pendaftaran, check-in, antrean, master data, dan laporan |
| Dokter / Poli | Antrean poli, pemeriksaan, rekam medis, tindakan, dan resep |
| Apoteker | Antrean resep, penyerahan obat, dan stok |
| Kasir | Tagihan, pembayaran, dan laporan keuangan |

Setiap pengguna masuk dengan username dan password. Menu yang ditampilkan mengikuti perannya, sedangkan database juga memeriksa hak akses pada setiap operasi penting.

## Nilai utama untuk organisasi

- **Satu sumber data:** informasi pelayanan tersambung antarunit.
- **Alur lebih jelas:** status pasien dan antrean dapat dipantau.
- **Lebih sedikit kesalahan input:** data yang sama tidak berulang kali ditulis.
- **Kontrol akses:** pengguna hanya mengakses menu dan proses sesuai perannya.
- **Siap dikembangkan:** struktur aplikasi memisahkan antarmuka, layanan, model data, dan database.

## Tentang versi ini

Versi ini adalah aplikasi desktop Windows berbasis VB.NET Windows Forms dengan backend Supabase PostgreSQL. Aplikasi menggunakan logo Serenity Hospital dan antarmuka yang dioptimalkan untuk penggunaan di komputer operasional rumah sakit.

> Catatan: data pada skrip SQL ditujukan untuk demonstrasi dan pengujian. Untuk penggunaan nyata, organisasi harus menyiapkan kebijakan keamanan, backup, audit, perlindungan data kesehatan, serta integrasi resmi yang diperlukan.

## Cara menjalankan

### Kebutuhan

- Windows dengan .NET 10 SDK, atau Visual Studio dengan workload **.NET Desktop Development**.
- Proyek Supabase baru atau database khusus pengujian.
- Project URL dan **publishable key** Supabase (`sb_publishable_...`). Jangan gunakan secret key atau `service_role` key pada aplikasi desktop.

### Setup database

1. Buka Supabase SQL Editor pada proyek baru/kosong.
2. Jalankan seluruh isi `Database/schema_dan_seed.sql` satu kali.
3. Skrip akan membuat tabel, fungsi, aturan akses, dan akun awal dengan password acak.
4. Simpan password yang ditampilkan pada hasil query terakhir di password manager. Password tersebut tidak boleh di-commit atau dibagikan di tempat publik.

Skrip bersifat destruktif terhadap objek aplikasi dengan nama yang sama. Jangan menjalankannya pada database berisi data tanpa backup dan persetujuan administrator database.

### Konfigurasi aplikasi

Simpan konfigurasi Supabase sebagai environment variable pada komputer pengguna aplikasi. Contoh untuk sesi PowerShell saat ini:

```powershell
$env:SFH_SUPABASE_URL = 'https://PROJECT_REF.supabase.co'
$env:SFH_SUPABASE_PUBLISHABLE_KEY = 'sb_publishable_YOUR_KEY'
```

Jangan menulis nilai asli ke [AppConfig.vb](SingleFlowHospital/AppConfig.vb) atau file yang di-commit. Untuk konfigurasi Visual Studio, tetapkan environment variable pada akun Windows lalu buka ulang Visual Studio.

### Build dan jalankan

```powershell
dotnet restore SingleFlowHospital.slnx
dotnet build SingleFlowHospital.slnx
dotnet run --project SingleFlowHospital/SingleFlowHospital.vbproj
```

Login menggunakan akun dan password yang dibuat oleh skrip SQL. Tidak tersedia tombol login demo atau login cepat.

## Keamanan dan batasan

- Password diverifikasi di Supabase menggunakan hash bcrypt.
- Token sesi aplikasi hanya berlaku terbatas dan disimpan sebagai hash di database.
- Repository tidak menyimpan Project URL aktif, API key asli, password, token, atau data pasien.
- File build, cache, log, export, dan konfigurasi lokal diabaikan oleh Git.
- Validasi BPJS pada versi ini adalah simulasi lokal; integrasi BPJS resmi membutuhkan backend, kontrak, dan kredensial fasilitas kesehatan yang aman.
- Sebelum produksi, lakukan peninjauan RLS, audit, backup, pemulihan bencana, dan kepatuhan perlindungan data kesehatan.

## Struktur proyek

- [SingleFlowHospital.slnx](SingleFlowHospital.slnx) — solution.
- [SingleFlowHospital/SingleFlowHospital.vbproj](SingleFlowHospital/SingleFlowHospital.vbproj) — project aplikasi.
- `SingleFlowHospital/Forms/` — form dan dialog Windows Forms.
- `SingleFlowHospital/Services/` — koneksi Supabase dan layanan bisnis.
- `SingleFlowHospital/Models/` — model data dan hasil transaksi.
- `SingleFlowHospital/Helpers/` — tema, validasi, format, QR, cetak, dan utilitas UI.
- [Database/schema_dan_seed.sql](Database/schema_dan_seed.sql) — skema dan konfigurasi database.
- `Docs/` — panduan instalasi, operasional, dan arsitektur database.
