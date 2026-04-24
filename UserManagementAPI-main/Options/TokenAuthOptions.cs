namespace UserManagementAPI.Options;

public sealed class TokenAuthOptions
{
    public const string SectionName = "Authentication";

    public string HeaderName { get; set; } = "Authorization";

    public List<string> ValidTokens { get; set; } = new();

    public List<string> PublicRoutes { get; set; } = new();
}
