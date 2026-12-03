namespace ApiDotnet.Core.Application.Account.create;

public interface IAccountCreate
{
    AccountModel Create(AccountCreateRequestModel request);
}
