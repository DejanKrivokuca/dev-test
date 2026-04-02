using System.Collections.Concurrent;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.SignalR;
using Telerik.Blazor.Resources;

namespace Ignyte.MOTB.Blazor.Server.Hubs
{
    /// <summary>
    /// The SignalR hub 
    /// </summary>
    public class SocialGroupToTournamentChatHub : Hub
    {
        private readonly ILogger<SocialGroupToTournamentChatHub> _logger;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="logger"></param>
        public SocialGroupToTournamentChatHub(ILogger<SocialGroupToTournamentChatHub> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// connectionId-to-username lookup
        /// </summary>
        /// <remarks>
        /// Needs to be static as the chat is created dynamically a lot
        /// </remarks>
        private static readonly ConcurrentDictionary<string, string> userLookup = new ConcurrentDictionary<string, string>();

        /// <summary>
        /// Send a message to all clients
        /// </summary>
        /// <returns></returns>
        public async Task SendMessage()
        {
            await Clients.All.SendAsync(ChatMessages.RECEIVE);
        }

        /// <summary>
        /// Register username
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public async Task Register(string username)
        {
            var currentId = Context.ConnectionId;
            if (userLookup.TryAdd(currentId, username))
            {
                _logger.LogInformation("Registered {Username}", username);
                // maintain a lookup of connectionId-to-username
                // re-use existing message for now
                await Clients.AllExcept(currentId).SendAsync(
                    ChatMessages.RECEIVE,
                    username, $"{username} joined the chat");
            }
        }

        /// <summary>
        /// Log connection
        /// </summary>
        /// <returns></returns>
        public override Task OnConnectedAsync()
        {
            _logger.LogInformation("Connected");
            return base.OnConnectedAsync();
        }

        /// <summary>
        /// Log disconnection
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        public override async Task OnDisconnectedAsync(Exception? ex)
        {
            _logger.LogInformation("Disconnected {ExceptionObject} {ContextConnectionId}", ex, Context.ConnectionId);
            // try to get connection
            string id = Context.ConnectionId;
            if (!userLookup.TryGetValue(id, out string? username))
                username = "[unknown]";

            userLookup.TryRemove(id, out _);
            await Clients.AllExcept(Context.ConnectionId).SendAsync(
                ChatMessages.RECEIVE,
                username, $"{username} has left the chat");
            await base.OnDisconnectedAsync(ex);
        }


    }
}
