using Ignyte.MOTB.BusinessLayer.GameTypes;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.Groups.Query;
using Ignyte.MOTB.DataAccess.Settings.Model;
using Ignyte.MOTB.DataAccess.Tournaments.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section
{
    public partial class EditGroupPublic : CustomComponentBase
    {
        public string WarningMessage { get; set; } = "";

        public List<Tournament> listTournaments = new List<Tournament>();
        public List<GameType> listGameTypes = new List<GameType>();
        public List<GroupToTournament> groupToTournament = new List<GroupToTournament>();

        private PageOperation _currentOperation = PageOperation.Edit;

        private bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        private async Task DeleteGroup(Guid? key)
        {
            if (key == null) return;
            try
            {
                vmGroupToTournament.Model.Delete();
                await vmGroupToTournament.SaveAsync();

                if (vmGroupToTournament.Exception == null)
                {
                    NavigationManagerInstance
                        .NavigateTo(
                            NavigationManagerInstance
                                .GetUriWithQueryParameters($"/administrator/dashboard",
                                    new Dictionary<string, object?>
                                    {
                                        ["successDelete"] = true
                                    }));
                }
                else
                {
                    Logger.LogError("Country delete failed: {ExceptionObject}", vmGroupToTournament.Exception.Message);
                    TNS.ShowError($"Country delete failed: {vmGroupToTournament.ViewModelErrorText}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Country delete failed: {ExceptionObject}", ex.Message);
                TNS.ShowError($"Country delete failed: {ex.Message}");
            }
        }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                await base.OnInitializedAsync();
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();

                vmGroupToTournament.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;

                    var tournamentListQueryPageObject = new TournamentListQueryPageObject()
                    {
                        IsNotStartedSearchTerm = true
                    };
                    var tournamentListJsonData = JsonConvert.SerializeObject(tournamentListQueryPageObject);
                    listTournaments = (await tournamentListPortal.FetchAsync(tournamentListJsonData, "")).ToList();
                    listGameTypes = (await gameTypeListPortal.FetchAsync()).ToList();

                    await vmGroupToTournament.RefreshAsync(() => groupToTournamentPortal.CreateAsync());

                    //This is only for create new group
                    vmGroupToTournament.Model.EntryPaymentMethod = string.Empty;
                    vmGroupToTournament.Model.EntryPrice = 0.00m;
                    vmGroupToTournament.Model.MaxEntriesPerPlayer = 1;
                    vmGroupToTournament.Model.IncludesPrizePool = false;
                    //

                    _currentOperation = PageOperation.Add;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"Initialization failed: {ex.Message}");
                // Optionally log the error
            }
        }

        public async Task ClickSave()
        {
            var nameExist = await CheckIfNameExist(vmGroupToTournament.Model.Name ?? string.Empty);
            var shortNameExist = await CheckIfShortNameExist(vmGroupToTournament.Model.ShortName ?? string.Empty);

            vmGroupToTournament.Model.IsPublic = true;
            if (nameExist)
            {
                WarningMessage = string.Format(Localizer["Error_GroupNameDuplicate"], vmGroupToTournament.Model.Name);
                TNS.ShowError(WarningMessage);
                Logger.LogError("The Group Name '{GroupName}' already exists.", vmGroupToTournament.Model.Name);
                return;
            }
            if (shortNameExist)
            {
                WarningMessage = string.Format(Localizer["Error_GroupShortNameDuplicate"], vmGroupToTournament.Model.ShortName);
                TNS.ShowError(WarningMessage);
                Logger.LogError("The Group Short Name '{GroupShortName}' already exists.", vmGroupToTournament.Model.ShortName);
                return;
            }

            try
            {
                WarningMessage = string.Empty;

                switch (_currentOperation)
                {
                    case PageOperation.Add:
                        vmGroupToTournament.Model.CreatedBy = (await GetUserId()).ToString();
                        vmGroupToTournament.Model.EntryPaymentMethod = string.Empty;
                        vmGroupToTournament.Model.EntryPrice = 0.00m;
                        await vmGroupToTournament.SaveAsync();
                        break;
                    case PageOperation.Edit:
                        vmGroupToTournament.Model.LastUpdatedBy = (await GetUserId()).ToString();
                        await vmGroupToTournament.SaveAsync();
                        break;
                    default:
                        break;
                }

                if (vmGroupToTournament.Exception == null)
                {
                    await GroupSaveNavigator(_currentOperation);
                }
                else
                {
                    TNS.ShowError($"Public Group save failed: {vmGroupToTournament.ViewModelErrorText}");
                    Logger.LogError("Public Group save failed: {ViewModelErrorText}", vmGroupToTournament.ViewModelErrorText);
                }

                Logger.LogInformation("Group and GroupToTournament saved successfully.");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error saving Group or GroupToTournament.");
                WarningMessage = "An error occurred while saving. Please try again.";
                TNS.ShowError(WarningMessage);
            }
        }

        private async Task GroupSaveNavigator(PageOperation currentOperation)
        {
            switch (currentOperation)
            {
                case PageOperation.Add:
                    await vmGroupToTournament.RefreshAsync(() => groupToTournamentPortal.FetchAsync(vmGroupToTournament.Model.Key));
                    NavigationManagerInstance.NavigateTo(
                        NavigationManagerInstance.GetUriWithQueryParameters($"/customer/editgroup/{vmGroupToTournament.Model.TGroupKey}",
                            new Dictionary<string, object?>
                            {
                                ["successCreate"] = true
                            })
                    );
                    break;
                case PageOperation.Edit:
                default:
                    NavigationManagerInstance.NavigateTo(
                        NavigationManagerInstance.GetUriWithQueryParameters($"/customer/dashboard",
                            new Dictionary<string, object?>
                            {
                                ["successSave"] = true
                            })
                    );
                    break;
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="shortName"></param>
        /// <returns></returns>
        private async Task<bool> CheckIfShortNameExist(string shortName)
        {
            var groupListQueryPageObject = new GroupListQueryPageObject()
            {
                Skip = 0,
                Take = int.MaxValue,
                ShortNameExactSearchTerm = shortName,
            };

            string jsonData = JsonConvert.SerializeObject(groupListQueryPageObject);
            var totalCount = (await readOnlyGroupListTotalCountPortal.FetchAsync(jsonData)).TotalCount;
            return totalCount > 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private async Task<bool> CheckIfNameExist(string name)
        {
            var groupListQueryPageObject = new GroupListQueryPageObject()
            {
                Skip = 0,
                Take = int.MaxValue,
                NameExactSearchTerm = name,
            };

            string jsonData = JsonConvert.SerializeObject(groupListQueryPageObject);
            var totalCount = (await readOnlyGroupListTotalCountPortal.FetchAsync(jsonData)).TotalCount;
            return totalCount > 0;
        }
    }
}