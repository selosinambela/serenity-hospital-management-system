-- ONLY run in Run.ps1's disposable local database. Synthetic records only.
\set ON_ERROR_STOP on
create extension if not exists dblink;
create table public.test_workflow_context (token text, registration_id uuid);
do $$
declare
    password text := encode(extensions.gen_random_bytes(24), 'hex');
    auth jsonb;
    schedule uuid;
    ticket jsonb;
begin
    update public.users set password_hash = extensions.crypt(password, extensions.gen_salt('bf')) where username = 'admin';
    auth := public.login_app('admin', password);
    perform set_config('request.headers', jsonb_build_object('x-app-session', auth->>'session_token')::text, true);
    select id into strict schedule from public.jadwal_dokter
      where dokter_id = '20000000-0000-0000-0000-000000000001' and schedule_date = current_date limit 1;
    for n in 1..2 loop
        ticket := public.register_patient_and_queue(jsonb_build_object(
            'national_id', '999999999999980' || n, 'full_name', 'Concurrent synthetic ' || n,
            'birth_date', '1990-01-01', 'gender', 'L', 'address', 'Synthetic address'),
            schedule, 'LOKET', 'UMUM', null, null);
        insert into public.test_workflow_context values (auth->>'session_token', (ticket->>'id')::uuid);
    end loop;
end $$;

do $$
declare
    connection text := format('host=127.0.0.1 port=%s dbname=%I user=%I', current_setting('port'), current_database(), current_user);
    headers text;
    first_call jsonb;
    second_call jsonb;
    code text;
begin
    select jsonb_build_object('x-app-session', token)::text into headers from public.test_workflow_context limit 1;
    perform set_config('request.headers', headers, true);
    perform dblink_connect('queue1', connection);
    perform dblink_connect('queue2', connection);
    perform dblink_exec('queue1', format('set request.headers = %L', headers));
    perform dblink_exec('queue2', format('set request.headers = %L', headers));
    perform dblink_exec('queue1', 'set role anon');
    perform dblink_exec('queue2', 'set role anon');
    perform dblink_send_query('queue1', $query$with called as materialized
        (select public.call_next_queue('LOKET', null, 'Concurrent 1') as result)
        select result, pg_sleep(0.5)::text from called$query$);
    perform dblink_send_query('queue2', $query$with called as materialized
        (select public.call_next_queue('LOKET', null, 'Concurrent 2') as result)
        select result, pg_sleep(0.5)::text from called$query$);
    select result into first_call from dblink_get_result('queue1') as t(result jsonb, pause text);
    select result into second_call from dblink_get_result('queue2') as t(result jsonb, pause text);
    assert first_call->>'registration_id' <> second_call->>'registration_id', 'Concurrent staff called the same patient';
    perform dblink_disconnect('queue1');
    perform dblink_disconnect('queue2');
    raise notice 'PASS two simultaneous callers selected different patients';

    select registration_code into code from public.pendaftaran_antrean where id = (first_call->>'registration_id')::uuid;
    perform public.check_in_registration(code);
    perform public.start_examination((first_call->>'registration_id')::uuid);
    perform public.save_medical_record((first_call->>'registration_id')::uuid, 'Synthetic complaint', null, null, null, null,
        'Synthetic diagnosis', null, null, '[]'::jsonb, '[]'::jsonb, null);
    -- Committed before the next block, visible to independent cashier connections.
end $$;

do $$
declare
    connection text := format('host=127.0.0.1 port=%s dbname=%I user=%I', current_setting('port'), current_database(), current_user);
    headers text;
    registration uuid;
    paid jsonb;
    refreshed jsonb;
    fee numeric;
begin
    select jsonb_build_object('x-app-session', token)::text into headers from public.test_workflow_context limit 1;
    perform set_config('request.headers', headers, true);
    select id into strict registration from public.pendaftaran_antrean where flow_status = 'MENUNGGU_KASIR';
    select patient_amount into fee from public.pembayaran where pendaftaran_id = registration;
    perform dblink_connect('cashier', connection);
    perform dblink_connect('refresh', connection);
    perform dblink_exec('cashier', format('set request.headers = %L', headers));
    perform dblink_exec('refresh', format('set request.headers = %L', headers));
    perform dblink_exec('cashier', 'set role anon');
    perform dblink_exec('refresh', 'set role anon');
    perform dblink_send_query('cashier', format($query$with paid as materialized
        (select public.finalize_payment(%L::uuid, 'TUNAI', %s) as result)
        select result, pg_sleep(1)::text from paid$query$, registration, fee));
    -- Wait until the cashier holds its transaction open, not just an arbitrary delay.
    for attempt in 1..200 loop
        perform pg_stat_clear_snapshot();
        exit when exists(select 1 from pg_stat_activity where pid <> pg_backend_pid()
            and query like 'with paid as materialized%%' and wait_event = 'PgSleep');
        perform pg_sleep(0.01);
    end loop;
    assert exists(select 1 from pg_stat_activity where pid <> pg_backend_pid()
        and query like 'with paid as materialized%%' and wait_event = 'PgSleep'), 'Cashier did not reach lock barrier';
    perform dblink_send_query('refresh', format('select public.refresh_invoice(%L::uuid)', registration));
    select result into paid from dblink_get_result('cashier') as t(result jsonb, pause text);
    select result into refreshed from dblink_get_result('refresh') as t(result jsonb);
    assert paid->>'payment_status' = 'LUNAS' and refreshed = paid, 'Concurrent refresh changed or returned an unpaid invoice';
    perform dblink_disconnect('cashier');
    perform dblink_disconnect('refresh');
    raise notice 'PASS concurrent invoice refresh waits for payment and preserves the paid invoice';
end $$;
drop table public.test_workflow_context;
