using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Telerik.Blazor;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section
{
    public partial class EditGroupPrivate : CustomComponentBase
    {
        public string WarningMessage { get; set; } = "";

        [Parameter]
        public List<Group> Groups { get; set; } = new List<Group>();

        public TelerikNotification? NotificationReference { get; set; }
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

                switch (_currentOperation)
                {
                    case PageOperation.Add:
                        vmGroupPrivate.Model.CreatedBy = await GetUserName();
                        await vmGroupPrivate.SaveAsync();
                        break;
                    case PageOperation.Edit:
                        vmGroupPrivate.Model.LastUpdatedBy = await GetUserName();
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
                            .GetUriWithQueryParameters($"/customer/dashboard",
                                new Dictionary<string, object?>
                                {
                                    ["successSave"] = true
                                }));
                }
                else
                {
                    NotificationReference?.ShowError($"Private Group save failed: {vmGroupPrivate.ViewModelErrorText}");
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
