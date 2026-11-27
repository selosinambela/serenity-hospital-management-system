-- Serenity Hospital: additive workflow hardening, safe for an existing database.
-- Back up first. Run once in Supabase SQL Editor as project owner.
-- No DROP TABLE, seed, user/password reset, or patient data rewrite.
begin;

create or replace function public.register_patient_and_queue(
    p_patient jsonb,
    p_schedule_id uuid,
    p_channel text,
    p_payer_type text,
    p_bpjs_card_no text default null,
    p_notes text default null
)
returns jsonb
language plpgsql
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_user_id uuid;
    v_schedule record;
    v_patient public.pasien%rowtype;
    v_registration public.pendaftaran_antrean%rowtype;
    v_nik text;
    v_name text;
    v_birth date;
    v_gender text;
    v_address text;
    v_phone text;
    v_email text;
    v_bpjs text;
    v_bpjs_active boolean := false;
    v_booked integer;
    v_queue integer;
    v_reg_code text;
    v_consultation numeric(14,2);
begin
    v_user_id := public.assert_role('ADMIN_LOKET');
    p_channel := upper(trim(coalesce(p_channel, '')));
    p_payer_type := upper(trim(coalesce(p_payer_type, '')));
    if p_channel not in ('LOKET','ONLINE','KIOSK') then
        raise exception using errcode = 'P0001', message = 'Kanal pendaftaran tidak valid.';
    end if;
    if p_payer_type not in ('UMUM','BPJS') then
        raise exception using errcode = 'P0001', message = 'Jenis penjamin tidak valid.';
    end if;

    v_nik := regexp_replace(coalesce(p_patient->>'national_id', ''), '[^0-9]', '', 'g');
    v_name := trim(coalesce(p_patient->>'full_name', ''));
    v_gender := upper(trim(coalesce(p_patient->>'gender', '')));
    v_address := trim(coalesce(p_patient->>'address', ''));
    v_phone := nullif(trim(coalesce(p_patient->>'phone', '')), '');
    v_email := nullif(lower(trim(coalesce(p_patient->>'email', ''))), '');

    begin
        v_birth := (p_patient->>'birth_date')::date;
    exception when others then
        raise exception using errcode = 'P0001', message = 'Tanggal lahir pasien tidak valid.';
    end;

    if v_nik !~ '^[0-9]{16}$' then raise exception using errcode = 'P0001', message = 'NIK wajib 16 digit.'; end if;
    if length(v_name) < 3 then raise exception using errcode = 'P0001', message = 'Nama pasien minimal 3 karakter.'; end if;
    if v_birth is null or v_birth > current_date then raise exception using errcode = 'P0001', message = 'Tanggal lahir tidak boleh di masa depan.'; end if;
    if v_gender not in ('L','P') then raise exception using errcode = 'P0001', message = 'Jenis kelamin wajib L atau P.'; end if;
    if length(v_address) < 5 then raise exception using errcode = 'P0001', message = 'Alamat pasien belum lengkap.'; end if;

    if p_payer_type = 'BPJS' then
        v_bpjs := regexp_replace(coalesce(p_bpjs_card_no, ''), '[^0-9]', '', 'g');
        if v_bpjs !~ '^[0-9]{13}$' then raise exception using errcode = 'P0001', message = 'Nomor kartu BPJS wajib 13 digit.'; end if;
        select exists(
            select 1 from public.pasien
            where bpjs_card_no = v_bpjs
              and bpjs_status = 'AKTIF'
              and national_id = v_nik
        ) into v_bpjs_active;
        if not v_bpjs_active then
            raise exception using errcode = 'P0001', message = 'Nomor BPJS belum aktif atau tidak cocok dengan NIK pasien pada master pasien.';
        end if;
    end if;

    select s.*, d.poliklinik_id, d.full_name as doctor_name, d.consultation_fee_override,
           p.name as clinic_name, p.queue_prefix, p.registration_fee, p.consultation_fee
    into v_schedule
    from public.jadwal_dokter s
    join public.dokter d on d.id = s.dokter_id and d.active
    join public.poliklinik p on p.id = d.poliklinik_id and p.active
    where s.id = p_schedule_id and s.active
    for update of s;

    if not found then raise exception using errcode = 'P0001', message = 'Jadwal dokter tidak ditemukan atau tidak aktif.'; end if;
    if v_schedule.schedule_date < current_date then raise exception using errcode = 'P0001', message = 'Jadwal yang sudah lewat tidak dapat dipilih.'; end if;

    select count(*) into v_booked
    from public.pendaftaran_antrean
    where jadwal_dokter_id = p_schedule_id and flow_status <> 'BATAL';
    if v_booked >= v_schedule.daily_quota then
        raise exception using errcode = 'P0001', message = 'Kuota dokter pada jadwal ini sudah penuh.';
    end if;

    -- Serialize creation of the same NIK, even across different schedules.
    perform pg_advisory_xact_lock(hashtextextended(v_nik, 0));
    select * into v_patient from public.pasien where national_id = v_nik for update;
    if found and exists (
        select 1 from public.pendaftaran_antrean
        where pasien_id = v_patient.id and jadwal_dokter_id = p_schedule_id
          and flow_status not in ('SELESAI','BATAL')
    ) then
        raise exception using errcode = 'P0001', message = 'Pasien sudah memiliki antrean aktif pada jadwal ini. Gunakan antrean yang sudah ada.';
    end if;
    if found then
        update public.pasien
        set full_name = v_name, birth_date = v_birth, gender = v_gender, address = v_address,
            phone = v_phone, email = v_email,
            bpjs_card_no = case when p_payer_type = 'BPJS' then v_bpjs else bpjs_card_no end
        where id = v_patient.id
        returning * into v_patient;
    else
        insert into public.pasien(medical_record_no, national_id, full_name, birth_date, gender, address, phone, email, bpjs_card_no, bpjs_status)
        values (public.next_medical_record_no(), v_nik, v_name, v_birth, v_gender, v_address, v_phone, v_email,
                case when p_payer_type = 'BPJS' then v_bpjs else null end,
                case when p_payer_type = 'BPJS' then 'AKTIF' else 'BELUM_DIVERIFIKASI' end)
        returning * into v_patient;
    end if;

    v_queue := public.next_queue_number(v_schedule.schedule_date, v_schedule.poliklinik_id);
    v_reg_code := 'REG-' || to_char(v_schedule.schedule_date, 'YYYYMMDD') || '-' || upper(substr(replace(extensions.gen_random_uuid()::text, '-', ''), 1, 8));

    insert into public.pendaftaran_antrean(
        registration_code, queue_number, queue_label, pasien_id, jadwal_dokter_id, poliklinik_id,
        dokter_id, service_date, channel, payer_type, bpjs_card_no, bpjs_active, notes, created_by
    ) values (
        v_reg_code, v_queue, v_schedule.queue_prefix || '-' || lpad(v_queue::text, 3, '0'),
        v_patient.id, p_schedule_id, v_schedule.poliklinik_id, v_schedule.dokter_id,
        v_schedule.schedule_date, p_channel, p_payer_type,
        case when p_payer_type = 'BPJS' then v_bpjs else null end,
        case when p_payer_type = 'BPJS' then v_bpjs_active else false end,
        nullif(trim(coalesce(p_notes, '')), ''), v_user_id
    ) returning * into v_registration;

    v_consultation := coalesce(v_schedule.consultation_fee_override, v_schedule.consultation_fee);
    insert into public.pembayaran(
        pendaftaran_id, invoice_no, payer_type, registration_fee, consultation_fee,
        total_bill, bpjs_covered, patient_amount
    ) values (
        v_registration.id,
        'INV-' || to_char(v_schedule.schedule_date, 'YYYYMMDD') || '-' || upper(substr(replace(extensions.gen_random_uuid()::text, '-', ''), 1, 8)),
        p_payer_type, v_schedule.registration_fee, v_consultation,
        v_schedule.registration_fee + v_consultation,
        p_payer_type = 'BPJS' and v_bpjs_active,
        case when p_payer_type = 'BPJS' and v_bpjs_active then 0 else v_schedule.registration_fee + v_consultation end
    );

    insert into public.status_history(pendaftaran_id, old_status, new_status, note, changed_by)
    values (v_registration.id, null, 'MENUNGGU_LOKET', 'Pendaftaran dibuat melalui kanal ' || p_channel, v_user_id);

    insert into public.audit_log(user_id, action_name, entity_name, entity_id, details)
    values (v_user_id, 'CREATE', 'pendaftaran_antrean', v_registration.id::text, jsonb_build_object('channel', p_channel, 'payer_type', p_payer_type));

    return jsonb_build_object(
        'id', v_registration.id,
        'registration_code', v_registration.registration_code,
        'queue_label', v_registration.queue_label,
        'service_date', v_registration.service_date,
        'patient_id', v_patient.id,
        'medical_record_no', v_patient.medical_record_no,
        'patient_name', v_patient.full_name,
        'clinic_name', v_schedule.clinic_name,
        'doctor_name', v_schedule.doctor_name,
        'start_time', v_schedule.start_time,
        'payer_type', p_payer_type,
        'flow_status', v_registration.flow_status
    );
