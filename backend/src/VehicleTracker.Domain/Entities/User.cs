namespace VehicleTracker.Domain.Entities;

public class User
{
    public Guid Id { get; set; }

    /// <summary>Google's stable account id (the "sub" claim of the Google ID token).</summary>
    public string GoogleSubjectId { get; set; } = "";

    public string Email { get; set; } = "";
    public string Name { get; set; } = "";
    public string? PictureUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastLoginAt { get; set; }

    public List<Vehicle> Vehicles { get; set; } = [];
    public List<RefreshToken> RefreshTokens { get; set; } = [];
}

public class RefreshToken
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    /// <summary>SHA-256 hash of the token; the raw token only ever lives in the browser cookie.</summary>
    public string TokenHash { get; set; } = "";

    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }

    public bool IsActive(DateTime now) => RevokedAt is null && ExpiresAt > now;
}
