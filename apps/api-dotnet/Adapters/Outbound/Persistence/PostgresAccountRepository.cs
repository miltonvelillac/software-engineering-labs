using ApiDotnet.Core.Application.Account;
using ApiDotnet.Core.Application.Account.Ports;
using Npgsql;

namespace ApiDotnet.Adapters.Outbound.Persistence;

public sealed class PostgresAccountRepository(NpgsqlDataSource dataSource) : IAccountRepository
{
    private const string Columns = "id, name, email, is_active, created_at, updated_at, version";

    public async Task<AccountModel> AddAsync(string name, string email, CancellationToken cancellationToken = default)
    {
        await using var command = dataSource.CreateCommand(
            $"SELECT {Columns} FROM account_api.account_create($1, $2)");
        command.Parameters.AddWithValue(name);
        command.Parameters.AddWithValue(email);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("Account creation did not return an account.");

        return Map(reader);
    }

    public async Task<AccountModel?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var command = dataSource.CreateCommand($"SELECT {Columns} FROM account_api.account_get($1)");
        command.Parameters.AddWithValue(id);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? Map(reader) : null;
    }

    public async Task<AccountModel> UpdateAsync(Guid id, string name, string email, long expectedVersion, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var command = dataSource.CreateCommand($"SELECT {Columns} FROM account_api.account_update($1, $2, $3, $4)");
            command.Parameters.AddWithValue(id);
            command.Parameters.AddWithValue(name);
            command.Parameters.AddWithValue(email);
            command.Parameters.AddWithValue(expectedVersion);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
                throw new InvalidOperationException("Account update did not return an account.");
            return Map(reader);
        }
        catch (PostgresException exception) when (exception.SqlState == "P2001")
        {
            throw new AccountConcurrencyException();
        }
        catch (PostgresException exception) when (exception.SqlState == "P2002")
        {
            throw new AccountNotFoundException();
        }
    }

    private static AccountModel Map(NpgsqlDataReader reader) => new(
            reader.GetGuid(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetBoolean(3),
            reader.GetFieldValue<DateTimeOffset>(4),
            reader.GetFieldValue<DateTimeOffset>(5),
            reader.GetInt64(6));
}
