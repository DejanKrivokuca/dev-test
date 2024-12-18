using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.Messages;
using Ignyte.MOTB.DataAccess.Messages.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section
{
    public partial class Social : CustomComponentBase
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
        [Parameter]
        public Group? CurrentGroup { get; set; }
        public Guid CurrentUserId { get; set; }
        private IJSObjectReference? module;

        public TelerikNotification? NotificationReference { get; set; }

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
                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                    if (localRenderMode is RenderModes.ServerInteractive)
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

            CurrentGroupId = CurrentGroup!.Key ?? Guid.Empty;
            CurrentUserId = await GetUserId();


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
                    MessageBoardKey = CurrentGroup!.MessageBoardKey ?? Guid.Empty,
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
            try
            {
                messageViewModel.Model.MessageBoardKey = CurrentGroup!.MessageBoardKey ?? Guid.Empty;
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
                }
                else {
                    NotificationReference?.Show(NotificationService.GetErrorNotificationModel($"Error! Message is not added"));
                }
            }
            catch (Exception ex)
            {
                NotificationReference?.Show(NotificationService.GetErrorNotificationModel($"Message add error{ex.Message}"));
                
            }
        }

        private string getMessageCSSClass(Guid messageCreatorId, Guid currentUserId)
        {
            return messageCreatorId == currentUserId ? "motb-message  motb-message-actual-user" : "motb-message";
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
