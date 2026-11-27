-- ONLY for Run.ps1's isolated local cluster; no real patient data or credentials.
\set ON_ERROR_STOP on
begin;
do $$
declare
    password text := encode(extensions.gen_random_bytes(24), 'hex');
    account record;
    auth jsonb;
begin
    update public.users set password_hash = extensions.crypt(password, extensions.gen_salt('bf'));
    for account in select username from public.users loop
        auth := public.login_app(account.username, password);
        perform set_config('test.token_' || account.username, auth->>'session_token', true);
    end loop;
    begin
        perform public.login_app('admin', 'WRONG-PASSWORD');
        raise exception 'TEST: incorrect password was accepted';
    exception when sqlstate 'P0001' then
        if sqlerrm like 'TEST:%' then raise; end if;
    end;
    raise notice 'PASS four role logins and invalid-password rejection';
end $$;

-- Run the workflows with the same database role used by the publishable key.
set local role anon;
do $$
declare
    schedule uuid;
    ticket jsonb;
    result jsonb;
    invoice jsonb;
    registration uuid;
    initial_stock integer;
    rx jsonb;
    payer text;
    n integer;
begin
    perform set_config('request.headers', jsonb_build_object('x-app-session', current_setting('test.token_admin'))::text, true);
    select id into strict schedule from public.jadwal_dokter
      where dokter_id = '20000000-0000-0000-0000-000000000001' and schedule_date = current_date limit 1;
    for n in 1..3 loop
        payer := case when n = 3 then 'BPJS' else 'UMUM' end;
        perform set_config('request.headers', jsonb_build_object('x-app-session', current_setting('test.token_admin'))::text, true);
        if n = 3 then
            insert into public.pasien(national_id, full_name, birth_date, gender, address, bpjs_card_no, bpjs_status)
            values ('9999999999999903', 'Synthetic Test 3', '1990-01-01', 'L', 'Synthetic address', '9999999999993', 'AKTIF');
            result := public.validate_bpjs_card('9999999999993');
            assert (result->>'active')::boolean, 'BPJS verification failed';
        end if;
        ticket := public.register_patient_and_queue(
            jsonb_build_object('national_id', '999999999999990' || n, 'full_name', 'Synthetic Test ' || n,
                'birth_date', '1990-01-01', 'gender', 'L', 'address', 'Synthetic address'),
            schedule, 'LOKET', payer, case when n = 3 then '9999999999993' else null end, null);
        registration := (ticket->>'id')::uuid;
        begin
            perform public.register_patient_and_queue(
                jsonb_build_object('national_id', '999999999999990' || n, 'full_name', 'Synthetic Test ' || n,
                    'birth_date', '1990-01-01', 'gender', 'L', 'address', 'Synthetic address'),
                schedule, 'LOKET', 'UMUM', null, null);
            raise exception 'TEST: duplicate active registration accepted';
        exception when sqlstate 'P0001' then
            if sqlerrm like 'TEST:%' then raise; end if;
        end;
        result := public.call_next_queue('LOKET', null, 'Test loket');
        assert result->>'queue_label' = ticket->>'queue_label', 'Wrong next queue';
        begin
            perform public.call_next_queue('LOKET', null, 'Test loket 2');
            raise exception 'TEST: next call repeated an already-called patient';
        exception when sqlstate 'P0001' then
            if sqlerrm like 'TEST:%' then raise; end if;
        end;
        -- Explicit recall remains available.
        perform public.call_queue(registration, 'LOKET', 'Test loket');
        perform public.check_in_registration(ticket->>'registration_code');
        perform set_config('request.headers', jsonb_build_object('x-app-session', current_setting('test.token_dokter'))::text, true);
        perform public.call_queue(registration, 'POLI', 'Test poli');
        perform public.start_examination(registration);
        begin
            perform public.save_medical_record(registration, 'Test complaint', 999, 80, 36.5, 65,
                'Test diagnosis', null, null, '[]'::jsonb, '[]'::jsonb, null);
            raise exception 'TEST: invalid vital signs accepted';
        exception when sqlstate 'P0001' then
            if sqlerrm like 'TEST:%' then raise; end if;
        end;
        rx := case when n = 2 then '[{"medicine_id":"60000000-0000-0000-0000-000000000001","dosage":"1 tablet","frequency":"3x sehari","duration_days":2,"quantity":6}]'::jsonb else '[]'::jsonb end;
        result := public.save_medical_record(registration, 'Test complaint', 120, 80, 36.5, 65, 'Test diagnosis', null, null,
            '[{"action_id":"50000000-0000-0000-0000-000000000004","quantity":1}]'::jsonb, rx, null);
        assert result->>'next_status' = case when n = 2 then 'ANTREAN_APOTEK' else 'MENUNGGU_KASIR' end, 'Wrong RME next status';
        assert (select flow_status from public.v_registration_queue where id = registration) = result->>'next_status', 'Board did not reflect automatic transition';
        begin
            perform public.save_medical_record(registration, 'Test overwrite', 120, 80, 36.5, 65,
                'Test diagnosis', null, null, '[]'::jsonb, '[]'::jsonb, null);
            raise exception 'TEST: completed RME overwritten';
        exception when sqlstate 'P0001' then
            if sqlerrm like 'TEST:%' then raise; end if;
        end;
        if n = 2 then
            perform set_config('request.headers', jsonb_build_object('x-app-session', current_setting('test.token_apoteker'))::text, true);
            select stock into initial_stock from public.obat where id = '60000000-0000-0000-0000-000000000001';
            assert not exists(select 1 from public.rekam_medis), 'Pharmacy exposed clinical records';
            update public.obat set stock = 0 where id = '60000000-0000-0000-0000-000000000001';
            begin
                perform public.process_prescription(registration);
                raise exception 'TEST: insufficient stock accepted';
            exception when sqlstate 'P0001' then
                if sqlerrm like 'TEST:%' then raise; end if;
            end;
            assert (select flow_status from public.pendaftaran_antrean where id = registration) = 'ANTREAN_APOTEK', 'Failed pharmacy transaction advanced patient';
            update public.obat set stock = initial_stock where id = '60000000-0000-0000-0000-000000000001';
            result := public.process_prescription(registration);
            assert (result->>'success')::boolean, 'Pharmacy processing failed';
            assert (select stock from public.obat where id = '60000000-0000-0000-0000-000000000001') = initial_stock - 6, 'Stock deduction mismatch';
            begin
                perform public.process_prescription(registration);
                raise exception 'TEST: prescription processed twice';
            exception when sqlstate 'P0001' then
                if sqlerrm like 'TEST:%' then raise; end if;
            end;
            assert (select stock from public.obat where id = '60000000-0000-0000-0000-000000000001') = initial_stock - 6, 'Duplicate process deducted stock';
        end if;
        perform set_config('request.headers', jsonb_build_object('x-app-session', current_setting('test.token_kasir'))::text, true);
        invoice := public.refresh_invoice(registration);
        assert not exists(select 1 from public.rekam_medis), 'Cashier exposed clinical records';
        if payer = 'UMUM' then
            begin
                perform public.finalize_payment(registration, 'TUNAI', 0);
                raise exception 'TEST: insufficient payment accepted';
            exception when sqlstate 'P0001' then
                if sqlerrm like 'TEST:%' then raise; end if;
            end;
        end if;
        result := public.finalize_payment(registration, 'TUNAI', (invoice->>'patient_amount')::numeric);
        assert result->>'payment_status' = case when payer = 'BPJS' then 'DITANGGUNG_BPJS' else 'LUNAS' end, 'Incorrect payment status';
        assert exists(select 1 from public.v_payment_report where registration_code = ticket->>'registration_code'), 'Missing payment report';
        assert (select flow_status from public.pendaftaran_antrean where id = registration) = 'SELESAI', 'Workflow not completed';
        invoice := public.refresh_invoice(registration);
        assert invoice = result, 'Paid invoice changed on refresh';
        begin
            perform public.finalize_payment(registration, 'TUNAI', (invoice->>'patient_amount')::numeric);
            raise exception 'TEST: payment processed twice';
        exception when sqlstate 'P0001' then
            if sqlerrm like 'TEST:%' then raise; end if;
        end;
        raise notice 'PASS workflow %, payer %, prescription %', n, payer, n = 2;
    end loop;
    begin
        perform public.start_examination(registration);
        raise exception 'TEST: cashier could start an examination';
    exception when sqlstate 'P0001' then
        if sqlerrm like 'TEST:%' then raise; end if;
    end;
    raise notice 'PASS cashier forbidden operation rejected';
    begin
        perform public.call_queue(registration, 'POLI', 'Unauthorized');
        raise exception 'TEST: cashier could call another unit';
    exception when sqlstate 'P0001' then
        if sqlerrm like 'TEST:%' then raise; end if;
    end;
    raise notice 'PASS duplicate registration/calls/RME/payment prevention, stock rollback, board transitions and clinical access restrictions';
    perform public.logout_app();
    assert public.current_app_user_id() is null, 'Logout did not revoke session';
    assert not exists(select 1 from public.pasien), 'Patient RLS exposed records after logout';
    raise notice 'PASS logout and unauthenticated RLS';
end $$;
rollback;
