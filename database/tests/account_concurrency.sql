\set ON_ERROR_STOP on
BEGIN;
DO $$
DECLARE
    original account_data.accounts%ROWTYPE;
    saved account_data.accounts%ROWTYPE;
    current_account account_data.accounts%ROWTYPE;
BEGIN
    SELECT * INTO STRICT original FROM account_api.account_create('Synthetic', 'synthetic@example.com');
    IF original.version <> 1 THEN RAISE EXCEPTION 'Initial version must be 1'; END IF;

    SELECT * INTO STRICT current_account FROM account_api.account_get(original.id);
    IF current_account IS DISTINCT FROM original THEN RAISE EXCEPTION 'Get returned different data'; END IF;

    SELECT * INTO STRICT saved FROM account_api.account_update(original.id, 'First editor', 'first@example.com', original.version);
    IF saved.version <> 2 OR saved.created_at <> original.created_at OR saved.is_active <> original.is_active THEN
        RAISE EXCEPTION 'Update did not preserve metadata or increment version';
    END IF;

    BEGIN
        PERFORM account_api.account_update(original.id, 'Stale editor', 'stale@example.com', original.version);
        RAISE EXCEPTION 'Stale update accepted';
    EXCEPTION WHEN SQLSTATE 'P2001' THEN NULL;
    END;
    SELECT * INTO STRICT current_account FROM account_api.account_get(original.id);
    IF current_account IS DISTINCT FROM saved THEN RAISE EXCEPTION 'Conflict changed stored data'; END IF;

    BEGIN
        PERFORM account_api.account_update(original.id, '', 'invalid@example.com', saved.version);
        RAISE EXCEPTION 'Invalid update accepted';
    EXCEPTION WHEN check_violation THEN NULL;
    END;
    SELECT * INTO STRICT current_account FROM account_api.account_get(original.id);
    IF current_account IS DISTINCT FROM saved THEN RAISE EXCEPTION 'Failed update changed data/version'; END IF;

    SELECT * INTO STRICT current_account FROM account_api.account_update(original.id, 'Reloaded editor', 'reloaded@example.com', saved.version);
    IF current_account.version <> 3 THEN RAISE EXCEPTION 'Update after reload failed'; END IF;

    IF EXISTS (SELECT 1 FROM account_api.account_get('00000000-0000-0000-0000-000000000000')) THEN
        RAISE EXCEPTION 'Unknown account returned';
    END IF;
    BEGIN
        PERFORM account_api.account_update('00000000-0000-0000-0000-000000000000', 'Unknown', 'unknown@example.com', 1);
        RAISE EXCEPTION 'Unknown account updated';
    EXCEPTION WHEN SQLSTATE 'P2002' THEN NULL;
    END;
END;
$$;
ROLLBACK;
