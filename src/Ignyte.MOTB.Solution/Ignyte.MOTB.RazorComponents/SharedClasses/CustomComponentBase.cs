using Ignyte.MOTB.BusinessLayer.Settings;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.Settings.Query;
using Ignyte.MOTB.RazorComponents.SharedServices;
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

                var showRenderModeSetting = settings.FirstOrDefault(s => s.Key == SettingConstants.ShowRenderModeKey);

                if (showRenderModeSetting is not null && showRenderModeSetting.Value.ToUpper().Equals(SettingConstants.ON))
                {
                    ShowRenderMode = true;
                }
                else
                {
                    ShowRenderMode = false;
                }

                var showStatsTabSetting = settings.FirstOrDefault(s => s.Key == SettingConstants.ShowStatiscTabsKey);


                if (showStatsTabSetting != null && showStatsTabSetting.Value.ToUpper().Equals(SettingConstants.ON))
                {
                    ShowStatsTab = true;
                }
                else
                {
                    ShowStatsTab = false;
                }

                var playersCountOnGroupCreateSetting = settings.FirstOrDefault(s => s.Key == SettingConstants.PlayersCountOnGroupCreateKey);
                if (playersCountOnGroupCreateSetting != null && int.TryParse(playersCountOnGroupCreateSetting.Value, out int playersCountOnGroupCreate))
                {
                    PlayersCountOnGroupCreate = playersCountOnGroupCreate;
                }
                else
                {
                    PlayersCountOnGroupCreate = int.MaxValue;
                }

                var extendPlayersCountInGroupSetting = settings.FirstOrDefault(s => s.Key == SettingConstants.ExtendPlayersCountInGroupKey);
                if (extendPlayersCountInGroupSetting != null && int.TryParse(extendPlayersCountInGroupSetting.Value, out int extendPlayersCountInGroup))
                {
                    ExtendPlayersCountInGroup = extendPlayersCountInGroup;
                }
                else
                {
                    ExtendPlayersCountInGroup = int.MaxValue;
                }

                var stripeGroupSubscriptionSetting = settings.FirstOrDefault(s => s.Key == SettingConstants.StripeGroupSubscriptionKey);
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

        private struct SettingConstants
        {
            public static readonly Guid ShowRenderModeKey = new Guid("18cf8e8f-f810-44ba-9b74-7d528d74a8d1");
            public static readonly Guid PlayersCountOnGroupCreateKey = new Guid("A7D4A960-9113-F011-8802-9C6B008FD0FA");
            public static readonly Guid ExtendPlayersCountInGroupKey = new Guid("c0152f8c-7414-f011-8803-9c6b008fd0fa");
            public static readonly Guid StripeGroupSubscriptionKey = new Guid("4E04C5F4-E715-F011-8809-9C6B008FD0FA");

            public static Guid ShowStatiscTabsKey = new Guid("b13ceb16-df36-4056-a910-aa1f4acd84fe");
            public const string ON = "ON";

            public SettingConstants()
            {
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
