-- ============================================================================
-- SINGLE-FLOW HOSPITAL MANAGEMENT SYSTEM
-- Supabase PostgreSQL schema + seed data
-- Jalankan seluruh file ini sekali di Supabase SQL Editor pada proyek BARU.
-- Password awal akun dibuat acak dan hanya ditampilkan satu kali di hasil query terakhir.
-- ============================================================================

begin;

create schema if not exists extensions;
create extension if not exists pgcrypto with schema extensions;

-- --------------------------------------------------------------------------
-- Bersihkan objek aplikasi agar skrip aman dijalankan ulang di proyek uji.
-- Jangan jalankan pada database produksi tanpa backup.
-- --------------------------------------------------------------------------
drop view if exists public.v_payment_report cascade;
drop view if exists public.v_prescription_detail cascade;
drop view if exists public.v_medical_action_detail cascade;
drop view if exists public.v_queue_display cascade;
drop view if exists public.v_medical_history cascade;
drop view if exists public.v_payment_queue cascade;
drop view if exists public.v_prescription_queue cascade;
drop view if exists public.v_registration_queue cascade;
drop view if exists public.v_schedule_master cascade;
drop view if exists public.v_doctor_master cascade;
drop view if exists public.v_users_safe cascade;

drop table if exists public.audit_log cascade;
drop table if exists public.queue_calls cascade;
drop table if exists public.status_history cascade;
drop table if exists public.pembayaran cascade;
drop table if exists public.resep_detail cascade;
drop table if exists public.resep cascade;
drop table if exists public.rekam_medis_tindakan cascade;
drop table if exists public.rekam_medis cascade;
drop table if exists public.pendaftaran_antrean cascade;
drop table if exists public.obat cascade;
drop table if exists public.tindakan_medis cascade;
drop table if exists public.pasien cascade;
drop table if exists public.users cascade;
drop table if exists public.app_sessions cascade;
drop table if exists public.jadwal_dokter cascade;
drop table if exists public.dokter cascade;
drop table if exists public.poliklinik cascade;
drop table if exists public.queue_sequences cascade;
drop table if exists public.medical_record_sequences cascade;

-- --------------------------------------------------------------------------
-- MASTER DATA
-- --------------------------------------------------------------------------
create table public.poliklinik (
    id uuid primary key default extensions.gen_random_uuid(),
    code varchar(12) not null unique,
    name varchar(120) not null,
    queue_prefix varchar(5) not null unique,
    registration_fee numeric(14,2) not null default 0 check (registration_fee >= 0),
    consultation_fee numeric(14,2) not null default 0 check (consultation_fee >= 0),
    active boolean not null default true,
    created_at timestamptz not null default now(),
    updated_at timestamptz not null default now(),
    constraint poliklinik_code_format check (code = upper(code)),
    constraint poliklinik_prefix_format check (queue_prefix = upper(queue_prefix))
);

create table public.dokter (
    id uuid primary key default extensions.gen_random_uuid(),
    poliklinik_id uuid not null references public.poliklinik(id) on update cascade on delete restrict,
    code varchar(20) not null unique,
    full_name varchar(150) not null,
    sip_number varchar(80) not null unique,
    specialization varchar(120) not null,
    consultation_fee_override numeric(14,2) null check (consultation_fee_override is null or consultation_fee_override >= 0),
    active boolean not null default true,
    created_at timestamptz not null default now(),
    updated_at timestamptz not null default now(),
    constraint dokter_code_format check (code = upper(code))
);

create table public.jadwal_dokter (
    id uuid primary key default extensions.gen_random_uuid(),
    dokter_id uuid not null references public.dokter(id) on update cascade on delete restrict,
    schedule_date date not null,
    start_time time not null,
    end_time time not null,
    daily_quota integer not null check (daily_quota > 0 and daily_quota <= 500),
    active boolean not null default true,
    created_at timestamptz not null default now(),
    updated_at timestamptz not null default now(),
    constraint jadwal_time_valid check (end_time > start_time),
    constraint jadwal_unique unique (dokter_id, schedule_date, start_time)
);

create table public.users (
    id uuid primary key default extensions.gen_random_uuid(),
    username varchar(50) not null unique,
    full_name varchar(150) not null,
    role varchar(30) not null check (role in ('ADMIN_LOKET','DOKTER_POLI','APOTEKER','KASIR')),
    password_hash text not null,
    dokter_id uuid null references public.dokter(id) on update cascade on delete set null,
    active boolean not null default true,
    created_at timestamptz not null default now(),
    updated_at timestamptz not null default now(),
    constraint users_username_format check (username = lower(username)),
    constraint users_doctor_role check ((role = 'DOKTER_POLI' and dokter_id is not null) or role <> 'DOKTER_POLI')
);

create table public.pasien (
    id uuid primary key default extensions.gen_random_uuid(),
    medical_record_no varchar(30) not null unique,
    national_id varchar(16) not null unique,
    full_name varchar(150) not null,
    birth_date date not null,
    gender varchar(1) not null check (gender in ('L','P')),
    address text not null,
    phone varchar(30) null,
    email varchar(150) null,
    bpjs_card_no varchar(13) null unique,
    bpjs_status varchar(20) not null default 'BELUM_DIVERIFIKASI' check (bpjs_status in ('AKTIF','TIDAK_AKTIF','BELUM_DIVERIFIKASI')),
    created_at timestamptz not null default now(),
    updated_at timestamptz not null default now(),
    constraint pasien_nik_format check (national_id ~ '^[0-9]{16}$'),
    constraint pasien_bpjs_format check (bpjs_card_no is null or bpjs_card_no ~ '^[0-9]{13}$'),
    constraint pasien_bpjs_status_valid check (bpjs_status <> 'AKTIF' or bpjs_card_no is not null),
    constraint pasien_birth_valid check (birth_date <= current_date)
);

create table public.tindakan_medis (
    id uuid primary key default extensions.gen_random_uuid(),
    code varchar(20) not null unique,
    name varchar(150) not null,
    price numeric(14,2) not null default 0 check (price >= 0),
    active boolean not null default true,
    created_at timestamptz not null default now(),
    updated_at timestamptz not null default now(),
    constraint tindakan_code_format check (code = upper(code))
);

create table public.obat (
    id uuid primary key default extensions.gen_random_uuid(),
    code varchar(30) not null unique,
    name varchar(180) not null,
    unit varchar(40) not null,
    stock integer not null default 0 check (stock >= 0),
    minimum_stock integer not null default 0 check (minimum_stock >= 0),
    selling_price numeric(14,2) not null default 0 check (selling_price >= 0),
    active boolean not null default true,
    created_at timestamptz not null default now(),
    updated_at timestamptz not null default now(),
    constraint obat_code_format check (code = upper(code))
);

