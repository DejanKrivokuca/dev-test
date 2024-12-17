using Csla;
using Ignyte.MOTB.BusinessLayer.Messages;
using Ignyte.MOTB.DataAccess.Messages.Query;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Telerik.Blazor.Components;
using Ignyte.MOTB.Blazor.Client.Services;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Messages
{
    public partial class ListMessage : ComponentBase
    {
        private const int TimerValue = 300;
        private Timer? _timerName;
        private Timer? _timerGroupName;
        //private Timer? _timerDateCreated;
        private int _totalCount;
        public ListMessage()
        {
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void MessageClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_messageFilter == (string)e.Value) return;
            _timerName?.Dispose();
            _timerName = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _messageFilter = (string)e.Value;
                    await _messageListGrid.RefreshDataAsync().ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void GroupNameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_groupNameFilter == (string)e.Value) return;
            _timerGroupName?.Dispose();
            _timerGroupName = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _groupNameFilter = (string)e.Value;
                    await _messageListGrid.RefreshDataAsync().ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        string onlyOngoing = "All";

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };

        QuickGrid<Message> _messageListGrid = new();

        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }


        //https://www.youtube.com/watch?v=fW-rx2ONPGM
        string _messageFilter = string.Empty;
        string _groupNameFilter = string.Empty;

        private string _renderMode = "unknown";

        public TelerikNotification? NotificationReference { get; set; }
        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        private string Name => string.IsNullOrEmpty(_messageFilter) ? "Name" : "Name (F)";
        private string GroupName => string.IsNullOrEmpty(_groupNameFilter) ? "GroupName" : "GroupName (F)";
        //private string DateCreated => string.IsNullOrEmpty(_dateCreatedFilter) ? "GroupName" : "GroupName (F)";

        GridItemsProvider<Message>? _messageListProvider;

        private async Task DeleteMessage(Guid? key)
        {
            if (key == null) return;
            vm.Model.Remove(vm.Model.First(p => p.Key == key));
            await vm.Model.SaveAndMergeAsync();
            StateHasChanged();
            await _messageListGrid.RefreshDataAsync();
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="firstRender"></param>
        /// <returns></returns>
        protected override Task OnAfterRenderAsync(bool firstRender)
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
                        StateHasChanged();
                        _messageListGrid.RefreshDataAsync();
                    }
                }
            }
            return Task.CompletedTask;
        }


        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            var mainCriteria = new MessageListQueryPageObjectCriteria(new MessageListQueryPageObject());
            await vm.RefreshAsync(() => messageListPortal.FetchAsync(mainCriteria));

            if (successSave)
            {
                NotificationReference?.Show(NotificationService.GetSuccessNotificationModel("Successfully saved message"));
            }

            _messageListProvider = async req =>
            {
                var messageListQueryPageObject = new MessageListQueryPageObject()
                {
                    Skip = req.StartIndex,
                    Take = req.Count,
                    SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName,
                    SortDirection = req.GetSortByProperties().FirstOrDefault().Direction,
                    MessageSearchTerm = _messageFilter.Trim(),
                    GroupNameSearchTerm = _groupNameFilter.Trim(),
                    //DateCreatedSearchTerm = _dateCreatedFilter.Trim(),
                };

                string jsonData = JsonConvert.SerializeObject(messageListQueryPageObject);
                await vm.RefreshAsync(() => messageListPortal.FetchAsync(jsonData, ""));
                _totalCount = (await readOnlyMessageListTotalCountPortal.FetchAsync(jsonData)).TotalCount;

                //var criteria = new MessageListQueryPageObjectCriteria(messageListQueryPageObject);
                //await vm.RefreshAsync(() => messagetListPortal.FetchAsync(criteria));
                StateHasChanged();
                if (vm.Model != null)
                {
                    return GridItemsProviderResult.From(
                        items: vm.Model.ToList(),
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

        private async Task PublicFilterChanged(ChangeEventArgs e)
        {
            if (e.Value != null)
            {
                onlyOngoing = e.Value?.ToString() ?? string.Empty;
            }
            else
            {
                onlyOngoing = string.Empty;
            }

            await _messageListGrid.RefreshDataAsync();
        }
    }
}
