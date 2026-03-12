using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace KTUPlatform.API.Hubs;

[Authorize]
public class GroupChatHub : Hub
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GroupChatHub(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task JoinGroup(string groupId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"group-{groupId}");
        await Clients.Group($"group-{groupId}")
            .SendAsync("UserJoined", Context.User?.Identity?.Name ?? "Anonymous");
    }

    public async Task LeaveGroup(string groupId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"group-{groupId}");
        await Clients.Group($"group-{groupId}")
            .SendAsync("UserLeft", Context.User?.Identity?.Name ?? "Anonymous");
    }

    public async Task SendMessageToGroup(string groupId, string message)
    {
        if (!Guid.TryParse(groupId, out var groupGuid))
        {
            await Clients.Caller.SendAsync("Error", "Invalid group ID");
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
            var chat = new GroupChat
            {
                Id = Guid.NewGuid(),
                StudyGroupId = groupGuid,
                UserId = _currentUserService.UserId,
                Message = message
            };

            _context.GroupChats.Add(chat);
            await _context.SaveChangesAsync();

            // Broadcast message to all users in the group
            await Clients.Group($"group-{groupId}").SendAsync("ReceiveMessage", new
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

    public async Task SendTypingIndicator(string groupId, bool isTyping)
    {
        var username = Context.User?.Identity?.Name ?? "Anonymous";
        await Clients.OthersInGroup($"group-{groupId}")
            .SendAsync("UserTyping", username, isTyping);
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
