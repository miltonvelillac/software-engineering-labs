namespace ApiDotnet.Core.Application.Account.Create;

public interface IAccountCreate
{
    AccountModel Execute(AccountCreateRequestModel request);
}
