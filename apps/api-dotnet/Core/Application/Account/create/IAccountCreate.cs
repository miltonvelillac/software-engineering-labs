namespace ApiDotnet.Core.Application.Account.Create;

public interface IAccountCreate
{
    Task<AccountModel> ExecuteAsync(AccountCreateRequestModel request, CancellationToken cancellationToken = default);
}
