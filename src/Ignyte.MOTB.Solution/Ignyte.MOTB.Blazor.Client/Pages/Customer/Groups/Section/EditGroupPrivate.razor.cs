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

        public HttpClient Http { get; set; }

        private string SelectedPricing { get; set; } = "free";


        private List<SubscriptionOption> _subscriptionOptions;

        public EditGroupPrivate()
        {
            _subscriptionOptions = [];

            this.Http = new HttpClient();
        }

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            await StateManagerInstance.InitializeAsync();

            _subscriptionOptions = new List<SubscriptionOption>
            {
                new SubscriptionOption
                {
                    SubscriptionType = Constants.StripeExtensions.Type.Free,
                    MembersUpTo = GroupMaxFreeMembers,
                    Price = await GetPriceForStripePlan()
                },
                new SubscriptionOption
                {
                    SubscriptionType = Constants.StripeExtensions.Type.Standard,
                    MembersUpTo = GroupMaxStandardSubscriptionMembers,
                    Price =  await GetPriceForStripePlan(StripePlanStandardYearlySubscription)
                }
            };

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            vmGroupPrivate.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            await vmGroupPrivate.RefreshAsync(() => groupPrivateEditPortal.CreateAsync());
            _currentOperation = PageOperation.Add;
        }

        /// <summary>
        /// Get the price for the subscription plan
        /// </summary>
        /// <param name="stripePlanKey"></param>
        /// <returns></returns>
        /// <exception cref="ApplicationException"></exception>
        private async Task<MarkupString> GetPriceForStripePlan(Guid? stripePlanKey = null)
        {
            try
            {
                if (stripePlanKey == null)
                {
                    return
                        $"<h5>{Constants.StripeExtensions.Type.Free.ToPascalCase()}</h5>".AsMarkup();
                }

                Price? stripePlanPrice = null;
                var stripePlan = await stripePlanPortal.FetchAsync(stripePlanKey);

                if (stripePlan == null)
                {
                    Logger.LogError("Failed to fetch stripe plan data");
                    TNS.ShowError($"Failed to fetch stripe plan data");
                    return Constants.StripeExtensions.StripePlanNotAvailable.AsMarkup();
                }

                await InvokeAsync(async () =>
                {
                    var response =
                        await Http.GetAsync(
                            $"{NavigationManagerInstance.BaseUri}api/stripe/price/{stripePlan.StripeKey}");

                    if (response.IsSuccessStatusCode)
                    {
                        stripePlanPrice =
                            JsonConvert.DeserializeObject<Price>(await response.Content.ReadAsStringAsync());
                    }
                    else
                    {
                        // Handle failure (e.g., show an error message)
                        var error = await response.Content.ReadAsStringAsync();
                        throw new ApplicationException($"Error sending invite: {error}");
                    }

                });

                if (stripePlanPrice == null) return Constants.StripeExtensions.Type.Free.ToPascalCase().AsMarkup();


                // use your new extension here:
                var currencySign = stripePlanPrice.Currency.ToCurrencySign();
                var amountDecimal = stripePlanPrice.UnitAmountDecimal / 100;

                if (stripePlanKey == StripePlanStandardPerTournamentFee)
                {
                    return
                        $"<h5><sup><span class=\"sup-text\">{currencySign}</span></sup>{amountDecimal}/<sub><span class=\"sub-text\">Tournament</span></sub></h5>".AsMarkup();

                }
                else
                {
                    return
                        $"<h5><sup><span class=\"sup-text\">{currencySign}</span></sup>{amountDecimal}/<sub><span class=\"sub-text\">Year</span></sub></h5>".AsMarkup();
                }

            }
            catch (Exception ex)
            {
                Logger.LogError("Failed to fetch group data.{ExceptionObject}", ex);
                TNS.ShowError($"Failed to fetch stripe plan data {ex.Message}");
                return Constants.StripeExtensions.StripePlanNotAvailable.AsMarkup();
            }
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
                    NavigateOnGroupCreate();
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

        /// <summary>
        /// 
        /// </summary>
        private void NavigateOnGroupCreate()
        {
            switch (SelectedPricing)
            {
                case Constants.StripeExtensions.Type.Free:
                    // free → just go to dashboard
                    NavigationManagerInstance
                        .NavigateTo(
                            NavigationManagerInstance
                                .GetUriWithQueryParameters($"/customer/dashboard",
                                    new Dictionary<string, object?>
                                    {
                                        ["successSave"] = true
                                    }));
                    break;

                case Constants.StripeExtensions.Type.PerTournamentFee:
                    // standard → tournament‐level checkout
                    NavigationManagerInstance
                        .NavigateTo($"/customer/stripePaymentStandardPerTournament/{vmGroupPrivate.Model.Key}");
                    break;

                case Constants.StripeExtensions.Type.Standard:
                    // standard → tournament‐level checkout
                    NavigationManagerInstance
                        .NavigateTo($"/customer/stripePaymentStandard/{vmGroupPrivate.Model.Key}");
                    break;

                case Constants.StripeExtensions.Type.Extended:
                    // extended → yearly checkout
                    NavigationManagerInstance
                        .NavigateTo($"/customer/stripePaymentExtended/{vmGroupPrivate.Model.Key}");
                    break;
            }
        }

        private void CheckSelected()
        {
            Console.WriteLine(SelectedPricing);
        }
    }

    public class SubscriptionOption
    {
        public string? SubscriptionType { get; set; }
        public int MembersUpTo { get; set; }
        public MarkupString? Price { get; set; }
    }
}