end;
$$;

create or replace function public.call_next_queue(p_unit text, p_poliklinik_id uuid, p_counter_name text)
returns jsonb
language plpgsql
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_registration_id uuid;
begin
    perform public.assert_signed_in();
    p_unit := upper(trim(p_unit));
    select r.id into v_registration_id
    from public.pendaftaran_antrean r
    where service_date = current_date
      and (p_poliklinik_id is null or poliklinik_id = p_poliklinik_id)
      and (public.current_app_role() <> 'DOKTER_POLI' or p_unit <> 'POLI' or dokter_id = public.current_app_doctor_id())
      and flow_status = case p_unit
          when 'LOKET' then 'MENUNGGU_LOKET'
          when 'POLI' then 'ANTREAN_POLI'
          when 'APOTEK' then 'ANTREAN_APOTEK'
          when 'KASIR' then 'MENUNGGU_KASIR'
          else '__INVALID__' end
      and not exists (
          select 1 from public.queue_calls c
          where c.pendaftaran_id = r.id and c.unit_name = p_unit
      )
    order by coalesce(checkin_at, registered_at), queue_number
    limit 1 for update of r skip locked;
    if v_registration_id is null then raise exception using errcode = 'P0001', message = 'Tidak ada antrean yang belum dipanggil. Gunakan Panggil Terpilih untuk mengulang panggilan.'; end if;
    return public.call_queue(v_registration_id, p_unit, p_counter_name);
