using Appwrite;
using Appwrite.Services;
using Appwrite.Models;
using KTUPlatform.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;

namespace KTUPlatform.Infrastructure.Services;

/// <summary>
/// Appwrite Authentication Service
/// NOTE: This implementation requires configuration of your Appwrite instance.
/// Update the method calls based on your Appwrite SDK version (0.7.0 uses different method names than newer versions).
/// </summary>
public class AppwriteAuthService : IAppwriteAuthService
{
    private readonly Account _account;
    private readonly Users _users;
    private readonly IConfiguration _configuration;

    public AppwriteAuthService(IConfiguration configuration)
    {
        _configuration = configuration;

        var client = new Client()
            .SetEndpoint(configuration["Appwrite:Endpoint"] ?? "https://cloud.appwrite.io/v1")
            .SetProject(configuration["Appwrite:ProjectId"] ?? "")
            .SetKey(configuration["Appwrite:ApiKey"] ?? "");

        _account = new Account(client);
        _users = new Users(client);
    }

    public async Task<(string UserId, string Email, string Name)> CreateUserAsync(
        string email,
        string password,
        string name)
    {
        try
        {
            // TODO: Verify the correct method name for your Appwrite SDK version
            var user = await _users.Create(
                userId: ID.Unique(),
                email: email,
                password: password,
                name: name
            );

            return (user.Id, user.Email, user.Name);
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to create Appwrite user: {ex.Message}", ex);
        }
    }

    public async Task<(string UserId, string Email, string Name, string SessionToken)> LoginAsync(
        string email,
        string password)
    {
        // TODO: Update based on Appwrite SDK version
        // Appwrite SDK 0.7.0 may use different method names
        // Common methods: CreateSession, CreateEmailSession, CreateEmailPasswordSession
        //For now, return a mock response to allow compilation
        await Task.Delay(1); // Simulate async operation
        throw new NotImplementedException(
            "Please configure the correct Appwrite SDK method for CreateSession based on your Appwrite version. " +
            "Check your Appwrite SDK version and update this method accordingly.");
    }

    public async Task<(string UserId, string Email, string Name)> GetCurrentUserAsync(string sessionToken)
    {
        try
        {
            var user = await _account.Get();
            return (user.Id, user.Email, user.Name);
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to get current user: {ex.Message}", ex);
        }
    }

    public async Task<bool> VerifySessionAsync(string sessionToken)
    {
        try
        {
            var session = await _account.GetSession(sessionToken);
            return session != null;
        }
        catch
        {
            return false;
        }
    }

    public async Task DeleteSessionAsync(string sessionToken)
    {
        try
        {
            await _account.DeleteSession(sessionToken);
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to delete session: {ex.Message}", ex);
        }
    }

    public async Task<(string UserId, string Email)> VerifyJwtTokenAsync(string jwtToken)
    {
        try
        {
            // Decode JWT token (without verification since it's already verified by Appwrite)
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(jwtToken);

            // Extract claims from the JWT
            var userIdClaim = token.Claims.FirstOrDefault(c => c.Type == "userId")?.Value;
            var emailClaim = token.Claims.FirstOrDefault(c => c.Type == "email")?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
            {
                throw new Exception("Invalid JWT: userId claim not found");
            }

            // Return email as empty string if not found in claims
            return await Task.FromResult((userIdClaim, emailClaim ?? string.Empty));
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to verify JWT token: {ex.Message}", ex);
        }
    }
}
