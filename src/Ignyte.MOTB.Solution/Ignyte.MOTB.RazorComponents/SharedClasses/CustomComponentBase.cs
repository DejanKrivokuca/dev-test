using Csla.Blazor.State;

using Ignyte.MOTB.BusinessLayer.Settings;
using Ignyte.MOTB.DataAccess.Settings.Query;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Reflection;
using System.Security.Claims;

namespace Ignyte.MOTB.RazorComponents.SharedClasses
{
    public abstract class CustomComponentBase : ComponentBase
    {

        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationStateTask { get; set; }

        [Inject]
        protected Csla.Blazor.ViewModel<SettingList> settingListViewModel { get; set; } = default!;

        [Inject]
        protected Csla.IDataPortal<SettingList> settingListPortal { get; set; } = default!;

        [Inject]
        protected ILogger<CustomComponentBase> CustomComponentBaseLogger { get; set; } = default!;

        [Inject] private StateManager StateManagerInstance { get; set; } = default!;

        public bool ShowRenderMode { get; private set; }
        public int GroupMaxFreeMembers { get; private set; }
        public int GroupMaxStandardSubscriptionMembers { get; private set; }
        public bool ShowStatsTab { get; private set; }
        public Guid? StripePlanUnlimitedSubscription { get; set; }
        public Guid? StripePlanTournamentPerGameTypeFee { get; set; }  // NEW

        public MOTBEnvironment Environment { get; private set; }
        public MOTBBracketGenerationMode BracketGenerationMode { get; private set; }

        public enum MOTBEnvironment
        {
            Motb, BracketTeam
        }

        public enum MOTBBracketGenerationMode
        {
            HTML, SVG
        }

        public string StripePlanCurrentCurrencySign { get; private set; } = Constants.StripeExtensions.Currency.SignNotAvailable;
        public string StripePlanCurrentCurrencyISO { get; private set; } = Constants.StripeExtensions.Currency.ISONotAvailable;

        public string EnvironmentPath { get; private set; }
        public string EnvironmentTitle { get; private set; } = string.Empty;

        public string CSSVersion = string.Empty;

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
            // Every page _must_ initialize the state manager
            // Note that without this, data not fetched (wasm) on child page manual reload 
            await StateManagerInstance.InitializeAsync();

            await LoadDataSettingsAsync();

            CSSVersionSetup();
        }