-- --------------------------------------------------------------------------
-- TRANSACTIONS
-- --------------------------------------------------------------------------
create table public.pendaftaran_antrean (
    id uuid primary key default extensions.gen_random_uuid(),
    registration_code varchar(40) not null unique,
    queue_number integer not null check (queue_number > 0),
    queue_label varchar(30) not null,
    pasien_id uuid not null references public.pasien(id) on update cascade on delete restrict,
    jadwal_dokter_id uuid not null references public.jadwal_dokter(id) on update cascade on delete restrict,
    poliklinik_id uuid not null references public.poliklinik(id) on update cascade on delete restrict,
    dokter_id uuid not null references public.dokter(id) on update cascade on delete restrict,
    service_date date not null,
    channel varchar(20) not null check (channel in ('LOKET','ONLINE','KIOSK')),
    payer_type varchar(10) not null check (payer_type in ('UMUM','BPJS')),
    bpjs_card_no varchar(13) null,
    bpjs_active boolean not null default false,
    arrival_status varchar(20) not null default 'BELUM_CHECKIN' check (arrival_status in ('BELUM_CHECKIN','HADIR','BATAL')),
    flow_status varchar(30) not null default 'MENUNGGU_LOKET' check (flow_status in ('MENUNGGU_LOKET','ANTREAN_POLI','SEDANG_DIPERIKSA','ANTREAN_APOTEK','MENUNGGU_KASIR','SELESAI','BATAL')),
    notes text null,
    registered_at timestamptz not null default now(),
    checkin_at timestamptz null,
    last_called_at timestamptz null,
    completed_at timestamptz null,
    created_by uuid null references public.users(id) on update cascade on delete set null,
    updated_at timestamptz not null default now(),
    constraint registration_bpjs_valid check (
        (payer_type = 'UMUM' and bpjs_card_no is null and bpjs_active = false)
        or (payer_type = 'BPJS' and bpjs_card_no ~ '^[0-9]{13}$')
    ),
    constraint registration_queue_unique unique (poliklinik_id, service_date, queue_number)
);

create unique index pendaftaran_active_patient_schedule_uq
    on public.pendaftaran_antrean(pasien_id, jadwal_dokter_id)
    where flow_status <> 'BATAL';
create index pendaftaran_status_idx on public.pendaftaran_antrean(service_date, flow_status, registered_at);
create index pendaftaran_code_idx on public.pendaftaran_antrean(registration_code);

create table public.rekam_medis (
    id uuid primary key default extensions.gen_random_uuid(),
    pendaftaran_id uuid not null unique references public.pendaftaran_antrean(id) on update cascade on delete cascade,
    pasien_id uuid not null references public.pasien(id) on update cascade on delete restrict,
    dokter_id uuid not null references public.dokter(id) on update cascade on delete restrict,
    main_complaint text not null,
    systolic integer null check (systolic is null or systolic between 40 and 300),
    diastolic integer null check (diastolic is null or diastolic between 20 and 200),
    temperature numeric(4,1) null check (temperature is null or temperature between 30 and 45),
    weight numeric(6,2) null check (weight is null or weight > 0),
    diagnosis text not null,
    actions_summary text null,
    clinical_notes text null,
    examined_at timestamptz not null default now(),
    created_by uuid null references public.users(id) on update cascade on delete set null,
    created_at timestamptz not null default now(),
    updated_at timestamptz not null default now()
);

create table public.rekam_medis_tindakan (
    id uuid primary key default extensions.gen_random_uuid(),
    rekam_medis_id uuid not null references public.rekam_medis(id) on update cascade on delete cascade,
    tindakan_medis_id uuid not null references public.tindakan_medis(id) on update cascade on delete restrict,
    quantity integer not null default 1 check (quantity > 0),
    unit_price numeric(14,2) not null check (unit_price >= 0),
    subtotal numeric(14,2) generated always as (quantity * unit_price) stored,
    created_at timestamptz not null default now(),
    constraint rekam_tindakan_unique unique (rekam_medis_id, tindakan_medis_id)
);

create table public.resep (
    id uuid primary key default extensions.gen_random_uuid(),
    pendaftaran_id uuid not null unique references public.pendaftaran_antrean(id) on update cascade on delete cascade,
    rekam_medis_id uuid not null unique references public.rekam_medis(id) on update cascade on delete cascade,
    status varchar(20) not null default 'MENUNGGU' check (status in ('DRAFT','MENUNGGU','DIPROSES','SELESAI','BATAL')),
    notes text null,
    prescribed_by uuid null references public.users(id) on update cascade on delete set null,
    prescribed_at timestamptz not null default now(),
    processed_by uuid null references public.users(id) on update cascade on delete set null,
    processed_at timestamptz null,
    updated_at timestamptz not null default now()
);

create table public.resep_detail (
    id uuid primary key default extensions.gen_random_uuid(),
    resep_id uuid not null references public.resep(id) on update cascade on delete cascade,
    obat_id uuid not null references public.obat(id) on update cascade on delete restrict,
    dosage varchar(100) not null,
    frequency varchar(100) not null,
    duration_days integer not null default 1 check (duration_days > 0 and duration_days <= 365),
    quantity integer not null check (quantity > 0),
    unit_price numeric(14,2) not null check (unit_price >= 0),
    subtotal numeric(14,2) generated always as (quantity * unit_price) stored,
    created_at timestamptz not null default now(),
    constraint resep_obat_unique unique (resep_id, obat_id)
);

create table public.pembayaran (
    id uuid primary key default extensions.gen_random_uuid(),
    pendaftaran_id uuid not null unique references public.pendaftaran_antrean(id) on update cascade on delete cascade,
    invoice_no varchar(40) not null unique,
    payer_type varchar(10) not null check (payer_type in ('UMUM','BPJS')),
    registration_fee numeric(14,2) not null default 0 check (registration_fee >= 0),
    consultation_fee numeric(14,2) not null default 0 check (consultation_fee >= 0),
    action_fee numeric(14,2) not null default 0 check (action_fee >= 0),
    medicine_fee numeric(14,2) not null default 0 check (medicine_fee >= 0),
    total_bill numeric(14,2) not null default 0 check (total_bill >= 0),
    bpjs_covered boolean not null default false,
    patient_amount numeric(14,2) not null default 0 check (patient_amount >= 0),
    payment_method varchar(20) null check (payment_method is null or payment_method in ('TUNAI','DEBIT','QRIS','TRANSFER','BPJS')),
    amount_paid numeric(14,2) not null default 0 check (amount_paid >= 0),
    change_amount numeric(14,2) not null default 0 check (change_amount >= 0),
    payment_status varchar(30) not null default 'BELUM_DIBAYAR' check (payment_status in ('BELUM_DIBAYAR','LUNAS','DITANGGUNG_BPJS','BATAL')),
    cashier_id uuid null references public.users(id) on update cascade on delete set null,
    paid_at timestamptz null,
    created_at timestamptz not null default now(),
    updated_at timestamptz not null default now()
);

create table public.status_history (
    id bigint generated always as identity primary key,
    pendaftaran_id uuid not null references public.pendaftaran_antrean(id) on update cascade on delete cascade,
    old_status varchar(30) null,
    new_status varchar(30) not null,
    note text null,
    changed_by uuid null references public.users(id) on update cascade on delete set null,
    changed_at timestamptz not null default now()
);

create table public.queue_calls (
    id bigint generated always as identity primary key,
    pendaftaran_id uuid not null references public.pendaftaran_antrean(id) on update cascade on delete cascade,
    unit_name varchar(20) not null check (unit_name in ('LOKET','POLI','APOTEK','KASIR')),
    queue_label varchar(30) not null,
    counter_name varchar(80) not null,
    call_message text not null,
    called_by uuid null references public.users(id) on update cascade on delete set null,
    called_at timestamptz not null default now()
);
create index queue_calls_latest_idx on public.queue_calls(called_at desc);

create table public.audit_log (
    id bigint generated always as identity primary key,
    user_id uuid null references public.users(id) on update cascade on delete set null,
    action_name varchar(80) not null,
    entity_name varchar(80) not null,
    entity_id text null,
    details jsonb null,
    created_at timestamptz not null default now()
);

-- Tabel internal, tidak diekspos langsung melalui Data API.
create table public.app_sessions (
    token_hash text primary key,
    user_id uuid not null references public.users(id) on update cascade on delete cascade,
    expires_at timestamptz not null,
    created_at timestamptz not null default now(),
    last_seen_at timestamptz not null default now()
);
create index app_sessions_expiry_idx on public.app_sessions(expires_at);

