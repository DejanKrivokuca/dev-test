using Microsoft.AspNetCore.Components;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.Blazor.Client.Pages.Admin.Groups;
using static Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.EditGroup;
using Ignyte.MOTB.Blazor.Client.Services;
using Telerik.Blazor.Components;
using Telerik.Blazor;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section
{
    public partial class EditGroupPrivate
    {
        public string WarningMessage { get; set; } = "";

        [Parameter]
        public List<Group> Groups { get; set; } = new List<Group>();

        public TelerikNotification? NotificationReference { get; set; }

        protected override async Task OnInitializedAsync()
        {
            await StateManagerInstance.InitializeAsync();

            vmGroupPrivate.Saved += () => NavigationManagerInstance.NavigateTo("/customer/dashboard?success=true");
            vmGroupPrivate.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            await vmGroupPrivate.RefreshAsync(() => groupPrivateEditPortal.CreateAsync());
        }
        public async Task ClickSave()
        {
            vmGroupPrivate.Model.IsPublic = false;

            if (Groups.Any(group => group.ShortName == vmGroupPrivate.Model.ShortName))
            {
                WarningMessage = $"The ShortName '{vmGroupPrivate.Model.ShortName}' already exists.";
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

                await vmGroupPrivate.SaveAsync();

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
