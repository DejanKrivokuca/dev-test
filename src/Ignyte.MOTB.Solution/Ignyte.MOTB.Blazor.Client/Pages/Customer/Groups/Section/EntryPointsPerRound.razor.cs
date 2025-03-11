using System.Linq;

using Ignyte.MOTB.BusinessLayer.Entries;
using Ignyte.MOTB.BusinessLayer.Leaderboards;
using Ignyte.MOTB.DataAccess.Entries.Query;
using Ignyte.MOTB.DataAccess.LeaderboardRecordPerRounds.Query;
using Ignyte.MOTB.DataAccess.Leaderboards.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.Extensions.Logging;

using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section
{
    // POCO for series data
    public class SeriesData
    {
        public required string Name { get; set; }
        public required List<object> Data { get; set; }
    }

    public partial class EntryPointsPerRound
    {
        [Parameter]
        public Guid? GroupToTournamentKey { get; set; }

        // Pre-existing series
        private object[] _xAxisItems = [];

        // New list that contains each series with a name and data
        private List<SeriesData> SeriesList { get; set; } = new List<SeriesData>();
        
        private string _renderMode = "unknown";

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
            try
            {
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                var mainPageObject = new LeaderboardListQueryPageObject();
                string mainJsonData = JsonConvert.SerializeObject(mainPageObject);
                await vm.RefreshAsync(() => leaderboardListPortal.FetchAsync(mainJsonData, ""));
                Logger.LogInformation("Breakpoint");

                var leaderboardListQueryPageObject = new LeaderboardListQueryPageObject()
                {
                    Skip = 0,
                    Take = 5,
                    GroupToTournamentKey = GroupToTournamentKey
                };

                string jsonData = JsonConvert.SerializeObject(leaderboardListQueryPageObject);
                await vm.RefreshAsync(() => leaderboardListPortal.FetchAsync(jsonData, ""));

                vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

                if (vm.Model != null)
                {
                    SeriesList = [];
                    foreach (var leaderBoardRecord in vm.Model)
                    {
                        var leaderboardRecordPerRoundListQueryPageObject = new LeaderboardRecordPerRoundListQueryPageObject()
                        {
                            Skip = 0,
                            Take = int.MaxValue,
                            SortBy = "Round",
                            SortDirection = SortDirection.Ascending,
                            TLeaderboardRecordKeySearchTerm = leaderBoardRecord.Key
                        };

                        string jsonDataPerRound = JsonConvert.SerializeObject(leaderboardRecordPerRoundListQueryPageObject);

                        await vmLeaderboardRecordPerRoundList.RefreshAsync(() =>
                            leaderboardRecordPerRoundListPortal.FetchAsync(jsonDataPerRound, ""));
                        if (vmLeaderboardRecordPerRoundList.Model != null)
                        {

                            var dataToAdd = new SeriesData() { Name = leaderBoardRecord.EntryName, Data = [] };
                            var leaderboardRecordPerRound = vmLeaderboardRecordPerRoundList.Model;

                            var sum = 0;
                            foreach (var element in leaderboardRecordPerRound)
                            {
                                sum += element.Points;
                                dataToAdd.Data.Add(sum);
                            }

                            SeriesList.Add(dataToAdd);
                        }
                    }

                    if (SeriesList.Any() && SeriesList != null)
                    {
                        _xAxisItems = SeriesList[0].Data
                            .Select((item, index) => "Round " + (index + 1))
                            .ToArray<object>();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"Initialization failed: {ex.Message}");
            }

            await base.OnInitializedAsync();
        }


    }
}