end;
$$;

create or replace function public.refresh_invoice(p_registration_id uuid)
returns jsonb
language plpgsql
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_registration record;
    v_registration_fee numeric(14,2);
    v_consultation_fee numeric(14,2);
    v_action_fee numeric(14,2);
    v_medicine_fee numeric(14,2);
    v_total numeric(14,2);
    v_covered boolean;
    v_invoice public.pembayaran%rowtype;
    v_existing public.pembayaran%rowtype;
begin
    perform public.assert_signed_in();
    -- All workflow writers acquire registration before invoice (same lock order).
    perform 1 from public.pendaftaran_antrean where id = p_registration_id for update;
    if not found then raise exception using errcode = 'P0001', message = 'Pendaftaran tidak ditemukan.'; end if;
    select * into v_existing from public.pembayaran where pendaftaran_id = p_registration_id for update;
    if found and v_existing.payment_status in ('LUNAS','DITANGGUNG_BPJS','BATAL') then
        return to_jsonb(v_existing);
    end if;

    select r.*, p.registration_fee, p.consultation_fee as clinic_consultation_fee, d.consultation_fee_override
    into v_registration
    from public.pendaftaran_antrean r
    join public.poliklinik p on p.id = r.poliklinik_id
    join public.dokter d on d.id = r.dokter_id
    where r.id = p_registration_id;
    if not found then raise exception using errcode = 'P0001', message = 'Pendaftaran tidak ditemukan.'; end if;

    -- Preserve the tariffs accepted at registration, not today's master price.
    v_registration_fee := coalesce(v_existing.registration_fee, v_registration.registration_fee);
    v_consultation_fee := coalesce(v_existing.consultation_fee, v_registration.consultation_fee_override, v_registration.clinic_consultation_fee);
    select coalesce(sum(rt.subtotal), 0) into v_action_fee
    from public.rekam_medis rm join public.rekam_medis_tindakan rt on rt.rekam_medis_id = rm.id
    where rm.pendaftaran_id = p_registration_id;
    select coalesce(sum(rd.subtotal), 0) into v_medicine_fee
    from public.resep r join public.resep_detail rd on rd.resep_id = r.id
    where r.pendaftaran_id = p_registration_id and r.status <> 'BATAL';
    v_total := v_registration_fee + v_consultation_fee + v_action_fee + v_medicine_fee;
    v_covered := v_registration.payer_type = 'BPJS' and v_registration.bpjs_active;

    insert into public.pembayaran(
        pendaftaran_id, invoice_no, payer_type, registration_fee, consultation_fee, action_fee, medicine_fee,
        total_bill, bpjs_covered, patient_amount
    ) values (
        p_registration_id,
        'INV-' || to_char(v_registration.service_date, 'YYYYMMDD') || '-' || upper(substr(replace(extensions.gen_random_uuid()::text, '-', ''), 1, 8)),
        v_registration.payer_type, v_registration_fee, v_consultation_fee, v_action_fee, v_medicine_fee,
        v_total, v_covered, case when v_covered then 0 else v_total end
    )
    on conflict (pendaftaran_id) do update set
        payer_type = excluded.payer_type,
        registration_fee = excluded.registration_fee,
        consultation_fee = excluded.consultation_fee,
        action_fee = excluded.action_fee,
        medicine_fee = excluded.medicine_fee,
        total_bill = excluded.total_bill,
        bpjs_covered = excluded.bpjs_covered,
        patient_amount = excluded.patient_amount
    returning * into v_invoice;

    return to_jsonb(v_invoice);
