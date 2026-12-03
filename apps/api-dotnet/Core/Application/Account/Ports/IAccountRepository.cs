namespace ApiDotnet.Core.Application.Account.Ports;

public interface IAccountRepository
{
    Task<AccountModel> AddAsync(string name, string email, CancellationToken cancellationToken = default);
}
