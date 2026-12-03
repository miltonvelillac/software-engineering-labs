using ApiDotnet.Core.Application.Account.Ports;

namespace ApiDotnet.Core.Application.Account.Get;

public sealed class AccountGet(IAccountRepository repository) : IAccountGet
{
    public async Task<AccountModel> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
        => await repository.GetAsync(id, cancellationToken) ?? throw new AccountNotFoundException();
}