end;
$$;

create or replace function public.save_medical_record(
    p_registration_id uuid,
    p_main_complaint text,
    p_systolic integer,
    p_diastolic integer,
    p_temperature numeric,
    p_weight numeric,
    p_diagnosis text,
    p_actions_summary text,
    p_clinical_notes text,
    p_actions jsonb,
    p_prescription jsonb,
    p_prescription_notes text default null
)
returns jsonb
language plpgsql
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_user_id uuid := public.assert_role('DOKTER_POLI','ADMIN_LOKET');
    v_registration public.pendaftaran_antrean%rowtype;
    v_medical public.rekam_medis%rowtype;
    v_prescription public.resep%rowtype;
    v_item jsonb;
    v_action public.tindakan_medis%rowtype;
    v_medicine public.obat%rowtype;
    v_next_status text;
    v_rx_count integer := jsonb_array_length(coalesce(p_prescription, '[]'::jsonb));
begin
    if length(trim(coalesce(p_main_complaint, ''))) < 3 then raise exception using errcode = 'P0001', message = 'Keluhan utama wajib diisi.'; end if;
    if length(trim(coalesce(p_diagnosis, ''))) < 2 then raise exception using errcode = 'P0001', message = 'Diagnosis wajib diisi.'; end if;
    if (p_systolic is not null and p_systolic not between 40 and 300)
       or (p_diastolic is not null and p_diastolic not between 20 and 200)
       or (p_temperature is not null and (p_temperature not between 30 and 45 or p_temperature = 'NaN'::numeric))
       or (p_weight is not null and (p_weight not between 0.1 and 500 or p_weight = 'NaN'::numeric)) then
        raise exception using errcode = 'P0001', message = 'Tanda vital di luar rentang input yang didukung. Periksa kembali nilai dan satuannya.';
    end if;

    select * into v_registration from public.pendaftaran_antrean where id = p_registration_id for update;
    if not found or v_registration.flow_status <> 'SEDANG_DIPERIKSA' then
        raise exception using errcode = 'P0001', message = 'Mulai pemeriksaan terlebih dahulu sebelum menyimpan RME.';
    end if;
    if public.current_app_role() = 'DOKTER_POLI' and public.current_app_doctor_id() is distinct from v_registration.dokter_id then
        raise exception using errcode = 'P0001', message = 'Dokter hanya dapat menyimpan RME pasien pada jadwalnya sendiri.';
    end if;

    insert into public.rekam_medis(
        pendaftaran_id, pasien_id, dokter_id, main_complaint, systolic, diastolic, temperature, weight,
        diagnosis, actions_summary, clinical_notes, examined_at, created_by
    ) values (
        p_registration_id, v_registration.pasien_id, v_registration.dokter_id, trim(p_main_complaint), p_systolic, p_diastolic,
        p_temperature, p_weight, trim(p_diagnosis), nullif(trim(coalesce(p_actions_summary,'')), ''),
        nullif(trim(coalesce(p_clinical_notes,'')), ''), now(), v_user_id
    )
    on conflict (pendaftaran_id) do update set
        main_complaint = excluded.main_complaint, systolic = excluded.systolic, diastolic = excluded.diastolic,
        temperature = excluded.temperature, weight = excluded.weight, diagnosis = excluded.diagnosis,
        actions_summary = excluded.actions_summary, clinical_notes = excluded.clinical_notes,
        examined_at = now(), created_by = v_user_id
    returning * into v_medical;

    delete from public.rekam_medis_tindakan where rekam_medis_id = v_medical.id;
    for v_item in select value from jsonb_array_elements(coalesce(p_actions, '[]'::jsonb)) loop
        select * into v_action from public.tindakan_medis where id = (v_item->>'action_id')::uuid and active;
        if not found then raise exception using errcode = 'P0001', message = 'Tindakan medis tidak ditemukan atau tidak aktif.'; end if;
        insert into public.rekam_medis_tindakan(rekam_medis_id, tindakan_medis_id, quantity, unit_price)
        values (v_medical.id, v_action.id, greatest(1, coalesce((v_item->>'quantity')::integer, 1)), v_action.price);
    end loop;

    if v_rx_count > 0 then
        insert into public.resep(pendaftaran_id, rekam_medis_id, status, notes, prescribed_by, prescribed_at)
        values (p_registration_id, v_medical.id, 'MENUNGGU', nullif(trim(coalesce(p_prescription_notes,'')), ''), v_user_id, now())
        on conflict (pendaftaran_id) do update set status = 'MENUNGGU', notes = excluded.notes, prescribed_by = v_user_id,
            prescribed_at = now(), processed_by = null, processed_at = null
        returning * into v_prescription;

        delete from public.resep_detail where resep_id = v_prescription.id;
        for v_item in select value from jsonb_array_elements(p_prescription) loop
            select * into v_medicine from public.obat where id = (v_item->>'medicine_id')::uuid and active;
            if not found then raise exception using errcode = 'P0001', message = 'Obat tidak ditemukan atau tidak aktif.'; end if;
            if coalesce((v_item->>'quantity')::integer, 0) <= 0 then raise exception using errcode = 'P0001', message = 'Jumlah obat harus lebih dari nol.'; end if;
            if length(trim(coalesce(v_item->>'dosage',''))) = 0 or length(trim(coalesce(v_item->>'frequency',''))) = 0 then
                raise exception using errcode = 'P0001', message = 'Dosis dan frekuensi obat wajib diisi.';
            end if;
            insert into public.resep_detail(resep_id, obat_id, dosage, frequency, duration_days, quantity, unit_price)
            values (
                v_prescription.id, v_medicine.id,
                trim(coalesce(v_item->>'dosage','')), trim(coalesce(v_item->>'frequency','')),
                greatest(1, coalesce((v_item->>'duration_days')::integer,1)),
                (v_item->>'quantity')::integer, v_medicine.selling_price
            );
        end loop;
        v_next_status := 'ANTREAN_APOTEK';
    else
        update public.resep set status = 'BATAL', processed_at = null, processed_by = null where pendaftaran_id = p_registration_id;
        v_next_status := 'MENUNGGU_KASIR';
    end if;

    update public.pendaftaran_antrean set flow_status = v_next_status where id = p_registration_id;
    insert into public.status_history(pendaftaran_id, old_status, new_status, note, changed_by)
    values (p_registration_id, v_registration.flow_status, v_next_status, 'Pemeriksaan dan RME disimpan', v_user_id);
    perform public.refresh_invoice(p_registration_id);
    return jsonb_build_object('medical_record_id', v_medical.id, 'next_status', v_next_status, 'prescription_count', v_rx_count);
