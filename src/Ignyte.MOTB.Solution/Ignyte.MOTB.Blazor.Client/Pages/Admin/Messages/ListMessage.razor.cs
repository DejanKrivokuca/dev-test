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
        [SupplyParameterFromQuery(Name = "successSave")]
        public bool SuccessSave { get; set; } = false;

        [Parameter]
        [SupplyParameterFromQuery(Name = "successDelete")]
        public bool SuccessDelete { get; set; } = false;

        private const int TimerValue = 300;
        private Timer? _timerName;
        private Timer? _timerGroupName;
        //private Timer? _timerDateCreated;
        private int _totalCount;

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };

        private QuickGrid<Message> _messageListGrid = new();

        private bool IsInteractive { get; set; }

        private string _messageFilter = string.Empty;
        private string _groupNameFilter = string.Empty;

        private string _renderMode = "unknown";

        private string MessageTitle => string.IsNullOrEmpty(_messageFilter) ? Localizer["Table_Message"] : $"{Localizer["Table_Message"]} (F)";
        private string GroupName => string.IsNullOrEmpty(_groupNameFilter) ? Localizer["Table_GroupName"] : $"{Localizer["Table_GroupName"]} (F)";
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
        /// Handles the click event on the group name filter input field.
        /// </summary>
        /// <param name="e">
        /// The event arguments containing the new value of the group name filter.
        /// </param>
        /// <remarks>
        /// This method updates the group name filter value and refreshes the data in the message list grid
        /// after a delay of 300 milliseconds to prevent excessive updates.
        /// </remarks>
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

        /// <summary>
        /// Deletes a message identified by the specified key.
        /// </summary>
        /// <param name="key">
        /// The unique identifier of the message to be deleted. If <c>null</c>, the operation is skipped.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation of deleting the message.
        /// </returns>
        /// <remarks>
        /// This method attempts to delete the message by fetching it using the provided key, 
        /// deleting it from the model, and saving the changes. If successful, the message list grid is refreshed.
        /// In case of an error during the operation, appropriate error messages are logged and displayed.
        /// </remarks>
        private async Task DeleteMessage(Guid? key)
        {
            if (key == null) return;
            try
            {
                await vmMessage.RefreshAsync(() => messagePortal.FetchAsync(key));
                if (vmMessage.Exception == null)
                {
                    vmMessage.Model.Delete();
                    await vmMessage.SaveAsync();
                    if (vm.Exception == null)
                    {
                        await _messageListGrid.RefreshDataAsync();
                        TNS.ShowError($"Message deleted");
                    }
                    else
                    {
                        Logger.LogError("Message delete failed: {ExceptionObject}", vm.Exception.Message);
                        TNS.ShowError($"Message delete failed: {vm.ViewModelErrorText}");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Message delete failed: {ExceptionObject}", ex.Message);
                TNS.ShowError($"Message delete failed: {ex.Message}");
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
                    var mainMessageListQueryPageObject = new MessageListQueryPageObject();
                    string mainJsonData = JsonConvert.SerializeObject(mainMessageListQueryPageObject);
                    await vm.RefreshAsync(() => messageListPortal.FetchAsync(mainJsonData, ""));

                    if (SuccessSave)
                    {
                        TNS.ShowSuccess("Successfully saved message");
                    }

                    if (SuccessDelete)
                    {
                        TNS.ShowSuccess("Successfully deleted message");
                    }

                    DefineListProviderLambda();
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
        /// Configures the lambda function to provide data for the grid in the message list page.
        /// </summary>
        /// <remarks>
        /// This method initializes the <see cref="_messageListProvider"/> with a lambda function that fetches
        /// and processes data for the grid. It handles pagination, sorting, and filtering based on the current
        /// state of the message list page.
        /// </remarks>
        /// <exception cref="Exception">
        /// Thrown when data fetching or processing fails. The exception is logged, and an error notification is displayed.
        /// </exception>
        private void DefineListProviderLambda()
        {
            _messageListProvider = async req =>
            {
                try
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

        /// <summary>
        /// Updates the page size for pagination and resets the current page index to the first page.
        /// </summary>
        /// <param name="newPageSize">
        /// The new number of items to display per page.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation of updating the page size.
        /// </returns>
        private async Task NewPageSize(int newPageSize)
        {
            await _pagination.SetCurrentPageIndexAsync(0);
            _pagination.ItemsPerPage = newPageSize;
        }
    }
}
