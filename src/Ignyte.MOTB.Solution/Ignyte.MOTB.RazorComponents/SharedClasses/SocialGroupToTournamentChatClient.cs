using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.RazorComponents.SharedClasses
{

    /// <summary>
    /// Generic client class that interfaces .NET Standard/Blazor with SignalR Javascript client
    /// </summary>
    public class SocialGroupToTournamentChatClient : IAsyncDisposable
    {
        public const string HubURL = "/SocialGroupToTournamentChatHub";

        private readonly string _hubUrl;

        private HubConnection? _hubConnection;

        private readonly Logger<SocialGroupToTournamentChatClient> _logger;

        /// <summary>
        /// Ctor: create a new client for the given hub URL
        /// </summary>
        /// <param name="username"></param>
        /// <param name="siteUrl">The base URL for the site, e.g. https://localhost:1234 </param>
        /// <param name="logger"></param>
        /// <remarks>
        /// Changed client to accept just the base server URL so any client can use it, including ConsoleApp!
        /// </remarks>
        public SocialGroupToTournamentChatClient(string username, string siteUrl, ILoggerFactory logger)
        {
            // check inputs
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentNullException(nameof(username));
            if (string.IsNullOrWhiteSpace(siteUrl))
                throw new ArgumentNullException(nameof(siteUrl));
            // save username
            _username = username;
            // set the hub URL
            _hubUrl = siteUrl.TrimEnd('/') + HubURL;
            _logger = new Logger<SocialGroupToTournamentChatClient>(logger);

        }

        /// <summary>
        /// Name of the chatter
        /// </summary>
        private readonly string _username;

        /// <summary>
        /// Flag to show if started
        /// </summary>
        private bool _started = false;

        /// <summary>
        /// Start the SignalR client 
        /// </summary>
        public async Task StartAsync()
        {
            if (!_started)
            {
                // create the connection using the .NET SignalR client
                _hubConnection = new HubConnectionBuilder()
                    .WithUrl(_hubUrl)
                    .Build();
                _logger.LogInformation("SocialGroupToTournamentChatClient: calling Start()");

                // add handler for receiving messages
                _hubConnection.On(ChatMessages.RECEIVE, () =>
                {
                    HandleReceiveMessage();
                });

                // start the connection
                await _hubConnection.StartAsync();

                _logger.LogInformation("SocialGroupToTournamentChatClient: Start returned");
                _started = true;

                // register user on hub to let other clients know they've joined
                await _hubConnection.SendAsync(ChatMessages.REGISTER, _username);
            }
        }

        /// <summary>
        /// Handle an inbound message from a hub
        /// </summary>
        private void HandleReceiveMessage()
        {
            // raise an event to subscribers
            MessageReceived?.Invoke();
        }

        /// <summary>
        /// Event raised when this client receives a message
        /// </summary>
        /// <remarks>
        /// Instance classes should subscribe to this event
        /// </remarks>
        public event SocialGroupToTournamentMessageReceivedEventHandler? MessageReceived;

        /// <summary>
        /// Send a message to the hub
        /// </summary>
        public async Task SendAsync()
        {
            // check we are connected
            if (!_started)
                throw new InvalidOperationException("SocialGroupToTournamentChatClient not started");
            // send the message
            if (_hubConnection != null) await _hubConnection.SendAsync(ChatMessages.SEND);
        }

        /// <summary>
        /// Stop the client (if started)
        /// </summary>
        public async Task StopAsync()
        {
            if (_started)
            {
                // disconnect the client
                if (_hubConnection != null)
                {
                    await _hubConnection.StopAsync();
                    // There is a bug in the mono/SignalR client that does not
                    // close connections even after stop/dispose
                    // see https://github.com/mono/mono/issues/18628
                    // this means the demo won't show "xxx left the chat" since 
                    // the connections are left open
                    await _hubConnection.DisposeAsync();
                }

#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
                _hubConnection = null;
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.
                _started = false;
            }
        }

        public async ValueTask DisposeAsync()
        {
            _logger.LogInformation("SocialGroupToTournamentChatClient: Disposing");
            await StopAsync();
        }
    }

    /// <summary>
    /// Delegate for the message handler
    /// </summary>
    public delegate void SocialGroupToTournamentMessageReceivedEventHandler();


}

