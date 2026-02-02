using Ignyte.MOTB.DataAccess.Groups.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Newtonsoft.Json;
using System.Security.Claims;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Dashboard
{
    public partial class Dashboard : CustomComponentBase
    {
        [Parameter]
        [SupplyParameterFromQuery(Name = "successSave")]
        public bool SuccessSave { get; set; } = false;

        [Parameter]
        [SupplyParameterFromQuery(Name = "successDelete")]
        public bool SuccessDelete { get; set; } = false;


        [Parameter]
        [SupplyParameterFromQuery(Name = "paymentCancelled")]
        public bool PaymentCancelled { get; set; } = false;

        private AuthenticationState authState = null!;
        private string _renderMode = "unknown";
        private Guid currentUserId = Guid.Empty;
        private bool IsInteractive { get; set; }

        private string GetClaim(string claimType)
        {
            var claimContent = "N/A";
            try
            {
                claimContent = authState.User.FindFirst(claimType)?.Value ?? "N/A";
            }
            catch (Exception ex)
            {
                Logger.LogError("Failed to get claim {ExceptionObject}", ex.Message);
                TNS.ShowError($"Failed to get claim {ex.Message}");
            }

            return claimContent;
        }

        private IEnumerable<string> GetRoles()
        {
            var roles = Enumerable.Empty<string>();
            try
            {
                roles = authState.User.FindAll(ClaimTypes.Role).Select(c => c.Value);
            }
            catch (Exception ex)
            {
                Logger.LogError("Failed to get roles {ExceptionObject}", ex.Message);
                TNS.ShowError($"Failed to get roles {ex.Message}");
            }

            return roles;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override async Task OnInitializedAsync()
        {
            try
            {
                await base.OnInitializedAsync();
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();
                authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;

                    currentUserId = await GetUserId();
                    Logger.LogInformation("User {CurrentUserId} accessed dashboard.", currentUserId);
                    await LoadGroups(string.Empty);

                    if (SuccessSave)
                    {
                        TNS.ShowSuccess("Successfully saved group");
                    }

                    if (SuccessDelete)
                    {
                        TNS.ShowSuccess("Successfully delete group");
                    }

                    if (PaymentCancelled)
                    {
                        TNS.ShowInfo("Did not create group, payment process cancelled");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"Initialization failed: {ex.Message}");
                // Optionally log the error
            }
        }

        private async Task LoadGroups(string searchTerm)
        {
            var currentUserId = await GetUserId();
            var mainCriteria = new GroupListQueryPageObject()
            {
                Take = Int32.MaxValue,
                Skip = 0,
                NameSearchTerm = searchTerm,
                UserIdSearchTerm = currentUserId,
                IsOfficialSearchTerm = GroupListQueryPageObject.OfficialFilter.NonOfficial
            };

            string mainJsonData = JsonConvert.SerializeObject(mainCriteria);
            await vm.RefreshAsync(() => groupListPortal.FetchAsync(mainJsonData, ""));

            //await vm.RefreshAsync(() => groupListPortal.FetchAsync(currentUserId));
        }

        public static string GetOrdinal(int number)
        {
            if (number == 0)
            {
                return "N/A";
            }

            if (number % 100 >= 11 && number % 100 <= 13)
            {
                return $"{number}th";
            }

            return (number % 10) switch
            {
                1 => $"{number}st",
                2 => $"{number}nd",
                3 => $"{number}rd",
                _ => $"{number}th"
            };
        }

        private const int TimerValue = 300;
        private Timer? timerGroupSearchByName;

        private void GroupSearchByNameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            timerGroupSearchByName?.Dispose();
            timerGroupSearchByName = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    await LoadGroups((string)e.Value);
                    StateHasChanged();
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

    }
}
