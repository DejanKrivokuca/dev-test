using Ignyte.MOTB.BusinessLayer.GameTypes;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.Groups.Query;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Groups.Section
{
    public partial class EditGroupPublic : CustomComponentBase
    {
        public List<Tournament> listTournaments = new List<Tournament>();
        public List<GameType> listGameTypes = new List<GameType>();

        private PageOperation _currentOperation = PageOperation.Edit;

        private async Task DeleteGroup(Guid? key)
        {
            if (key == null) return;
            vmGroupToTournament.Model.Delete();
            await vmGroupToTournament.SaveAsync();
        }

        protected override async Task OnInitializedAsync()
        {
            vmGroupToTournament.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            listTournaments = (await tournamentListPortal.FetchAsync()).ToList();
            listGameTypes = (await gameTypeListPortal.FetchAsync()).ToList();

            await vmGroupToTournament.RefreshAsync(() => groupToTournamentPortal.CreateAsync());
            _currentOperation = PageOperation.Add;
        }

        public async Task ClickSave()
        {
            var nameExist = await CheckIfNameExist(vmGroupToTournament.Model.Name ?? string.Empty);
            var shortNameExist = await CheckIfShortNameExist(vmGroupToTournament.Model.ShortName ?? string.Empty);

            vmGroupToTournament.Model.IsPublic = true;
            if (nameExist)
            {
                Logger.LogError("The Group Name '{GroupName}' already exists.", vmGroupToTournament.Model.Name);
                TNS.ShowError(string.Format(Localizer["Error_GroupNameDuplicate"], vmGroupToTournament.Model.Name));
                return;
            }
            if (shortNameExist)
            {
                Logger.LogError("The Group Short Name '{GroupShortName}' already exists.", vmGroupToTournament.Model.ShortName);
                TNS.ShowError(string.Format(Localizer["Error_GroupShortNameDuplicate"], vmGroupToTournament.Model.ShortName));
                return;
            }

            try
            {
                switch (_currentOperation)
                {
                    case PageOperation.Add:
                        vmGroupToTournament.Model.CreatedBy = (await GetUserId()).ToString();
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
                    NavigationManagerInstance
                    .NavigateTo(
                        NavigationManagerInstance
                            .GetUriWithQueryParameters($"/administrator/groups",
                                new Dictionary<string, object?>
                                {
                                    ["successSave"] = true
                                }));
                }
                else
                {
                    Logger.LogError("Public Group save failed: {ExceptionObject}", vmGroupToTournament.ViewModelErrorText);
                    TNS.ShowError($"Public Group save failed: {vmGroupToTournament.ViewModelErrorText}");
                }

                Logger.LogInformation("Group and GroupToTournament saved successfully.");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error saving Group or GroupToTournament.");
                TNS.ShowError("An error occurred while saving. Please try again.");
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
