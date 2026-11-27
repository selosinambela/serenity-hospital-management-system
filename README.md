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
5. Menyelesaikan RME otomatis mengirim pasien ke **Apotek** jika ada resep, atau langsung ke **Kasir** jika tidak. Penyerahan obat di apotek otomatis memperbarui stok dan meneruskan pasien ke kasir.
6. Kasir memproses pembayaran dan mencetak bukti layanan.
7. Aktivitas penting tercatat untuk membantu audit dan pelaporan.

### RME dan layar antrean

- Pilih pasien poli, klik **Mulai pemeriksaan**, lalu isi keluhan dan diagnosis. Tanda vital serta catatan klinis tetap tersedia melalui **Tanda vital dan catatan tambahan**.
- Tambahkan tindakan dan obat bila diperlukan. Obat baru masuk resep setelah **Tambah obat** diklik; periksa dosis, frekuensi, durasi, dan jumlah sebelum menyelesaikan pemeriksaan.
- **Selesaikan pemeriksaan** menyimpan RME dan memindahkan antrean dalam satu transaksi. Tujuan berikutnya ditampilkan di bawah editor. Isian yang belum disimpan dilindungi dari refresh otomatis dan perpindahan menu.
- Layar antrean menampilkan **Antrean aktif (otomatis)**, bukan hanya riwayat panggilan. Pemindahan unit tidak berarti pasien sudah dipanggil: suara dipicu petugas melalui **Antrean Digital → Panggil Berikutnya/Terpilih**.
- **Panggil Berikutnya** memilih pasien hari ini yang belum dipanggil di unit tersebut. **Panggil Terpilih** digunakan untuk mengulang panggilan. Dokter, apoteker, dan kasir hanya dapat memanggil unitnya sendiri.
- Pada aplikasi yang sama, layar diperbarui setelah transaksi berhasil. Perubahan dari komputer lain diperiksa setiap sekitar **3 detik**, ditambah waktu jaringan; ini polling, bukan Supabase Realtime. Peringatan ditampilkan bila sinkronisasi gagal.
- Layar publik hanya menampilkan nomor antrean, unit, status, dan ruang panggilan; nama, NIK, serta diagnosis tidak ditampilkan atau dibacakan.
- Pada layar kecil, gunakan tombol **Menu** untuk melipat sidebar dan scrollbar untuk menjangkau area kerja. Editor RME menyesuaikan lebar dan menyediakan scroll untuk isian tambahan.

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

### Pembaruan database yang sudah digunakan

Untuk instalasi lama, **jangan jalankan ulang schema/seed**. Setelah backup, jalankan [migrasi workflow](Database/migrations/20261127_workflow_hardening.sql) melalui Supabase SQL Editor sebagai pemilik proyek. Migrasi ini tidak menghapus tabel, pasien, akun, ataupun password; dapat dijalankan ulang.

Migrasi memperketat pendaftaran duplikat, pemanggilan bersamaan, penguncian stok/tagihan, validasi input, dan akses rekam medis. Tarif pendaftaran/konsultasi mengikuti nilai saat pendaftaran. Skema baru sudah memuat perubahan yang sama. Perubahan source tidak otomatis menerapkan migrasi pada Supabase.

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

Di Visual Studio, buka solution lalu pilih project aplikasi sebagai startup project. Di VS Code, pasang dukungan debugger .NET/C#, jalankan task **Serenity: build**, lalu pilih **Serenity Hospital** pada Run and Debug (F5). Konfigurasi ini memakai environment Windows dan tidak menyimpan kredensial.

### Pengujian untuk tim pengembang

```powershell
dotnet run --project Tests/WorkflowSmoke/WorkflowSmoke.csproj --artifacts-path Tests/WorkflowSmoke/obj/artifacts
& ./Tests/DatabaseSmoke/Run.ps1
```

Uji UI memakai respons HTTP sintetis tanpa jaringan. Uji database memerlukan PostgreSQL 18 lokal (lokasi lain dapat diberikan melalui parameter `-PostgresBin`), membuat cluster baru khusus loopback, dan tidak menerima connection string Supabase. Seluruh pasien dan akun uji bersifat sintetis; server uji dihentikan setelah selesai. Artefak uji berada dalam direktori `obj` yang diabaikan Git.

Cakupan meliputi konstruksi form, layout RME pada beberapa ukuran dan DPI aktif, pemeliharaan input, hak menu/unit, sinkronisasi layar, login salah, alur dengan/tanpa resep/BPJS, stok tidak cukup, transaksi berulang, dua pemanggil bersamaan, serta refresh tagihan saat pembayaran berlangsung. Uji lokal tidak menggantikan uji penerimaan pada konfigurasi Supabase, printer, dan audio masing-masing rumah sakit.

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
