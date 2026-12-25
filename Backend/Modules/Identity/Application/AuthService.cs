using System.Text.Json;
using Backend.BuildingBlocks.Exceptions;
using Backend.BuildingBlocks.Outbox;
using Backend.Data;
using Backend.Modules.Identity.Domain;
using Backend.Modules.Profiles.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Identity.Application;

public sealed class AuthService(
    AppDbContext db,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    IHostEnvironment environment) : IAuthService
{
    private const int RefreshTokenDays = 7;
    private const int RememberMeDays = 30;

    public async Task<RegisterResponse> RegisterAsync(RegisterRequest request, CancellationToken ct)
    {
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var exists = await db.Users.AnyAsync(u => u.NormalizedEmail == normalizedEmail, ct);
        if (exists)
        {
            throw new DomainException("An account with this email already exists.", StatusCodes.Status409Conflict, "Duplicate email");
        }

        var rawVerificationToken = tokenService.GenerateOpaqueToken();
        var user = new User
        {
            Email = request.Email.Trim(),
            NormalizedEmail = normalizedEmail,
            PasswordHash = passwordHasher.Hash(request.Password),
            IsEmailVerified = false,
            IsActive = true,
            EmailVerificationTokenHash = tokenService.HashToken(rawVerificationToken)
        };

        var profile = new UserProfile
        {
            UserId = user.Id,
            DisplayName = string.IsNullOrWhiteSpace(request.DisplayName)
                ? user.Email.Split('@')[0]
                : request.DisplayName.Trim()
        };

        var outbox = new OutboxMessage
        {
            EventType = "Identity.UserRegistered",
            Payload = JsonSerializer.Serialize(new { user.Id, user.Email, OccurredAtUtc = DateTimeOffset.UtcNow })
        };

        db.Users.Add(user);
        db.UserProfiles.Add(profile);
        db.OutboxMessages.Add(outbox);
        await db.SaveChangesAsync(ct);

        return new RegisterResponse(
            user.Id,
            user.Email,
            user.IsEmailVerified,
            environment.IsDevelopment() ? rawVerificationToken : null);
    }

    public async Task VerifyEmailAsync(VerifyEmailRequest request, CancellationToken ct)
    {
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var user = await db.Users.FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail, ct)
                   ?? throw new DomainException("Invalid verification request.", StatusCodes.Status400BadRequest);

        if (user.IsEmailVerified)
        {
            return;
        }

        var tokenHash = tokenService.HashToken(request.Token);
        if (!tokenService.FixedTimeEquals(user.EmailVerificationTokenHash, tokenHash))
        {
            throw new DomainException("Invalid verification token.", StatusCodes.Status400BadRequest);
        }

        user.IsEmailVerified = true;
        user.EmailVerificationTokenHash = null;
        user.UpdatedAtUtc = DateTimeOffset.UtcNow;
        user.Version++;
        await db.SaveChangesAsync(ct);
    }

    public async Task<AuthTokensResponse> LoginAsync(LoginRequest request, string? ipAddress, string? userAgent, CancellationToken ct)
    {
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var user = await db.Users.FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail, ct);

        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        if (!user.IsActive)
        {
            throw new UnauthorizedAccessException("Account is disabled.");
        }

        if (!user.IsEmailVerified)
        {
            throw new UnauthorizedAccessException("Email address must be verified before signing in.");
        }

        var now = DateTimeOffset.UtcNow;
        var refreshLifetime = TimeSpan.FromDays(request.RememberMe ? RememberMeDays : RefreshTokenDays);
        var session = new UserSession
        {
            UserId = user.Id,
            DeviceName = string.IsNullOrWhiteSpace(request.DeviceName) ? "Web Browser" : request.DeviceName.Trim(),
            IpAddress = ipAddress,
            UserAgent = userAgent,
            ExpiresAtUtc = now.Add(refreshLifetime),
            CreatedAtUtc = now
        };

        var rawRefreshToken = tokenService.GenerateOpaqueToken();
        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            SessionId = session.Id,
            FamilyId = Guid.NewGuid(),
            TokenHash = tokenService.HashToken(rawRefreshToken),
            ExpiresAtUtc = session.ExpiresAtUtc,
            CreatedAtUtc = now
        };

        db.UserSessions.Add(session);
        db.RefreshTokens.Add(refreshToken);
        await db.SaveChangesAsync(ct);

        var (accessToken, accessExpiresAt) = tokenService.IssueAccessToken(user, session.Id, now);
        return new AuthTokensResponse(accessToken, accessExpiresAt, rawRefreshToken, refreshToken.ExpiresAtUtc, session.Id, user.Id);
    }

    public async Task<AuthTokensResponse> RefreshAsync(RefreshRequest request, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;
        var tokenHash = tokenService.HashToken(request.RefreshToken);
        var existing = await db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == tokenHash, ct)
                       ?? throw new UnauthorizedAccessException("Invalid refresh token.");

        // Reuse detection: if a revoked token is presented, revoke the entire token family and session.
        if (existing.RevokedAtUtc is not null)
        {
            await RevokeFamilyAsync(existing.FamilyId, existing.SessionId, now, ct);
            throw new UnauthorizedAccessException("Refresh token reuse detected. Session revoked.");
        }

        if (existing.ExpiresAtUtc <= now)
        {
            throw new UnauthorizedAccessException("Refresh token expired.");
        }

        var session = await db.UserSessions.FirstOrDefaultAsync(s => s.Id == existing.SessionId, ct);
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == existing.UserId, ct);

        if (session is null || session.IsRevoked || session.ExpiresAtUtc <= now || user is null || !user.IsActive)
        {
            throw new UnauthorizedAccessException("Session is no longer active.");
        }

        var rawNewToken = tokenService.GenerateOpaqueToken();
        var replacement = new RefreshToken
        {
            UserId = user.Id,
            SessionId = session.Id,
            FamilyId = existing.FamilyId,
            TokenHash = tokenService.HashToken(rawNewToken),
            ExpiresAtUtc = session.ExpiresAtUtc,
            CreatedAtUtc = now
        };

        existing.RevokedAtUtc = now;
        existing.ReplacedByTokenId = replacement.Id;

        db.RefreshTokens.Add(replacement);
        await db.SaveChangesAsync(ct);

        var (accessToken, accessExpiresAt) = tokenService.IssueAccessToken(user, session.Id, now);
        return new AuthTokensResponse(accessToken, accessExpiresAt, rawNewToken, replacement.ExpiresAtUtc, session.Id, user.Id);
    }

    public async Task LogoutAsync(Guid userId, Guid sessionId, CancellationToken ct)
    {
        await RevokeSessionInternalAsync(userId, sessionId, ct);
    }

    public async Task<string?> RequestPasswordResetAsync(RequestPasswordResetRequest request, CancellationToken ct)
    {
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var user = await db.Users.FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail, ct);
        if (user is null || !user.IsActive)
        {
            return null;
        }

        var rawToken = tokenService.GenerateOpaqueToken();
        user.PasswordResetTokenHash = tokenService.HashToken(rawToken);
        user.PasswordResetExpiresAtUtc = DateTimeOffset.UtcNow.AddMinutes(15);
        user.UpdatedAtUtc = DateTimeOffset.UtcNow;
        user.Version++;
        await db.SaveChangesAsync(ct);

        return environment.IsDevelopment() ? rawToken : null;
    }

    public async Task ResetPasswordAsync(ResetPasswordRequest request, CancellationToken ct)
    {
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var user = await db.Users.FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail, ct)
                   ?? throw new DomainException("Invalid password reset request.", StatusCodes.Status400BadRequest);

        var now = DateTimeOffset.UtcNow;
        if (user.PasswordResetExpiresAtUtc is null || user.PasswordResetExpiresAtUtc <= now ||
            !tokenService.FixedTimeEquals(user.PasswordResetTokenHash, tokenService.HashToken(request.Token)))
        {
            throw new DomainException("Invalid or expired password reset token.", StatusCodes.Status400BadRequest);
        }

        user.PasswordHash = passwordHasher.Hash(request.NewPassword);
        user.PasswordResetTokenHash = null;
        user.PasswordResetExpiresAtUtc = null;
        user.UpdatedAtUtc = now;
        user.Version++;

        await RevokeAllUserSessionsAsync(user.Id, now, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken ct)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct)
                   ?? throw new KeyNotFoundException("User not found.");

        if (!passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            throw new DomainException("Current password is incorrect.", StatusCodes.Status400BadRequest);
        }

        var now = DateTimeOffset.UtcNow;
        user.PasswordHash = passwordHasher.Hash(request.NewPassword);
        user.UpdatedAtUtc = now;
        user.Version++;
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<SessionDto>> GetSessionsAsync(Guid userId, CancellationToken ct)
    {
        return await db.UserSessions
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.CreatedAtUtc)
            .Select(s => new SessionDto(s.Id, s.DeviceName, s.IpAddress, s.IsRevoked, s.ExpiresAtUtc, s.CreatedAtUtc))
            .ToListAsync(ct);
    }

    public async Task RevokeSessionAsync(Guid userId, Guid sessionId, CancellationToken ct)
    {
        var found = await RevokeSessionInternalAsync(userId, sessionId, ct);
        if (!found)
        {
            throw new KeyNotFoundException("Session not found.");
        }
    }

    public async Task DeleteAccountAsync(Guid userId, CancellationToken ct)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct)
                   ?? throw new KeyNotFoundException("User not found.");

        var now = DateTimeOffset.UtcNow;
        user.IsActive = false;
        user.UpdatedAtUtc = now;
        user.Version++;

        await RevokeAllUserSessionsAsync(userId, now, ct);
        db.OutboxMessages.Add(new OutboxMessage
        {
            EventType = "Identity.UserDeleted",
            Payload = JsonSerializer.Serialize(new { UserId = userId, OccurredAtUtc = now })
        });
        await db.SaveChangesAsync(ct);
    }

    private async Task<bool> RevokeSessionInternalAsync(Guid userId, Guid sessionId, CancellationToken ct)
    {
        var session = await db.UserSessions.FirstOrDefaultAsync(s => s.Id == sessionId && s.UserId == userId, ct);
        if (session is null)
        {
            return false;
        }

        var now = DateTimeOffset.UtcNow;
        if (!session.IsRevoked)
        {
            session.IsRevoked = true;
            session.RevokedAtUtc = now;
        }

        var tokens = await db.RefreshTokens
            .Where(t => t.SessionId == sessionId && t.RevokedAtUtc == null)
            .ToListAsync(ct);
        foreach (var token in tokens)
        {
            token.RevokedAtUtc = now;
        }

        await db.SaveChangesAsync(ct);
        return true;
    }

    private async Task RevokeFamilyAsync(Guid familyId, Guid sessionId, DateTimeOffset now, CancellationToken ct)
    {
        var familyTokens = await db.RefreshTokens
            .Where(t => t.FamilyId == familyId && t.RevokedAtUtc == null)
            .ToListAsync(ct);
        foreach (var token in familyTokens)
        {
            token.RevokedAtUtc = now;
        }

        var session = await db.UserSessions.FirstOrDefaultAsync(s => s.Id == sessionId, ct);
        if (session is not null && !session.IsRevoked)
        {
            session.IsRevoked = true;
            session.RevokedAtUtc = now;
        }

        await db.SaveChangesAsync(ct);
    }

    private async Task RevokeAllUserSessionsAsync(Guid userId, DateTimeOffset now, CancellationToken ct)
    {
        var sessions = await db.UserSessions.Where(s => s.UserId == userId && !s.IsRevoked).ToListAsync(ct);
        foreach (var s in sessions)
        {
            s.IsRevoked = true;
            s.RevokedAtUtc = now;
        }

        var tokens = await db.RefreshTokens.Where(t => t.UserId == userId && t.RevokedAtUtc == null).ToListAsync(ct);
        foreach (var t in tokens)
        {
            t.RevokedAtUtc = now;
        }
    }

}