create table public.medical_record_sequences (
    sequence_year integer primary key,
    last_value integer not null default 0
);

create table public.queue_sequences (
    service_date date not null,
    poliklinik_id uuid not null references public.poliklinik(id) on update cascade on delete cascade,
    last_value integer not null default 0,
    primary key (service_date, poliklinik_id)
);

-- --------------------------------------------------------------------------
-- HELPERS, SESSION, TRIGGERS
-- --------------------------------------------------------------------------
create or replace function public.set_updated_at()
returns trigger
language plpgsql
as $$
begin
    new.updated_at := now();
    return new;
end;
$$;

create trigger trg_poliklinik_updated before update on public.poliklinik for each row execute function public.set_updated_at();
create trigger trg_dokter_updated before update on public.dokter for each row execute function public.set_updated_at();
create trigger trg_jadwal_updated before update on public.jadwal_dokter for each row execute function public.set_updated_at();
create trigger trg_users_updated before update on public.users for each row execute function public.set_updated_at();
create trigger trg_pasien_updated before update on public.pasien for each row execute function public.set_updated_at();
create trigger trg_tindakan_updated before update on public.tindakan_medis for each row execute function public.set_updated_at();
create trigger trg_obat_updated before update on public.obat for each row execute function public.set_updated_at();
create trigger trg_pendaftaran_updated before update on public.pendaftaran_antrean for each row execute function public.set_updated_at();
create trigger trg_rekam_updated before update on public.rekam_medis for each row execute function public.set_updated_at();
create trigger trg_resep_updated before update on public.resep for each row execute function public.set_updated_at();
create trigger trg_pembayaran_updated before update on public.pembayaran for each row execute function public.set_updated_at();

create or replace function public.request_session_token()
returns text
language sql
stable
as $$
    select nullif(
        (coalesce(nullif(current_setting('request.headers', true), ''), '{}')::jsonb ->> 'x-app-session'),
        ''
    );
$$;

create or replace function public.current_app_user_id()
returns uuid
language sql
stable
security definer
set search_path = public, extensions, pg_temp
as $$
    select s.user_id
    from public.app_sessions s
    join public.users u on u.id = s.user_id and u.active
    where s.token_hash = encode(extensions.digest(public.request_session_token(), 'sha256'), 'hex')
      and s.expires_at > now()
    limit 1;
$$;

create or replace function public.current_app_role()
returns text
language sql
stable
security definer
set search_path = public, extensions, pg_temp
as $$
    select u.role
    from public.users u
    where u.id = public.current_app_user_id()
    limit 1;
$$;

create or replace function public.current_app_doctor_id()
returns uuid
language sql
stable
security definer
set search_path = public, extensions, pg_temp
as $$
    select u.dokter_id
    from public.users u
    where u.id = public.current_app_user_id()
      and u.active
    limit 1;
$$;

create or replace function public.assert_signed_in()
returns uuid
language plpgsql
stable
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_user_id uuid;
begin
    v_user_id := public.current_app_user_id();
    if v_user_id is null then
        raise exception using errcode = 'P0001', message = 'Sesi tidak valid atau telah berakhir.';
    end if;
    return v_user_id;
end;
$$;

create or replace function public.assert_role(variadic p_roles text[])
returns uuid
language plpgsql
stable
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_user_id uuid;
    v_role text;
begin
    v_user_id := public.assert_signed_in();
    select role into v_role from public.users where id = v_user_id;
    if not (v_role = any(p_roles)) then
        raise exception using errcode = 'P0001', message = 'Peran pengguna tidak memiliki akses untuk tindakan ini.';
    end if;
    return v_user_id;
end;
$$;

create or replace function public.next_medical_record_no()
returns text
language plpgsql
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_year integer := extract(year from current_date)::integer;
    v_value integer;
begin
    insert into public.medical_record_sequences(sequence_year, last_value)
    values (v_year, 1)
    on conflict (sequence_year)
    do update set last_value = public.medical_record_sequences.last_value + 1
    returning last_value into v_value;
    return 'RM-' || v_year::text || '-' || lpad(v_value::text, 5, '0');
end;
$$;

create or replace function public.assign_medical_record_no()
returns trigger
language plpgsql
security definer
set search_path = public, extensions, pg_temp
as $$
begin
    if new.medical_record_no is null or btrim(new.medical_record_no) = '' then
        new.medical_record_no := public.next_medical_record_no();
    end if;
    return new;
end;
$$;

create trigger trg_pasien_medical_record_no
before insert on public.pasien
for each row execute function public.assign_medical_record_no();

create or replace function public.next_queue_number(p_service_date date, p_poliklinik_id uuid)
returns integer
language plpgsql
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_value integer;
begin
    insert into public.queue_sequences(service_date, poliklinik_id, last_value)
    values (p_service_date, p_poliklinik_id, 1)
    on conflict (service_date, poliklinik_id)
    do update set last_value = public.queue_sequences.last_value + 1
    returning last_value into v_value;
    return v_value;
end;
$$;

-- --------------------------------------------------------------------------
-- AUTH RPC
-- --------------------------------------------------------------------------
create or replace function public.login_app(p_username text, p_password text)
returns jsonb
language plpgsql
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_user public.users%rowtype;
    v_raw_token text;
begin
    if coalesce(length(trim(p_username)), 0) = 0 or coalesce(length(p_password), 0) = 0 then
        raise exception using errcode = 'P0001', message = 'Username dan password wajib diisi.';
    end if;

    select * into v_user
    from public.users
    where username = lower(trim(p_username)) and active
    limit 1;

    if not found or v_user.password_hash <> extensions.crypt(p_password, v_user.password_hash) then
        raise exception using errcode = 'P0001', message = 'Username atau password salah.';
    end if;

    delete from public.app_sessions where expires_at <= now();
    v_raw_token := encode(extensions.gen_random_bytes(32), 'hex');

    insert into public.app_sessions(token_hash, user_id, expires_at)
    values (encode(extensions.digest(v_raw_token, 'sha256'), 'hex'), v_user.id, now() + interval '12 hours');

    insert into public.audit_log(user_id, action_name, entity_name, entity_id)
    values (v_user.id, 'LOGIN', 'users', v_user.id::text);

    return jsonb_build_object(
        'session_token', v_raw_token,
        'user', jsonb_build_object(
            'id', v_user.id,
            'username', v_user.username,
            'full_name', v_user.full_name,
            'role', v_user.role,
            'dokter_id', v_user.dokter_id,
            'active', v_user.active
        )
    );
end;
$$;

create or replace function public.logout_app()
returns boolean
language plpgsql
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_token text := public.request_session_token();
    v_user_id uuid := public.current_app_user_id();
begin
    if v_token is not null then
        delete from public.app_sessions
        where token_hash = encode(extensions.digest(v_token, 'sha256'), 'hex');
    end if;
    if v_user_id is not null then
        insert into public.audit_log(user_id, action_name, entity_name, entity_id)
        values (v_user_id, 'LOGOUT', 'users', v_user_id::text);
    end if;
    return true;
end;
$$;

create or replace function public.get_current_user()
returns jsonb
language plpgsql
stable
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_user public.users%rowtype;
begin
    select * into v_user from public.users where id = public.assert_signed_in();
    return jsonb_build_object(
        'id', v_user.id,
        'username', v_user.username,
        'full_name', v_user.full_name,
        'role', v_user.role,
        'dokter_id', v_user.dokter_id,
        'active', v_user.active
    );
end;
$$;

-- --------------------------------------------------------------------------
-- BUSINESS RPC: BPJS, REGISTRATION, QUEUE
-- --------------------------------------------------------------------------
create or replace function public.validate_bpjs_card(p_card_no text)
returns jsonb
language plpgsql
stable
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_card text := regexp_replace(coalesce(p_card_no, ''), '[^0-9]', '', 'g');
    v_patient public.pasien%rowtype;
