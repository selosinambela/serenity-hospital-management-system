# Panduan Operasional Ringkas

## Login

Masuk dengan username dan password yang diverifikasi oleh Supabase. Akun awal `admin`, `dokter`, `apoteker`, dan `kasir` memiliki menu sesuai perannya. Login tanpa password atau dengan kredensial salah akan ditolak. Tidak ada tombol masuk cepat.

Simpan password acak yang ditampilkan sekali oleh skrip instalasi di password manager tim. Administrator dapat mengganti password melalui menu Master Data > Pengguna.

## Admin / Loket

- Dashboard KPI: pasien, kuota, antrean, kas/klaim.
- Pendaftaran multikanal: Loket, Online simulasi, Kiosk simulasi.
- Check-In kode/QR.
- Antrean loket/poli serta layar TV.
- CRUD master poli, dokter, jadwal, pasien, obat, tindakan, pengguna.
- Laporan dan ekspor CSV.

## Dokter / Poli

- Memuat antrean poli milik dokter yang login.
- Panggil pasien, lalu klik mulai pemeriksaan.
- Melihat riwayat kunjungan pasien.
- Mengisi keluhan, tekanan darah, suhu, berat badan, diagnosis, tindakan, catatan, dan e-resep.
- Penyimpanan RME, tindakan, resep, invoice, serta perpindahan status dilakukan oleh satu RPC database.

## Apoteker

- Melihat antrean resep secara otomatis.
- Memeriksa detail dosis, frekuensi, durasi, jumlah, harga, dan stok.
- Memproses resep; database mengunci baris obat, memvalidasi stok, mengurangi stok, memperbarui invoice, lalu meneruskan ke kasir.

## Kasir

- Memuat pasien `MENUNGGU_KASIR`.
- Menghitung ulang tagihan dari komponen pendaftaran, konsultasi, tindakan, dan obat.
- BPJS aktif menghasilkan beban pasien Rp0 dan bukti layanan.
- Umum mendukung Tunai, Kartu, Transfer, dan QRIS; pembayaran tunai menghitung kembalian.
- Print Preview tersedia setelah transaksi final.

## Layar antrean

- Jendela terpisah dan dapat dimaksimalkan pada layar TV.
- Refresh otomatis setiap 3 detik.
- Menampilkan panggilan terbaru per unit.
- Mengucapkan panggilan baru melalui `System.Speech`; bila audio tidak tersedia, tampilan tetap berjalan.

## Status alur

| Status | Arti |
|---|---|
| `MENUNGGU_LOKET` | Terdaftar, belum check-in/diteruskan |
| `ANTREAN_POLI` | Hadir dan menunggu dokter |
| `SEDANG_DIPERIKSA` | Pemeriksaan sedang berlangsung |
| `ANTREAN_APOTEK` | Ada resep yang perlu diserahkan |
| `MENUNGGU_KASIR` | Siap ditagihkan |
| `SELESAI` | Pembayaran/bukti layanan final |
| `BATAL` | Pendaftaran dibatalkan |
