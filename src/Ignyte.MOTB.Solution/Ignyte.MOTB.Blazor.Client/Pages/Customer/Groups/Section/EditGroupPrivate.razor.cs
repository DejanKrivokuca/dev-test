using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;

using Newtonsoft.Json;
using Stripe;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section
{
    public partial class EditGroupPrivate : CustomComponentBase
    {
        public string WarningMessage { get; set; } = "";

        private string _renderMode = "unknown";

        [Parameter]
        public List<Group> Groups { get; set; } = new List<Group>();

        private PageOperation _currentOperation = PageOperation.Edit;
        private Price? _subscriptionPrice;
        public HttpClient Http { get; set; }

        public EditGroupPrivate()
        {
            this.Http = new HttpClient();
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
            await StateManagerInstance.InitializeAsync();

            vmGroupPrivate.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            await vmGroupPrivate.RefreshAsync(() => groupPrivateEditPortal.CreateAsync());
            _currentOperation = PageOperation.Add;

            await vmStripePlan.RefreshAsync(() => stripePlanPortal.FetchAsync(StripePlanYearlySubscription));
            if (vmStripePlan.Exception != null)
            {
                Logger.LogError(vmStripePlan.Exception, "Failed to fetch group data.");
                TNS.ShowError($"Failed to fetch stripe plan data: {vmStripePlan.Exception.Message}");
                return;
            }

            await InvokeAsync(async () =>
            {
                var response = await Http.GetAsync($"{NavigationManagerInstance.BaseUri}api/stripe/price/{vmStripePlan.Model.StripeKey}");

                if (response.IsSuccessStatusCode)
                {
                    _subscriptionPrice = JsonConvert.DeserializeObject<Price>(await response.Content.ReadAsStringAsync());

                    StateHasChanged();
                }
                else
                {
                    // Handle failure (e.g., show an error message)
                    var error = await response.Content.ReadAsStringAsync();
                    throw new ApplicationException($"Error sending invite: {error}");
                }

            });
        }

        public async Task ClickSave()
        {
            vmGroupPrivate.Model.IsPublic = false;

            if (Groups.Any(group => group.ShortName == vmGroupPrivate.Model.ShortName))
            {
                WarningMessage = $"The ShortName '{vmGroupPrivate.Model.ShortName}' already exists.";
                TNS.ShowError(WarningMessage);
                Logger.LogError("The ShortName '{ExceptionObject}' already exists.", vmGroupPrivate.Model.ShortName);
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

                if (vmGroupPrivate.Exception == null && _currentOperation == PageOperation.Add)
                {
                    NavigationManagerInstance
                        .NavigateTo($"/customer/stripePayment/{vmGroupPrivate.Model.Key}");

                } 
                else if (vmGroupPrivate.Exception == null && _currentOperation == PageOperation.Edit)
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
                    Logger.LogError("Private Group save failed: '{ExceptionObject}'", vmGroupPrivate.ViewModelErrorText);
                    TNS.ShowError($"Private Group save failed: {vmGroupPrivate.ViewModelErrorText}");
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
    }
}
