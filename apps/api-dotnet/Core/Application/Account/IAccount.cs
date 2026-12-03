namespace ApiDotnet.Core.Application.Account;

public interface IAccount
{
    AccountModel Create(AccountCreateRequestModel request);
}
