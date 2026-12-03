# Node.js API with TypeScript

Put the Node.js implementation of the [bulk account import exercise](../../exercises/01-bulk-account-import/README.md) here.

Use the same HTTP contract and test data as the C# API. Run both APIs with the same file size on the same machine so you can compare the measurements.

Follow the shared [database access policy](../../README.md#database-access-policy): all application reads and writes must use the same PostgreSQL functions as the C# API through outbound adapters, with one shared migration history.
