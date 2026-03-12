using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace KTUPlatform.API.Hubs;

[Authorize]
public class ModuleChatHub : Hub
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public ModuleChatHub(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task JoinModule(string moduleId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"module-{moduleId}");
        await Clients.Group($"module-{moduleId}")
            .SendAsync("UserJoined", Context.User?.Identity?.Name ?? "Anonymous");
    }

    public async Task LeaveModule(string moduleId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"module-{moduleId}");
        await Clients.Group($"module-{moduleId}")
            .SendAsync("UserLeft", Context.User?.Identity?.Name ?? "Anonymous");
    }

    public async Task SendMessageToModule(string moduleId, string message)
    {
        if (!Guid.TryParse(moduleId, out var moduleGuid))
        {
            await Clients.Caller.SendAsync("Error", "Invalid module ID");
            return;
        }

        if (_currentUserService.UserId == Guid.Empty)
        {
            await Clients.Caller.SendAsync("Error", "User not authenticated");
            return;
        }

        try
        {
            // Save message to database
            var chat = new ModuleChat
            {
                Id = Guid.NewGuid(),
                ModuleId = moduleGuid,
                UserId = _currentUserService.UserId,
                Message = message
            };

            _context.ModuleChats.Add(chat);
            await _context.SaveChangesAsync();

            // Broadcast message to all users in the module
            await Clients.Group($"module-{moduleId}").SendAsync("ReceiveMessage", new
            {
                Id = chat.Id,
                UserId = chat.UserId,
                Username = Context.User?.Identity?.Name ?? "Anonymous",
                Message = message,
                Timestamp = chat.CreatedAt
            });
        }
        catch (Exception ex)
        {
            await Clients.Caller.SendAsync("Error", $"Failed to send message: {ex.Message}");
        }
    }

    public override async Task OnConnectedAsync()
    {
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
    }
}
