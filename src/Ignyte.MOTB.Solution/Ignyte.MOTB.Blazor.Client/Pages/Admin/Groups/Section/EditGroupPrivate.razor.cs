using Ignyte.MOTB.DataAccess.Groups.Query;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Groups.Section
{
    public partial class EditGroupPrivate : CustomComponentBase
    {
        private PageOperation _currentOperation = PageOperation.Edit;

        protected override async Task OnInitializedAsync()
        {
            await StateManagerInstance.InitializeAsync();

            vmGroupPrivate.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            await vmGroupPrivate.RefreshAsync(() => groupPrivateEditPortal.CreateAsync());
            _currentOperation = PageOperation.Add;
        }
        
        public async Task ClickSave()
        {
            var nameExist = await CheckIfNameExist(vmGroupPrivate.Model.Name ?? string.Empty);
            var shortNameExist = await CheckIfShortNameExist(vmGroupPrivate.Model.ShortName ?? string.Empty);

            vmGroupPrivate.Model.IsPublic = false;

            if (nameExist)
            {
                Logger.LogError("The Group Name '{GroupName}' already exists.", vmGroupPrivate.Model.Name);
                TNS.ShowError(string.Format(Localizer["Error_GroupNameDuplicate"], vmGroupPrivate.Model.Name));
                return;
            }
            if (shortNameExist)
            {
                Logger.LogError("The Group Short Name '{GroupShortName}' already exists.", vmGroupPrivate.Model.ShortName);
                TNS.ShowError(string.Format(Localizer["Error_GroupShortNameDuplicate"], vmGroupPrivate.Model.ShortName));
                return;
            }

            try
            {
                switch (_currentOperation)
                {
                    case PageOperation.Add:
                        vmGroupPrivate.Model.CreatedBy = (await GetUserId()).ToString();
                        await vmGroupPrivate.SaveAsync();
                        break;
                    case PageOperation.Edit:
                        vmGroupPrivate.Model.LastUpdatedBy = (await GetUserId()).ToString();
                        await vmGroupPrivate.SaveAsync();
                        break;
                    default:
                        break;
                }

                if (vmGroupPrivate.Exception == null)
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
                    Logger.LogError("Private Group save failed: {ExceptionObject}", vmGroupPrivate.ViewModelErrorText);
                    TNS.ShowError($"Private Group save failed: {vmGroupPrivate.ViewModelErrorText}");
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
