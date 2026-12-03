namespace ApiDotnet.Core.Application.Account.Update;

public interface IAccountUpdate
{
    Task<AccountModel> ExecuteAsync(Guid id, AccountUpdateRequestModel request, CancellationToken cancellationToken = default);
}
