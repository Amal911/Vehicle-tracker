using Microsoft.IdentityModel.JsonWebTokens;

namespace VehicleTracker.Api.Auth;

public interface ICurrentUser
{
    /// <summary>Id of the signed-in user. Only call from endpoints that require authentication.</summary>
    Guid Id { get; }
}

public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public Guid Id
    {
        get
        {
            var sub = accessor.HttpContext?.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            return Guid.TryParse(sub, out var id)
                ? id
                : throw new UnauthorizedAccessException("No signed-in user.");
        }
    }
}
