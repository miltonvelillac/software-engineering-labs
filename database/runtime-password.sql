\set ON_ERROR_STOP on
\getenv runtime_password LABS_RUNTIME_PASSWORD
ALTER ROLE labs_api PASSWORD :'runtime_password';
