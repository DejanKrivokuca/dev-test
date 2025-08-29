using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Newtonsoft.Json;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Dashboard.Section
{
    public partial class OfficialTournaments : CustomComponentBase
    {
        public List<GroupToTournament> groupToTournamentList = new List<GroupToTournament>();

        public OfficialTournaments()
        {
        }

        private string _errorMessage = string.Empty;
        private string _renderMode = "unknown";

        #region Razor Events
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();
            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                await LoadGroupToTournamentData(string.Empty);
            }
        }

        private const int TimerValue = 300;
        private Timer? timerTournamentSearchByName;

        private void TournamentSearchByNameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            timerTournamentSearchByName?.Dispose();
            timerTournamentSearchByName = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    await LoadGroupToTournamentData((string)e.Value);
                    StateHasChanged();
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }
        #endregion

        #region Official Tournaments data
        private async Task LoadGroupToTournamentData(string tournamentNameSearcTerm)
        {
            var currentUserId = await GetUserId();
            var mainCriteria = new GroupToTournamentListQueryPageObject()
            {
                GroupIsOfficialSearchTerm = true,
                SortBy = String.Empty,
                Take = Int32.MaxValue,
                Skip = 0,
                TournamentNameSearchTerm = tournamentNameSearcTerm,
                CurrentUserIdSearchTerm = currentUserId,
                TournamentIsNotFinishedSearchTerm = true
            };

            string mainJsonData = JsonConvert.SerializeObject(mainCriteria);
            await vm.RefreshAsync(() => groupToTournamentListPortal.FetchAsync(mainJsonData, ""));

            groupToTournamentList = (await groupToTournamentListPortal.FetchAsync(mainJsonData, "")).ToList();
        }

        public List<OfficialTournament> getOfficialTournaments()
        {
            var result = new List<OfficialTournament>();
            // groupToTournament list
            foreach (var groupToTournament in groupToTournamentList)
            {
                if (!result.Any(ot => ot.TournamentKey == groupToTournament.TTournamentKey))
                {
                    result.Add(new OfficialTournament()
                    {
                        TournamentKey = groupToTournament.TTournamentKey,
                        TournamentName = groupToTournament.TournamentName
                    });

                }

                result.First(ot => ot.TournamentKey == groupToTournament.TTournamentKey).GroupToTournamentList.Add(groupToTournament);
            }

            //order by tournaments
            result = result.OrderBy(gt => gt.TournamentName).ToList();

            //order group to tournaments
            foreach (var officialTournament in result)
            {
                officialTournament.GroupToTournamentList = officialTournament.GroupToTournamentList.OrderByDescending(gt => gt.GameTypeName).ToList();
            }

            return result;
        }
        #endregion

        public int TimeLeft(DateTime tournamentStartDate)
        {
            TimeSpan timeLeft = tournamentStartDate - DateTime.Now;

            return timeLeft.Days;
        }

        private string GetIconTitle(GroupToTournament groupToTournament)
        {
            var result = string.Empty;

            if (groupToTournament.TGameTypeKey == Constants.GameTypes.RandomPick)
            {
                result = "Spinns used vs available";
            }
            else
            {
                result = "Entries created vs available";
            }

            return result;
        }
    }

    public class OfficialTournament
    {
        public Guid TournamentKey { get; set; }
        public string TournamentName { get; set; } = String.Empty;
        public List<GroupToTournament> GroupToTournamentList = new List<GroupToTournament>();
    }
}
