# Import One Million User Accounts

Your service accepts a UTF-8 CSV with up to one million accounts. Once the server receives the file, the client gets an import ID and can track progress while the server processes and saves the accounts. Use synthetic data for every test.

## Shared contract

| Operation | Input | Result |
| --- | --- | --- |
| `POST /imports` | `multipart/form-data` with a `file` field | `202 Accepted` with `{"importId":"..."}` once the file is available for processing |
| `GET /imports/{importId}` | The ID returned by the upload endpoint | `200 OK` with the status and row counts, or `404 Not Found` for an unknown ID |

The status response includes `importId`, `status`, `processed`, `imported`, `rejected`, and `duplicates`. The possible statuses are `queued`, `processing`, `completed`, and `failed`. Each processed row counts toward exactly one outcome, so `processed = imported + rejected + duplicates`. Exclude the CSV header from the count.

The CSV contains the columns `externalId,email,fullName`. All three fields are required. The email must have a valid format, and `externalId` uniquely identifies the account. If a valid row has an existing ID, keep the stored account and count the row as a duplicate. Count a row with invalid data as rejected and continue processing.

## Iterations

1. **Test the flow in C#.** Implement both endpoints and use [sample-accounts.csv](fixtures/sample-accounts.csv) with an empty database. Expect four rows processed, two imported, one rejected, and one duplicate.
2. **Scale the import.** Generate 10,000 synthetic accounts and then one million. Process and save rows in batches, keeping memory use bounded during upload as well. Record elapsed time, rows per second, and peak memory use for the processes that handle upload and processing.
3. **Test recovery.** Stop the process midway through an import and restart it. Verify that the import finishes with the same ID and that the final counts and stored accounts match an uninterrupted run. Upload the same file as a new import and confirm that the total number of stored accounts stays the same.
4. **Repeat in Node.js and connect Angular.** Use the same files and contract for Node.js. In Angular, let users upload the file and see the status, row counts, and final result. Run the same flow against both APIs using one interface.

Use the repository's [local PostgreSQL setup](../../README.md#local-postgresql) for both APIs. Design how to persist the accounts and each import's progress. Document your decisions alongside your results.
