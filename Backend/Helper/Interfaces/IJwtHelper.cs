using Backend.Models.DTOs.UserDto;

namespace Backend.Helper.Interfaces
{
    public interface IJwtHelper
    {
        string GenerateAccessJwtToken(UserResponseDto user, TimeSpan expiry);
        string GenerateRefreshJwtToken(UserResponseDto user, TimeSpan expiry);
        Guid ValidateRefreshToken(string refreshToken);
    }
}
