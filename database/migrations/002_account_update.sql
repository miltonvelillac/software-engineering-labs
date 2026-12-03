\set ON_ERROR_STOP on
BEGIN;
SELECT pg_advisory_xact_lock(731902);
SELECT EXISTS (SELECT 1 FROM public.schema_migrations WHERE version = '002_account_update') AS applied \gset
\if :applied
    COMMIT;
\else
    SET LOCAL ROLE labs_data_owner;
    ALTER TABLE account_data.accounts
        ADD COLUMN version bigint NOT NULL DEFAULT 1 CHECK (version > 0);
    CREATE OR REPLACE FUNCTION account_data.account_touch() RETURNS trigger
    LANGUAGE plpgsql SET search_path = pg_catalog, pg_temp AS $$
    BEGIN
        NEW.created_at := OLD.created_at;
        NEW.updated_at := statement_timestamp();
        NEW.version := OLD.version + 1;
        RETURN NEW;
    END;
    $$;
    CREATE FUNCTION account_api.account_get(p_id uuid)
    RETURNS SETOF account_data.accounts
    LANGUAGE sql SECURITY DEFINER SET search_path = pg_catalog, pg_temp AS $$
        SELECT * FROM account_data.accounts WHERE id = p_id;
    $$;
    CREATE FUNCTION account_api.account_update(p_id uuid, p_name text, p_email text, p_expected_version bigint)
    RETURNS SETOF account_data.accounts
    LANGUAGE plpgsql SECURITY DEFINER SET search_path = pg_catalog, pg_temp AS $$
    BEGIN
        -- Comparison and write happen in the same statement. The trigger increments version.
        RETURN QUERY UPDATE account_data.accounts AS a
        SET name = p_name, email = p_email
        WHERE a.id = p_id AND a.version = p_expected_version
        RETURNING a.*;

        IF NOT FOUND THEN
            IF EXISTS (SELECT 1 FROM account_data.accounts WHERE id = p_id) THEN
                RAISE EXCEPTION USING ERRCODE = 'P2001', MESSAGE = 'Account version conflict';
            ELSE
                RAISE EXCEPTION USING ERRCODE = 'P2002', MESSAGE = 'Account not found';
            END IF;
        END IF;
    END;
    $$;
    REVOKE ALL ON FUNCTION account_api.account_get(uuid) FROM PUBLIC;
    REVOKE ALL ON FUNCTION account_api.account_update(uuid, text, text, bigint) FROM PUBLIC;
    GRANT EXECUTE ON FUNCTION account_api.account_get(uuid) TO labs_api;
    GRANT EXECUTE ON FUNCTION account_api.account_update(uuid, text, text, bigint) TO labs_api;
    RESET ROLE;
    INSERT INTO public.schema_migrations(version) VALUES ('002_account_update');
    COMMIT;
\endif
