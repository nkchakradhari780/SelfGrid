namespace Backend.Modules.Identity.Application;

public interface IAuthService
{
    Task<RegisterResponse> RegisterAsync(RegisterRequest request, CancellationToken ct);
    Task VerifyEmailAsync(VerifyEmailRequest request, CancellationToken ct);
    Task<AuthTokensResponse> LoginAsync(LoginRequest request, string? ipAddress, string? userAgent, CancellationToken ct);
    Task<AuthTokensResponse> RefreshAsync(RefreshRequest request, CancellationToken ct);
    Task LogoutAsync(Guid userId, Guid sessionId, CancellationToken ct);
    Task<string?> RequestPasswordResetAsync(RequestPasswordResetRequest request, CancellationToken ct);
    Task ResetPasswordAsync(ResetPasswordRequest request, CancellationToken ct);
    Task ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken ct);
    Task<IReadOnlyList<SessionDto>> GetSessionsAsync(Guid userId, CancellationToken ct);
    Task RevokeSessionAsync(Guid userId, Guid sessionId, CancellationToken ct);
    Task DeleteAccountAsync(Guid userId, CancellationToken ct);
}
