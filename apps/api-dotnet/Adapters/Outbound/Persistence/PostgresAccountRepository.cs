using ApiDotnet.Core.Application.Account;
using ApiDotnet.Core.Application.Account.Ports;
using Npgsql;

namespace ApiDotnet.Adapters.Outbound.Persistence;

public sealed class PostgresAccountRepository(NpgsqlDataSource dataSource) : IAccountRepository
{
    public async Task<AccountModel> AddAsync(string name, string email, CancellationToken cancellationToken = default)
    {
        await using var command = dataSource.CreateCommand(
            "SELECT id, name, email, is_active, created_at, updated_at FROM account_api.account_create($1, $2)");
        command.Parameters.AddWithValue(name);
        command.Parameters.AddWithValue(email);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("Account creation did not return an account.");

        return new AccountModel(
            reader.GetGuid(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetBoolean(3),
            reader.GetFieldValue<DateTimeOffset>(4),
            reader.GetFieldValue<DateTimeOffset>(5));
    }
}
