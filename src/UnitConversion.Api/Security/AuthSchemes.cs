namespace UnitConversion.Api.Security;

/// <summary>
/// Centralised names for authentication schemes and authorization policies.
/// </summary>
public static class AuthSchemes
{
    public const string ApiKey = "ApiKey";
    public const string Jwt = "Bearer";

    /// <summary>Composite scheme that accepts either ApiKey or Jwt.</summary>
    public const string ApiKeyOrJwt = "ApiKeyOrJwt";
}

public static class AuthPolicies
{
    /// <summary>Default policy requiring any authenticated identity from ApiKey or Jwt.</summary>
    public const string AuthenticatedClient = "AuthenticatedClient";
}
