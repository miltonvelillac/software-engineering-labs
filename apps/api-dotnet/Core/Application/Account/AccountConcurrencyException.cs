namespace ApiDotnet.Core.Application.Account;

public sealed class AccountConcurrencyException()
    : Exception("The account has changed. Reload it before submitting your changes again.");
