using Csla.Blazor;

using Ignyte.MOTB.Blazor.Client.Components;
using Ignyte.MOTB.DataAccess.Groups.Query;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;

using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section
{
    public partial class EditGroupPrivate : CustomComponentBase
    {
        public string WarningMessage { get; set; } = "";

        private string _renderMode = "unknown";

        private PageOperation _currentOperation = PageOperation.Edit;
        private bool _validSelection;

        private string? SelectedPricing { get; set; }
        private PricingOptionsCreateEditComponent? PricingRef { get; set; }

        public EditGroupPrivate()
        {
        }

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            vmGroupPrivate.ModelPropertyChanged += async (s, e) =>
            {
                await InvokeAsync(StateHasChanged);
            };
            
            vmGroupPrivateJoinToTournament.ModelPropertyChanged += async (s, e) =>
            {
                await InvokeAsync(StateHasChanged);
            };

            await vmGroupPrivate.RefreshAsync(() => groupPrivateEditPortal.CreateAsync());
            await vmGroupPrivateJoinToTournament.RefreshAsync(() => groupPrivateJoinToTournamentPortal.CreateAsync());
            _currentOperation = PageOperation.Add;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task ClickSave()
        {
            if (SelectedPricing == Constants.StripeExtensions.Type.PerTournamentPerGameTypeFee)
            {
                var nameExist = await CheckIfNameExist(vmGroupPrivateJoinToTournament.Model.Name ?? string.Empty);
                var shortNameExist = await CheckIfShortNameExist(vmGroupPrivateJoinToTournament.Model.ShortName ?? string.Empty);

                vmGroupPrivateJoinToTournament.Model.IsPublic = false;
                if (nameExist)
                {
                    WarningMessage = string.Format(Localizer["Error_GroupNameDuplicate"], vmGroupPrivateJoinToTournament.Model.Name);
                    TNS.ShowError(WarningMessage);
                    Logger.LogError("The Group Name '{GroupName}' already exists.", vmGroupPrivateJoinToTournament.Model.Name);
                    return;
                }
                if (shortNameExist)
                {
                    WarningMessage = string.Format(Localizer["Error_GroupShortNameDuplicate"], vmGroupPrivateJoinToTournament.Model.ShortName);
                    TNS.ShowError(WarningMessage);
                    Logger.LogError("The Group Short Name '{GroupShortName}' already exists.", vmGroupPrivateJoinToTournament.Model.ShortName);
                    return;
                }
            }
            else
            {
                var nameExist = await CheckIfNameExist(vmGroupPrivate.Model.Name ?? string.Empty);
                var shortNameExist = await CheckIfShortNameExist(vmGroupPrivate.Model.ShortName ?? string.Empty);

                vmGroupPrivate.Model.IsPublic = false;

                if (nameExist)
                {
                    WarningMessage = string.Format(Localizer["Error_GroupNameDuplicate"], vmGroupPrivate.Model.Name);
                    TNS.ShowError(WarningMessage);
                    Logger.LogError("The Group Name '{GroupName}' already exists.", vmGroupPrivate.Model.Name);
                    return;
                }
                if (shortNameExist)
                {
                    WarningMessage = string.Format(Localizer["Error_GroupShortNameDuplicate"], vmGroupPrivate.Model.ShortName);
                    TNS.ShowError(WarningMessage);
                    Logger.LogError("The Group Short Name '{GroupShortName}' already exists.", vmGroupPrivate.Model.ShortName);
                    return;
                }
            }

            try
            {
                WarningMessage = string.Empty;

                switch (_currentOperation)
                {
                    case PageOperation.Add:
                        // For paid pricing types (Unlimited, PerTournamentFee), we don't save here.
                        // Group will be created in the Stripe webhook after successful payment.
                        // For FREE pricing, we must save now since there's no payment/webhook.
                        if (SelectedPricing == Constants.StripeExtensions.Type.Free)
                        {
                            vmGroupPrivate.Model.CreatedBy = (await GetUserId()).ToString();
                            await vmGroupPrivate.SaveAsync();
                        }
                        break;
                    case PageOperation.Edit:
                        vmGroupPrivate.Model.LastUpdatedBy = (await GetUserId()).ToString();
                        await vmGroupPrivate.SaveAsync();
                        break;
                    default:
                        break;
                }

                if ((vmGroupPrivate.Exception == null || vmGroupPrivateJoinToTournament.Exception == null) &&
                    _currentOperation == PageOperation.Add)
                {
                    NavigateOnGroupCreate();
                }
                else if ((vmGroupPrivate.Exception == null || vmGroupPrivateJoinToTournament.Exception == null) &&
                         _currentOperation == PageOperation.Edit)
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
                    Logger.LogError("Private Group save failed: '{ExceptionObject}'",
                        vmGroupPrivate.ViewModelErrorText);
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

        /// <summary>
        ///
        /// </summary>
        private void NavigateOnGroupCreate()
        {
            switch (SelectedPricing)
            {
                case Constants.StripeExtensions.Type.Free:
                    // free → go to the created group dashboard
                    NavigationManagerInstance
                        .NavigateTo(
                            NavigationManagerInstance
                                .GetUriWithQueryParameters($"/customer/editgroup/{vmGroupPrivate.Model.Key}",
                                    new Dictionary<string, object?>
                                    {
                                        ["successCreate"] = true
                                    }));
                    break;

                case Constants.StripeExtensions.Type.PerTournamentPerGameTypeFee:
                    // per-tournament-per-game-type-fee → checkout with group data for creation in webhook
                    {
                        var groupData = vmGroupPrivateJoinToTournament.Model;
                        var perTournamentPerGameTypeData = new PaymentSessionData
                        {
                            Type = PaymentDataType.TournamentPerGameType,
                            Operation = Constants.StripeExtensions.GroupOperations.Create,
                            GroupName = groupData.Name,
                            ShortGroupName = groupData.ShortName,
                            TournamentId = groupData.TTournamentKey,
                            GameTypeKey = groupData.TGameTypeKey,
                            MaxEntriesPerPlayer = groupData.MaxEntriesPerPlayer
                        };
                        var perTournamentPerGameTypeToken = PaymentTokenHelper.Encode(perTournamentPerGameTypeData);
                        NavigationManagerInstance.NavigateTo($"/customer/stripePayment/PerTournamentPerGameType?d={perTournamentPerGameTypeToken}");
                    }
                    break;

                case Constants.StripeExtensions.Type.Unlimited:
                    // standard subscription → checkout with group name and short name (create route)
                    var subscriptionData = new PaymentSessionData
                    {
                        Type = PaymentDataType.Subscription,
                        Operation = Constants.StripeExtensions.GroupOperations.Create,
                        GroupName = vmGroupPrivate.Model.Name,
                        ShortGroupName = vmGroupPrivate.Model.ShortName
                    };
                    var subscriptionToken = PaymentTokenHelper.Encode(subscriptionData);
                    NavigationManagerInstance.NavigateTo($"/customer/stripePayment/Subscription?d={subscriptionToken}");
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pricingModel"></param>
        /// <returns></returns>
        private void OnPricingChanged(string pricingModel)
        {
            if ( pricingModel == Constants.StripeExtensions.Type.PerTournamentPerGameTypeFee)
            {
                if (vmGroupPrivateJoinToTournament.Model != null &&  SelectedPricing != Constants.StripeExtensions.Type.PerTournamentPerGameTypeFee)
                {
                    vmGroupPrivateJoinToTournament.Model.Name = vmGroupPrivate.Model.Name;
                    vmGroupPrivateJoinToTournament.Model.ShortName = vmGroupPrivate.Model.ShortName;
                }
            }
            else
            {
                if (vmGroupPrivate.Model != null &&
                    SelectedPricing != Constants.StripeExtensions.Type.Unlimited &&
                    SelectedPricing != Constants.StripeExtensions.Type.Free)
                {
                    vmGroupPrivate.Model.Name = vmGroupPrivateJoinToTournament.Model.Name;
                    vmGroupPrivate.Model.ShortName = vmGroupPrivateJoinToTournament.Model.ShortName;
                }
            }

            SelectedPricing = pricingModel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="validSelectionState"></param>
        private void OnValidSelectionChanged(bool validSelectionState)
        {
            _validSelection = validSelectionState;
            if (validSelectionState)
            {
                vmGroupPrivateJoinToTournament.Model.TTournamentKey = PricingRef?.SelectedTournamentKey ?? Guid.Empty;
                vmGroupPrivateJoinToTournament.Model.TGameTypeKey = PricingRef?.SelectedGameTypeKey ?? Guid.Empty;
                vmGroupPrivateJoinToTournament.Model.MaxEntriesPerPlayer = PricingRef?.MaxEntriesPerPlayer ?? 1;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private bool ClickSaveDisabled()
        {
            var isDisabled = true;

            switch (SelectedPricing)
            {
                case Constants.StripeExtensions.Type.PerTournamentPerGameTypeFee:
                    isDisabled = !(_validSelection && vmGroupPrivateJoinToTournament.Model.IsSavable);
                    break;
                case Constants.StripeExtensions.Type.Unlimited:
                case Constants.StripeExtensions.Type.Free:
                    isDisabled = !(vmGroupPrivate.Model.IsSavable);
                    break;
                default:
                    isDisabled = true;
                    break;
            }

            return isDisabled;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private IPropertyInfo GetGroupNameParameter()
        {
            if (SelectedPricing == Constants.StripeExtensions.Type.PerTournamentPerGameTypeFee)
            {
                return vmGroupPrivateJoinToTournament.GetPropertyInfo(() => vmGroupPrivateJoinToTournament.Model.Name);
            }
            else
            {
                return vmGroupPrivate.GetPropertyInfo(() => vmGroupPrivate.Model.Name);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private IPropertyInfo GetGroupShortNameParameter()
        {
            if (SelectedPricing == Constants.StripeExtensions.Type.PerTournamentPerGameTypeFee)
            {
                return vmGroupPrivateJoinToTournament.GetPropertyInfo(() => vmGroupPrivateJoinToTournament.Model.ShortName);
            }
            else
            {
                return vmGroupPrivate.GetPropertyInfo(() => vmGroupPrivate.Model.ShortName);
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetGroupShortName()
        {
            if (SelectedPricing == Constants.StripeExtensions.Type.PerTournamentPerGameTypeFee)
            {
                return vmGroupPrivateJoinToTournament.Model.ShortName ?? string.Empty;
            }
            else
            {
                return vmGroupPrivate.Model.ShortName ?? string.Empty;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetCancelButtonName()
        {
            string returnValue;
            if (SelectedPricing == Constants.StripeExtensions.Type.Free)
            {
                returnValue = Localizer["Button_BackToGroups"];
            }
            else
            {
                returnValue = Localizer["Button_Cancel"];
            }

            return returnValue;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetPayButtonName()
        {
            string returnValue;
            if (SelectedPricing == Constants.StripeExtensions.Type.Free)
            {
                returnValue = Localizer["Customer_Button_SaveGroup"];
            }
            else
            {
                returnValue = Localizer["Button_Pay"];
            }

            return returnValue;
        }
    }
}
