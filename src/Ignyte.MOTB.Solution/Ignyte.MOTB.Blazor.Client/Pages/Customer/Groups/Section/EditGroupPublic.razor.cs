using Ignyte.MOTB.BusinessLayer.GameTypes;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.Groups.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Ignyte.TournamentBracket.Blazor;

using Microsoft.AspNetCore.Components;

using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section
{
    public partial class EditGroupPublic : CustomComponentBase
    {
        public string WarningMessage { get; set; } = "";

        public List<Tournament> listTournaments = new List<Tournament>();
        public List<GameType> listGameTypes = new List<GameType>();
        public List<GroupToTournament> groupToTournament = new List<GroupToTournament>();

        private PageOperation _currentOperation = PageOperation.Edit;

        private string _renderMode = "unknown";

        private async Task DeleteGroup(Guid? key)
        {
            if (key == null) return;
            vmGroupToTournament.Model.Delete();
            await vmGroupToTournament.SaveAsync();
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
            }

            return Task.CompletedTask;
        }

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            vmGroupToTournament.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            listTournaments = (await tournamentListPortal.FetchAsync()).ToList();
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

        public async Task ClickSave()
        {
            var shortNameExist = await CheckIfShortNameExist(vmGroupToTournament.Model.ShortName ?? string.Empty);

            vmGroupToTournament.Model.IsPublic = true;
            if (shortNameExist)
            {
                WarningMessage = $"The '{vmGroupToTournament.Model.ShortName}' already exists.";
                TNS.ShowError(WarningMessage);
                Logger.LogError("The '{GroupShortName}' already exists.", vmGroupToTournament.Model.ShortName);
                return;
            }

            try
            {
                WarningMessage = string.Empty;

                switch (_currentOperation)
                {
                    case PageOperation.Add:
                        vmGroupToTournament.Model.CreatedBy = await GetUserName();
                        vmGroupToTournament.Model.EntryPaymentMethod = string.Empty;
                        vmGroupToTournament.Model.EntryPrice = 0.00m;
                        await vmGroupToTournament.SaveAsync();
                        break;
                    case PageOperation.Edit:
                        vmGroupToTournament.Model.LastUpdatedBy = await GetUserName();
                        await vmGroupToTournament.SaveAsync();
                        break;
                    default:
                        break;
                }

                if (vmGroupToTournament.Exception == null)
                {
                    NavigationManagerInstance
                    .NavigateTo(
                        NavigationManagerInstance
                            .GetUriWithQueryParameters($"/customer/dashboard",
                                new Dictionary<string, object?>
                                {
                                    ["successSave"] = true
                                }));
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
    }
}
