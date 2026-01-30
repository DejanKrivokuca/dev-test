using System.Reflection.Metadata;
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
        //public List<GroupToTournament> groupToTournamentList = new List<GroupToTournament>();

        public OfficialTournaments()
        {
        }

        private string _errorMessage = string.Empty;
        private string _renderMode = "unknown";
        private const int TimerValue = 300;
        private Timer? _timerTournamentSearchByName;

        #region Razor Events

        private void TournamentSearchByNameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            _timerTournamentSearchByName?.Dispose();
            _timerTournamentSearchByName = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    await LoadGroupToTournamentData((string)e.Value);
                    StateHasChanged();
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }
        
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
        #endregion

        #region Official Tournaments data
        private async Task LoadGroupToTournamentData(string tournamentNameSearcTerm)
        {
            var currentUserId = await GetUserId();
            var mainCriteria = new GroupToTournamentListQueryPageObject()
            {
                GroupIsOfficialSearchTerm = true,
                SortBy = string.Empty,
                Take = int.MaxValue,
                Skip = 0,
                TournamentNameSearchTerm = tournamentNameSearcTerm,
                CurrentUserIdSearchTerm = currentUserId,
                TournamentIsNotFinishedSearchTerm = true
            };

            string mainJsonData = JsonConvert.SerializeObject(mainCriteria);
            await vm.RefreshAsync(() => groupToTournamentListPortal.FetchAsync(mainJsonData, ""));
        }

        public List<OfficialTournament> getOfficialTournaments()
        {
            var result = new List<OfficialTournament>();
            // groupToTournament list
            foreach (var groupToTournament in vm.Model)
            {
                if (result.All(ot => ot.TournamentKey != groupToTournament.TTournamentKey))
                {
                    result.Add(new OfficialTournament()
                    {
                        TournamentKey = groupToTournament.TTournamentKey,
                        TournamentName = groupToTournament.TournamentName,
                        StarDateTime = groupToTournament.TournamentDateTimeStart
                        
                    });
                }

                result.First(ot => ot.TournamentKey == groupToTournament.TTournamentKey).GroupToTournamentList.Add(groupToTournament);
            }

            //order by tournaments
            result = result.OrderBy(gt => gt.StarDateTime).ToList();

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
                result = "Spins used vs available";
            }
            else
            {
                result = "Entries created vs available";
            }

            return result;
        }
    }

    /// <summary>
    /// This IComparer class sorts by the fractional part of the decimal number.
    /// </summary>
    public class GroupToTournamentComparer : IComparer<GroupToTournament>
    {
        /// <summary>
        /// Compare two decimal numbers by their fractional parts.
        /// </summary>
        /// <param name="d1">The first decimal to compare.</param>
        /// <param name="d2">The second decimal to compare.</param>
        /// <returns>1 if the first decimal's fractional part
        /// is greater than the second decimal's fractional part,
        /// -1 if the first decimal's fractional
        /// part is less than the second decimal's fractional part,
        /// or the result of calling Decimal.Compare()
        /// if the fractional parts are equal.</returns>
        public int Compare(GroupToTournament? d1, GroupToTournament? d2)
        {
            int fractional1 = 0, fractional2 = 0;

            switch (d1?.GameTypeName)
            {
                case Constants.Entry.Name.Traditional:
                    fractional1 = 0;
                    break;
                case Constants.Entry.Name.Fantasy:
                    fractional1 = 1;
                    break;

                case Constants.Entry.Name.RandomPick:
                    fractional1 = 2;
                    break;
            }

            switch (d2?.GameTypeName)
            {
                case Constants.Entry.Name.Traditional:
                    fractional2 = 0;
                    break;
                case Constants.Entry.Name.Fantasy:
                    fractional2 = 1;
                    break;

                case Constants.Entry.Name.RandomPick:
                    fractional2 = 2;
                    break;
            }

            return fractional1.CompareTo(fractional2);
            // Get the fractional part of the first number.
        }
    }

    public class OfficialTournament
    {
        public Guid TournamentKey { get; set; }
        public string TournamentName { get; set; } = String.Empty;
        public DateTime StarDateTime { get; set; }
        public List<GroupToTournament> GroupToTournamentList = new List<GroupToTournament>();
    }
}