begin
    perform public.assert_signed_in();
    if v_card !~ '^[0-9]{13}$' then
        return jsonb_build_object('format_valid', false, 'active', false, 'message', 'Nomor kartu BPJS harus tepat 13 digit.', 'patient_name', null);
    end if;

    select * into v_patient from public.pasien where bpjs_card_no = v_card limit 1;
    if not found then
        return jsonb_build_object('format_valid', true, 'active', false, 'message', 'Nomor belum terdaftar pada master pasien. Verifikasi status melalui layanan BPJS lalu perbarui master pasien.', 'patient_name', null);
    end if;

    return jsonb_build_object(
        'format_valid', true,
        'active', v_patient.bpjs_status = 'AKTIF',
        'message', case when v_patient.bpjs_status = 'AKTIF' then 'Kepesertaan BPJS tercatat aktif.' else 'Kepesertaan BPJS tidak aktif atau belum diverifikasi.' end,
        'patient_name', v_patient.full_name
    );
end;
$$;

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

create or replace function public.update_registration_basic(
    p_registration_id uuid,
    p_channel text,
    p_payer_type text,
    p_bpjs_card_no text,
    p_notes text
)
returns boolean
language plpgsql
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_user_id uuid := public.assert_role('ADMIN_LOKET');
    v_card text;
    v_active boolean := false;
begin
    p_channel := upper(trim(p_channel));
    p_payer_type := upper(trim(p_payer_type));
    if p_channel not in ('LOKET','ONLINE','KIOSK') or p_payer_type not in ('UMUM','BPJS') then
        raise exception using errcode = 'P0001', message = 'Kanal atau penjamin tidak valid.';
    end if;
    if not exists(select 1 from public.pendaftaran_antrean where id = p_registration_id and flow_status = 'MENUNGGU_LOKET') then
        raise exception using errcode = 'P0001', message = 'Pendaftaran hanya dapat diubah saat masih menunggu loket.';
    end if;
    if p_payer_type = 'BPJS' then
        v_card := regexp_replace(coalesce(p_bpjs_card_no, ''), '[^0-9]', '', 'g');
        select exists(
            select 1
            from public.pendaftaran_antrean r
            join public.pasien ps on ps.id = r.pasien_id
            where r.id = p_registration_id
              and ps.bpjs_card_no = v_card
              and ps.bpjs_status = 'AKTIF'
        ) into v_active;
        if v_card !~ '^[0-9]{13}$' or not v_active then
            raise exception using errcode = 'P0001', message = 'Nomor BPJS tidak valid, belum aktif, atau tidak cocok dengan pasien.';
        end if;
    end if;
    update public.pendaftaran_antrean
    set channel = p_channel, payer_type = p_payer_type,
        bpjs_card_no = case when p_payer_type = 'BPJS' then v_card else null end,
        bpjs_active = case when p_payer_type = 'BPJS' then v_active else false end,
        notes = nullif(trim(coalesce(p_notes, '')), '')
    where id = p_registration_id;
    update public.pembayaran
    set payer_type = p_payer_type,
        bpjs_covered = p_payer_type = 'BPJS' and v_active,
        patient_amount = case when p_payer_type = 'BPJS' and v_active then 0 else total_bill end
    where pendaftaran_id = p_registration_id;
    insert into public.audit_log(user_id, action_name, entity_name, entity_id) values (v_user_id, 'UPDATE', 'pendaftaran_antrean', p_registration_id::text);
    return true;
end;
$$;

create or replace function public.check_in_registration(p_registration_code text)
returns jsonb
language plpgsql
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_user_id uuid := public.assert_role('ADMIN_LOKET');
    v_registration public.pendaftaran_antrean%rowtype;
    v_patient_name text;
begin
    select * into v_registration
    from public.pendaftaran_antrean
    where upper(registration_code) = upper(trim(p_registration_code))
    for update;
    if not found then raise exception using errcode = 'P0001', message = 'Kode tiket tidak ditemukan.'; end if;
    if v_registration.service_date <> current_date then raise exception using errcode = 'P0001', message = 'Tiket tidak berlaku untuk hari ini.'; end if;
    if v_registration.flow_status = 'BATAL' then raise exception using errcode = 'P0001', message = 'Pendaftaran sudah dibatalkan.'; end if;
    if v_registration.arrival_status = 'HADIR' then raise exception using errcode = 'P0001', message = 'Pasien sudah melakukan check-in.'; end if;
    if v_registration.flow_status <> 'MENUNGGU_LOKET' or v_registration.arrival_status <> 'BELUM_CHECKIN' then
        raise exception using errcode = 'P0001', message = 'Tiket tidak berada pada tahap check-in.';
    end if;

    update public.pendaftaran_antrean
    set arrival_status = 'HADIR', flow_status = 'ANTREAN_POLI', checkin_at = now()
    where id = v_registration.id;
    select full_name into v_patient_name from public.pasien where id = v_registration.pasien_id;
    insert into public.status_history(pendaftaran_id, old_status, new_status, note, changed_by)
    values (v_registration.id, v_registration.flow_status, 'ANTREAN_POLI', 'Check-in mandiri/loket berhasil', v_user_id);
    return jsonb_build_object('id', v_registration.id, 'queue_label', v_registration.queue_label, 'patient_name', v_patient_name, 'status', 'ANTREAN_POLI');
end;
$$;

create or replace function public.call_queue(p_registration_id uuid, p_unit text, p_counter_name text)
returns jsonb
language plpgsql
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_user_id uuid := public.assert_signed_in();
    v_row record;
    v_message text;
    v_call_id bigint;
begin
    p_unit := upper(trim(p_unit));
    if p_unit not in ('LOKET','POLI','APOTEK','KASIR') then raise exception using errcode = 'P0001', message = 'Unit panggilan tidak valid.'; end if;
    if (p_unit = 'LOKET' and public.current_app_role() <> 'ADMIN_LOKET')
       or (p_unit = 'POLI' and public.current_app_role() not in ('ADMIN_LOKET','DOKTER_POLI'))
       or (p_unit = 'APOTEK' and public.current_app_role() not in ('ADMIN_LOKET','APOTEKER'))
       or (p_unit = 'KASIR' and public.current_app_role() not in ('ADMIN_LOKET','KASIR')) then
        raise exception using errcode = 'P0001', message = 'Peran pengguna tidak sesuai dengan unit panggilan.';
    end if;
    if length(trim(coalesce(p_counter_name, ''))) = 0 then raise exception using errcode = 'P0001', message = 'Nama loket/ruang wajib diisi.'; end if;

    select r.*, ps.full_name as patient_name, p.name as clinic_name
    into v_row
    from public.pendaftaran_antrean r
    join public.pasien ps on ps.id = r.pasien_id
    join public.poliklinik p on p.id = r.poliklinik_id
    where r.id = p_registration_id
    for update of r;
    if not found then raise exception using errcode = 'P0001', message = 'Antrean tidak ditemukan.'; end if;

    if (p_unit = 'LOKET' and v_row.flow_status <> 'MENUNGGU_LOKET')
       or (p_unit = 'POLI' and v_row.flow_status <> 'ANTREAN_POLI')
       or (p_unit = 'APOTEK' and v_row.flow_status <> 'ANTREAN_APOTEK')
       or (p_unit = 'KASIR' and v_row.flow_status <> 'MENUNGGU_KASIR') then
        raise exception using errcode = 'P0001', message = 'Status pasien tidak sesuai dengan unit panggilan.';
    end if;
    if p_unit = 'POLI'
       and public.current_app_role() = 'DOKTER_POLI'
       and public.current_app_doctor_id() is distinct from v_row.dokter_id then
        raise exception using errcode = 'P0001', message = 'Dokter hanya dapat memanggil pasien pada jadwalnya sendiri.';
    end if;

    v_message := 'Nomor antrean ' || v_row.queue_label || ', atas nama ' || v_row.patient_name || ', silakan menuju ' || trim(p_counter_name) || '.';
    insert into public.queue_calls(pendaftaran_id, unit_name, queue_label, counter_name, call_message, called_by)
    values (v_row.id, p_unit, v_row.queue_label, trim(p_counter_name), v_message, v_user_id)
    returning id into v_call_id;
    update public.pendaftaran_antrean set last_called_at = now() where id = v_row.id;
    return jsonb_build_object('call_id', v_call_id, 'registration_id', v_row.id, 'unit_name', p_unit, 'queue_label', v_row.queue_label,
                              'patient_name', v_row.patient_name, 'clinic_name', v_row.clinic_name, 'counter_name', trim(p_counter_name),
                              'call_message', v_message, 'called_at', now());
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

