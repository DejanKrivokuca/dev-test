using Ignyte.MOTB.BusinessLayer.Settings;
using Ignyte.MOTB.DataAccess.Settings.Query;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Security.Claims;

namespace Ignyte.MOTB.RazorComponents.SharedClasses
{
    public abstract class CustomComponentBase : ComponentBase
    {
        [Inject]
        protected Csla.Blazor.ViewModel<SettingList> settingListViewModel { get; set; } = default!;

        [Inject]
        protected Csla.IDataPortal<SettingList> settingListPortal { get; set; } = default!;

        [Inject]
        protected ILogger<CustomComponentBase> CustomComponentBaseLogger { get; set; } = default!;

        public bool ShowRenderMode { get; private set; }
        public int PlayersCountOnGroupCreate { get; private set; }
        public int ExtendPlayersCountInGroup { get; private set; }
        public bool ShowStatsTab { get; private set; }
        public string StripeGroupSubscriptionPrice { get; private set; } = string.Empty;

        public Guid? StripePlanYearlySubscription { get; set; }

        public MOTBEnvironment Environment { get; private set; }

        public enum MOTBEnvironment
        {
            Motb, BracketTeam
        }

        public string EnvironmentPath { get; private set; } = string.Empty;
        public string EnvironmentTitle { get; private set; } = string.Empty;

        public CustomComponentBase()
        {
            Environment = MOTBEnvironment.Motb;
            switch (Environment)
            {
                case MOTBEnvironment.Motb:
                    EnvironmentPath = string.Empty;
                    EnvironmentTitle = "Master of the Bracket";
                    break;
                case MOTBEnvironment.BracketTeam:
                    EnvironmentPath = "env-bt/";
                    EnvironmentTitle = "Bracket Team";
                    break;
                default:
                    EnvironmentPath = string.Empty;
                    break;
            }

        }

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            await LoadDataSettingsAsync();
        }

        private async Task LoadDataSettingsAsync()
        {
            var settingListQueryPageObject = new SettingListQueryPageObject();
            settingListQueryPageObject.Take = Int32.MaxValue;

            string jsonData = JsonConvert.SerializeObject(settingListQueryPageObject);
            await settingListViewModel.RefreshAsync(() => settingListPortal.FetchAsync(jsonData, ""));

            if (settingListViewModel.Exception == null)
            {
                var settings = settingListViewModel.Model.ToList();

                var showRenderModeSetting = settings.FirstOrDefault(s => s.Key == Constants.Settings.ShowRenderModeKey);

                if (showRenderModeSetting is not null && showRenderModeSetting.Value.ToUpper().Equals(Constants.Settings.ON))
                {
                    ShowRenderMode = true;
                }
                else
                {
                    ShowRenderMode = false;
                }

                var showStatsTabSetting = settings.FirstOrDefault(s => s.Key == Constants.Settings.ShowStatiscTabsKey);


                if (showStatsTabSetting != null && showStatsTabSetting.Value.ToUpper().Equals(Constants.Settings.ON))
                {
                    ShowStatsTab = true;
                }
                else
                {
                    ShowStatsTab = false;
                }

                var playersCountOnGroupCreateSetting = settings.FirstOrDefault(s => s.Key == Constants.Settings.PlayersCountOnGroupCreateKey);
                if (playersCountOnGroupCreateSetting != null && int.TryParse(playersCountOnGroupCreateSetting.Value, out int playersCountOnGroupCreate))
                {
                    PlayersCountOnGroupCreate = playersCountOnGroupCreate;
                }
                else
                {
                    PlayersCountOnGroupCreate = int.MaxValue;
                }

                var extendPlayersCountInGroupSetting = settings.FirstOrDefault(s => s.Key == Constants.Settings.ExtendPlayersCountInGroupKey);
                if (extendPlayersCountInGroupSetting != null && int.TryParse(extendPlayersCountInGroupSetting.Value, out int extendPlayersCountInGroup))
                {
                    ExtendPlayersCountInGroup = extendPlayersCountInGroup;
                }
                else
                {
                    ExtendPlayersCountInGroup = int.MaxValue;
                }

                var stripeGroupSubscriptionSetting = settings.FirstOrDefault(s => s.Key == Constants.Settings.StripeGroupSubscriptionKey);
                if (stripeGroupSubscriptionSetting != null)
                {
                    StripeGroupSubscriptionPrice = stripeGroupSubscriptionSetting.Value;
                }
                else
                {
                    StripeGroupSubscriptionPrice = string.Empty;
                }

                var stripePlanYearlySubscription = settings.FirstOrDefault(s => s.Key == Constants.Settings.StripePlanYearlySubscriptionKey);
                if (stripePlanYearlySubscription != null)
                {
                    try
                    {
                        StripePlanYearlySubscription = Guid.Parse(stripePlanYearlySubscription.Value);
                    }
                    catch (Exception)
                    {
                        StripePlanYearlySubscription = null;
                    }
                }
                else
                {
                    StripePlanYearlySubscription = null;
                }
            }
            else
            {
                CustomComponentBaseLogger.LogError($"Settings load error: {settingListViewModel.Exception.Message}");
            }
        }

        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationStateTask { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected async Task<string> GetUserName()
        {
            var user = (await AuthenticationStateTask!).User;
            return user.Identity?.Name ?? string.Empty;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected async Task<Guid> GetUserId()
        {
            var user = (await AuthenticationStateTask!).User;
            var userid = Guid.Empty;
            Guid.TryParse(user.FindFirst(u => u.Type.Contains(ClaimTypes.NameIdentifier))?.Value, out userid);
            return userid;
        }
    }
}
