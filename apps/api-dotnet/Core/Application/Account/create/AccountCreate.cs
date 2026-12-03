using System.ComponentModel.DataAnnotations;
using ApiDotnet.Core.Application.Account.Ports;

namespace ApiDotnet.Core.Application.Account.Create;

public sealed class AccountCreate(IAccountRepository repository) : IAccountCreate
{
    public async Task<AccountModel> ExecuteAsync(AccountCreateRequestModel request, CancellationToken cancellationToken = default)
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

        return await repository.AddAsync(request.Name, request.Email, cancellationToken);
    }
}
