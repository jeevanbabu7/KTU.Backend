namespace KTUPlatform.Application.Common.Interfaces;

public interface IAppwriteAuthService
{
    Task<(string UserId, string Email, string Name)> CreateUserAsync(string email, string password, string name);
    Task<(string UserId, string Email, string Name, string SessionToken)> LoginAsync(string email, string password);
    Task<(string UserId, string Email, string Name)> GetCurrentUserAsync(string sessionToken);
    Task<bool> VerifySessionAsync(string sessionToken);
    Task DeleteSessionAsync(string sessionToken);
    Task<(string UserId, string Email)> VerifyJwtTokenAsync(string jwtToken);
}