end;
$$;

create or replace function public.process_prescription(p_registration_id uuid)
returns jsonb
language plpgsql
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_user_id uuid := public.assert_role('APOTEKER','ADMIN_LOKET');
    v_registration public.pendaftaran_antrean%rowtype;
    v_prescription public.resep%rowtype;
    v_line record;
    v_invoice jsonb;
begin
    select * into v_registration from public.pendaftaran_antrean where id = p_registration_id for update;
    if not found or v_registration.flow_status <> 'ANTREAN_APOTEK' then
        raise exception using errcode = 'P0001', message = 'Pasien tidak berada pada antrean apotek.';
    end if;
    select * into v_prescription from public.resep where pendaftaran_id = p_registration_id for update;
    if not found or v_prescription.status <> 'MENUNGGU' then
        raise exception using errcode = 'P0001', message = 'Resep tidak tersedia atau sudah diproses.';
    end if;

    for v_line in
        select rd.obat_id, rd.quantity, o.name, o.stock
        from public.resep_detail rd
        join public.obat o on o.id = rd.obat_id
        where rd.resep_id = v_prescription.id
        order by o.id
        for update of o
    loop
        if v_line.stock < v_line.quantity then
            raise exception using errcode = 'P0001', message = 'Stok obat ' || v_line.name || ' tidak mencukupi.';
        end if;
        update public.obat set stock = stock - v_line.quantity where id = v_line.obat_id;
    end loop;

    update public.resep set status = 'SELESAI', processed_by = v_user_id, processed_at = now() where id = v_prescription.id;
    update public.pendaftaran_antrean set flow_status = 'MENUNGGU_KASIR' where id = p_registration_id;
    insert into public.status_history(pendaftaran_id, old_status, new_status, note, changed_by)
    values (p_registration_id, 'ANTREAN_APOTEK', 'MENUNGGU_KASIR', 'Resep selesai diproses dan stok dikurangi', v_user_id);
    v_invoice := public.refresh_invoice(p_registration_id);
    return jsonb_build_object('success', true, 'next_status', 'MENUNGGU_KASIR', 'invoice', v_invoice);
