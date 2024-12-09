using Microsoft.AspNetCore.Components;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.Game;
using Ignyte.MOTB.BusinessLayer.GroupToTournament;

using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.Blazor.Client.Services;
using Telerik.Blazor.Components;
using Telerik.Blazor;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section
{
    public partial class EditGroupPublic
    {
        public List<Tournament> listTournaments = new List<Tournament>();
        public List<GameType> listGameTypes = new List<GameType>();
        public List<GroupToTournament> groupToTournament = new List<GroupToTournament>();


        [Parameter]
        public List<Group> Groups { get; set; } = new List<Group>();

        public string WarningMessage { get; set; } = "";

        public TelerikNotification? NotificationReference { get; set; }

        private async Task DeleteGroup(Guid? key)
        {
            if (key == null) return;
            vmGroupToTournament.Model.Delete();
            await vmGroupToTournament.SaveAsync();
        }

        protected override async Task OnInitializedAsync()
        {

            vmGroupToTournament.Saved += () => NavigationManagerInstance.NavigateTo("/customer/dashboard?success=true");
            vmGroupToTournament.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            listTournaments = (await tournamentListPortal.FetchAsync()).ToList();
            listGameTypes = (await gameTypeListPortal.FetchAsync()).ToList();

            await vmGroupToTournament.RefreshAsync(() => groupToTournamentPortal.CreateAsync());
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

                await vmGroupToTournament.SaveAsync();

                Logger.LogInformation("Group and GroupToTournament saved successfully.");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error saving Group or GroupToTournament.");
                WarningMessage = "An error occurred while saving. Please try again.";
                NotificationReference?.Show(new NotificationModel()
                {
                    Text = WarningMessage,
                    ThemeColor = ThemeConstants.Notification.ThemeColor.Error
                });
            }
        }
    }
}
