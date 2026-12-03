namespace ApiDotnet.Core.Application.Account.create;

public sealed class AccountCreateProvider : IAccountCreate
{
    public AccountModel Create(AccountCreateRequestModel request) => new(
        Guid.NewGuid(),
        request.Name,
        request.Email
    );
}

