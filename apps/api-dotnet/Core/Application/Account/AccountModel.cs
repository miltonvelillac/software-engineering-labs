namespace ApiDotnet.Core.Application.Account;

public sealed record AccountModel(
    Guid Id,
    string Name,
    string Email,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    long Version);
