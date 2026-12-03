using System.ComponentModel.DataAnnotations;

namespace ApiDotnet.Core.Application.Account.Create;

public sealed class AccountCreate : IAccountCreate
{
    public AccountModel Execute(AccountCreateRequestModel request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.Name))
            errors["name"] = ["Name is required."];

        if (string.IsNullOrWhiteSpace(request.Email))
            errors["email"] = ["Email is required."];
        else if (!new EmailAddressAttribute().IsValid(request.Email))
            errors["email"] = ["Email must have a valid format."];

        if (errors.Count > 0)
            throw new AccountValidationException(errors);

        return new AccountModel(Guid.NewGuid(), request.Name, request.Email);
    }
}
