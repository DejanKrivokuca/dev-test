using Ignyte.MOTB.BusinessLayer.Entries;
using Ignyte.MOTB.BusinessLayer.FantasyEntries;
using Ignyte.MOTB.BusinessLayer.OfficialTournamentToGameType;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Microsoft.AspNetCore.Components;
using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Client.Pages.Public.EntryView
{
    public partial class EntryViewFantasy : ComponentBase
    {
        [Parameter] public Entry Entry { get; set; } = default!;
        [Parameter] public Tournament? Tournament { get; set; }
        [Parameter] public CustomComponentBase.MOTBBracketGenerationMode BracketGenerationMode { get; set; }

        private Tournament? _tournament;
        private List<TournamentToTeam> _tournamentToTeams = [];
        private List<TournamentToTeam> _selectedTeams = [];
        private int TotalFantasyValue => _selectedTeams.Sum(team => team.FantasyValue);
        private decimal _fantasyTournamentSalaryCap = -1;

        private bool _dataLoaded;

        protected override async Task OnParametersSetAsync()
        {
            await base.OnParametersSetAsync();

            if (_dataLoaded || Tournament == null) return;

            var fantasyEntry = await fantasyEntryPortal.FetchAsync(Entry.Key);
            if (fantasyEntry == null) return;

            _tournament = Tournament;
            _dataLoaded = true;

            _tournamentToTeams = (await tournamentToTeamListPortal.FetchAsync(_tournament.Key))
                .OrderBy(t => t.Seed).ThenBy(t => t.TeamName).ToList();

            var currentlySelectedTeamKeys = fantasyEntry.FantasyDraftedTeamList.Select(x => x.TeamKey).ToList();
            _selectedTeams = _tournamentToTeams.Where(x => currentlySelectedTeamKeys.Contains(x.TTeamKey)).ToList();

            if (Entry.TOfficialTournamentToGameTypeKey != null)
            {
                _fantasyTournamentSalaryCap =
                    (await officialTournamentToGameTypePortal.FetchAsync(Entry.TOfficialTournamentToGameTypeKey))
                    .FantasySalaryCup ?? -1;
            }
        }
    }
}
