using Ignyte.MOTB.BusinessLayer.Messages;
using Ignyte.MOTB.DataAccess.Messages.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.JSInterop;

using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Groups.Section
{
    public partial class Social : CustomComponentBase
    {

        [Parameter]
        public Guid? GroupKey { get; set; }

        private string _renderMode = "unknown";
        private GridItemsProvider<Message>? _messageListProvider;
        private int _totalCount;

        // Paging
        private readonly PaginationState _pagination = new() { ItemsPerPage = 10 };

        private QuickGrid<Message> _messageListGrid = new();
        private string _messageFilter = string.Empty;
        private string _groupNameFilter = string.Empty;
        private bool IsInteractive { get; set; }

        public Guid CurrentUserId { get; set; }
        private IJSObjectReference? _module;

        /// <summary>
        ///
        /// </summary>
        /// <param name="firstRender"></param>
        /// <returns></returns>
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                _module = await JS.InvokeAsync<IJSObjectReference>("import", "./Pages/Admin/Groups/Section/Social.razor.js");
                await _module.InvokeVoidAsync("setScrollPosition");
            }
        }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                    await vmGroup.RefreshAsync(() => groupPortal.FetchAsync(GroupKey));
                    CurrentUserId = await GetUserId();
                    _username = await GetUserName();

                    await LoadMessages(0, 10);
                    await messageViewModel.RefreshAsync(() => messageEditPortal.CreateAsync());
                    messageViewModel.ModelPropertyChanged += async (s, e) =>
                    {
                        await InvokeAsync(StateHasChanged);
                    };

                    await Chat();

                    DefineItemsProviderLambda();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"Initialization failed: {ex.Message}");
                // Optionally log the error
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void DefineItemsProviderLambda()
        { 
            _messageListProvider = async req =>
            {
                try
                {
                    string jsonData = await LoadMessages(req.StartIndex, req.Count > 0 ? req.Count : 10);
                _totalCount = (await readOnlyMessageListTotalCountPortal.FetchAsync(jsonData)).TotalCount;

                await InvokeAsync(() => StateHasChanged());
                if (messageListViewModel.Model != null)
                {
                    return GridItemsProviderResult.From(
                        items: messageListViewModel.Model.ToList(),
                        totalItemCount: _totalCount);
                }
                else
                {
                    return GridItemsProviderResult.From<Message>(
                        items: [],
                        totalItemCount: 0);
                }

                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Data fetch failed.");
                    TNS.ShowError($"Data fetch failed: {ex.Message}");
                    // Optionally log the error
                    return GridItemsProviderResult.From<Message>(
                        items: (List<Message>)[],
                        totalItemCount: 0);
                }
            };
        }

        #region Chat

        // flag to indicate chat status
        private bool _chatting = false;

        private SocialGroupChatClient? _client = null;

        // name of the user who will be chatting
        private string _username = "Anonymous";

        /// <summary>
        /// Start chat client
        /// </summary>
        private async Task Chat()
        {
            try
            {
                // Create the chat client
                string baseUrl = NavigationManagerInstance.BaseUri;
                //_client = new SocialGroupChatClient(_username, baseUrl, Logger);
                _client = new SocialGroupChatClient(_username, baseUrl);
                // add an event handler for incoming messages
                _client.MessageReceived += MessageReceived;
                // start the client
                Logger.LogInformation("Index: chart starting...");
                await _client.StartAsync();
                Logger.LogInformation("Index: chart started?");

                _chatting = true;
            }
            catch (Exception ex)
            {
                Logger.LogError("Error {ExceptionObject}", ex);
            }
        }

        /// <summary>
        /// Handles the event when a new message is received in the chat.
        /// </summary>
        /// <remarks>
        /// This method ensures that UI updates are performed on the Blazor Dispatcher
        /// and refreshes the message list grid to display the latest messages.
        /// </remarks>
        private async void MessageReceived()
        {
            // Ensure UI updates are performed on the Blazor Dispatcher
            await InvokeAsync(async () =>
            {
                // Inform Blazor the UI needs updating
                await _messageListGrid.RefreshDataAsync();
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task DisconnectAsync()
        {
            if (_chatting)
            {
                if (_client != null) await _client.StopAsync();
                _client = null;
                _chatting = false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task SendAsync()
        {
            if (_chatting)
            {
                // send message to hub
                if (_client != null) await _client.SendAsync();
            }
        }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="startIndex"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        private async Task<string> LoadMessages(int startIndex, int? count)
        {
            var messageListQueryPageObject = new MessageListQueryPageObject()
            {
                Skip = startIndex,
                Take = count,
                SortBy = "DateTimeSent",
                SortDirection = SortDirection.Ascending,
                MessageSearchTerm = _messageFilter.Trim(),
                GroupNameSearchTerm = _groupNameFilter.Trim(),
                MessageBoardKey =  vmGroup.Model.MessageBoardKey ?? Guid.Empty,
                OnePageOnlyWithOffset = true
            };

            string jsonData = JsonConvert.SerializeObject(messageListQueryPageObject);
            await messageListViewModel.RefreshAsync(() => messageListPortal.FetchAsync(jsonData, ""));
            return jsonData;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task ClickSaveAsync()
        {
            try
            {
                messageViewModel.Model.MessageBoardKey = vmGroup.Model.MessageBoardKey ?? Guid.Empty;
                messageViewModel.Model.TIdentityUserId = CurrentUserId;
                await messageViewModel.SaveAsync();
                var key = messageViewModel.Model?.Key;
                if (key != Guid.Empty)
                {
                    // reset message view model
                    await messageViewModel.RefreshAsync(() => messageEditPortal.CreateAsync());
                    var keyEmpty = messageViewModel.Model?.Key?.ToString();
                    // refresh message grid
                    await _messageListGrid.RefreshDataAsync().ConfigureAwait(false);
                    await SendAsync();
                }
                else
                {
                    Logger.LogError($"Error! Message is not added");
                    TNS.ShowError($"Error! Message is not added");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Message add error");
                TNS.ShowError($"Message add error{ex.Message}");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="messageCreatorId"></param>
        /// <param name="currentUserId"></param>
        /// <returns></returns>
        private string GetMessageCssClass(Guid messageCreatorId, Guid currentUserId)
        {
            return messageCreatorId == currentUserId ? "motb-message  motb-message-actual-user" : "motb-message";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        async ValueTask IAsyncDisposable.DisposeAsync()
        {
            await DisconnectAsync();

            if (_module is not null)
            {
                try
                {
                    await _module.DisposeAsync();
                }
                catch (JSDisconnectedException)
                {
                }
            }
        }
    }
}
