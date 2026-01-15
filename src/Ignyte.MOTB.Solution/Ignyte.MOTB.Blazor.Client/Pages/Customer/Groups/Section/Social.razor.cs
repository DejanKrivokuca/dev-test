using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.Messages;
using Ignyte.MOTB.DataAccess.Messages.Query;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.JSInterop;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section
{
    public partial class Social : CustomComponentBase
    {
        [Parameter] public Group? CurrentGroup { get; set; }
        [Parameter] public bool IsReadOnly { get; set; } = false;
        
        private string _renderMode = "unknown";
        private GridItemsProvider<Message>? _messageListProvider;
        private int _totalCount;

        // Paging
        private readonly PaginationState _pagination = new() { ItemsPerPage = 10 };

        private QuickGrid<Message> _messageListGrid = new();
        private string _messageFilter = string.Empty;
        private string _groupNameFilter = string.Empty;

        public Guid CurrentGroupId { get; set; }
        private Guid CurrentUserId { get; set; }
        private IJSObjectReference? module;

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

                module = await JS.InvokeAsync<IJSObjectReference>("import", "./Pages/Customer/Groups/Section/Social.razor.js");
                await module.InvokeVoidAsync("setScrollPosition");
            }
        }

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            // Get user info FIRST, before using it
            CurrentGroupId = CurrentGroup!.Key ?? Guid.Empty;
            CurrentUserId = await GetUserId();
            _username = await GetUserName();

            await LoadMessages(0, 10);

            await messageViewModel.RefreshAsync(() => messageEditPortal.CreateAsync());
            
            messageViewModel.ModelPropertyChanged += async (s, e) =>
            {
                await InvokeAsync(StateHasChanged);
            };
            
            if (messageViewModel.Model != null)
            {
                messageViewModel.Model.MessageBoardKey = CurrentGroup!.MessageBoardKey ?? Guid.Empty;
                messageViewModel.Model.TIdentityUserId = CurrentUserId;
            }

            await Chat();

            DefineItemsProviderLambda();
        }

        /// <summary>
        /// 
        /// </summary>
        private void DefineItemsProviderLambda()
        { 
            _messageListProvider = async req =>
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
        /// Handles the event triggered when a new message is received in the chat.
        /// </summary>
        /// <remarks>
        /// This method ensures that UI updates are performed on the Blazor Dispatcher
        /// and refreshes the message list grid to display the latest messages.
        /// </remarks>
        private async void MessageReceived()
        {
            try
            {
                // Ensure UI updates are performed on the Blazor Dispatcher
                await InvokeAsync(async () =>
                {
                    // Inform Blazor the UI needs updating
                    await _messageListGrid.RefreshDataAsync();
                });
            }
            catch (Exception ex)
            {
                Logger.LogError("[MessageReceived] Error {ExceptionObject}", ex);
                TNS.ShowError($"[MessageReceived] Error {ex.Message}");
            }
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
                MessageBoardKey = CurrentGroup!.MessageBoardKey ?? Guid.Empty,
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
        private async Task ClickSaveAsync()
        {
            try
            {
                // Ensure required fields are set before save (defensive programming)
                if (messageViewModel.Model != null)
                {
                    messageViewModel.Model.MessageBoardKey = CurrentGroup!.MessageBoardKey ?? Guid.Empty;
                    messageViewModel.Model.TIdentityUserId = CurrentUserId;
                }
                await messageViewModel.SaveAsync();
                var key = messageViewModel.Model?.Key;
                if (key != Guid.Empty)
                {
                    // reset message view model
                    await messageViewModel.RefreshAsync(() => messageEditPortal.CreateAsync());
                    if (messageViewModel.Model != null)
                    {
                        messageViewModel.Model.MessageBoardKey = CurrentGroup!.MessageBoardKey ?? Guid.Empty;
                        messageViewModel.Model.TIdentityUserId = CurrentUserId;
                    }

                    //var keyEmpty = messageViewModel.Model?.Key?.ToString();
                    // refresh message grid
                    await _messageListGrid.RefreshDataAsync().ConfigureAwait(false);
                    await SendAsync();
                }
                else
                {
                    Logger.LogError("[ClickSaveAsync] Error! Message is not added {ViewModelErrorText}", messageViewModel.ViewModelErrorText);
                    TNS.ShowError($"Error! Message is not added: {messageViewModel.ViewModelErrorText}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("[ClickSaveAsync] Error {ExceptionObject}", ex);
                TNS.ShowError($"Message add error {ex.Message}");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private bool IsMessageDisabled()
        {
            return IsReadOnly || !messageViewModel.Model.IsSavable;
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

            if (module is not null)
            {
                try
                {
                    await module.DisposeAsync();
                }
                catch (JSDisconnectedException)
                {
                }
            }
        }
    }
}
