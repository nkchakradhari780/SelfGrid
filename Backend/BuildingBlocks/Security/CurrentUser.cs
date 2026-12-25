using System.Security.Claims;

namespace Backend.BuildingBlocks.Security;

public interface ICurrentUser
{
    Guid? UserId { get; }
    Guid? SessionId { get; }
    bool IsAuthenticated { get; }
    Guid GetRequiredUserId();
    Guid GetRequiredSessionId();
}

public sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public Guid? UserId
    {
        get
        {
            var raw = Principal?.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? Principal?.FindFirstValue("sub");
            return Guid.TryParse(raw, out var id) ? id : null;
        }
    }

    public Guid? SessionId
    {
        get
        {
            var raw = Principal?.FindFirstValue("sid");
            return Guid.TryParse(raw, out var id) ? id : null;
        }
    }

    public Guid GetRequiredUserId() =>
        UserId ?? throw new UnauthorizedAccessException("Authenticated user ID is required.");

    public Guid GetRequiredSessionId() =>
        SessionId ?? throw new UnauthorizedAccessException("Authenticated session ID is required.");
}