-- --------------------------------------------------------------------------
-- BUSINESS RPC: MEDICAL RECORD, PHARMACY, BILLING
-- --------------------------------------------------------------------------
create or replace function public.start_examination(p_registration_id uuid)
returns boolean
language plpgsql
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_user_id uuid := public.assert_role('DOKTER_POLI','ADMIN_LOKET');
    v_old text;
    v_registration_doctor_id uuid;
begin
    select flow_status, dokter_id into v_old, v_registration_doctor_id
    from public.pendaftaran_antrean
    where id = p_registration_id
    for update;
    if not found or v_old <> 'ANTREAN_POLI' then raise exception using errcode = 'P0001', message = 'Pasien tidak berada pada antrean poli.'; end if;
    if public.current_app_role() = 'DOKTER_POLI' and public.current_app_doctor_id() is distinct from v_registration_doctor_id then
        raise exception using errcode = 'P0001', message = 'Dokter hanya dapat memproses antrean pada jadwalnya sendiri.';
    end if;
    update public.pendaftaran_antrean set flow_status = 'SEDANG_DIPERIKSA' where id = p_registration_id;
    insert into public.status_history(pendaftaran_id, old_status, new_status, note, changed_by)
    values (p_registration_id, v_old, 'SEDANG_DIPERIKSA', 'Pemeriksaan dimulai', v_user_id);
    return true;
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

create or replace function public.cancel_registration(p_registration_id uuid, p_reason text)
returns boolean
language plpgsql
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_user_id uuid := public.assert_role('ADMIN_LOKET');
    v_status text;
begin
    if length(trim(coalesce(p_reason,''))) < 3 then raise exception using errcode = 'P0001', message = 'Alasan pembatalan wajib diisi.'; end if;
    select flow_status into v_status from public.pendaftaran_antrean where id = p_registration_id for update;
    if not found or v_status not in ('MENUNGGU_LOKET','ANTREAN_POLI') then raise exception using errcode = 'P0001', message = 'Pendaftaran pada tahap ini tidak dapat dibatalkan.'; end if;
    update public.pendaftaran_antrean set flow_status = 'BATAL', arrival_status = 'BATAL', notes = concat_ws(E'\n', notes, 'Batal: ' || trim(p_reason)) where id = p_registration_id;
    update public.pembayaran set payment_status = 'BATAL' where pendaftaran_id = p_registration_id;
    insert into public.status_history(pendaftaran_id, old_status, new_status, note, changed_by)
    values (p_registration_id, v_status, 'BATAL', trim(p_reason), v_user_id);
    insert into public.audit_log(user_id, action_name, entity_name, entity_id, details)
    values (v_user_id, 'CANCEL', 'pendaftaran_antrean', p_registration_id::text, jsonb_build_object('reason', trim(p_reason)));
    return true;
end;
$$;

create or replace function public.delete_registration(p_registration_id uuid)
returns boolean
language plpgsql
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_user_id uuid := public.assert_role('ADMIN_LOKET');
    v_status text;
begin
    select flow_status into v_status from public.pendaftaran_antrean where id = p_registration_id for update;
    if not found then return true; end if;
    if v_status <> 'MENUNGGU_LOKET' then raise exception using errcode = 'P0001', message = 'Hanya pendaftaran yang belum check-in yang dapat dihapus permanen.'; end if;
    if exists(select 1 from public.rekam_medis where pendaftaran_id = p_registration_id) then raise exception using errcode = 'P0001', message = 'Transaksi sudah mempunyai rekam medis dan tidak boleh dihapus.'; end if;
    delete from public.pendaftaran_antrean where id = p_registration_id;
    insert into public.audit_log(user_id, action_name, entity_name, entity_id) values (v_user_id, 'DELETE', 'pendaftaran_antrean', p_registration_id::text);
    return true;
end;
$$;

-- --------------------------------------------------------------------------
-- DASHBOARD AND ADMIN RPC
-- --------------------------------------------------------------------------
create or replace function public.dashboard_summary(p_date date, p_poliklinik_id uuid default null)
returns jsonb
language plpgsql
stable
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_total integer;
    v_active integer;
    v_quota integer;
    v_booked integer;
    v_revenue numeric(14,2);
    v_bpjs numeric(14,2);
begin
    perform public.assert_signed_in();
    select count(*) into v_total from public.pendaftaran_antrean
    where service_date = p_date and flow_status <> 'BATAL' and (p_poliklinik_id is null or poliklinik_id = p_poliklinik_id);
    select count(*) into v_active from public.pendaftaran_antrean
    where service_date = p_date and flow_status not in ('SELESAI','BATAL') and (p_poliklinik_id is null or poliklinik_id = p_poliklinik_id);
    select coalesce(sum(s.daily_quota),0) into v_quota
    from public.jadwal_dokter s join public.dokter d on d.id = s.dokter_id
    where s.schedule_date = p_date and s.active and (p_poliklinik_id is null or d.poliklinik_id = p_poliklinik_id);
    select count(*) into v_booked from public.pendaftaran_antrean
    where service_date = p_date and flow_status <> 'BATAL' and (p_poliklinik_id is null or poliklinik_id = p_poliklinik_id);
    select coalesce(sum(patient_amount),0), coalesce(sum(case when bpjs_covered then total_bill else 0 end),0)
    into v_revenue, v_bpjs
    from public.pembayaran pay
    join public.pendaftaran_antrean r on r.id = pay.pendaftaran_id
    where r.service_date = p_date and pay.payment_status in ('LUNAS','DITANGGUNG_BPJS')
      and (p_poliklinik_id is null or r.poliklinik_id = p_poliklinik_id);
    return jsonb_build_object(
        'total_patients', v_total,
        'remaining_quota', greatest(v_quota - v_booked, 0),
        'active_queues', v_active,
        'cash_revenue', v_revenue,
        'bpjs_claims', v_bpjs,
        'combined_value', v_revenue + v_bpjs
    );
end;
$$;

create or replace function public.admin_save_user(
    p_id uuid,
    p_username text,
    p_full_name text,
    p_role text,
    p_password text,
    p_dokter_id uuid,
    p_active boolean
)
returns uuid
language plpgsql
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_admin uuid := public.assert_role('ADMIN_LOKET');
    v_id uuid;
