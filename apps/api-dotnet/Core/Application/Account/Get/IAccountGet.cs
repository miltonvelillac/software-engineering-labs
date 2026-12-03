namespace ApiDotnet.Core.Application.Account.Get;

public interface IAccountGet
{
    Task<AccountModel> ExecuteAsync(Guid id, CancellationToken cancellationToken = default);
}
