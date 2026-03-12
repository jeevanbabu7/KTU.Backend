using System.Security.Claims;

namespace KTUPlatform.Application.Common.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(Guid userId, string email, string name);
    ClaimsPrincipal? ValidateToken(string token);
}
