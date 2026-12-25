using System.ComponentModel.DataAnnotations;

namespace Backend.Modules.Identity.Application;

public sealed record RegisterRequest(
    [Required, EmailAddress, MaxLength(320)] string Email,
    [Required, MinLength(8), MaxLength(128)] string Password,
    [MaxLength(120)] string? DisplayName);

public sealed record RegisterResponse(
    Guid UserId,
    string Email,
    bool EmailVerified,
    string? VerificationToken);

public sealed record VerifyEmailRequest([Required] string Email, [Required] string Token);

public sealed record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password,
    bool RememberMe = false,
    [MaxLength(120)] string? DeviceName = null);

public sealed record AuthTokensResponse(
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAtUtc,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAtUtc,
    Guid SessionId,
    Guid UserId);

public sealed record RefreshRequest([Required] string RefreshToken);

public sealed record RequestPasswordResetRequest([Required, EmailAddress] string Email);

public sealed record ResetPasswordRequest(
    [Required, EmailAddress] string Email,
    [Required] string Token,
    [Required, MinLength(8), MaxLength(128)] string NewPassword);

public sealed record ChangePasswordRequest(
    [Required] string CurrentPassword,
    [Required, MinLength(8), MaxLength(128)] string NewPassword);

public sealed record SessionDto(
    Guid Id,
    string DeviceName,
    string? IpAddress,
    bool IsRevoked,
    DateTimeOffset ExpiresAtUtc,
    DateTimeOffset CreatedAtUtc);
