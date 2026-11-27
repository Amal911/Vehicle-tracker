namespace VehicleTracker.Api.Auth;

public class JwtOptions
{
    public string Issuer { get; set; } = "VehicleTracker";
    public string Audience { get; set; } = "VehicleTracker";

    /// <summary>HMAC signing key, at least 32 characters. Keep it out of source control in production.</summary>
    public string Key { get; set; } = "";

    public int AccessTokenMinutes { get; set; } = 60;
    public int RefreshTokenDays { get; set; } = 30;
}

public class GoogleAuthOptions
{
    /// <summary>OAuth 2.0 Web client ID from Google Cloud Console (ends with .apps.googleusercontent.com).</summary>
    public string ClientId { get; set; } = "";
}
