using System.Collections.Concurrent;
using Microsoft.AspNetCore.SignalR;

namespace BlazorSignalRChat.Hubs;

/// <summary>
/// Routes private, one-to-one messages between connected clients and keeps
/// everyone's contact list in sync. Users are identified by display name
/// for this demo (no auth) — one active connection per name.
/// </summary>
public class ChatHub : Hub
{
    // ConnectionId -> display name
    private static readonly ConcurrentDictionary<string, string> Users = new();

    /// <summary>
    /// Registers the caller's display name and pushes the refreshed
    /// contact list out to every connected client.
    /// </summary>
    public async Task Announce(string userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
        {
            return;
        }

        Users[Context.ConnectionId] = userName.Trim();
        await BroadcastUserList();
    }

    /// <summary>
    /// Delivers a message to exactly one recipient by display name, and
    /// echoes it back to the sender so their own thread updates too.
    /// </summary>
    public async Task SendPrivateMessage(string toUser, string message)
    {
        if (string.IsNullOrWhiteSpace(message) || !Users.TryGetValue(Context.ConnectionId, out var fromUser))
        {
            return;
        }

        var time = Timestamp();
        var trimmedMessage = message.Trim();

        var targetConnectionId = Users.FirstOrDefault(pair => pair.Value == toUser).Key;
        if (targetConnectionId is not null)
        {
            await Clients.Client(targetConnectionId)
                .SendAsync("ReceivePrivateMessage", fromUser, toUser, trimmedMessage, time);
        }

        // Echo back to the sender so their own conversation view updates immediately,
        // regardless of whether the recipient is currently online.
        await Clients.Caller.SendAsync("ReceivePrivateMessage", fromUser, toUser, trimmedMessage, time);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (Users.TryRemove(Context.ConnectionId, out _))
        {
            await BroadcastUserList();
        }

        await base.OnDisconnectedAsync(exception);
    }

    private Task BroadcastUserList()
    {
        var names = Users.Values.Distinct().OrderBy(name => name).ToArray();
        return Clients.All.SendAsync("UserListUpdated", names);
    }

    private static string Timestamp() => DateTime.Now.ToString("HH:mm");
}
