using System.ComponentModel.DataAnnotations;
using ApiDotnet.Core.Application.Account.Ports;

namespace ApiDotnet.Core.Application.Account.Update;

public sealed class AccountUpdate(IAccountRepository repository) : IAccountUpdate
{
    public async Task<AccountModel> ExecuteAsync(Guid id, AccountUpdateRequestModel request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.Name))
            errors["name"] = ["Name is required."];
        if (string.IsNullOrWhiteSpace(request.Email))
            errors["email"] = ["Email is required."];
        else if (!new EmailAddressAttribute().IsValid(request.Email))
            errors["email"] = ["Email must have a valid format."];
        if (request.ExpectedVersion <= 0)
            errors["expectedVersion"] = ["A positive expectedVersion from the last account response is required."];

        if (errors.Count > 0)
            throw new AccountValidationException(errors);

        return await repository.UpdateAsync(id, request.Name, request.Email, request.ExpectedVersion, cancellationToken);
    }
}
