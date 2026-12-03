\set ON_ERROR_STOP on
BEGIN;
DO $$
DECLARE
    first_account account_data.accounts%ROWTYPE;
    other_account account_data.accounts%ROWTYPE;
    row_count_before bigint;
BEGIN
    SELECT * INTO STRICT first_account FROM account_api.account_create('Synthetic', 'synthetic@example.com');
    IF NOT first_account.is_active OR first_account.created_at <> first_account.updated_at THEN
        RAISE EXCEPTION 'Invalid initial status/timestamps';
    END IF;
    UPDATE account_data.accounts
    SET is_active = false, created_at = created_at - interval '1 day', updated_at = updated_at - interval '1 day'
    WHERE id = first_account.id;
    SELECT * INTO STRICT other_account FROM account_data.accounts WHERE id = first_account.id;
    IF other_account.created_at <> first_account.created_at
        OR other_account.updated_at <> statement_timestamp() THEN
        RAISE EXCEPTION 'Timestamp trigger did not preserve creation/refresh update time';
    END IF;
    SELECT * INTO STRICT other_account FROM account_api.account_create('Synthetic', 'synthetic@example.com');
    IF other_account.id = first_account.id THEN RAISE EXCEPTION 'Separate creations reused an account ID'; END IF;

    SELECT count(*) INTO row_count_before FROM account_data.accounts;
    BEGIN
        PERFORM account_api.account_create('', 'synthetic@example.com');
        RAISE EXCEPTION 'Invalid name accepted';
    EXCEPTION WHEN check_violation THEN NULL;
    END;
    IF (SELECT count(*) FROM account_data.accounts) <> row_count_before THEN
        RAISE EXCEPTION 'Failed insert persisted an account';
    END IF;
END;
$$;
ROLLBACK;