end;
$$;

create or replace function public.finalize_payment(p_registration_id uuid, p_payment_method text, p_amount_paid numeric)
returns jsonb
language plpgsql
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_user_id uuid := public.assert_role('KASIR','ADMIN_LOKET');
    v_registration public.pendaftaran_antrean%rowtype;
    v_invoice public.pembayaran%rowtype;
    v_change numeric(14,2);
    v_status text;
begin
    select * into v_registration from public.pendaftaran_antrean where id = p_registration_id for update;
    if not found or v_registration.flow_status <> 'MENUNGGU_KASIR' then
        raise exception using errcode = 'P0001', message = 'Pasien tidak berada pada antrean kasir.';
    end if;
    perform public.refresh_invoice(p_registration_id);
    select * into v_invoice from public.pembayaran where pendaftaran_id = p_registration_id for update;

    if v_invoice.bpjs_covered then
        p_payment_method := 'BPJS';
        p_amount_paid := 0;
        v_change := 0;
        v_status := 'DITANGGUNG_BPJS';
    else
        p_payment_method := upper(trim(coalesce(p_payment_method, '')));
        if p_payment_method not in ('TUNAI','DEBIT','QRIS','TRANSFER') then raise exception using errcode = 'P0001', message = 'Metode pembayaran tidak valid.'; end if;
        if p_amount_paid is null or p_amount_paid = 'NaN'::numeric or p_amount_paid = 'Infinity'::numeric or p_amount_paid < 0 or p_amount_paid < v_invoice.patient_amount then raise exception using errcode = 'P0001', message = 'Jumlah pembayaran kurang dari tagihan pasien.'; end if;
        v_change := p_amount_paid - v_invoice.patient_amount;
        v_status := 'LUNAS';
    end if;

    update public.pembayaran
    set payment_method = p_payment_method, amount_paid = p_amount_paid, change_amount = v_change,
        payment_status = v_status, cashier_id = v_user_id, paid_at = now()
    where id = v_invoice.id
    returning * into v_invoice;

    update public.pendaftaran_antrean set flow_status = 'SELESAI', completed_at = now() where id = p_registration_id;
    insert into public.status_history(pendaftaran_id, old_status, new_status, note, changed_by)
    values (p_registration_id, 'MENUNGGU_KASIR', 'SELESAI', 'Pembayaran/penjamin diselesaikan', v_user_id);
    insert into public.audit_log(user_id, action_name, entity_name, entity_id, details)
    values (v_user_id, 'PAYMENT_COMPLETE', 'pembayaran', v_invoice.id::text, jsonb_build_object('status', v_status, 'amount', v_invoice.patient_amount));
    return to_jsonb(v_invoice);
end;
$$;

alter policy read_rekam on public.rekam_medis using (public.current_app_role() in ('ADMIN_LOKET','DOKTER_POLI'));
alter policy read_rekam_tindakan on public.rekam_medis_tindakan using (public.current_app_role() in ('ADMIN_LOKET','DOKTER_POLI'));
notify pgrst, 'reload schema';
commit;
