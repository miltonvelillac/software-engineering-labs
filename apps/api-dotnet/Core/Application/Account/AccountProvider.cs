using ApiDotnet.Core.Application.Account.create;

namespace ApiDotnet.Core.Application.Account;

public sealed class AccountProvider(IAccountCreate accountCreateProvider) : IAccount
{
    public AccountModel Create(AccountCreateRequestModel request) => accountCreateProvider.Create(request);
}