        private void CSSVersionSetup()
        {
            var assembly = Assembly.GetEntryAssembly();
            var versionAttribute = assembly?.GetCustomAttribute<AssemblyFileVersionAttribute>();
            CSSVersion = (versionAttribute?.Version ?? "Unknown").Replace(".",string.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task LoadDataSettingsAsync()
        {
            var settingListQueryPageObject = new SettingListQueryPageObject();
            settingListQueryPageObject.Take = Int32.MaxValue;

            string jsonData = JsonConvert.SerializeObject(settingListQueryPageObject);
            await settingListViewModel.RefreshAsync(() => settingListPortal.FetchAsync(jsonData, ""));

            if (settingListViewModel.Exception != null)
                CustomComponentBaseLogger.LogError(settingListViewModel.Exception, "Settings load failed (client)");

            if (settingListViewModel.Exception == null)
            {
                var settings = settingListViewModel.Model.ToList();

                SetShowRenderMode(settings);

                SetShowStatsTab(settings);

                SetGroupMaxFreeMembers(settings);

                SetGroupMaxStandardSubscriptionMembers(settings);

                SetStripePlanUnlimitedSubscription(settings);

                SetStripePlanTournamentPerGameType(settings);

                SetStripePlanCurrentCurrency(settings);

                SetBracketComponentMode(settings);
            }
            else
            {
                CustomComponentBaseLogger.LogError($"Settings load error: {settingListViewModel.Exception.Message}");
            }
        }

        private void SetBracketComponentMode(List<Setting> settings)
        {
            var bracketMode = settings.FirstOrDefault(s => s.Key == Constants.Settings.BracketModeKey);
            if (bracketMode != null)
            {
                if (bracketMode.Value.ToUpper().Equals(Constants.Settings.SVG))
                {
                    BracketGenerationMode = MOTBBracketGenerationMode.SVG;
                }
                else
                {
                    BracketGenerationMode = MOTBBracketGenerationMode.HTML;
                }
            }
            else
            {
                BracketGenerationMode = MOTBBracketGenerationMode.HTML;
                CustomComponentBaseLogger.LogError("BracketModeKey: {SettingsKey} does not exist", Constants.Settings.BracketModeKey);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="settings"></param>
        private void SetStripePlanCurrentCurrency(List<Setting> settings)
        {
            var currentCurrency = settings.FirstOrDefault(s => s.Key == Constants.Settings.StripePlanCurrentCurrencyKey);
            if (currentCurrency != null)
            {
                var info = JsonConvert.DeserializeObject<CurrencyInfo>(currentCurrency.Value);
                if (info is not null)
                {
                    StripePlanCurrentCurrencySign = info.CurrencySign;
                    StripePlanCurrentCurrencyISO = info.IsoName;
                }
                else
                {
                    StripePlanCurrentCurrencySign = Constants.StripeExtensions.Currency.SignNotAvailable;
                    StripePlanCurrentCurrencyISO = Constants.StripeExtensions.Currency.ISONotAvailable;
                }
            }
            else
            {
                CustomComponentBaseLogger.LogError("CurrentCurrencyKey: {SettingsKey} does not exist", Constants.Settings.StripePlanCurrentCurrencyKey);
                StripePlanCurrentCurrencySign = Constants.StripeExtensions.Currency.SignNotAvailable;
                StripePlanCurrentCurrencyISO = Constants.StripeExtensions.Currency.ISONotAvailable;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="settings"></param>
        private void SetStripePlanUnlimitedSubscription(List<Setting> settings)
        {
            var stripePlanUnlimitedSubscription = settings.FirstOrDefault(s => s.Key == Constants.Settings.StripePlanUnlimitedSubscriptionKey);
            if (stripePlanUnlimitedSubscription != null)
            {
                try
                {
                    StripePlanUnlimitedSubscription = Guid.Parse(stripePlanUnlimitedSubscription.Value);
                }
                catch (Exception ex)
                {
                    CustomComponentBaseLogger.LogError("Error in parsing: {ExceptionObject}", ex);
                    StripePlanUnlimitedSubscription = null;
                }
            }
            else
            {
                CustomComponentBaseLogger.LogError("StripePlanUnlimitedSubscriptionKey: {SettingsKey} does not exist", Constants.Settings.StripePlanUnlimitedSubscriptionKey);
                StripePlanUnlimitedSubscription = null;
            }
        }

        private void SetStripePlanTournamentPerGameType(List<Setting> settings)
        {
            var stripePlanTournamentPerGameType = settings.FirstOrDefault(s =>
                s.Key == Constants.Settings.StripePlanTournamentPerGameTypeFeeKey);

            if (stripePlanTournamentPerGameType != null)
            {
                try
                {
                    StripePlanTournamentPerGameTypeFee = Guid.Parse(stripePlanTournamentPerGameType.Value);
                }
                catch (Exception ex)
                {
                    CustomComponentBaseLogger.LogError(
                        "Error parsing StripePlanTournamentPerGameType: {ExceptionObject}", ex);
                    StripePlanTournamentPerGameTypeFee = null;
                }
            }
            else
            {
                CustomComponentBaseLogger.LogWarning(
                    "StripePlanTournamentPerGameType setting not found: {SettingsKey}",
                    Constants.Settings.StripePlanTournamentPerGameTypeFeeKey);
                StripePlanTournamentPerGameTypeFee = null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="settings"></param>
        private void SetGroupMaxStandardSubscriptionMembers(List<Setting> settings)
        {
            var playersOnGroupCreateSetting = settings.FirstOrDefault(s => s.Key == Constants.Settings.GroupMaxUnlimitedSubscriptionMembersKey);
            if (playersOnGroupCreateSetting != null && int.TryParse(playersOnGroupCreateSetting.Value, out int playersOnGroupCreate))
            {
                GroupMaxStandardSubscriptionMembers = playersOnGroupCreate;
            }
            else
            {
                CustomComponentBaseLogger.LogError("GroupMaxUnlimitedSubscriptionMembersKey: {SettingsKey} does not exist", Constants.Settings.GroupMaxUnlimitedSubscriptionMembersKey);
                GroupMaxStandardSubscriptionMembers = int.MaxValue;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="settings"></param>
        private void SetGroupMaxFreeMembers(List<Setting> settings)
        {
            var maxFreePlayersSetting = settings.FirstOrDefault(s => s.Key == Constants.Settings.GroupMaxFreeMembersKey);
            if (maxFreePlayersSetting != null && int.TryParse(maxFreePlayersSetting.Value, out int maxFreePlayers))
            {
                GroupMaxFreeMembers = maxFreePlayers;
            }
            else
            {
                CustomComponentBaseLogger.LogError("GroupMaxFreeMembersKey: {SettingsKey} does not exist", Constants.Settings.GroupMaxFreeMembersKey);
                GroupMaxFreeMembers = int.MaxValue;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="settings"></param>
        private void SetShowStatsTab(List<Setting> settings)
        {
            var showStatsTabSetting = settings.FirstOrDefault(s => s.Key == Constants.Settings.ShowStatisticTabsKey);
            if (showStatsTabSetting != null)
            {
                if (showStatsTabSetting.Value.ToUpper().Equals(Constants.Settings.ON))
                {
                    ShowStatsTab = true;
                }
                else
                {
                    ShowStatsTab = false;
                }
            }
            else
            {
                CustomComponentBaseLogger.LogError("ShowStatisticTabsKey: {SettingsKey} does not exist", Constants.Settings.ShowStatisticTabsKey);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="settings"></param>
        private void SetShowRenderMode(List<Setting> settings)
        {
            var showRenderModeSetting = settings.FirstOrDefault(s => s.Key == Constants.Settings.ShowRenderModeKey);
            if (showRenderModeSetting is not null)
            {
                if (showRenderModeSetting.Value.ToUpper().Equals(Constants.Settings.ON))
                {
                    ShowRenderMode = true;
                }
                else
                {
                    ShowRenderMode = false;
                }
            }
            else
            {
                CustomComponentBaseLogger.LogError("ShowRenderModeKey: {SettingsKey} does not exist", Constants.Settings.ShowRenderModeKey);
            }
        }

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
            var claimValue = user.FindFirst(u => u.Type.Contains(ClaimTypes.NameIdentifier))?.Value;
            Guid.TryParse(claimValue, out var userid);
            return userid;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected async Task<string> GetUserEmail()
        {
            var user = (await AuthenticationStateTask!).User;
            var claimValue = user.FindFirst(u => u.Type.Contains(ClaimTypes.Email))?.Value;
            return claimValue ?? string.Empty;
        }
    }


    public class CurrencyInfo
    {
        [JsonProperty("currency_sign")]
        public string CurrencySign { get; set; } = Constants.StripeExtensions.Currency.SignPlaceHolder;

        [JsonProperty("iso_name")]
        public string IsoName { get; set; } = Constants.StripeExtensions.Currency.ISOPlaceHolder;
    }
}
