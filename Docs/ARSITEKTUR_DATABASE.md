# Arsitektur Database Supabase

## Tabel utama

### Master

- `poliklinik` — kode, nama, prefix antrean, biaya pendaftaran/konsultasi.
- `dokter` — poli, SIP, spesialisasi, override biaya konsultasi.
- `jadwal_dokter` — tanggal, jam praktik, kuota harian.
- `users` — akun aplikasi dan peran; password disimpan sebagai bcrypt/`crypt` hash.
- `pasien` — nomor RM, NIK, demografi, kartu dan status BPJS internal.
- `tindakan_medis` — master tindakan dan harga.
- `obat` — stok, minimum stok, satuan, harga jual.

### Transaksi

- `pendaftaran_antrean` — pusat alur pasien dari pendaftaran hingga selesai.
- `rekam_medis` dan `rekam_medis_tindakan` — RME serta tindakan terpilih.
- `resep` dan `resep_detail` — e-resep dan item obat.
- `pembayaran` — snapshot komponen biaya, cakupan BPJS, pembayaran, kembalian.
- `status_history` — jejak perpindahan status.
- `queue_calls` — log panggilan antrean untuk layar TV dan suara.
- `audit_log` — audit tindakan penting.

### Internal

- `app_sessions` — hash token sesi 12 jam; raw token hanya dikirim satu kali ke aplikasi.
- `medical_record_sequences` — generator nomor RM tahunan.
- `queue_sequences` — generator antrean per tanggal dan poli.

## View UI

- `v_users_safe`
- `v_doctor_master`
- `v_schedule_master`
- `v_registration_queue`
- `v_prescription_queue`
- `v_payment_queue`
- `v_medical_action_detail`
- `v_prescription_detail`
- `v_medical_history`
- `v_queue_display`
- `v_payment_report`

## RPC transaksi

### Autentikasi

- `login_app`
- `logout_app`
- `get_current_user`

### Pendaftaran dan antrean

- `validate_bpjs_card`
- `register_patient_and_queue`
- `update_registration_basic`
- `check_in_registration`
- `call_queue`
- `call_next_queue`
- `start_examination`
- `cancel_registration`
- `delete_registration`

### Klinis, farmasi, kasir

- `save_medical_record`
- `process_prescription`
- `refresh_invoice`
- `finalize_payment`

### Dashboard dan admin

- `dashboard_summary`
- `admin_save_user`
- `admin_delete_user`

Fungsi helper sesi, generator urutan, dan trigger juga didefinisikan di SQL.

## Konsistensi transaksi

- Jadwal dokter dikunci saat pendaftaran sebelum kuota dihitung.
- Generator nomor antrean memakai upsert atomik.
- RME, tindakan, resep, invoice, dan status pasien disimpan dalam satu transaksi RPC.
- Pemrosesan resep mengunci stok obat dan gagal seluruhnya bila satu item tidak cukup.
- Invoice final tidak dihitung ulang setelah transaksi selesai/batal.
- Pembayaran dan status `SELESAI` diperbarui bersama.

## RLS dan akses

Semua tabel aplikasi mengaktifkan Row Level Security. Request desktop membawa header `X-App-Session`; database meng-hash token tersebut dan mencocokkannya dengan sesi aktif. CRUD master langsung dibatasi oleh policy, sedangkan perubahan lintas tabel dilakukan melalui RPC `security definer` yang melakukan validasi peran dan status bisnis.