begin
    p_username := lower(trim(p_username));
    p_role := upper(trim(p_role));
    if p_username !~ '^[a-z0-9._-]{3,50}$' then raise exception using errcode = 'P0001', message = 'Username minimal 3 karakter dan hanya boleh berisi huruf kecil, angka, titik, garis bawah, atau tanda minus.'; end if;
    if length(trim(coalesce(p_full_name,''))) < 3 then raise exception using errcode = 'P0001', message = 'Nama pengguna wajib diisi.'; end if;
    if p_role not in ('ADMIN_LOKET','DOKTER_POLI','APOTEKER','KASIR') then raise exception using errcode = 'P0001', message = 'Peran pengguna tidak valid.'; end if;
    if p_role = 'DOKTER_POLI' and p_dokter_id is null then raise exception using errcode = 'P0001', message = 'Akun dokter wajib ditautkan ke master dokter.'; end if;
    if p_id = v_admin and (p_role <> 'ADMIN_LOKET' or not coalesce(p_active, true)) then
        raise exception using errcode = 'P0001', message = 'Akun administrator yang sedang digunakan tidak dapat dinonaktifkan atau diubah perannya.';
    end if;
    if p_id is not null
       and exists(select 1 from public.users where id = p_id and role = 'ADMIN_LOKET' and active)
       and (p_role <> 'ADMIN_LOKET' or not coalesce(p_active, true))
       and not exists(select 1 from public.users where id <> p_id and role = 'ADMIN_LOKET' and active) then
        raise exception using errcode = 'P0001', message = 'Minimal satu administrator aktif harus tetap tersedia.';
    end if;

    if p_id is null then
        if length(coalesce(p_password,'')) < 8 then raise exception using errcode = 'P0001', message = 'Password minimal 8 karakter.'; end if;
        insert into public.users(username, full_name, role, password_hash, dokter_id, active)
        values (p_username, trim(p_full_name), p_role, extensions.crypt(p_password, extensions.gen_salt('bf')),
                case when p_role = 'DOKTER_POLI' then p_dokter_id else null end, coalesce(p_active,true))
        returning id into v_id;
    else
        update public.users set
            username = p_username,
            full_name = trim(p_full_name),
            role = p_role,
            password_hash = case when length(coalesce(p_password,'')) >= 8 then extensions.crypt(p_password, extensions.gen_salt('bf')) else password_hash end,
            dokter_id = case when p_role = 'DOKTER_POLI' then p_dokter_id else null end,
            active = coalesce(p_active,true)
        where id = p_id returning id into v_id;
        if v_id is null then raise exception using errcode = 'P0001', message = 'Pengguna tidak ditemukan.'; end if;
    end if;
    insert into public.audit_log(user_id, action_name, entity_name, entity_id) values (v_admin, case when p_id is null then 'CREATE' else 'UPDATE' end, 'users', v_id::text);
    return v_id;
end;
$$;

create or replace function public.admin_delete_user(p_id uuid)
returns boolean
language plpgsql
security definer
set search_path = public, extensions, pg_temp
as $$
declare
    v_admin uuid := public.assert_role('ADMIN_LOKET');
begin
    if p_id = v_admin then raise exception using errcode = 'P0001', message = 'Akun yang sedang digunakan tidak dapat dihapus.'; end if;
    if exists(select 1 from public.users where id = p_id and role = 'ADMIN_LOKET' and active)
       and not exists(select 1 from public.users where id <> p_id and role = 'ADMIN_LOKET' and active) then
        raise exception using errcode = 'P0001', message = 'Administrator aktif terakhir tidak dapat dihapus.';
    end if;
    delete from public.users where id = p_id;
    insert into public.audit_log(user_id, action_name, entity_name, entity_id) values (v_admin, 'DELETE', 'users', p_id::text);
    return true;
end;
$$;

-- --------------------------------------------------------------------------
-- VIEWS FOR UI
-- --------------------------------------------------------------------------
create view public.v_users_safe as
select id, username, full_name, role, dokter_id, active, created_at, updated_at
from public.users
where public.current_app_role() = 'ADMIN_LOKET';

create view public.v_doctor_master with (security_invoker = true) as
select d.id, d.code, d.full_name, d.sip_number, d.specialization, d.poliklinik_id,
       p.code as clinic_code, p.name as clinic_name, d.consultation_fee_override, d.active,
       d.created_at, d.updated_at
from public.dokter d join public.poliklinik p on p.id = d.poliklinik_id;

create view public.v_schedule_master with (security_invoker = true) as
select s.id, s.dokter_id, d.full_name as doctor_name, d.poliklinik_id, p.name as clinic_name,
       s.schedule_date, s.start_time, s.end_time, s.daily_quota,
       count(r.id) filter (where r.flow_status <> 'BATAL')::integer as booked_count,
       greatest(s.daily_quota - count(r.id) filter (where r.flow_status <> 'BATAL')::integer, 0) as remaining_quota,
       s.active, s.created_at, s.updated_at
from public.jadwal_dokter s
join public.dokter d on d.id = s.dokter_id
join public.poliklinik p on p.id = d.poliklinik_id
left join public.pendaftaran_antrean r on r.jadwal_dokter_id = s.id
group by s.id, d.full_name, d.poliklinik_id, p.name;

create view public.v_registration_queue with (security_invoker = true) as
select r.id, r.registration_code, r.queue_number, r.queue_label, r.service_date, r.channel, r.payer_type,
       r.bpjs_card_no, r.bpjs_active, r.arrival_status, r.flow_status, r.notes, r.registered_at,
       r.checkin_at, r.last_called_at, r.completed_at,
       ps.id as patient_id, ps.medical_record_no, ps.national_id, ps.full_name as patient_name,
       ps.birth_date, ps.gender, ps.phone, ps.address,
       p.id as clinic_id, p.code as clinic_code, p.name as clinic_name,
       d.id as doctor_id, d.full_name as doctor_name,
       s.id as schedule_id, s.start_time, s.end_time
from public.pendaftaran_antrean r
join public.pasien ps on ps.id = r.pasien_id
join public.poliklinik p on p.id = r.poliklinik_id
join public.dokter d on d.id = r.dokter_id
join public.jadwal_dokter s on s.id = r.jadwal_dokter_id;

create view public.v_prescription_queue with (security_invoker = true) as
select r.id as registration_id, r.registration_code, r.queue_label, r.service_date, r.flow_status,
       ps.id as patient_id, ps.medical_record_no, ps.full_name as patient_name,
       p.name as clinic_name, d.full_name as doctor_name,
       rx.id as prescription_id, rx.status as prescription_status, rx.notes, rx.prescribed_at,
       coalesce(sum(rd.subtotal),0)::numeric(14,2) as medicine_total,
       count(rd.id)::integer as item_count
from public.pendaftaran_antrean r
join public.pasien ps on ps.id = r.pasien_id
join public.poliklinik p on p.id = r.poliklinik_id
join public.dokter d on d.id = r.dokter_id
join public.resep rx on rx.pendaftaran_id = r.id
left join public.resep_detail rd on rd.resep_id = rx.id
group by r.id, ps.id, p.name, d.full_name, rx.id;

create view public.v_payment_queue with (security_invoker = true) as
select r.id as registration_id, r.registration_code, r.queue_label, r.service_date, r.flow_status,
       ps.medical_record_no, ps.full_name as patient_name, p.name as clinic_name, d.full_name as doctor_name,
       pay.id as payment_id, pay.invoice_no, pay.payer_type, pay.registration_fee, pay.consultation_fee,
       pay.action_fee, pay.medicine_fee, pay.total_bill, pay.bpjs_covered, pay.patient_amount,
       pay.payment_method, pay.amount_paid, pay.change_amount, pay.payment_status, pay.paid_at
from public.pendaftaran_antrean r
join public.pasien ps on ps.id = r.pasien_id
join public.poliklinik p on p.id = r.poliklinik_id
join public.dokter d on d.id = r.dokter_id
join public.pembayaran pay on pay.pendaftaran_id = r.id;

