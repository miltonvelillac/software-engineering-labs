namespace ApiDotnet.Core.Application.Account.Update;

public sealed record AccountUpdateRequestModel(string Name, string Email, long ExpectedVersion);
