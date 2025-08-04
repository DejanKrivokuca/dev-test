using Ignyte.MOTB.BusinessLayer.Messages;
using Ignyte.MOTB.DataAccess.Messages.Query;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;
using Ignyte.MOTB.RazorComponents.RenderModeElements;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Messages
{
    public partial class ListMessage : ComponentBase
    {
        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        private const int TimerValue = 300;
        private Timer? _timerName;
        private Timer? _timerGroupName;
        //private Timer? _timerDateCreated;
        private int _totalCount;

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };

        private QuickGrid<Message> _messageListGrid = new();

        private bool IsInteractive { get; set; }

        //https://www.youtube.com/watch?v=fW-rx2ONPGM
        private string _messageFilter = string.Empty;
        private string _groupNameFilter = string.Empty;

        private string _renderMode = "unknown";

        private string MessageTitle => string.IsNullOrEmpty(_messageFilter) ? "Message" : "Message (F)";
        private string GroupName => string.IsNullOrEmpty(_groupNameFilter) ? "GroupName" : "GroupName (F)";
        //private string DateCreated => string.IsNullOrEmpty(_dateCreatedFilter) ? "GroupName" : "GroupName (F)";

        private GridItemsProvider<Message>? _messageListProvider;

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

        private async Task DeleteMessage(Guid? key)
        {
            if (key == null) return;
            vm.Model.Remove(vm.Model.First(p => p.Key == key));
            await vm.Model.SaveAndMergeAsync();
            StateHasChanged();
            await _messageListGrid.RefreshDataAsync();
        }

        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;
                var mainMessageListQueryPageObject = new MessageListQueryPageObject();
                string mainJsonData = JsonConvert.SerializeObject(mainMessageListQueryPageObject);
                await vm.RefreshAsync(() => messageListPortal.FetchAsync(mainJsonData, ""));

                if (successSave)
                {
                    TNS.ShowSuccess("Successfully saved message");
                }

                DefineListProviderLambda();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void DefineListProviderLambda()
        {
            _messageListProvider = async req =>
            {
                var messageListQueryPageObject = new MessageListQueryPageObject()
                {
                    Skip = req.StartIndex,
                    Take = req.Count ?? int.MaxValue,
                    SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName,
                    SortDirection = req.GetSortByProperties().FirstOrDefault().Direction,
                    MessageSearchTerm = _messageFilter.Trim(),
                    GroupNameSearchTerm = _groupNameFilter.Trim(),
                    //DateCreatedSearchTerm = _dateCreatedFilter.Trim(),
                };

                string jsonData = JsonConvert.SerializeObject(messageListQueryPageObject);
                await vm.RefreshAsync(() => messageListPortal.FetchAsync(jsonData, ""));
                _totalCount = (await readOnlyMessageListTotalCountPortal.FetchAsync(jsonData)).TotalCount;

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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="newPageSize"></param>
        /// <returns></returns>
        private async Task NewPageSize(int newPageSize)
        {
            await _pagination.SetCurrentPageIndexAsync(0);
            _pagination.ItemsPerPage = newPageSize;
        }
    }
}
