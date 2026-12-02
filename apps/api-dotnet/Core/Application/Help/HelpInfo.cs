namespace ApiDotnet.Core.Application.Help;

public sealed record HelpInfo(
    string Name,
    string Description,
    IReadOnlyList<HelpEndpoint> Endpoints);

public sealed record HelpEndpoint(string Method, string Path, string Description);
