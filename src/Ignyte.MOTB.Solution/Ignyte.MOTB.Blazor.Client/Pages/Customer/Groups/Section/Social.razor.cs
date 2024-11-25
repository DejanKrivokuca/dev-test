using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.Messages;
using Ignyte.MOTB.DataAccess.Messages.Query;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.JSInterop;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section
{
    public partial class Social : ComponentBase
    {
        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";
        GridItemsProvider<Message>? _messageListProvider;
        private int _totalCount;

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };

        QuickGrid<Message> _messageListGrid = new();
        string _messageFilter = string.Empty;
        string _groupNameFilter = string.Empty;

        public Guid CurrentGroupId { get; set; }
        public Guid CurrentUserId { get; set; }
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
                if (localRenderMode is RenderModeElements.RenderModes.WasmInteractive or RenderModeElements.RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                    if (localRenderMode is RenderModeElements.RenderModes.ServerInteractive)
                    {
                        try
                        {
                            StateHasChanged();
                        }
                        catch (Exception)
                        {
                            
                        }
                        
                        // _messageListGrid.RefreshDataAsync();
                    }
                }

                module = await JS.InvokeAsync<IJSObjectReference>("import", "./Pages/Customer/Groups/Section/Social.razor.js");
                await module.InvokeVoidAsync("setScrollPosition");
            }

            // return Task.CompletedTask;
        }


        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            var mainCriteria = new MessageListQueryPageObjectCriteria(new MessageListQueryPageObject());
            await messageListViewModel.RefreshAsync(() => messageListPortal.FetchAsync(mainCriteria));
            await messageViewModel.RefreshAsync(() => messageEditPortal.CreateAsync());

            CurrentGroupId = EntityConstantsService.TGroupId;
            CurrentUserId = EntityConstantsService.TIdentityUserId;


            _messageListProvider = async req =>
            {
                //Logger.LogInformation($"Mesage data provider StartIndex: {req.StartIndex} Count: {req.Count}\"");

                var messageListQueryPageObject = new MessageListQueryPageObject()
                {
                    Skip = req.StartIndex,
                    Take = req.Count > 0 ? req.Count : 10,
                    SortBy = "DateTimeSent",
                    SortDirection = SortDirection.Ascending,
                    MessageSearchTerm = _messageFilter.Trim(),
                    GroupNameSearchTerm = _groupNameFilter.Trim(),
                    MessageBoardKey = EntityConstantsService.TMessageBoardKey,
                    OnePageOnlyWithOffset = true
                };

                string jsonData = JsonConvert.SerializeObject(messageListQueryPageObject);
                await messageListViewModel.RefreshAsync(() => messageListPortal.FetchAsync(jsonData, ""));
                _totalCount = (await readOnlyMessageListTotalCountPortal.FetchAsync(jsonData)).TotalCount;

                //Logger.LogInformation($"Messages from database: {messageListViewModel.Model.Count} TotalCount: {_totalCount}\"");
                //Logger.LogInformation($"Message First: {messageListViewModel.Model.ToList()[0].MessageText}\"");
                //var lastMessageIndex = messageListViewModel.Model.ToList().Count - 1;
                //Logger.LogInformation($"Messages Last: {messageListViewModel.Model.ToList()[lastMessageIndex].MessageText}\"");

                StateHasChanged();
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

        public async Task clickSaveAsync()
        {
            messageViewModel.Model.MessageBoardKey = EntityConstantsService.TMessageBoardKey;
            await messageViewModel.SaveAsync();
            var key = messageViewModel.Model?.Key?.ToString();

            // reset message view model
            await messageViewModel.RefreshAsync(() => messageEditPortal.CreateAsync());
            var keyEmpty = messageViewModel.Model?.Key?.ToString();
            // refresh message grid
            await _messageListGrid.RefreshDataAsync().ConfigureAwait(false);

        }

        private string getMessageCSSClass(Guid messageCreatorId, Guid currentUserId)
        {
            return messageCreatorId == currentUserId ? "motb-message  motb-message-actual-user" : "motb - message";
        }

        async ValueTask IAsyncDisposable.DisposeAsync()
        {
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
