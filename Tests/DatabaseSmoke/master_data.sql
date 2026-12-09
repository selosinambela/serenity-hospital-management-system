-- Synthetic data only, executed in Run.ps1's disposable local cluster.
\set ON_ERROR_STOP on
begin;
do $$
declare
    password text := encode(extensions.gen_random_bytes(24), 'hex');
    auth jsonb;
begin
    update public.users set password_hash = extensions.crypt(password, extensions.gen_salt('bf')) where username = 'admin';
    auth := public.login_app('admin', password);
    perform set_config('request.headers', jsonb_build_object('x-app-session', auth->>'session_token')::text, true);
end $$;
set local role anon;
do $$
declare
    clinic uuid;
    doctor uuid;
    schedule uuid;
    medicine uuid;
    action uuid;
    patient uuid;
    account uuid;
begin
    insert into public.poliklinik(code, name, queue_prefix, registration_fee, consultation_fee)
      values ('TEST-POLI', 'Synthetic clinic', 'TST', 1000, 2000) returning id into strict clinic;
    insert into public.dokter(poliklinik_id, code, full_name, sip_number, specialization)
      values (clinic, 'TEST-DOCTOR', 'Synthetic doctor', 'TEST-SIP', 'Umum') returning id into strict doctor;
    insert into public.jadwal_dokter(dokter_id, schedule_date, start_time, end_time, daily_quota)
      values (doctor, current_date + 400, '08:00', '12:00', 10) returning id into strict schedule;
    insert into public.obat(code, name, unit, stock, minimum_stock, selling_price)
      values ('TEST-MED', 'Synthetic medicine', 'Tablet', 25, 5, 1000) returning id into strict medicine;
    insert into public.tindakan_medis(code, name, price)
      values ('TEST-ACTION', 'Synthetic action', 3000) returning id into strict action;
    insert into public.pasien(national_id, full_name, birth_date, gender, address)
      values ('9999999999999801', 'Synthetic master patient', '1990-01-01', 'L', 'Synthetic address') returning id into strict patient;
    account := public.admin_save_user(null, 'test-pharmacist', 'Synthetic pharmacist', 'APOTEKER', 'Synthetic-Test-123!', null, true);
    assert exists(select 1 from public.v_doctor_master where id = doctor and clinic_name = 'Synthetic clinic'), 'Doctor lookup missing clinic';
    assert exists(select 1 from public.v_schedule_master where id = schedule), 'Future schedule missing';
    assert exists(select 1 from public.v_users_safe where id = account and role = 'APOTEKER'), 'Pharmacist missing';
    assert exists(select 1 from public.pasien where id = patient and medical_record_no is not null), 'Patient missing generated RM';
    update public.obat set stock = 50 where id = medicine;
    assert exists(select 1 from public.obat where id = medicine and stock = 50), 'Stock update missing';
    update public.dokter set full_name = 'Updated synthetic doctor' where id = doctor;
    assert exists(select 1 from public.v_doctor_master where id = doctor and full_name = 'Updated synthetic doctor'), 'Doctor update missing';
    assert public.admin_delete_user(account), 'User deletion failed';
    delete from public.jadwal_dokter where id = schedule;
    delete from public.dokter where id = doctor;
    delete from public.poliklinik where id = clinic;
    delete from public.obat where id = medicine;
    delete from public.tindakan_medis where id = action;
    delete from public.pasien where id = patient;
    assert not exists(select 1 from public.obat where id = medicine), 'Delete missing';
    raise notice 'PASS master CRUD, lookup views, pharmacist account and patient RM under anon + admin session';
end $$;
rollback;
