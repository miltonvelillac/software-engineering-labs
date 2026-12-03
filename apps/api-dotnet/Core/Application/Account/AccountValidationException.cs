namespace ApiDotnet.Core.Application.Account;

public sealed class AccountValidationException(Dictionary<string, string[]> errors)
    : Exception("Account data is invalid.")
{
    public Dictionary<string, string[]> Errors { get; } = errors;
}
