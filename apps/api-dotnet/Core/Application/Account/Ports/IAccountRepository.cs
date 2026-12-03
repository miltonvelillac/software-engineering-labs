namespace ApiDotnet.Core.Application.Account.Ports;

public interface IAccountRepository
{
    Task<AccountModel> AddAsync(string name, string email, CancellationToken cancellationToken = default);
    Task<AccountModel?> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AccountModel> UpdateAsync(Guid id, string name, string email, long expectedVersion, CancellationToken cancellationToken = default);
}
