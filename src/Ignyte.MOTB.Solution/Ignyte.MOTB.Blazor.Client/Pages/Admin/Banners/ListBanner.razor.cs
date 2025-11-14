using Ignyte.MOTB.DataAccess.Banners.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;
using Telerik.Blazor.Components;
using Telerik.SvgIcons;
using Telerik.Windows.Documents.Spreadsheet.Model.DataValidation;
using Banner = Ignyte.MOTB.BusinessLayer.Banners.Banner;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Banners
{
    public partial class ListBanner : ComponentBase
    {
        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        [Parameter]
        [SupplyParameterFromQuery]
        public bool successDelete { get; set; } = false;

        private const int TimerValue = 300;
        private Timer? _timerName;
        private Timer? _timerValue;
        private Timer? _timerDescription;

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<BusinessLayer.Banners.Banner> _bannerListGrid = new();
        public bool IsInteractive { get; set; }

        private string _titleFilter = string.Empty;
        private string _isActiveFilter = string.Empty;
        private string _descriptionFilter = string.Empty;
        private string _renderMode = "unknown";
        private int _totalCount = 0;

        private string Title => string.IsNullOrEmpty(_titleFilter) ? Localizer["Table_Title"] : $"{Localizer["Table_Title"]} (F)";
        private string Description => string.IsNullOrEmpty(_descriptionFilter) ? Localizer["Table_Description"] : $"{Localizer["Table_Description"]} (F)";
        private string IsActive => string.IsNullOrEmpty(_isActiveFilter) ? Localizer["Table_IsActive"] : $"{Localizer["Table_IsActive"]} (F)";

        GridItemsProvider<Banner>? _bannerListProvider;

        public ListBanner() { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void NameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_titleFilter == (string)e.Value) return;

            _timerName?.Dispose();
            _timerName = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _titleFilter = (string)e.Value;
                    await (_bannerListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void IsActiveClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_isActiveFilter == (string)e.Value) return;

            _timerValue?.Dispose();
            _timerValue = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _isActiveFilter = (string)e.Value;
                    await (_bannerListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void DescriptionClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_descriptionFilter == (string)e.Value) return;

            _timerDescription?.Dispose();
            _timerDescription = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _descriptionFilter = (string)e.Value;
                    await (_bannerListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        private async Task DeleteBanner(Guid? key)
        {
            try
            {
                if (key == null) return;
                await vmBanner.RefreshAsync(() => bannerPortal.FetchAsync(key));

                if (vmBanner.Model != null)
                {
                    vmBanner.Model.Delete();
                    await vmBanner.SaveAsync();

                    if (vmBanner.Exception == null)
                    {
                        TNS.ShowSuccess(Localizer["Success_BannerDeleted"]);
                    }
                    else
                    {
                        Logger.LogError("Delete failed. {ExceptionObject}", vmBanner.ViewModelErrorText);
                        TNS.ShowError($"{Localizer["Error_BannerDeleteFailed"]}. {vmBanner.ViewModelErrorText}");
                    }
                }
                else
                {
                    Logger.LogError("Delete failed. Element not in list");
                    TNS.ShowError(Localizer["Error_BannerDeleteNotInList"]);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Delete failed.");
                TNS.ShowError($"{Localizer["Error_DeleteFailed"]}: {ex.Message}");
                // Optionally log the error
            }
            finally
            {
                StateHasChanged();
                await _bannerListGrid.RefreshDataAsync();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override async Task OnInitializedAsync()
        {
            try
            {
                await base.OnInitializedAsync();
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();
                _pagination.TotalItemCountChanged += (sender, eventArgs) => StateHasChanged();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;

                    var mainBannerListQueryPageObject = new BannerListQueryPageObject();
                    var mainJsonData = JsonConvert.SerializeObject(mainBannerListQueryPageObject);
                    await vmBannerList.RefreshAsync(() => bannerListPortal.FetchAsync(mainJsonData, ""));

                    DefineListProviderLambda();
                }

                if (successSave)
                {
                    TNS.ShowSuccess(Localizer["Success_BannersSaved"]);
                }

                if (successDelete)
                {
                    TNS.ShowSuccess(Localizer["Success_BannersDeleted"]);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"{Localizer["Error_InitializationFailed"]}: {ex.Message}");
                // Optionally log the error
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void DefineListProviderLambda()
        {
            _bannerListProvider = async req =>
            {
                try
                {
                    var bannerListQueryPageObject = new BannerListQueryPageObject()
                    {
                        Skip = req.StartIndex,
                        Take = req.Count,
                        SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName,
                        SortDirection = req.GetSortByProperties().FirstOrDefault().Direction,
                        TitleSearchTerm = _titleFilter.Trim(),
                        DescriptionSearchTerm = _descriptionFilter.Trim(),
                        IsActiveSearchTerm = getIsActiveFilterValue(_isActiveFilter)
                    };

                    var jsonData = JsonConvert.SerializeObject(bannerListQueryPageObject);
                    await vmBannerList.RefreshAsync(() => bannerListPortal.FetchAsync(jsonData, ""));
                    _totalCount = (await readOnlyBannerListTotalCount.FetchAsync(jsonData)).TotalCount;

                    StateHasChanged();

                    if (vmBannerList.Model != null)
                    {
                        return GridItemsProviderResult.From(
                            items: vmBannerList.Model.ToList(),
                            totalItemCount: _totalCount);
                    }
                    else
                    {
                        return GridItemsProviderResult.From(
                            items: (List<Banner>)[],
                            totalItemCount: 0);
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Data fetch failed.");
                    TNS.ShowError($"{Localizer["Error_DataFetchFailed"]}: {ex.Message}");
                    // Optionally log the error
                    return GridItemsProviderResult.From<Banner>(
                        items: (List<Banner>)[],
                        totalItemCount: 0);
                }
            };
        }

        private bool? getIsActiveFilterValue(string _isActiveFilter)
        {
            bool? result = null;
            switch (_isActiveFilter)
            {
                case BannerStatus.ActiveValue:
                    result = true;
                    break;
                case BannerStatus.InactiveValue:
                    result = false;
                    break;
                case BannerStatus.AllValue:
                default:
                    result = null;
                    break;
            }
            return result;
        }

        private struct BannerStatus
        {
            public const string AllValue = "All";
            public const string ActiveValue = "Active";
            public const string InactiveValue = "Inactive";
        }

        private string GetBannerStatusText(string statusValue)
        {
            return statusValue switch
            {
                BannerStatus.AllValue => Localizer["BannerStatus_All"],
                BannerStatus.ActiveValue => Localizer["BannerStatus_Active"],
                BannerStatus.InactiveValue => Localizer["BannerStatus_Inactive"],
                _ => statusValue
            };
        }
    }
}

