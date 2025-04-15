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
        public bool ShowStatsTab { get; private set; }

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


                if (showRenderModeSetting != null && showRenderModeSetting.Value.ToUpper() == SettingConstants.ON)
                {
                    ShowRenderMode = true;
                }
                else
                {
                    ShowRenderMode = false;
                }

                var showStatsTabSetting = settings.FirstOrDefault(s => s.Key == SettingConstants.ShowStatiscTabsKey);


                if (showStatsTabSetting != null && showStatsTabSetting.Value.ToUpper() == SettingConstants.ON)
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
                CustomComponentBaseLogger.LogError($"Settings load error: {settingListViewModel.Exception.Message}");
            }
        }

        private struct SettingConstants
        {
            public static Guid ShowRenderModeKey = new Guid("18cf8e8f-f810-44ba-9b74-7d528d74a8d1");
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