create view public.v_medical_action_detail with (security_invoker = true) as
select rm.pendaftaran_id as registration_id, rt.id, rt.rekam_medis_id, rt.tindakan_medis_id as action_id,
       tm.code, tm.name, rt.quantity, rt.unit_price, rt.subtotal
from public.rekam_medis_tindakan rt
join public.rekam_medis rm on rm.id = rt.rekam_medis_id
join public.tindakan_medis tm on tm.id = rt.tindakan_medis_id;

create view public.v_prescription_detail with (security_invoker = true) as
select rx.pendaftaran_id as registration_id, rd.id, rd.resep_id as prescription_id, rd.obat_id as medicine_id,
       o.code, o.name, o.unit, o.stock, rd.dosage, rd.frequency, rd.duration_days,
       rd.quantity, rd.unit_price, rd.subtotal
from public.resep_detail rd
join public.resep rx on rx.id = rd.resep_id
join public.obat o on o.id = rd.obat_id;

create view public.v_medical_history with (security_invoker = true) as
select rm.id, rm.pasien_id, rm.pendaftaran_id, r.service_date, r.registration_code,
       p.name as clinic_name, d.full_name as doctor_name, rm.main_complaint,
       rm.systolic, rm.diastolic, rm.temperature, rm.weight, rm.diagnosis,
       rm.actions_summary, rm.clinical_notes, rm.examined_at
from public.rekam_medis rm
join public.pendaftaran_antrean r on r.id = rm.pendaftaran_id
join public.poliklinik p on p.id = r.poliklinik_id
join public.dokter d on d.id = rm.dokter_id;

create view public.v_queue_display with (security_invoker = true) as
select qc.id as call_id, qc.unit_name, qc.queue_label, qc.counter_name, qc.call_message, qc.called_at,
       r.id as registration_id, r.service_date, r.flow_status,
       ps.full_name as patient_name, p.name as clinic_name
from public.queue_calls qc
join public.pendaftaran_antrean r on r.id = qc.pendaftaran_id
join public.pasien ps on ps.id = r.pasien_id
join public.poliklinik p on p.id = r.poliklinik_id;

create view public.v_payment_report with (security_invoker = true) as
select pay.id, pay.invoice_no, r.registration_code, r.service_date, r.completed_at,
       ps.medical_record_no, ps.full_name as patient_name, p.id as clinic_id, p.name as clinic_name, d.full_name as doctor_name,
       pay.payer_type, pay.registration_fee, pay.consultation_fee, pay.action_fee, pay.medicine_fee,
       pay.total_bill, pay.bpjs_covered, pay.patient_amount, pay.payment_method,
       pay.amount_paid, pay.change_amount, pay.payment_status, pay.paid_at
from public.pembayaran pay
join public.pendaftaran_antrean r on r.id = pay.pendaftaran_id
join public.pasien ps on ps.id = r.pasien_id
join public.poliklinik p on p.id = r.poliklinik_id
join public.dokter d on d.id = r.dokter_id;

-- --------------------------------------------------------------------------
-- RLS AND PRIVILEGES
-- --------------------------------------------------------------------------
alter table public.poliklinik enable row level security;
alter table public.dokter enable row level security;
alter table public.jadwal_dokter enable row level security;
alter table public.users enable row level security;
alter table public.pasien enable row level security;
alter table public.tindakan_medis enable row level security;
alter table public.obat enable row level security;
alter table public.pendaftaran_antrean enable row level security;
alter table public.rekam_medis enable row level security;
alter table public.rekam_medis_tindakan enable row level security;
alter table public.resep enable row level security;
alter table public.resep_detail enable row level security;
alter table public.pembayaran enable row level security;
alter table public.status_history enable row level security;
alter table public.queue_calls enable row level security;
alter table public.audit_log enable row level security;
alter table public.app_sessions enable row level security;
alter table public.medical_record_sequences enable row level security;
alter table public.queue_sequences enable row level security;

-- Read policies. Password hashes and session tokens are intentionally not exposed.
create policy read_poliklinik on public.poliklinik for select to anon using (public.current_app_user_id() is not null);
create policy read_dokter on public.dokter for select to anon using (public.current_app_user_id() is not null);
create policy read_jadwal on public.jadwal_dokter for select to anon using (public.current_app_user_id() is not null);
create policy read_pasien on public.pasien for select to anon using (public.current_app_user_id() is not null);
create policy read_tindakan on public.tindakan_medis for select to anon using (public.current_app_user_id() is not null);
create policy read_obat on public.obat for select to anon using (public.current_app_user_id() is not null);
create policy read_pendaftaran on public.pendaftaran_antrean for select to anon using (public.current_app_user_id() is not null);
create policy read_rekam on public.rekam_medis for select to anon using (public.current_app_role() in ('ADMIN_LOKET','DOKTER_POLI'));
create policy read_rekam_tindakan on public.rekam_medis_tindakan for select to anon using (public.current_app_role() in ('ADMIN_LOKET','DOKTER_POLI'));
create policy read_resep on public.resep for select to anon using (public.current_app_user_id() is not null);
create policy read_resep_detail on public.resep_detail for select to anon using (public.current_app_user_id() is not null);
create policy read_pembayaran on public.pembayaran for select to anon using (public.current_app_user_id() is not null);
create policy read_status_history on public.status_history for select to anon using (public.current_app_user_id() is not null);
create policy read_queue_calls on public.queue_calls for select to anon using (public.current_app_user_id() is not null);
create policy read_audit on public.audit_log for select to anon using (public.current_app_role() = 'ADMIN_LOKET');

-- Admin CRUD master data.
create policy admin_poliklinik_insert on public.poliklinik for insert to anon with check (public.current_app_role() = 'ADMIN_LOKET');
create policy admin_poliklinik_update on public.poliklinik for update to anon using (public.current_app_role() = 'ADMIN_LOKET') with check (public.current_app_role() = 'ADMIN_LOKET');
create policy admin_poliklinik_delete on public.poliklinik for delete to anon using (public.current_app_role() = 'ADMIN_LOKET');
create policy admin_dokter_insert on public.dokter for insert to anon with check (public.current_app_role() = 'ADMIN_LOKET');
create policy admin_dokter_update on public.dokter for update to anon using (public.current_app_role() = 'ADMIN_LOKET') with check (public.current_app_role() = 'ADMIN_LOKET');
create policy admin_dokter_delete on public.dokter for delete to anon using (public.current_app_role() = 'ADMIN_LOKET');
create policy admin_jadwal_insert on public.jadwal_dokter for insert to anon with check (public.current_app_role() = 'ADMIN_LOKET');
create policy admin_jadwal_update on public.jadwal_dokter for update to anon using (public.current_app_role() = 'ADMIN_LOKET') with check (public.current_app_role() = 'ADMIN_LOKET');
create policy admin_jadwal_delete on public.jadwal_dokter for delete to anon using (public.current_app_role() = 'ADMIN_LOKET');
create policy admin_tindakan_insert on public.tindakan_medis for insert to anon with check (public.current_app_role() = 'ADMIN_LOKET');
create policy admin_tindakan_update on public.tindakan_medis for update to anon using (public.current_app_role() = 'ADMIN_LOKET') with check (public.current_app_role() = 'ADMIN_LOKET');
create policy admin_tindakan_delete on public.tindakan_medis for delete to anon using (public.current_app_role() = 'ADMIN_LOKET');
create policy admin_obat_insert on public.obat for insert to anon with check (public.current_app_role() = 'ADMIN_LOKET');
create policy admin_obat_update on public.obat for update to anon using (public.current_app_role() in ('ADMIN_LOKET','APOTEKER')) with check (public.current_app_role() in ('ADMIN_LOKET','APOTEKER'));
create policy admin_obat_delete on public.obat for delete to anon using (public.current_app_role() = 'ADMIN_LOKET');
create policy pasien_insert on public.pasien for insert to anon with check (public.current_app_role() = 'ADMIN_LOKET');
create policy pasien_update on public.pasien for update to anon using (public.current_app_role() in ('ADMIN_LOKET','DOKTER_POLI')) with check (public.current_app_role() in ('ADMIN_LOKET','DOKTER_POLI'));
create policy pasien_delete on public.pasien for delete to anon using (public.current_app_role() = 'ADMIN_LOKET');

