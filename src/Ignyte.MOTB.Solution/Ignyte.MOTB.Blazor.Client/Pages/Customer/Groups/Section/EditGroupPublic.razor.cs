using Microsoft.AspNetCore.Components;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.Game;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.Blazor.Client.Services;
using Telerik.Blazor.Components;
using Telerik.Blazor;
using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section
{
    public partial class EditGroupPublic : CustomComponentBase
    {
        public List<Tournament> listTournaments = new List<Tournament>();
        public List<GameType> listGameTypes = new List<GameType>();
        public List<GroupToTournament> groupToTournament = new List<GroupToTournament>();


        [Parameter]
        public List<Group> Groups { get; set; } = new List<Group>();

        public string WarningMessage { get; set; } = "";

        public TelerikNotification? NotificationReference { get; set; }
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
            vmGroupToTournament.Model.IsPublic = true;
            if (Groups.Any(group => group.ShortName == vmGroupToTournament.Model.ShortName))
            {
                WarningMessage = $"The ShortName '{vmGroupToTournament.Model.ShortName}' already exists.";
                NotificationReference?.Show(new NotificationModel()
                {
                    Text = WarningMessage,
                    ThemeColor = ThemeConstants.Notification.ThemeColor.Error
                });
                return;
            }

            try
            {
                WarningMessage = string.Empty;

                switch (_currentOperation)
                {
                    case PageOperation.Add:
                        vmGroupToTournament.Model.CreatedBy = await GetUserName();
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
                    NotificationReference?.ShowError($"Public Group save failed: {vmGroupToTournament.ViewModelErrorText}");
                }

                Logger.LogInformation("Group and GroupToTournament saved successfully.");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error saving Group or GroupToTournament.");
                WarningMessage = "An error occurred while saving. Please try again.";
                NotificationReference?.ShowError(WarningMessage);
            }
        }
    }
}
