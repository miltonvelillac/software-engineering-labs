\set ON_ERROR_STOP on
BEGIN;
SELECT pg_advisory_xact_lock(731902);
CREATE TABLE IF NOT EXISTS public.schema_migrations (
    version text PRIMARY KEY,
    applied_at timestamptz NOT NULL DEFAULT now()
);
SELECT EXISTS (SELECT 1 FROM public.schema_migrations WHERE version = '001_account_create') AS applied \gset
\if :applied
    COMMIT;
\else
    CREATE ROLE labs_data_owner NOLOGIN;
    CREATE ROLE labs_api LOGIN;
    CREATE SCHEMA account_data AUTHORIZATION labs_data_owner;
    CREATE SCHEMA account_api AUTHORIZATION labs_data_owner;
    SET LOCAL ROLE labs_data_owner;
    CREATE TABLE account_data.accounts (
        id uuid PRIMARY KEY DEFAULT pg_catalog.gen_random_uuid(),
        name text NOT NULL CHECK (length(btrim(name)) > 0),
        email text NOT NULL CHECK (length(btrim(email)) > 0),
        is_active boolean NOT NULL DEFAULT true,
        created_at timestamptz NOT NULL DEFAULT statement_timestamp(),
        updated_at timestamptz NOT NULL DEFAULT statement_timestamp()
    );
    CREATE FUNCTION account_data.account_touch() RETURNS trigger
    LANGUAGE plpgsql SET search_path = pg_catalog, pg_temp AS $$
    BEGIN
        NEW.created_at := OLD.created_at;
        NEW.updated_at := statement_timestamp();
        RETURN NEW;
    END;
    $$;
    CREATE TRIGGER account_touch BEFORE UPDATE ON account_data.accounts
        FOR EACH ROW EXECUTE FUNCTION account_data.account_touch();

    CREATE FUNCTION account_api.account_create(p_name text, p_email text)
    RETURNS SETOF account_data.accounts
    LANGUAGE sql SECURITY DEFINER SET search_path = pg_catalog, pg_temp AS $$
        INSERT INTO account_data.accounts (name, email) VALUES (p_name, p_email)
        RETURNING *;
    $$;
    REVOKE ALL ON FUNCTION account_data.account_touch() FROM PUBLIC;
    REVOKE ALL ON FUNCTION account_api.account_create(text, text) FROM PUBLIC;
    GRANT EXECUTE ON FUNCTION account_api.account_create(text, text) TO labs_api;
    ALTER DEFAULT PRIVILEGES IN SCHEMA account_api REVOKE EXECUTE ON FUNCTIONS FROM PUBLIC;
    GRANT USAGE ON SCHEMA account_api TO labs_api;
    RESET ROLE;
    INSERT INTO public.schema_migrations(version) VALUES ('001_account_create');
    COMMIT;
\endif