revoke all on all tables in schema public from public;
revoke all on all sequences in schema public from public;
revoke execute on all functions in schema public from public;
revoke all on all tables in schema public from anon;
revoke all on all sequences in schema public from anon;
revoke execute on all functions in schema public from anon;

grant usage on schema public to anon;
grant select, insert, update, delete on public.poliklinik, public.dokter, public.jadwal_dokter, public.pasien, public.tindakan_medis, public.obat to anon;
grant select on public.pendaftaran_antrean, public.rekam_medis, public.rekam_medis_tindakan, public.resep, public.resep_detail,
    public.pembayaran, public.status_history, public.queue_calls, public.audit_log to anon;
grant select on public.v_users_safe, public.v_doctor_master, public.v_schedule_master, public.v_registration_queue,
    public.v_prescription_queue, public.v_prescription_detail, public.v_medical_action_detail, public.v_payment_queue, public.v_medical_history, public.v_queue_display, public.v_payment_report to anon;

grant execute on function public.current_app_user_id() to anon;
grant execute on function public.current_app_role() to anon;
grant execute on function public.current_app_doctor_id() to anon;
grant execute on function public.login_app(text,text) to anon;
grant execute on function public.logout_app() to anon;
grant execute on function public.get_current_user() to anon;
grant execute on function public.validate_bpjs_card(text) to anon;
grant execute on function public.register_patient_and_queue(jsonb,uuid,text,text,text,text) to anon;
grant execute on function public.update_registration_basic(uuid,text,text,text,text) to anon;
grant execute on function public.check_in_registration(text) to anon;
grant execute on function public.call_queue(uuid,text,text) to anon;
grant execute on function public.call_next_queue(text,uuid,text) to anon;
grant execute on function public.start_examination(uuid) to anon;
grant execute on function public.refresh_invoice(uuid) to anon;
grant execute on function public.save_medical_record(uuid,text,integer,integer,numeric,numeric,text,text,text,jsonb,jsonb,text) to anon;
grant execute on function public.process_prescription(uuid) to anon;
grant execute on function public.finalize_payment(uuid,text,numeric) to anon;
grant execute on function public.cancel_registration(uuid,text) to anon;
grant execute on function public.delete_registration(uuid) to anon;
grant execute on function public.dashboard_summary(date,uuid) to anon;
grant execute on function public.admin_save_user(uuid,text,text,text,text,uuid,boolean) to anon;
grant execute on function public.admin_delete_user(uuid) to anon;

-- --------------------------------------------------------------------------
-- SEED DATA
-- Tidak ada password, token, atau data pasien sungguhan di source code.
-- --------------------------------------------------------------------------
insert into public.poliklinik(id, code, name, queue_prefix, registration_fee, consultation_fee, active) values
('10000000-0000-0000-0000-000000000001','POLI-UMUM','Poli Umum','U',25000,75000,true),
('10000000-0000-0000-0000-000000000002','POLI-ANAK','Poli Anak','A',25000,90000,true),
('10000000-0000-0000-0000-000000000003','POLI-GIGI','Poli Gigi','G',25000,100000,true);

insert into public.dokter(id, poliklinik_id, code, full_name, sip_number, specialization, consultation_fee_override, active) values
('20000000-0000-0000-0000-000000000001','10000000-0000-0000-0000-000000000001','DR-UM-01','dr. Andi Pratama','SIP-UM-001','Dokter Umum',null,true),
('20000000-0000-0000-0000-000000000002','10000000-0000-0000-0000-000000000002','DR-AN-01','dr. Maya Lestari, Sp.A','SIP-AN-001','Spesialis Anak',120000,true),
('20000000-0000-0000-0000-000000000003','10000000-0000-0000-0000-000000000003','DR-GI-01','drg. Rina Wibowo','SIP-GI-001','Dokter Gigi',110000,true);

insert into public.tindakan_medis(id, code, name, price, active) values
('50000000-0000-0000-0000-000000000001','TIN-NEB','Nebulisasi',85000,true),
('50000000-0000-0000-0000-000000000002','TIN-LUKA','Perawatan Luka Ringan',60000,true),
('50000000-0000-0000-0000-000000000003','TIN-EKG','Pemeriksaan EKG',150000,true),
('50000000-0000-0000-0000-000000000004','TIN-GDS','Pemeriksaan Gula Darah Sewaktu',45000,true);

insert into public.obat(id, code, name, unit, stock, minimum_stock, selling_price, active) values
('60000000-0000-0000-0000-000000000001','OBT-PCT500','Paracetamol 500 mg','Tablet',500,100,1500,true),
('60000000-0000-0000-0000-000000000002','OBT-AMX500','Amoxicillin 500 mg','Kapsul',300,75,2500,true),
('60000000-0000-0000-0000-000000000003','OBT-CTM4','CTM 4 mg','Tablet',250,50,1000,true),
('60000000-0000-0000-0000-000000000004','OBT-ORS','Oralit','Sachet',200,40,3000,true),
('60000000-0000-0000-0000-000000000005','OBT-SALB','Salbutamol 2 mg','Tablet',150,30,2200,true);

-- Jadwal demo hari ini sampai 6 hari ke depan untuk seluruh dokter.
insert into public.jadwal_dokter(dokter_id, schedule_date, start_time, end_time, daily_quota, active)
select d.id, gs::date,
       case when d.code = 'DR-AN-01' then time '10:00' else time '08:00' end,
       case when d.code = 'DR-AN-01' then time '14:00' else time '12:00' end,
       case when d.code = 'DR-GI-01' then 15 else 25 end,
       true
from public.dokter d
cross join generate_series(current_date, current_date + 6, interval '1 day') gs;

commit;

-- Minta PostgREST memuat ulang cache schema setelah fungsi/view baru tersedia.
notify pgrst, 'reload schema';

-- Hasil query terakhir berisi password acak satu kali untuk empat akun awal.
-- Salin ke password manager tim; jangan masukkan hasilnya ke Git atau tiket publik.
with initial_credentials(username, full_name, role, dokter_id, initial_password) as materialized (
    values
    ('admin', 'Administrator / Loket', 'ADMIN_LOKET', null::uuid, encode(extensions.gen_random_bytes(24), 'hex')),
    ('dokter', 'Dokter Contoh', 'DOKTER_POLI', '20000000-0000-0000-0000-000000000001'::uuid, encode(extensions.gen_random_bytes(24), 'hex')),
    ('apoteker', 'Apoteker', 'APOTEKER', null::uuid, encode(extensions.gen_random_bytes(24), 'hex')),
    ('kasir', 'Kasir', 'KASIR', null::uuid, encode(extensions.gen_random_bytes(24), 'hex'))
), created_users as (
    insert into public.users(username, full_name, role, password_hash, dokter_id, active)
    select username, full_name, role, extensions.crypt(initial_password, extensions.gen_salt('bf')), dokter_id, true
    from initial_credentials
    returning username
)
select c.username, c.initial_password
from initial_credentials c
join created_users u using (username)
order by c.username;
